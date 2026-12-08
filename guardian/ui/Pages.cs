using System;
using System.Linq;
using System.IO;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Collections.Generic;
using Forms=System.Windows.Forms;
using J=System.Collections.Generic.Dictionary<string,object>;
namespace Altonis {
public partial class Guardian {
 string selected="",filter="";
 FrameworkElement Notice(string text,string c=Gold)=>Box(Col("Auto *",Gap(I("dot",18,c),0,0,12),T(text,14,c)),"#152331",15,8,"#3E5062");
 FrameworkElement Page(params UIElement[] nodes)=>Gap(Stack(nodes),36,27,36,30);
 void Dismiss(){shade.Children.Clear();shade.Visibility=Visibility.Collapsed;main.IsEnabled=top.IsEnabled=true;Keyboard.Focus(this);}
 void Dialog(string title,UIElement content,string confirm="OK",Action action=null,bool destructive=false){
  shade.Children.Clear();shade.Visibility=Visibility.Visible;main.IsEnabled=top.IsEnabled=false;
  var yes=Btn(confirm,null,()=>{Dismiss();action?.Invoke();},destructive?"danger":"gold");
  var actions=Right(Row(action==null?null:Gap(Btn("Cancel",null,Dismiss,"plain"),0,0,12),yes));
  var sc=new ScrollViewer{Content=content,MaxHeight=Math.Max(220,shell.ActualHeight-290),VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
  var card=Box(Stack(Col("* Auto",T(title,23,White,false,true),IconBtn("\uE8BB","Dismiss",Dismiss)),Gap(sc,0,16,0,24),actions),"#122232",25,14,"#4C6273");
  card.Width=535;card.VerticalAlignment=VerticalAlignment.Center;card.HorizontalAlignment=HorizontalAlignment.Center;
  KeyboardNavigation.SetTabNavigation(card,KeyboardNavigationMode.Cycle);shade.Children.Add(card);
  if(!destructive)yes.Focus();else card.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
 }
 void Tell(string title,string text)=>Dialog(title,T(text,14,White));
 bool Ready(){
  if(busy)return false;
  if(!CanWrite){Tell("Before you continue",BusyReason==""?"Refresh the server status and try again.":BusyReason);return false;}
  return true;
 }
 async void PlanBackup(){
  if(!Ready())return;
  J estimate=await Run("estimate","Calculating backup size");if(estimate==null)return;
  var label=Input("Manual backup","Backup name");label.MaxLength=80;
  Dialog("Back up this server",Stack(T("This backup will include the local database, server, launcher settings and managed client files. The app will verify the finished archive.",14,Muted),
   Gap(Fact("server","Files",N(estimate,"files").ToString("N0")),0,12),Fact("archive","Space to reserve",Size(N(estimate,"required_bytes"))),Fact("shield","Free space",Size(N(estimate,"free_bytes"))),
   Fact("clock","Estimated time",Math.Max(1,(N(estimate,"seconds_low")+59)/60)+"–"+Math.Max(1,(N(estimate,"seconds_high")+59)/60)+" min"),
   Gap(T("Backups include private account data and server keys. Keep this folder private.",13,Gold),0,10),
   Gap(T(Store,13,Aqua),0,8),Gap(T("Backup name",13,White,true),0,18,0,7),label),"Create backup",()=>Change("backup","Creating backup",new J{{"label",label.Text}}));
  label.Focus();label.SelectAll();
 }
 void PlanApply(){
  if(!Ready())return;
  if(Status=="blocked"){Go("Patch");return;}
  bool partial=Status=="partial";
  var c=Stack(Notice(partial?"This installs only the compatible changes below. It skips Weapon Mastery, the second special ability changes and the three new Blue Magic spells.":"The app will create and verify a recovery backup before applying the patch."),
   Gap(T(Root,13,Aqua),0,15),Gap(T(S(Patch,"message")),0,12));
  foreach(var x in Rows(Patch,"layers"))c.Children.Add(Gap(T(S(x,"name")+"   ·   "+S(x,"status")+"   "+S(x,"detail"),13,Muted),0,7));
  c.Children.Add(Gap(T("Keep Forever closed until verification finishes. Your backup goes to "+Store+".",13,Gold),0,17));
  Dialog(partial?"Apply compatible changes?":"Apply Altonis 4.4.6?",c,partial?"Back up and apply compatible changes":"Back up and apply",()=>Change("apply","Applying Altonis 4.4.6",new J{{"partial",partial},{"version",Version},{"world",ActiveWorld},{"run",RunId}}));
 }
 async void PlanRestore(J x){
  if(!Ready())return;string id=S(x,"id");
  var check=await Run("compatibility","Checking restore compatibility",new J{{"id",id}});
  if(check==null)return;if(!Yes(check,"compatible")){Tell("This backup cannot be restored here",S(check,"error"));return;}
  bool recovery=Yes(x,"recovery_required");
  Dialog(recovery?"Resume recovery?":"Restore this backup?",Stack(Notice(recovery?"This backup was kept for interrupted recovery. The app will retry that recovery.":"This replaces managed files and your character database. Progress since the selected backup will leave the active game. The app saves the current state first.",Gold),
   Gap(T(NameOf(x),18,White,true),0,20),T(Date(S(x,"created")),14,Muted),Gap(T("Destination",13,Muted),0,17),T(Root,14,Aqua),
   Gap(T("Keep the game closed throughout the restore. Only restore trusted backups you created yourself.",13,Muted),0,15)),recovery?"Resume recovery":"Restore server",()=>Change("restore","Restoring server",new J{{"id",id}}),true);
 }
 void Rename(J x){
  if(busy)return;var n=Input(NameOf(x),"Backup name");n.MaxLength=80;
  Dialog("Rename backup",n,"Save name",()=>Change("rename","Renaming backup",new J{{"id",S(x,"id")},{"label",n.Text}}));n.Focus();n.SelectAll();
 }
 void Delete(J x){
  if(busy)return;Dialog("Delete this backup?",Stack(T(NameOf(x),18,White,true),Gap(T(Date(S(x,"created")),14,Muted),0,5),Gap(T("This permanently removes the selected backup archive. The installed game will stay as it is.",14,Red),0,16)),"Delete permanently",()=>Change("delete","Deleting backup",new J{{"id",S(x,"id")}}),true);
 }
 FrameworkElement Backups(){
  var create=Btn("New backup","plus",PlanBackup,"gold");create.IsEnabled=!busy;
  var folder=Col("* Auto Auto",Line(Store==""?"Choose a backup folder in Settings":Store,13,Muted),Btn("Open folder","\uE8B7",()=>OpenFolder(Store),"plain"),Btn("Earlier backups","history",()=>OpenFolder(Path.Combine(Root,"backups")),"plain","Browse Forever and older mod backups. This tool restores archives made here or in Altonis Guardian."));
  var search=Input(filter,"Filter backups by name or date");search.MaxLength=100;
  var list=new StackPanel();var detail=new ContentControl();
  Action reload=()=>{
   list.Children.Clear();detail.Content=null;
   var matches=Items.Where(x=>(NameOf(x)+" "+Date(S(x,"created"))+" "+S(x,"id")).IndexOf(filter,StringComparison.OrdinalIgnoreCase)>=0).ToArray();
   if(matches.Length==0){list.Children.Add(Gap(T(Items.Length>0?"No matching backups.":"Your first backup will appear here.",14,Muted),0,18));detail.Content=Stack(Section("Restore a server","history"),Gap(T("Select a backup to verify its contents, rename it or restore it. Existing Forever database dumps stay in the game’s backups folder.",14,Muted),0,16));return;}
   var chosen=matches.FirstOrDefault(x=>S(x,"id")==selected)??matches[0];selected=S(chosen,"id");
   foreach(var x in matches){bool active=x==chosen;var b=Btn("",null,()=>{selected=S(x,"id");Paint();},"plain",NameOf(x));
    b.Content=Col("Auto * Auto",Gap(I("archive",19,active?Gold:Muted),0,0,12),Stack(Line(NameOf(x),14,White,true),Line(Date(S(x,"created")),12,Muted)),Gap(Line(Size(N(x,"archive_bytes")),12,Muted),10));
    b.HorizontalContentAlignment=HorizontalAlignment.Stretch;b.Background=B(active?"#20374A":"#0D1926");b.BorderBrush=B(active?"#94774A":Edge);b.Padding=new Thickness(13);list.Children.Add(Gap(b,0,8));
   }
   var x0=chosen;string id=S(x0,"id");bool damaged=S(x0,"error")!="",recover=Yes(x0,"recovery_required");
   var verify=Btn("Verify","shield",()=>Change("verify","Verifying backup",new J{{"id",id}}));
   var restore=Btn(recover?"Resume recovery":"Restore","history",()=>PlanRestore(x0),"gold");restore.IsEnabled=!busy&&!damaged;
   var del=Btn("Delete","\uE74D",()=>Delete(x0),"danger");del.IsEnabled=!recover&&!busy;
   detail.Content=Stack(Section("Backup details","shield"),Gap(T(NameOf(x0),20,White,true),0,19),Gap(T(Date(S(x0,"created")),13,Muted),0,4),
    damaged?Gap(Notice(S(x0,"error"),Red),0,12):recover?Gap(Notice("Recovery is pending for this archive."),0,12):null,
    Rule(),Fact("server","Forever",S(x0,"version")),Fact("layers","Files",N(x0,"files").ToString("N0")),Fact("archive","Archive size",Size(N(x0,"archive_bytes"))),
    Gap(T(S(x0,"path"),12,Muted),0,10),Gap(Row(restore,Gap(verify,10)),0,22),Gap(Row(Btn("Rename","\uE70F",()=>Rename(x0),"plain"),Gap(del,8)),0,12));
  };
  search.TextChanged+=(s,e)=>{filter=search.Text;reload();};reload();
  return Page(Heading("Backups","Keep a recovery point before updates, experiments or a new adventure.",create),folder,
    S(state,"storeError")!=""?Gap(Notice(S(state,"storeError"),Red),0,8):null,
    Gap(Col("1.2* 18 *",Box(Stack(T("Find a backup",13,Muted,true),Gap(search,0,8,0,7),list)),null,Box(detail)),0,16));
 }
 FrameworkElement PatchPage(){
  var apply=Btn(Status=="partial"?"Review compatible changes":Status=="current"?"Reapply patch":"Apply patch","layers",PlanApply,"gold");apply.IsEnabled=!busy&&Status!="blocked";
  var info=Stack(Section("Patch contents","layers",Chip(PatchName,PatchColor)),Gap(T(S(Patch,"message","Checking your game folder…"),14,Muted),0,14));
  foreach(var x in Rows(Patch,"layers")){
   var tag=S(x,"status");var label=tag=="current"?"Matches":tag=="ready"?(S(x,"name")=="Gameplay database"?"Check on apply":"Ready"):tag=="partial"?"Unavailable":"Review";
   info.Children.Add(Rule());info.Children.Add(Col("* Auto",Stack(T(S(x,"name"),16,White,true),Gap(T(S(x,"detail"),13,Muted),0,4,14)),Chip(label,tag=="current"?Green:tag=="ready"?Aqua:Gold)));
  }
  var details=Arr(Patch,"details");if(details.Length>0){info.Children.Add(Rule());foreach(var s in details)info.Children.Add(Gap(T(Convert.ToString(s),13,Muted),0,5));}
  var notes=Stack(Box(Stack(Section("Before applying","shield"),Gap(T("Finish the Forever update, then close the game, launcher and servers. The app saves a verified backup before each patch.",14,Muted),0,14),Rule(),T("First installation",15,White,true),Gap(T("Finish Forever setup and use Play once on a fresh installation. Choose its folder in Settings, then review the detected build here.",13,Muted),0,7),Rule(),T("After a Forever update",15,White,true),Gap(T("Refresh this page. Skill caps, Weapon Mastery and second specials require a matching map server. Check compatibility here after updating.",13,Muted),0,7),Rule(),T("Geomancer handbells",15,White,true),Gap(T("Choose a bell for MP economy, Indicolure duration, quicker casting or Luopan survival.",13,Muted),0,7),Gap(Btn("Browse World gear","book",()=>OpenWorld(1)),0,12),Gap(Btn("Compare GEO handbells","book",()=>OpenGuide("HANDBELLS-75.html")),0,12),Gap(Btn("Open weapon effects","book",()=>OpenGuide("COMBAT-75.html")),0,12),Gap(Btn("Read the guide","book",()=>OpenGuide("HELP.html")),0,8))));
  notes.Children.Insert(0,Gap(Btn("World progression","gem",()=>Go("World")),0,0,0,14));
  if(BusyReason!="")notes.Children.Insert(0,Gap(Notice(BusyReason),0,0,0,16));
  return Page(Heading("Altonis patch 4.4.6","First installation and repair for XI Forever Offline v0.4.17",apply),Col("1.55* 18 *",Box(info),null,notes));
 }
 FrameworkElement History(){
  var list=Stack();foreach(var x in history.Take(100)){
   string status=S(x,"status");var color=status=="Failed"?Red:status=="Started"?Gold:Green;
   list.Children.Add(Gap(Box(Col("Auto * Auto",Gap(Mark(status=="Failed"?"dot":status=="Started"?"clock":"check",color),0,0,16),Stack(T(S(x,"title"),15,White,true),Gap(T(S(x,"message"),13,Muted),0,5,12)),Stack(Right(Chip(status,color)),Gap(T(Date(S(x,"time")),12,Muted),0,7)))),0,0,0,10));
  }
  if(!history.Any())list.Children.Add(Notice("Backup, restore and patch results will appear here.",Muted));
  return Page(Heading("Activity history","The last 100 entries are saved on this computer.",Btn("Open log folder","\uE8B7",()=>OpenFolder(Local))),list);
 }
 FrameworkElement Settings(){
  var root=Input(Root,"Forever installation folder");var store=Input(Store,"Backup folder");
  var motion=new CheckBox{Content=T("Animate the harbor, crystals and page transitions"),IsChecked=!prefs.still};
  var watch=new CheckBox{Content=T("Notify me when Forever files change while this app is open"),IsChecked=prefs.watch};
  var music=new CheckBox{Content=T("Play shuffled music on startup"),IsChecked=prefs.autoplay};
  Action save=()=>{
   if(busy)return;
   string r=root.Text.Trim().Trim('"'),v=store.Text.Trim().Trim('"');
   if(!Directory.Exists(r)){Tell("Select your game folder","Choose the folder that contains launcher.bat and the server folder.");return;}
   if(string.IsNullOrWhiteSpace(v))v=Path.Combine(Directory.GetParent(r)?.FullName??r,"Altonis Backups");
   if(!Path.IsPathRooted(v)){Tell("Select a backup folder","Use a full folder path, including the drive.");return;}
   prefs.root=r;prefs.store=v;prefs.still=motion.IsChecked!=true;prefs.watch=watch.IsChecked==true;prefs.autoplay=music.IsChecked==true;
   Persist();state=new J();selected=filter="";Go("Overview");Scan(true);
  };
  var pathsPanel=Stack(Section("Folders","\uE8B7"),Gap(T("XI Forever Offline installation",14,White,true),0,19,0,8),
    Col("* 10 Auto",root,null,Btn("Browse",null,()=>Browse(root))),Gap(T("Choose the folder containing launcher.bat. On a fresh install, use Play once to install the era files before patching.",13,Muted),0,7),
    Gap(T("Backup folder",14,White,true),0,22,0,8),Col("* 10 Auto",store,null,Btn("Browse",null,()=>Browse(store))),Gap(T("Keep backups outside the game and app folders. A separate drive is best. Changing folders leaves existing backups where they are.",13,Muted),0,7),
    Gap(Btn("Save settings","check",save,"gold"),0,24));
  return Page(Heading("Settings","FFXI: Altonis Mod   ·   Version "+GuardianRelease.Current.ToString(3)+"   ·   Patch 4.4.6"),Col("1.3* 18 *",Stack(Box(pathsPanel),Gap(Box(UpdateSettings()),0,16)),null,Box(Stack(Section("Preferences","\uE713"),Gap(motion,0,18,0,9),watch,music,Gap(Btn("Manage soundtrack",null,ChooseSong),0,8),Rule(),T("System tray",15,White,true),Gap(T("Minimize or close to keep the app in the tray. Double-click its crystal to return. Right-click for music controls or Exit.",13,Muted),0,7),Gap(Btn("Exit","\uE7E8",Quit),0,18)))));
 }
 void Browse(TextBox box){using(var d=new Forms.FolderBrowserDialog{Description="Choose a folder",SelectedPath=Directory.Exists(box.Text)?box.Text:"",ShowNewFolderButton=true})if(d.ShowDialog()==Forms.DialogResult.OK)box.Text=d.SelectedPath;}
 void OpenGuide(string name){
  var file=Path.Combine(Base,"guides",name);
  if(name=="GEAR-75.html"||name=="MOOGLI-75.html")OpenGuideWithIcons(file);else Open(file);
 }
 async void OpenGuideWithIcons(string file){
  if(Root!=""&&!busy)await Run("guide-icons","Loading local item icons");
  Open(file);
 }
 void OpenFolder(string path){if(!Directory.Exists(path)){Tell("Folder unavailable","This folder does not exist yet. The app creates the backup folder with your first backup.");return;}Open(path);}
 void Open(string path){try{Process.Start(new ProcessStartInfo(path){UseShellExecute=true});}catch(Exception e){Tell("Could not open",e.Message);}}
}
}


