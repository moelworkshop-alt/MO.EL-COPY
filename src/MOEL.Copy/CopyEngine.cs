using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace MOEL.Copy;

public sealed record CopyProgress(long BytesTransferred, long TotalBytes, string CurrentFile, double BytesPerSecond)
{
    public int Percent => TotalBytes <= 0 ? 100 : (int)Math.Clamp(BytesTransferred * 100d / TotalBytes, 0, 100);
    public string SpeedText => FormatSpeed(BytesPerSecond);
    public string RemainingText => BytesPerSecond <= 0 || TotalBytes <= BytesTransferred
        ? (TotalBytes <= BytesTransferred ? "پایان" : "محاسبه...")
        : FormatTime(TimeSpan.FromSeconds((TotalBytes - BytesTransferred) / BytesPerSecond));
    private static string FormatSpeed(double value) => value >= 1024 * 1024
        ? $"{value / 1024 / 1024:0.0} MB/s"
        : $"{value / 1024:0} KB/s";
    private static string FormatTime(TimeSpan value) => value.TotalHours >= 1
        ? $"{(int)value.TotalHours:00}:{value.Minutes:00}:{value.Seconds:00}"
        : $"{value.Minutes:00}:{value.Seconds:00}";
}

public static class CopyEngine
{
    private delegate CopyProgressResult CopyProgressRoutine(
        long totalFileSize, long totalBytesTransferred, long streamSize, long streamBytesTransferred,
        uint streamNumber, CopyProgressCallbackReason callbackReason, IntPtr source, IntPtr destination, IntPtr data);

    private enum CopyProgressResult : uint { Continue = 0, Cancel = 1, Stop = 2, Quiet = 3 }
    private enum CopyProgressCallbackReason : uint { ChunkFinished = 0, StreamSwitch = 1 }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CopyFileEx(
        string existingFileName, string newFileName, CopyProgressRoutine? progressRoutine,
        IntPtr data, IntPtr cancel, uint flags);

    public static void Copy(string source, string destination, Action<CopyProgress> progress)
    {
        if (File.Exists(source))
        {
            Directory.CreateDirectory(destination);
            CopyFiles([(source, Path.Combine(destination, Path.GetFileName(source)))], progress);
            return;
        }

        if (!Directory.Exists(source)) throw new FileNotFoundException("Source not found", source);

        var rootName = Path.GetFileName(source.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
        var targetRoot = Path.Combine(destination, rootName);
        var files = Directory.GetFiles(source, "*", SearchOption.AllDirectories);
        var totalBytes = files.Sum(path => new FileInfo(path).Length);
        Directory.CreateDirectory(targetRoot);
        foreach (var dir in Directory.GetDirectories(source, "*", SearchOption.AllDirectories))
            Directory.CreateDirectory(Path.Combine(targetRoot, Path.GetRelativePath(source, dir)));

        var pairs = files.Select(path => (Source: path, Target: Path.Combine(targetRoot, Path.GetRelativePath(source, path)))).ToArray();
        CopyFiles(pairs, progress, totalBytes);
        if (files.Length == 0) progress(new CopyProgress(0, 0, rootName, 0));
    }

    private static void CopyFiles((string Source, string Target)[] files, Action<CopyProgress> progress, long? knownTotal = null)
    {
        var total = knownTotal ?? files.Sum(x => new FileInfo(x.Source).Length);
        long completedBefore = 0;
        var clock = Stopwatch.StartNew();
        long lastBytes = 0;
        var lastReport = TimeSpan.Zero;

        foreach (var file in files)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file.Target)!);
            var fileSize = new FileInfo(file.Source).Length;
            CopyProgressRoutine callback = (size, transferred, streamSize, streamTransferred, streamNumber, reason, sourceHandle, destinationHandle, data) =>
            {
                var overall = completedBefore + transferred;
                var now = clock.Elapsed;
                if (now - lastReport >= TimeSpan.FromMilliseconds(250) || overall >= total)
                {
                    var elapsed = Math.Max(0.001, (now - lastReport).TotalSeconds);
                    var speed = Math.Max(0, overall - lastBytes) / elapsed;
                    progress(new CopyProgress(overall, total, Path.GetFileName(file.Source), speed));
                    lastBytes = overall;
                    lastReport = now;
                }
                return CopyProgressResult.Continue;
            };

            // Large files use Windows unbuffered-copy mode as a measured experiment.
            // Microsoft documents COPY_FILE_NO_BUFFERING (0x1000) as recommended for very large files;
            // it bypasses the system file cache and may be faster or slower depending on the storage path.
            // Keep normal buffered mode for smaller files.
            uint copyFlags = fileSize >= 1024L * 1024 * 1024 ? 0x00001000u : 0u;
            if (!CopyFileEx(file.Source, file.Target, callback, IntPtr.Zero, IntPtr.Zero, copyFlags))
                throw new IOException($"کپی فایل «{Path.GetFileName(file.Source)}» ناموفق بود. کد خطا: {Marshal.GetLastWin32Error()}");

            completedBefore += fileSize;
            progress(new CopyProgress(completedBefore, total, Path.GetFileName(file.Source), clock.Elapsed.TotalSeconds > 0 ? completedBefore / clock.Elapsed.TotalSeconds : 0));
        }
    }
}
