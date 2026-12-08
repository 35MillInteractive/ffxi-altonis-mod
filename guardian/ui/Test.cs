using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using J=System.Collections.Generic.Dictionary<string,object>;
namespace Altonis {
public partial class Guardian {
 void CheckCrystals(string dir){
  prefs.still=false;
  if(!Motion){File.WriteAllText(Path.Combine(dir,"motion.txt"),"Windows animations disabled. Motion check skipped.");prefs.still=true;return;}
  var amber=(System.Windows.Controls.Canvas)Crystal(false,0);
  var blue=(System.Windows.Controls.Canvas)Crystal(true,1);
  var level=(TranslateTransform)amber.Children[2].Clip.Transform;
  var glint=blue.Children[blue.Children.Count-1];
  page="Overview";Paint();
  var frame=new DispatcherFrame();
  var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(1450)};
  timer.Tick+=(s,e)=>frame.Continue=false;timer.Start();Dispatcher.PushFrame(frame);timer.Stop();
  shell.UpdateLayout();
  var shot=new RenderTargetBitmap(1120,790,96,96,PixelFormats.Pbgra32);shot.Render(shell);
  var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(shot));
  using(var f=File.Create(Path.Combine(dir,"AnimatedOverview.png")))png.Save(f);
  if(!level.HasAnimatedProperties||level.Y<13||level.Y>17||level.Y==15||glint.Opacity==.84||!blue.RenderTransform.HasAnimatedProperties)
   throw new Exception("Crystal animation did not advance.");
  prefs.still=true;
  if(Crystal(true,1).RenderTransform.HasAnimatedProperties)throw new Exception("Reduced motion failed.");
  File.WriteAllText(Path.Combine(dir,"motion.txt"),$"Amber charge edge at {level.Y:F3}, live glint opacity {glint.Opacity:F3}. Animation and reduced motion passed.");
 }
 static void CheckMusic(bool ok,string detail){if(!ok)throw new Exception("Soundtrack check failed. "+detail);}
 static void CheckShuffle(){
  var files=songs.Select(x=>x.FileName).ToArray();var rng=new Random(937);
  var p=new Preferences();var seen=new System.Collections.Generic.HashSet<string>();
  for(int i=0;i<700;i++){
   // Simulate a clean process reopening the saved settings each time.
   p=Json().Deserialize<Preferences>(Json().Serialize(p));
   string next=Draw(p,files,true,rng);
   CheckMusic(next!=p.lastOpening&&seen.Add(next),"Repeated opening or partial shuffle round.");
   Remember(p,next,true);
   if(seen.Count==files.Length)seen.Clear();
  }
  for(int i=0;i<300;i++){
   Remember(p,files[rng.Next(files.Length)],false); // A manual choice between launches.
   string next=Draw(p,files,true,rng);
   CheckMusic(next!=p.lastOpening&&next!=p.lastTrack,"Opening repeated after a manual selection.");
   Remember(p,next,true);
  }
  p.remainingTracks=new[]{"missing",files[0],files[0],null};
  CheckMusic(Draw(p,new[]{files[0]},true,rng)==files[0]&&Draw(p,Array.Empty<string>(),false,rng)==null,"Empty or partial library.");
 }
 void AwaitMusic(Func<bool> ready,string detail){
  var frame=new DispatcherFrame();var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(55)};int tries=0;
  timer.Tick+=(s,e)=>{if(ready()||++tries>=220)frame.Continue=false;};
  timer.Start();Dispatcher.PushFrame(frame);timer.Stop();
  CheckMusic(ready(),detail+" Current song "+songTitle.Text+", loaded "+loaded+", skipped "+string.Join(", ",failedSongs));
 }
 int MusicImportTest(string[] args){
  CheckMusic(args.Length==4,"Expected a report directory and two local audio files.");
  var first=args[2];var second=args[3];
  CheckMusic(!Library().Any(),"Expected fresh public Setup without bundled media.");
  prefs.autoplay=false;
  InitAudio();
  CheckMusic(current==null&&!playing,"Empty library.");
  AddMusicFiles(new[]{first,first,second,Path.ChangeExtension(first,".txt")});
  CheckMusic(Library().Count()==2&&!playing,"Duplicate import or disabled autoplay.");
  AwaitMusic(()=>loaded,"Opening a local audio file.");
  var selected=Library().Single(s=>s.FileName!=current.FileName);
  SelectSong(selected);
  AwaitMusic(()=>loaded&&current==selected,"Selecting the second local file.");
  TogglePlay();
  AwaitMusic(()=>audio.IsMuted&&audio.Position.TotalSeconds>.1,"Muted playback of imported media.");
  volume.Value=37;
  ToggleMute();
  RemoveSong(selected);
  Dismiss();
  AwaitMusic(()=>loaded&&current.FileName!=selected.FileName,"Advance when removing the current song.");
  var saved=Json().Deserialize<Preferences>(Json().Serialize(prefs));
  CheckMusic(saved.musicFiles.Length==1&&saved.volume==37&&saved.muted&&File.Exists(selected.FileName),
   "Playlist settings or local file changed incorrectly.");
  audio.Close();
  File.WriteAllText(Path.Combine(args[1],"import.txt"),"Passed empty library, local decode, duplicate import, selection, pause, playlist removal, shuffle, volume and mute.");
  return 0;
 }
 int RenderTest(string[] args){
  string dir=args[1];prefs.still=true;
  if(new System.Windows.Interop.WindowInteropHelper(this).EnsureHandle()==IntPtr.Zero)throw new Exception("Cannot create the native window.");
  if(args.Length>2&&args[2]=="live"){
   var scanFrame=new DispatcherFrame();bool started=false;
   var scanTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(125)};int attempts=0;
   scanTimer.Tick+=(s,e)=>{if((started&&!busy)||++attempts>960)scanFrame.Continue=false;};
   Dispatcher.BeginInvoke(new Action(()=>{started=true;Scan(false);}));
   scanTimer.Start();Dispatcher.PushFrame(scanFrame);scanTimer.Stop();
   if(busy||history.Count>0)throw new Exception("Startup scan did not complete. "+Json().Serialize(history));
   File.WriteAllText(Path.Combine(dir,"scan.json"),Json().Serialize(state));
   if(!Valid||Rows(Patch,"layers").Length<1)throw new Exception("No installation or patch layer details returned.");
  }else{
   prefs.root=@"C:\XIForeverOffline\XI Forever Offline";prefs.store=@"C:\XIForeverOffline\Altonis Backups";
   state=new J{{"valid",true},{"patch",new J{{"version","0.4.16"},{"status","current"},{"message","All installed files match the patch."},{"layers",new object[]{new J{{"name","Expansion access"},{"status","current"},{"detail","All expansions and scenarios enabled."}},new J{{"name","Skill caps and Weapon Mastery"},{"status","current"},{"detail","Level 99 training caps at 75, Scholar Arts and automaton skills."}},new J{{"name","Second specials"},{"status","current"},{"detail","All 22 jobs at level 75 and three Blue Magic spells."}}}}}}};
  }
  // Exercise the real notification icon and menu while keeping audio muted.
  SetupTray();
  if(!tray.Visible||tray.ContextMenuStrip.Items.Count<8)throw new Exception("Tray setup failed.");
  trayMute.PerformClick();if(!prefs.muted)throw new Exception("Tray mute failed.");trayMute.PerformClick();
  if(prefs.muted)throw new Exception("Tray unmute failed.");
  CheckShuffle();InitAudio();
  AwaitMusic(()=>loaded&&audio.Position.TotalSeconds>.2,"Opening song did not advance.");
  // Render the actual WPF visual tree without creating a visible desktop window.
  shell.Measure(new Size(1120,790));shell.Arrange(new Rect(0,0,1120,790));shell.UpdateLayout();
  CheckCrystals(dir);
  foreach(string p in new[]{"Overview","Backups","Patch","World","History","Settings","SampleBackups","Small","SongPicker","Confirm","LockedWorld","EarnedWorld","BaseWorld","AdvanceConfirm","ClearConfirm","FreshConfirm","WingsWorld","FinaleWorld","OpeningVerified","OpeningWorld","FinaleVerified","FinaleActive"}){
   int w=p=="Small"?880:1120,h=p=="Small"?640:790;
   if(p=="SampleBackups")state["items"]=new object[]{new J{{"id","example"},{"label","Before patch 4.1"},{"created","2026-12-07T12:34:00Z"},{"files",36547},{"archive_bytes",1870000000},{"version","0.4.16"}}};
   page=p=="Small"||p=="Confirm"||p=="SongPicker"?"Overview":p=="SampleBackups"?"Backups":p;Paint();
   if(p=="LockedWorld"||p=="EarnedWorld"||p=="ClearConfirm"||p=="FreshConfirm"||p=="BaseWorld"||p=="AdvanceConfirm"||p=="WingsWorld"||p=="FinaleWorld"||p=="OpeningVerified"||p=="OpeningWorld"||p=="FinaleVerified"||p=="FinaleActive"){
    Dismiss();
    string world=p=="FinaleActive"?"4":p=="OpeningWorld"||p=="FinaleVerified"?"3":p=="OpeningVerified"||p=="FinaleWorld"?"2":p=="WingsWorld"?"1":"0";
    int bits=p=="FinaleVerified"||p=="FinaleActive"?127:p=="OpeningVerified"||p=="OpeningWorld"?63:p=="FinaleWorld"?31:15;
    state=new J{{"valid",true},{"patch",new J{{"status","current"},{"count",322},{"openingCount",543},{"finaleCount",516},{"milestone",new J{{"run","demo"},{"verified",p!="WingsWorld"&&p!="FinaleWorld"&&p!="OpeningWorld"},{"rows",new object[]{new J{{"name","Adventurer"},{"bits",bits}}}}}},{"world",world}}}};
    if(p=="LockedWorld"||p=="EarnedWorld"){
     Evidence["verified"]=false;Evidence["earned"]=p=="EarnedWorld";
     if(p=="LockedWorld")Rows(Evidence,"rows")[0]["bits"]=7;
    }
    page="World";Paint();scroll.ScrollToTop();
    if(p=="LockedWorld"||p=="EarnedWorld"){AdvanceWorld();if(shade.Visibility==Visibility.Visible)throw new Exception("Unverified advance dialog");}
    if(p=="ClearConfirm"||p=="FreshConfirm"){ResetWorld(p=="FreshConfirm");if(shade.Visibility!=Visibility.Visible)throw new Exception("Missing reset confirmation");}
    if(p=="AdvanceConfirm"||p=="OpeningVerified"||p=="FinaleVerified"){AdvanceWorld();if(shade.Visibility!=Visibility.Visible)throw new Exception("Missing advance confirmation");}
    if(p=="OpeningWorld"||p=="FinaleActive"){AdvanceWorld();if(shade.Visibility==Visibility.Visible)throw new Exception("Unverified milestone must stay locked");}
   }
   if(p=="SongPicker")ChooseSong();
   if(p=="Confirm"&&Valid)PlanApply();
   shell.Measure(new Size(w,h));shell.Arrange(new Rect(0,0,w,h));shell.UpdateLayout();
   var image=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);image.Render(shell);
   var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(image));using(var f=File.Create(Path.Combine(dir,p+".png")))enc.Save(f);
   if(p=="SongPicker")Dismiss();
  }
  var report=new System.Collections.Generic.List<string>{"Tray registration and mute passed. Shuffle passed 1,000 simulated launches."};
  var first=current;seek.Value=seek.Maximum-.7;
  AwaitMusic(()=>loaded&&current!=first&&audio.Position.TotalSeconds>.05,"No automatic advance at the end.");
  var second=current;trayPlay.PerformClick();volume.Value=37;ToggleMute();
  CheckMusic(!playing&&prefs.muted,"Pause and mute.");
  tray.ContextMenuStrip.Items.Cast<System.Windows.Forms.ToolStripItem>().Single(x=>x.Text=="Previous track").PerformClick();
  AwaitMusic(()=>loaded&&current==first,"Previous.");
  tray.ContextMenuStrip.Items.Cast<System.Windows.Forms.ToolStripItem>().Single(x=>x.Text=="Next track").PerformClick();
  AwaitMusic(()=>loaded&&current==second,"Next after previous.");
  CheckMusic(!playing&&prefs.muted&&Math.Abs(audio.Volume-.37)<.01,"Controls lost on song change.");
  ToggleMute();seek.Value=10;
  AwaitMusic(()=>!prefs.muted&&Math.Abs(audio.Position.TotalSeconds-10)<1,"Unmute and seek.");
  trayPlay.PerformClick();
  foreach(var song in songs){
   SelectSong(song);
   AwaitMusic(()=>loaded&&current==song&&seek.Maximum>10&&audio.Position.TotalSeconds>.2&&audio.IsMuted,"Decode "+song.FileName);
   report.Add(song.Title+" advanced during muted playback ("+Clock(seek.Maximum)+").");
  }
  CheckMusic(failedSongs.Count==0,"An audio file failed.");
  // Simulate a decoder failure and exhaustion without renaming any real assets.
  var bad=current;SkipFailed(bad);AwaitMusic(()=>loaded&&current!=bad,"Skip failure.");
  foreach(var song in songs)failedSongs.Add(song.FileName);
  NextTrack();CheckMusic(!playing&&!loaded&&current==null,"No available tracks.");
  TogglePlay();AwaitMusic(()=>loaded&&playing,"Retry unavailable library.");
  report.Add("Automatic advance, previous, next, selection, pause, seek, mute, volume, skip and retry passed.");
  File.WriteAllLines(Path.Combine(dir,"media.txt"),report);
  tray.Visible=false;tray.Dispose();ico.Dispose();audio.Close();return 0;
 }
}
}
