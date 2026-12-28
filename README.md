# MO.EL COPY

Windows 10/11 file-transfer utility. Current milestone: **0.8.0**.

## Included
- WPF transfer queue for files and folders.
- Add files, add folders, or drag and drop multiple items into the queue.
- Per-item byte progress, current file, transfer rate and estimated remaining time.
- Pause, resume and cancel controls for the active transfer.
- Copies through the Windows buffered `CopyFileEx` path.
- Each file is first written to a unique temporary file in the destination volume and renamed to its final name only after a successful copy.
- Explorer context-menu actions for selected files/folders.
- **Paste here with MO.EL COPY**: copy files in Explorer with Ctrl+C, right-click the destination folder (or its background), and launch MO.EL COPY with that destination preselected. The app reads the Windows file-drop clipboard and queues the files for its own transfer engine.
- Self-contained Windows x64 package built by GitHub Actions.

## Build
Requires the .NET 10 SDK on Windows:

    dotnet restore MOEL.Copy.sln
    dotnet build MOEL.Copy.sln -c Release
    dotnet publish src/MOEL.Copy/MOEL.Copy.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish

## Explorer integration
Extract the published package, then run `scripts\\Install-ContextMenu.ps1` with PowerShell. The script detects `MO.EL COPY.exe` beside the package (or asks you to locate it), copies the app to `%LOCALAPPDATA%\\Programs\\MO.EL COPY`, and registers Explorer commands against that stable path. This means you can move or delete the downloaded ZIP and extracted folder after installation. No separate Setup.exe or administrator rights are required.

This installs per-user entries:
- **افزودن به صف MO.EL COPY** for selected files/folders.
- **Paste here with MO.EL COPY** on a folder or its background. First select files in Explorer and press Ctrl+C, then right-click the destination and choose this entry.

Run `Uninstall-ContextMenu.ps1` to remove the entries. On Windows 11, classic entries may be under **Show more options**.

## Important boundaries
- This is a practical Explorer-integrated copy workflow, not a replacement for every Windows shell operation or a global replacement of Ctrl+C/Ctrl+V. Standard Ctrl+C still belongs to Explorer; the new context-menu action routes clipboard file copies into MO.EL COPY.
- Clipboard move semantics (Ctrl+X) are not implemented; use Ctrl+C for this workflow.
- Existing destination files are not overwritten; a conflict is reported.
- Pause/resume is cooperative at Windows CopyFileEx progress callbacks; cancel is requested at the next callback.
- A successful CI build does not prove real-device performance. Throughput must be benchmarked against Explorer on the same hardware and workload.
