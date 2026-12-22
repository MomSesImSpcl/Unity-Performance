## XR: multiview render regions, on-tile rendering, Quest shaders [XR]

Open when tuning a Vulkan URP project for Quest-class headsets. Checklist: [XR URP settings](xr-urp-untethered.md).

### Multiview Render Regions
- Skips pixels the user cannot see (nasal region) with per-eye scissors, viewports and render areas. Vulkan only; Unity 6.1+; Oculus plug-in 4.6 or OpenXR 1.14+.
- Set Stereo Rendering Mode **Multiview** and enable **Symmetric Projection (Vulkan)**, then **Optimize Multiview Render Regions** (OpenXR 1.14, Oculus) or a **Multiview Render Regions Optimizations** mode (OpenXR 1.15+, Unity 6.2+: Final Pass or All Passes).
- Unity 6.3+ needs render graph. Custom raster passes opt in with `IRasterRenderGraphBuilder.SetExtendedFeatureFlags` and `MultiviewRenderRegionsCompatible`.
- Final Pass mode (and Optimize Multiview Render Regions) optimizes only passes that write the eye texture: no gain expected with intermediate textures or post-processing. Profile before enabling.

### On-tile rendering
- Off-tile work adds render passes and writes and reads external memory (more bandwidth and power, shorter battery life). Goal: one merged render pass straight to the eye texture; check it in the **Render Graph Viewer**.
- Only memoryless intermediate textures (`RenderTexture.memorylessMode`; Vulkan or Metal) stay on-tile; Render Graph makes a graph-created, non-global texture memoryless by itself when it lives within one native pass. Other intermediates add a final blit and break the pass.
- Also avoid on untethered XR (beyond the [checklist](xr-urp-untethered.md)): upscaling filter, Decal renderer feature, FullScreenPass with FetchColorBuffer on.

### Quest shader optimizations
- The Meta Quest build profile turns on some automatic shader optimizations for URP Lit, Simple Lit, Shader Graph nodes and SRP library functions; custom shaders using those functions inherit them. The profile pre-configures some Player and Quality settings.
- **Light loop unroll**: set URP asset Per Object Limit to 1. Faster at runtime; more variants and longer builds.
- **Camera projection query**: always resolves as perspective. Shaders using orthographic cameras need keyword `_META_QUEST_ORTHO_PROJ` (Project Settings > Graphics > Shader Build Settings > Keyword Declaration Overrides). More variants and longer builds.
- Profile defaults: Vulkan, IL2CPP, ARM64, Instancing, Anisotropic Filtering Per Texture.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/xr/graphics/multiview-render-regions, https://docs.unity.com/en-us/engine/6000.7/manual/xr/graphics/on-tile-rendering, https://docs.unity.com/en-us/engine/6000.7/manual/xr/configuring-project-for/meta-quest-develop/graphics-optimization, https://docs.unity.com/en-us/engine/6000.7/manual/xr/configuring-project-for/meta-quest-develop/build-profile-settings
