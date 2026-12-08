using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Windows.Markup;
using System.Web.Script.Serialization;
using Forms=System.Windows.Forms;
using J=System.Collections.Generic.Dictionary<string,object>;
namespace Altonis {
public sealed class Preferences {
 public string root="",store="";
 public bool still=false,watch=true,autoplay=true,muted=false;
 public int volume=24;
 public string lastOpening="",lastTrack="";
 public string[] remainingTracks=new string[0];
 public string[] musicFiles=new string[0];
}
public partial class Guardian {
 const string Product="FFXI: Altonis Mod";
 // Keep the original profile and single-instance lock across the rename.
 static string Local=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Altonis Guardian");
 static JavaScriptSerializer Json()=>new JavaScriptSerializer{MaxJsonLength=16000000,RecursionLimit=70};
 static bool testing;bool quitting,explained;
 Preferences prefs=new Preferences();List<J> history=new List<J>();
 Forms.NotifyIcon tray;System.Drawing.Icon ico;BitmapImage harbor;
 DispatcherTimer saveTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(400)};
 static EventWaitHandle wake;
 [STAThread] public static int Main(string[] args){
  if(args.Length>0&&args[0]=="--apply-guardian-update")return GuardianRelease.Finish(args);
  if(args.Length>0&&args[0]=="--test-guardian-updates")return UpdateTest(args);
  bool testImport=args.Length>0&&args[0]=="--test-music-import";
  testing=args.Length>0&&(args[0]=="--render-test"||testImport);
  bool first;
  using(var mutex=new Mutex(true,testing?null:GuardianRelease.InstanceLock,out first)){
   if(!first&&!testing){
    try{using(var ev=EventWaitHandle.OpenExisting(@"Local\AltonisGuardian.Show.v1"))ev.Set();}catch{}
    if(System.Diagnostics.Process.GetProcessesByName("Altonis Guardian").Length>0)
     MessageBox.Show("The previous Altonis Guardian is still open. Let any operation finish, right-click its tray crystal and choose Exit Guardian. Then open FFXI: Altonis Mod again.",Product,MessageBoxButton.OK,MessageBoxImage.Information);
    else if(System.Diagnostics.Process.GetProcessesByName("FFXI Altonis Mod").Any(OlderBuild))
     MessageBox.Show("An earlier version is still running. Let any operation finish, right-click the tray crystal and choose Exit. Then reopen the desktop shortcut for the new field guides.",Product,MessageBoxButton.OK,MessageBoxImage.Information);
    return 0;
   }
   try{
    var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
    using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("Skin.xaml"))app.Resources=(ResourceDictionary)XamlReader.Load(s);
    var w=new Guardian();
    if(testing)return testImport?w.MusicImportTest(args):w.RenderTest(args);
    wake=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\AltonisGuardian.Show.v1");
    ThreadPool.RegisterWaitForSingleObject(wake,(o,t)=>w.Dispatcher.BeginInvoke(new Action(w.ShowWindow)),null,-1,false);
    app.DispatcherUnhandledException+=(s,e)=>{e.Handled=true;w.Tell(Product+" needs attention",e.Exception.Message);};
    app.SessionEnding+=(s,e)=>{if(w.busy&&w.operation!="scan"){e.Cancel=true;w.Notify(Product+" is still working","Wait for the operation to finish before signing out.");}else w.quitting=true;};
    app.Dispatcher.BeginInvoke(new Action(w.Start));app.Run();return 0;
   }catch(Exception e){
    if(testing&&args.Length>1)File.WriteAllText(Path.Combine(args[1],"error.txt"),e.ToString());
    else MessageBox.Show(e.Message,Product,MessageBoxButton.OK,MessageBoxImage.Error);
    return 1;
   }
  }
 }
 static bool OlderBuild(System.Diagnostics.Process p){
  try{return new Version(p.MainModule.FileVersionInfo.FileVersion)<Assembly.GetExecutingAssembly().GetName().Version;}catch{return false;}
 }
 Guardian(){
  if(!testing){
   Directory.CreateDirectory(Local);
   var saved=Read<Preferences>("preferences.json");
   prefs=saved??new Preferences();history=Read<List<J>>("history.json")??new List<J>();
   // A returning 1.0 player only had the IX recording. Open on one of the new tracks.
   if(saved!=null&&string.IsNullOrEmpty(prefs.lastTrack))prefs.lastTrack=songs[0].FileName;
   prefs.volume=Math.Max(0,Math.Min(100,prefs.volume));
  }
  saveTimer.Tick+=(s,e)=>{saveTimer.Stop();Persist();};
  harbor=Pic("harbor.png");Layout();
 }
 static T Read<T>(string name) where T:class{try{return Json().Deserialize<T>(File.ReadAllText(Path.Combine(Local,name)));}catch{return null;}}
 void SaveSoon(){saveTimer.Stop();saveTimer.Start();}
 void Write(string name,object o){
  if(testing)return;
  try{var p=Path.Combine(Local,name);var t=p+".new";File.WriteAllText(t,Json().Serialize(o),new UTF8Encoding(false));if(File.Exists(p))File.Replace(t,p,null);else File.Move(t,p);}
  catch(Exception e){Notify("Could not save "+name,e.Message);}
 }
 void Persist()=>Write("preferences.json",prefs);
 void Log(string title,string status,string message){
  history.Insert(0,new J{{"time",DateTime.UtcNow.ToString("o")},{"title",title},{"status",status},{"message",message}});
  history=history.Take(100).ToList();Write("history.json",history);
 }
 void Start(){
  GuardianRelease.ClearStaging(Base);
  SetupTray();Closing+=(s,e)=>{if(!quitting){e.Cancel=true;HideToTray();}};
  Closed+=(s,e)=>{Persist();audio.Close();tray.Visible=false;tray.Dispose();ico.Dispose();Application.Current.Shutdown();};
  Show();InitAudio();Scan(false);
  var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(12)};timer.Tick+=(s,e)=>Watch();timer.Start();
 }
 void SetupTray(){
  ico=new System.Drawing.Icon(Asset("Guardian.ico"),32,32);
  var menu=new Forms.ContextMenuStrip();menu.Items.Add("Open "+Product,null,(s,e)=>ShowWindow());
  menu.Items.Add("Back up server…",null,(s,e)=>{ShowWindow();if(!shade.IsVisible)PlanBackup();});
  menu.Items.Add("Manage backups",null,(s,e)=>{ShowWindow();Go("Backups");});
  menu.Items.Add("Review patch",null,(s,e)=>{ShowWindow();Go("Patch");});
  menu.Items.Add(new Forms.ToolStripSeparator());
  trayPlay=new Forms.ToolStripMenuItem("Play music",null,(s,e)=>TogglePlay());trayMute=new Forms.ToolStripMenuItem("Mute",null,(s,e)=>ToggleMute());
  menu.Items.Add(trayPlay);
  menu.Items.Add("Previous track",null,(s,e)=>PreviousTrack());
  menu.Items.Add("Next track",null,(s,e)=>NextTrack());
  menu.Items.Add(trayMute);menu.Items.Add(new Forms.ToolStripSeparator());menu.Items.Add("Exit",null,(s,e)=>Quit());
  tray=new Forms.NotifyIcon{Icon=ico,Text=Product,ContextMenuStrip=menu,Visible=true};
  tray.DoubleClick+=(s,e)=>ShowWindow();tray.BalloonTipClicked+=(s,e)=>ShowWindow();
 }
 void Notify(string title,string text){if(tray==null)return;tray.ShowBalloonTip(5000,title,text.Length>215?text.Substring(0,212)+"…":text,Forms.ToolTipIcon.Info);}
 void ShowWindow(){if(testing)return;if(WindowState==WindowState.Minimized)WindowState=WindowState.Normal;ShowInTaskbar=true;Show();Activate();Watch();}
 void HideToTray(){if(testing)return;Hide();ShowInTaskbar=false;if(!explained){explained=true;Notify(Product+" is in the tray","Double-click the crystal to return. Right-click for music controls or Exit.");}}
 void Quit(){if(busy){ShowWindow();Tell("Operation in progress","Wait for the current operation to finish before exiting.");return;}quitting=true;Close();}
}
}

