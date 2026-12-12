# Report for the Descenders developers

**Summary:** on Windows, an Xbox controller over Bluetooth can be registered twice by InControl. When the duplicate unknown device becomes `ActiveDevice`, game actions stop receiving the controller for several seconds. Reproduced on Steam build `24473652`, Unity 2017.4.40f1.

This is a community report, not an official patch. Please verify it against your own source, where the names are not obfuscated. The evidence and its limits are in the [technical analysis](TECHNICAL_ANALYSIS.md).

## Reproduce

1. On Windows, pair an Xbox Wireless Controller (PID `0B13`) over Bluetooth and turn it on.
2. Start the game, then check the log for `[InControl] Joystick 1: "'"`.
3. Ride with frequent trigger and stick use, or press Start repeatedly.
4. Input stops for a few seconds, then returns.

Expected control case: connect the same controller **after** launch. The name is empty, no unknown device is created and no freeze was seen in about 5.5 minutes.

## Cause

| Step | Location |
|---|---|
| XInput and Unity device managers run together on Windows | `InControl.InputManager.SetupInternal` |
| Duplicates are hidden only for known profiles | `InControl.XInputDeviceManager.Enable` |
| The Bluetooth name `'` matches no profile, so an unknown device is attached | `InControl.UnityInputDeviceManager.DetectJoystickDevice` |
| Any raw input advances the unknown device's tick | `InControl.InputDevice.Commit` |
| The most recent device becomes active, using a strict comparison | `InControl.InputManager.UpdateActiveDevice`, `LastInputAfter` |
| Game actions bind only to the active device | Your `InputManager.Update` |

Runtime sample with the patch not applied: the unknown device stayed active for up to 8.295 s, with no usable button or direction input logged.

## Suggested fixes

Your call, as you know the code and the supported devices.

**Minimal:** the community candidate. In the profile-less `UnityInputDevice` constructor:

```csharp
public UnityInputDevice(int joystickId, string joystickName)
    : this(null, joystickId, joystickName)
{
    Passive = true;
}
```

Trade-off: a truly unknown, non-XInput pad cannot become active. Check how this interacts with key rebinding for unknown devices. Community validation so far: one session of about 3 minutes with the pad on before launch, where the unknown device was listed in all 739 log rows and active in none, and the player reported no freezes.

**More targeted:** in `DetectJoystickDevice`, skip the unknown device when XInput is enabled and the joystick is an XInput device. Windows marks these with `IG_` in the HID device path, which matches this controller's instance ID. Unity does not expose that path, so this probably needs native lookup.

**Also worth checking:**

- A newer InControl release may already handle this. This was not checked.
- A later Unity version may report a usable name. Why 2017.4 reports `'` was not determined.
- Adding the name to a profile is not recommended: `'` looks like an artifact, not a stable name.

## Please help confirm

- Which raw axis keeps the unknown device active.
- Whether B can really still respond during a freeze, as one player reported.
- Which other controllers are affected.
- Whether a `NullReferenceException` burst on `Rigidbody.velocity` in `PlayerInfoImpact` and `State_InGame` is related. It appeared once, on a build with diagnostic logging, and did not recur. It is probably unrelated.

- Whether Alt+F4 during a level load crashes an unmodified game. It crashed once on the test build, with an access violation in `UnityPlayer.dll` during level generation. Details are in the [technical analysis](TECHNICAL_ANALYSIS.md#crash-after-alt-f4-during-a-level-load).

## Note on the modified DLL

Testing used a modified `Assembly-CSharp.dll`, and the game connected to online rooms during those tests. Nothing was changed apart from the input fix and diagnostic logging. If your anti-cheat flagged these sessions, that is the reason.
