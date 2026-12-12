# Verify this yourself, with or without an AI

You do not need to trust this repository. Everything can be checked from your own copy of the game.

## Prompt for your AI assistant

Paste this into an assistant that can read files and run commands on your PC:

```text
Audit the repository in this folder before I run anything.
1. Read FixPassive.cs, Install.ps1 and Uninstall.ps1, and tell me exactly what they change.
2. Read docs/TECHNICAL_ANALYSIS.md. Treat its claims as unverified.
3. Build tools/Dump.cs as documented in docs/REPRODUCE_WITH_AI.md and read the IL of my own
   game copy. Check the InControl methods named in the analysis. Do not modify game files.
4. Check my output_log.txt for an [InControl] Joystick line.
5. Separate what you verified, what you inferred and what you could not check.
Do not install the patch or modify anything without asking me first.
```

## Build the tools by hand

In PowerShell, from the repository root. Change `$m` if your game is installed elsewhere.

```powershell
$m = 'C:\Program Files (x86)\Steam\steamapps\common\Descenders\Descenders_Data\Managed'
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$w = "$env:TEMP\DescendersTools"
New-Item -ItemType Directory -Force $w | Out-Null
Copy-Item "$m\Mono.Cecil.dll" $w
& $csc /nologo "/out:$w\Dump.exe" "/r:$w\Mono.Cecil.dll" tools\Dump.cs
```

Long folder paths can make `csc` fail, which is why this uses a short temporary folder.

## Read the code, read-only

```powershell
& "$w\Dump.exe" "$m\Assembly-CSharp.dll" type '^InControl\.XInputDeviceManager$'
& "$w\Dump.exe" "$m\Assembly-CSharp.dll" type '^InControl\.UnityInputDeviceManager$'
& "$w\Dump.exe" "$m\Assembly-CSharp.dll" xref 'InControl\.InputDevice::Passive$'
```

Look at `Enable`, `DetectJoystickDevice`, `UpdateActiveDevice`, `Commit` and `UnityInputDevice::.ctor(System.Int32,System.String)`.

## Check your log

The log is at `%USERPROFILE%\AppData\LocalLow\RageSquid\Descenders\output_log.txt`. It can contain your Steam ID and other players' names, so **do not post it publicly without removing them**.

## Reproduce the runtime measurements

This modifies the game, so back up `Assembly-CSharp.dll` first and close the game. The probe adds a `DescProbe.dll` next to the game's DLLs and a per-frame call that logs input state to `input_probe.log`, in the same folder as `output_log.txt`.

```powershell
$refs = 'mscorlib','System','System.Core','UnityEngine','UnityEngine.CoreModule','UnityEngine.UI','UnityEngine.UIModule','Assembly-CSharp' | ForEach-Object { "/r:$m\$_.dll" }
& $csc /nologo /nostdlib /noconfig /target:library "/out:$w\DescProbe.dll" $refs tools\DescProbe.cs
& $csc /nologo "/out:$w\AddProbe.exe" "/r:$w\Mono.Cecil.dll" tools\AddProbe.cs
& "$w\AddProbe.exe" "$m\Assembly-CSharp.dll" "$w\DescProbe.dll" "$w\Assembly-CSharp.dll"
Copy-Item "$w\DescProbe.dll" $m
Copy-Item "$w\Assembly-CSharp.dll" "$m\Assembly-CSharp.dll"
```

To test the fix with logging, run `Install.bat` first and then the commands above.

**Remove it afterwards:** delete `DescProbe.dll` and restore your backup, or use *Verify integrity of game files* in Steam and delete `DescProbe.dll` by hand.

## Reading the probe log

| Test | Pad state | What to look for |
|---|---|---|
| No patch | On before launch | `active=UnityInputDevice` periods that match the freezes |
| With patch | On before launch | Unknown device listed, but never `active=` |
| Either | Connected after launch | Often no unknown device at all. **This does not test the patch** |

## Share your results

Please include the controller model and connection type, Steam build ID, and whether the pad was on before launch. Remove Steam IDs and player names first.
