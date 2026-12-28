# MO.EL COPY

Windows 10/11 file-transfer utility. Current milestone: **0.6.0**.

## Included
- WPF transfer queue for files and folders.
- Per-item byte progress, current file, transfer rate and estimated remaining time.
- Pause, resume and cancel controls for the active transfer.
- Uses the standard buffered Windows copy path by default; unbuffered copying was removed after it failed to improve the reported test result.
- Per-user Explorer context-menu entry for launching MO.EL COPY with selected files/folders.
- Self-contained Windows x64 package built by GitHub Actions.

## Build
Requires the .NET 10 SDK on Windows:

    dotnet restore MOEL.Copy.sln
    dotnet build MOEL.Copy.sln -c Release
    dotnet publish src/MOEL.Copy/MOEL.Copy.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish

## Explorer menu
Extract the published package, then run PowerShell from the extracted folder:

    powershell -ExecutionPolicy Bypass -File .\scripts\Install-ContextMenu.ps1

The menu entry is per-user and appears in Windows 11's **Show more options** classic menu. Run Uninstall-ContextMenu.ps1 to remove it.

## Important limitations
- This is not a replacement for Windows Explorer's native Ctrl+C/Ctrl+V or its complete copy dialog.
- The Explorer entry launches MO.EL COPY; it does not replace the Windows shell copy engine.
- Full shell integration requires a separate Windows Shell extension / IFileOperation integration and needs testing on real Windows versions.
- Pause/resume is cooperative at Windows CopyFileEx progress callbacks; cancel requests cancellation at the next callback.
- A successful CI build does not prove real-device performance. Throughput must be benchmarked against Explorer using the same source, destination, file and storage conditions.
