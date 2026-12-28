using System.IO;
using System.Windows;

namespace MOEL.Copy;

public partial class App : System.Windows.Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var args = e.Args;
        var pasteIndex = Array.FindIndex(args, x => string.Equals(x, "--paste-here", StringComparison.OrdinalIgnoreCase));
        if (pasteIndex >= 0)
        {
            if (pasteIndex + 1 < args.Length && Directory.Exists(args[pasteIndex + 1]))
                MOEL.Copy.MainWindow.InitialDestination = args[pasteIndex + 1];

            try
            {
                var clipboardFiles = System.Windows.Clipboard.GetFileDropList();
                MOEL.Copy.MainWindow.InitialSources = clipboardFiles.Cast<string>()
                    .Where(path => File.Exists(path) || Directory.Exists(path))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToArray();
            }
            catch (Exception ex)
            {
                MOEL.Copy.MainWindow.StartupMessage = "خواندن کلیپ‌بورد ممکن نشد: " + ex.Message;
            }
        }
        else
        {
            MOEL.Copy.MainWindow.InitialSources = args
                .Where(path => File.Exists(path) || Directory.Exists(path))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }

        var window = new MainWindow();
        this.MainWindow = window;
        window.Show();
    }
}