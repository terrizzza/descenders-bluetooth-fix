# Restores the original game DLL saved by Install.ps1.
$ErrorActionPreference = 'Stop'

if (Get-Process Descenders -ErrorAction SilentlyContinue) { throw 'Close Descenders first.' }

$steam = (Get-ItemProperty 'HKCU:\Software\Valve\Steam').SteamPath
$libs = @($steam)
$vdf = Join-Path $steam 'steamapps\libraryfolders.vdf'
if (Test-Path $vdf) {
    $libs += Get-Content $vdf | Select-String '"path"\s+"(.+)"' | ForEach-Object { $_.Matches[0].Groups[1].Value -replace '\\\\', '\' }
}
$target = $libs | ForEach-Object { Join-Path $_ 'steamapps\common\Descenders\Descenders_Data\Managed\Assembly-CSharp.dll' } | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $target) { throw 'Descenders not found in the Steam libraries.' }

$backup = Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'Descenders_backup'
$original = Join-Path $backup 'Assembly-CSharp.dll.original'
$patched = Join-Path $backup 'patched.sha256'
if (-not (Test-Path $original) -or -not (Test-Path $patched)) { throw 'No backup found. Use Verify integrity in Steam instead.' }

# A different hash means Steam already replaced the DLL, and the backup may belong to an older version.
if ((Get-FileHash $target).Hash -ne (Get-Content $patched).Trim()) {
    Write-Host 'The installed DLL is not the patched one, so nothing was changed.'
    exit 0
}

Copy-Item $original $target -Force
Remove-Item $patched
Write-Host 'Original restored.'
