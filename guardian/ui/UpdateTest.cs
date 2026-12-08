using System;
using System.IO;
using System.Reflection;

namespace Altonis {
public partial class Guardian {
 static void RequireUpdateTest(bool condition,string message){
  if(!condition)throw new InvalidOperationException(message);
 }

 static int UpdateTest(string[] args){
  if(args.Length<3)return 2;
  var folder=Path.GetFullPath(args[1]);
  if(!Directory.Exists(folder))return 2;
  var log=Path.Combine(folder,"guardian-update-tests.txt");
  try{
   var self=Assembly.GetExecutingAssembly().Location;
   var sourceHash=GuardianRelease.Hash(self);
   string manifest="{\"schema\":1,\"version\":\""+GuardianRelease.Current.ToString(3)+"\",\"bytes\":"+
    new FileInfo(self).Length+",\"sha256\":\""+sourceHash+"\",\"notes\":\"Test release\"}";
   var parsed=GuardianRelease.Parse(manifest);
   RequireUpdateTest(parsed.Version==GuardianRelease.Current,"Release version did not parse.");
   foreach(string bad in new[]{manifest.Replace("\"schema\":1","\"schema\":2"),
       manifest.Replace("\"bytes\":"+parsed.Bytes,"\"bytes\":16777217"),
       manifest.Replace(sourceHash,"bad"),manifest.Replace(GuardianRelease.Current.ToString(3),"../9.0.0")}){
    bool rejected=false;
    try{GuardianRelease.Parse(bad);}catch(InvalidDataException){rejected=true;}
    RequireUpdateTest(rejected,"Malformed release was accepted.");
   }

   if(args[2]=="online"||args[2]=="network"){
    var online=GuardianRelease.Check().GetAwaiter().GetResult();
    if(args[2]=="online")
     RequireUpdateTest(online.Version==parsed.Version&&online.Sha256==sourceHash&&online.Bytes==parsed.Bytes,
                       "The public channel differs from this build.");
    File.WriteAllText(log,"Read the live GitHub update listing for Guardian "+online.Version.ToString(3)+".");
    return 0;
   }

   string target=Path.Combine(folder,GuardianRelease.Executable);
   string staged=Path.Combine(folder,".guardian-update-00000000000000000000000000000000.exe");
   File.Copy(args[2],target);
   File.Copy(self,staged);
   string oldHash=GuardianRelease.Hash(target);
   bool stopped=false;
   try{GuardianRelease.Replace(staged,oldHash,new string('0',64));}catch(InvalidDataException){stopped=true;}
   RequireUpdateTest(stopped&&GuardianRelease.Hash(target)==oldHash,"Bad checksum was applied.");
   var backup=GuardianRelease.Replace(staged,oldHash,sourceHash);
   RequireUpdateTest(GuardianRelease.Hash(target)==sourceHash&&GuardianRelease.Hash(backup)==oldHash,
                     "Atomic replacement or previous-version backup failed.");
   File.Replace(backup,target,null);
   RequireUpdateTest(GuardianRelease.Hash(target)==oldHash,"Previous-version recovery failed.");
   GuardianRelease.ClearStaging(folder);
   RequireUpdateTest(!File.Exists(staged),"Staged worker was not cleared.");
   File.WriteAllText(log,"Passed: manifest validation, checksum rejection, atomic install, backup, rollback and staging cleanup.");
   return 0;
  }catch(Exception e){
   File.WriteAllText(log,e.ToString());
   return 1;
  }
 }
}
}
