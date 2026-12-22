# URP 17.7 post pipeline: passes, triggers, hidden costs

Open when: URP shows unexpected post passes, copies or depth work, or when budgeting built-in effects.

[Bloom](bloom.md). [Temporal, upscaling](temporal-aa-upscaling.md). [Grading](color-grading-tonemapping.md). [Upscalers](../rendering-engine/urp-upscaling.md).

- **Order** [URP]: Stop NaN, SMAA (3 passes), DoF, temporal upscaler or TAA (plus Copy History), Motion Blur, Panini, Bloom, Screen Space Lens Flare, data-driven flares, UberPost; then Scaling Setup, spatial upscaler or FSR1 EASU, FinalPost. Count passes, not effects. Verify: Render Graph Viewer.
- **UberPost fuses** LUT grading, LDR tonemapping, Bloom composite and dirt, Lens Distortion, Chromatic Aberration, Vignette, Film Grain, dithering, output encoding, Auto/Bilinear/Point upscale. **FinalPost**, one more full-screen pass, runs for FXAA, FSR1, MetalFX Spatial, or TAA sharpening above 0 with a non-sharpening upscaler; grain and dither move into it. FSR1 (3 passes) and temporal upscalers (STP: 3 compute passes) run even at Render Scale 1.
- **Post on, every override at zero** still costs a LUT bake per camera per frame (never culled), UberPost and the intermediate color texture. Only the camera's or renderer's Post Processing toggle removes them: off on UI, minimap and render-texture cameras. Verify: "Blit Color LUT" and "UberPost" vanish.
- **Skips**: an own-pass effect skips only at exactly 0 (Bloom, Motion Blur intensity; Panini distance; DoF Off); a fade ending at 0.001 keeps the pass. Traps: active Screen Space Lens Flare runs the whole Bloom pyramid with Bloom at 0; any Lens Flare (SRP) component runs flare passes and forces depth while the URP Asset's Data Driven Lens Flare is on (default). Grading overrides bake into the LUT either way.
- **Depth texture**: Base-camera TAA, active DoF, Motion Blur or data-driven flares add Copy Depth (a prepass where depth copy fails: MSAA on GLES3). Motion vectors (R16G16 plus a redraw of opaques with a MotionVectors pass) come with TAA, STP, temporal upscalers and Motion Blur Camera and Objects; Camera Only skips them.
- **Copy Color** is always the opaque texture at After Rendering Skybox, whatever event asks: wrong input for post, read the camera color. Opaque Texture or any `ConfigureInput(Color)` adds it.
- **Final Blit**: UberPost writes the backbuffer only on the last camera with no FinalPost, no pass after post, no capture and no UI Toolkit backdrop filter; otherwise an HDR-format intermediate plus a Final Blit.
- **MSAA**: post targets have none. When the first post reader is an unsafe pass (Bloom, DoF, data-driven flares), Render Graph also stores all samples (StoreAndResolve: about 4x color bytes at 4x MSAA, theory; not observed at runtime). TAA and temporal upscalers refuse MSAA.
- **Temporal upscalers** replace TAA after DoF, so Motion Blur, Bloom and UberPost run at output resolution even at Render Scale 0.5; with a spatial upscaler only FinalPost does.
- **Memory** (theory): Bloom mips 1080p Half 5.5 MB (B10G11R11) or 11.1 MB (RGBA16F), 4K Half 22.1 or 44.2 MB; TAA history 1080p 8.3 MB; STP double-buffered history 41.7 MB (1080p output, scale 1), 91.5 MB (4K from 1080p). HDR Precision 64 Bits or alpha output doubles every post target.

Sources: com.unity.render-pipelines.universal@17.7.0 Runtime/PostProcess.cs, Runtime/UniversalRendererRenderGraph.cs, Runtime/UniversalRenderer.cs, Runtime/Passes/PostProcess/BloomPostProcessPass.cs, com.unity.render-pipelines.core@17.7.0 Runtime/STP/STP.cs, Runtime/RenderGraph/Compiler/NativePassCompiler.cs
