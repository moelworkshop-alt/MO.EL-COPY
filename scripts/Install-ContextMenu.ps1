$ErrorActionPreference = 'Stop'
$exe = Join-Path $PSScriptRoot '..\MO.EL COPY.exe'
$exe = [IO.Path]::GetFullPath($exe)
if (-not (Test-Path $exe)) { throw "Executable not found: $exe. Extract the published package first." }

$roots = @(
    'HKCU:\Software\Classes\*\shell\MOELCopy',
    'HKCU:\Software\Classes\Directory\shell\MOELCopy'
)
foreach ($root in $roots) {
    New-Item -Path "$root\command" -Force | Out-Null
    Set-Item -Path $root -Value 'انتقال با MO.EL COPY'
    Set-ItemProperty -Path $root -Name 'Icon' -Value $exe
    Set-ItemProperty -Path $root -Name 'MultiSelectModel' -Value 'Player'
    Set-Item -Path "$root\command" -Value ('"' + $exe + '" %*')
}
Write-Host 'MO.EL COPY Explorer menu installed for the current Windows user.'
Write-Host 'Multiple selected files/folders are passed to the app.'
Write-Host 'On Windows 11, use Show more options if the classic menu is collapsed.'
