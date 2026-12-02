# URP settings that cost performance

Platform-specific choices: [URP settings](urp-settings.md). Lights and shadows: [Cameras, lights and shadows](../lighting/cameras-lights-shadows.md).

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
| Post Processing > Fast sRGB/Linear conversion | On |
| Post Processing > Grading Mode | Low Dynamic Range |
| Post Processing > LUT size | Lowest acceptable |
| Quality > LOD Cross Fade Dither | Bayer Matrix |
| Quality > Render Scale | Below 1.0 |
| Quality > Upscaling Filter | Bilinear or Nearest-Neighbor |
| Rendering > Opaque Downsampling (only if Opaque Texture is on) | 4x Bilinear |

- Opaque Downsampling on mobile with Render Graph: [URP settings](urp-settings.md) sets None to keep passes merged; profile both.

Sources: https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/in-urp/optimize-for-better-performance
