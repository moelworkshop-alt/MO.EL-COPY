using System.IO;
using System.Linq;
using System.Windows;

namespace MOEL.Copy;

public partial class App : System.Windows.Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        if (e.Args.Length > 0)
            MOEL.Copy.MainWindow.InitialSources = e.Args
                .Where(path => File.Exists(path) || Directory.Exists(path))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
    }
}
