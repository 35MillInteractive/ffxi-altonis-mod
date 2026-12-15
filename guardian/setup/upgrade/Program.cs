using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Altonis.SetupUpgrade {
internal static class Program {
 const string Guardian = "FFXI Altonis Mod.exe";
 const string Setup = "FFXI-Altonis-Guardian-Setup.exe";
 static readonly Uri Release = new Uri(
  "https://github.com/35MillInteractive/ffxi-altonis-mod/releases/download/setup-" + Pin.Version + "/" + Setup);
 static readonly Version Version = new Version(Pin.Version + ".0");
 static readonly Regex Staged = new Regex(@"\A\.guardian-update-[0-9a-f]{32}\.exe\z");
 static readonly Regex Digest = new Regex(@"\A[0-9a-f]{64}\z");

 [STAThread]
 static int Main(string[] args) {
  bool local = args.Length == 3 && args[0] == "--test-local-handoff";
  bool test = local || (args.Length == 2 && args[0] == "--test-setup-handoff");
  string report = test ? Path.Combine(Path.GetFullPath(args[args.Length - 1]), "handoff.txt") : null;
  try {
   if (!test) {
    if (args.Length == 2 && args[0] == "--continue-setup") ReleaseFolder(args[1]);
    else {
     WaitForGuardian(args);
     ContinueOutsideGuardian();
     return 0;
    }
   }
   LaunchSetup(test ? Path.GetDirectoryName(report) : null, local ? args[1] : null).GetAwaiter().GetResult();
   if (test) File.WriteAllText(report, "Verified " + (local ? "local" : "GitHub") + " Setup version, checksum and harness.");
   return 0;
  } catch (Exception ex) {
   if (test) File.WriteAllText(report, ex.ToString());
   else MessageBox.Show(ex.Message + "\n\nRun Guardian Setup from the GitHub release page to retry.",
                       "Guardian update", MessageBoxButtons.OK, MessageBoxIcon.Error);
   return 1;
  }
 }

 // Setup replaces the whole app directory. A waiting helper mapped there would lock its own update.
 static void ContinueOutsideGuardian() {
  var source = Assembly.GetExecutingAssembly().Location;
  string cache = Path.Combine(Path.GetTempPath(), "Guardian handoff " + Hash(source) + ".exe");
  if (!File.Exists(cache)) File.Copy(source, cache);
  if ((File.GetAttributes(cache) & FileAttributes.ReparsePoint) != 0 || Hash(cache) != Hash(source))
   throw new IOException("The temporary update helper could not be verified.");
  using (var child = Process.Start(new ProcessStartInfo(cache) {
   UseShellExecute = false, WorkingDirectory = Path.GetDirectoryName(cache),
   Arguments = "--continue-setup \"" + source + "\""
  })) {
   if (child == null) throw new IOException("The temporary update helper could not start.");
  }
 }

 static void ReleaseFolder(string source) {
  var here = Assembly.GetExecutingAssembly().Location;
  if (!Staged.IsMatch(Path.GetFileName(source)) || !Path.IsPathRooted(source)
      || !File.Exists(Path.Combine(Path.GetDirectoryName(source), Guardian))
      || !string.Equals(here, Path.Combine(Path.GetTempPath(), "Guardian handoff " + Hash(here) + ".exe"),
                        StringComparison.OrdinalIgnoreCase))
   throw new InvalidDataException("Start the update from Guardian Settings.");
  for (int i = 0; ; i++) {
   if (!File.Exists(source)) return;
   if ((File.GetAttributes(source) & FileAttributes.ReparsePoint) != 0 || Hash(source) != Hash(here))
    throw new IOException("The update helper changed.");
   try { File.Delete(source); return; }
   catch (UnauthorizedAccessException) when (i < 100) { Thread.Sleep(100); }
   catch (IOException) when (i < 100) { Thread.Sleep(100); }
  }
 }

 static string Hash(string file) {
  using (var sha = SHA256.Create())
  using (var stream = File.OpenRead(file))
   return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
 }

 static void WaitForGuardian(string[] args) {
  var helper = Assembly.GetExecutingAssembly().Location;
  if (args.Length != 4 || args[0] != "--apply-guardian-update" || !Staged.IsMatch(Path.GetFileName(helper))
      || !int.TryParse(args[1], out int pid) || pid <= 0 || pid == Process.GetCurrentProcess().Id
      || !Digest.IsMatch(args[2]) || !Digest.IsMatch(args[3]) || Hash(helper) != args[3])
   throw new InvalidDataException("Start the update from Guardian Settings.");
  var previous = Path.Combine(Path.GetDirectoryName(helper), Guardian);
  if ((File.GetAttributes(previous) & FileAttributes.ReparsePoint) != 0 || Hash(previous) != args[2]
      || AssemblyName.GetAssemblyName(previous).Version >= Version)
   throw new InvalidDataException("The Guardian installation changed during the update.");

  Process parent;
  try { parent = Process.GetProcessById(pid); } catch (ArgumentException) { return; }
  using (parent)
   if (!parent.WaitForExit(30000)) throw new IOException("Exit the old Guardian tray app and try again.");
 }

 static async Task Download(string file) {
  using (var cancel = new CancellationTokenSource(TimeSpan.FromMinutes(2)))
  using (var handler = new HttpClientHandler { AllowAutoRedirect = false, SslProtocols = SslProtocols.Tls12 })
  using (var http = new HttpClient(handler)) {
   var next = Release;
   for (int redirects = 0; redirects <= 2; redirects++) {
    using (var response = await http.GetAsync(next, HttpCompletionOption.ResponseHeadersRead, cancel.Token)) {
     int status = (int)response.StatusCode;
     if (status == 301 || status == 302 || status == 303 || status == 307 || status == 308) {
      var location = response.Headers.Location;
      if (location == null || !location.IsAbsoluteUri || location.Scheme != Uri.UriSchemeHttps
          || location.Host != "release-assets.githubusercontent.com" || !location.IsDefaultPort
          || location.UserInfo.Length != 0)
       throw new InvalidDataException("GitHub redirected Setup to an unexpected download host.");
      next = location;
      continue;
     }
     response.EnsureSuccessStatusCode();
     if (response.Content.Headers.ContentLength is long length && length != Pin.Bytes)
      throw new InvalidDataException("The Guardian Setup download has an unexpected size.");
     using (var source = await response.Content.ReadAsStreamAsync())
     using (var target = new FileStream(file, FileMode.CreateNew, FileAccess.Write, FileShare.None)) {
      var block = new byte[65536];
      int count, total = 0;
      while ((count = await source.ReadAsync(block, 0, block.Length, cancel.Token)) != 0) {
       total += count;
       if (total > Pin.Bytes) throw new InvalidDataException("The Guardian Setup download is too large.");
       target.Write(block, 0, count);
      }
      if (total != Pin.Bytes) throw new InvalidDataException("The Guardian Setup download is incomplete.");
     }
     return;
    }
   }
   throw new IOException("GitHub redirected the download too many times.");
  }
 }

 static async Task LaunchSetup(string fixture, string localFile) {
  string folder = Path.Combine(Path.GetTempPath(), "altonis-setup-" + Guid.NewGuid().ToString("N"));
  Directory.CreateDirectory(folder);
  string file = Path.Combine(folder, Setup);
  try {
   if (localFile == null) await Download(file);
   else File.Copy(localFile, file);
   if (new FileInfo(file).Length != Pin.Bytes || Hash(file) != Pin.Sha256)
    throw new InvalidDataException("The Guardian Setup download failed verification.");
   var assembly = AssemblyName.GetAssemblyName(file);
   if (assembly.Name != "FFXI-Altonis-Guardian-Setup" || assembly.Version != Version)
    throw new InvalidDataException("The Guardian Setup version is incorrect.");
   using (var setup = Process.Start(new ProcessStartInfo(file) {
    WorkingDirectory = folder,
    UseShellExecute = false,
    Arguments = fixture == null ? "" : "--test-setup \"" + fixture + "\"",
   })) {
    if (setup == null) throw new IOException("Could not open Guardian Setup.");
    setup.WaitForExit();
    if (setup.ExitCode != 0) throw new IOException("Guardian Setup ended before completing the installation.");
   }
  } finally {
   File.Delete(file);
   Directory.Delete(folder);
  }
 }
}
}
