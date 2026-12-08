using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Shell;
using System.Windows.Media;
using System.Windows.Media.Animation;
using J=System.Collections.Generic.Dictionary<string,object>;
namespace Altonis {
public partial class Guardian {
 bool busy;string operation="",signature="",recovery="";
 TextBlock step,amount;ProgressBar bar;DateTime lastScan=DateTime.MinValue;
 static string Python(){
  foreach(var n in new[]{"py.exe","python.exe"})foreach(var dir in (Environment.GetEnvironmentVariable("PATH")??"").Split(';')){
   if(string.IsNullOrWhiteSpace(dir)||dir.IndexOf("WindowsApps",StringComparison.OrdinalIgnoreCase)>=0)continue;
   string p=Path.Combine(dir.Trim('"'),n);if(Path.IsPathRooted(p)&&File.Exists(p))return p;
  }
  throw new Exception("Install Python 3.11 or newer with the Windows py launcher, then reopen FFXI: Altonis Mod.");
 }
 static J Call(J req,Action<J> update){
  string py=Python();
  var psi=new ProcessStartInfo{FileName=py,Arguments=(Path.GetFileName(py).Equals("py.exe",StringComparison.OrdinalIgnoreCase)?"-3 ":"")+"-I -B -X utf8 \""+Path.Combine(Base,"engine","bridge.py")+"\"",WorkingDirectory=Base,CreateNoWindow=true,UseShellExecute=false,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,StandardOutputEncoding=Encoding.UTF8,StandardErrorEncoding=Encoding.UTF8};
  using(var p=Process.Start(psi)){
   var stderr=p.StandardError.ReadToEndAsync();var request=Encoding.UTF8.GetBytes(Json().Serialize(req)+"\n");
   p.StandardInput.BaseStream.Write(request,0,request.Length);p.StandardInput.BaseStream.Flush();p.StandardInput.Close();
   J result=null;string error="",line;
   while((line=p.StandardOutput.ReadLine())!=null){
    if(!line.StartsWith("{"))continue;J e;try{e=Json().Deserialize<J>(line);}catch{continue;}
    switch(S(e,"event")){case "result":result=Obj(e,"data");break;case "error":error=S(e,"message");break;default:update(e);break;}
   }
   p.WaitForExit();string err=stderr.Result;
   if(error!="")throw new Exception(error);
   if(p.ExitCode!=0||result==null){
    string hint=err.Contains("ModuleNotFoundError")||err.Contains("ImportError")?"Check that the whole FFXI Altonis Mod folder was extracted and Python 3.11 or newer is installed.":err.Contains("No suitable Python")?"Install Python 3.11 or newer with the py launcher.":"Check the installation and backup folders, then refresh. If a write was interrupted, review Backups before playing.";
    throw new Exception("The server worker exited without a result. "+hint);
   }
   return result;
  }
 }
 void Progress(J e){
  if(S(e,"event")=="saved"){recovery=S(e,"id");Log("Recovery backup","Complete",recovery);}
  if(!busy)return;
  step.Text=S(e,"message");step.ToolTip=step.Text;
  double v;bool known=double.TryParse(S(e,"percent"),out v);
  amount.Text=known?Math.Round(v)+"%":"";
  if(tray!=null)tray.Text=Product+" · "+operation+(known?" "+Math.Round(v)+"%":"");
  bar.IsIndeterminate=!known;if(known)bar.Value=Math.Max(0,Math.Min(100,v));
  if(TaskbarItemInfo!=null){TaskbarItemInfo.ProgressState=known?TaskbarItemProgressState.Normal:TaskbarItemProgressState.Indeterminate;if(known)TaskbarItemInfo.ProgressValue=bar.Value/100;}
 }
 async Task<J> Run(string op,string title,J args=null){
  if(busy)return null;busy=true;operation=op;recovery="";
  var req=args??new J();req["op"]=op;req["root"]=Root;req["store"]=Store;
  step=Line("Please wait…",13,White);amount=Line("",13,Aqua,true);bar=new ProgressBar{Height=4,IsIndeterminate=true,Foreground=B(Aqua),Background=B(Edge),BorderThickness=new Thickness(0)};
  var jewel=Art("crystal.png",28);jewel.RenderTransformOrigin=new Point(.5,.5);
  if(Motion){
   var turn=new RotateTransform();jewel.RenderTransform=turn;
   turn.BeginAnimation(RotateTransform.AngleProperty,new DoubleAnimation(0,360,TimeSpan.FromSeconds(4)){RepeatBehavior=RepeatBehavior.Forever});
  }
  strip.Content=Box(Col("Auto *",Gap(jewel,2,0,14),Stack(Col("Auto * Auto",Gap(T(title,13,Gold,true),0,0,20),step,Gap(amount,12)),Gap(bar,0,9))),"#142434",14,0,Clear);
  refresh.IsEnabled=false;TaskbarItemInfo=new TaskbarItemInfo{ProgressState=TaskbarItemProgressState.Indeterminate};
  var sw=Stopwatch.StartNew();
  try{return await Task.Run(()=>Call(req,e=>{
    if(S(e,"event")!="saved"&&sw.ElapsedMilliseconds<95)return;sw.Restart();Dispatcher.Invoke(()=>Progress(e));
   }));}
  catch(Exception e){
   string msg=e.Message;if(recovery!=""&&!msg.Contains(recovery))msg+="\nRecovery backup: "+recovery;
   Log(title,"Failed",msg);if(IsVisible)Tell(title+" stopped",msg);else Notify(title+" stopped",msg);return null;
  }finally{busy=false;operation="";refresh.IsEnabled=true;strip.Content=null;if(tray!=null)tray.Text=Product;TaskbarItemInfo.ProgressState=TaskbarItemProgressState.None;}
 }
 async void Scan(bool manual,bool alert=false){
  if(busy)return;lastScan=DateTime.UtcNow;
  string old=Root;var data=await Run("scan","Checking server");
  if(data==null){state=new J();if(page!="Settings")Paint();return;}
  bool wasEarned=Earned;string oldRun=RunId;bool newEvidence=oldRun!=""&&S(Obj(Obj(data,"patch"),"milestone"),"run")==oldRun&&S(Obj(Obj(data,"patch"),"milestone"),"checked")=="";
  state=data;prefs.root=S(data,"root");prefs.store=S(data,"store");Persist();signature=Signature();
  if(page!="Settings"||old!=Root)Paint();
  if(alert&&newEvidence&&Status=="current"){if(Earned&&!wasEarned)Notify("Wings milestone earned","Close Forever and verify the milestone in World when ready.");return;}
  if(alert){string text=S(Patch,"message","Review patch compatibility before playing.");Log("Forever files changed","Checked",text);Notify("Forever files changed",text);if(page=="Overview"&&IsVisible&&!shade.IsVisible)Tell("Forever files changed",text);}
 }
 async void Change(string op,string title,J args){
  if(busy)return;
  Log(title,"Started",op=="apply"||op=="backup"?Root:S(args,"id"));
  var data=await Run(op,title,args);
  if(data!=null){
   string msg=S(data,"message");
   if(op=="backup"){selected=S(data,"id");filter="";msg="Backup saved and verified.\n"+S(data,"path");}
   if(op=="verify")msg="The archive passed verification.\n"+S(data,"path");
   if(op=="restore")msg="Restore completed and verified."+ (S(data,"rollback_id")!=""?"\nPrevious state saved as "+S(data,"rollback_id"):"");
   if(op=="delete"){selected="";msg="The selected backup was deleted.";}
   if(op=="rename"){filter="";msg="Backup name saved.";}
   if(op=="apply")msg+="\n\n"+string.Join("\n",Arr(data,"details").Select(Convert.ToString))+"\n\nRecovery backup: "+S(data,"backup_id");
   Log(title,"Complete",msg);if(IsVisible)Tell("Operation complete",msg);else Notify(Product+" finished",msg);
  }
  if(op=="apply"||op=="restore"||op=="backup")signature=Signature();
  Scan(false);
 }
 string Signature(){
  if(Root=="")return "";
  try{
   var files=new[]{"VERSION.txt","launcher_core.py","server/VERSION.txt","server/xi_map.exe","server/modules/init.txt",
    "server/modules/mastery75/data/merits.yaml","server/modules/power_up/installed.json","server/modules/sp37/sql/pu_sp37.sql","power-up-plan/world4/state.json","power-up-plan/world4/interrupted.json","server/modules/world41/policy.txt","server/modules/world41/milestones.tsv","power-up-plan/world4/verified.json"};
   var watched=files.Select(k=>Path.Combine(Root,k));
   var lua=Path.Combine(Root,"server/modules/sp37/lua");
   if(Directory.Exists(lua))watched=watched.Concat(Directory.EnumerateFiles(lua,"*.lua").OrderBy(k=>k));
   return string.Join("|",watched.Select(k=>k+":"+File.GetLastWriteTimeUtc(k).Ticks));
  }catch{return "";}
 }
 bool probing;
 async void Watch(){
  if(busy||shade.IsVisible||page=="Settings"||Root=="")return;
  string now=Signature();if(prefs.watch&&signature!=""&&now!=signature){signature=now;Scan(false,true);}
  else if(Valid&&IsVisible&&!probing&&(DateTime.UtcNow-lastScan).TotalSeconds>22){
   probing=true;lastScan=DateTime.UtcNow;string r=Root;
   try{
    var result=await Task.Run(()=>Call(new J{{"op","probe"},{"root",r}},e=>{}));
    if(!busy&&r==Root&&page!="Settings"&&!shade.IsVisible&&Running!=(Arr(result,"running").Length>0))Scan(false);
   }catch{if(!busy&&r==Root&&!shade.IsVisible)Scan(false);}
   finally{probing=false;}
  }
 }
}
}
