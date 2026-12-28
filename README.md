# MO.EL COPY

Windows 10/11 file-transfer utility. Current milestone: **0.3.0 foundation**.

## Included
- WPF desktop queue with source selection, destination selection and per-item status.
- File and folder copy engine (existing destination files are overwritten).
- Per-user Explorer context-menu installer for files and folders.
- Windows GitHub Actions workflow that builds and publishes a self-contained x64 package.

## Build
Requires the .NET 10 SDK on Windows:

    dotnet restore MOEL.Copy.sln
    dotnet build MOEL.Copy.sln -c Release
    dotnet publish src/MOEL.Copy/MOEL.Copy.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish

## Explorer menu
Extract the published package, then run PowerShell from the extracted folder:

    powershell -ExecutionPolicy Bypass -File .\scripts\Install-ContextMenu.ps1

The menu entry is per-user and appears in Windows 11's **Show more options** classic menu. Run Uninstall-ContextMenu.ps1 to remove it.

## Limitations
- This version does not take over global Ctrl+C/Ctrl+V; Windows does not provide a safe simple app-level mechanism to replace those shortcuts system-wide.
- Folder progress is file-based, not byte-accurate; pause/resume, move/delete-after-copy, checksum verification and collision dialogs are not implemented yet.
- Explorer integration and installer must be validated on a real Windows 11 machine. A successful CI build is not the same as an end-to-end Windows test.
