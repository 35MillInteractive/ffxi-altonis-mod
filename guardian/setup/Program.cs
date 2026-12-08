using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

[assembly: AssemblyTitle("FFXI Altonis Mod Setup")]
[assembly: AssemblyProduct("FFXI Altonis Mod Setup")]
[assembly: AssemblyVersion("2.9.1.0")]
[assembly: AssemblyFileVersion("2.9.1.0")]

namespace Altonis.Setup {
internal static class Program {
 [STAThread]
 internal static int Main(string[] args) {
  if (args.Length == 3 && args[0] == "--test-setup") return SetupTest.Run(args[1], args[2]);
  try {
   var app = new Application();
   var assembly = Assembly.GetExecutingAssembly();
   Window window;
   using (var markup = assembly.GetManifestResourceStream("Setup.xaml"))
    window = (Window)XamlReader.Load(markup);
   using (var image = assembly.GetManifestResourceStream("harbor.jpg")) {
    var art = new BitmapImage();
    art.BeginInit();
    art.CacheOption = BitmapCacheOption.OnLoad;
    art.StreamSource = image;
    art.EndInit();
    ((Border)window.FindName("Harbor")).Background = new ImageBrush(art) {
     Stretch = Stretch.UniformToFill, AlignmentX = AlignmentX.Right,
    };
   }
   var nativeIcon = System.Drawing.Icon.ExtractAssociatedIcon(assembly.Location);
   if (nativeIcon != null) {
    using (nativeIcon) {
     window.Icon = System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(
      nativeIcon.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
    }
   }
   Connect(window);
   return app.Run(window);
  } catch (Exception error) {
   MessageBox.Show(error.Message, "Altonis Setup", MessageBoxButton.OK, MessageBoxImage.Error);
   return 1;
  }
 }

 static void Connect(Window window) {
  var kitPath = (TextBox)window.FindName("KitPath");
  var status = (TextBlock)window.FindName("Status");
  var browse = (Button)window.FindName("Browse");
  var install = (Button)window.FindName("InstallSetup");
  var close = (Button)window.FindName("CloseSetup");
  var activity = (ProgressBar)window.FindName("Activity");
  var open = (CheckBox)window.FindName("OpenAfter");
  string folder = Installer.DefaultFolder;
  bool busy = false;
  ((TextBlock)window.FindName("VersionText")).Text = "Guardian " + Installer.Version + "  ·  Windows setup";
  ((TextBlock)window.FindName("Destination")).Text = folder;
  string nearby = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Installer.Kit);
  if (File.Exists(nearby)) kitPath.Text = nearby;
  status.Text = kitPath.Text.Length == 0 ? "Choose the Guardian kit supplied with Setup." : "Guardian kit found beside Setup.";
  install.IsEnabled = kitPath.Text.Length != 0;
  window.Closing += (sender, args) => args.Cancel = busy;
  close.Click += (sender, args) => window.Close();
  browse.Click += (sender, args) => {
   var select = new OpenFileDialog { Title = "Select the Guardian kit", Filter = "Guardian ZIP (*.zip)|*.zip", CheckFileExists = true };
   if (select.ShowDialog(window) == true) {
    kitPath.Text = select.FileName;
    status.Text = "";
    install.IsEnabled = true;
   }
  };
  install.Click += async (sender, args) => {
   if (busy) return;
   busy = true;
   browse.IsEnabled = install.IsEnabled = close.IsEnabled = open.IsEnabled = false;
   activity.Visibility = Visibility.Visible;
   var kit = kitPath.Text;
   var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
   try {
    string link = await Task.Run(() => Installer.Install(kit, folder, desktop,
      message => window.Dispatcher.Invoke(() => { status.Text = message; })));
    status.Text = "Installed and verified. Desktop shortcut created.";
    close.Content = "Finish";
    if (open.IsChecked == true) {
     try {
      Process.Start(new ProcessStartInfo(Path.Combine(folder, Installer.Executable)) {
       WorkingDirectory = folder, UseShellExecute = true,
      })?.Dispose();
     } catch {
      status.Text += " Open Guardian from " + Path.GetFileName(link) + ".";
     }
    }
   } catch (Exception error) {
    status.Text = error.Message;
    browse.IsEnabled = install.IsEnabled = open.IsEnabled = true;
   } finally {
    busy = false;
    close.IsEnabled = true;
    activity.Visibility = Visibility.Collapsed;
   }
  };
 }
}
}
