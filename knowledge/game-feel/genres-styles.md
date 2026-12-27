# Genres and styles: read the project's own direction, then decide how much feedback fits

Open before you add feedback to a project you do not know, when a request says "make it feel better", or when genre or look decides how strong an effect may be.

## Read the direction from the project first

The project outranks every table below. Look for the interaction most like yours, then for its values:

| Look in | What it tells |
| --- | --- |
| design notes, readme, art bible, `CLAUDE.md`, `AGENTS.md`, open tasks | what was decided: mood, pace, "no shake" |
| tween calls and curves (`DOTween`, `PrimeTween`, `LeanTween`, `SmoothDamp`, `AnimationCurve`), USS `transition-duration`, Button transitions | usual length, curve, overshoot or none |
| `GenerateImpulse`, "shake", `timeScale`, `SetMotorSpeeds`, `Handheld.Vibrate` | which events get force, and how much |
| AudioMixer groups and snapshots, clips per event, pitch and volume range | what is loud, what is ducked, how much variety |
| Volume Profiles (Bloom, Vignette, Motion Blur, Color Adjustments) | contrast, glow, how strong the camera look is |
| clip lengths and frame rate of `.anim` files, transition lengths in the Animator | pace; around 12 frames per second is often stepped on purpose |
| particle prefabs: burst count, lifetime, size, color | density and palette |
| speed, gravity, jump height, attack times | weight and pace |
| options menu | which comfort settings an effect must follow |
| history: `git log --oneline -i --grep=shake` | effects that were taken out again, and why |

- Prefabs, clips and profiles can be searched as text if Asset Serialization is Force Text, which is the usual setting.
- Note the range, not one value: "interface 0.12 to 0.2 s, ease out, no overshoot". Your new event goes into the range at its level: [feedback plan](feedback-plan.md).
- **Seen is not decided.** Text by the team or a wish of the user is a decision. Values in assets are only what is there; say "the project does" and not "the project wants". Decision beats habit, a new wish of the user beats both.
- **Nothing there** means calm on purpose only if notes, options or history say so. In an early project it means not made yet: build the basic response, not a style of your own.
- The project contradicts itself: follow the nearest comparable event and name the difference in one line. Do not harmonize the rest unasked.

## Keep the direction for the next session

Do not create a profile file and do not change design notes unasked. If the project has notes, offer a short section for them and write it only after a yes; if it has none, put the same lines into your answer.

```markdown
## Feel
Player should feel: calm, tidy, proud of the shop. Not: hectic.
Pace: interface 0.12 to 0.2 s, ease out, no overshoot.
Strongest event: new shop level (0.8 s, music ducks). Everything else is smaller.
Camera: only the player moves it. No shake.
Sound: wood, paper, small bells; nothing low and loud.
Limits: no flashes; motion follows "Reduced motion".
Copy from: CoinPickup.prefab, ShelfPlace.cs
```

Mark each line as decided or only seen.

## How to use the genre tables

They say where to spend effort first. Take the row of the moment, not of the shop page: a card fight in a horror game follows both. **[taste]** behind the genre: the row is judgement, no source was found. Other rows rest on the sources below and on common practice.

### Genres of movement and fighting

| Genre | Players judge first | Strengthen | Keep small or leave out | Most important page |
| --- | --- | --- | --- | --- |
| platformer | button to jump, stopping, where they land | forgiving input, landing, camera that waits for the landing | shake, freeze, particles over edges; stutter: one frame of 150 ms cost jumps (31 people) [study] | [jump](jump.md) |
| action, hack and slash | does the hit land | pose of the target, hit stop, sound with low body and sharp end | effects of the swing itself; shake when several enemies must be watched | [combat](combat.md) |
| soulslike | can I read the attack, was the death fair | wind-up of enemies: about 0.34 s from signal to hit at least [start, seen in one game]; end of recovery | own effects over the enemy. Heavy may be slow, but the press answers at once | [combat](combat.md) |
| fighting game | exact input, hit or block | hit stop that grows with damage, with a cap; block and hit clearly different | particles over bodies, camera cuts, random variants that change how a move reads; online see rollback | [combat](combat.md), [rollback](multiplayer.md#rollback-fighting-games-lockstep-with-prediction) |
| first-person shooter | delay between mouse and view: loss from 25 ms up [study] | reaction of the target, then hands, kick, flash as separate layers; muzzle and impact look different | head bob, blur, anything that covers or moves the aim point | [aim](aim-selection.md) |
| third-person shooter | camera and crosshair past the own body | target reaction, shoulder view, shot path that agrees with the crosshair | shake while aiming, camera pulled in by walls | [camera](camera.md) |
| racing | steering answer, grip or slip | slip through sound and vibration, detail near the ground for speed | constant shake; blur: it did not raise the feeling of speed in one game [study] | [movement](movement.md) |
| roguelike **[taste]** | can I still read a full screen, how fast is the next try | the pickup that changes the build; short death, instant restart | the sum: every effect gets a cap, because builds multiply them | [feedback plan](feedback-plan.md) |

### Genres of building, planning and thinking

| Genre | Players judge first | Strengthen | Keep small or leave out | Most important page |
| --- | --- | --- | --- | --- |
| simulation, management, tycoon | what caused what, state at a glance | interface and building sounds before all others; the moment of placing; ambience that changes with the zoom | shake, one popup per sale (merge them), effects per unit | [interface](interface.md) |
| strategy | selection and order answered at once | sound and mark by threat, not by loudness; limits per sound | shake over the map, effects that hide units; battles can be sped up or skipped | [sound](sound.md) |
| puzzle | piece follows the finger, rule is visible | the solved step, chains in small steps upward | all motion while the player thinks. Six minutes of a tile game with rich effects measured no better than plain (46 people, too few to exclude a gain) [study] | [interface](interface.md) |
| card game, deck builder **[taste]** | what will this card do, what did it do | preview before playing; results one after another, readable | drawing and shuffling: short, faster on repeat, can be skipped | [cards](../game-feel-recipes/cards.md) |
| cozy **[taste]** | is the world kind and answers softly | plants, animals and things that react; round slow curves; warm quiet sound | shake, flashes, hard error sounds, time pressure | [environment](environment.md) |
| survival **[taste]** | how am I, how long will it last | needs and tool wear in clear steps before they are critical | the gathering hit, done a thousand times; permanent pulsing of warnings | [environment](environment.md) |

### Mood, device and other players

| Case | Players judge first | Strengthen | Keep small or leave out | Most important page |
| --- | --- | --- | --- | --- |
| horror **[taste]** | uncertainty | own steps and the room, silence before the one strong event | music that explains the feeling, hit stop, bright confirmations. Hide the threat, never the controls: only the intended difficulty may be unclear | [sound](sound.md) |
| mobile | touch answered under the finger | pressed state on touch down, light tick; targets of 15 mm on phones | vibration for every action, long rewards, full-screen effects (heat) | [input](input-response.md) |
| multiplayer | own press now, truth about the result | who did what to whom; the dangerous enemy is the loudest | cues that tell the opponent something secret; stops that hold others | [multiplayer](multiplayer.md) |
| VR, XR | the view obeys only the head | contact by hand: sight, sound and a short vibration together | shake, kick, forced turning, flashes | [comfort](comfort-options.md) |

## Presentation style: what the look promises

**Look, motion, sound and rules need the same degree of abstraction.** A realistic picture makes players expect realistic behavior, so almost real looks worse than stylized; a simple look leaves room to surprise. If motion or sound cannot keep up, make the look simpler instead of adding effects. Sound that does not fit lowered the atmosphere but not the enjoyment (109 people) [study]. The table is **[taste]** except where linked pages say more.

| Style | Feedback speaks through | Avoid |
| --- | --- | --- |
| realistic | mass, delay of loose parts, material of dust and sound, light on the surroundings | squash, bright rings, numbers in the world, the same reaction twice |
| stylized, cartoon | clear poses, squash, few large shapes, color steps | fine realistic smoke, soft indecisive curves |
| pixel art | few held frames, whole pixels, color swap, flash of one or two frames | smooth scaling or turning of sprites, soft alpha, shake by parts of a pixel |
| minimalist | one element at a time: exact timing, one color, one clean sound | texture, debris, several channels for a small event |
| arcade | short, strong, stacked, on success only; score that climbs | the same strength for a miss; effects that outlast the next event |
| cinematic | light, camera distance, slow curves, pauses | a wait before the player's input is answered; blur and bars in play |
| restrained | the plain answer to each input, one sound, much rest | filling the silence. Missing effects are the style, not a gap |

Big things move slowly for their size and with followers (dust, deep sound); dust and shake do not repair a giant that moves as fast as a small creature.

How the look is built: [particle styles](../particle-authoring/art-styles.md); looks for [cinematic](../post-processing-recipes/style-cinematic.md), [cozy and cartoon](../post-processing-recipes/style-cozy-cartoon.md), [horror](../post-processing-recipes/style-horror.md), [retro](../post-processing-recipes/style-retro.md), [pixel, comic, palette](../post-processing-recipes/screen-styles.md); all [looks](../post-processing-recipes/INDEX.md).

## Check

Play your new event directly after its nearest neighbor in the project: same family? Then ask for the strongest event of the game: is it still the strongest? More: [check](check-feel.md).

Sources: Swink, Game Feel, chapters 1, 8, 9, 10, 16 and 17; Norman, The Design of Everyday Things, chapter 6; Keren, Scroll Back, 2015, https://www.gamedeveloper.com/design/scroll-back-the-theory-and-practice-of-cameras-in-side-scrollers; Nesky, 50 Camera Mistakes, GDC 2014, https://gdcvault.com/play/1020460/50-Camera; PlayStation Blog, developers on God of War combat, 2022, https://blog.playstation.com/2022/10/04/game-developers-explain-what-makes-god-of-war-2018s-combat-tick/; Lawlor, Neumann, Overwatch: The Elusive Goal, Play by Sound, GDC 2016 (abstract), https://gdcvault.com/play/1023010/Overwatch-The-Elusive-Goal-Play; Factorio, Friday Facts 341 and 396, https://factorio.com/blog/post/fff-396; Sakurai, Thoughts on Hitstop, 2015, https://sourcegaming.info/2015/11/11/thoughts-on-hitstop-sakurais-famitsu-column-vol-490-1/; Anatomy of an Enemy Attack in Dark Souls 3, https://www.gamedeveloper.com/game-platforms/anatomy-of-an-enemy-attack-in-dark-souls-3; Mattson, ranged combat in The Last of Us Part II, GDC 2024, https://media.gdcvault.com/gdc2024/Slides/GDC+slide+presentations/Mattson_Derek_ASecondShot_Notes.pdf; Chmielarz, Making the Gun Come to Life, 2019, https://www.theastronauts.com/2019/03/making-gun-come-to-life/; Andersen on the sound of Limbo, https://gamedeveloper.com/audio/-i-limbo-i-sound-design-ambiguity-is-the-key-to-atmosphere (excerpts); 343 Industries, Season 1 Outcomes, https://www.halowaypoint.com/news/season-1-outcomes-report; Lin, Duan, Wen, Cai, 2022, https://arxiv.org/abs/2208.06155; Liu, Claypool et al., 2021, https://web.cs.wpi.edu/~claypool/papers/csgo-lag-21/paper.pdf; Tokey et al., 2026, https://web.cs.wpi.edu/~claypool/papers/spikes-fdg-26/paper.pdf; Sharan et al., 2013, https://people.csail.mit.edu/lavanya/PDF/sharanetal13_MIG.pdf; Juul, Begy, 2016, https://www.jesperjuul.net/text/juiciness.pdf; Ribeiro et al., 2020, https://doi.org/10.1145/3410404.3414245 (abstract); Microsoft, Xbox Accessibility Guideline 107, https://docs.xbox.com/build/game-principles/accessibility/xag-deep-dives/xag-107-input; Meta, haptics, https://developers.meta.com/horizon/design/haptics-best-practices/.
