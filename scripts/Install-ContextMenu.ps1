$ErrorActionPreference = 'Stop'
$exe = Join-Path $PSScriptRoot '..\MO.EL COPY.exe'
$exe = [IO.Path]::GetFullPath($exe)
if (-not (Test-Path $exe)) { throw "Executable not found: $exe. Extract the published package first." }

function Install-Verb([string]$keyPath, [string]$label, [string]$arguments) {
    $commandPath = Join-Path $keyPath 'command'
    New-Item -Path $commandPath -Force | Out-Null
    Set-Item -Path $keyPath -Value $label
    Set-ItemProperty -Path $keyPath -Name 'Icon' -Value $exe
    Set-ItemProperty -Path $keyPath -Name 'MultiSelectModel' -Value 'Player'
    Set-Item -Path $commandPath -Value ('"' + $exe + '" ' + $arguments)
}

# Select files or folders, then choose the destination inside MO.EL COPY.
Install-Verb 'HKCU:\Software\Classes\*\shell\MOELCopyQueue' 'افزودن به صف MO.EL COPY' '"%*"'
Install-Verb 'HKCU:\Software\Classes\Directory\shell\MOELCopyQueue' 'افزودن به صف MO.EL COPY' '"%*"'

# Copy the current Explorer clipboard contents directly into the folder under the pointer.
Install-Verb 'HKCU:\Software\Classes\Directory\shell\MOELCopyPasteHere' 'Paste here with MO.EL COPY' '--paste-here "%V"'
Install-Verb 'HKCU:\Software\Classes\Directory\Background\shell\MOELCopyPasteHere' 'Paste here with MO.EL COPY' '--paste-here "%V"'

Write-Host 'MO.EL COPY Explorer integration installed for the current Windows user.'
Write-Host 'Use Add to queue on selected files/folders, or Copy in Explorer then right-click a destination folder and choose Paste here with MO.EL COPY.'
Write-Host 'On Windows 11, these entries may appear under Show more options.'
