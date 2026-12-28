$ErrorActionPreference = 'Stop'

function Find-MOELCopyExe {
    $candidates = @(
        (Join-Path $PSScriptRoot '..\MO.EL COPY.exe'),
        (Join-Path $PSScriptRoot 'MO.EL COPY.exe'),
        (Join-Path (Split-Path $PSScriptRoot -Parent) 'MO.EL COPY.exe')
    ) | ForEach-Object { [IO.Path]::GetFullPath($_) } | Select-Object -Unique

    foreach ($candidate in $candidates) {
        if (Test-Path -LiteralPath $candidate -PathType Leaf) { return $candidate }
    }

    Add-Type -AssemblyName System.Windows.Forms
    $dialog = New-Object System.Windows.Forms.OpenFileDialog
    $dialog.Title = 'Select MO.EL COPY.exe'
    $dialog.Filter = 'MO.EL COPY executable|MO.EL COPY.exe|Executable files (*.exe)|*.exe'
    $dialog.CheckFileExists = $true
    if ($dialog.ShowDialog() -eq [System.Windows.Forms.DialogResult]::OK) {
        if ([IO.Path]::GetFileName($dialog.FileName) -ne 'MO.EL COPY.exe') {
            throw 'Please select the file named MO.EL COPY.exe.'
        }
        return [IO.Path]::GetFullPath($dialog.FileName)
    }
    throw 'MO.EL COPY.exe was not selected. No Explorer menu entries were changed.'
}

$sourceExe = Find-MOELCopyExe
$sourceDir = Split-Path -Parent $sourceExe
$installDir = Join-Path $env:LOCALAPPDATA 'Programs\MO.EL COPY'
$exe = Join-Path $installDir 'MO.EL COPY.exe'

# Install a stable copy so Explorer can still launch the app if the downloaded
# ZIP or extracted folder is later moved or deleted.
New-Item -ItemType Directory -Path $installDir -Force | Out-Null
Get-ChildItem -LiteralPath $sourceDir -Force | ForEach-Object {
    $destination = Join-Path $installDir $_.Name
    if ($_.PSIsContainer) {
        Copy-Item -LiteralPath $_.FullName -Destination $destination -Recurse -Force
    } elseif ($_.Name -ne 'MO.EL COPY.exe') {
        Copy-Item -LiteralPath $_.FullName -Destination $destination -Force
    }
}
Copy-Item -LiteralPath $sourceExe -Destination $exe -Force
if (-not (Test-Path -LiteralPath $exe -PathType Leaf)) {
    throw "Installation failed: executable was not copied to $exe"
}

function Install-Verb([string]$keyPath, [string]$label, [string]$arguments) {
    $commandPath = Join-Path $keyPath 'command'
    New-Item -Path $commandPath -Force | Out-Null
    Set-Item -Path $keyPath -Value $label
    Set-ItemProperty -Path $keyPath -Name 'Icon' -Value $exe
    Set-ItemProperty -Path $keyPath -Name 'MultiSelectModel' -Value 'Player'
    Set-Item -Path $commandPath -Value ('"' + $exe + '" ' + $arguments)
}

Install-Verb 'HKCU:\Software\Classes\*\shell\MOELCopyQueue' 'افزودن به صف MO.EL COPY' '%*'
Install-Verb 'HKCU:\Software\Classes\Directory\shell\MOELCopyQueue' 'افزودن به صف MO.EL COPY' '%*'
Install-Verb 'HKCU:\Software\Classes\Directory\shell\MOELCopyPasteHere' 'Paste here with MO.EL COPY' '--paste-here "%V"'
Install-Verb 'HKCU:\Software\Classes\Directory\Background\shell\MOELCopyPasteHere' 'Paste here with MO.EL COPY' '--paste-here "%V"'

Write-Host ''
Write-Host 'MO.EL COPY was installed for the current Windows user.' -ForegroundColor Green
Write-Host "Program location: $exe"
Write-Host 'Explorer context-menu entries are ready. No administrator rights are required.'
Write-Host 'On Windows 11, these entries may appear under Show more options.'
