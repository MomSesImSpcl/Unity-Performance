# Lightning between moving targets and chain lightning

ID: fx.lightning. Family: electricity. Keywords: electrical arc, Tesla, static, bolt, chain lightning. [Conventions](reading-recipes.md); suggested 3 m segment, camera 5–10 m. Assets: narrow white core/colored halo line material, spark/star. Prefer Line Renderer/procedural ribbon + Shuriken endpoints; VFX strips for many GPU branches.

Build a polyline from endpoints A/B with bounded perpendicular offsets, tapering offset to zero at endpoints. Derived route: `lerp(A,B,t) + envelope(t)*(right*noiseX+up*noiseY)`, envelope e.g. `sin(pi*t)`. Build a stable orthonormal basis; handle coincident endpoints and near-parallel reference axes without NaN. Suggested 8–16 segments for a 3 m blockout, then judge screen-space corners.

Core is thin and bright, halo wider and lower alpha; optional 1–3 short branches do not all reach the target. Refresh random shape at an authored cadence (e.g. 12–20 Hz suggestion), move endpoints every rendered frame, interpolate/crossfade shape changes if needed. Fresh unbounded randomness every frame looks like noisy string.

Endpoint sparks: burst 3–6, life 0.08–0.2 s, small outward Cone, white → blue/cyan, Flash alpha. Contact ring on target supplies grounding. Chain lightning reuses one segment per gameplay-selected pair; cap branch decoration independently. Gameplay owns target list, damage and line-of-sight; decorative jitter does not change hit tests.

Pool/cache position arrays, lines and materials; clear on disable, handle destroyed endpoints, stop audio once. Minimal/low: one line + endpoint flash; high: selected branches, noise shader, supported distortion. Invisible on bright background → retain colored/alpha edge. Gap at target → inspect endpoint conversion and frame timing. [Trails](../particle-techniques/trails-ribbons.md), [quality](../particle-authoring/quality.md).

Sources: [Line Renderer](https://docs.unity3d.com/6000.7/Documentation/Manual/class-LineRenderer.html), [Trails](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysTrailsModule.html).
