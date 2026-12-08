using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Windows.Automation;
using Microsoft.Win32;
using Forms=System.Windows.Forms;
namespace Altonis {
public partial class Guardian {
 sealed class Song {
  public readonly string FileName,Title,Game;
  public Song(string file,string title=null,string game="Final Fantasy XI"){
   FileName=file;Title=title??Path.GetFileNameWithoutExtension(file);Game=game;
  }
 }
 static readonly Song[] songs={
  new Song("YoureNotAlone.wav","You're Not Alone!","Final Fantasy IX"),
  new Song("The Cosmic Wheel.mp3"),new Song("Stargazing.mp3"),new Song("Bustle of the Capital.mp3"),
  new Song("Words Unspoken - Pso'Xja.mp3","Words Unspoken · Pso'Xja"),
  new Song("The Sanctuary of Zi'Tah.mp3"),new Song("FFXI Music Grav'iton.mp3","Grav'iton")
 };
 readonly Random shuffle=new Random();
 readonly HashSet<string> failedSongs=new HashSet<string>();
 readonly Stack<Song> past=new Stack<Song>(),future=new Stack<Song>();
 Song current;
 MediaPlayer audio=new MediaPlayer();
 bool playing,loaded,ticking,opening=true;
 Slider seek,volume;TextBlock elapsed,duration,percent,songNote,songTitle;Button play,mute,picker;
 Border[] meters=new Border[5];double phase;
 Forms.ToolStripMenuItem trayPlay,trayMute;
 static string Clock(double seconds)=>TimeSpan.FromSeconds(Math.Max(0,seconds)).ToString(@"m\:ss");

 static string SongPath(Song song)=>Path.IsPathRooted(song.FileName)?song.FileName:Asset(song.FileName);
 static readonly string[] MusicExtensions={".mp3",".wav",".wma"};
 static bool SupportedMusic(string path)=>!string.IsNullOrWhiteSpace(path)&&Path.IsPathRooted(path)&&
  MusicExtensions.Contains(Path.GetExtension(path),StringComparer.OrdinalIgnoreCase);
 static Song ImportedSong(string path){
  var known=songs.FirstOrDefault(song=>string.Equals(song.FileName,Path.GetFileName(path),StringComparison.OrdinalIgnoreCase));
  return new Song(path,known?.Title,known?.Game??"Local music");
 }
 IEnumerable<Song> Library(){
  var builtIn=songs.Where(s=>File.Exists(SongPath(s))).ToArray();
  var paths=new HashSet<string>(builtIn.Select(SongPath),StringComparer.OrdinalIgnoreCase);
  return builtIn.Concat((prefs.musicFiles??Array.Empty<string>()).Where(SupportedMusic).Where(paths.Add).Select(ImportedSong));
 }
 bool InLibrary(Song song)=>!Path.IsPathRooted(song.FileName)||
  (prefs.musicFiles??Array.Empty<string>()).Contains(song.FileName,StringComparer.OrdinalIgnoreCase);

 // Persist the unplayed songs, so even short sessions make their way through the library.
 // At launch the prior opening takes precedence if there are only two playable songs.
 static string Draw(Preferences p,string[] available,bool launch,Random rng){
  if(available.Length==0)return null;
  var bag=(p.remainingTracks??Array.Empty<string>()).Where(available.Contains).Distinct().ToList();
  var allowed=available.Where(x=>!launch||x!=p.lastOpening||available.Length==1).ToArray();
  if(allowed.Length>1)allowed=allowed.Where(x=>x!=p.lastTrack).ToArray();
  if(!bag.Any(allowed.Contains)){
   // If the only remaining song was the previous opening, defer it behind the new opener.
   var fresh=available.Except(bag).ToList();
   for(int i=fresh.Count-1;i>0;i--){int j=rng.Next(i+1);var tmp=fresh[i];fresh[i]=fresh[j];fresh[j]=tmp;}
   bag.AddRange(fresh);
  }
  string next=bag.First(allowed.Contains);
  p.remainingTracks=bag.Where(x=>x!=next).ToArray();
  return next;
 }
 static void Remember(Preferences p,string file,bool launch){
  if(launch)p.lastOpening=file;
  p.lastTrack=file;
  p.remainingTracks=(p.remainingTracks??Array.Empty<string>()).Where(x=>x!=file).ToArray();
 }
 bool Available(Song song)=>InLibrary(song)&&!failedSongs.Contains(song.FileName)&&File.Exists(SongPath(song));
 FrameworkElement Player(){
  var equalizer=Row();equalizer.Width=30;equalizer.Height=26;
  for(int i=0;i<5;i++){meters[i]=new Border{Height=5+i*2,Width=3,Background=B(Aqua),CornerRadius=new CornerRadius(2),Margin=M(1,0,1,0),VerticalAlignment=VerticalAlignment.Center};equalizer.Children.Add(meters[i]);}
  songTitle=Line("Soundtrack",15,White,true);songNote=Line("Shuffle",12,Muted);
  var tile=Box(equalizer,"#122B38",8,9,"#295365");tile.VerticalAlignment=VerticalAlignment.Center;
  picker=Btn("",null,ChooseSong,"plain","Choose a song");
  picker.Padding=M(4,5,6,5);picker.HorizontalContentAlignment=HorizontalAlignment.Stretch;
  picker.Content=Col("Auto * Auto",Gap(tile,0,0,12),Stack(songTitle,Gap(songNote,0,3)),Gap(I("\uE70E",13,Muted),4));
  play=IconBtn("\uE768","Play",TogglePlay);play.Background=B("#203646");play.BorderBrush=B("#41586B");
  mute=IconBtn("\uE767","Mute",ToggleMute);
  var transport=Row(IconBtn("\uE892","Previous song",PreviousTrack),play,IconBtn("\uE893","Next song",NextTrack));
  elapsed=Line("0:00",12,Muted);duration=Line("–:––",12,Muted);percent=Right(Line("",12,Muted));
  seek=new Slider{Minimum=0,Maximum=1,IsEnabled=false,SmallChange=1,LargeChange=10};
  volume=new Slider{Minimum=0,Maximum=100,Value=prefs.volume,Foreground=B(Gold),SmallChange=1,LargeChange=5};
  AutomationProperties.SetName(seek,"Song position");AutomationProperties.SetName(volume,"Music volume");
  seek.ValueChanged+=(s,e)=>{if(loaded&&!ticking){audio.Position=TimeSpan.FromSeconds(seek.Value);elapsed.Text=Clock(seek.Value);}};
  volume.ValueChanged+=(s,e)=>{prefs.volume=(int)Math.Round(volume.Value);if(prefs.volume>0)prefs.muted=false;AudioUI();SaveSoon();};
  var player=Col("1.15* Auto 1.5* 20 175",picker,Gap(transport,6,0,8),Col("37 * 37",elapsed,Gap(seek,5,0,12),Right(duration)),null,Col("42 * 40",mute,volume,percent));
  player.ColumnDefinitions[0].MinWidth=291;player.ColumnDefinitions[0].MaxWidth=340;
  var border=new Border{Background=B("#0E1C2B"),BorderBrush=B("#2B4155"),BorderThickness=M(0,1),Child=player,Padding=M(22,0,28,0)};
  var tick=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(110)};
  tick.Tick+=(s,e)=>{
   if((!IsVisible&&!testing)||!loaded)return;
   ticking=true;try{if(!seek.IsMouseCaptureWithin)seek.Value=audio.Position.TotalSeconds;elapsed.Text=Clock(audio.Position.TotalSeconds);}finally{ticking=false;}
   phase+=.42;for(int i=0;i<5;i++)meters[i].Height=playing&&!prefs.muted&&prefs.volume>0&&Motion?6+15*Math.Abs(Math.Sin(phase+i*1.35)*Math.Cos(.32*phase+i)):5+(i%3)*3;
  };tick.Start();AudioUI();return border;
 }
 void ChooseSong(){
  if(shade.Visibility==Visibility.Visible)return;
  var library=Library().ToArray();
  var intro=library.Length==0?"Add your own MP3, WAV or WMA files to start the soundtrack.":
   "Choose a song or let Guardian shuffle your playlist.";
  var list=Stack(Gap(T(intro,13,Muted),0,0,0,10),
   Gap(Row(Btn("Add music files",null,()=>AddSoundtrack(false)),Gap(Btn("Add a music folder",null,()=>AddSoundtrack(true)),8)),0,0,0,12));
  foreach(var song in library){
   bool here=string.Equals(song.FileName,current?.FileName,StringComparison.OrdinalIgnoreCase);
   var b=Btn("",null,()=>{Dismiss();SelectSong(song);},"plain",song.Title);
   b.IsEnabled=File.Exists(SongPath(song));b.HorizontalContentAlignment=HorizontalAlignment.Stretch;
   b.Content=Col("26 * Auto",here?I("check",16,Aqua):null,Line(song.Title,14,here?Aqua:White,here),Line(!b.IsEnabled?"Missing":failedSongs.Contains(song.FileName)?"Retry":song.Game,12,Muted));
   if(here)b.Background=B("#193445");
   list.Children.Add(Path.IsPathRooted(song.FileName)?
    Col("* 8 Auto",b,null,Btn("Remove",null,()=>RemoveSong(song),"plain","Remove "+song.Title+" from the playlist")):(FrameworkElement)b);
  }
  Dialog("Soundtrack",list,"Close");
 }
 void AddSoundtrack(bool folder){
  Dismiss();
  try{
   string[] paths;
   if(folder){
    using(var dialog=new Forms.FolderBrowserDialog{Description="Choose a folder containing music files",ShowNewFolderButton=false})
     paths=dialog.ShowDialog()==Forms.DialogResult.OK?Directory.GetFiles(dialog.SelectedPath):Array.Empty<string>();
   }else{
    var dialog=new OpenFileDialog{Title="Add music to Guardian",Filter="Audio files (*.mp3;*.wav;*.wma)|*.mp3;*.wav;*.wma",Multiselect=true,CheckFileExists=true};
    paths=dialog.ShowDialog(this)==true?dialog.FileNames:Array.Empty<string>();
   }
   AddMusicFiles(paths);
   ChooseSong();
  }catch(Exception e){Tell("Could not add music",e.Message);}
 }
 void AddMusicFiles(IEnumerable<string> paths){
  var incoming=paths.Where(SupportedMusic).Where(File.Exists).ToArray();
  if(incoming.Length==0)return;
  prefs.musicFiles=(prefs.musicFiles??Array.Empty<string>()).Concat(incoming).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
  foreach(var path in incoming)failedSongs.Remove(path);
  Persist();
  if(current==null){playing=prefs.autoplay;NextTrack();}
 }
 void RemoveSong(Song song){
  Dismiss();
  prefs.musicFiles=(prefs.musicFiles??Array.Empty<string>()).Where(path=>!string.Equals(path,song.FileName,StringComparison.OrdinalIgnoreCase)).ToArray();
  Persist();
  if(string.Equals(song.FileName,current?.FileName,StringComparison.OrdinalIgnoreCase))NextTrack();
  ChooseSong();
 }
 void InitAudio(){playing=prefs.autoplay;NextTrack();}
 void SelectSong(Song song){
  failedSongs.Remove(song.FileName);
  future.Clear();
  if(current==null)playing=true;
  if(loaded&&current.FileName!=song.FileName)past.Push(current);
  OpenSong(song);
 }
 void PreviousTrack(){
  while(past.Count>0){
   var previous=past.Pop();if(!Available(previous))continue;
   if(loaded)future.Push(current);
   OpenSong(previous);return;
  }
  if(loaded){audio.Position=TimeSpan.Zero;seek.Value=0;}
 }
 void NextTrack(){
  Song next=null;
  while(future.Count>0&&next==null){var candidate=future.Pop();if(Available(candidate))next=candidate;}
  if(next==null){
   var library=Library().Where(Available).ToArray();
   var name=Draw(prefs,library.Select(s=>s.FileName).ToArray(),opening,shuffle);
   next=library.FirstOrDefault(s=>s.FileName==name);
  }
  if(loaded&&Available(current)&&current.FileName!=next?.FileName)past.Push(current);
  OpenSong(next);
 }
 void OpenSong(Song song){
  // Keep callbacks from an old decoder from advancing a newly selected song.
  var old=audio;var player=audio=new MediaPlayer();old.Close();
  current=song;loaded=false;seek.IsEnabled=false;seek.Value=0;seek.Maximum=1;
  elapsed.Text="0:00";duration.Text="–:––";
  if(song==null)playing=false;
  songTitle.Text=song?.Title??"Soundtrack";
  songNote.Text=song==null?"Add music to shuffle":song.Game+"   ·   Shuffle";
  songTitle.ToolTip=songTitle.Text; songNote.ToolTip=songNote.Text;
  AutomationProperties.SetName(picker,"Choose a song. "+songTitle.Text);
  AudioUI();
  if(song==null)return;
  player.MediaOpened+=(s,e)=>{
   if(player!=audio)return;
   if(!player.NaturalDuration.HasTimeSpan||player.NaturalDuration.TimeSpan.TotalSeconds<=0){SkipFailed(song);return;}
   loaded=true;seek.Maximum=player.NaturalDuration.TimeSpan.TotalSeconds;
   duration.Text=Clock(seek.Maximum);duration.ToolTip=duration.Text;seek.IsEnabled=true;
   Remember(prefs,song.FileName,opening);opening=false;Persist();
   if(playing)player.Play();
  };
  player.MediaEnded+=(s,e)=>{if(player==audio)NextTrack();};
  player.MediaFailed+=(s,e)=>{if(player==audio)SkipFailed(song);};
  try{player.Open(new Uri(SongPath(song)));if(playing)player.Play();}
  catch(Exception){if(player==audio)SkipFailed(song);}
 }
 void SkipFailed(Song song){
  failedSongs.Add(song.FileName);loaded=false;NextTrack();
 }
 void TogglePlay(){
  if(current==null){if(!Library().Any(s=>File.Exists(SongPath(s)))){ChooseSong();return;}failedSongs.Clear();playing=true;NextTrack();return;}
  playing=!playing;if(playing)audio.Play();else audio.Pause();AudioUI();
 }
 void ToggleMute(){if(prefs.volume==0){volume.Value=25;prefs.muted=false;}else prefs.muted=!prefs.muted;AudioUI();Persist();}
 void AudioUI(){
  bool silent=prefs.muted||prefs.volume==0;audio.Volume=prefs.volume/100.0;audio.IsMuted=silent||testing;
  percent.Text=prefs.volume+"%";percent.ToolTip=percent.Text;
  play.Content=I(playing?"\uE769":"\uE768",18,Gold);play.ToolTip=playing?"Pause":"Play";
  mute.Content=I(silent?"\uE74F":"\uE767",18,silent?Gold:White);mute.ToolTip=silent?"Unmute":"Mute";
  AutomationProperties.SetName(play,(string)play.ToolTip);AutomationProperties.SetName(mute,(string)mute.ToolTip);
  if(trayPlay!=null){trayPlay.Text=playing?"Pause music":"Play music";trayMute.Text=silent?"Unmute":"Mute";}
 }
}
}
