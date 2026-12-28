# Budget and scale particle effects

Unity 6.7. Derived estimates, not measured platform budgets:

- Continuous steady state: `alive ≈ ratePerSecond * meanLifetime`. Startup, varying rates/lifetimes and caps change it.
- Conservative burst peak: sum counts from all bursts whose particles can still overlap, using maximum lifetimes/delays and repeated cycles. Add sub-emitter descendants and concurrently active effect instances.
- Example: 20/s × 1.5 s ≈ 30 live; three 12-particle bursts 0.1 s apart with 0.6 s lifetime can overlap at 36. A 36-parent death burst of 8 children can add 288, not just 8.
- Trail geometry grows with travelled distance / Minimum Vertex Distance, trail lifetime and emitting particles. Mesh vertex/triangle count multiplies alive particles; transparent pixel cost depends on projected area × overlapping layers × shader work.

Do not impose a universal particle limit. A few full-screen smoke cards may cost more than thousands of tiny sparks. Measure [GPU load](../rendering-engine/gpu-load.md), [module cost](../vfx/particle-system-cost.md), [particle jobs](../vfx/particle-system-jobs-vfx-settings.md) and [capture procedure](../measurement/capture-procedure.md); do not duplicate their policy in recipes.

## How many systems and particles finished effects have: count, duration, Max Particles

Count over about 2,000 stylized game effects made by artists, one-shots and loops; a starting point, not a limit: 3 systems, 5 to 9 in the large ones; 25 particles alive, 80 to 110 in the richest tenth; one-shots last 0.4 to 0.5 s, the longest tenth over 1.2 s. The picture comes from single particles whose size and color curves do the work: one flash (0.1 to 0.2 s), one growing ring or star mesh (0.3 to 0.4 s), 5 to 30 stretched sparks that brake (Limit Velocity), a few puffs that live longest. Nine of ten systems use Size and Color over Lifetime and no sorting.

| Effect | Length | Particles |
| --- | --- | --- |
| muzzle flash | 0.05 to 0.35 s | burst of about 6 |
| hit | 0.2 to 0.3 s | 3 systems |
| explosion, small | 0.3 to 0.6 s | 3 to 5 systems |
| fire, loop | life 0.45 to 0.8 s | 8 to 27 per s |
| fog, loop | life 6 to 8 s | few per s |
| portal rim, loop | life 0.65 to 0.8 s | about 6 per s and layer |

**Max Particles** is left at 1000 in most ready-made effects. Set it to the number that can be alive: it is the only thing that stops a mistake in the rate.

## Quality tiers: what to reduce first

| Tier | Preserve / reduce first |
| --- | --- |
| Minimal | Correct contact position, timing, color/shape identity; one flash/mesh/sprite, no lights/distortion |
| Low | Core + a few sparks/puffs, unlit shader, ground-plane or placed splashes, no per-particle lights |
| Medium | Main layers, moderate noise, sparse debris/trails, modest textures |
| High | Rich flipbooks, selected collision/detail layers, supported lighting and distortion |
| Cinematic | Close-up assets and intentional camera effects with explicit GPU/memory budget; still preserve gameplay visibility |

Switch layers/material complexity and distant mesh LODs, not only count. Use distance/screen-size thresholds with hysteresis; fade detail rather than pop. Suppress offscreen new spawns where appropriate, but do not freeze one-shots needed for pool completion. Quality changes must not change hitboxes, event timing or reward count.

Mobile/XR: bound screen coverage, texture bandwidth, shader samples, lights and trail vertices; verify thermal and stereo behavior. UI: Canvas rebuild, mesh baking and mask overhead also count. Pool to measured peak; quality and pooling solve different costs. VFX Graph reserves capacity memory even for dead slots; test capacity/bounds per tier. [Replay](lifecycle.md).

Sources: [Main](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysMainModule.html), [Trails](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysTrailsModule.html), [VFX 17.7](https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.7/manual/index.html).
