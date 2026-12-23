# Color transforms, ramps and palettes

Unity 6.7. Perform lighting and radiance blending in linear space. Color textures use intended sRGB decoding; numeric palettes/index maps require an explicit encoding. HDR output can exceed 1 before display processing. [Material conventions](../shader-authoring/materials.md).

**Graph:** scalar field → Saturate → Sample Gradient or Sample Texture 2D at `(t,0.5)` → Base Color/Emission. Set ramp wrap Clamp, provide edge padding and select filtering deliberately. Gradient keys, an authored ramp and a cosine spectrum produce different art directions. Do not silently clamp an HDR ramp.

**HLSL:** piecewise `lerp(c0,c1,saturate((x-a)/(b-a)))` for distinct endpoints; or sample a ramp with its declared sampler. A periodic artistic palette can use `a+b*cos(2*pi*(c*t+d))`. That is a stylized spectrum, not physical thin-film interference. [Thin film](thin-film.md).

| Operation | Contract |
| --- | --- |
| Brightness / exposure | Additive offset versus multiplication by `exp2(stops)`; label which |
| Contrast | Scale around a declared pivot; decide if HDR/negative values are allowed |
| Saturation | Lerp linear luminance-gray toward color; choose luminance coefficients appropriate to the working primaries |
| HSV hue | Convert → add wrapped hue → convert back; HSV is an artistic color transform, not linear energy blending |
| Palette lookup | Point-filtered linear index map → integer index → palette texel center; keep source indices exact |
| Quantization | Round/floor to n defined levels or find a nearest palette color in a stated comparison space |
| Selective replacement | Distance to a target color → smooth tolerance mask → Lerp replacement; lighting/compression can change that distance |

For indexed sprites encode `i/(N-1)` and recover `round(r*(N-1))`, or encode bytes and recover `round(r*255)`; these encodings are different. Sample palette texel `(i+0.5)/N`. Disable lossy compression/mips for indices where exact IDs matter. A shaded final color is no longer an exact source index. Preserve original alpha and renderer tint.

**Blending:** Lerp is a mask blend; Add accumulates radiance; Multiply modulates. Screen/overlay-style blends are artistic operators with declared input ranges, not lighting equations. Premultiplied layers need their [matching alpha contract](transparency.md).

Expose named palette/ramp, exposure, saturation and mask strength. Animate a bounded phase or transition t; keep gameplay/readability colors legible in grayscale and against varied backgrounds. Test linear/gamma import mistakes with a neutral ramp before judging the look through bloom/tonemapping. [Existing sampling rules](../shaders/texture-sampling.md).

Sources: [Book of Shaders colors](https://thebookofshaders.com/06/), [Filament color conventions](https://google.github.io/filament/main/materials.html).
