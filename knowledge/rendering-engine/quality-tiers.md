## 6. Quality tiers and adaptation (standard equipment for mobile)

- `QualitySettings.SetQualityLevel` plus a custom tier table: map devices (SystemInfo VRAM / chipset) to low/medium/high, controlling resolution (Render Scale), shadows, post-processing, effect density, and target frame rate.
- The **Adaptive Performance** package (Samsung GameSDK and others): read the device's thermal state and bottleneck hints at runtime, and proactively reduce quality to hold frame rate before throttling kicks in, avoiding a hard drop from thermal throttling.
- Use `FrameTimingManager` to sample real frame times in production and adjust the tier table dynamically via remote config — extending the optimization loop into live operation.
- **Low tier starting values** (URP converter's match for Built-in Low): anti-aliasing off, Render Scale 1, Depth and Opaque Texture off, half-resolution textures, anisotropic filtering off, Soft Particles off, LOD Bias 0.4, main light Per Pixel without shadows, additional lights disabled.
- **Turn off unused features per tier**: **[URP]** depth texture, opaque texture, post-processing and shadows in the URP Asset and on cameras; lower shadow resolution and distance. **[HDRP]** in the HDRP Asset (decals, low-res transparency, SSAO, SSR, contact shadows, volumetrics, subsurface scattering, distortion) and in each camera's Frame Settings (refraction, post-process, transmission, reflection probes, Big Tile Prepass).
- **[HDRP]** Lit Shader Mode Both (Forward or Deferred per camera) uses more GPU memory; pick Forward or Deferred.

Platform-specific settings and budgets: [platforms](../platforms/INDEX.md).
