# Rumble and phone haptics: gamepad motors, taps on Android and iOS

The code. When vibration helps, how strong and how long: [haptics in game feel](../game-feel/haptics.md).

## Gamepad rumble (Input System, SetMotorSpeeds)

`Gamepad.SetMotorSpeeds(low, high)` sets the motors until the next call; nothing stops them by itself. So one component per player owns the calls and mixes the pulses.

```csharp
using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// Rumble of one player's gamepad. Pulses overlap: each motor follows the strongest one, not the sum.
public sealed class Rumble : MonoBehaviour
{
    private struct Pulse { public float Low, High, Left, Seconds; }

    private const float SmallestChange = 0.02f;
    private readonly Pulse[] _pulses = new Pulse[4];
    private float _low, _high;   // what the motors do now
    private Gamepad _pad;

    /// The pad of the player who feels it, not Gamepad.current.
    public Gamepad Pad
    {
        get => _pad;
        set
        {
            if (_pad == value) return;
            if (_low != 0f || _high != 0f) Send(0f, 0f);   // or the old pad rumbles on
            _pad = value;
        }
    }

    /// Player option, 0 to 1.
    public float Strength { get; set; } = 1f;

    /// low: the heavy left motor, weight. high: the light right motor, sharpness.
    public void Play(float low, float high, float seconds)
    {
        int slot = 0;   // the pulse that ends first gives way
        for (int i = 1; i < _pulses.Length; i++) if (_pulses[i].Left < _pulses[slot].Left) slot = i;
        _pulses[slot] = new Pulse { Low = low, High = high, Left = seconds, Seconds = seconds };
        enabled = true;
    }

    private void Update()
    {
        float low = 0f, high = 0f;
        bool isPlaying = false;
        for (int i = 0; i < _pulses.Length; i++)
        {
            ref Pulse pulse = ref _pulses[i];
            if (pulse.Left <= 0f) continue;
            float left = pulse.Left / pulse.Seconds, power = left * left * Strength;
            low = Mathf.Max(low, pulse.Low * power);
            high = Mathf.Max(high, pulse.High * power);
            pulse.Left -= Time.unscaledDeltaTime;
            isPlaying = true;
        }
        if (!isPlaying) enabled = false;   // OnDisable stops the motors
        else if (Mathf.Abs(low - _low) > SmallestChange || Mathf.Abs(high - _high) > SmallestChange) Send(low, high);
    }

    // A motor keeps its last speed until it is told otherwise
    private void OnDisable()
    {
        Array.Clear(_pulses, 0, _pulses.Length);
        if (_low != 0f || _high != 0f) Send(0f, 0f);
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus) enabled = false;
    }

    private void Send(float low, float high)
    {
        _low = low;
        _high = high;
        if (_pad != null && _pad.added) _pad.SetMotorSpeeds(low, high);
    }
}
```

- **Strongest pulse per motor, not the sum and not the last one.** Otherwise a footstep ends the rumble of an explosion.
- **The pad of the player who was hit**, for example from `PlayerInput`, not `Gamepad.current`: that is the pad used last.
- **Every way out sets 0**: end, disable, scene change, loss of focus. For the pause menu set `enabled = false`.
- Values for `Play` per event: [start values](../game-feel/haptics.md#start-values-for-a-gamepad-and-what-the-recipes-mean). The player's option goes into `Strength`.
- **Where it works** (Input System 6.7 and 7.1): Xbox pads on Windows, PS4 pads on Windows and macOS, console pads with the console's package. Gamepads on Android from Unity 6000.6: stops about 10 s after the last call; on Android 11 and older often one motor or only on and off. Gamepads on iOS, tvOS and visionOS from Unity 6000.7: the first call is late, and again after 2 minutes at 0. So send one very short, weak pulse while loading.

## Phone haptics: taps through VibrationEffect and UIImpactFeedbackGenerator

`Handheld.Vibrate()` gives no control over length or strength: the system decides. It is too coarse for buttons and hits. Three short taps cover most games:

```csharp
using UnityEngine;

public enum Tap { Tick, Click, Heavy }

/// Short taps on the phone itself. Create it once, for example with the settings, and keep it.
public sealed class PhoneTap
{
    public bool IsOn { get; set; } = true;

#if UNITY_ANDROID && !UNITY_EDITOR
    private static readonly int[] EffectIds = { 2, 0, 5 };   // VibrationEffect.EFFECT_TICK, EFFECT_CLICK, EFFECT_HEAVY_CLICK
    private readonly AndroidJavaObject[] _effects = new AndroidJavaObject[3];
    private readonly AndroidJavaObject _vibrator;

    public PhoneTap()
    {
        using var version = new AndroidJavaClass("android.os.Build$VERSION");
        if (version.GetStatic<int>("SDK_INT") < 29) return;   // older: no taps, a plain vibration only buzzes
        using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
        using var effect = new AndroidJavaClass("android.os.VibrationEffect");
        for (int i = 0; i < _effects.Length; i++) _effects[i] = effect.CallStatic<AndroidJavaObject>("createPredefined", EffectIds[i]);
        _vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
    }

    public void Play(Tap tap)
    {
        if (IsOn && _vibrator != null) _vibrator.Call("vibrate", _effects[(int)tap]);
    }
#elif UNITY_IOS && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")] private static extern void PlayPhoneTap(int tap);

    public void Play(Tap tap)
    {
        if (IsOn) PlayPhoneTap((int)tap);
    }
#else
    public void Play(Tap tap) { }
#endif
}
```

iOS part, a file `PhoneTap.mm` in `Assets/Plugins/iOS`:

```objc
#import <UIKit/UIKit.h>

extern "C" void PlayPhoneTap(int tap)
{
    static UIImpactFeedbackGenerator* taps[3];
    if (taps[0] == nil)
    {
        taps[0] = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleLight];
        taps[1] = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleMedium];
        taps[2] = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleHeavy];
    }
    [taps[tap] impactOccurred];
    [taps[tap] prepare];   // the next one within a few seconds comes without delay
}
```

- **Android**: `createPredefined` needs Android 10 (API 29). The `VIBRATE` permission must be in the manifest: Unity adds it by itself only for its own call `Handheld.Vibrate`. Do not replace the missing taps of old phones with a one-shot vibration: Google's guide prefers no haptics to a buzz.
- **iOS**: works from iOS 10. `initWithStyle:` is deprecated from the iOS 27 SDK on; its follower `feedbackGeneratorWithStyle:forView:` needs iOS 17.5. The system plays nothing without the hardware, in the background, or when the player switched haptics off. Do not test for that, just call it.
- **One call per event, never per frame.** Each Android call goes through JNI and makes garbage.
- The more often something happens, the weaker the tap: Tick while scrolling through values, Click for a button, Heavy for a rare big event. An option to switch it off belongs in the settings.
