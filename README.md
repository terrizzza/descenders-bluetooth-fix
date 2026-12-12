[Read in English](README.md) · [Leer en español](README.es.md) · [Ler em português](README.pt-BR.md) · [Lire en français](README.fr.md) · [Auf Deutsch lesen](README.de.md) · [Leggi in italiano](README.it.md) · [Читать на русском](README.ru.md) · [阅读简体中文版](README.zh-CN.md)

![Descenders FIX: Bluetooth Xbox controller input freeze. Unofficial community fix.](assets/banner.png)

# Descenders: Bluetooth Xbox controller input freeze fix

Unofficial, open-source fix for controller input freezing for several seconds in **Descenders** (Windows, Steam) when an Xbox controller is connected over Bluetooth.

> **Status: working fix, limited testing.** Validated in one session of about 3 minutes, on one PC and one controller, in the condition that used to fail. More reports are welcome. See [Evidence and status](#evidence-and-status).

## The problem

The game keeps receiving the controller, but it stops responding to it for several seconds:

- Input may stop after pressing Start, or during normal riding.
- Windows still receives the controller normally.
- An Xbox 360 controller over USB was reported not to have the problem.

## The cause, in short

Over Bluetooth the game registers one physical controller as **two devices**:

| Device | Understood by the game? |
|---|---|
| `XInput Controller` | Yes |
| `Unknown Device` (raw Unity joystick) | No usable A, B, Start or stick input |

The game listens only to the most recently active device. When the unknown device takes over, your input effectively disappears until it lets go. Full details: [technical analysis](docs/TECHNICAL_ANALYSIS.md).

## The fix

One change: joysticks without a matching profile are marked `Passive`, an existing flag in the InControl input library. A passive device cannot become the active device. The whole patcher is one short, readable file: [FixPassive.cs](FixPassive.cs).

## Install

1. Close Descenders.
2. Double-click `Install.bat`.

The installer compiles the patcher from source, using the C# compiler included with Windows and the `Mono.Cecil.dll` included with the game. It backs up the original DLL to `Documents\Descenders_backup`. Run it again after a game update, because Steam can overwrite the patch.

**Uninstall:** double-click `Uninstall.bat`, or use *Verify integrity of game files* in Steam.

**Try this first, no patch needed:** start the game first and only then turn on the controller. In the one session tested this way, the unknown device was never created and no freeze was seen. That session used the patched DLL, but the patched code never ran. This has not been tested on an unmodified game.

## Risks

- This modifies `Assembly-CSharp.dll`, the game's main code file.
- The game connects to online rooms and includes the ACTk anti-cheat toolkit. Whether its detectors react to a modified DLL **has not been established**. Use at your own risk.
- A genuinely non-XInput unknown controller can no longer become the active device. This case is untested.
- Tested on one build only: Steam build `24473652`, original DLL SHA-256 `86410A67062EC9D9BE2972CBCF724C5081E12C00B6D1DB33A18FA4D475BD9B66`.

## Platform support

| Platform | Status |
|---|---|
| Windows, Steam | Target platform. Tested on Windows 11 |
| macOS and native Linux (Steam lists both) | This mechanism should not apply: InControl's XInput manager only enables itself on Windows. Inferred from the Windows build's code. Those builds were not inspected or tested, and this patch is not for them |
| Linux with Proton | Runs the Windows build, so the mechanism could apply. Not tested. The installer needs PowerShell and `csc.exe` |
| Xbox, PlayStation, Switch | Not applicable: they use other input paths and cannot be patched this way |
| Microsoft Store or Game Pass | Not tested. The installer only looks in Steam libraries |

The bug needs XInput and Unity's joystick input running together, and in this code that only happens on Windows.

## Evidence and status

| Claim | Status | Basis |
|---|---|---|
| Windows keeps receiving input | Measured | 442 XInput packets in 20 s, but not shown to overlap a freeze |
| Bluetooth pad appears as two devices | Measured | Runtime probe, [evidence/](evidence) |
| Unknown device holds control for up to 8.3 s, with no usable input logged | Measured | Runtime probe, unpatched logic |
| Why the unknown device keeps control | Code analysis | `InputDevice.Commit`, `InputManager.UpdateActiveDevice` |
| No device-swap freeze without the unknown device | Measured, one session | About 5.5 min after connecting the pad, after launch |
| Patch keeps the unknown device from taking control, pad on before launch | Measured, one session | Unknown device listed in all 739 log rows, active in none. The player reported no freezes |
| Crash after Alt+F4 during a level load | **Unexplained, seen once** | Access violation in `UnityPlayer.dll`. Not tested on an unmodified game |
| Which axis keeps the unknown device active | **Not identified** | Not logged |
| Report that B keeps working during a freeze | **Unexplained** | No B press was logged while the unknown device was active |
| Effect on other controllers | **Not tested** | Only an Xbox Wireless Controller, PID `0B13` |

Reports from other controllers and PCs are very welcome.

## Verify it yourself

Everything needed to check this work is here, with or without an AI assistant: [reproduction guide](docs/REPRODUCE_WITH_AI.md).

- [Technical analysis](docs/TECHNICAL_ANALYSIS.md)
- [Report for the developers](docs/FOR_DEVELOPERS.md)
- [Inspection and logging tools](tools)
- [Runtime log excerpts](evidence)
- Known issue under review: see [the crash note](docs/TECHNICAL_ANALYSIS.md#crash-after-alt-f4-during-a-level-load)

## Like the fix?

It's free and always will be. I'm an indie dev, and if it saved your rides, the best thanks is trying my mobile game **Pocket Dunk**, a free arcade basketball game for iOS and Android.

[![Pocket Dunk, infinite basketball. Download on the App Store and Google Play.](assets/pocket-dunk.png)](https://pocketdunk.terrizzza.com)

## Disclosure

- Not affiliated with or endorsed by RageSquid, No More Robots or the InControl authors.
- This repository contains **no game code or data files**. The patch is applied locally to your own copy.
- The banner uses the Descenders logo only to identify the game. The logo and the Descenders name belong to their owners. The controller image comes from a PNG by DeviantArt user beanzbob01, and the Xbox name and logo belong to Microsoft. The banner is not covered by the MIT license, and neither is the Pocket Dunk image.
- The investigation and code were produced with Claude, Anthropic's AI assistant, working with a player who reproduced the bug and ran every in-game test.

## License

[MIT](LICENSE), for the code and documentation in this repository only.
