# Installs the Descenders Bluetooth controller fix. Run again after a game update.
$ErrorActionPreference = 'Stop'

function Find-Managed {
    $steam = (Get-ItemProperty 'HKCU:\Software\Valve\Steam').SteamPath
    $libs = @($steam)
    $vdf = Join-Path $steam 'steamapps\libraryfolders.vdf'
    if (Test-Path $vdf) {
        $libs += Get-Content $vdf | Select-String '"path"\s+"(.+)"' | ForEach-Object { $_.Matches[0].Groups[1].Value -replace '\\\\', '\' }
    }
    foreach ($lib in $libs) {
        $m = Join-Path $lib 'steamapps\common\Descenders\Descenders_Data\Managed'
        if (Test-Path (Join-Path $m 'Assembly-CSharp.dll')) { return $m }
    }
    throw 'Descenders not found in the Steam libraries.'
}

if (Get-Process Descenders -ErrorAction SilentlyContinue) { throw 'Close Descenders first.' }

$managed = Find-Managed
$target = Join-Path $managed 'Assembly-CSharp.dll'
$backup = Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'Descenders_backup'
$work = Join-Path $env:TEMP 'DescendersFix'
New-Item -ItemType Directory -Force $work, $backup | Out-Null

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
Copy-Item (Join-Path $managed 'Mono.Cecil.dll') $work -Force
& $csc /nologo "/out:$work\FixPassive.exe" "/r:$work\Mono.Cecil.dll" (Join-Path $PSScriptRoot 'FixPassive.cs')
if ($LASTEXITCODE -ne 0) { throw 'Could not compile the patcher.' }

& "$work\FixPassive.exe" $target "$work\Assembly-CSharp.dll" $managed
switch ($LASTEXITCODE) {
    2 { Write-Host 'The fix is already installed. Nothing to do.'; exit 0 }
    0 { }
    default { throw 'Patching failed. The game was not changed.' }
}

# The game DLL is unpatched at this point, so it is the right copy to back up, also after a game update.
Copy-Item $target (Join-Path $backup 'Assembly-CSharp.dll.original') -Force
Copy-Item "$work\Assembly-CSharp.dll" $target -Force
(Get-FileHash $target).Hash | Set-Content (Join-Path $backup 'patched.sha256') -Encoding ASCII

Write-Host "Fix installed. Original saved in $backup"
