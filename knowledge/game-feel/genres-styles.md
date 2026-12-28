# Genres and styles: read the project's own direction, then decide how much feedback fits

Open before you add feedback to a project you do not know, when a request says "make it feel better", or when genre or look decides how strong an effect may be.

## Read the direction from the project first

The project outranks every table below. Look for the interaction most like yours, then for its values:

| Look in | What it tells |
| --- | --- |
| design notes, readme, art bible, `CLAUDE.md`, `AGENTS.md`, open tasks | what was decided: mood, pace, "no shake" |
| tween calls and curves (`DOTween`, `PrimeTween`, `LeanTween`, `SmoothDamp`, `AnimationCurve`), USS `transition-duration`, Button transitions | usual length, curve, overshoot or none |
| `GenerateImpulse`, "shake", `timeScale`, `SetMotorSpeeds`, `Handheld.Vibrate` | which events get force, and how much |
| clips, pitch and volume per event, AudioMixer groups; particle prefabs (count, lifetime, colors); Volume Profiles | what is loud, how dense, how strong the camera look is |
| speed, gravity, attack times; frame rate of `.anim` files, where about 12 frames per second is often stepped on purpose | weight and pace |
| options menu | which comfort settings an effect must follow |
| history: `git log --oneline -i --grep=shake` | effects that were taken out again, and why |

- Note the range, not one value: "interface 0.12 to 0.2 s, ease out, no overshoot". Your new event goes into the range at its level: [feedback plan](feedback-plan.md).
- **Seen is not decided.** Text by the team or a wish of the user is a decision. Values in assets are only what is there; say "the project does" and not "the project wants". Decision beats habit, a new wish of the user beats both.
- **Nothing there** means calm on purpose only if notes, options or history say so. In an early project it means not made yet: build the basic response, not a style of your own.
- The project contradicts itself: follow the nearest comparable event and name the difference in one line. Do not harmonize the rest unasked.

## Keep the direction for the next session

Create no profile file and change no design notes unasked. Put these lines into your answer, each marked as decided or only seen; if the project has notes, offer the section for them:

```markdown
## Feel
Player should feel: calm, tidy, proud of the shop. Not: hectic.
Pace: interface 0.12 to 0.2 s, ease out, no overshoot.
Strongest event: new shop level (0.8 s, music ducks). Everything else is smaller.
Camera: only the player moves it. No shake. Limits: no flashes.
Copy from: CoinPickup.prefab, ShelfPlace.cs
```

## Genres: where effort counts first

The table says what to do well first and what to leave out. It is no reason to add an effect: the right column counts as much as the left one. Take the row of the moment, not of the shop page: a card fight in a horror game follows both. **[taste]** = judgement without a source; the other rows are common practice, with sources on the linked pages.

| Genre | Do this well first | Keep small or leave out |
| --- | --- | --- |
| platformer | forgiving input, landing, a camera that waits for the landing: [jump](jump.md) | shake, freeze, particles over edges; long frames: one of 150 ms cost jumps (31 people) [study] |
| action, hack and slash | pose of the target, then sound, then hit stop: [combat](combat.md) | effects of the swing itself; shake when several enemies must be watched |
| soulslike | wind-up of enemies that can be read, visible end of recovery: [telegraphs](combat.md) | own effects over the enemy. Heavy may be slow, but the press answers at once |
| fighting game | hit stop that grows with damage up to a cap; block and hit clearly different | particles over bodies, camera cuts, random variants that change how a move reads; online see [rollback](multiplayer.md#rollback-fighting-games-lockstep-with-prediction) |
| shooter | short delay between mouse and view (score fell in a straight line from 25 to 125 ms, 43 players) [study]; reaction of the target before kick and flash; muzzle and impact look different: [aim](aim-selection.md) | head bob, blur, everything that covers or moves the aim point; in third person also a camera pulled in by walls |
| racing | grip and slip through sound and vibration, detail near the ground for speed: [movement](movement.md) | constant shake; blur did not raise the feeling of speed in one game (68 people) [study] |
| roguelike **[taste]** | the pickup that changes the build; short death, instant restart | the sum: builds multiply effects, so every kind needs a cap |
| simulation, management, tycoon | interface and building sounds before all others; the moment of placing: [interface](interface.md) | shake, one popup per sale (merge them), effects per unit |
| strategy | selection and order answered at once; alarms ranked by threat, not by loudness: [sound](sound.md) | shake over the map, effects that hide units |
| puzzle | the piece follows the finger; the solved step; chains in small steps upward | all motion while the player thinks. Six minutes of a tile game with rich effects measured no better than plain ones (46 people, too few to exclude a gain) [study] |
| card game **[taste]** | preview before playing; results one after another: [cards](../game-feel-recipes/cards.md) | drawing and shuffling: short, faster on repeat, can be skipped |
| cozy **[taste]** | plants, animals and things that react softly; round slow curves; warm quiet sound: [environment](environment.md) | shake, flashes, hard error sounds, time pressure |
| horror **[taste]** | own steps and the room, silence before the one strong event | music that explains the feeling, hit stop, bright confirmations. Hide the threat, never the controls |
| mobile | pressed state on touch down; controls used in play 15 mm wide on phones: [input](input-response.md) | vibration for every action, long rewards, full-screen effects (heat) |

VR changes the rules, not only the strength: [comfort](comfort-options.md#vr-and-xr-comfort). So does a server that decides: [multiplayer](multiplayer.md).

## Presentation style: what the look promises **[taste]**

Look, motion and sound need the same degree of abstraction: a realistic picture makes players expect realistic behavior. If motion or sound cannot keep up, make the look simpler instead of adding effects.

| Style | Feedback speaks through | Avoid |
| --- | --- | --- |
| realistic | mass, delay of loose parts, material of dust and sound, light on the surroundings | squash, bright rings, numbers in the world, the same reaction twice |
| stylized, cartoon | clear poses, squash, few large shapes, color steps | fine realistic smoke, soft indecisive curves |
| pixel art | few held frames, whole pixels, color swap, short flash on the sprite | smooth scaling or turning of sprites, soft alpha, shake by parts of a pixel |
| arcade | short, strong, on success only; score that climbs | the same strength for a miss; effects that outlast the next event |
| cinematic | light, camera distance, slow curves, pauses | a wait before the player's input is answered; blur and bars in play |
| minimalist, restrained | the plain answer to each input: exact timing, one color, one clean sound, much rest | texture, debris, several channels for a small event, filling the silence. Missing effects are the style, not a gap |

How the look is built: [particle styles](../particle-authoring/art-styles.md); looks for [cinematic](../post-processing-recipes/style-cinematic.md), [cozy and cartoon](../post-processing-recipes/style-cozy-cartoon.md), [horror](../post-processing-recipes/style-horror.md), [retro](../post-processing-recipes/style-retro.md), [pixel, comic, palette](../post-processing-recipes/screen-styles.md); all [looks](../post-processing-recipes/INDEX.md).

## Check

Play your new event directly after its nearest neighbor in the project: same family? Is the strongest event of the game still the strongest? More: [check](check-feel.md).

Sources: Liu, Claypool et al., Lower is Better?, 2021, https://web.cs.wpi.edu/~claypool/papers/csgo-lag-21/paper.pdf; Tokey et al., frame time spikes in platformers, 2026, https://web.cs.wpi.edu/~claypool/papers/spikes-fdg-26/paper.pdf; Sharan et al., motion blur in a racing game, 2013, https://people.csail.mit.edu/lavanya/PDF/sharanetal13_MIG.pdf; Juul, Begy, Good Feedback for bad Players?, 2016, https://www.jesperjuul.net/text/juiciness.pdf; Swink, Game Feel, chapters 1, 9 and 16; Microsoft, Xbox Accessibility Guideline 107 (touch targets), https://docs.xbox.com/build/game-principles/accessibility/xag-deep-dives/xag-107-input.
