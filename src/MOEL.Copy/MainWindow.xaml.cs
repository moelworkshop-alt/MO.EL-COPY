using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
namespace MOEL.Copy;
public partial class MainWindow : Window
{
 public static string[] InitialSources { get; set; } = [];
 private readonly ObservableCollection<QueueItem> items = [];
 private string? destination;
 private bool running;
 public MainWindow()
 {
  InitializeComponent(); QueueList.ItemsSource = items;
  foreach (var path in InitialSources) AddPath(path);
  if (items.Count > 0) Loaded += (_, _) => ChooseDestination_Click(this, new RoutedEventArgs());
 }
 private void AddPath(string path)
 {
  if ((File.Exists(path) || Directory.Exists(path)) && !items.Any(x => string.Equals(x.Source,path,StringComparison.OrdinalIgnoreCase))) items.Add(new QueueItem(path));
 }
 private void AddFiles_Click(object sender,RoutedEventArgs e)
 {
  var d = new Microsoft.Win32.OpenFileDialog { Multiselect=true, Title="انتخاب فایل‌ها" }; if (d.ShowDialog()==true) foreach(var f in d.FileNames) AddPath(f);
 }
 private void ChooseDestination_Click(object sender,RoutedEventArgs e)
 {
  using var d = new System.Windows.Forms.FolderBrowserDialog { Description="پوشه مقصد را انتخاب کنید", UseDescriptionForTitle=true };
  if(d.ShowDialog()==System.Windows.Forms.DialogResult.OK) { destination=d.SelectedPath; DestinationText.Text="مقصد: "+destination; }
 }
 private void Clear_Click(object sender,RoutedEventArgs e) { if(running)return; items.Clear(); StatusText.Text="صف خالی شد"; }
 private async void Start_Click(object sender,RoutedEventArgs e)
 {
  if(running)return; if(items.Count==0){StatusText.Text="ابتدا فایل یا پوشه اضافه کنید.";return;}
  if(string.IsNullOrWhiteSpace(destination)){ChooseDestination_Click(sender,e);if(string.IsNullOrWhiteSpace(destination))return;}
  running=true;
  try { foreach(var item in items) { item.Status="در حال انتقال"; try { await Task.Run(()=>CopyEngine.Copy(item.Source,destination!,p=>Dispatcher.BeginInvoke(new Action(()=>{
 item.ProgressText=$"{p.Percent}%";
 item.SpeedText=p.SpeedText;
 item.RemainingText=p.RemainingText;
 item.DetailText=p.CurrentFile;
}), System.Windows.Threading.DispatcherPriority.Background))); item.Status="کامل شد";item.ProgressText="100%";item.RemainingText="پایان"; } catch(Exception ex){item.Status="خطا: "+ex.Message;} } StatusText.Text="انتقال صف به پایان رسید."; }
  finally { running=false; }
 }
}
public sealed class QueueItem : INotifyPropertyChanged
{
 public string Source{get;} public string Name=>Path.GetFileName(Source.TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar));
 private string status="در انتظار", progressText="0%", speedText="—", remainingText="—", detailText="";
 public string Status{get=>status;set{status=value;Changed();}}
 public string ProgressText{get=>progressText;set{progressText=value;Changed();}}
 public string SpeedText{get=>speedText;set{speedText=value;Changed();}}
 public string RemainingText{get=>remainingText;set{remainingText=value;Changed();}}
 public string DetailText{get=>detailText;set{detailText=value;Changed();}}
 public QueueItem(string source)=>Source=source; public event PropertyChangedEventHandler? PropertyChanged;
 private void Changed([CallerMemberName]string? name=null)=>PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(name));
}
