# Shadows URP does not have: cached lamp shadows, contact hardening, contact shadows

Unity 6.7 / URP 17.7. All of this is own code: a Renderer Feature or a changed shader. First use up the [settings](urp-shadows.md).

| Wanted | Technique | Stock URP |
| --- | --- | --- |
| Lamps that stand still should not redraw their shadows | cached shadow map | none; `useCachedShadowMap` is only for XR quad views |
| Sharp at the feet, soft further away | PCSS | none; Soft Shadows are equally soft everywhere |
| Fine contact in corners | screen-space contact shadows | none; [cost and an open implementation](../post-processing/screen-space-effects.md) |
| Very wide, blurred shadows | variance or moment maps | none |

## Cached lamp shadows

In a hall with 40 torches two implementations took the frame from 7.4 to about 3.0 ms; two blind judges could not tell one of them from the original ([conditions](../../research/lighting-shadow-performance/measurements.md)). They needed 270 and 530 lines of C# plus a small shader.

Both worked the same way:

1. Two own depth textures that live across frames (`RTHandle`, imported into the Render Graph): one with the static casters only, one live atlas. Turn URP's shadows off for these lamps.
2. Once per lamp: draw the static casters with their ShadowCaster pass (`cmd.DrawRenderer`) into the static map.
3. Each frame, only for tiles that a moving object touches: copy the static depth back, then draw the movers on top. Combine **depth**, never two finished shadow values.
4. After URP's shadow pass, set the texture and constants of URP's additional light shadows yourself: matrices, fade, atlas size. Bias as in `ShadowUtils.GetShadowBias` and `GetSlopeScaleDepthBias`, or the edges differ from stock.
5. Draw a lamp again when it moves or changes range, or when static objects change. Release the textures in `Dispose`.

Lights with a baked shadow may not need this: Shadowmask in [mixed modes](lighting-lightmaps.md).

## Contact hardening (PCSS)

Read raw depth around the pixel, average the blockers, then filter with a radius that grows with the distance:

```hlsl
// all distances linear, positive, in light space; return 1 (lit) before this when no blocker was found
float PenumbraWidth(float receiver, float blocker, float lightWidth)
{
    return lightWidth * max(receiver - blocker, 0.0) / max(blocker, 1e-5);
}
```

- Two samplers: a point sampler for raw depth, the comparison sampler for the filter. Convert hardware depth to linear first (reversed Z).
- Clamp the search to the light's tile in the atlas. 16 + 16 samples is a start, not a measured value; use it for one important light.

## Temporal and wide filters

- Fewer samples with noise need TAA or an own history; reset it on camera cuts and when the light moves, or shadows smear.
- Variance maps leak light where two casters overlap; exponential ones overflow in half precision; moment maps need the published bias. All need an extra blur pass and 4–16 bytes per texel.

Ray-traced and virtual shadow maps: [notes for own renderers](../../research/lighting-shadow-performance/custom-renderers.md).

Sources: ShadowUtils.cs, UniversalRenderPipeline.cs; [NVIDIA PCSS](https://developer.download.nvidia.com/whitepapers/2008/PCSS_Integration.pdf), [variance maps](https://developer.nvidia.com/gpugems/gpugems3/part-ii-light-and-shadows/chapter-8-summed-area-variance-shadow-maps), [moment maps](https://momentsingraphics.de/I3D2015.html)
