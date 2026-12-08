using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using J=System.Collections.Generic.Dictionary<string,object>;

namespace Altonis {
internal sealed class GuardianRelease {
 internal const string Executable="FFXI Altonis Mod.exe";
 internal const string Channel="https://raw.githubusercontent.com/35MillInteractive/ffxi-altonis-mod/refs/heads/main/updates/";
 internal const string InstanceLock=@"Local\AltonisGuardian.App.v1";
 const int Limit=16*1024*1024;
 static readonly Regex ReleaseVersion=new Regex(@"\A(0|[1-9][0-9]{0,3})\.(0|[1-9][0-9]{0,3})\.(0|[1-9][0-9]{0,3})\z");
 static readonly Regex Digest=new Regex(@"\A[0-9a-f]{64}\z");
 static readonly Regex StagedName=new Regex(@"\A\.guardian-update-[0-9a-f]{32}\.exe\z");
 internal static Version Current=>Assembly.GetExecutingAssembly().GetName().Version;
 internal Version Version{get;}
 internal int Bytes{get;}
 internal string Sha256{get;}
 internal string Notes{get;}

 GuardianRelease(Version version,int bytes,string sha256,string notes){
  Version=version;
  Bytes=bytes;
  Sha256=sha256;
  Notes=notes;
 }

 internal static GuardianRelease Parse(string text){
  var json=new JavaScriptSerializer{MaxJsonLength=8192,RecursionLimit=8}.Deserialize<J>(text);
  if(json==null||!json.TryGetValue("schema",out var schema)||!Equals(schema,1)||
     !json.TryGetValue("version",out var tag)||!(tag is string version)||!ReleaseVersion.IsMatch(version)||
     !json.TryGetValue("bytes",out var length)||!(length is int bytes)||bytes<=0||bytes>Limit||
     !json.TryGetValue("sha256",out var sha)||!(sha is string digest)||!Digest.IsMatch(digest)||
     !json.TryGetValue("notes",out var note)||!(note is string notes)||notes.Length>700)
   throw new InvalidDataException("The GitHub update listing has an invalid format.");
  return new GuardianRelease(new Version(version+".0"),bytes,digest,notes);
 }

 static async Task<byte[]> Fetch(string relative,int limit){
  using(var cancel=new CancellationTokenSource(TimeSpan.FromSeconds(35)))
  using(var handler=new HttpClientHandler{AllowAutoRedirect=false,SslProtocols=SslProtocols.Tls12})
  using(var http=new HttpClient(handler))
  using(var response=await http.GetAsync(Channel+relative,HttpCompletionOption.ResponseHeadersRead,cancel.Token).ConfigureAwait(false)){
   response.EnsureSuccessStatusCode();
   if(response.Content.Headers.ContentLength>limit)throw new InvalidDataException("The GitHub update is larger than expected.");
   using(var body=await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
   using(var result=new MemoryStream()){
    var buffer=new byte[32768];
    int count;
    while((count=await body.ReadAsync(buffer,0,buffer.Length,cancel.Token).ConfigureAwait(false))!=0){
     if(result.Length+count>limit)throw new InvalidDataException("The GitHub update is larger than expected.");
     result.Write(buffer,0,count);
    }
    return result.ToArray();
   }
  }
 }

 internal static async Task<GuardianRelease> Check(){
  var bytes=await Fetch("stable.json?checked="+DateTimeOffset.UtcNow.ToUnixTimeSeconds(),8192).ConfigureAwait(false);
  return Parse(new UTF8Encoding(false,true).GetString(bytes));
 }

 internal async Task<string> Stage(string directory){
  if(Version<=Current)throw new InvalidOperationException("This Guardian update is already installed.");
  var name=Version.ToString(3)+"/"+Uri.EscapeDataString(Executable);
  var bytes=await Fetch(name,Bytes).ConfigureAwait(false);
  if(bytes.Length!=Bytes)throw new InvalidDataException("The Guardian download is incomplete.");
  string path=Path.Combine(directory,".guardian-update-"+Guid.NewGuid().ToString("N")+".exe");
  try{
   using(var file=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
    file.Write(bytes,0,bytes.Length);
    file.Flush(true);
   }
   if(Hash(path)!=Sha256||AssemblyVersion(path)!=Version)
    throw new InvalidDataException("The Guardian download does not match its release checksum and version.");
   return path;
  }catch{Remove(path);throw;}
 }

 internal static string Hash(string path){
  using(var input=File.OpenRead(path))
  using(var sha=SHA256.Create())
   return BitConverter.ToString(sha.ComputeHash(input)).Replace("-","").ToLowerInvariant();
 }

 static Version AssemblyVersion(string path){
  if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)
   throw new IOException("The Guardian update must use regular files in its app folder.");
  var assembly=AssemblyName.GetAssemblyName(path);
  if(assembly.Name!="FFXI Altonis Mod")throw new InvalidDataException("The file is not a Guardian executable.");
  return assembly.Version;
 }

 internal static void Remove(string path){
  if(path==null)return;
  try{File.Delete(path);}catch(IOException){}catch(UnauthorizedAccessException){}
 }

 internal static void ClearStaging(string directory){
  try{
   foreach(var file in Directory.GetFiles(directory,".guardian-update-*.exe"))
    if(StagedName.IsMatch(Path.GetFileName(file)))Remove(file);
  }catch(IOException){}catch(UnauthorizedAccessException){}
 }

 internal static string Replace(string staged,string expectedOld,string expectedNew){
  if(!StagedName.IsMatch(Path.GetFileName(staged))||!Digest.IsMatch(expectedOld)||!Digest.IsMatch(expectedNew))
   throw new InvalidDataException("The Guardian update arguments could not be verified.");
  string directory=Path.GetDirectoryName(staged);
  string target=Path.Combine(directory,Executable);
  string backup=Path.Combine(directory,".guardian-previous.exe");
  if(AssemblyVersion(staged)<=AssemblyVersion(target)||Hash(target)!=expectedOld||Hash(staged)!=expectedNew)
   throw new InvalidDataException("The Guardian version changed during the update. Open Settings and check again.");
  if(File.Exists(backup)&&(File.GetAttributes(backup)&FileAttributes.ReparsePoint)!=0)
   throw new IOException("Move the previous Guardian executable aside and retry the update.");
  // Windows keeps the running update helper mapped. Replace with a separate copy.
  string copy=Path.Combine(directory,".guardian-update-"+Guid.NewGuid().ToString("N")+".exe");
  try{
   File.Copy(staged,copy);
   if(Hash(copy)!=expectedNew)throw new IOException("Could not verify the staged Guardian executable.");
   File.Replace(copy,target,backup);
   return backup;
  }finally{Remove(copy);}
 }

 internal static int Finish(string[] args){
  try{
   if(args.Length!=4||!int.TryParse(args[1],out int pid)||pid<=0||pid==Process.GetCurrentProcess().Id)
    throw new InvalidDataException("Open Guardian and install the update from Settings.");
   string staged=Assembly.GetExecutingAssembly().Location;
   string target=Path.Combine(Path.GetDirectoryName(staged),Executable);
   Process parent=null;
   try{parent=Process.GetProcessById(pid);}catch(ArgumentException){}
   using(parent){
    if(parent!=null&&!parent.WaitForExit(30000))
     throw new IOException("Guardian is still open. Exit it and retry the update.");
   }
   string backup;
   using(var mutex=new Mutex(false,InstanceLock)){
    bool holds;
    try{holds=mutex.WaitOne(TimeSpan.FromSeconds(5));}catch(AbandonedMutexException){holds=true;}
    if(!holds)throw new IOException("Another Guardian window opened. Exit it and retry the update.");
    try{backup=Replace(staged,args[2],args[3]);}finally{mutex.ReleaseMutex();}
   }
   try{
    using(var next=Process.Start(new ProcessStartInfo(target){WorkingDirectory=Path.GetDirectoryName(target),UseShellExecute=false})){
     if(next==null||(next.WaitForExit(1800)&&next.ExitCode!=0))throw new IOException("The newer Guardian did not open.");
    }
   }catch{
    File.Replace(backup,target,null);
    Process.Start(new ProcessStartInfo(target){WorkingDirectory=Path.GetDirectoryName(target),UseShellExecute=false})?.Dispose();
    throw new IOException("Guardian restored the previous version after the new version failed to open.");
   }
   return 0;
  }catch(Exception e){
   MessageBox.Show(e.Message,"Guardian update",MessageBoxButton.OK,MessageBoxImage.Error);
   return 1;
  }
 }
}

public partial class Guardian {
 GuardianRelease availableUpdate;
 string updateStatus="Check GitHub for a newer version of Guardian.";
 bool checkingUpdate;
 TextBlock updateLine;
 Button checkUpdateButton,installUpdateButton;

 FrameworkElement UpdateSettings(){
  updateLine=T("",13,Muted);
  checkUpdateButton=Btn("Check for updates","\uE72C",CheckUpdate);
  installUpdateButton=Btn("Install and restart","check",OfferUpdate,"gold");
  ShowUpdateStatus();
  return Stack(Section("Guardian updates","\uE895"),Gap(updateLine,0,9,0,10),
               Gap(checkUpdateButton,0,0,0,8),installUpdateButton);
 }

 void ShowUpdateStatus(){
  if(updateLine==null)return;
  updateLine.Text=updateStatus;
  checkUpdateButton.IsEnabled=!checkingUpdate;
  installUpdateButton.Visibility=availableUpdate==null?Visibility.Collapsed:Visibility.Visible;
  installUpdateButton.IsEnabled=!checkingUpdate;
 }

 async void CheckUpdate(){
  if(checkingUpdate)return;
  checkingUpdate=true;
  availableUpdate=null;
  updateStatus="Checking GitHub…";
  ShowUpdateStatus();
  try{
   var release=await GuardianRelease.Check();
   if(release.Version>GuardianRelease.Current){
    availableUpdate=release;
    updateStatus="Guardian "+release.Version.ToString(3)+" is available. "+release.Notes;
   }else updateStatus="Guardian "+GuardianRelease.Current.ToString(3)+" is up to date.";
  }catch(Exception e){
   updateStatus="Could not check GitHub. "+(e is InvalidDataException?e.Message:"Check your connection and try again.");
  }finally{checkingUpdate=false;ShowUpdateStatus();}
 }

 void OfferUpdate(){
  if(busy){Tell("Guardian is working","Wait for the current operation to finish before updating.");return;}
  var release=availableUpdate;
  if(release==null)return;
  var message=T(release.Notes+"\n\nGuardian will download and verify the update, then restart.",14,White);
  Dialog("Install Guardian "+release.Version.ToString(3)+"?",message,"Install and restart",()=>InstallUpdate(release));
 }

 async void InstallUpdate(GuardianRelease release){
  if(busy||checkingUpdate)return;
  busy=checkingUpdate=true;
  operation="Guardian update";
  updateStatus="Downloading and verifying Guardian "+release.Version.ToString(3)+"…";
  ShowUpdateStatus();
  string staged=null;
  Process helper=null;
  try{
   string oldHash=GuardianRelease.Hash(Assembly.GetExecutingAssembly().Location);
   staged=await release.Stage(Base);
   helper=Process.Start(new ProcessStartInfo(staged){
    Arguments="--apply-guardian-update "+Process.GetCurrentProcess().Id+" "+oldHash+" "+release.Sha256,
    WorkingDirectory=Base,UseShellExecute=false,
   });
   if(helper==null)throw new IOException("Could not start the Guardian update worker.");
  }catch(Exception e){
   GuardianRelease.Remove(staged);
   updateStatus="Could not install the Guardian update. "+e.Message;
  }finally{
   busy=checkingUpdate=false;
   operation="";
   ShowUpdateStatus();
  }
  if(helper==null)return;
  helper.Dispose();
  Quit();
 }
}
}
