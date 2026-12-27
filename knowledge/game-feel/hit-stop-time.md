# Hit stop, freeze frame, slow motion and pause: when, how long, and one owner of Time.timeScale

Open when a hit, kill or parry should freeze the picture for a moment, when you want slow motion, or before any code sets `Time.timeScale`. The hit itself (wind-up, contact pose, reaction of the target) comes first: [combat](combat.md).

## Hit stop (freeze frame): when and how long

A hit stop holds the contact pose for a moment. It shows force; it does not repair a weak pose or a missing reaction.

| Event | Whole game stops [start] |
| --- | --- |
| rapid fire, damage over time, many small hits | none |
| light hit | none; 0.03 to 0.05 s where melee is the core of the game |
| heavy hit, critical hit, parry | 0.06 to 0.1 s |
| last enemy of a fight | 0.15 s, then 0.5 s at scale 0.3 |

- **No proven length exists.** Shipped games go from about 0.02 s per hit in a shooter, over 0.05 to 0.1 s in a platformer, to a ceiling near 0.5 s in a fighting series, where only the two fighters stop. A stop of the two figures may be longer than one of the whole game.
- Too long turns unpleasant: in one small test (16 players, only the dying enemy slowed) near 0.54 s [study].
- Scale it with damage, with a factor per attack and a cap. Weak edges and projectiles get less, a blocked hit less than the same hit unblocked.
- Seconds, not frames: 0.03 s are two frames at 60 fps and one at 30. A new `timeScale` acts from the next frame [engine], so the contact frame is still drawn normally.
- **Not** in rhythm games or against a real clock (use the local form below), not where aiming goes on during the hit. In VR very short and with vibration: a long stop of the hand lowers the feeling of control [study].
- Longer than about 0.1 s: keep a little motion (target moves on into the pain pose, attacker creeps, or scale 0.05 instead of 0), or it looks like a stutter.

**Several at once**: the strongest wins, never the sum: `end = max(end, now + length)`. One swing through five enemies is one stop. Leave at least 0.15 s of play between two stops [start]; in this gap only a stronger step gets through. Where other fighters can act during the stop, keep it short.

**Slow motion** is for moments that come a few times per session. It eases in and out ([values and look](../post-processing-recipes/gameplay-time.md)), a hit stop cuts.

**Player option**: one strength setting for stops and slow motion, down to off. Wishes for the strength of hit feedback differed by a factor of six [study]. The hit must read without them: [options](comfort-options.md).

## What keeps running while `Time.timeScale` is 0

| Part | Rule |
| --- | --- |
| input | read and buffered; a press during the stop counts after it. `Update` runs, `FixedUpdate` does not [engine]: read it in `Update` |
| rules | damage, death and score happen at contact, not after the stop |
| target | shakes on the spot, sideways on the ground, vertically in the air, fading to 0 over the stop; only the picture moves |
| flash, camera shake | unscaled time, or the target stays white for the whole stop. Cinemachine impulses follow `Time.time` unless `CinemachineImpulseManager.Instance.IgnoreTimeScale` is set [engine] |
| sparks | Particle Systems follow scaled time and stay on their first frame; `main.useUnscaledTime` for the contact burst [engine] |
| sound, vibration | sound is not slowed or stopped by `timeScale` [engine]; end vibration by unscaled time |
| physics | no steps, no collision messages [engine]. Knockback begins after the stop |
| interface | unscaled; Animators there need `AnimatorUpdateMode.UnscaledTime` [engine] |

At scale 0.3 the physics steps come only 15 times per real second (0.02 s step). Interpolate the bodies in view, or scale `Time.fixedDeltaTime` as well and let the same owner set it back [engine].

## `Time.timeScale`: one owner, never save, set and restore

A hit saves 1 and sets 0. The player opens the menu, which saves 0 and sets 0. The hit ends and sets 1: the game runs behind the menu. The menu closes and sets 0: the game is frozen for good.

- **One component writes `timeScale`** (and `fixedDeltaTime`). Others hand in a request: scale, and a length or "until I release it". Each frame it decides anew: pause menu open: 0; else the lowest scale of all living requests; else the base speed, which is a value too if the game has a speed option.
- **Unscaled clock for the end of a request**, standing still while the pause menu is open. `WaitForSeconds` never returns at scale 0 [engine].
- **The owner outlives the figures.** An enemy that dies during a stop started by its own coroutine takes the end with it.
- Scene change, restart and return to the title drop all requests; statics are reset for play without domain reload.
- `Time.timeScale == 0` is not "paused": keep an own pause flag, or a hit stop closes and opens things that listen for pause.

**Only the two figures** (needed in multiplayer, good with crowds): `Animator.speed` 0 on both. It does not stop their particles, sounds or physics [engine]: multiply own movement with the same factor and start the knockback afterwards. Here too the speed is computed (base speed times stop factor), not saved and restored.

**Multiplayer**: never `timeScale`. Freeze only the picture of the two figures, only on the screen of the player who hit; everybody else sees normal movement. Players of a VR tennis game found the stop of the other one uncomfortable, and seeing only their own kept the force of the hit [study]. The simulation runs on and the pose catches up: [multiplayer](multiplayer.md).

**Check**: open the menu during the stop; destroy the target during the stop; ten hits in one second; load a scene during slow motion; 30 and 120 fps. Afterwards the game runs at base speed.

Sources: Unity 6000.7 [Time.timeScale](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Time-timeScale.html), [Animator.speed](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Animator-speed.html), [transitions](https://docs.unity3d.com/6000.7/Documentation/Manual/class-Transition.html); Sakurai, Thinking About Hitstop, 2015 (fan translation), https://sourcegaming.info/2015/11/11/thoughts-on-hitstop-sakurais-famitsu-column-vol-490-1/; SmashWiki, Hitlag, https://www.ssbwiki.com/Hitlag; Berry, Thorson, Celeste player code, https://github.com/NoelFB/Celeste; Nijman, The Art of Screenshake, https://gamedeveloper.com/design/vlambeer-co-founder-shares-advice-on-building-better-action-games; Tomizawa, Ishikawa, Dynamic Hit Stop, 2024, https://www.scitepress.org/Papers/2024/124614/124614.pdf; abstracts: Ban, Ujitoko, Hit-Stop in VR, 2021, https://doi.org/10.1109/WHC49131.2021.9517129, Noguchi et al., 2024, https://doi.org/10.18974/tvrsj.29.4_239, Seki, Ishikawa, 2026, https://doi.org/10.1145/3772363.3798911; Pichlmair, Johansen, Designing Game Feel, 2020, https://arxiv.org/abs/2011.09201; Swink, Game Feel, chapters 2, 4, 9, 11, 15 and 16.
