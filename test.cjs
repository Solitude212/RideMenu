const fs=require('fs'),f=require('fengari-web')
const mock=`
os.getenv=function() return "." end
local msg,host,flip,x="",true,0,0
io={open=function() return {read=function()return tostring(os.time())end,write=function(_,s) msg=s end,close=function() end} end}
local keys={}
Key={INS=45,F3=3,F4=4,F10=10,F5=5,F6=6,F7=7,F8=8,F9=9}
function RegisterKeyBind(k,fn) keys[k]=fn end
function ExecuteInGameThread(fn) fn() end
function StaticFindObject(s) return s end
local w={IsValid=function()return true end,GetAddress=function() return 99 end,AuthorityGameMode={IsValid=function() return host end}}
local p={IsValid=function()return true end,IsLocalPlayerController=function()return true end,GetWorld=function()return w end,GetAddress=function()return 1 end,IsA=function()return true end,GetAttachParentActor=function()end,K2_GetActorLocation=function()return {X=x,Y=0,Z=0}end,K2_GetActorRotation=function()return {Yaw=20}end,K2_TeleportTo=function(_,v)x=v.X return true end}
p.Pawn=p
local rv=setmetatable({K2_GetActorLocation=function()return {X=1200,Y=0,Z=0}end,GetActorRightVector=function()return {X=0,Y=1}end,GetVelocity=function()return {X=0,Y=0,Z=0}end,K2_TeleportTo=function()flip=flip+1 return true end},{__index=p})

local baseOpen=io.open
local files={}
local cmd=""
io.open=function(path,mode)
 if path:find(".cmd",1,true) then return {read=function()return cmd end,close=function()end} end
 if not path:find(".point",1,true) then return baseOpen(path,mode) end
 if mode=="r" and not files[path] then return nil end
 return {close=function()end,write=function(_,tag,_,coords) files[path]={tag,coords} end,
 read=function(_,fmt) if fmt=="*l" then return files[path][1] end
 local t={};for v in files[path][2]:gmatch("%S+") do t[#t+1]=tonumber(v) end;return table.unpack(t) end}
end
local calls={}
local gm=w.AuthorityGameMode
gm.SaveGame=p; gm.IsA=p.IsA
local saved,restored=0,0
gm.SaveSession=function()saved=saved+1 end
gm.RestartFromCheckpoint=function(_,cp)restored=cp end
w.GameState=setmetatable({GetCurrentCheckpoint=function()return 4 end,GetSessionName=function()return {ToString=function()return "session" end}end},{__index=p})
w.GetFName=function()return {ToString=function()return "map" end}end
p.CharacterMovement={IsMovingOnGround=function()return true end,StopMovementImmediately=function()end}
local damageCB;function RegisterHook(_,fn) damageCB=fn end
p.bCanBeDamaged=true
p.ForceNetUpdate=function()end
p.Invulnerable=false
p.DeathDamageThreshold=4
p.CurrentDamage={{Value=2},Empty=function(t)for i=#t,1,-1 do t[i]=nil end end}
local updates=0
p.OnRep_CurrentDamage=function()updates=updates+1 end
w.GameState.EpiPen=1; w.GameState.Parts=3
p.Server_UpdateEpiPenCount=function(_,n)w.GameState.EpiPen=w.GameState.EpiPen+n end
p.Server_UpdatePartsCount=function(_,n)w.GameState.Parts=w.GameState.Parts+n end
p.GetActorForwardVector=function() return {X=1,Y=0,Z=0} end
local spawned=0
local mode=false
function StaticFindObject(path) if path:find("WidgetBlueprintLibrary") then return {IsValid=function()return true end,SetInputMode_UIOnlyEx=function()mode=true end,SetInputMode_GameOnly=function()mode=false end} end return {IsValid=function()return true end,path=path} end
w.SpawnActor=function(_,class,loc) assert(class.path:find("BP_Interactable_")); spawned=spawned+1;return p end
p.SetActorHiddenInGame=function(_,v)p.bHidden=v end

function ExecuteInGameThreadWithDelay(ms,fn) calls[ms]=fn end
local rope=setmetatable({MaxRopeLength=2000},{__index=p})
local winch=setmetatable({TargetSpeed=30,GetWinchRope=function()return rope end},{__index=p})
rv.BP_Winch=setmetatable({ChildActor=winch},{__index=p})
rv.bCanBeDamaged=true; rv.CurrentShieldHealth=2; rv.BaseShieldHealth=5; rv.ImpactForceThreshold=10;rv.DestroyedDamageThreshold=7; rv.ActiveBoost=1; rv.OnRep_ActiveBoost=function()end
p.GetActorRightVector=rv.GetActorRightVector;p.PlayerState=p; p.CustomTimeDilation=1; p.IsDead=function(a)return a.dead or false end
p.Server_Ragdoll=function(a,v)a.IsRagdoll=v end
local friend=setmetatable({IsLocalPlayerController=function()return false end,GetAddress=function()return 2 end,
GetPlayerName=function()return {ToString=function()return 'Друг' end}end,
K2_TeleportTo=function(a,v)a.dst=v return true end,
CharacterMovement={StopMovementImmediately=function()end},
DeathDamageThreshold=10,AcceptedDamageTypes={GameplayTags={{TagName={ToString=function()return 'Fall' end}}}},
Server_TakePlayerDamage=function(a,b,d,k)assert(k and a==b and next(d));a.dead=true end},{__index=p})
friend.Pawn=friend;friend.PlayerState=friend
function FindAllOf(s) if s=="PlayerController" then return {friend,p} end return {rv} end

`
const tests=`
local openCatalog=keys[5];keys[5]=keys[45]
for i=3,25 do if i~=5 then keys[i]=function()
 if not shown then return end
 cmd=token..":"..i;calls[40]()
end end end
keys[45]() assert(mode and p.bShowMouseCursor)
keys[25]() assert(page==5 and msg:match("^5|"),msg)
calls[40]() assert(page==5)
keys[20]() assert(page==0)
keys[45]() assert(not mode and not p.bShowMouseCursor)
keys[7]() assert(x==0)
keys[5]() keys[6]() assert(msg:find("12.0",1,true),msg)
keys[7]() assert(x==1200,msg)
keys[8]() assert(x==0,msg)
keys[9]() assert(flip==0)
keys[9]() assert(flip==1,msg)
keys[4]() keys[6]() assert(not rv.bCanBeDamaged and rv.CurrentShieldHealth==5,msg)
keys[7]() assert(rv.ActiveBoost==1.75,msg)
rv.ActiveBoost=1;calls[300]() assert(rv.ActiveBoost==1.75)
keys[8]() assert(rope.MaxRopeLength==6000 and winch.TargetSpeed==60,msg)
keys[9]() assert(rv.CurrentShieldHealth==2 and rv.DestroyedDamageThreshold==7 and rv.bCanBeDamaged and rv.ActiveBoost==1 and winch.TargetSpeed==30 and rope.MaxRopeLength==2000,msg)
keys[4]() keys[7]() assert(p.IsRagdoll,msg) calls[1800]() assert(not p.IsRagdoll)
keys[10]() keys[6]() assert(not friend.dst,msg) keys[6]() assert(friend.dst.Y==160,msg)
keys[7]() keys[7]() assert(friend.IsRagdoll,msg) calls[1800]() assert(not friend.IsRagdoll)
keys[8]() keys[8]() assert(friend.CustomTimeDilation==0.12,msg) calls[1200]() assert(friend.CustomTimeDilation==1)
keys[3]() keys[3]() assert(friend.dst.Z==150000,msg) calls[750]() assert(friend.dst.Z==0,msg)
keys[9]() assert(not friend.dead) keys[9]() assert(friend.dead,msg)
keys[4]()
keys[6]() assert(saved==0,msg) keys[6]() assert(saved==1,msg)
keys[7]() assert(restored==0,msg) keys[7]() assert(restored==4,msg)
x=42;keys[8]() assert(next(files),msg)
x=70;keys[8]() keys[9]() assert(x==42,msg)
keys[10]() x=5;keys[9]() assert(x==5,msg)
keys[8]() x=1;keys[9]() assert(x==5,msg)
keys[4]() keys[6]() assert(not p.Invulnerable and not p.bCanBeDamaged,msg)
assert(p.CurrentDamage[1].Value==0 and updates==1 and p.DeathDamageThreshold>4)
p.CurrentDamage[1]={Value=6}
for i=1,900 do calls[50]() end
assert(p.CurrentDamage[1].Value==0 and updates==2 and p.DeathDamageThreshold==100000)
p.CurrentDamage[1].Value=9;damageCB({get=function()return p end});assert(p.CurrentDamage[1].Value==0)
keys[6]() assert(p.DeathDamageThreshold==4) keys[6]() assert(p.DeathDamageThreshold==100000)
keys[7]() assert(p.bHidden,msg)
keys[8]() assert(not p.bHidden and not p.Invulnerable and p.bCanBeDamaged,msg)
assert(p.DeathDamageThreshold==4)
keys[4]() keys[6]() keys[7]() assert(w.GameState.EpiPen==2 and w.GameState.Parts==4,msg)
keys[10]() keys[6]() keys[7]() assert(w.GameState.EpiPen==7 and w.GameState.Parts==9,msg)
for n=1,5 do keys[8]() keys[9]() assert(spawned==n,msg) end
host=false;keys[6]() keys[7]() keys[9]() assert(w.GameState.Parts==9 and w.GameState.EpiPen==7 and spawned==5)
host=true
keys[4]() x=0
host=false
keys[7]() keys[9]() keys[9]() assert(x==0 and flip==1)
keys[5]() assert(msg=="OFF")
host=true
openCatalog() assert(catalog and shown)
cmd=token..":1025";calls[40]() assert(w.GameState.EpiPen==32,msg)
cmd=token..":2017";calls[40]() assert(w.GameState.Parts==26,msg)
cmd=token..":3003";calls[40]() calls[110]() calls[110]() assert(spawned==8,msg)
openCatalog() assert(not shown)
`
try{f.load(mock+fs.readFileSync('main.lua','utf8')+tests)();console.log('PASS')}catch(e){console.error(String(e));process.exitCode=1}




