# Hit stop, freeze frame, slow motion and pause: when, how long, and one owner of Time.timeScale

Open when a hit, kill or parry should freeze the picture for a moment, when you want slow motion, or before any code sets `Time.timeScale`. The hit itself (wind-up, contact pose, reaction of the target) comes first: [combat](combat.md).

## Hit stop (freeze frame): when and how long

A hit stop holds the contact pose for a moment. It shows force; it does not repair a weak pose or a missing reaction. A calm game does without it.

| Event | Whole game stops [start] |
| --- | --- |
| rapid fire, damage over time, many small hits, kills in a swarm | none |
| light hit | none; 0.03 to 0.05 s where melee is the core of the game |
| heavy hit given or taken, critical hit, parry, kill | 0.06 to 0.1 s |
| start of a dash, strong form in a fast game | 0.05 s (Celeste) |
| last enemy of a fight | 0.1 to 0.15 s; in the strong form then 0.5 s at scale 0.3 |
| boss death | 0.15 to 0.2 s, then 0.5 to 1 s at scale 0.3 |

- **No proven length exists.** A stop of only the two figures may be longer than one of the whole game. Too long turns unpleasant: in one small test (16 players, sword) from about 0.54 s on, and there only the defeated enemy was slowed, not the game [study].
- Scale it with damage, with a factor per attack and a cap. Weak edges and projectiles get less, a blocked hit less than the same hit unblocked.
- Seconds, not frames: 0.03 s are two frames at 60 fps and one at 30. A new `timeScale` acts from the next frame [engine], so the contact frame is still drawn normally.
- **Not the whole game** in rhythm games, against a real clock, or with several players on one screen: use the local form below. None at all where aiming goes on during the hit: a stop is added delay. In VR very short and with vibration: a long stop of the hand lowers the feeling of control [study, abstract].
- Longer than about 0.1 s: keep a little motion on unscaled time (target moves on into the pain pose, attacker creeps), or it looks like a stutter.

**Several at once**: the longest running stop wins, never the sum: `end = max(end, now + length)`. One swing through five enemies is one stop. After each stop leave 0.15 s of play [start], in which only a longer stop than the last one gets through; without this gap fast hits make the game stutter.

**Slow motion** is for rare moments the player earned (last enemy, boss death, perfect dodge), not for routine hits: 0.2 to 0.5 s at scale 0.3 to 0.4, for a boss up to 1 s [start]. It eases in and out ([values and look](../post-processing-recipes/gameplay-time.md)), a hit stop cuts.

**Player option**: one value from 0 to 1. It multiplies the length of every stop, 0 is off, and it weakens decorative slow motion the same way (`Mathf.Lerp(1f, scale, option)`). Slow motion that is a rule (a bullet time ability) ignores it. Wishes for the strength of hit feedback differed by a factor of six [study, abstract]. The hit must read without any stop: [options](comfort-options.md).

## What keeps running while `Time.timeScale` is 0

| Part | Rule |
| --- | --- |
| input | read in `Update` and buffered, so a press during the stop counts after it; `FixedUpdate` does not run [engine] |
| rules | damage, death and score happen at contact, not after the stop |
| target | shakes on the spot, sideways on the ground, vertically in the air, fading to 0 over the stop, on unscaled time; only the picture moves |
| flash, camera shake | unscaled time, or the target stays white for the whole stop. Cinemachine Impulse needs a switch for it: [camera](camera.md) |
| sparks | Particle Systems stand still on their first frame [engine], which fits a short stop. With `main.useUnscaledTime` a burst opens during the stop, but also runs on behind the pause menu |
| sound, vibration | sound is not slowed or stopped by `timeScale` [engine]; end vibration by unscaled time |
| physics | no steps, no collision messages [engine]. Knockback begins after the stop |
| interface | unscaled; Animators there need `AnimatorUpdateMode.UnscaledTime` [engine] |

At scale 0.3 the physics steps come only 15 times per real second (0.02 s step). Interpolate the bodies in view. Or scale `Time.fixedDeltaTime` as well, which costs more steps per game second, and let the same owner set it back [engine].

## `Time.timeScale`: one owner, never save, set and restore

Two scripts that save and restore break each other: a hit saves 1 and sets 0, the menu opens, saves 0 and sets 0. The hit ends and sets 1: the game runs behind the menu. The menu closes and sets 0: the game is frozen for good. Code: [one owner of the time scale](../coding/shake-hitstop.md#hit-stop-slow-motion-and-pause-one-owner-of-timetimescale).

- **One component writes `timeScale`** (and `fixedDeltaTime`). Others hand in a request: scale, and a length or "until I release it". Each frame it decides anew: pause menu open: 0; else the lowest scale of all living requests; else the base speed, which is a value too if the game has a speed option.
- **Unscaled clock for the end of a request**, standing still while the pause menu is open, or slow motion is over when the menu closes. `WaitForSeconds` never returns at scale 0 [engine].
- **The owner outlives the figures.** An enemy that dies or goes to the pool during a stop started by its own coroutine takes the end with it.
- Scene change, restart and return to the title drop all requests; statics are reset for play without domain reload.
- `Time.timeScale == 0` is not "paused": keep an own pause flag, or a hit stop closes and opens things that listen for pause.

## Hit stop without `Time.timeScale`: only the two figures, multiplayer

- **Only the two figures** (multiplayer, several players on one screen, crowds): `Animator.speed` 0 on both. It does not stop their particles, sounds or physics [engine]: multiply own movement with the same factor and start the knockback afterwards. Here too the speed is computed (base speed times stop factor), not saved and restored. Where other fighters can act during the stop, keep it short.
- **Over the network never `timeScale`.** Freeze only the picture of the two figures, only on the screen of the player who hit; the simulation runs on and the pose catches up: [multiplayer](multiplayer.md). In a VR tennis game for two, seeing the stop of the other player was uncomfortable; seeing only the own one kept the force of the hit [study, abstract].

**Check**: open the menu during the stop; destroy the target during the stop; ten hits in one second; load a scene during slow motion; option at 0; 30 and 144 fps. Afterwards the game runs at base speed.

Sources: Unity 6000.7 [Time.timeScale](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Time-timeScale.html), [Animator.speed](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Animator-speed.html); Tomizawa, Ishikawa, Dynamic Hit Stop, 2024, https://www.scitepress.org/Papers/2024/124614/124614.pdf; abstracts: Ban, Ujitoko, Hit-Stop in VR, 2021, https://doi.org/10.1109/WHC49131.2021.9517129, Noguchi et al., 2024, https://doi.org/10.18974/tvrsj.29.4_239, Seki, Ishikawa, 2026, https://doi.org/10.1145/3772363.3798911; Sakurai, Thinking About Hitstop, 2015 (fan translation), https://sourcegaming.info/2015/11/11/thoughts-on-hitstop-sakurais-famitsu-column-vol-490-1/.
