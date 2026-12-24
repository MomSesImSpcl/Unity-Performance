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

## Second round: do agents build better effects with it? (2026-12-23)

Three requests (campfire, time-rewind spell, cartoon smoke puff), each built once by an agent with these pages and once without, rendered in URP 17.7. Judged by eye, not blind, one try each: campfire and smoke puff about equal, the spell better **without** the pages. The version with the pages had an invisible layer that nobody had looked at. The pages gained the render check, the axes, vertex stream and material pages from this. The comparison has not been repeated since.

Measured in 6000.7.1f1 (Editor, D3D12, linear color space):

- Emission axes, orbital velocity in radians/second, the portal spiral values, renderer defaults, Stretched Billboard direction.
- Death sub-emitters with `InheritLifetime`: no child alive 0.05 s after the parent's death.
- Vertex stream packing and the garbage after a gap in the mesh UV list, read back through a debug shader. Listing `UV2` made the invisible layer of the spell appear.
- Both URP material snippets, fading per blend mode, brightness above 1.
- `EffectCapture.cs` on three effect prefabs in a lit URP scene with bloom; the scene stayed unmodified. Its command line entry ran on one of them as written on the render check page.

## Third round: glow with HDR pictures (2026-12-24)

Before 2.21.0 `EffectCapture.cs` rendered into an 8-bit target, which cut every channel at 1 before bloom and tone mapping. The glowing effects of 19 recipes were built once each with generated masks and rendered in 6000.7.1f1 with that version and with the corrected one, at material glow 1, 2 and 4. Post-processing came from the URP template project: bloom threshold 1, intensity 0.25, scatter 0.5, Neutral tone mapping. ACES and no tone mapping were checked as well, bloom intensity 1 only with the corrected values. Judged by eye by one agent.

- The old pictures were not only dull, their hues were wrong: at glow 4 orange came out yellow, blue teal, violet pink. Colors up to 1 looked the same in both.
- White area at glow 4, with every tone mapping: explosion (fireball) and campfire (base of the flames). With the rate, size and lifetime of the campfire at their upper ends already at 2. At glow 1 both keep color and shape.
- Shape and color kept at 2 and at 4: ambient (fireflies), beams, card reveal, confetti (glitter), cosmic, disintegration, fireworks, healing, lightning, liquids (lava), magic projectile, muzzle and impact, portal, rewards, shields, smoke and exhaust, sword slash.
- Read back as numbers: Start Color and Color over Lifetime 4 give 1, a plain `_BaseColor` 4 gives 21.1, the glow snippet 4 gives 4, `_EmissionColor` 4 adds 4.

## Not tested

- Whether agents open the pages by themselves in a normal session.
- A complete recipe accepted by eye; recipe values remain suggestions.
- VFX Graph pages in a running graph. The URP camera buffer statement comes from the 17.7 source.
- HDRP and Built-in with the material page and the capture script; phones, XR, Player builds.
