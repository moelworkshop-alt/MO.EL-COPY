$roots = @('HKCU:\Software\Classes\*\shell\MOELCopy','HKCU:\Software\Classes\Directory\shell\MOELCopy')
foreach ($root in $roots) { Remove-Item -Path $root -Recurse -Force -ErrorAction SilentlyContinue }
Write-Host 'MO.EL COPY context-menu entries removed.'
