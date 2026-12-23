# Particle authoring: coverage and checks

Target: Unity 6000.7.1f1, URP and VFX Graph 17.7. Where a page says "measured", the check is one of those below.

## Coverage

| Area | Pages |
| --- | --- |
| Shuriken modules, axes, units, defaults | particle-authoring `modules-*`, `axes-units-defaults`, `vertex-streams` |
| Look, timing, art styles | `composition`, `art-styles`, `curves-gradients` |
| Textures, materials, meshes, flipbooks | `textures`, `materials`, `urp-material-script`, `meshes`, `modules-flipbooks` |
| Creating effects from code | `runtime-generation`, `editor-generation` |
| Checking the result by eye | `render-check`, with the capture script in `templates/` |
| Reusable building blocks | particle-techniques |
| Effect families | particle-recipes: 25 families, grouped variations |
| Fixing problems, quality tiers | `troubleshooting-visual`, `troubleshooting-runtime`, `quality`, `lifecycle` |

## First round: mechanism checks (2026-12-22)

Original test effects, one per family, ran in Built-in, URP and HDRP. They proved that the mechanisms work, not that a recipe looks good: **no complete recipe was accepted visually**. The test code and images are not kept in the repository.

- `ObjectPool` with `maxSize` 2 allowed 3 active objects and kept 2 after release: the limit covers retained objects, not active ones.
- With `Die With Particles` off, trails outlived their particles: `GetParticles` still returned 4 expired records and `IsAlive(true)` stayed true until the trails were gone.
- A stopped system driven by `Simulate` had 0 live particles while `IsAlive(true)` stayed true, because `Simulate` pauses it. Test pool completion during real playback.
- A 4x uniform scale test needed a higher renderer Max Particle Size, otherwise the card was clamped.
- A UI Particle adapter in a World Space Canvas and `RectMask2D` clipping worked. Other Canvas modes were not tested.

