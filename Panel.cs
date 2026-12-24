using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Globalization;

[assembly: System.Reflection.AssemblyVersion("1.0.1.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.0.1.0")]
[assembly: System.Reflection.AssemblyInformationalVersion("1.0.1")]
class PanelRV : Form {
 [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
 [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h,out Rectangle rect);
 [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr hwnd,IntPtr after,int x,int y,int width,int height,uint flags);
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 protected override bool ShowWithoutActivation {get{return true;}}
 protected override CreateParams CreateParams {get{var c=base.CreateParams;c.ExStyle|=0x08080080;return c;}}
 const int W=516;
 const int ink=0x101923,cream=0xFFF2D5,gold=0xFFB45A,mint=0x66E2BF,muted=0xA5B5C5,white=0xF5F7FA,red=0xFF8D7D;
 static Color C(int c){return Color.FromArgb(255,(c>>16)&255,(c>>8)&255,c&255);}
 static GraphicsPath Round(float x,float y,float w,float h,float r){
   GraphicsPath p=new GraphicsPath();float d=r*2;
   p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);
   p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();return p;
 }
 Graphics g;
 void box(int c,float x,float y,float w,float h,float r=0){
   using(var b=new SolidBrush(C(c))){if(r==0)g.FillRectangle(b,x,y,w,h);else using(var p=Round(x,y,w,h,r))g.FillPath(b,p);}
 }
 void edge(int c,float x,float y,float w,float h,float r){
   using(var p=Round(x,y,w,h,r))using(var pen=new Pen(C(c),1))g.DrawPath(pen,p);
 }
 void dot(int c,float x,float y,float r){using(var b=new SolidBrush(C(c)))g.FillEllipse(b,x-r,y-r,r*2,r*2);}
 PointF[] pts(float[] a){var p=new PointF[a.Length/2];for(int i=0;i<p.Length;i++)p[i]=new PointF(a[2*i],a[2*i+1]);return p;}
 void poly(int c,params float[] a){using(var b=new SolidBrush(C(c)))g.FillPolygon(b,pts(a));}
 void line(int c,float w,params float[] a){using(var pen=new Pen(C(c),w)){pen.LineJoin=LineJoin.Round;pen.StartCap=pen.EndCap=LineCap.Round;g.DrawLines(pen,pts(a));}}
 void text(string s,int c,float x,float y,float width,float size,bool bold=false,int align=0,string face="Segoe UI"){
   using(var f=new Font(face,size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
   using(var brush=new SolidBrush(C(c)))using(var sf=new StringFormat()){
     sf.Alignment=(StringAlignment)align;sf.LineAlignment=StringAlignment.Center;sf.FormatFlags=StringFormatFlags.NoWrap;
     sf.Trimming=StringTrimming.EllipsisCharacter;g.DrawString(s,f,brush,new RectangleF(x,y-size,width,size*2),sf);
   }
 }
 void pine(int col,float x,float y,float h){
   box(col,x-h*.018f,y-h*.8f,h*.036f,h*.8f);
   for(int i=0;i<5;i++){float a=y-h+i*h*.132f,b=h*(.077f+i*.029f);
     poly(col,x,a,x-b,a+.31f*h,x,a+.247f*h,x+b,a+.31f*h);}
 }
 void van(){
   var save=g.Save();g.TranslateTransform(312,42);g.RotateTransform(-3);
   int dark=0x172033,shade=0xC48A65,glass=0x253649;
   box(dark,-3,43,129,13,4);box(shade,4,0,93,48,4);
   box(cream,1,0,96,45,3);box(cream,70,0,44,13,3);
   box(shade,18,-4,24,4,1);box(cream,17,-6,26,3,1);
   box(shade,62,-5,17,6,2);box(cream,61,-6,19,3,1);
   poly(cream,88,10,105,10,114,29,125,33,126,46,88,46);
   box(0xEA7040,1,30,95,7);box(0x994438,1,38,95,3);
   poly(0xEA7040,75,30,84,20,94,20,85,31);
   box(dark,6,7,34,17,2);box(glass,8,9,30,13);
   box(dark,62,7,22,17,2);box(glass,64,9,18,13);
   box(0x4F6065,8,9,30,3);box(0x4F6065,64,9,18,3);
   box(cream,24,7,2,17);box(dark,44,6,15,38,1);box(0xFBD9A4,45,7,13,36,1);
   box(glass,47,9,9,15,1);box(dark,54,28,3,2);
   poly(glass,92,15,104,15,111,29,92,29);line(0x708183,1,103,17,108,27);
   box(0xEE8642,93,32,31,3);box(shade,1,43,122,4);box(dark,120,45,10,4,1);
   box(0xFFFAD6,121,36,5,5,1);box(red,0,36,3,6);box(dark,109,23,4,8,1);
   for(int i=0;i<2;i++){int x=i==0?22:104;dot(dark,x,48,11);dot(0x485060,x,48,6);dot(cream,x,48,4);dot(dark,x,48,2);}
   g.Restore(save);
 }
 void banner(){
   using(var sky=new LinearGradientBrush(new Point(0,0),new Point(0,116),C(0x934260),C(0xFFCB70))){
     sky.InterpolationColors=new ColorBlend{Colors=new[]{C(0x854561),C(0xF88054),C(0xFFD486)},Positions=new[]{0f,.55f,1f}};
     g.FillRectangle(sky,0,0,W,116);
   }
   dot(0xFFE498,396,49,36);
   box(0xFBA761,349,54,87,2);box(0xFCA860,351,61,85,3);box(0xFDB566,352,70,90,4);
   box(0xFFAF78,239,32,66,2,1);box(0xFFAF78,263,28,26,2,1);box(0xFFC181,433,37,63,2,1);
   poly(0xBC5D55,120,100,252,34,286,52,313,39,351,60,374,51,405,72,476,29,516,45,516,112,120,112);
   poly(0x753E52,130,103,251,56,268,62,299,46,323,62,340,57,403,89,477,47,516,49,516,110);
   poly(0x3D3148,132,80,218,37,271,70,313,59,415,96,483,55,516,68,516,110,130,110);
   var rnd=new Random(78);
   for(int x=200;x<525;x+=6)pine(0x282738,x,103,13+rnd.Next(20)+(x>446?(x-447)/2:0));
   poly(ink,0,85,177,77,283,89,340,96,430,90,516,86,516,119,0,119);
   for(int i=0;i<9;i++)pine(ink,204+i*12,103,28+rnd.Next(54));
   pine(ink,488,100,100);pine(ink,510,97,68);pine(ink,464,95,52);
   line(0x402C3A,1.6f,314,23,318,25,322,22);line(0x402C3A,1.3f,326,17,329,19,332,16);
   van();
   using(var fade=new LinearGradientBrush(new Point(0,0),new Point(311,0),C(ink),Color.FromArgb(0,C(ink)))){
     fade.InterpolationColors=new ColorBlend{Colors=new[]{C(ink),Color.FromArgb(246,C(ink)),Color.FromArgb(0,C(ink))},Positions=new[]{0f,.5f,1f}};
     g.FillRectangle(fade,0,0,310,116);
   }
   var state=g.Save();g.TranslateTransform(25,15);using(var shear=new Matrix(1,0,-.19f,1,0,0))g.MultiplyTransform(shear);
   text("RIDE",cream,4,31,220,50,true,0,"Arial Black");
   for(int i=0;i<3;i++){int x=157+i*13;box(new[]{0xFA6542,0xFF9349,0xFFD372}[i],x,13,8,37);}
   g.Restore(state);
   text("М Е Н Ю   Х О С Т А",gold,24,87,160,12,true);
   text("v1.0.1",muted,172,87,62,13,true,0,"Consolas");
   text("Клик по клавише — сменить бинд",muted,24,106,285,12);
 }
 void icon(int i,int x,int y,int c){
   var s=g.Save();g.TranslateTransform(x-12,y-12);
   switch(i){
    case 0:line(c,2,6,18,17,18,20,15,17,12,7,12,4,9,7,6,17,6);dot(c,18,6,3);dot(c,5,18,3);break;
    case 1:line(c,2,4,17,2,17,2,5,15,5,15,8,18,8,22,14,22,17,20,17);line(c,2,9,17,15,17);dot(c,6,18,2.6f);dot(c,18,18,2.6f);box(c,5,8,6,4,1);line(c,1.5f,15,8,15,13,21,13);break;
    case 2:line(c,2,3,5,8,8,16,8,21,5,21,14,18,19,12,22,6,19,3,14,3,5);line(c,2,7,12,9,13);line(c,2,17,12,15,13);line(c,1.6f,9,16,12,17,15,16);break;
    case 3:line(c,2,3,3,17,3,21,7,21,21,3,21,3,3);line(c,1.8f,7,4,7,10,16,10,16,4);line(c,1.8f,7,20,7,14,17,14,17,20);break;
    case 4:using(var p=new Pen(C(c),2))g.DrawEllipse(p,7,2,10,10);line(c,2,3,21,4,17,8,15,16,15,20,17,21,21);break;
    case 5:line(c,2,2,7,12,2,22,7,22,17,12,22,2,17,2,7,12,12,22,7);line(c,2,12,12,12,22);line(c,1.6f,7,5,17,10);break;
   }g.Restore(s);
 }
 void cap(string key,int x,int y,int c){
   box(0x0D151E,x,y-12,46,29,7);box(0x293745,x,y-13,46,27,7);edge(0x43505D,x+.5f,y-12.5f,45,26,6);
   text(key,c,x,y+1,46,key.Length>3?13:15,true,1,"Consolas");
 }
 string[] tabs={"Поездка","Автодом","Тролл","Сейвы","Игрок"};
 int page,H;string[] fields,items,values,keys;string msg="";
 class Entry{
    public string name,art; public int cat;
    public Entry(string n,string a,int c){name=n;art=a;cat=c;}
 }
 static Entry[] db={
 new Entry("Эпинефрин","med",0),
new Entry("Скрап","parts",0),
new Entry("Бургер","burger",0),
new Entry("Бургеры","burger",0),
new Entry("Кофе","cup",0),
new Entry("Банан","banana",0),
new Entry("Кокос","coco",0),
new Entry("Половинка кокоса","coco",0),
new Entry("Кокосовый сок","coco",0),
new Entry("Наггетсы","can",0),
new Entry("Антидот","med",0),
new Entry("Лосьон","bottle",0),
new Entry("Пустой стакан","cup",0),
new Entry("Скорлупа","coco",0),
new Entry("Пустая бутылка","bottle",0),
new Entry("Бутылка II","bottle",0),
new Entry("Колесо","tire",1),
new Entry("Ремкомплект","case",1),
new Entry("Дрель","drill",1),
new Entry("Моторное масло","can",1),
new Entry("Турботопливо","can",1),
new Entry("Цепь для колёс","chain",1),
new Entry("Пульт лебёдки","remote",1),
new Entry("Опора лебёдки","pole",1),
new Entry("Переворот RV","jack",1),
new Entry("Домкрат","jack",1),
new Entry("Сварочный аппарат","case",1),
new Entry("Лестница","ladder",1),
new Entry("Доска","wood",1),
new Entry("Большая доска","wood",1),
new Entry("Рампа","ramp",1),
new Entry("Бочка масла","barrel",1),
new Entry("Бочка","barrel",1),
new Entry("Блок","block",1),
new Entry("Ящик","crate",1),
new Entry("Валун","rock",1),
new Entry("Карта","map",2),
new Entry("Руководство","book",2),
new Entry("Огнетушитель","ext",2),
new Entry("Спрей от медведей","bottle",2),
new Entry("Воздушные шары","balloon",2),
new Entry("Набор шаров","balloon",2),
new Entry("Рация","remote",2),
new Entry("Гриль","grill",2),
new Entry("Разовый гриль","grill",2),
new Entry("Сигнальный огонь","flare",2),
new Entry("Ракетница","drill",2),
new Entry("Гвоздомёт","drill",2),
new Entry("Гвозди","parts",2),
new Entry("Мачете","blade",2),
new Entry("Гарпун","pole",2),
new Entry("Фейерверк","rocket",2),
new Entry("Динамит","sticks",2),
new Entry("Заряд с пультом","sticks",2),
new Entry("Детонатор","remote",2),
new Entry("Катушка","coil",2),
new Entry("Нитроглицерин","bottle",2),
new Entry("Сундук","crate",2),
new Entry("Билет","ticket",2),
new Entry("Снежок","snow",3),
new Entry("Камешек","rock",3),
new Entry("Ракетка","paddle",3),
new Entry("Волейбольный мяч","ball",3),
new Entry("Дротик","dart",3),
new Entry("Мишень","target",3),
new Entry("Сумка для гольфа","bag",3),
new Entry("Мяч для гольфа","ball",3),
new Entry("Клюшка","club",3),
new Entry("Драйвер","club",3),
new Entry("Ведж","club",3),
new Entry("Паттер","club",3),
new Entry("Айрон 5","club",3),
new Entry("Айрон 7","club",3),
new Entry("Клюшка Эмиля","club",3),
new Entry("Флаг","flag",3),
new Entry("Шезлонг","chair",3),
new Entry("Куб льда","block",3),
new Entry("Большое колесо","tire",3),
new Entry("Лодка","boat",3),
new Entry("Лодка II","boat",3),
new Entry("Ракетное кресло","chair",3),
 };
 int category=0,offset=0,choice=0;
 bool typing=false,replace=true;
 string number="1";
 string[] groups={"Все","Запасы","Автодом","Поход","Досуг"};
 int[] filtered(){return Array.FindAll(BuildIndex(),i=>category==0||db[i].cat==category-1);}
 int[] BuildIndex(){int[] a=new int[db.Length];for(int i=0;i<a.Length;i++)a[i]=i;return a;}
 int qty(){int n;return int.TryParse(number,out n)?n:0;}
 int maxQty(){return choice<2?999:20;}
 void art(int n,int x,int y){
   var state=g.Save();g.TranslateTransform(x,y);g.RotateTransform(-9);
   int a=new[]{0xFF955A,0x61D8C0,0xF7BD51,0x86BEFF,0xED7D81,0xAE94EF}[n%6],b=cream,d=0x37485B,k=0x141F2C;
   switch(db[n].art){
    case "med":g.RotateTransform(-33);box(b,-18,-7,32,14,3);box(a,-18,-7,9,14,2);box(mint,12,-6,6,12,2);box(b,18,-1,7,2);box(red,-5,-2,11,4);box(red,-2,-5,5,10);break;
    case "parts":poly(0x7295AF,-21,7,-7,-15,19,-7,5,15);line(b,2,-20,7,5,15,19,-7);for(int j=0;j<3;j++){int xx=j*12-14;box(j==1?gold:mint,xx,-11,8,19,2);dot(k,xx+4,-7,2);}break;
    case "burger":if(n==3)box(red,-22,-14,44,30,5);dot(gold,0,1,16);box(k,-18,0,36,6,3);box(0x8ECE69,-18,-3,36,4,2);poly(0xFFDB48,-16,5,16,5,5,10);box(a,-16,9,32,6,3);dot(b,0,-10,1.2f);dot(b,-7,-7,1.2f);dot(b,6,-6,1.2f);break;
    case "cup":poly(b,-12,-11,12,-11,8,15,-8,15);box(a,-10,-5,20,13);box(0x945B47,-14,-14,28,5,2);dot(b,0,1,4);break;
    case "banana":line(0xFFCF49,10,-17,-4,-12,7,2,12,14,6,18,-8);line(b,3,18,-9,16,-16);break;
    case "coco":dot(0x956048,0,1,15);if(n!=6){box(0x1C2C3A,-16,-16,32,13);box(b,-16,-6,32,6,3);if(n==8)line(mint,3,5,-3,9,-15,15,-15);}else{dot(k,-4,-5,2);dot(k,3,-7,2);dot(k,1,-1,2);}break;
    case "can":case "barrel":case "ext":case "bottle":
     box(a,-11,-10,22,26,4);box(b,-11,-1,22,9,1);box(a,-5,-15,10,7,2);box(b,-6,-17,12,4,1);box(d,-4,2,8,2);
     if(db[n].art=="barrel"||n==9){box(a,-12,-15,24,7,2);for(int j=-14;j<=14;j+=14)box(d,-13,j,26,3,1);}
     if(db[n].art=="ext")line(b,3,-9,-16,12,-16,17,3);break;
    case "tire":case "coil":case "target":case "ball":case "snow":
     dot(db[n].art=="tire"?k:b,0,0,18);dot(db[n].art=="snow"?0xC4EAFF:a,0,0,13);dot(b,0,0,9);
     if(db[n].art!="snow")dot(d,0,0,5);break;
    case "drill":box(d,-7,-2,11,19,3);box(a,-17,-13,26,17,4);box(b,9,-10,7,11,1);box(muted,15,-6,9,3);box(k,-13,-8,8,3);break;
    case "case":case "bag":edge(b,-7,-15,14,10,2);box(a,-18,-10,36,24,4);box(d,-18,-1,36,4);box(b,-3,-2,6,7,1);break;
    case "chain":for(int j=-12;j<=12;j+=8)edge(b,j-6,j/2-4,13,10,4);break;
    case "remote":line(b,3,-6,0,-6,-19);box(a,-10,-11,20,28,4);box(k,-7,-8,14,9,2);dot(b,-4,7,2);dot(red,4,7,2);break;
    case "ladder":case "wood":case "ramp":case "chair":g.RotateTransform(37);for(int j=-12;j<15;j+=8)box(b,-10,j,20,4);box(a,-12,-17,6,35);box(a,6,-17,6,35);break;
    case "crate":case "block":case "rock":poly(a,-16,-8,1,-16,17,-9,17,10,0,17,-16,9);poly(b,-16,-8,1,-16,17,-9,0,-1);poly(0x697686,0,-1,17,-9,17,10,0,17);if(db[n].art=="crate")line(k,2,-14,7,-3,1,-13,-4,-3,12);break;
    case "map":case "book":case "ticket":box(b,-17,-12,34,24,2);box(a,-14,-10,12,20);line(d,2,2,-6,12,-6);line(d,2,2,0,12,0);line(d,2,2,6,8,6);break;
    case "balloon":for(int j=-1;j<2;j++){line(b,1,j*12,-5,0,18);dot(j==1?red:j==0?mint:a,j*12,-10+6*Math.Abs(j),9);}break;
    case "grill":line(b,3,-10,16,0,0,10,16);dot(a,0,-3,14);box(0x1C2C3A,-15,-18,30,14);box(b,-18,-5,36,3);break;
    case "sticks":for(int j=-1;j<=1;j++)box(red,j*9-4,-12,8,28,3);box(gold,-14,-4,28,7);line(b,2,0,-12,2,-18,8,-19);break;
    case "boat":poly(a,-22,0,22,0,13,11,-11,11);poly(b,-1,-18,-1,-2,13,-2);line(mint,2,-20,16,18,16);break;
    case "jack":line(a,4,-14,11,0,-12,14,11,-14,11);box(b,-8,-15,16,4);break;
    case "flag":line(b,3,-8,-17,-8,17);poly(a,-7,-17,17,-10,-7,-3);break;
    default:
     g.RotateTransform(43);line(b,4,0,-14,0,17);box(a,-4,7,8,12,2);
     if(db[n].art=="club")box(a,-3,-18,17,8,3);
     else if(db[n].art=="paddle")dot(a,0,-8,11);
     else poly(a,-7,-6,0,-21,7,-6,5,5,-5,5);break;
   }
   g.Restore(state);
 }
 void drawCatalog(){
   int[] list=filtered();
   grip(333,26);text("Снаряжение",cream,18,29,280,25,true);
   text(db.Length+" предмет",muted,204,31,140,14);
   box(0x263847,374,12,124,35,8);text("F5   Скрыть",cream,374,29,124,14,true,1);
   for(int i=0;i<5;i++){
     bool on=category==i;box(on?gold:0x1D2C3B,15+i*98,61,94,34,8);
     text(groups[i],on?ink:white,15+i*98,78,94,14,true,1);
   }
   for(int j=0;j<9 && j+offset<list.Length;j++){
     int n=list[offset+j],x=15+(j%3)*163,y=108+(j/3)*94;
     box(n==choice?0x353235:0x1C2C3A,x,y,157,88,11);
     if(n==choice){edge(gold,x+.5f,y+.5f,156,87,11);dot(gold,x+139,y+15,7);line(ink,2,x+136,y+15,x+139,y+18,x+143,y+12);}
     art(n,x+78,y+32);
     text(db[n].name,n==choice?gold:white,x+2,y+68,153,db[n].name.Length>17?12:14,true,1);
   }
   for(int i=0;i<2;i++){int x=15+i*388;box(0x233442,x,397,95,32,8);text(i==0?"← Назад":"Дальше →",white,x,412,95,14,true,1);}
   text((offset/9+1)+"   /   "+((list.Length+8)/9),muted,150,413,216,15,true,1);
   text(db[choice].name,cream,15,456,337,18,true);
   text("До "+maxQty()+" шт.",muted,350,456,146,14,false,2);
   box(0x223443,15,478,189,48,10);box(ink,62,482,95,40,7);if(typing)edge(gold,62,482,95,40,7);
   text("−",gold,15,500,47,22,true,1);text(number+(typing?"|":""),white,62,502,95,20,true,1,"Consolas");text("+",gold,157,500,47,21,true,1);
   box(gold,215,478,283,48,10);text("Выдать   ×"+qty(),ink,215,502,283,18,true,1);
   text(notice!=""?notice:fields[3],mint,14,552,488,15,true,1);
   text("←   Меню",cream,15,597,130,14,true);
   text("Нажми на число для ввода",muted,162,597,333,14,false,2);
 }
 int catHit(int x,int y){
    if(y<54&&x>=374)return 5;
    if(y>=61&&y<95&&x>=15&&x<505)return 200+(x-15)/98;
    if(y>=108&&y<390&&x>=15&&x<504)return 210+(y-108)/94*3+(x-15)/163;
    if(y>=397&&y<=429)return x<111?220:x>=403?221:-1;
    if(y>=478&&y<527)return x<62?222:x<157?223:x<205?224:x>=215?225:-1;
    if(y>=574&&x<146)return 30;
    return -1;
 }
 void catAction(int h){
    notice="";typing=h==223;replace=true;
    int[] list=filtered();
    if(h==5||h==30){command(h);return;}
    if(h>=200&&h<205){category=h-200;offset=0;choice=filtered()[0];slide.Restart();}
    if(h>=210&&h<=218 && offset+h-210<list.Length)choice=list[offset+h-210];
    if(h==220||h==221){int pages=(list.Length+8)/9;offset=9*((offset/9+(h==220?-1:1)+pages)%pages);choice=list[offset];slide.Restart();}
    if(h==222||h==224)number=Math.Max(1,Math.Min(maxQty(),qty()+(h==222?-1:1))).ToString();
    if(h==225){typing=false;replace=true;
      if(qty()<1||qty()>maxQty()){notice="Введи от 1 до "+maxQty();refreshPanel();return;}
      command((choice+1)*1000+qty());return;
    }
    if(h!=223 && qty()>maxQty())number="1";
    refreshPanel();
 }
 void catKey(int k){
    if(k==27){if(typing){typing=false;refreshPanel();}else command(5);return;}
    if(k==37||k==39){catAction(k==37?220:221);return;}
    if(k==13){catAction(225);return;}
    if(k==8){typing=true;replace=false;if(number.Length>0)number=number.Substring(0,number.Length-1);}
    if(k>=96&&k<=105)k-=48;
    if(k>=48&&k<=57){if(!typing||replace)number="";typing=true;replace=false;if(number.Length<3)number+=(char)k;}
    refreshPanel();
 }
 Stopwatch slide=new Stopwatch(),glow=new Stopwatch(),flip=new Stopwatch();
 string oldFlags="";

 void parse(string value){
   oldFlags=fields==null?"":fields[1];msg=value;fields=value.Split('|');
   token=fields.Length==5?fields[4]:"";
   if(fields.Length<4 || !int.TryParse(fields[0],out page) || page<0 || page==5 || page>6){
     fields=new string[]{"0","000","",value};page=0;
   }
   if(page==previous && (page==1||page==4) && fields[1]!=oldFlags)flip.Restart();
   if(previous!=page){flip.Stop();slide.Restart();typing=false;previous=page;}
   if(page==6){H=625;return;}
   keys=new[]{"F6","F7","F8","F9","F10"};values=new string[6];
   switch(page){
    case 1:items=new[]{"Бессмертие автодома","Бесконечное топливо","Суперлебёдка","Сбросить настройки"};break;
    case 2:items=new[]{"Игрок","Телепорт ко мне","Снежок","Имитация лага","Убить персонажа","За карту и обратно"};
      keys=new[]{"F10","F6","F7","F8","F9","F3"};values[0]=fields[2];values[2]="1,8 с";values[3]="1,2 с";break;
    case 3:items=new[]{"Сохранить сессию","Вся группа к чекпоинту","Записать точку","Перейти к точке","Сменить точку"};
      values[0]=values[1]="дважды";values[2]=values[3]="№ "+fields[2];values[4]=fields[2]+" / 3";break;
    case 4:items=new[]{"God Mode","Vanish","Выключить оба режима"};break;
    default:items=new[]{"Расстояние до автодома","К автодому","Вернуться назад","Поставить на колёса"};values[3]="дважды";break;
   }
   H=204+items.Length*49+107;
 }
 void paint(Graphics canvas){
   g=canvas;g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
   box(ink,0,0,W,H);if(page==6){drawCatalog();return;}banner();grip(244,15);box(ink,361,93,135,24,9);text("F5  Каталог",gold,361,105,135,14,true,1);
   for(int i=0;i<tabs.Length;i++){
      int x=13+i*98;bool on=i==page;
      if(on){box(gold,x,119,96,65,12);}
      icon(i,x+48,139,on?ink:muted);text(tabs[i],on?ink:muted,x,167,96,14,true,1);
   }
   box(0x192632,14,198,W-28,items.Length*49,14);
   for(int i=0;i<items.Length;i++){
     int y=222+i*49;
     bool warning=page==2 && i>=4;
     if(i>0)line(0x2C3946,1,30,y-24,486,y-24);
     cap(binding(rowCode(i)),29,y,bind==rowCode(i)?gold:warning?red:cream);
     text(items[i],warning?red:white,88,y,values[i]==null?389:page==2&&i==0?100:275,17,true);
     if((page==1&&i<3)||(page==4&&i<2)){
       bool on=fields[1].Length>i&&fields[1][i]=='1';
       text(on?"ВКЛ":"ВЫКЛ",on?mint:muted,363,y,64,12,true,2);
       box(on?mint:0x425263,440,y-11,44,23,11.5f);dot(on?ink:white,on?472:452,y+.5f,8);
     }else if(values[i]!=null){
       bool hint=values[i]=="дважды";
       text(values[i],hint?muted:gold,207,y,278,hint?14:16,!hint,2);
     }
   }
   int tail=H-100;
   string status=notice!=""?notice:fields[3];string low=status.ToLowerInvariant();
   bool caution=low.Contains("повтор")||low.Contains("ещё раз")||low.Contains("риск");
   bool error=low.Contains("ошиб")||low.Contains("не удалось")||low.Contains("не найден")||low.Contains("занят");
   int accent=error?red:caution?gold:mint;
   box(error?0x37262B:caution?0x342B22:0x142E31,14,tail,488,52,12);
   dot(accent,37,tail+26,10);
   if(caution||error)text("!",ink,26,tail+26,22,16,true,1);
   else {dot(ink,37,tail+22,1.4f);line(ink,2,37,tail+26,37,tail+31);}
   using(var f=new Font("Segoe UI",15,FontStyle.Regular,GraphicsUnit.Pixel))
   using(var b=new SolidBrush(C(accent)))using(var fmt=new StringFormat()){
     fmt.LineAlignment=StringAlignment.Center;fmt.Trimming=StringTrimming.EllipsisCharacter;
     g.DrawString(status,f,b,new RectangleF(56,tail+3,433,46),fmt);
   }
   cap(binding(4),23,H-25,bind==4?gold:cream);
   text("Вкладка",muted,77,H-25,110,14,true);
   text("Сбросить бинды",muted,196,H-25,166,14,true,1);
   text("INS",gold,378,H-24,40,15,true,0,"Consolas");text("Скрыть",white,421,H-25,88,14,true);
   edge(0x394551,.5f,.5f,W-1,H-1,17);
 }
 Bitmap pic;
 void render(float scale){
   using(var hi=new Bitmap(W*2,H*2)){
     using(var gr=Graphics.FromImage(hi)){gr.ScaleTransform(2,2);paint(gr);}
     var b=new Bitmap((int)(W*scale),(int)(H*scale));
     using(var gr=Graphics.FromImage(b)){
       gr.InterpolationMode=InterpolationMode.HighQualityBicubic;gr.PixelOffsetMode=PixelOffsetMode.Half;
       using(var path=Round(0,0,b.Width,b.Height,17*scale))gr.SetClip(path);
       gr.DrawImage(hi,0,0,b.Width,b.Height);
     }
     var old=pic;pic=b;if(old!=null)old.Dispose();
   }
 }
 [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
 protected override void WndProc(ref Message m){
   if(m.Msg==0x21){m.Result=new IntPtr(3);return;}
   base.WndProc(ref m);
 }
 int[,] map=new int[6,11];
 int bind=-1,hover=-1,previous=-1;
 string notice="",token="",sent="";
 string settings=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Ride","Saved","RideMenu.binds");
 static int[] permitted=Allowed();
 static int[] Allowed(){
   var codes=new System.Collections.Generic.List<int>();
   for(int k=65;k<=90;k++)codes.Add(k);
   for(int k=48;k<=57;k++)codes.Add(k);
   for(int k=96;k<=105;k++)codes.Add(k);
   for(int k=112;k<=123;k++)codes.Add(k);
   codes.AddRange(new int[]{8,9,13,32,33,34,35,36,37,38,39,40,46,27});
   return codes.ToArray();
 }
 string label(int k){
   if(k>=112 && k<=123)return "F"+(k-111);
   if(k>=96&&k<=105)return "N"+(k-96);
   switch(k){
    case 8:return "BS";case 9:return "TAB";case 13:return "ENT";case 32:return "SPC";
    case 33:return "PG↑";case 34:return "PG↓";case 35:return "END";case 36:return "HOME";
    case 37:return "←";case 38:return "↑";case 39:return "→";case 40:return "↓";case 46:return "DEL";
   }
   return ((char)k).ToString();
 }
 string binding(int id){return bind==id?"...":label(map[page,id]);}
 int rowCode(int i){return int.Parse(keys[i].Substring(1));}
 void defaults(int p){for(int j=3;j<=10;j++)map[p,j]=111+j;}
 void loadKeys(){
   for(int p=0;p<6;p++)defaults(p);
   if(!File.Exists(settings))return;
   try{
     foreach(string row in File.ReadAllLines(settings)){
       var a=row.Split(',');int p;
       if(a.Length!=9 || !int.TryParse(a[0],out p) || p<0 || p>=6)continue;
       var used=new System.Collections.Generic.HashSet<int>();
       for(int j=3;j<=10;j++){
         int k;
         if(!int.TryParse(a[j-2],out k)|| (j!=5&&k==116) || k==27 || Array.IndexOf(permitted,k)<0 || (j!=5 && !used.Add(k))){defaults(p);break;}
         map[p,j]=k;
       }
     }
   }catch(IOException){notice="Не удалось прочитать бинды";}
 }
 bool saveKeys(){
   try{
     Directory.CreateDirectory(Path.GetDirectoryName(settings));
     var rows=new string[6];
     for(int p=0;p<6;p++){rows[p]=p.ToString();for(int j=3;j<=10;j++)rows[p]+=","+map[p,j];}
     File.WriteAllLines(settings+".tmp",rows);
     if(File.Exists(settings))File.Replace(settings+".tmp",settings,null);else File.Move(settings+".tmp",settings);
     return true;
   }catch(Exception){return false;}
 }
 bool assign(int id,int k){
   if(k==27){bind=-1;notice="Назначение отменено";return false;}
   if(k==116){notice="F5 открывает каталог. Выбери другую клавишу";return false;}
   if(k==45 || Array.IndexOf(permitted,k)<0)return false;
   if(id!=4 && map[page,4]==k){notice="Занято сменой вкладки. Выбери другую клавишу";return false;}
   for(int i=0;i<items.Length;i++){
      int r=rowCode(i);
      if(r!=id && map[page,r]==k){notice="Занято: "+items[i]+". Выбери другую клавишу";return false;}
   }
   // Swap unused defaults so a page remains unambiguous when loaded again.
   for(int j=3;j<=10;j++)if(j!=5 && j!=id && map[page,j]==k)map[page,j]=map[page,id];
   map[page,id]=k;bind=-1;
   notice=saveKeys()?"Сохранено   /   "+label(k):"Бинд изменён только до выхода";
   return true;
 }
 void refreshPanel(){if(zoom>0 && fields!=null){render(zoom);Invalidate();}}
 int hit(Point pt){
   if(zoom<=0)return -1;
   int x=(int)(pt.X/zoom),y=(int)(pt.Y/zoom);
   if(page==6)return y<55&&x<374?60:catHit(x,y);
   if(x>=361&&y>=93&&y<=117)return 30;
   if(y<117)return 60;
   if(x>=13 && x<503 && y>=119 && y<184)return 20+(x-13)/98;
   if(x>=14 && x<=502 && y>=198 && y<198+49*items.Length)return (x<81?100:0)+rowCode((y-198)/49);
   if(y>=H-46){if(x<76)return 104;if(x<198)return 4;if(x>362)return 5;return 50;}
   return -1;
 }
 void command(int id){
   if(id==4 && page==4)id=20;
   if(token.Length==0 || token==sent)return;
   try{
      File.WriteAllText("RideMenu.state.cmd",token+":"+id);
      sent=token;notice="";
   }catch(IOException){notice="Команда не отправлена. Повтори";refreshPanel();}
 }
 bool dragging;
 Point grab;
 Rectangle viewport;
 double px=-1,py=-1;
 string positionFile {get{return Path.ChangeExtension(settings,"position");}}
 void readPosition(){
   try{
     var parts=File.ReadAllText(positionFile).Split(',');
     int x,y;
     if(parts.Length==2&&int.TryParse(parts[0],out x)&&int.TryParse(parts[1],out y)&&x>=0&&x<=100000&&y>=0&&y<=100000){
       px=x/100000.0;py=y/100000.0;
     }
   }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 void savePosition(){
   try{
     Directory.CreateDirectory(Path.GetDirectoryName(settings));
     File.WriteAllText(positionFile,Math.Round(px*100000)+","+Math.Round(py*100000));
   }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 Point bounded(int x,int y){
   return new Point(Math.Max(viewport.Left,Math.Min(x,viewport.Right-Width)),Math.Max(viewport.Top,Math.Min(y,viewport.Bottom-Height)));
 }
 Point preferred(){
   int x=px<0?(int)(30*zoom):(int)Math.Round(px*viewport.Width);
   int y=py<0?(int)(70*zoom):(int)Math.Round(py*viewport.Height);
   return bounded(viewport.Left+x,viewport.Top+y);
 }
 void movePanel(Point pt){
   if(viewport.Width<=0||viewport.Height<=0)return;
   var next=bounded(pt.X-grab.X,pt.Y-grab.Y);
   px=(next.X-viewport.Left)/(double)viewport.Width;
   py=(next.Y-viewport.Top)/(double)viewport.Height;
   targetX=next.X;
   if(Location!=next)Location=next;
 }
 void endDrag(){
   if(!dragging)return;
   dragging=false;Capture=false;savePosition();
 }
 protected override void OnMouseUp(MouseEventArgs e){
   if(e.Button==MouseButtons.Left)endDrag();
   base.OnMouseUp(e);
 }
 protected override void OnMouseCaptureChanged(EventArgs e){
   base.OnMouseCaptureChanged(e);
   if(dragging&&!Capture)endDrag();
 }
 void grip(int x,int y){
   for(int i=0;i<3;i++)for(int j=0;j<2;j++)dot(cream,x+i*6,y+j*6,1.65f);
 }

 protected override void OnMouseMove(MouseEventArgs e){
   base.OnMouseMove(e);if(dragging){movePanel(System.Windows.Forms.Cursor.Position);return;}int h=hit(e.Location);
   if(h!=hover){glow.Restart();hover=h;Cursor=h==60?Cursors.SizeAll:h<0?Cursors.Default:Cursors.Hand;Invalidate();}
 }
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=-1;Invalidate();}
 protected override void OnMouseDown(MouseEventArgs e){
   base.OnMouseDown(e);
   int h=hit(e.Location);
   if(h==60){
      if(e.Button==MouseButtons.Left){
        anim.Stop();Opacity=.99;grab=e.Location;dragging=true;Capture=true;Cursor=Cursors.SizeAll;
      }else if(e.Button==MouseButtons.Right){px=py=-1;savePosition();Location=preferred();}
      return;
   }
   if(e.Button==MouseButtons.Right){bind=-1;notice="";refreshPanel();return;}
   if(e.Button!=MouseButtons.Left || h<0)return;
   if(page==6){catAction(h);return;}
   if(h>=100){
      bind=(bind==h-100)?-1:h-100;
      notice=bind==-1?"":"Нажми клавишу   /   Esc — отмена";refreshPanel();return;
   }
   if(bind!=-1){bind=-1;notice="";refreshPanel();return;}
   if(h==50){defaults(page);notice=saveKeys()?"Бинды вкладки сброшены":"Сброс только до выхода";refreshPanel();return;}
   command(h);
 }
 bool[] down=new bool[256];
 bool playing;
 void keyboard(){
   if(!Visible || !playing)return;
   if(GetForegroundWindow()!=ride)return;
   int pressed=0;
   foreach(int k in permitted){
      bool current=(GetAsyncKeyState(k)&0x8000)!=0;
      if(current && !down[k])pressed=k;
      down[k]=current;
   }
   if(pressed==0 || pressed==116)return;
   if(page==6){catKey(pressed);return;}
   if(bind!=-1){assign(bind,pressed);refreshPanel();return;}
   if(pressed==27){command(5);return;}
   if(pressed==map[page,4]){command(4);return;}
   for(int i=0;i<items.Length;i++){int id=rowCode(i);if(map[page,id]==pressed){command(id);return;}}
 }
 IntPtr ride;
 protected override void OnPaint(PaintEventArgs e){
   if(pic==null)return;
   var save=e.Graphics.Save();
   if(slide.IsRunning){
      float f=(float)Math.Min(1,slide.Elapsed.TotalMilliseconds/200);
      int slideY=(int)((1-f)*(1-f)*22*zoom);
      int top=(int)((page==6?98:189)*zoom);
      e.Graphics.Clear(C(ink));e.Graphics.SetClip(new Rectangle(0,0,Width,top));e.Graphics.DrawImageUnscaled(pic,0,0);
      e.Graphics.Restore(save);save=e.Graphics.Save();e.Graphics.SetClip(new Rectangle(0,top,Width,Height-top));
      e.Graphics.DrawImageUnscaled(pic,0,slideY);
      using(var veil=new SolidBrush(Color.FromArgb((int)(170*(1-f)),C(ink))))e.Graphics.FillRectangle(veil,0,top,Width,Height);
   }else e.Graphics.DrawImageUnscaled(pic,0,0);
   e.Graphics.Restore(save);
   var gr=e.Graphics;gr.ScaleTransform(zoom,zoom);gr.SmoothingMode=SmoothingMode.AntiAlias;
   if(flip.IsRunning && (page==1||page==4)){
     float t=(float)(1-Math.Pow(1-Math.Min(1,flip.Elapsed.TotalMilliseconds/210),3));
     g=gr;
     for(int i=0;i<(page==4?2:3)&&i<oldFlags.Length&&i<fields[1].Length;i++){
       if(oldFlags[i]==fields[1][i])continue;
       int y=222+49*i;float step=fields[1][i]=='1'?t:1-t;
       box(step>.5f?mint:0x425263,440,y-11,44,23,11.5f);dot(step>.5f?ink:white,452+20*step,y+.5f,8);
     }
   }
   if(hover<0)return;
   RectangleF r=RectangleF.Empty;
   if(page==6){
     if(hover>=210&&hover<=218 && offset+hover-210<filtered().Length){int j=hover-210;r=new RectangleF(15+j%3*163,108+j/3*94,157,88);}
     if(hover>=200&&hover<=204)r=new RectangleF(15+(hover-200)*98,61,94,34);
     if(hover==225)r=new RectangleF(215,478,283,48);
     if(hover==220||hover==221)r=new RectangleF(15+(hover-220)*388,397,95,32);
   }else if(hover==30)r=new RectangleF(372,73,129,34);
   else if(hover>=20&&hover<25)r=new RectangleF(13+(hover-20)*98,119,96,65);
   else if(hover==4||hover==104)r=new RectangleF(14,H-43,180,36);
   else if(hover==5)r=new RectangleF(367,H-43,135,36);
   else if(hover==50)r=new RectangleF(198,H-43,164,36);
   else for(int i=0;i<items.Length;i++)if(rowCode(i)==hover%100)r=hover>=100?new RectangleF(27,207+49*i,50,32):new RectangleF(16,200+49*i,484,45);
   if(!r.IsEmpty)using(var p=Round(r.X,r.Y,r.Width,r.Height,8))using(var b=new SolidBrush(Color.FromArgb((int)(48*Math.Min(1,glow.Elapsed.TotalMilliseconds/135)),C(cream))))gr.FillPath(b,p);
 }

 bool started;long last;
 DateTime deadline=DateTime.UtcNow.AddMinutes(3);
 float zoom; int targetX; Stopwatch anim=new Stopwatch();
 void update(object sender,EventArgs args){
   var h=GetForegroundWindow();uint pid;GetWindowThreadProcessId(h,out pid);
   var procs=Process.GetProcessesByName("Ride-Win64-Shipping");
   bool active=false;
   foreach(var p in procs){using(p){if(p.Id==pid)active=true;}}
   if(procs.Length>0)started=true;
   else if(started || DateTime.UtcNow>deadline){Application.Exit();return;}
   playing=active;ride=h;if(!active){endDrag();bind=-1;notice="";Hide();return;}
   long now=(long)(DateTime.UtcNow-new DateTime(1970,1,1)).TotalSeconds;
   if(now!=last){try{File.WriteAllText("RideMenu.state.live",now.ToString());last=now;}catch(IOException){}}
   string s;
   try{s=File.ReadAllText("RideMenu.state");}catch(IOException){return;}
   if(s=="OFF"){endDrag();bind=-1;hover=-1;notice="";msg="";Hide();return;}
   if(s.Length==0 || s.Split('|').Length!=5)return;
   Rectangle r;if(!GetWindowRect(h,out r))return;
   int height=r.Height-r.Y,width=r.Width-r.X;
   float z=Math.Min(1.4f,Math.Min(height/655f,Math.Min(width/650f,Math.Max(.85f,height/1080f))));
   if(z<.42f){Hide();return;}
   if(s.StartsWith("5|")){token=s.Split('|')[4];command(20);return;}
   if(s!=msg || zoom!=z){
      notice="";hover=-1;bind=-1;parse(s);zoom=z;render(z);
      Size=pic.Size;
      var old=Region;
      using(var path=Round(0,0,Width,Height,z*17))Region=new Region(path);
      if(old!=null)old.Dispose();
      Invalidate();
   }
   viewport=new Rectangle(r.X,r.Y,width,height);
   if(dragging){if((Control.MouseButtons&MouseButtons.Left)==0)endDrag();else movePanel(System.Windows.Forms.Cursor.Position);}
   Point goal=preferred();targetX=goal.X;
   if(!dragging&&!anim.IsRunning&&Location!=goal)Location=goal;
   if(!Visible){foreach(int k in permitted)down[k]=(GetAsyncKeyState(k)&0x8000)!=0;anim.Restart();Left=Math.Max(viewport.Left,targetX-18);Opacity=.45;Show();}
   SetWindowPos(Handle,new IntPtr(-1),0,0,0,0,0x0013);
 }
 void ease(object sender,EventArgs args){
   if(Visible && (slide.IsRunning||glow.IsRunning||flip.IsRunning)){
      if(slide.ElapsedMilliseconds>=200)slide.Stop();
      if(flip.ElapsedMilliseconds>=210)flip.Stop();
      if(glow.ElapsedMilliseconds>=135)glow.Stop();
      Invalidate();
   }
   keyboard();if(!Visible || !anim.IsRunning)return;
   double t=1-Math.Pow(1-Math.Min(1,anim.Elapsed.TotalMilliseconds/180),3);
   Left=Math.Max(viewport.Left,targetX-(int)(18*(1-t)));Opacity=.45+.54*t;if(t>=1)anim.Stop();
 }
 public PanelRV(){
   loadKeys();readPosition();FormBorderStyle=FormBorderStyle.None; StartPosition=FormStartPosition.Manual;
   TopMost=true;ShowInTaskbar=false;DoubleBuffered=true;Opacity=.99;AutoScaleMode=AutoScaleMode.None;
 }
 void test(){
   try{
     settings=Path.Combine(Path.GetTempPath(),"RideBindTest"+Guid.NewGuid()+".txt");
     zoom=1;parse("1|000||Проверка|123-1");
     if(hit(new Point(120,70))!=60||hit(new Point(416,104))!=30)throw new Exception("header");
     viewport=new Rectangle(-1920,10,1920,1080);Size=new Size(W,H);
     grab=new Point(25,30);movePanel(new Point(-1460,330));
     if(Location!=new Point(-1485,300))throw new Exception("drag");
     savePosition();px=py=-1;readPosition();
     if(preferred()!=Location)throw new Exception("position");
     File.Delete(positionFile);
     movePanel(new Point(9999,9999));if(Right!=0||Bottom!=1090)throw new Exception("clamp");
     Height=625;if(preferred().Y!=465)throw new Exception("resize");
     movePanel(new Point(-3000,-500));if(Location!=viewport.Location)throw new Exception("left clamp");
     if(hit(new Point(482,137))!=24||hit(new Point(93,222))!=6||hit(new Point(40,222))!=106||hit(new Point(45,H-24))!=104||hit(new Point(470,H-20))!=5)throw new Exception("hit");
     if(!assign(6,75)||assign(7,75)||assign(7,45)||assign(7,27))throw new Exception("conflict");
     defaults(1);loadKeys();
     if(map[1,6]!=75 || map[4,6]!=117)throw new Exception("persist");
     File.Delete(settings);
     parse("6|000||Test|111-2");zoom=1;
     if(hit(new Point(230,25))!=60||hit(new Point(388,25))!=5||hit(new Point(70,147))!=210 || hit(new Point(390,505))!=225)throw new Exception("catalog hit");
     catAction(223);catKey(49);catKey(50);if(qty()!=12)throw new Exception("quantity");
     var all=new System.Collections.Generic.HashSet<int>();
     for(int i=1;i<=4;i++){catAction(200+i);foreach(var id in filtered())all.Add(id);}
     if(all.Count!=db.Length)throw new Exception("missing items");
     catAction(200);for(int n=0;n<9;n++)catAction(221);
     if(offset!=0)throw new Exception("pagination");
     File.WriteAllText("ui-check.txt","PASS");
   }catch(Exception e){File.WriteAllText("ui-check.txt",e.ToString());Environment.ExitCode=1;}
 }
 [STAThread] static void Main(string[] args){
   SetProcessDPIAware();Application.EnableVisualStyles();
   using(var panel=new PanelRV()){
    if(args.Length>0){
      if(args[0]=="test"){
         panel.test();return;
      }
      panel.parse("6|000||Выбери предмет и укажи количество|321-2");panel.render(1);
      panel.pic.Save("catalog.png",System.Drawing.Imaging.ImageFormat.Png);
      string[] sample={"0|000||До автодома  15,8 м","1|101||Трос ×3   /   намотка ×2","2|000|Я (проверка)|Риск гибели. Повтори F3 за 4 с","3|000|2|КП 2   /   Точка 2 записана","4|110||Защита включена  /  сброс урона","6|000||Выбери предмет и укажи количество|1-2"};
      using(var sheet=new Bitmap(3*536,2*625)){
       using(var gr=Graphics.FromImage(sheet)){
        gr.Clear(C(0x313E4D));
        foreach(string s in sample){
         panel.parse(s);panel.render(1);int n=panel.page==6?5:panel.page;
         panel.pic.Save("menu-"+n+".png",System.Drawing.Imaging.ImageFormat.Png);
         gr.DrawImageUnscaled(panel.pic,10+(n%3)*536,10+(n/3)*625);
        }
       }
       sheet.Save("menus.png",System.Drawing.Imaging.ImageFormat.Png);
      }return;
    }
    Directory.SetCurrentDirectory(Environment.GetEnvironmentVariable("TEMP"));
    bool first;
    using(var single=new System.Threading.Mutex(true,@"Local\RideMenu.Panel.3949040",out first)){
    if(!first)return;
    var t=new Timer();t.Interval=60;t.Tick+=panel.update;t.Start();
    var a=new Timer();a.Interval=16;a.Tick+=panel.ease;a.Start();
    Application.Run();t.Dispose();a.Dispose();
    }
   }
 }
}

