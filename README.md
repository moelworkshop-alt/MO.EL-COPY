# MO.EL COPY

Windows 10/11 file-transfer utility. Current milestone: **0.7.0**.

## Included
- WPF transfer queue for files and folders.
- Add files, add folders, or drag and drop multiple items into the queue.
- Per-item byte progress, current file, transfer rate and estimated remaining time.
- Pause, resume and cancel controls for the active transfer.
- Copies through the Windows buffered `CopyFileEx` path; unbuffered mode was removed after it failed to improve the reported benchmark.
- Each file is first written to a unique temporary file in the destination volume and renamed to its final name only after a successful copy. This avoids leaving a truncated file under its final name when a transfer is canceled.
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

## Current limitations
- MO.EL COPY is not yet a replacement for Windows Explorer's native Ctrl+C/Ctrl+V or its complete copy dialog.
- The Explorer entry launches MO.EL COPY; it does not replace the Windows shell copy engine.
- Pause/resume is cooperative at Windows CopyFileEx progress callbacks; cancel is requested at the next callback.
- Existing destination files are not overwritten; the transfer reports a conflict instead.
- A successful CI build does not prove real-device performance. Throughput must be benchmarked against Explorer using the same source, destination, file and storage conditions.
- No software API can guarantee several-times-faster copying than Explorer on every storage device. The next performance step must be measured on the user's actual workload, not inferred from a larger buffer or a faster-looking progress display.
