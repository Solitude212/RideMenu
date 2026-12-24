local token=""
-- RideMenu v07
local statusPath = os.getenv("TEMP").."/RideMenu.state"
local shown,mark,confirm = false,nil,nil
local function display(message)
    local file = assert(io.open(statusPath,"w"))
    file:write(shown and message or "OFF")
    file:close()
end
local function valid(o) return o and o:IsValid() end
local function context()
    for _,pc in ipairs(FindAllOf("PlayerController") or {}) do
        if valid(pc) and pc:IsLocalPlayerController() then
            local w = pc:GetWorld()
            if valid(w) and valid(w.AuthorityGameMode) and valid(pc.Pawn) then
                return pc.Pawn,w:GetAddress()
            end
        end
    end
end
local function pos(a)
    local v=a:K2_GetActorLocation()
    return {X=v.X,Y=v.Y,Z=v.Z}
end
local page,selected,name,armed=0,nil,"Я (проверка)",nil
local options,vehicle,world={},nil,nil
local function flags()
    return (options[1] and "1" or "0")..(options[2] and "1" or "0")..(options[3] and "1" or "0")
end
local function reset(which)
    local saved=options[which]
    if saved then
        for _,s in ipairs(saved) do
            if valid(s.obj) then
                s.obj[s.key]=s.value
                if s.key=="ActiveBoost" then s.obj:OnRep_ActiveBoost() end
            end
        end
        options[which]=nil
    end
end
local function clear()
    for i=1,3 do reset(i) end
end
local function change(i,o,k,value)
    local old=o[k]
    assert(type(old)==type(value),"Missing field "..k)
    table.insert(options[i],{obj=o,key=k,value=old})
    o[k]=value
end
local function apply(i,rv)
    options[i]={}
    if i==1 then
        change(i,rv,"bCanBeDamaged",false)
        change(i,rv,"DestroyedDamageThreshold",1000000)
        change(i,rv,"ImpactForceThreshold",1e15)
        change(i,rv,"CurrentShieldHealth",math.max(rv.BaseShieldHealth,rv.CurrentShieldHealth))
    elseif i==2 then
        change(i,rv,"ActiveBoost",math.max(1.75,rv.ActiveBoost))
        rv:OnRep_ActiveBoost()
    else
        for _,slot in ipairs({"BP_Winch","BP_RearWinch"}) do
            local comp=rv[slot]
            local winch=valid(comp) and comp.ChildActor
            if winch and valid(winch) then
                local rope=winch:GetWinchRope()
                if valid(rope) and rope.MaxRopeLength>0 then
                    change(i,rope,"MaxRopeLength",rope.MaxRopeLength*3)
                end
                if winch.TargetSpeed~=0 then change(i,winch,"TargetSpeed",winch.TargetSpeed*2) end
            end
        end
        assert(#options[i]>0,"No winch available")
    end
end
local function maintain()
    if not next(options) then return end
    if not valid(vehicle) or not valid(vehicle:GetWorld()) or vehicle:GetWorld():GetAddress()~=world or not valid(vehicle:GetWorld().AuthorityGameMode) then
        options={}; vehicle=nil; return
    end
    if options[1] then
        vehicle.CurrentShieldHealth=math.max(vehicle.CurrentShieldHealth,vehicle.BaseShieldHealth)
    end
    if options[2] and vehicle.ActiveBoost<1.75 then
        vehicle.ActiveBoost=1.75
        vehicle:OnRep_ActiveBoost()
    end
end
local scheduled=false
local function pulse()
    scheduled=false
    local ok,err=pcall(maintain)
    if not ok then print("[RideMenu] "..tostring(err).."\n"); pcall(clear); return end
    if next(options) then scheduled=true; ExecuteInGameThreadWithDelay(300,pulse) end
end
local function tune(key,rv,w)
    if key==9 then clear(); return "Модификации выключены" end
    if key<6 or key>8 then return "Нажми на строку, чтобы переключить" end
    if vehicle and (not valid(vehicle) or vehicle:GetAddress()~=rv:GetAddress()) then clear() end
    vehicle=rv
    local i=key-5
    if options[i] then reset(i); return "Выключено" end
    local start=not next(options)
    local ok,err=pcall(apply,i,rv)
    if not ok then
        reset(i)
        print("[RideMenu] "..tostring(err).."\n")
        return i==3 and "Размотай трос и повтори" or "Не удалось включить"
    end
    if start and not scheduled then scheduled=true; ExecuteInGameThreadWithDelay(300,pulse) end
    return ({"Защита от разрушения и ударов","Постоянное турботопливо","Трос ×3   /   намотка ×2"})[i]
end

local function players(p,w)
    local list={}
    for _,pc in ipairs(FindAllOf("PlayerController") or {}) do
        if valid(pc) and pc:GetWorld():GetAddress()==w and valid(pc.Pawn) and valid(pc.PlayerState) then
            local a=pc.Pawn
            if a:IsA(StaticFindObject("/Script/Ride.RGFirstPersonCharacter")) then
                local me=pc:IsLocalPlayerController()
                local tag=me and "Я (проверка)" or pc.PlayerState:GetPlayerName():ToString():gsub("[|%c]"," ")
                table.insert(list,{a=a,id=tostring(pc.PlayerState:GetAddress()).."/"..tostring(a:GetAddress()),tag=tag,me=me})
            end
        end
    end
    table.sort(list,function(x,y) if x.me~=y.me then return x.me end return x.id<y.id end)
    return list
end
local personal={slot=1}
local busy={}
local function later(t,delay,fn)
    local a=t.a
    local id=t.id
    local level=world
    ExecuteInGameThreadWithDelay(delay,function()
        busy[id]=nil
        local ok,err=pcall(function()
            if valid(a) and valid(a:GetWorld()) and a:GetWorld():GetAddress()==level and valid(a:GetWorld().AuthorityGameMode)
                and valid(a.PlayerState) and id==tostring(a.PlayerState:GetAddress()).."/"..tostring(a:GetAddress()) then fn(a) end
        end)
        if not ok then print("[RideMenu] "..tostring(err).."\n") end
    end)
    busy[id]=true
end
local function defeat(a)
    local tags=a.AcceptedDamageTypes.GameplayTags
    local chosen
    for j=1,#tags do
        local n=tags[j].TagName
        local s=n:ToString():lower()
        if not s:find("cold") and not s:find("ice") then
            chosen=n
            if s:find("fall") or s:find("impact") then break end
        end
    end
    if not chosen then return "Не найден тип урона" end
    local hit={DamageType_3_42A87BC046D21D82BBBC0E856286E2CD={TagName=chosen},
        Damage_7_F3292EDF44790F4AED9654BACA71838A=math.max(1,a.DeathDamageThreshold)}
    a:Server_TakePlayerDamage(a,{DamageResults_3_42A87BC046D21D82BBBC0E856286E2CD={hit}},true)
    return a:IsDead() and "Персонаж погиб" or "Урон отправлен, проверь результат"
end
local function prank(key,p,w)
    local list=players(p,w)
    if #list==0 then return "Нужен персонаж на ногах" end
    local idx
    for j,t in ipairs(list) do if t.id==selected or (not selected and t.me) then idx=j end end
    if key==10 then idx=((idx or 0)%#list)+1; armed=nil
    elseif not idx then selected=nil; armed=nil; name="Выбери игрока"; return "Цель изменилась  /  выбор игрока" end
    local t=list[idx]
    name=t.tag; selected=t.id
    if key==10 or key==4 or key==5 then return "По договорённости с друзьями" end
    local a=t.a
    if busy[t.id] then return "Эффект ещё действует" end
    if valid(a:GetAttachParentActor()) or a:IsDead() or a.IsRagdoll then return "Нужен живой игрок на ногах" end
    if key==6 and t.me then return "Нажми «Игрок» и выбери друга" end
    if key==9 and t.me and personal.god then return "God Mode блокирует урон" end
    if key==9 or key==3 or not t.me then
        if not armed or armed.id~=t.id or armed.key~=key or armed.untilTime<os.time() then
            armed={id=t.id,key=key,untilTime=os.time()+4}
            return (key==3 and "Риск гибели. " or "").."Повтори действие за 4 с"
        end
    end
    armed=nil
    if key==6 then
        local v=pos(p)
        local side=p:GetActorRightVector()
        v.X=v.X+side.X*160; v.Y=v.Y+side.Y*160; v.Z=v.Z+30
        return a:K2_TeleportTo(v,a:K2_GetActorRotation()) and "Игрок рядом" or "Место занято"
    elseif key==7 then
        later(t,1800,function(b) if not b:IsDead() and b.IsRagdoll then b:Server_Ragdoll(false) end end)
        a:Server_Ragdoll(true)
        return "Падение на 1,8 с"
    elseif key==8 then
        local speed=a.CustomTimeDilation
        later(t,1200,function(b) b.CustomTimeDilation=speed end)
        a.CustomTimeDilation=speed*0.12
        return "Замедление на 1,2 с"
    elseif key==9 then return defeat(a)
    elseif key==3 then
        local v=pos(a)
        later(t,750,function(b)
            if not b:IsDead() then
                pcall(function() b.CharacterMovement:StopMovementImmediately() end)
                if not b:K2_TeleportTo(v,b:K2_GetActorRotation()) then
                    v.Z=v.Z+160; b:K2_TeleportTo(v,b:K2_GetActorRotation())
                end
            end
        end)
        return a:K2_TeleportTo({X=v.X,Y=v.Y,Z=v.Z+150000},a:K2_GetActorRotation()) and "Над картой на 0,75 с" or "Телепорт отклонён"
    end
end



local function playerFlags()
    return (personal.god and "1" or "0")..(personal.hidden and "1" or "0").."0"
end
local function showBody(p,hidden)
    p:SetActorHiddenInGame(hidden)
    p:ForceNetUpdate()
end
local hooked=false
local function shield(p,s)
    if not valid(p) then return end
    if p.DeathDamageThreshold<100000 then p.DeathDamageThreshold=100000 end
    if p.bCanBeDamaged then p.bCanBeDamaged=false end
    local arr=p.CurrentDamage
    local dirty=false
    for j=1,#arr do
        local entry=arr[j]
        if entry.Value>0 then entry.Value=0;dirty=true end
    end
    if dirty then
        p:OnRep_CurrentDamage()
        p:ForceNetUpdate()
        print("[RideMenu] damage cleared\n")
    end
end
local function damageHook()
    if hooked then return end
    local ok,why=pcall(RegisterHook,"/Game/Ride/Character/Blueprints/BP_FirstPersonCharacter.BP_FirstPersonCharacter_C:Internal_TakePlayerDamage",function(self)
        local s=personal
        if not s.god then return end
        local p=self:get()
        if valid(p) and valid(s.actor) and p:GetAddress()==s.actor:GetAddress() then shield(p,s) end
    end)
    hooked=ok
    if not ok then print("[RideMenu] using watchdog: "..tostring(why).."\n") end
end
local function stopGod(s)
    s.god=nil
    if valid(s.actor) then
        s.actor.DeathDamageThreshold=s.threshold
        s.actor.bCanBeDamaged=s.damage
        s.actor:ForceNetUpdate()
    end
end
local function unprotect()
    local s=personal
    if s.god then stopGod(s) end
    if s.hidden and valid(s.actor) then showBody(s.actor,false) end
    s.hidden=nil
end
local function keepGod(s,epoch)
    if s~=personal or epoch~=s.god then return end
    local p=s.actor
    if not valid(p) or not valid(p:GetWorld()) or p:GetWorld():GetAddress()~=world or not valid(p:GetWorld().AuthorityGameMode) then
        s.god=nil;return
    end
    local ok,why=pcall(shield,p,s)
    if not ok then
        stopGod(s)
        print("[RideMenu] God failed: "..tostring(why).."\n")
        if shown and page==4 then display("4|"..playerFlags().."||Ошибка защиты|"..token) end
        return
    end
    ExecuteInGameThreadWithDelay(50,function() keepGod(s,epoch) end)
end
local function toggleGod(s,p)
    if s.god then stopGod(s);return "Защита отключена" end
    s.damage=p.bCanBeDamaged
    s.threshold=assert(p.DeathDamageThreshold)
    damageHook()
    s.god={}
    keepGod(s,s.god)
    return s.god and "Защита активна до отключения" or "Ошибка защиты"
end
local stock={
    {"Бургер","Misc/Food/Burger/BP_Interactable_Burger"},
    {"Колесо","BP_Interactable_Wheel"},
    {"Дрель","BP_Interactable_PowerDrill"},
    {"Ремонтный инструмент","BP_Interactable_RepairTool_01"},
    {"Опора лебёдки","WinchPole/BP_Interactable_WinchPole"}
}
local item,quantity=1,1
local amounts={1,5,10,25}
local function supply(key,p)
    local w=p:GetWorld()
    local gs=w.GameState
    if not valid(gs) or not p:IsA(StaticFindObject("/Script/Ride.RGFirstPersonCharacter")) then return "Выйди из транспорта" end
    if key==10 then quantity=quantity%#amounts+1 end
    if key==8 then item=item%#stock+1 end
    if key==6 or key==7 then
        local field=key==6 and "EpiPen" or "Parts"
        local before=gs[field]
        local add=math.min(amounts[quantity],999-before)
        if add<=0 then return "Достигнут лимит меню" end
        if key==6 then p:Server_UpdateEpiPenCount(add) else p:Server_UpdatePartsCount(add) end
        local diff=gs[field]-before
        if diff<=0 then return "Счётчик не изменился" end
        gs:ForceNetUpdate()
        return (key==6 and "Эпинефрин" or "Скрап").."  +"..diff.."   /   всего "..gs[field]
    end
    if key==9 then
        if valid(p:GetAttachParentActor()) or p:IsDead() or p.IsRagdoll then return "Встань на ноги вне транспорта" end
        local path=stock[item][2]
        local class=StaticFindObject("/Game/Ride/Interactables/"..path.."."..path:match("[^/]+$").."_C")
        if not valid(class) then return "Предмет не загружен на карте" end
        local v=pos(p)
        local dir=p:GetActorForwardVector()
        v.X=v.X+dir.X*140; v.Y=v.Y+dir.Y*140; v.Z=v.Z+25
        local a=w:SpawnActor(class,v,{Pitch=0,Yaw=p:K2_GetActorRotation().Yaw,Roll=0})
        if not valid(a) then return "Не удалось создать предмет" end
        return "Перед тобой  /  "..stock[item][1]
    end
    return "Эпинефрин  "..gs.EpiPen.."     Скрап  "..gs.Parts
end

local function playerMenu(key,p)
    if key==8 then unprotect(); return "Режимы игрока выключены" end
    if key~=6 and key~=7 then return "Действует на своего персонажа" end
    if not p:IsA(StaticFindObject("/Script/Ride.RGFirstPersonCharacter")) or p:IsDead() then return "Нужен живой персонаж" end
    local s=personal
    s.actor=p
    if key==6 then return toggleGod(s,p) end
    if not s.hidden and p.bHidden then return "Персонаж уже скрыт игрой" end
    showBody(p,not s.hidden)
    s.hidden=p.bHidden
    return s.hidden and "Vanish включён  /  нажми ещё раз, чтобы вернуться" or "Персонаж видим"
end

local function twice(key,id)
    local s=personal
    if s.request==key and s.token==id and os.time()<=s.expire then
        s.request=nil; return true
    end
    s.request=key; s.token=id; s.expire=os.time()+4
    return false
end
local function pointFile(w,gs)
    local map=w:GetFName():ToString()
    local session=gs:GetSessionName():ToString()
    local tag=(map.."|"..session):gsub("[%c]"," ")
    local hash=17
    for n=1,#tag do hash=(hash*131.0+tag:byte(n))%2147483647 end
    return os.getenv("LOCALAPPDATA").."/Ride/Saved/RideMenu-"..string.format("%.0f",hash).."-"..personal.slot..".point",tag
end
local function pointRead(path,tag)
    local f=io.open(path,"r")
    if not f then return end
    local label=f:read("*l")
    local x,y,z=f:read("*n","*n","*n")
    f:close()
    if label==tag and x and y and z and math.max(math.abs(x),math.abs(y),math.abs(z))<1e8 then
        return {X=x,Y=y,Z=z}
    end
end
local function saves(key,p)
    local w=p:GetWorld()
    local gm=w.AuthorityGameMode
    local gs=w.GameState
    if not valid(gs) or not valid(gm) or not gm:IsA(StaticFindObject("/Script/Ride.RGGameMode")) then return "Загрузи свой мир" end
    local cp=gs:GetCurrentCheckpoint()
    if key==6 or key==7 then
        if not valid(gm.SaveGame) then return "Сессия без сохранения" end
        if key==7 and cp<0 then return "Нет активного чекпоинта" end
        if not twice(key,tostring(world).."/"..cp) then
            return key==6 and "Нажми ещё раз — записать текущий сейв" or "Нажми ещё раз — откат всей группы к КП "..cp
        end
        if key==6 then
            gm:SaveSession()
            return "Запрошено сохранение сессии  /  КП "..cp
        end
        unprotect()
        clear()
        gm:RestartFromCheckpoint(cp)
        return "Запрошен возврат к КП "..cp
    end
    if key==10 then personal.slot=personal.slot%3+1 end
    local path,tag=pointFile(w,gs)
    local dest=pointRead(path,tag)
    if key~=8 and key~=9 then
        return "КП "..cp.."   /   Точка "..personal.slot..(dest and " записана" or " свободна")
    end
    if valid(p:GetAttachParentActor()) or not p:IsA(StaticFindObject("/Script/Ride.RGFirstPersonCharacter")) or p:IsDead() or p.IsRagdoll then return "Встань на ноги вне транспорта" end
    if key==8 then
        if dest and not twice(key,path) then return "Нажми ещё раз — заменить точку "..personal.slot end
        if not p.CharacterMovement:IsMovingOnGround() then return "Встань на землю" end
        local v=pos(p)
        local f=assert(io.open(path,"w"))
        f:write(tag,"\n",string.format("%.4f %.4f %.4f\n",v.X,v.Y,v.Z))
        f:close()
        return pointRead(path,tag) and "Личная точка "..personal.slot.." записана" or "Не удалось записать точку"
    end
    if not dest then return "Сначала запиши точку кнопкой «Записать точку»" end
    local prev=pos(p)
    if not p:K2_TeleportTo(dest,p:K2_GetActorRotation()) then return "Точка занята" end
    p.CharacterMovement:StopMovementImmediately()
    mark={id=tostring(world).."/"..tostring(p:GetAddress()),loc=prev}
    return "Назад — «Поездка», «Вернуться назад»"
end

local catalog=false
local inventory={
    {"Эпинефрин","/Game/Ride/Interactables/Epipen/BP_Interactable_EpiPen"},
    {"Скрап","/Game/Ride/Interactables/Repair_ResourcePart/BP_Interactable_Parts"},
    {"Бургер","/Game/Ride/Interactables/Misc/Food/Burger/BP_Interactable_Burger"},
    {"Бургеры","/Game/Ride/Interactables/Misc/Food/Burger/BP_Interactable_BurgerPack_01"},
    {"Кофе","/Game/Ride/Interactables/Misc/Food/Coffee/BP_Interactable_Coffee"},
    {"Банан","/Game/Ride/Interactables/Banana/BP_Interactable_Banana"},
    {"Кокос","/Game/Ride/Interactables/Misc/Food/ChoppableFood/BP_Interactable_ChoppableFood_Coconut"},
    {"Половинка кокоса","/Game/Ride/Interactables/Misc/Food/ChoppableFood/BP_Interactable_ChoppedFood_Coconut"},
    {"Кокосовый сок","/Game/Ride/Interactables/Misc/Food/Drinks/BP_Interactable_Drink_Coconut"},
    {"Наггетсы","/Game/Ride/Interactables/Misc/Food/Nuggets/BP_Interactable_NuggetCan"},
    {"Антидот","/Game/Ride/Interactables/Antidote/BP_Interactable_SnakeAntidote"},
    {"Лосьон","/Game/Ride/Interactables/Lotion/BP_Interactable_Lotion"},
    {"Пустой стакан","/Game/Ride/Interactables/Misc/Food/Coffee/BP_Interactable_EmptyCoffee"},
    {"Скорлупа","/Game/Ride/Interactables/Misc/Food/Drinks/BP_Interactable_Drink_Coconut_Empty"},
    {"Пустая бутылка","/Game/Ride/Interactables/EmptyBottle/BP_Interactable_EmptyBottle"},
    {"Бутылка II","/Game/Ride/Interactables/EmptyBottle/BP_Interactable_EmptyBottle02"},
    {"Колесо","/Game/Ride/Interactables/BP_Interactable_Wheel"},
    {"Ремкомплект","/Game/Ride/Interactables/BP_Interactable_RepairTool_01"},
    {"Дрель","/Game/Ride/Interactables/BP_Interactable_PowerDrill"},
    {"Моторное масло","/Game/Ride/Interactables/MotorOil/BP_Interactable_MotorOil"},
    {"Турботопливо","/Game/Ride/Interactables/TurboFuel/BP_Interactable_TurboFuel"},
    {"Цепь для колёс","/Game/Ride/Interactables/SnowChain/BP_Interactable_SnowChain"},
    {"Пульт лебёдки","/Game/Ride/Interactables/Winch/BP_Interactable_WinchController"},
    {"Опора лебёдки","/Game/Ride/Interactables/WinchPole/BP_Interactable_WinchPole"},
    {"Переворот RV","/Game/Ride/Interactables/TruckFlipper/BP_Interactable_TruckFlipper"},
    {"Домкрат","/Game/Ride/Interactables/PowerJackPole/BP_Interactable_PowerJackPole"},
    {"Сварочный аппарат","/Game/Ride/Interactables/WeldingMachine/BP_Interactable_WeldingMachine"},
    {"Лестница","/Game/Ride/Interactables/BridgingLadder/BP_Interactable_BridgingLadder"},
    {"Доска","/Game/Ride/Interactables/BP_Interactable_Plank"},
    {"Большая доска","/Game/Ride/Interactables/BP_Interactable_BigPlank"},
    {"Рампа","/Game/Ride/Interactables/Ramp/BP_Interactable_Ramp"},
    {"Бочка масла","/Game/Ride/Interactables/OilBarrel/BP_Interactable_OilBarrel"},
    {"Бочка","/Game/Ride/Interactables/BP_Interactable_Barrel"},
    {"Блок","/Game/Ride/Interactables/BP_Interactable_ConcreteBlock_01"},
    {"Ящик","/Game/Ride/Interactables/BP_Interactable_Crate"},
    {"Валун","/Game/Ride/Interactables/BP_Interactable_Boulder_01"},
    {"Карта","/Game/Ride/Interactables/Misc/Map/BP_Interactable_Map"},
    {"Руководство","/Game/Ride/Interactables/HowToPlayManual/BP_Interactable_HowToManual"},
    {"Огнетушитель","/Game/Ride/Interactables/FireExtinguisher/BP_Interactable_FireExtinguisher"},
    {"Спрей от медведей","/Game/Ride/Interactables/BearSpray/BP_Interactable_BearSpray"},
    {"Воздушные шары","/Game/Ride/Interactables/EmergencyBalloons/BP_Interactable_EmergencyBalloons"},
    {"Набор шаров","/Game/Ride/Interactables/BalloonPack/BP_Interactable_Actor_BalloonPack"},
    {"Рация","/Game/Ride/Interactables/WalkieTalkie/BP_Interactable_WalkieTalkie"},
    {"Гриль","/Game/Ride/Interactables/Misc/Grill/BP_Interactable_Grill"},
    {"Разовый гриль","/Game/Ride/Interactables/Misc/Grill/BP_Interactable_OneTimeGrill"},
    {"Сигнальный огонь","/Game/Ride/Interactables/Flare/BP_Interactable_Flare"},
    {"Ракетница","/Game/Ride/Interactables/FlareGun/BP_Interactable_FlareGun"},
    {"Гвоздомёт","/Game/Ride/Interactables/NailGun/BP_Interactable_NailGun"},
    {"Гвозди","/Game/Ride/Interactables/NailGun/BP_Interactable_NailGun_Ammo"},
    {"Мачете","/Game/Ride/Interactables/Machete/BP_Interactable_Machete"},
    {"Гарпун","/Game/Ride/Interactables/Harpoon/BP_Interactable_Harpoon"},
    {"Фейерверк","/Game/Ride/Interactables/Fireworks/BP_Interactable_FireWorks"},
    {"Динамит","/Game/Ride/Interactables/Dynamite/BP_Interactable_DynamiteWithFuse"},
    {"Заряд с пультом","/Game/Ride/Interactables/Dynamite/BP_Interactable_DynamiteWithTrigger"},
    {"Детонатор","/Game/Ride/Interactables/Dynamite/BP_Interactable_Explosive_Detonator"},
    {"Катушка","/Game/Ride/Interactables/Dynamite/BP_Interactable_Detonator_CableWinder"},
    {"Нитроглицерин","/Game/Ride/Interactables/Nitroglycerin/BP_Interactable_Nitroglycerin_Bottle"},
    {"Сундук","/Game/Ride/Interactables/TreasureChest/BP_Interactable_Treasure"},
    {"Билет","/Game/Ride/Interactables/Ticket/BP_Interactable_Ticket"},
    {"Снежок","/Game/Ride/Interactables/Snowball/BP_Interactable_Snowball"},
    {"Камешек","/Game/Ride/Interactables/SkippingRock/BP_Interactable_SkippingRock"},
    {"Ракетка","/Game/Ride/Interactables/BeachPaddle/BP_Interactable_BeachPaddle"},
    {"Волейбольный мяч","/Game/Ride/Interactables/Misc/Vollyboll/BP_Interactable_VollyBoll"},
    {"Дротик","/Game/Ride/Interactables/Dart/BP_Interactable_Dart"},
    {"Мишень","/Game/Ride/Interactables/Dart/BP_Interactable_DartBoard"},
    {"Сумка для гольфа","/Game/Ride/Interactables/Golf/GolfBag/BP_Interactable_GolfBag"},
    {"Мяч для гольфа","/Game/Ride/Interactables/Golf/GolfClub/BP_Interactable_GolfBall"},
    {"Клюшка","/Game/Ride/Interactables/Golf/GolfClub/BP_Interactable_GolfClub"},
    {"Драйвер","/Game/Ride/Interactables/Golf/GolfClub/BP_Interactable_GolfClub_Driver"},
    {"Ведж","/Game/Ride/Interactables/Golf/GolfClub/BP_Interactable_GolfClub_Wedge"},
    {"Паттер","/Game/Ride/Interactables/Golf/GolfClub/BP_Interactable_GolfClub_Putter"},
    {"Айрон 5","/Game/Ride/Interactables/Golf/GolfClub/BP_Interactable_GolfClub_Iron5"},
    {"Айрон 7","/Game/Ride/Interactables/Golf/GolfClub/BP_Interactable_GolfClub_Iron7"},
    {"Клюшка Эмиля","/Game/Ride/Interactables/Golf/GolfClub/BP_Interactable_GolfClub_EmilsLegendaryVeryLegalWedgePutter"},
    {"Флаг","/Game/Ride/Interactables/GolfFlag/BP_Interactable_GolfFlag"},
    {"Шезлонг","/Game/Ride/Interactables/Sunbed/BP_Interactable_Actor_Rideable_Sunbed"},
    {"Куб льда","/Game/Ride/Interactables/PlayerIceCube/BP_Interactable_Actor_Rideable_IceCube"},
    {"Большое колесо","/Game/Ride/Interactables/TractorWheel/BP_Interactable_Actor_Rideable_TractorWheel"},
    {"Лодка","/Game/Ride/Interactables/PushBoat/BP_Interactable_Actor_Rideable_PushBoat"},
    {"Лодка II","/Game/Ride/Interactables/PushBoat/BP_Interactable_Actor_Rideable_PushBoat_02"},
    {"Ракетное кресло","/Game/Ride/Interactables/SkiLift/BP_Interactable_Actor_Rideable_RocketSeat"},
}
local pending=false
local function grant(index,count)
    if pending then return "Подожди завершения выдачи" end
    local entry=inventory[index]
    if not entry or count<1 or count>999 then return "Проверь количество" end
    local p,w=context()
    if not p or not p:IsA(StaticFindObject("/Script/Ride.RGFirstPersonCharacter")) then return "Загрузи свой мир и выйди из машины" end
    local gs=p:GetWorld().GameState
    if index<=2 then
        local key=index==1 and "EpiPen" or "Parts"
        local old=gs[key]
        local n=math.min(count,999-old)
        if n<=0 then return "Лимит 999" end
        if index==1 then p:Server_UpdateEpiPenCount(n) else p:Server_UpdatePartsCount(n) end
        gs:ForceNetUpdate()
        return entry[1].."    +"..(gs[key]-old).."    Всего "..gs[key]
    end
    if count>20 then return "За раз можно создать до 20 предметов" end
    if p:IsDead() or p.IsRagdoll or valid(p:GetAttachParentActor()) then return "Встань вне транспорта" end
    local path=entry[2]
    local full=path.."."..path:match("[^/]+$").."_C"
    local cls=StaticFindObject(full)
    if not valid(cls) then
        pcall(LoadAsset,path)
        cls=StaticFindObject(full)
    end
    if not valid(cls) then
        pcall(LoadAsset,full)
        cls=StaticFindObject(full)
    end
    if not valid(cls) then return "Класс предмета недоступен на карте" end
    local here=pos(p)
    local yaw=p:K2_GetActorRotation().Yaw
    local rad=math.rad(yaw)
    local width=math.min(count,5)
    local spawned=0
    local function one()
        if not valid(p) or not valid(cls) or not valid(p:GetWorld()) or p:GetWorld():GetAddress()~=w or not valid(p:GetWorld().AuthorityGameMode) then pending=false; return end
        local fwd=200+math.floor(spawned/width)*135
        local side=(spawned%width-(width-1)/2)*115
        local loc={X=here.X+math.cos(rad)*fwd-math.sin(rad)*side,Y=here.Y+math.sin(rad)*fwd+math.cos(rad)*side,Z=here.Z+50}
        local obj=p:GetWorld():SpawnActor(cls,loc,{Pitch=0,Yaw=yaw,Roll=0})
        if not valid(obj) then pending=false;return end
        spawned=spawned+1
        if spawned<count then
            pending=true
            ExecuteInGameThreadWithDelay(110,function()
                local ok,err=pcall(one)
                if not ok then pending=false;print("[RideMenu] "..tostring(err).."\n") end
            end)
        else pending=false end
    end
    one()
    if spawned==0 then return "Не удалось создать предмет" end
    return entry[1]..(count==1 and "   •   создано" or "   •   выдача ×"..count)
end

local function action(key)
    if key==5 then shown=not shown; confirm=nil; armed=nil end
    if not shown then return "OFF" end
    local p,w=context()
    if not p then
        if key==4 then page=(page+1)%6 end
        mark,confirm=nil,nil
        return "Нужна своя сессия и персонаж"
    end
    if world~=w then
        world=w; options={}; vehicle=nil; selected=nil; armed=nil; name="Я (проверка)"; page=0
    end
    if personal.level~=w then personal={level=w,slot=1} end
    if personal.actor and (not valid(personal.actor) or personal.actor:GetAddress()~=p:GetAddress()) then
        unprotect()
        personal={level=w,slot=personal.slot}
    end
    if personal.request~=key then personal.request=nil end
    if key==4 then page=(page+1)%6; armed=nil; confirm=nil end
    if page==3 then return saves(key,p) end
    if page==5 then return supply(key,p) end
    if page==4 then return playerMenu(key,p) end
    if page==2 then return prank(key,p,w) end
    if key==3 or key==10 then return "Выбери вкладку" end
    if page==1 and (key==4 or key==5) then return "Нажми на строку, чтобы переключить" end
    if page==1 and key==9 then clear(); return "Модификации выключены" end
    if key==4 then return "Поездка" end
    local id=tostring(w).."/"..tostring(p:GetAddress())
    if mark and mark.id~=id then mark=nil end
    if key~=9 then confirm=nil end
    if key==5 then return "Хост  /  одиночная игра" end
    if page==0 and key==8 and not mark then return "Сначала переместись к автодому" end
    if page==0 and (key==7 or key==8) then
        if not p:IsA(StaticFindObject("/Script/Engine.Character")) or valid(p:GetAttachParentActor()) then
            return "Выйди из транспорта"
        end
        if key==8 then
            if not p:K2_TeleportTo(mark.loc,p:K2_GetActorRotation()) then return "Точка занята" end
            mark=nil
            return "Возврат выполнен"
        end
    end
    local here=pos(p)
    local rv,loc,dist
    for _,a in ipairs(FindAllOf("BP_Vehicle_Winnebago_01_C") or {}) do
        if valid(a) and a:GetWorld():GetAddress()==w then
            local v=pos(a)
            local d=math.sqrt((v.X-here.X)^2+(v.Y-here.Y)^2+(v.Z-here.Z)^2)
            if not dist or d<dist then rv,loc,dist=a,v,d end
        end
    end
    if not rv then confirm=nil; return "Автодом не найден" end
    if page==1 then return tune(key,rv,w) end
    if key==6 then return string.format("До автодома  %.1f м",dist/100) end
    if key==7 then
        local side=rv:GetActorRightVector()
        for _,offset in ipairs({360,-360}) do
            local dst={X=loc.X+offset*side.X,Y=loc.Y+offset*side.Y,Z=loc.Z+160}
            if p:K2_TeleportTo(dst,p:K2_GetActorRotation()) then
                mark={id=id,loc=here}
                return "Ты у автодома  /  можно вернуться назад"
            end
        end
        return "Нет свободного места"
    end
    local token=id.."/"..tostring(rv:GetAddress())
    if not confirm or confirm.token~=token or os.time()>confirm.untilTime then
        confirm={token=token,untilTime=os.time()+4}
        return "Все вышли? Повтори за 4 с"
    end
    confirm=nil
    local vel=rv:GetVelocity()
    if vel.X^2+vel.Y^2+vel.Z^2>2500 then return "Сначала останови автодом" end
    if dist<600 then return "Отойди от машины на 6 м" end
    local yaw=rv:K2_GetActorRotation().Yaw
    loc.Z=loc.Z+180
    if rv:K2_TeleportTo(loc,{Pitch=0,Yaw=yaw,Roll=0}) then return "Проверь положение машины" end
    return "Недостаточно места"
end
local seq=0
local controller,hadMouse,switched
local function mouse(enable)
    if enable then
        for _,pc in ipairs(FindAllOf("PlayerController") or {}) do
            if valid(pc) and pc:IsLocalPlayerController() then controller=pc;break end
        end
        if not valid(controller) then return end
        hadMouse=controller.bShowMouseCursor
        switched=false
        if hadMouse then return end
        controller.bShowMouseCursor=true
        local lib=StaticFindObject("/Script/UMG.Default__WidgetBlueprintLibrary")
        if valid(lib) then
            lib:SetInputMode_UIOnlyEx(controller,nil,0,true)
            switched=true
        end
    else
        local pc=controller
        controller=nil
        if valid(pc) and not hadMouse then
            pc.bShowMouseCursor=false
            if switched then
                local lib=StaticFindObject("/Script/UMG.Default__WidgetBlueprintLibrary")
                if valid(lib) then lib:SetInputMode_GameOnly(pc,true) end
            end
        end
    end
end
local function setMouse(on)
    local ok,e=pcall(mouse,on)
    if not ok then print("[RideMenu] Cursor: "..tostring(e).."\n") end
end
local function readFile(suffix)
    local f=io.open(statusPath..suffix,"r")
    if not f then return "" end
    local v=f:read("*a");f:close()
    return v or ""
end
local function alive()
    return math.abs(os.time()-(tonumber(readFile(".live")) or 0))<=3
end
local function closePanel()
    catalog=false;shown=false;confirm=nil;armed=nil;personal.request=nil
    setMouse(false)
    display("OFF")
end

local function dispatch(i)
    if i==5 and shown then closePanel();return end
    if not shown and i~=5 then return end
    if i>=20 and i<=25 then page=(i-20+5)%6;i=4 end
    local ok,result
    if i==30 then
        catalog=not catalog;confirm=nil;armed=nil;personal.request=nil
        ok=true;result=catalog and "Выбери предмет и укажи количество" or "Меню хоста"
    elseif catalog and i>=1000 then
        ok,result=pcall(grant,math.floor(i/1000),i%1000)
    elseif catalog then return
    else ok,result=pcall(action,i) end
    if not ok then print("[RideMenu] "..tostring(result).."\n");confirm=nil;armed=nil end
    if i==5 and shown then setMouse(true) end
    seq=seq+1
    token=tostring(os.time()).."-"..seq
    local detail=page==3 and tostring(personal.slot) or page==5 and (amounts[quantity].."~"..stock[item][1]) or name
    local status=ok and result or "Ошибка  /  см. UE4SS.log"
    display((catalog and 6 or page).."|"..(page==4 and playerFlags() or flags()).."|"..detail.."|"..status.."|"..token)
    print("[RideMenu] tab="..page.." cmd="..i.." "..status.."\n")
end
local function check()
    if not shown then return end
    if not alive() or (controller and not valid(controller)) then closePanel();return end
    local id,n=readFile(".cmd"):match("^(%d+%-%d+):(%d+)$")
    if id==token then
        local i=tonumber(n)
        if (i>=3 and i<=10) or (i>=20 and i<=25) or i==30 or (catalog and i>=1000 and i<100000) then dispatch(i) end
    end
end
local generation=0
local function poll(gen)
    if not shown or gen~=generation then return end
    local ok,err=pcall(check)
    if not ok then print("[RideMenu] Input: "..tostring(err).."\n");closePanel();return end
    if shown then ExecuteInGameThreadWithDelay(40,function() poll(gen) end) end
end
RegisterKeyBind(Key.F5,function()
    ExecuteInGameThread(function()
        if not alive() then return end
        if catalog then closePanel();return end
        if not shown then
            generation=generation+1
            dispatch(5)
            poll(generation)
        end
        dispatch(30)
    end)
end)
RegisterKeyBind(Key.INS,function()
    ExecuteInGameThread(function()
        if shown and catalog then dispatch(30);return end
        if shown then closePanel();return end
        if not alive() then return end
        generation=generation+1
        dispatch(5)
        poll(generation)
    end)
end)
display("OFF")
print("[RideMenu] v07 Ready INSERT\n")
