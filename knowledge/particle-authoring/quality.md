# Budget and scale particle effects

Unity 6.7. Derived estimates, not measured platform budgets:

- Continuous steady state: `alive ≈ ratePerSecond * meanLifetime`. Startup, varying rates/lifetimes and caps change it.
- Conservative burst peak: sum counts from all bursts whose particles can still overlap, using maximum lifetimes/delays and repeated cycles. Add sub-emitter descendants and concurrently active effect instances.
- Example: 20/s × 1.5 s ≈ 30 live; three 12-particle bursts 0.1 s apart with 0.6 s lifetime can overlap at 36. A 36-parent death burst of 8 children can add 288, not just 8.
- Trail geometry grows with travelled distance / Minimum Vertex Distance, trail lifetime and emitting particles. Mesh vertex/triangle count multiplies alive particles; transparent pixel cost depends on projected area × overlapping layers × shader work.

Do not impose a universal particle limit. A few full-screen smoke cards may cost more than thousands of tiny sparks. Measure [GPU load](../rendering-engine/gpu-load.md), [module cost](../vfx/particle-system-cost.md), [particle jobs](../vfx/particle-system-jobs-vfx-settings.md) and [capture procedure](../measurement/capture-procedure.md); do not duplicate their policy in recipes.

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
