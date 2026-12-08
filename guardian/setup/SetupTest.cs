using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Markup;

namespace Altonis.Setup {
internal static class SetupTest {
 internal static int Run(string fixture) {
  string log = Path.Combine(fixture, "results.txt");
  try {
   if (!Directory.Exists(fixture)) return 2;
   using (var xaml = Assembly.GetExecutingAssembly().GetManifestResourceStream("Setup.xaml")) {
    var window = (Window)XamlReader.Load(xaml);
    Check(window.FindName("InstallSetup") != null && window.FindName("Harbor") != null, "Setup window markup did not load.");
    window.Close();
   }
   string desktop = Directory.CreateDirectory(Path.Combine(fixture, "Desktop")).FullName;
   string destination = Path.Combine(fixture, "Installed Guardian");
   bool rejected = false;
   using (var bad = new MemoryStream(new byte[] { 1, 2, 3 }))
    try { Installer.Install(bad, destination, desktop, _ => {}); }
    catch (InvalidDataException) { rejected = true; }
   Check(rejected && !Directory.Exists(destination) && Directory.GetFiles(desktop).Length == 0,
    "An invalid kit changed the installation or desktop.");

   string occupied = Path.Combine(desktop, Installer.Shortcut);
   File.WriteAllText(occupied, "Unrelated shortcut fixture");
   string shortcut;
   using (var kit = Installer.EmbeddedKit())
    shortcut = Installer.Install(kit, destination, desktop, _ => {});
   Check(shortcut != occupied && File.ReadAllText(occupied) == "Unrelated shortcut fixture",
    "An existing shortcut was overwritten.");
   Check(Installer.ShortcutMatches(shortcut, destination), "The created desktop shortcut was incorrect.");
   Check(File.Exists(Path.Combine(destination, "payload", "altonis.zip")), "The installed payload was missing.");
   bool stopped = false;
   using (var kit = Installer.EmbeddedKit())
    try { Installer.Install(kit, destination, desktop, _ => {}); }
    catch (IOException) { stopped = true; }
   Check(stopped && Installer.ShortcutMatches(shortcut, destination), "A repeated install modified the existing shortcut.");
   Check(Directory.GetDirectories(fixture, ".altonis-setup-*").Length == 0, "Setup left a staging directory.");
   File.WriteAllText(log, "Passed: window markup, invalid kit rejection, verified first install, desktop shortcut, shortcut collision, repeat install, staging cleanup.");
   return 0;
  } catch (Exception error) {
   File.WriteAllText(log, error.ToString());
   return 1;
  }
 }

 static void Check(bool condition, string message) {
  if (!condition) throw new InvalidOperationException(message);
 }
}
}
