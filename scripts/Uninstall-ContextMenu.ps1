$roots = @(
    'HKCU:\Software\Classes\*\shell\MOELCopyQueue',
    'HKCU:\Software\Classes\Directory\shell\MOELCopyQueue',
    'HKCU:\Software\Classes\Directory\shell\MOELCopyPasteHere',
    'HKCU:\Software\Classes\Directory\Background\shell\MOELCopyPasteHere',
    'HKCU:\Software\Classes\*\shell\MOELCopy',
    'HKCU:\Software\Classes\Directory\shell\MOELCopy'
)
foreach ($root in $roots) {
    Remove-Item -Path $root -Recurse -Force -ErrorAction SilentlyContinue
}
Write-Host 'MO.EL COPY Explorer menu entries removed.'
