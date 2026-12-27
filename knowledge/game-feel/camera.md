# Camera in play: follow, look-ahead, line of sight, cuts, zoom, field of view, shake, kick

Open when a camera follows, frames, turns, zooms or reacts to an event. Cinemachine setup: [Cinemachine](../authoring/animation-cameras-recorder.md); extra cameras and stacks: [camera stack](../authoring/cameras-stacking-capture.md). Aim by stick, mouse and finger: [aim](aim-selection.md). Unity 6.7.

## What wins when several things want the camera

1. **The player's own view input.** It interrupts every automatic turn, hint and re-centering at once. Automatic movement comes back after 1 to 2 s without input [start], or when the player moves on. Offer a switch for it.
2. The controlled character stays in view.
3. What threatens the player, or the locked target.
4. Hints of the level: goal, landmark, loot. They only pull a little.
5. Effects: shake, kick, change of field of view.

- One writer each for yaw, pitch, distance, offset and field of view; effects are added on top as offsets. Two scripts that push the same value cancel each other or jitter.
- **Order of objects**: rig that follows, then the turning part, then a child that carries only effects, with the camera on it. Aim rays and the direction of the stick come from the rig, never from the shaken camera. Every frame starts from the unshaken pose, so nothing adds up.
- Camera motion that the player did not cause is the risky kind: in a driving game, people who drove got sick less often than people who watched the same pictures [study, abstract].

## Follow: window, look-ahead, landing

- **Not every step moves the camera.** Side view: a window of about a third of the screen width [start] in which it stands still; smaller for fast characters.
- **A jump does not move it.** Hold the height until the character lands higher, falls below the held height or nears the edge; then move to the new ground. Characters that fly or hover need another rule.
- Falling is followed faster than rising, or the landing place stays hidden.
- **Get up to speed before the edge**: let the camera start at about 25 % off center [start], instead of jumping from standstill to full speed at the edge of the window.
- **Look-ahead** toward facing or aim: up to a quarter of the screen width [start]. Change the side only after the player has walked a threshold back, or it swings with every turn. Look-ahead from velocity suits flying and driving; with jumps it bounces, so horizontal only (Position Composer: Lookahead Ignore Y).

## Smoothing, `LateUpdate`, Cinemachine Damping

- **Smoothing leaves the character behind** by `speed / k`: [numbers](easing.md). Smooth less at high speed and set a hard limit on the screen that wins over the smoothing (Position Composer: Hard Limits).
- Move it in `LateUpdate`. A target with a `Rigidbody` needs Interpolate, or the picture jitters [engine]. The Cinemachine Brain: Smart Update.
- **Cinemachine Damping** is the time until 1 % of the distance is left [engine, read in the source of 6.7]; `SmoothDamp` has 41 % left after its `smoothTime`. The same number gives very different cameras. Distance behind a steady target: about `speed * damping / 4.6`.

```csharp
private void LateUpdate()                                              // side view
{
    float dt = Time.deltaTime;
    Vector2 player = _player.position;

    _peak = _side > 0f ? Mathf.Max(_peak, player.x) : Mathf.Min(_peak, player.x);
    if (Mathf.Abs(player.x - _peak) > _turnDistance) { _side = -_side; _peak = player.x; }

    if (_isGrounded || player.y < _groundY) _groundY = player.y;       // jumps do not lift the camera, falls lower it
    float down = player.y < _pos.y ? _sharpnessDown : _sharpnessUp;

    _pos.x = Mathf.Lerp(_pos.x, player.x + _side * _lookAhead, 1f - Mathf.Exp(-_sharpnessX * dt));
    _pos.y = Mathf.Lerp(_pos.y, _groundY, 1f - Mathf.Exp(-down * dt));
    _pos.x = Mathf.Clamp(_pos.x, player.x - _limit.x, player.x + _limit.x);   // the player never leaves the view
    _pos.y = Mathf.Clamp(_pos.y, player.y - _limit.y, player.y + _limit.y);
    transform.position = new Vector3(_pos.x, _pos.y, _depth);
}
```

- Teleport and respawn: set the camera at once, no travel through the level.
- Several players in one picture: weights fade when somebody dies or joins, zoom has a limit, and nobody can hold the others at the edge. If they do not fit, split the screen.

## Third person: keep the character in sight

- A shorter normal distance loses sight less often than any clever avoidance.
- Test with a sphere, not a ray, from the character to the camera. In front of a wall: in fast (0.05 to 0.1 s), back slowly (0.3 to 0.5 s) [start]. Going in and out with every post is worse than a post that covers the character for a moment.
- Rays to the sides let the camera swing around a corner before the wall hides the character. If the player turns the camera into the wall, obey and come closer.
- Closer than about 0.5 m [start]: fade the character, or it fills the screen.
- Distance, height and field of view follow the pitch from one curve: closer when low, further when high. Slow down before the pitch limit.
- While running, let yaw drift behind the velocity, not behind the stick. Never while the player aims or turns the view.
- Before a drop the camera looks down, in flight it shows the landing place.
- Character beside the center: shift the camera, do not turn it.
- Cinemachine: Third Person Follow has its own collision (Damping Into Collision, Damping From Collision, Ignore Tag). For other rigs the Deoccluder: Damping When Occluded (in), Damping (back), Minimum Occlusion Time against posts. Both see only colliders [engine].

## Cuts, transitions, cutscenes

- A cut changes what "up on the stick" means. Cut only where the character is safe or stands still.
- The new picture shows something known from the old one, and left stays left.
- **A fast, smooth flight can make people sicker than a cut.** Cut, or take 0.5 s and more with soft ends [start].
- End a cutscene with the view that the player needs next.
- Cinemachine: Default Blend for all, Custom Blends by camera name for exceptions, style Cut for teleports.

## Zoom and field of view

- Speed: 5 to 10 degrees more, in over 0.3 to 0.5 s, out as slowly [start]. A dash may be faster but needs the comfort switch, because quick changes of the field of view are a known trigger of sickness. Near ground detail does more for speed: [speed and space](movement.md#speed-and-space). Blur and values together: [speed and impact](../post-processing-recipes/speed-impact.md).
- Add the effect to the player's own field-of-view setting; do not replace it.
- Aiming: 0.15 to 0.25 s [start], turning speed falls with the zoom ([sensitivity](aim-selection.md#sensitivity-settings)). The rule "aiming" counts at the input, not when the zoom ends.
- Zoom so that a boss and the player fit, with a limit that keeps the player readable. No zoom on routine hits.

## Shake: when, how strong, which axes

**When**: great force only: explosion, heavy hit taken or given, steps of a giant. Not for pickups, coins, buttons or light shots. No study found isolates the effect of shake, and people who build a game get used to it and keep raising it: let somebody new watch. Fights against several enemies need less of it.

**How**
- One value from 0 to 1 for the whole camera. Events add to it (light 0.2, heavy 0.5) and it falls evenly to 0 in 0.5 to 1 s [start].
- **The movement uses the square of it**: 0.3, 0.6 and 0.9 give 9, 36 and 81 %. So a heavy hit differs clearly and the end is soft.
- **A ceiling per kind of event**: small ones cannot lift the value above 0.3 to 0.4 [start], or ten bullets look like a grenade.
- Smooth noise over time, another row of the noise per axis; `Mathf.PerlinNoise` gives about 0 to 1, so use `2 * n - 1`. 10 to 20 changes per second [start]. A new random number per frame shakes differently at every frame rate.

| Camera | Axes | At full strength [start] |
| --- | --- | --- |
| 3D | rotation only; moving the camera reads badly and pushes it into walls | 1 to 3 degrees yaw and pitch, 2 to 5 roll |
| 3D with crosshair | roll only; the center stays on the target | 2 to 4 degrees |
| 2D | offset and roll | 2 to 3 % of the screen height, 1 to 3 degrees |
| XR | none | |

- World events lose strength with distance; the hit on the player does not.
- Unscaled time during a [hit stop](hit-stop-time.md), or the camera freezes in a crooked pose. Off when the pause menu opens, back to 0 on scene change.
- The player's setting multiplies the result, 0 to 100 %, and at 0 nothing moves. Kick, bob and sway hang on the same or a neighboring setting: [comfort options](comfort-options.md).

## Cinemachine Impulse: rotation only, player setting, hit stop

Engine behavior, read in the source of 6.7 [engine].

- The impulse moves the **position** of the camera. For rotation only: Impulse Listener with Gain 0 and, under Reaction Settings, an own Noise Settings asset that has only rotation. The presets `6D Shake` and `6D Wobble` also move the camera; the `Handheld` presets only turn it, but slowly.
- Gain does not scale the reaction noise. A setting for players has to scale Gain **and** the Amplitude Gain of the Reaction Settings.
- Impulses add up by default. Signal Combination Mode Use Largest for fights with many events.
- During a hit stop set `CinemachineImpulseManager.Instance.IgnoreTimeScale`, and Ignore Time Scale on the Brain for the reaction noise. `CinemachineImpulseManager.Instance.Clear()` when the pause menu opens.

## Kick: one push with a direction

- Better than shake where the direction matters: against the shot, along the hit, down on a heavy [landing](jump.md). It returns on a spring (5 Hz, damping 0.6 to 0.7 [start]): [springs](easing.md#springs).
- First person: 0.3 to 2 degrees up per shot [start]. **Keep the kick of the picture apart from recoil**: the kick returns and never moves the aim; recoil moves the aim and belongs to the rules. The comfort setting changes only the kick.
- Rapid fire: a small kick per shot with a ceiling, no shake.

## First person, split screen, XR

- Head bob: small, with an off switch. It helps the feeling of walking; its effect on sickness is mixed [study, review, mostly VR].
- Split screen: every player has an own shake value or Impulse Channel. A hit on one never shakes the other view.
- XR: the head owns the camera. No shake, kick, roll, zoom or forced turning; narrower view while moving, turning in steps: [comfort options](comfort-options.md).

## A calm camera

Window, soft follow, slow zoom, no shake at all. For cozy, puzzle, management and card games this is the finished state. If a rare event needs weight, one slow push of 2 to 3 % zoom in and back is enough [start].

## Check

- Run back and forth, jump in place, fall from high: can you always see where you land?
- Turn the view during every automatic movement: does it stop at once?
- Ten explosions in two seconds, then the pause menu, then a hit during hit stop: is the camera straight afterwards?
- Shake at 0: is the hit still clear?
- Somebody who has never played, ten minutes, asked openly about feeling sick.

Sources: Nesky, 50 Camera Mistakes, GDC 2014, https://gdcvault.com/play/1020460/50-Camera; Keren, Scroll Back: The Theory and Practice of Cameras in Side-Scrollers, 2015, https://www.gamedeveloper.com/design/scroll-back-the-theory-and-practice-of-cameras-in-side-scrollers; Eiserloh, Juicing Your Cameras With Math, GDC 2016, http://www.mathforgameprogrammers.com/gdc2016/GDC2016_Eiserloh_Squirrel_JuicingYourCameras.pdf; Nijman, The Art of Screenshake, 2013, https://gamedeveloper.com/design/vlambeer-co-founder-shares-advice-on-building-better-action-games; God of War combat discussed by developers, https://blog.playstation.com/2022/10/04/game-developers-explain-what-makes-god-of-war-2018s-combat-tick/; Chmielarz, Making the gun come to life, https://www.theastronauts.com/2019/03/making-gun-come-to-life/; Dong, Yoshida, Stoffregen, 2011, https://doi.org/10.1037/a0024097 (abstract); Moullec et al., 2024, https://doi.org/10.1109/tvcg.2024.3436858 (abstract); Xbox Accessibility Guideline 117, https://docs.xbox.com/build/game-principles/accessibility/xag-deep-dives/xag-117-visual-distractions-motion; Swink, Game Feel, chapters 8, 9, 14 and 15; Cinemachine 6.7, https://docs.unity3d.com/Packages/com.unity.cinemachine@6.7/manual/index.html; Unity, https://docs.unity3d.com/6000.7/Documentation/Manual/rigidbody-interpolation.html.
