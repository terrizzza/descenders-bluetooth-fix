# Technical analysis

Environment: Descenders, Steam build `24473652`, Unity 2017.4.40f1, Windows 11, Xbox Wireless Controller (VID `045E`, PID `0B13`) over Bluetooth LE.

Game code is partly obfuscated. InControl names below are readable in the build. Names such as `HY~L~Vn` are obfuscated and may change between builds.

## Root cause

### 1. Windows uses two input paths at once

`InControl.InputManager.SetupInternal` enables `XInputDeviceManager` and also adds `UnityInputDeviceManager`. A single XInput controller is therefore visible to both.

### 2. Duplicates are hidden by joystick name

`XInputDeviceManager.Enable` prevents duplicates by hiding Unity devices that match known profiles:

```text
Xbox360WinProfile, XboxOneWinProfile, XboxOneWin10Profile, XboxOneWin10AEProfile,
LogitechF310ModeXWinProfile, LogitechF510ModeXWinProfile, LogitechF710ModeXWinProfile
```

`XInputDeviceManager.CheckPlatformSupport` returns false unless `Application.platform` is `WindowsPlayer` or `WindowsEditor`. That is why this mechanism is specific to Windows.

### 3. The Bluetooth name matches nothing

With the controller on before launch, the game logs:

```text
[InControl] Joystick 1: "'"
```

That log line is only reached in `UnityInputDeviceManager.DetectJoystickDevice` when no profile matched. The HID product string for this device is also empty.

The result is `new UnityInputDevice(joystickId, name)`, an unknown device that is not hidden, alongside the XInput device. Why Unity reports `'` as the name was not determined.

The runtime probe confirms both devices:

```text
devices=[XInputDevice:XInput Controller(known);UnityInputDevice:Unknown Device(unknown);]
```

### 4. The unknown device can take over

`InputManager.UpdateActiveDevice` makes a device active when `device.LastInputAfter(ActiveDevice)` is true and it is not `Passive`. `LastInputAfter` is a strict `>` comparison of `LastInputTick`.

`InputDevice.Commit` updates `LastInputTick` for any non-passive control where `HasInput` is true, including the unknown device's raw controls.

The game's own `InputManager.Update` then runs `inputActions.Device = InControl.InputManager.ActiveDevice`, so game actions follow only that one device.

### 5. Why the freeze lasts

Inferred from the code above: while any raw control on the unknown device has input, its tick advances on every update. XInput ties it at best, and a tie is not "after", so XInput cannot take control back. When those controls return to rest, the next XInput input wins.

This fits the reports that the freeze appears after Start and during riding, when triggers and sticks are in constant use. **Which raw axis is responsible was not logged**, so this step is an inference.

## Runtime measurements

The probe ([tools/DescProbe.cs](../tools/DescProbe.cs)) logs state on change. The pad was on before launch and the patch was not applied. Time on `Unknown Device`, in seconds:

| Start | End | Duration |
|---|---|---|
| 131.397 | 131.542 | 0.145 |
| 141.271 | 142.008 | 0.737 |
| 142.784 | 142.976 | 0.192 |
| 143.320 | 143.492 | 0.172 |
| 147.467 | 151.298 | 3.831 |
| 152.087 | 159.076 | 6.989 |
| 159.247 | 159.346 | 0.099 |
| 160.761 | 165.518 | 4.757 |
| 165.750 | 174.045 | 8.295 |

The logged A, B, Start and direction values were all false or zero on all 18 log rows with the unknown device active. Excerpt: [evidence/probe_pad_on_before_launch.log](../evidence/probe_pad_on_before_launch.log).

Separately, sampling XInput from outside the game for 20 s while the controller was in use showed 442 packet changes and continuous connection. That sample was not shown to overlap a freeze, so it establishes that the link was healthy, not that it stayed healthy during one.

## The session without a freeze

The controller connected about 85 s after launch:

```text
Number of connected controllers: 0
Joystick connected ("").
```

`DetectJoystickDevice` returns early on an empty name, so no unknown device was created. For about 335 s after connecting, the only device was XInput, with no device swaps and many button presses.

This build contained the patch, but **the patched constructor never ran**. The session supports the diagnosis and says nothing about whether the patch works. Excerpt: [evidence/probe_pad_on_after_launch.log](../evidence/probe_pad_on_after_launch.log).

## The patch

Before:

```text
UnityInputDevice::.ctor(int32, string)
  ldarg.0; ldnull; ldarg.1; ldarg.2
  call UnityInputDevice::.ctor(UnityInputDeviceProfileBase, int32, string)
  ret
```

After:

```text
UnityInputDevice::.ctor(int32, string)
  ldarg.0; ldnull; ldarg.1; ldarg.2
  call UnityInputDevice::.ctor(UnityInputDeviceProfileBase, int32, string)
  ldarg.0; ldc.i4.1; stfld InputDevice::Passive
  ret
```

Only this constructor is changed, and only joysticks without a profile use it. `UpdateActiveDevice` and `PlayerActionSet.FindActiveDevice` both read `Passive`.

## Patch validation

Controller on before launch, patch applied, in a session of about 170 s that included riding, pause menus and level selection. The log shows the same condition that used to fail:

```text
[InControl] Joystick 1: "'"
Number of connected controllers: 1
```

| Measure | Result |
|---|---|
| Log rows with both devices listed | 739 of 739 |
| Rows with the unknown device active | 0 |
| Rows with the XInput device active | 736 (the other 3 are before first input) |
| Before the patch, same condition | Unknown device active in 18 of 206 rows, for up to 8.295 s |

The player reported no freezes. This is one short session on one PC and one controller. Excerpt: [evidence/probe_pad_on_before_launch_patched.log](../evidence/probe_pad_on_before_launch_patched.log).

## Crash after Alt+F4 during a level load

In that same session, closing the game with Alt+F4 during a level load produced a crash report:

```text
UnityPlayer.dll caused an Access Violation (0xc0000005)
Read from location 000001a0 caused an access violation.
```

- The last game log line before the crash comes from level generation (`Path slope: ...`).
- The crashing thread was entered through Mono, and its managed frames have no names in the report.
- No named frame mentions InControl or the probe, but the unnamed frames mean **this does not rule them out**.
- The patch only sets one flag when a device is created, and the probe was removed afterwards.

A likely explanation is level generation touching objects that were being destroyed during shutdown. **This is unconfirmed**, as it has not been tried on an unmodified game.

## Hypotheses tested and rejected

| Hypothesis | Result |
|---|---|
| Bluetooth link dropping | Not supported: connected and sending packets in the 20 s sample, no related disconnect found in the system log |
| `XInputInterface32` load errors | Noise: `XInputInterface64.dll` is loaded by the running game |
| `InputManager.BlockInputSingleFrame` | Rejected as the main cause: it sets a 2-frame counter |
| Slowed time (`timeScale` 0.01) delaying menu selection | Rejected: that `UIMenu` path waits for end of frame. Freezes also occurred at `ts=1.00`. The slowdown is the intended pause transition |
| Steam Input, DS4Windows, reWASD, HID filters | No such configuration was found on the test PC. Steam's global setting was not confirmed |

## Open questions

1. **Does the crash after Alt+F4 during a level load also occur without the patch?** Not tested.
2. **Which raw axis holds the unknown device active?** Not logged.
3. **Why was B reported as working during freezes?** No B press was logged with the unknown device active.
4. **Which other controllers are affected?** Any XInput pad whose Unity name matches no hidden profile could be, but this is untested.
5. **What caused an unrelated exception burst?** One session logged 2,548 `NullReferenceException`s reading `Rigidbody.velocity` from `PlayerInfoImpact` and `State_InGame`. They are not in the probe's call path, and the next session with a modified DLL logged none. That session did not repeat the same state sequence, so a link is unlikely but not fully ruled out.
