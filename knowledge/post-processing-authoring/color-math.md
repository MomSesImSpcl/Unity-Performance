# Reusable color operations, ramps and thresholds

Unity 6.7. Declare signal domain/primaries/range first. Linear Rec.709 luminance uses dot(color,(0.2126,0.7152,0.0722)); coefficients for another working gamut differ. HSV operations are artistic transforms, not linear energy blending. [Color science](color-science.md).

| Operation | HLSL / reconstructible Graph flow |
| --- | --- |
| Exposure | Multiply by exp2(stops); Graph Exponential base 2 → Multiply |
| Mask blend | Lerp original/effect with clamped scalar strength; preserve alpha contract |
| Saturation | Lerp luminance-gray toward original by strength; values above 1 increase saturation but may leave gamut |
| Contrast | Scale around a declared pivot, optionally in a chosen log/display domain; not a universal linear 0.5 pivot |
| Gradient map | Luminance/other scalar → remap → Sample Gradient or ramp Texture2D at (t,0.5) |
| Duotone/sepia | Scalar ramp between designed dark/light colors; a conventional sepia matrix is another approximation |
| Channel mix | Matrix × RGB with explicit row/column convention; test identity and primaries |
| Inversion | `1-rgb` in a declared bounded display range; not a physical inverse of arbitrary HDR radiance |
| Color replacement | Color distance → smooth tolerance mask → Lerp replacement; lighting/compression/domain affects the distance |
| Quantization | n>=2 levels: `floor(saturate(x)*(n-1)+0.5)/(n-1)`; artistic bounded range, not HDR preservation |
| Soft threshold | Smoothstep with lo<hi; a smooth-knee bloom extraction additionally needs its chosen energy/threshold model |

Ramps: authored color texture uses intended encoding; numeric indices/masks use linear data. Clamp nonrepeating ramps, sample texel centers where exact palette IDs matter and pad boundaries. Point filtering preserves indexed palette entries; blending normal image RGB before index recovery breaks exact IDs. [Pixel/palette recipe](../post-processing-recipes/pixel-palette.md).

Dither perturbs a quantization threshold in the stated signal domain. Ordered/Bayer patterns have a stable lattice; blue noise has a particular distribution, not just a sin hash. Temporal seed changes interact with TAA and can shimmer. Noise/fBm/domain warp need stable coordinates, bounded time and licensed/independent base functions; reuse [existing procedural math](../shaders/hlsl-procedural-math.md).

For selective desaturation keep identity/semantic mask distinct from color threshold. For thermal-inspired palettes provide object/material temperature-like data if claiming heat; luminance false color is just an artistic mode. [Vision recipe](../post-processing-recipes/vision.md).

Verify identity, primary/gray/HDR ramps, alpha and mask endpoints, display processing and exact palette colors. Clip/gamut policies must be deliberate. [Existing grading and banding](../post-processing/color-grading-tonemapping.md).

Sources: [6.7 grading tools](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list), [Book of Shaders](https://thebookofshaders.com/).
