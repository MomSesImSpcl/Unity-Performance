# Create, import and transition color lookup tables

Unity 6.7 / URP 17.7. Separate URP's internally baked grading LUT from the user **Color Lookup** texture. A custom LogC/HDR LUT or an HDRP external LUT has a different domain/format contract.

**URP user strip:** choose N matching the active URP Asset Color Grading LUT Size. Texture dimensions **N² × N**, e.g. N=32 gives 1024×32. For integer r,g,b in [0,N-1], put RGB `(r,g,b)/(N-1)` at texel `(r+b*N,g)` using Unity's bottom-up pixel convention. External image editors may display rows top-down; verify orientation with a neutral identity table and colored ramps.

**Import:** sRGB (Color Texture) **off**, Compression None, no mipmaps, Clamp; preserve full dimensions with sufficient Max Size. Bilinear filtering is appropriate to strip interpolation. URP validates height N, width N², 2D dimension and nonsRGB format. Assign Color Lookup.texture, override it and Contribution; test Contribution=1 with the neutral table first. A mismatched table can be silently inactive.

**Grade:** capture a representative image through the intended display/tone workflow, create only global pointwise color adjustments, apply those transforms to the neutral strip and save without resizing/color-profile surprises. Curves, channel mixing and palette transforms can fit; blur, grain, local brush edits and vignette cannot be represented by an RGB-only lookup. A LUT is not a screenshot containing the desired mood.

**Domain:** nonsRGB import keeps numeric table entries intact; it does not mean the user table automatically maps scene-linear HDR radiance. URP's ordinary SDR Color Lookup path converts around its user lookup in sRGB-like color coordinates. Consult the selected output path before supplying a log/ACES LUT. Avoid baking tone mapping twice. [Color science](color-science.md), [existing LUT pipeline](../post-processing/color-grading-tonemapping.md).

**Transitions:** TextureParameter selects a texture rather than interpolating its texels. Weight-blending two Volumes with different LUTs does not produce a smooth two-LUT crossfade. Prefer numeric grading parameters; or fade Contribution to zero, switch, then fade up. A true custom crossfade samples both LUTs with the same domain/neutral conventions and lerps their outputs.

Runtime owns generated Texture2D/RenderTexture data and its lifetime; Editor asset generation records exact settings/path and preserves existing owned asset GUIDs. Cache references; don't regenerate a table every frame merely to animate a blend. [Runtime](runtime-volumes.md).

Verify neutral A/B, gray/color ramps, dark gradients, intended HDR highlights, import dimensions/format and transition endpoints. A vertical flip, gamma decode or compressed table can corrupt colors even when the asset is assigned. [Existing banding diagnosis](../post-processing/color-grading-tonemapping.md).

Sources: [6.7 Color Lookup](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list/color-lookup), URP 17.7 ColorLookup.cs and PostProcessing/Common.hlsl.
