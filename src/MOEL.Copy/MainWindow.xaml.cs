using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Threading;

namespace MOEL.Copy;

public partial class MainWindow : Window
{
    public static string[] InitialSources { get; set; } = [];
    public static string? InitialDestination { get; set; }
    public static string? StartupMessage { get; set; }
    private readonly ObservableCollection<QueueItem> items = [];
    private string? destination;
    private bool running;
    private CopyControl? activeControl;

    public MainWindow()
    {
        InitializeComponent();
        QueueList.ItemsSource = items;
        destination = InitialDestination;
        if (!string.IsNullOrWhiteSpace(destination))
            DestinationText.Text = "مقصد: " + destination;

        foreach (var path in InitialSources) AddPath(path);

        if (!string.IsNullOrWhiteSpace(StartupMessage))
            StatusText.Text = StartupMessage;
        else if (items.Count == 0 && !string.IsNullOrWhiteSpace(InitialDestination))
            StatusText.Text = "کلیپ‌بورد فایل معتبری برای کپی ندارد.";
        else if (items.Count > 0 && string.IsNullOrWhiteSpace(destination))
            Loaded += (_, _) => ChooseDestination_Click(this, new RoutedEventArgs());
        else if (items.Count > 0)
            StatusText.Text = "موارد کلیپ‌بورد به صف اضافه شدند؛ برای شروع انتقال کلیک کنید.";
    }

    private void AddPath(string path)
    {
        if ((File.Exists(path) || Directory.Exists(path)) &&
            !items.Any(x => string.Equals(x.Source, path, StringComparison.OrdinalIgnoreCase)))
            items.Add(new QueueItem(path));
    }

    private void AddFiles_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog { Multiselect = true, Title = "انتخاب فایل‌ها" };
        if (dialog.ShowDialog() == true)
            foreach (var file in dialog.FileNames) AddPath(file);
    }

    private void AddFolder_Click(object sender, RoutedEventArgs e)
    {
        using var dialog = new System.Windows.Forms.FolderBrowserDialog
        {
            Description = "پوشه‌ای را برای افزودن به صف انتخاب کنید",
            UseDescriptionForTitle = true,
            ShowNewFolderButton = false
        };
        if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            AddPath(dialog.SelectedPath);
    }

    private void Window_DragOver(object sender, System.Windows.DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop)
            ? System.Windows.DragDropEffects.Copy
            : System.Windows.DragDropEffects.None;
        e.Handled = true;
    }

    private void Window_Drop(object sender, System.Windows.DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop)) return;
        if (e.Data.GetData(System.Windows.DataFormats.FileDrop) is string[] paths)
            foreach (var path in paths) AddPath(path);
        StatusText.Text = "موارد انتخاب‌شده به صف اضافه شدند.";
        e.Handled = true;
    }

    private void ChooseDestination_Click(object sender, RoutedEventArgs e)
    {
        using var dialog = new System.Windows.Forms.FolderBrowserDialog
        {
            Description = "پوشه مقصد را انتخاب کنید",
            UseDescriptionForTitle = true
        };
        if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            destination = dialog.SelectedPath;
            DestinationText.Text = "مقصد: " + destination;
        }
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        if (running) return;
        items.Clear();
        StatusText.Text = "صف خالی شد";
    }

    private void Pause_Click(object sender, RoutedEventArgs e)
    {
        if (!running || activeControl is null) return;
        activeControl.Pause();
        PauseButton.IsEnabled = false;
        ResumeButton.IsEnabled = true;
        StatusText.Text = "انتقال متوقف شد";
    }

    private void Resume_Click(object sender, RoutedEventArgs e)
    {
        if (!running || activeControl is null) return;
        activeControl.Resume();
        PauseButton.IsEnabled = true;
        ResumeButton.IsEnabled = false;
        StatusText.Text = "انتقال ادامه دارد";
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        activeControl?.Cancel();
        StatusText.Text = "در حال لغو انتقال...";
        CancelButton.IsEnabled = false;
        PauseButton.IsEnabled = false;
        ResumeButton.IsEnabled = false;
    }

    private async void Start_Click(object sender, RoutedEventArgs e)
    {
        if (running) return;
        if (items.Count == 0)
        {
            StatusText.Text = "ابتدا فایل یا پوشه اضافه کنید.";
            return;
        }
        if (string.IsNullOrWhiteSpace(destination))
        {
            ChooseDestination_Click(sender, e);
            if (string.IsNullOrWhiteSpace(destination)) return;
        }

        running = true;
        activeControl = new CopyControl();
        StartButton.IsEnabled = false;
        PauseButton.IsEnabled = true;
        ResumeButton.IsEnabled = false;
        CancelButton.IsEnabled = true;

        try
        {
            foreach (var item in items)
            {
                if (activeControl.IsCanceled)
                {
                    if (item.Status == "در انتظار") item.Status = "لغو شد";
                    continue;
                }

                item.Status = "در حال انتقال";
                try
                {
                    var currentControl = activeControl;
                    var currentDestination = destination!;
                    await Task.Run(() => CopyEngine.Copy(item.Source, currentDestination, p =>
                    {
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            item.ProgressText = $"{p.Percent}%";
                            item.SpeedText = p.SpeedText;
                            item.RemainingText = p.RemainingText;
                            item.DetailText = p.CurrentFile;
                        }), DispatcherPriority.Background);
                    }, currentControl));

                    item.Status = "کامل شد";
                    item.ProgressText = "100%";
                    item.RemainingText = "پایان";
                }
                catch (OperationCanceledException)
                {
                    item.Status = "لغو شد";
                    StatusText.Text = "انتقال لغو شد";
                    break;
                }
                catch (Exception ex)
                {
                    item.Status = "خطا: " + ex.Message;
                }
            }

            if (!activeControl.IsCanceled)
                StatusText.Text = "انتقال صف به پایان رسید.";
        }
        finally
        {
            running = false;
            activeControl = null;
            StartButton.IsEnabled = true;
            PauseButton.IsEnabled = false;
            ResumeButton.IsEnabled = false;
            CancelButton.IsEnabled = false;
        }
    }
}

public sealed class QueueItem : INotifyPropertyChanged
{
    public string Source { get; }
    public string Name => Path.GetFileName(Source.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));

    private string status = "در انتظار";
    private string progressText = "0%";
    private string speedText = "—";
    private string remainingText = "—";
    private string detailText = "";

    public string Status { get => status; set { status = value; Changed(); } }
    public string ProgressText { get => progressText; set { progressText = value; Changed(); } }
    public string SpeedText { get => speedText; set { speedText = value; Changed(); } }
    public string RemainingText { get => remainingText; set { remainingText = value; Changed(); } }
    public string DetailText { get => detailText; set { detailText = value; Changed(); } }

    public QueueItem(string source) => Source = source;
    public event PropertyChangedEventHandler? PropertyChanged;
    private void Changed([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}