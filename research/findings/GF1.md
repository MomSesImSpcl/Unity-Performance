# GF1: Springs, camera shake, time scale, haptics, flying icons, lists with rows of different height, lightning

- URL: own measurements and tests; public pages per finding
- Retrieved: 2026-12-27; Unity 6000.7.1f1
- License: own code
- Status: done

Setup: Windows 10 x64 release players (IL2CPP Master, CoreCLR), i7-5930K, GTX 1080 Ti (driver 32.0.15.7640), D3D12, 32 GB; Unity 6000.7.1f1, URP 17.7. Garbage is counted on CoreCLR: an IL2CPP release player reads only the growth of its heap, which hides small garbage; uGUI 2.7, Input System 6.7.0. "Own calculation": a console program with the same C# file that the page prints, no Unity. "Player probe": the same file in both players. Costs stand on the pages and in `numbers/ui.md`.

## Findings

### GF1-F01: Springs: the closed step gives the same result for one long step and many short ones, for damping below, at and above 1
- Conditions: target constant within the step; 32-bit floats.
- Evidence: own calculation, 144 cases (0.5 to 20 Hz, damping 0 to 4, three starts) against a fourth-order Runge-Kutta in 64 bit: one step of 0.2 s off by at most 6.4e-6 of the swing, 2,000 steps by 4.5e-4; damping 0.98 to 1.02 in 4,000 steps off by at most 3.5e-5, no jump at 1. Frame times 0, negative, NaN: unchanged. 60 s in one step: at rest. player probe `spring` repeats it in the player.

### GF1-F02: Springs: the peak of semi-implicit Euler depends on the frame rate
- Conditions: kick 25 per second, 6 Hz, damping 0.4, one step per frame.
- Evidence: own calculation: 0.003 (30 fps), 0.228 (60), 0.287 (90), 0.327 (144), 0.357 (240); exact 0.400. With steps of at most 1/120 s: 0.315 to 0.357.

### GF1-F03: Springs: semi-implicit Euler is stable only for `w * dt < 2 * (sqrt(d * d + 1) - d)`
- Conditions: speed updated from the old position and old speed, then position from the new speed.
- Evidence: eigenvalues of the step matrix (Jury conditions); own calculation finds the first growing frequency at 13.0, 8.0, 6.5 and 4.0 Hz against 12.9, 7.9, 6.5 and 4.0 Hz from the formula.

### GF1-F04: Springs: overshoot of a move is `exp(-pi * d / sqrt(1 - d * d))`; the envelope is at 2 % after about `4 / (d * w)`; at damping 1 `(1 + wt) * exp(-wt)` is 0.02 at wt = 5.83, that is 0.93 / hertz
- Evidence: standard second-order step response; values recalculated.

### GF1-F05: Springs: `KickSpeed` reaches the wanted peak
- Evidence: derived from the solution for a start at rest with a speed; own calculation, 27 cases with damping 0 to 3, error below 0.6 %.

### GF1-F06: Springs: without an outside source
- Start values by feel: design judgement, no source.

### GF1-F07: Camera shake: strength as a power of a number that events add to and that falls evenly; in 3D turn the camera only
- Evidence: S. Eiserloh, "Math for Game Programmers: Juicing Your Cameras With Math", GDC 2016, machine-read text of the slides (https://archive.org/details/GDC2016Eiserloh, read 2026-12-27; neither the pictures nor the talk): one value from 0 to 1, raised by 0.2 or 0.5 per event, falls linearly; shake is its square or cube; smoothed noise with an own seed per axis; added to an untouched base camera; 2D moves and turns, 3D only turns, without a reason in the text. Angles and distances are not in the slides. Bounds, exact rest and independence of the axes: player probe `feel`.

### GF1-F08: Camera shake: a ceiling per kind of event, a clear for camera cuts, standing still behind a menu
- Evidence: player probe `feel`, rows `shake_ceiling_0.4` and `shake_pause_and_clear`.

### GF1-F09: Camera shake: a turn of 0.5 degrees moves the middle of the picture 17 cm at 20 m; a roll leaves it
- Evidence: geometry, 20 * tan(0.5 degrees) = 0.175 m.

### GF1-F10: Camera shake: noise speed against frame rate
- Conditions: gradient noise, one axis.
- Evidence: own calculation, 40,000 places: the mean change per frame is 0.17, 0.33, 0.51, 0.72 and 1.0 of the change to an unrelated place at 0.1, 0.2, 0.33, 0.5 and 1 noise cells per frame.

### GF1-F11: Camera shake: several Cinemachine impulses add up by default, with Use Largest as the other mode
- Evidence: https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/CinemachineImpulseListener.html (Signal Combination Mode).

### GF1-F12: Camera shake: `CinemachineImpulseManager.IgnoreTimeScale` switches the impulse clock to real time
- Evidence: public source, `CinemachineImpulseManager.cs`, property `CurrentTime` (https://github.com/Unity-Technologies/com.unity.cinemachine, main, read 2026-12-26).

### GF1-F13: Camera shake: a shake that reads its start pose leaves an offset when two overlap
- Evidence: player probe `feel`, row `simple_shake`.

### GF1-F14: Hit stop and time scale: a change of `Time.timeScale` works on the following frames; at 0 `FixedUpdate` and `WaitForSeconds` do not run; multiply `fixedDeltaTime` to keep physics steps per real second
- Evidence: [Time-timeScale](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Time-timeScale.html)

### GF1-F15: Hit stop and time scale: overlapping freezes take the longer rest, a pause holds, a hitch costs at most 1/30 s, the start values come back
- Evidence: own calculation with a stand-in for `Time` at 20, 30, 60 and 144 fps; player probe `feel`, also with the simple coroutine for comparison.

### GF1-F16: Hit stop and time scale: 0.15 s of play after a stop, in which only a longer one counts
- Evidence: player probe `feel`, rows `ten_hits_0.1_apart` and `only_a_longer_stop_in_the_gap`; the length of the gap is design judgement.

### GF1-F17: Rumble and phone haptics: when the player changes the pad, the old one falls silent and the new one goes on
- Evidence: player probe `feel`, row `rumble_other_pad`.

### GF1-F18: Rumble and phone haptics: supported pads and systems, 10 s on Android, late first call on iOS, two minutes
- Evidence: https://docs.unity.com/en-us/com.unity.inputsystem/7.1.0/manual/gamepad-haptics; the same text stands in the docs of package 6.7.0.

### GF1-F19: Rumble and phone haptics: a motor keeps its speed until the next call
- Evidence: package source, `DualMotorRumble.SetMotorSpeeds` sends the speeds and starts no timer; the docs name the Android exception.

### GF1-F20: Rumble and phone haptics: `Handheld.Vibrate` has no length or strength
- Evidence: [Handheld.Vibrate](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Handheld.Vibrate.html)

### GF1-F21: Rumble and phone haptics: Unity adds `VIBRATE` for its own call
- Evidence: [android-permissions-in-unity](https://docs.unity3d.com/6000.7/Documentation/Manual/android-permissions-in-unity.html)

### GF1-F22: Rumble and phone haptics: `createPredefined` and the three effects need API 29 and fall back to a generic pattern
- Evidence: https://developer.android.com/reference/android/os/VibrationEffect ; permission and foreground: https://developer.android.com/reference/android/os/Vibrator

### GF1-F23: Rumble and phone haptics: no haptics rather than a buzz, weaker for frequent events
- Evidence: https://developer.android.com/develop/ui/views/haptics/haptics-principles

### GF1-F24: Rumble and phone haptics: iOS 10, deprecated initialiser (iOS 27), follower from iOS 17.5, `prepare` holds for seconds, the system decides whether to play
- Evidence: https://developer.apple.com/documentation/uikit/uiimpactfeedbackgenerator, https://developer.apple.com/documentation/uikit/uifeedbackgenerator/prepare(), https://developer.apple.com/documentation/applepencil/playing-haptic-feedback-in-your-app

### GF1-F25: Rumble and phone haptics: without an outside source
- Not run on a phone: the C# of both branches compiles against the Editor's Android JNI module, the `.mm` file was not compiled. Start values: design judgement.

### GF1-F26: Flying icons: amounts add up exactly, the rest is reported on disable, the target may move or vanish
- Evidence: player probe `icons`, 34 cases.

### GF1-F27: Flying icons: a disabled graphic clears its CanvasRenderer; `RectMask2D` culls by the rectangle of the graphic
- Evidence: uGUI 2.7 source, `Graphic.OnDisable`, `MaskableGraphic.Cull` with `rootCanvasRect`.

### GF1-F28: Flying icons: a canvas mesh of 65,000 vertices or more throws, so fewer than 16,250 quads
- Evidence: uGUI 2.7 source, `VertexHelper.FillMesh`, `k_MaxVertCount`.

### GF1-F29: Flying icons: a handler that always launches again never returns when the component is disabled in mid flight
- Evidence: read from the code of the page: `OnDisable` reports, `Launch` on an inactive component reports at once. Not run.

### GF1-F30: Flying icons: without an outside source
- Costs: player probe `icons`.

### GF1-F31: Lists with rows of different height: right rows at every position, for both start edges and endless; no visible jump while heights are measured, rows are inserted before and behind the view and resized; exact jumps with guessed heights; snaps end on a row
- Evidence: own calculation with stand-ins for the Unity types: 8,000 random views, 3,536 scroll steps, 1,200 jumps, 600 changes, 28 releases, 0 failures; player probe `list` repeats it with the real `ScrollRect`, vertical and horizontal, also during a drag.

### GF1-F32: Lists with rows of different height: rows can be added while the panel was never open, and to an endless list that is on the screen
- Evidence: player probe `list`, row `filled_before_it_was_open_and_added_to_a_loop`.

### GF1-F33: Lists with rows of different height: a correction of `content.anchoredPosition` during a drag is undone and counted as speed
- Evidence: uGUI 2.7 source, `ScrollRect.OnBeginDrag` stores `m_ContentStartPosition`, `OnDrag` sets the position from it, `LateUpdate` computes the velocity from the change of position while dragging.

### GF1-F34: Lists with rows of different height: rest position `speed / -ln(decelerationRate)`
- Evidence: `ScrollRect.LateUpdate` multiplies the velocity with `pow(decelerationRate, deltaTime)`; integral of that. Own calculation of the stepped form for 1,000 units per second: 482, 491 and 495 units at 30, 60 and 120 fps against 499.

### GF1-F35: Lists with rows of different height: no list library is needed for rows of different height: against LoopScrollRect 1.1.6 (MIT) on the same rows 0.083 to 0.11 / 0.099 to 0.13 ms per frame instead of 0.14 to 0.18 / 0.15 to 0.20 ms (IL2CPP / CoreCLR), and no garbage instead of 130 to 182 B per frame (CoreCLR)
- Conditions: vertical, rows of one text, 40 to 120 units high, 1,000 and 10,000 rows, with and without new rows at the front; median of three runs; measured before the list could be horizontal.
- Evidence: player probe `listlib`.

### GF1-F36: Lists with rows of different height: without an outside source
- Costs: player probe `list`.

### GF1-F37: Lightning: bend of at most 2.77 times the first push with 32 pieces
- Evidence: sum of 0.7^k for five levels; player probe `bolt` measures the widest one.

### GF1-F38: Lightning: `SetPositions` is preferred over `SetPosition` for all points
- Evidence: [LineRenderer.SetPositions](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/LineRenderer.SetPositions.html)

### GF1-F39: Lightning: `LineRenderer.material` makes a copy that must be destroyed
- Evidence: [Renderer-material](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Renderer-material.html)

### GF1-F40: Lightning: without an outside source
- Costs: player probe `bolt`.
