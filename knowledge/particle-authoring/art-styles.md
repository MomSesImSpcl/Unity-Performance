# Adapt particle art direction

Guidance, not fixed rules. Sample the project's existing shapes, palette, timing, opacity and density. Compare a new effect against gameplay footage at the actual camera scale; a close-up preview can hide unreadable combat.

| Style | Practical adaptation |
| --- | --- |
| Photorealistic / semi-realistic | Layer asymmetric flipbooks, plausible gravity and buoyancy, restrained emission; lit smoke or baked lighting cues; avoid uniform luminous circles |
| Stylized / hand-painted / fantasy | Broad painted masks, deliberate silhouette, a few value bands and hue shifts; exaggerate growth and settle; preserve the game's rune and element vocabulary |
| Cartoon / anime | Strong anticipation, short contact flash, stepped shapes, squash/stretch and directional speed lines; separate dark mass from hot core |
| Low-poly / minimalist | Flat-shaded low-vertex meshes or simple SDF masks; fewer independently moving shapes, meaningful negative space |
| Pixel art | Point-filtered frames, stable pixels-per-unit, restricted palette, stepped animation; avoid smooth alpha noise and subpixel jitter |
| Casual mobile | Large readable accents, small sprite atlas, limited overlapping transparency; preserve event identity at low quality |
| High-fidelity science fiction | Separate core, halo, structured arcs and debris; controlled technical patterns; exposure-aware emission instead of uniform bloom |

Map artistic controls to implementation: shape language → Shape/mesh/mask; spacing → speed curves; weight → acceleration/drag; rhythm → bursts and delay; temperature → color keys; exaggeration → size/rotation curves; organic variation → bounded random ranges and low-frequency noise.

Choose a main hue and a supporting contrast; inspect greyscale to establish value hierarchy. Brightness, opacity and particle count are independent: raising all three often loses the silhouette. Use negative space around aiming targets and telegraphs. Color alone must not encode team, damage type or threat; reinforce with shape, motion, icons or location. Respect reduced-flash and camera-motion settings, including rapid full-screen flashes.

For 2D, lock motion to the scene plane and match sorting layers, camera projection and pixel density. For lit effects, compare dark and bright scenes; additive energy loses contrast on white. [Troubleshooting](troubleshooting-visual.md), [pixel recipes](../particle-recipes/pixel-2d.md).

Sources: [VFX style guide](https://www.vfxapprentice.com/blog/creating-vfx-style-guides-for-games), [timing](https://www.vfxapprentice.com/blog/the-soul-of-effects-what-is-timing-in-vfx).
