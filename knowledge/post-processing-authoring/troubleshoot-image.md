# The picture looks wrong

Unity 6.7 / URP 17.7. Switch overrides off one by one until the fault goes; then this table. Nothing visible at all: [set-up faults](troubleshoot-setup.md).

**Colors and light**

| You see | Cause and fix |
| --- | --- |
| Gray, washed out | fog or bloom threshold too low; blacks lifted; color texture imported without sRGB. Not: more saturation |
| Dark areas are black holes | Contrast above 15, ACES without more exposure; ambient light too low |
| Neon, crystals white instead of colored | emission above 2 burns out: 1.5 to 2, deeper color, more bloom. Gray without glow: HDR off or 8-bit target: [glow](../post-processing-recipes/cinema-glow.md) |
| Everything glows | threshold below 0.9, or scene too bright |
| Bright areas flat, without shape | tone mapper None; Grading Mode Low Dynamic Range |
| Whole picture has one tint | White Balance used for style: Split Toning instead |
| Rings, steps in sky or fog | camera Dithering on, grain 0.15; HDR precision 64 bit in the URP Asset if they are in the glow |
| Skin orange or green | hue curves hit the skin (hue 0.05 to 0.1) |
| Red vignette is gray | saturation is applied after the vignette |
| Colors change where two areas meet | two graded Volumes with the same priority |
| Palette effect shows wrong colors | runs before post, or rounds linear values: [formulas](color-math.md) |

**Shapes**

| You see | Cause and fix |
| --- | --- |
| Circles are eggs | not corrected for the aspect: `Centered(uv)` |
| Shockwave sucks inward | sign: [distortion](distortion.md) |
| Picture folds or tears | shift too strong for its width |
| Warp moves in steps | URP Sample Buffer node does not filter: [function that does](../shader-authoring/fullscreen.md) |
| Stretched pixels at the border | shift reads outside: zoom in 3 % |
| Halo around the hero | blur or distortion takes pixels from the hero: compare depth |
| Hero is blurred | focus distance wrong; hero transparent, so without depth |
| Glass, hair, particles too sharp or without fog | they write no depth |
| Dirty dark seams around objects | ambient occlusion radius above 1 m, intensity above 1.5 |
| Black squares that grow | NaN from a material: Stop NaNs on the camera, then find it |

**Time**

| You see | Cause and fix |
| --- | --- |
| Flickering bright points | Bloom Clamp 20 to 50, High Quality Filtering; fewer sparkles |
| Pattern swims over things | pattern in world space, or fixed to virtual pixels |
| Old picture shines through | history not reset at a cut: [history](temporal-history.md) |
| Flash when an effect starts | strength jumps, or first frame uses an empty texture |
| Never quite ends | `Lerp` toward 0: use `MoveTowards` |
| Different at 30 and 120 fps | fade per frame instead of per second |

**Only on some screens**: finer or coarser at 4K = sizes in screen pixels instead of 1080p pixels; stretched in portrait or 21:9 = aspect; too dark on others' monitors = brightness option.

Noise and precision: [diagnosis](../post-processing/postfx-diagnosis.md). Speed: [post-processing performance](../post-processing/INDEX.md).
