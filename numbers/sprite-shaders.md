# Numbers: sprite shaders

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. 6000.7.1f1, URP 17.7, D3D12, Windows x64 release players, GTX 1080 Ti (driver 32.0.15.7640). GPU time of one layer that covers 1920 x 1080, from up to 600 blended layers over each other, 256 x 256 sprite of 32 bit; median of 7 rounds in random order (IL2CPP / CoreCLR; the GPU work is the same). Phones have far less bandwidth: there the number of samples counts more, not less.

Rules: [outlines and glow](../knowledge/shader-recipes/sprite-outlines.md), [color and pixel art](../knowledge/shader-recipes/sprite-color.md), [status looks](../knowledge/shader-recipes/sprite-status.md).

| Layer | Samples | ms |
| --- | --- | --- |
| plain sprite | 1 | 0.013 |
| outline | 1 + 4 | 0.028 |
| outline | 1 + 8 | 0.048 |
| outline | 1 + 12 | 0.068 |
| wide glow, `Blur` | 1 + 37 | 0.20 |
| wide glow, 9 x 9 grid without corners | 1 + 69 | 0.36 |
| wide glow, `WideBlur` in coarse mips | 1 + 9 | 0.097 / 0.096 |
| wide glow, five coarse samples (blocky) | 1 + 5 | 0.034 |
| glow from a baked texture in the same shader | 1 + 1 | 0.015 / 0.014 |
| smooth pixel art | 1 | 0.026 / 0.025 |
| gradient noise, 4 octaves | 1 | 0.16 |
| noise from a texture | 1 + 1 | 0.015 |

## Eight effects in one shader, all switched off

Outline, gray, flash, dissolve, posterize, shine, invert, drop shadow; each has a strength in the material.

| Form | strengths stay 0 | strengths change every frame, effects still off |
| --- | --- | --- |
| `[branch] if (strength > 0)` | 0.026 ms | 0.026 ms |
| `lerp` by the strength | 0.071 / 0.070 ms | 0.071 ms |

While the strengths stay 0 the driver of this card can build a shader for exactly these constants. In some earlier runs the `lerp` form fell to 0.016 ms that way, in most it never did, so do not count on it.
