# Camera shake, hit stop, slow motion and pause from code

The code. When and how strong: [camera shake](../game-feel/camera.md#shake-when-how-strong-which-axes), [hit stop and slow motion](../game-feel/hit-stop-time.md). For a shake that several hits feed, a freeze of a few frames on a hit, bullet time, and a pause menu that has to live with both.

## Camera shake from several sources (CinemachineImpulseSource or your own)

**With Cinemachine**: `CinemachineImpulseSource` on the thing that causes it, Impulse Listener extension on the camera, `GenerateImpulseWithForce(force)`. The listener adds all active impulses (Signal Combination Mode Additive, the default; Use Largest takes only the strongest). Set `CinemachineImpulseManager.Instance.IgnoreTimeScale = true` once at the start of the game, or the shake stands still during a [hit stop](#hit-stop-slow-motion-and-pause-one-owner-of-timetimescale). Rotation only, and the player's setting: [Impulse](../game-feel/camera.md#cinemachine-impulse-rotation-only-player-setting-hit-stop).

**Without Cinemachine**: all sources add to one number between 0 and 1 that falls by itself. The strength is its square, so small hits stay small and several in a row grow: three hits of 0.4 give 0.16, 0.64 and 1 of the full strength.

Copy [`templates/CameraShake.cs`](../../templates/CameraShake.cs) (tests for it and for `GameTime` below: [`ShakeHitStopTests.cs`](../../templates/ShakeHitStopTests.cs)) unless the project has a shake already. It sits on an empty child between the camera rig and the camera.

```csharp
shake.Add(0.3f);                                  // 0.3 clear hit, 0.5 to 0.7 heavy hit, 1 explosion beside the player
shake.Add(0.15f, ceiling: 0.4f);                  // this kind of event alone never shakes more than 0.4
shake.AddAt(explosion, range: 25f, amount: 1f);   // weaker with the distance, nothing from 25 units on
shake.Clear();                                    // camera cut, teleport, respawn: the next LateUpdate writes the rest pose
shake.Strength = 0.5f;                            // player option, 0 switches the shake off
```

In the Inspector: `_maxAngles` (2, 2, 3), `_maxOffset` (0, 0, 0), `_fallPerSecond` 1.2, `_noiseSpeed` 18. The component switches itself off at rest, and `Add` switches it on again.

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

Copy [`templates/GameTime.cs`](../../templates/GameTime.cs) (tests: [`ShakeHitStopTests.cs`](../../templates/ShakeHitStopTests.cs)) unless the project has such a class already. Put it on one object that lives as long as the game runs.

```csharp
time.HitStop(0.08f);           // several hits at once freeze once: the longer rest counts, never the sum
time.SlowMotion(0.3f, 1.5f);   // scale, real seconds; of several the slowest counts
time.IsPaused = true;          // wins over both; what is left of them follows after the pause
time.HitStopStrength = 0.5f;   // player option from 0 to 1, 0 switches hit stops off
```

Disabling it goes back to normal speed, because the time scale outlives scenes.

- **Which hits ask, and how long**: [hit stop](../game-feel/hit-stop-time.md#hit-stop-freeze-frame-when-and-how-long). `HitStop` takes the longest of overlapping stops and leaves 0.15 s of play after each, in which only a longer stop gets through.
- **An option from 0 to 1** in the settings goes into `HitStopStrength`. It weakens decorative slow motion too: `SlowMotion(Mathf.Lerp(1f, scale, option), seconds)`.
- **A hitch in the frame of the hit** (first use of an effect) costs at most 1/30 s of the freeze, because the frame time is capped. `WaitForSecondsRealtime` counts the whole hitch, and the freeze is over before a player has seen it.
- `Time.timeScale` works from the next frame on. At 0 `Time.deltaTime` is 0 (guard divisions by it) and `FixedUpdate` and `WaitForSeconds` do not run.
- **`fixedDeltaTime` times the scale** keeps the number of physics steps per real second in slow motion. Without it objects move in visible steps. Leave it alone at scale 0: `GameTime` keeps the last step above 0.
- **What must go on** during a stop runs on unscaled time: [list](../game-feel/hit-stop-time.md#what-keeps-running-while-timetimescale-is-0).
- **Multiplayer, or several players on one screen**: never the time scale. Freeze only the picture of the [two figures](../game-feel/hit-stop-time.md#hit-stop-without-timetimescale-only-the-two-figures-multiplayer).
