# Particles, flashes, trails, decals, light and overlays in play: which effect, how strong, how readable

Open when an effect answers something in the game, also when a C# or Editor script builds the whole effect. How the effect itself is made: [particle recipes](../particle-recipes/INDEX.md), [shader recipes](../shader-recipes/INDEX.md), [screen effects](../post-processing-recipes/INDEX.md), [moving lights](../lighting-recipes/moving-lights.md). Level and priority of the event: [feedback plan](feedback-plan.md). Unity 6.7.

## Which effect for which message

| The player should learn | First choice | Not |
| --- | --- | --- |
| this thing was hit | pose and short flash on the thing itself | flash of the whole screen |
| where, how hard, which material | burst at the contact point along the normal, own variant per surface | one gray puff for everything |
| how fast and in which direction | stretched head, soft tail, trail | more glow |
| where it is dangerous or useful, and from when | shape on the ground with the exact area and time of the rule | smoke, particles without an edge |
| I am hurt, and from where | edge of the screen, on the side of the attacker | tint over the whole picture |
| a state that lasts (burning, shielded, selected) | outline, rim or a small loop on the object | repeated bursts |
| it is gone | it leaves visibly: falls, breaks, dissolves | vanishing from one frame to the next |
| something happened here | decal, scorch, casing, rubble | smoke without end |

- **Movement first, picture last.** Speed, spread and timing decide more than the texture: drawn stars that burst out fast and fade sell a hit that looks nothing like reality.
- An effect that supports no impression in this table can be left out. If everything throws particles at every touch, none of them means anything.
- Graphics effects reliably made games look better in tests; players felt more competent only under certain conditions [study, abstract]. Use them for information about success, not as filling.

## Rank by importance: danger colors, brightness, size

- What draws the eye most is what matters most now. Brightness, saturation, size, duration and lead time rise with the damage, the length of the effect on the player, and whether the player can still react.
- **One color and one shape for danger, for nothing else**: no loot, no decoration, no own magic in it. Test it on every ground of the game; red on red rock is no warning.
- Decoration stays below: less contrast and saturation, no outline, no sudden start.
- Own effects, those of allies and those of enemies differ by more than color, for example by shape and direction.
- Muzzle and impact look different: the muzzle short and bright, the smoke of the impact denser and longer, so that the hit can be confirmed.

## Readable while it runs: size, hit area, clutter

- **The visible size is the size of the rule.** Radius, width and time of the effect equal the hit volume and its active time. An effect that is larger, or stays longer, than the damage teaches the wrong dodge. Read both from the same field.
- Something fast shows its direction in a still frame: bright sharp head, dim tail.
- **Nothing covers the next decision.** The hit effect sits beside or behind the target, its bright core is gone after 0.1 to 0.2 s [start], the rest is thin. Smoke rises or drifts away from the enemy.
- Clutter costs everybody: with many elements in the picture, people found targets in action game scenes worse, and experienced players did no better (58 people, still pictures) [study]. Shorter life, lower opacity and fewer bursts at once help more than smaller particles.
- Cap per kind of effect, and drop in this order: far decoration, near decoration, repeats of the same hit. Never the telegraph.
- **Far away** an effect that carries a message needs a minimum size on the screen; the others are switched off instead of being scaled.
- Pause at the worst moment of a fight and ask: where is the enemy, where is the next attack, where can I go?

## Hit flash on the object, full-screen flash, flash limit

- **Hit flash on the object**: the whole silhouette white or bright for 0.05 to 0.1 s [start], in seconds, on all renderers of the target. It comes back to the stored color, also if it is hit again or returned to the pool. Sprites: [sprite color](../shader-recipes/sprite-color.md); materials at run time: [runtime control](../shader-authoring/runtime-control.md).
- Rapid fire: keep a steady weak tint while the hits last, or flash at most three times per second.
- **Full screen flash**: only for major and exceptional events, seldom, and never while a telegraph runs. A brighter exposure that leaves shapes visible is better than white: [speed and impact](../post-processing-recipes/speed-impact.md).
- **Limit for everything together**: no more than about three flashes per second over about 20 % of the screen. A flash is a change of brightness of 10 % of white or more, with the darker state below 0.8. Saturated red counts sooner, so take saturation out of red first. This lowers a risk and is no medical guarantee. Explosions close together count as well. Settings: [comfort options](comfort-options.md).

## Trails, afterimages, speed lines

- A trail belongs to what is too fast to follow, and says "dangerous now": a sword has it only during the active time, a projectile always, a walking character never.
- Length: the way of the last 0.05 to 0.15 s [start]. Longer trails draw a picture of the past over the present.
- Dash or teleport: two to four afterimages, or a few small things left along the way. They end before the next move begins.
- Speed lines and blur stay at the border of the screen and follow the comfort setting.
- Building and clearing: [trails](../particle-techniques/trails-ribbons.md).

## Decals and other things that stay

- What stays tells where fights and mistakes happened. It is worth more than longer smoke, and it does not hide anything.
- Cap per kind, oldest first, faded out over 1 to 2 s, best outside the view [start].
- **Remains must not look alive or usable**: darker, less saturated, flat, without outline, and never in the danger color or the color of pickups.
- Placing and cost: [decals](../authoring/shaders-decals-materials.md), [cost](../vfx/decals-lines-trails.md). URP decals do not appear on transparent surfaces.

## Light and screen overlays

- A light for 0.05 to 0.15 s makes a muzzle flash or explosion part of the room. One or two at a time, the strongest win [start]; no shadows.
- Overlays (damage, frost, poison) stay at the border and leave the middle free. A state that lasts falls to about half its strength after two seconds, so that it does not tire: [comfort, visibility](../post-processing-authoring/accessibility.md).
- One Volume per effect, moved only by its weight: [clean end](../post-processing-authoring/effect-lifecycles.md). Two effects take the stronger one.
- Distortion, blur and dark edges while aiming can be switched off.

## Skins, themes and other cosmetic variants

- A variant may read better than the base, never worse: same main feature of the silhouette, same size, same timing, same danger color. Look at it on every ground.
- Lasting changes of shape are kept for real changes of state, so that nobody takes a skin for a power-up.
- Emotes and other free effects are not brighter than combat effects, even if somebody repeats them.

## An effect built entirely by C# or an Editor script

No artist looks at it later, so decide the same things before the first module: message, level, area, what it must not cover. Then:

- **The first frame is the strongest.** Particles start at full or nearly full size and opacity; no start delay, no rate over time for an impact, no fade in. Bright core first, smoke behind it.
- `ParticleSystem.Emit(emitParams, count)` spawns at once, and position and color are set per call, so **one pooled system serves all hits of one kind** [engine]. `Play()` starts the system again at time 0; called in every frame, a slow system never emits [engine].
- **`VisualEffect.SendEvent`** from `Update` or `LateUpdate` is handled in the same frame, after `LateUpdate` [engine]. Cache the id with `Shader.PropertyToID`. Sound, shake and light start from the same C# call; do not wait for an Output Event of the graph, for which the manual states no delay.
- During a hit stop particles stand still on their first frame, which fits the contact. Effects in menus need `main.useUnscaledTime` [engine].
- Everything that marks an area takes its radius from the field that the rule uses, not from a copy in the effect script.
- Size, count, colors and duration are serialized fields with units; the script gives the start values.
- Look at it at 0, 0.05, 0.2 and 0.5 s from the camera of the game, on a light and a dark ground, not only in the Scene view: [render check](../particle-authoring/render-check.md).
- Modules, axes and units: [from C#](../particle-authoring/runtime-generation.md), [axes and defaults](../particle-authoring/axes-units-defaults.md); saved assets: [Editor generation](../particle-authoring/editor-generation.md); pool: [playback and pooling](../particle-authoring/lifecycle.md).

```csharp
[SerializeField, Tooltip("One shared burst system, World space, emission rate 0.")] private ParticleSystem _sparks;
[SerializeField, Range(1, 40), Tooltip("Particles at full strength.")] private int _maxCount = 12;

// strength 0..1; called once by the owner of the hit, in the frame of contact
public void PlayHit(Vector3 point, Vector3 normal, float strength)
{
    _sparks.transform.SetPositionAndRotation(point, Quaternion.LookRotation(normal));   // Cone and Hemisphere emit along +Z
    _sparks.Emit(Mathf.Max(3, Mathf.RoundToInt(_maxCount * strength)));
}
```

## A calm version

Color change, small scale move and one soft particle or none; no white, no full screen, no decals. For menus, cozy and management games this is complete.

## Check

- Freeze the frame of the contact: is the object of the message the brightest thing in the picture?
- Gray picture: do danger, own effect and loot still differ?
- Ten hits in two seconds on a bright ground: can you see the next telegraph?

Sources: Riot Games, Clarity in League, https://www.leagueoflegends.com/en-us/news/dev/clarity-in-league/; Delmas, Caroux, Lemercier, Searching in clutter, 2022, https://doi.org/10.1016/j.apergo.2021.103628 (abstract); Hicks et al., Juicy Game Design, 2019, https://doi.org/10.1145/3311350.3347171 (abstract); Swink, Game Feel, chapters 1, 9, 12 and 19; Jonasson, Purho, Juice It or Lose It, 2012, https://www.gdcvault.com/play/1016487/juice-it-or-lose; Nijman, The Art of Screenshake, 2013, https://gamedeveloper.com/design/vlambeer-co-founder-shares-advice-on-building-better-action-games; Chmielarz, Making the gun come to life, https://www.theastronauts.com/2019/03/making-gun-come-to-life/; Williams, The Animator's Survival Kit (what a fast exit leaves behind); Xbox Accessibility Guideline 118, https://docs.xbox.com/build/game-principles/accessibility/xag-deep-dives/xag-118-photosensitivity; Unity, https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ParticleSystem.Emit.html, https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ParticleSystem.Play.html, https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.7/manual/ComponentAPI.html.
