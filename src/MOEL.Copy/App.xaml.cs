using System.Windows;
namespace MOEL.Copy;
public partial class App : System.Windows.Application
{
 protected override void OnStartup(StartupEventArgs e)
 {
  base.OnStartup(e);
  if (e.Args.Length > 0) MainWindow.InitialSources = e.Args.Where(File.Exists).Concat(e.Args.Where(Directory.Exists)).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
 }
}
