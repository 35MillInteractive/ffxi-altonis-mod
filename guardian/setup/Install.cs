using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Web.Script.Serialization;

namespace Altonis.Setup {
internal static class Installer {
 internal const string Version = "3.1.0";
 internal const string Executable = "FFXI Altonis Mod.exe";
 internal const string Shortcut = "FFXI Altonis Mod.lnk";

 internal static string DefaultFolder => Path.Combine(
  Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
  "Programs", "FFXI Altonis Mod 3.1");

 internal static string Hash(Stream input) {
  using (var sha = SHA256.Create())
   return BitConverter.ToString(sha.ComputeHash(input)).Replace("-", "").ToLowerInvariant();
 }

 internal static Stream EmbeddedKit() {
  return Assembly.GetExecutingAssembly().GetManifestResourceStream("guardian.zip")
   ?? throw new InvalidDataException("Setup is missing its installation files.");
 }

 internal static string Install(Stream kitFile, string folder, string desktop, Action<string> report) {
  folder = Path.GetFullPath(folder);
  desktop = Path.GetFullPath(desktop);
  if (Directory.Exists(folder) || File.Exists(folder))
   throw new IOException("Guardian already has a folder at this location. Open it from your desktop shortcut.");
  if (!Directory.Exists(desktop))
   throw new DirectoryNotFoundException("Windows could not locate your desktop folder.");

  string parent = Path.GetDirectoryName(folder);
  string stage = Path.Combine(parent, ".altonis-setup-" + Guid.NewGuid().ToString("N"));
  string link = ChooseShortcut(desktop);
  bool moved = false;
  try {
   report("Verifying the included installation files…");
   if (Hash(kitFile) != Package.Sha256)
    throw new InvalidDataException("Setup failed verification. Download a fresh copy from the Altonis GitHub release.");
   kitFile.Position = 0;
   {
    using (var archive = new ZipArchive(kitFile, ZipArchiveMode.Read, true)) {
     var manifestEntry = archive.GetEntry("SHA256.json");
     if (manifestEntry == null) throw new InvalidDataException("The kit is missing its verification manifest.");
     Dictionary<string,string> manifest;
     using (var reader = new StreamReader(manifestEntry.Open()))
      manifest = new JavaScriptSerializer().Deserialize<Dictionary<string,string>>(reader.ReadToEnd());
     if (manifest == null || !manifest.ContainsKey(Executable) ||
         !manifest.ContainsKey("payload/altonis.zip") || !manifest.ContainsKey("engine/bridge.py") ||
         !manifest.ContainsKey("runtime/python.exe") ||
         archive.Entries.Count != manifest.Count + 1)
      throw new InvalidDataException("The kit is missing required Guardian files.");

     Directory.CreateDirectory(stage);
     report("Installing and verifying Guardian files…");
     foreach (var entry in manifest) {
      CopyVerified(archive, entry.Key, entry.Value, stage);
     }
     CopyVerified(archive, "SHA256.json", null, stage);
    }
   }
   if (Directory.Exists(folder) || File.Exists(folder))
    throw new IOException("The installation folder became occupied. Choose another location.");
   Directory.Move(stage, folder);
   moved = true;
   report("Creating the desktop shortcut…");
   CreateShortcut(link, folder);
   return link;
  } catch {
   if (moved) {
    // Return the verified folder to its uniquely named staging path before cleanup.
    Directory.Move(folder, stage);
   }
   throw;
  } finally {
   if (Directory.Exists(stage)) Directory.Delete(stage, true);
  }
 }

 static void CopyVerified(ZipArchive archive, string name, string expected, string stage) {
  var parts = name.Split('/');
  if (parts.Any(part => part.Length == 0 || part == "." || part == ".." ||
      part.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || part.EndsWith(" ") || part.EndsWith(".")))
   throw new InvalidDataException("The kit contains an invalid file name.");
  var entry = archive.GetEntry(name);
  if (entry == null) throw new InvalidDataException("The kit is missing " + name + ".");
  string path = Path.Combine(stage, Path.Combine(parts));
  Directory.CreateDirectory(Path.GetDirectoryName(path));
  using (var input = entry.Open())
  using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None)) {
   input.CopyTo(output);
   output.Position = 0;
   if (expected != null && Hash(output) != expected)
    throw new InvalidDataException("Verification failed for " + name + ".");
  }
 }

 static string ChooseShortcut(string desktop) {
  string primary = Path.Combine(desktop, Shortcut);
  if (!File.Exists(primary)) return primary;
  string alternate = Path.Combine(desktop, "FFXI Altonis Mod (Guardian "+ Version + ").lnk");
  if (!File.Exists(alternate)) return alternate;
  throw new IOException("Two desktop shortcuts already use the Guardian name. Move one of them to another folder and retry.");
 }

 static void CreateShortcut(string path, string folder) {
  string temporary = Path.Combine(Path.GetDirectoryName(path), ".altonis-setup-" + Guid.NewGuid().ToString("N") + ".lnk");
  object shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell", true));
  try {
   dynamic link = ((dynamic)shell).CreateShortcut(temporary);
   try {
    link.TargetPath = Path.Combine(folder, Executable);
    link.WorkingDirectory = folder;
    link.IconLocation = Path.Combine(folder, Executable) + ",0";
    link.Description = "FFXI: Altonis Mod Guardian";
    link.Save();
   } finally { Marshal.FinalReleaseComObject(link); }
   if (!ShortcutMatches(temporary, folder))
    throw new IOException("Windows could not verify the Guardian shortcut.");
   File.Move(temporary, path);
  } finally {
   Marshal.FinalReleaseComObject(shell);
   if (File.Exists(temporary)) File.Delete(temporary);
  }
 }

 internal static bool ShortcutMatches(string path, string folder) {
  if (!File.Exists(path)) return false;
  object shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell", true));
  try {
   dynamic link = ((dynamic)shell).CreateShortcut(path);
   try {
    return string.Equals((string)link.TargetPath, Path.Combine(folder, Executable), StringComparison.OrdinalIgnoreCase) &&
     string.Equals((string)link.WorkingDirectory, folder, StringComparison.OrdinalIgnoreCase) &&
     string.IsNullOrEmpty((string)link.Arguments);
   } finally { Marshal.FinalReleaseComObject(link); }
  } finally { Marshal.FinalReleaseComObject(shell); }
 }
}
}
