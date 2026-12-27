# World that reacts: grass, wind, water, weather, footsteps, surfaces, props, ambience

Open when the surroundings move, react to the player or make a sound. The effects themselves: [ambient particles](../particle-recipes/ambient.md), [ground contact](../particle-recipes/ground-contact.md), [vegetation](../shader-recipes/vegetation.md), [water](../shader-recipes/water.md). Unity 6.7.

## Atmosphere or message: decide first

| | Atmosphere (wind, dust, birds, idle machines) | Message (danger, way, usable thing, something changed) |
| --- | --- | --- |
| may be missed | yes | no |
| motion | steady, slow, never starts suddenly | begins suddenly, then holds |
| contrast, sound | low, quiet bed | clear, own sound |
| level | ambient | by its importance: [feedback plan](feedback-plan.md) |

- **The start of a movement draws the eye, a movement that goes on does not** [study, laboratory]. So ambient motion runs steadily and overlaps; a tree that begins to shake is a message.
- Calm around the point that matters: less moving decoration beside a puzzle, a dialog, a telegraph or the goal, and in the first level until the goal is understood.
- A simulated state that the player cannot see or hear does not exist for the player. Give it a cue or do not build it.

## What reacts, and how strongly

- **Touched all the time** (grass, leaves, puddles, curtains): small, soft, always. **Hit or shot**: clear answer in the material, also where it changes nothing in the rules. **Loose props**: they move and come to rest within 1 to 2 s [start].
- **Same thing, same rule.** If one crate breaks, all crates of this look break. What never reacts looks different or answers "solid": dull sound, a little dust. Otherwise players keep testing it.
- Usable things have a sign of their own (shape, outline, light, sound) that no decoration carries.
- Decoration changes no rules: it stops no shot, blocks no way and alarms no enemy, unless the design says so and shows it.
- Full reaction near the player, up to about 10 to 15 m [start]; further away only the shared wind.
- The look sets the expectation: the more realistic the picture, the more things have to react like real ones. If they cannot, a more stylized look is the cheaper answer.

## One wind for all: `WindZone`, shaders, particles, cloth, sound

- **One component owns direction, strength and gust.** Grass, trees, smoke, cloth, rain and sound read it. Each with its own random wind looks like separate toys.
- Gusts run across the field as a wave and swell over 1 to 3 s [start]; between them it is nearly still.
- **`WindZone` reaches** trees of the Terrain and Particle Systems with the External Forces module, not the grass of the Terrain (own values in the Terrain Settings) [engine]. With Turbulence at 0 the trees stand still, whatever Main says [engine]. Shaders of your own need global values. VFX Graph 17.7 has no input for it: pass the wind as an exposed property. `Cloth` takes `externalAcceleration` [engine].
- The wind can carry a message, for example the way to the goal in an open world instead of an arrow. Then its direction is used for nothing else.

```csharp
private static readonly int WindDirId = Shader.PropertyToID("_WindDir");
private static readonly int WindAmountId = Shader.PropertyToID("_WindAmount");

private void Update()
{
    float gust = Mathf.PerlinNoise(Time.time * _gustsPerSecond, 0.5f);
    float strength = _calm + _gustStrength * gust * gust;                  // long quiet, short strong
    Shader.SetGlobalVector(WindDirId, transform.forward);
    Shader.SetGlobalFloat(WindAmountId, strength);                         // not in the Properties of the shader, or the material wins
    _zone.windMain = strength * _zoneScale;
    _windLoop.volume = Mathf.Lerp(_quietVolume, _gustVolume, gust * gust);
}
```

## Grass, plants and water around the player

- Grass bends away within 0.5 to 1 m [start], more at a sprint, dash or landing, and **swings back in a damped wave** instead of snapping upright: about 2 Hz, damping 0.3 [start], see [springs](easing.md#springs). Shader with several actors: [interaction fields](../shader-techniques/interaction-fields.md).
- One rustle per distance walked, not per plant. Standing still: silence.
- If grass hides characters, its movement is information. Then it moves for enemies and players by the same rule.
- Water: splash at entry by falling speed, rings and a wake only while moving, drops and wet steps for a few seconds after leaving. Boats and floating things use the same waves as the shader. Entry: [recipe](../game-feel-recipes/surfaces-appear.md#water-splash-something-falls-into-water).

## Footsteps as a system

- **One trigger.** Either the phase of the walk, advanced by distance ([gait by distance](animation-motion.md#feet-that-do-not-slide-gait-by-distance)), or Animation Events. Never a timer, never two of them.
- With a blend tree, walk and run clip can both send their event. Take an `AnimationEvent` parameter and ignore it below `animatorClipInfo.weight` 0.5.
- **One surface table** for steps, landings, hits and dropped things: sound, dust, decal, strength per material. A step on wood that sounds like wood and a shot into the same wood that sounds like stone break the place.

```csharp
private SurfaceData SurfaceOf(Collider ground)
{
    PhysicsMaterial material = ground.sharedMaterial;                      // .material makes a copy for this collider
    return material != null && _surfaces.TryGetValue(material, out SurfaceData data) ? data : _defaultSurface;
}
```

- Terrain has one collider for all layers: ask for the strongest layer at the place. `TerrainData.GetAlphamaps` returns a new array at each call, so read the map once at load, or ask again only after a metre of way.
- Sneaking, walking, running and landing differ in volume, sharpness and rate, not only in volume. Shuffled variants: [sound](sound.md#variation-audio-random-container).
- Own steps stay in the background; steps of others are information and get the higher priority in games where hearing them matters.
- Dust only on loose ground, or for run and landing. A walk on stone needs no particles.
- Values from start to end: [recipe](../game-feel-recipes/surfaces-appear.md#footsteps-walk-run-sneak).

## Weather: rain as the example

- **One value from 0 to 1** drives everything: drops, splashes, wet ground, rings on puddles, light and fog, sound, wind. Drops on dry ground, or rain sound without drops, are the usual fault.
- Order [start]: wind and darker light 5 to 10 s ahead, first single drops with sound, full rain, ground wet within 10 to 30 s, dry only minutes later.
- **Sound carries most of it**: a steady bed, on top the material nearby (leaves, tin roof, tent), muffled indoors. No drops under a roof.
- Steps, skids and dust change to the wet surface at the same moment.
- Enemies and telegraphs stay visible in the strongest rain: fewer drops near the camera, no bright white streaks.
- Lightning: one flash and a weaker second one, thunder later by 1 s per 340 m; the [flash limit](comfort-options.md) holds for the sky too.
- If weather changes rules (slippery, quieter steps), show it on the character or the ground. If it does not, do not let it look so.
- Parts: [rain](../particle-recipes/rain.md), [snow and storms](../particle-recipes/snow-weather.md), [light of bad weather](../lighting-recipes/weather.md), [drops on the lens](../post-processing-recipes/environment-lens-weather.md) (only where a camera belongs to the look).

## Ambience quiet enough for cues

- Steps, touch and danger are clearly above the bed. Restraint works: one dark game leaves the music out and lets the steps of the character carry the scene [taste].
- Bed: a long steady loop per area, faded over 1 to 3 s at the border [start]. On top single sounds with random pauses. A recognizable bird that sings every 20 s is noticed as a loop.
- Only things that work make a sound. A common cap that is too low cuts loops that matter: [cap and priority](sound.md#many-sounds-at-once-cap-merge-priority).
- In large worlds one emitter that follows the camera and picks particles and sounds by region replaces hundreds of placed ones.

## Props and what stays

- What the player broke or moved stays while the area is loaded. It shows that the world noticed. Cap it, let far pieces go first, and put bodies at rest to sleep.
- Save it only if the player would miss it. Say by design which things return, and let all of a kind return.
- Weight of things that are pushed, carried or thrown: [props](movement.md#props-that-physics-moves-push-carry-throw).

## Check

- Stand still for ten seconds: what does the eye go to? It should be the goal, not a branch.
- Picture off, then sound off: do you still know where you walk and what the weather is?
- Walk, run and land on every surface, across borders, on Terrain and on objects without a material.
- Turn weather on and off in the middle of a fight, indoors, and in the pause menu.

Sources: Vainio, How stunning visual effects bring Ghost of Tsushima to life, https://blog.playstation.com/2021/01/12/how-stunning-visual-effects-bring-ghost-of-tsushima-to-life/; Abrams, Christ, 2003, https://doi.org/10.1111/1467-9280.01458 (abstract); Nijman, The Art of Screenshake, 2013, https://gamedeveloper.com/design/vlambeer-co-founder-shares-advice-on-building-better-action-games; Wube, Friday Facts 341 and 396, https://factorio.com/blog/post/fff-341, https://factorio.com/blog/post/fff-396; interview with Andersen on Limbo, https://audiokinetic.com/en/blog/interview-with-martin-stig-andersen-composer-and-sound-designer-on-playdeads-limbo (excerpts); Sylvester, The Simulation Dream, https://tynansylvester.com/2013/06/the-simulation-dream/; Norman, The Design of Everyday Things, chapter 1; Swink, Game Feel, chapters 10 and 17; Unity, https://docs.unity3d.com/6000.7/Documentation/Manual/class-WindZone.html, https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Collider-material.html, https://docs.unity3d.com/6000.7/Documentation/ScriptReference/TerrainData.GetAlphamaps.html.
