# Camera shake, hit stop, slow motion and pause from code

The code. When and how strong: [camera shake](../game-feel/camera.md#shake-when-how-strong-which-axes), [hit stop and slow motion](../game-feel/hit-stop-time.md). For a shake that several hits feed, a freeze of a few frames on a hit, bullet time, and a pause menu that has to live with both.

## Camera shake from several sources (CinemachineImpulseSource or your own)

**With Cinemachine**: `CinemachineImpulseSource` on the thing that causes it, Impulse Listener extension on the camera, `GenerateImpulseWithForce(force)`. The listener adds all active impulses (Signal Combination Mode Additive, the default; Use Largest takes only the strongest). Set `CinemachineImpulseManager.Instance.IgnoreTimeScale = true` once at the start of the game, or the shake stands still during a [hit stop](#hit-stop-slow-motion-and-pause-one-owner-of-timetimescale). Rotation only, and the player's setting: [Impulse](../game-feel/camera.md#cinemachine-impulse-rotation-only-player-setting-hit-stop).

**Without Cinemachine**: all sources add to one number between 0 and 1 that falls by itself. The strength is its square, so small hits stay small and several in a row grow: three hits of 0.4 give 0.16, 0.64 and 1 of the full strength.

```csharp
using UnityEngine;

/// Sits on an empty child between the camera rig and the camera; its rest pose is zero. All sources add to one number.
public sealed class CameraShake : MonoBehaviour
{
    [SerializeField] private Vector3 _maxAngles = new Vector3(2f, 2f, 3f);
    [SerializeField] private Vector3 _maxOffset = Vector3.zero;   // 2D: (0.3, 0.3, 0) and only the roll above
    [SerializeField] private float _fallPerSecond = 1.2f, _noiseSpeed = 18f;
    private float _shake, _clock;

    /// Player option: 0 switches the shake off.
    public float Strength { get; set; } = 1f;

    /// 0.3 clear hit, 0.5 to 0.7 heavy hit, 1 explosion beside the player. ceiling: this kind of event alone never shakes more.
    public void Add(float amount, float ceiling = 1f)
    {
        _shake = Mathf.Max(_shake, Mathf.Min(_shake + amount, Mathf.Min(ceiling, 1f)));
        enabled = true;
    }

    public void AddAt(Vector3 source, float range, float amount, float ceiling = 1f)
    {
        float near = 1f - Vector3.Distance(source, transform.position) / range;
        if (near > 0f) Add(amount * near * near, ceiling);
    }

    /// Camera cut, teleport, respawn: the next LateUpdate writes the rest pose.
    public void Clear() => _shake = 0f;

    private void LateUpdate()
    {
        float seconds = Mathf.Min(Time.unscaledDeltaTime, 1f / 30f);   // goes on during a hit stop
        _shake = Mathf.Max(0f, _shake - _fallPerSecond * seconds);
        _clock += _noiseSpeed * seconds;
        float power = _shake * _shake * Strength;
        transform.SetLocalPositionAndRotation(
            Vector3.Scale(_maxOffset, Noise(10.5f)) * power,
            Quaternion.Euler(Vector3.Scale(_maxAngles, Noise(0.5f)) * power));
        if (_shake == 0f) enabled = false;   // the pose just written is exactly the rest pose
    }

    // A row of its own per axis, or the camera moves along one line. Not a whole number: Perlin noise is constant there.
    private Vector3 Noise(float row) => new Vector3(Mathf.PerlinNoise(_clock, row), Mathf.PerlinNoise(_clock, row + 1f), Mathf.PerlinNoise(_clock, row + 2f)) * 2f - Vector3.one;
}
```

- **The shake has a child of its own** between the rig and the camera, with position and rotation zero. The script writes the whole pose each frame and never reads it back, so nothing can drift. "Read the start position, shake, put it back" leaves an offset as soon as two shakes overlap.
- **A new shake never replaces the running one**, or a footstep cancels an explosion.
- **Automatic fire, footsteps of a giant**: give the call a `ceiling` (`Add(0.15f, 0.4f)`), or a row of small events climbs to the full shake. An explosion still goes above it.
- **Camera cut, teleport, respawn**: `Clear()`.
- **3D: turn, do not move.** Moving pushes the camera into walls. **2D**: offset 0.3 units at orthographic size 5 and roll 2 degrees.
- **Unscaled time**, so that it goes on during a hit stop. For a pause menu set `enabled = false` when it opens and `true` when it closes: the picture stands still with the game, and the rest of the shake follows afterwards.
- **With a crosshair**: only roll (`_maxAngles` = 0, 0, 3). It leaves the middle of the picture where it is; a turn of 0.5 degrees up or sideways puts the crosshair 17 cm beside the aim at 20 m.
- `_noiseSpeed` is roughly the changes per second. Keep it under a third of the frame rate: 18 for 60 fps, 10 for 30 fps. At a third one frame already moves half as far as a jump to a random place, at the full frame rate it is one.
- **A direction** (shot from the left, own recoil) is not noise: use a [spring kick](../coding/springs.md#recoil-and-other-kicks-addforce-for-a-spring) on another child.
- **An option from 0 to 1** in the settings goes into `Strength`. Shake makes some players sick.

## Hit stop, slow motion and pause: one owner of Time.timeScale

One class writes `Time.timeScale`; everything else asks it. Two scripts that each save, set and restore the value break each other: the end of a hit stop wakes a paused game, and the second hit is cut short by the end of the first.

```csharp
using System.Collections.Generic;
using UnityEngine;

/// The only class that writes Time.timeScale. Hit stops, slow motion and the pause menu ask here.
public sealed class GameTime : MonoBehaviour
{
    private struct Slow { public float Scale, Left; }

    private const float LongestFrame = 1f / 30f, Gap = 0.15f;
    private readonly List<Slow> _slows = new List<Slow>(8);
    private float _freezeLeft, _gapLeft, _lastStop, _fixedStep;
    private bool _isPaused;

    public bool IsPaused
    {
        get => _isPaused;
        set { _isPaused = value; Apply(); }
    }

    /// Player option from 0 to 1: 0 switches hit stops off.
    public float HitStopStrength { get; set; } = 1f;

    /// Several hits at once freeze once: the longer rest counts, never the sum. Shortly after a stop only a longer one counts.
    public void HitStop(float seconds)
    {
        seconds *= HitStopStrength;
        if (_gapLeft > 0f && seconds <= _lastStop) return;
        _lastStop = _freezeLeft > 0f ? Mathf.Max(_lastStop, seconds) : seconds;
        _freezeLeft = Mathf.Max(_freezeLeft, seconds);
        _gapLeft = 0f;
        Apply();
    }

    public void SlowMotion(float scale, float seconds)
    {
        _slows.Add(new Slow { Scale = scale, Left = seconds });
        Apply();
    }

    private void Awake() => _fixedStep = Time.fixedDeltaTime;

    private void Update()
    {
        if (_isPaused) return;
        float seconds = Mathf.Min(Time.unscaledDeltaTime, LongestFrame);   // a hitch must not eat the freeze
        if (_freezeLeft > 0f)
        {
            if (Time.deltaTime == 0f) _freezeLeft -= seconds;   // not in the frame of the request: that one still moved
            if (_freezeLeft <= 0f) _gapLeft = Gap;
        }
        else
        {
            _gapLeft -= seconds;
            for (int i = _slows.Count - 1; i >= 0; i--)
            {
                Slow slow = _slows[i];
                slow.Left -= seconds;
                if (slow.Left > 0f) _slows[i] = slow; else _slows.RemoveAt(i);
            }
        }
        Apply();
    }

    private void Apply()
    {
        float scale = 1f;
        foreach (Slow slow in _slows) scale = Mathf.Min(scale, slow.Scale);
        float step = _fixedStep * scale;   // as many physics steps per real second in slow motion
        if (_isPaused || _freezeLeft > 0f) scale = 0f;
        if (Time.timeScale != scale) Time.timeScale = scale;
        if (!Mathf.Approximately(Time.fixedDeltaTime, step)) Time.fixedDeltaTime = step;
    }

    private void OnDisable()   // the time scale outlives scenes
    {
        _slows.Clear();
        _freezeLeft = _gapLeft = 0f;
        _isPaused = false;
        Apply();
    }
}
```

- **Which hits ask, and how long**: [hit stop](../game-feel/hit-stop-time.md#hit-stop-freeze-frame-when-and-how-long). `HitStop` takes the longest of overlapping stops and leaves 0.15 s of play after each, in which only a longer stop gets through.
- **An option from 0 to 1** in the settings goes into `HitStopStrength`. It weakens decorative slow motion too: `SlowMotion(Mathf.Lerp(1f, scale, option), seconds)`.
- **A hitch in the frame of the hit** (first use of an effect) costs at most 1/30 s of the freeze, because the frame time is capped. `WaitForSecondsRealtime` counts the whole hitch, and the freeze is over before a player has seen it.
- `Time.timeScale` works from the next frame on. At 0 `Time.deltaTime` is 0 (guard divisions by it) and `FixedUpdate` and `WaitForSeconds` do not run.
- **`fixedDeltaTime` times the scale** keeps the number of physics steps per real second in slow motion. Without it objects move in visible steps. Leave it alone at scale 0.
- **What must go on** during a stop runs on unscaled time: [list](../game-feel/hit-stop-time.md#what-keeps-running-while-timetimescale-is-0).
- **Multiplayer, or several players on one screen**: never the time scale. Freeze only the picture of the [two figures](../game-feel/hit-stop-time.md#hit-stop-without-timetimescale-only-the-two-figures-multiplayer).
