# URP settings that cost performance

Platform-specific choices: [URP settings](urp-settings.md). Lights and shadows: [what to change first, with measured effects](../lighting/lighting-profiling.md).

Unity's list of settings to adjust after profiling. Some do little on some projects or platforms; lower only as far as the look allows.

| Setting (where) | Action |
|---|---|
| Accurate G-buffer normals (Universal Renderer > Rendering) | Off on the Deferred path |
| Additional Lights > Cast Shadows (URP Asset > Lighting) | Off |
| Additional Lights > Cookie Atlas Format | Color Low |
| Additional Lights > Cookie Atlas Resolution, Shadow Atlas Resolution, Shadow Resolution | Lowest acceptable |
| Additional Lights > Per Object Limit | Lowest acceptable; no effect on Deferred or Forward+ |
| Main Light > Cast Shadows | Off |
| Shadows > Cascade Count | Lowest acceptable |
| Shadows > Max Distance | Reduce |
| Shadows > Conservative Enclosing Sphere | On |
| Shadows > Soft Shadows | Off, or Low |
| Decal Renderer Feature > Technique | Screen Space, Normal Blend Low or Medium |
| Post Processing > Fast sRGB/Linear conversion | On; with Dithering or a Color Lookup texture it crushes darks by up to about 5 codes |
| Post Processing > Grading Mode | Low Dynamic Range with Neutral or None tonemapping (ACES and AgX then run per pixel; HDR output forces HDR grading) |
| Post Processing > LUT size | Lowest acceptable |
| Quality > LOD Cross Fade Dither | Bayer Matrix |
| Quality > Render Scale | Below 1.0 |
| Quality > Scaling Mode | Upscaling |
| Quality > Upscaler Priority | Preferred upscaler first, at a lower render resolution (e.g. DLSS 4 Quality Mode Balanced, not Maximum Quality); Auto first for plain bilinear |
| Rendering > Opaque Downsampling (only if Opaque Texture is on) | 4x Bilinear; None if an upscaler's reactive mask is used |

More from Unity's Configure for better performance page:

| Setting (where) | Action |
|---|---|
| Volume Update Mode (URP Asset) | Via Scripting; call `UpdateVolumeStack` after a change |
| Store Actions (URP Asset) | Auto or Discard on low-end mobile |
| HDR (URP Asset) | Off, or HDR Precision 32 Bit |
| Use Rendering Layers (Deferred) | Off (saves a render target) |
| Probe Blending, Box Projection | Off on low-end mobile |
| LOD Cross Fade | Off on low-end mobile (alpha-tests during the fade) |
| Terrain Holes | Off |
| Intermediate Texture (Universal Renderer) | Auto |
| Depth Priming Mode (Forward, Forward+) | Auto or Forced on PC and console; Disabled on mobile |
| Depth Texture Mode | After Transparents; After Opaques when a transparent shader reads the depth (soft particles, water foam) |
| Native RenderPass | On with Vulkan, Metal or DirectX 12 |

- Opaque Downsampling and Render Graph pass merging on mobile: [URP settings](urp-settings.md).

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/in-urp/optimize-for-better-performance, https://docs.unity.com/en-us/engine/6000.7/manual/render-pipelines/universal-render-pipeline/introduction/configure-for-better-performance
