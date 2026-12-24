using System;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Text;
using System.Linq;
using Microsoft.Win32;
using System.Windows.Forms;
[assembly: System.Reflection.AssemblyVersion("1.0.1.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.0.1.0")]
[assembly: System.Reflection.AssemblyInformationalVersion("1.0.1")]
class Launcher {
 const string expected="f9c6434171c995bd32267fc5e590393dbda527a03ffbf06650ff58407f819074";
 const string game="Ride-Win64-Shipping.exe", marker="RideMenu-v01.marker";
 static string root=AppDomain.CurrentDomain.BaseDirectory;
 static string P(params string[] p){return Path.Combine(p);}
 static bool Game(string bin){return File.Exists(P(bin,game));}
 static string FromLibrary(string lib){return P(lib,@"steamapps\common\Ride\Ride\Binaries\Win64");}
 static string Locate(){
   string steam=Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath","") as string;
   if(!String.IsNullOrEmpty(steam)){
     if(Game(FromLibrary(steam)))return FromLibrary(steam);
     string vdf=P(steam,@"steamapps\libraryfolders.vdf");
     if(File.Exists(vdf))foreach(Match m in Regex.Matches(File.ReadAllText(vdf),@"""path""\s+""([^""]+)""")){
       string dir=FromLibrary(m.Groups[1].Value.Replace(@"\\",@"\"));
       if(Game(dir))return dir;
     }
   }
   using(var dialog=new OpenFileDialog{Title="Укажи Ride.exe или Ride-Win64-Shipping.exe",Filter="RV There Yet?|Ride.exe;Ride-Win64-Shipping.exe"}){
      if(dialog.ShowDialog()!=DialogResult.OK)return null;
      string dir=Path.GetDirectoryName(dialog.FileName);
      if(Game(dir))return dir;
      dir=P(dir,@"Ride\Binaries\Win64");
      if(Game(dir))return dir;
   }
   throw new Exception("Не удалось найти папку игры.");
 }
 static string Hash(string file){using(var s=File.OpenRead(file))using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(s)).Replace("-","").ToLowerInvariant();}
 static bool Same(string a,string b){return File.Exists(a)&&File.Exists(b)&&Hash(a)==Hash(b);}
 static void DeleteEmpty(string path){if(Directory.Exists(path)&&!Directory.EnumerateFileSystemEntries(path).Any())Directory.Delete(path);}
 static void AssertPlain(string name){
   if((Directory.Exists(name)||File.Exists(name))&&(File.GetAttributes(name)&FileAttributes.ReparsePoint)!=0)
     throw new IOException("Обнаружена ссылка. Операция остановлена: "+name);
 }
 static void Validate(string bin){
   foreach(string f in new[]{"ue4ss",@"ue4ss\Mods",@"ue4ss\Mods\RideMenu",@"ue4ss\Mods\RideMenu\RidePanel2.exe",@"ue4ss\Mods\RideMenu\Scripts",@"ue4ss\Mods\RideMenu\Scripts\main.lua",@"ue4ss\Mods\mods.txt","dwmapi.dll"})AssertPlain(P(bin,f));
 }
 static void Install(string bin){
   Validate(bin);
   string ue=P(bin,"ue4ss"),dll=P(bin,"dwmapi.dll"),mod=P(ue,@"Mods\RideMenu"),flag=P(mod,marker);
   if(!File.Exists("main.lua")||!File.Exists("RidePanel2.exe"))throw new Exception("Распакуй ZIP целиком перед запуском.");
   if(!File.Exists(flag)){
     if(File.Exists(dll)||Directory.Exists(ue))throw new Exception("Уже есть другой загрузчик. Установка остановлена, его файлы сохранены.");
     if(Hash("loader.zip")!=expected)throw new Exception("Проверка UE4SS не пройдена.");
     string tmp=P(bin,"RideSetup-"+Guid.NewGuid());
     ZipFile.ExtractToDirectory("loader.zip",tmp);
     string staging=P(tmp,@"ue4ss\Mods\RideMenu");
     Directory.CreateDirectory(P(staging,"Scripts"));
     File.WriteAllText(P(staging,marker),"v01");
     File.WriteAllText(P(tmp,@"ue4ss\Mods\mods.txt"),"RideMenu : 1\r\n");
     File.Copy("RidePanel2.exe",P(staging,"RidePanel2.exe"));
     File.Copy("main.lua",P(staging,@"Scripts\main.lua"));
     Directory.Move(P(tmp,"ue4ss"),ue);
     try{File.Move(P(tmp,"dwmapi.dll"),dll);}catch{Directory.Move(ue,P(tmp,"ue4ss"));throw;}
     DeleteEmpty(tmp);
   }else{
     if(!File.Exists(dll)||!File.Exists(P(ue,"UE4SS.dll")))throw new Exception("Установка повреждена. Запусти Uninstall.exe, затем Install.exe.");
     string panel=P(mod,"RidePanel2.exe");
     if(!Same("RidePanel2.exe",panel)){
       string tempPanel=panel+"."+Guid.NewGuid();
       File.Copy("RidePanel2.exe",tempPanel);
       if(File.Exists(panel))File.Replace(tempPanel,panel,null);else File.Move(tempPanel,panel);
     }
     string dst=P(mod,@"Scripts\main.lua");
     if(!Same("main.lua",dst)){
       string tmp=dst+"."+Guid.NewGuid();
       File.Copy("main.lua",tmp);if(File.Exists(dst))File.Replace(tmp,dst,null);else File.Move(tmp,dst);
     }
   }
 }
 static string Remove(string bin){
   Validate(bin);
   string ue=P(bin,"ue4ss"),dll=P(bin,"dwmapi.dll"),mods=P(ue,"Mods"),mod=P(mods,"RideMenu"),flag=P(mod,marker),list=P(mods,"mods.txt");
   if(!File.Exists(flag)||File.ReadAllText(flag).Trim()!="v01")return "RideMenu не установлен.";
   string script=P(mod,@"Scripts\main.lua");
   string[] lines=File.Exists(list)?File.ReadAllLines(list):new string[0];
   string[] other=lines.Where(l=>!Regex.IsMatch(l,@"^\s*RideMenu\s*:",RegexOptions.IgnoreCase)).ToArray();
   if(File.Exists(script)){
     if(Same(script,"main.lua"))File.Delete(script);
     else File.Move(script,script+"."+Guid.NewGuid()+".bak");
   }
   string panel=P(mod,"RidePanel2.exe");
   if(File.Exists(panel)){
     if(Same(panel,"RidePanel2.exe"))File.Delete(panel);
     else File.Move(panel,panel+"."+Guid.NewGuid()+".bak");
   }
   File.Delete(flag);DeleteEmpty(P(mod,"Scripts"));DeleteEmpty(mod);
   bool clean=other.All(l=>String.IsNullOrWhiteSpace(l))&&!Directory.Exists(mod);
   if(File.Exists(list))File.WriteAllLines(list,other,new UTF8Encoding(false));
   if(!clean||!File.Exists("loader.zip")||Hash("loader.zip")!=expected)return "RideMenu удалён. Общий загрузчик оставлен.";
   using(var zip=ZipFile.OpenRead("loader.zip")){
      var entries=zip.Entries.Where(e=>e.Name.Length>0).ToArray();
      var allowed=entries.Select(e=>e.FullName.Replace('/','\\').Split('\\')).Where(a=>a.Length>3&&a[1]=="Mods").Select(a=>a[2]).ToArray();
      if(Directory.GetDirectories(mods).Any(d=>!allowed.Contains(Path.GetFileName(d))))return "RideMenu удалён. Загрузчик оставлен для других модов.";
      foreach(var e in entries){
         string f=P(bin,e.FullName.Replace('/','\\'));
         for(string dir=f;dir.Length>bin.Length;dir=Path.GetDirectoryName(dir))AssertPlain(dir);
         if(!File.Exists(f)||Path.GetFileName(f)=="mods.txt")continue;
         using(var input=e.Open())using(var sha=SHA256.Create()){
           if(Hash(f)!=BitConverter.ToString(sha.ComputeHash(input)).Replace("-","").ToLowerInvariant())return "RideMenu удалён. Изменённый загрузчик сохранён.";
         }
      }
      if(File.Exists(dll))File.Delete(dll);
      foreach(var e in entries){
         string f=P(bin,e.FullName.Replace('/','\\'));
         if(File.Exists(f))File.Delete(f);
         for(string dir=Path.GetDirectoryName(f);dir.Length>bin.Length;dir=Path.GetDirectoryName(dir))DeleteEmpty(dir);
      }
      // Preserve logs and any extra files outside the active loader path.
      if(Directory.Exists(ue))Directory.Move(ue,P(bin,"RideMenu-logs-"+Guid.NewGuid()));
   }
   return "RideMenu и загрузчик удалены. Сохранения и настройки клавиш оставлены.";
 }
 [STAThread] static int Main(string[] args){
   bool test=args.Contains("test");
   try{
     Directory.SetCurrentDirectory(root);
     string exe=Path.GetFileNameWithoutExtension(Application.ExecutablePath).ToLowerInvariant();
     bool remove=exe=="uninstall"||args.Contains("remove");
     if(!test&&Process.GetProcessesByName("Ride-Win64-Shipping").Length>0)throw new Exception("Сначала закрой игру.");
     string bin=test?P(root,"test-install-07"):Locate();
     if(bin==null)return 0;
     if(test)Directory.CreateDirectory(bin);
     if(remove){
       if(!test&&MessageBox.Show("Удалить RideMenu из игры? Сохранения останутся на месте.","RideMenu",MessageBoxButtons.YesNo)!=DialogResult.Yes)return 0;
       string note=Remove(bin);if(!test)MessageBox.Show(note,"RideMenu");return 0;
     }
     Install(bin);if(test||args.Contains("install-only"))return 0;
     if(exe=="install"&&MessageBox.Show("Установлено! Теперь можно запускать игру прямо из Steam.\n\nInsert — меню   •   F5 — каталог\nЗапустить сейчас?","RideMenu 1.0.1",MessageBoxButtons.YesNo)!=DialogResult.Yes)return 0;
     Process.Start("steam://rungameid/3949040");return 0;
   }catch(Exception e){if(test||args.Contains("install-only"))File.WriteAllText("test-error07.txt",e.ToString());else MessageBox.Show(e.Message,"RideMenu");return 1;}
 }
}
