# Post-processing diagnosis

Open when: post costs more than expected.

[CPU or GPU bound](../measurement/cpu-vs-gpu-bound.md), [debug tools](../measurement/rendering-debug-tools.md), [shader verification](../shaders/shader-verification.md), [checklist](postfx-review-checklist.md).

- **[URP] Read markers right**: 17.7 GPU markers include `ColorGradingLUT` (pass `Blit Color LUT`), `Bloom`, `BokehDepthOfField`, `StpTaa`, `UberPostProcess`. `TAA`, `TAACopyHistory` and Bloom or DoF sub-stages record no GPU time: time Bloom and DoF whole, TAA in RenderDoc or PIX. Display Stats: per-marker GPU ms in players, unreliable on tile GPUs. Debugger toggles change the frame: locate only.

Rows: check; cause; fix.

- **Bloom costs ms**: Viewer `_BloomMipDown0` size and format; half-res start, 64-bit color, HQ, Kawase (all iterations at mip-0 size); A/B Quarter (softer, may flicker), fewer Max Iterations, HQ off, Dual. Bloom at intensity 0: Screen Space Lens Flare is on.
- **Post jumps at 4K**: ~4x 1080p time is pixel-bound, more hints VRAM pressure (PIX demoted allocations); post after a temporal upscaler runs at output size; Bloom Quarter, spatial upscaler.
- **Unexpected `Copy Color`**: Opaque Texture, `ConfigureInput(ScriptableRenderPassInput.Color)` or Full Screen Pass color input; drop the request (the copy holds opaques only).
- **Unexpected `DepthPrepass` or `DrawDepthNormalPrepass`**: a normals request, depth priming, or depth (DoF, Motion Blur, TAA, Lens Flare (SRP), SSAO) needed before AfterRenderingOpaques; request it at or after that event.
- **Extra intermediates**: a feature at AfterRenderingPostProcessing adds `_CameraColorAfterPostProcessing` and a final blit; old Render Scale sets live 10 frames; inject earlier, fixed scales.
- **Failed merges**: Viewer break reason: `NonRasterPass` (Bloom, DoF, STP), `TargetSizeMismatch` (half res), `NextPassReadsTexture` (any sampling pass). Device A/B: Disable Pass Merging.
- **On-tile fallback**: pass `On Tile Post Processing (sampling fallback)` = Tile-Only off; MSAA 8x or unsupported shader skip it (error); validation only in Editor, Debug.
- **[mobile] Bandwidth bound**: Mali `MaliExtBusRdBy`/`WrBy`, stalls above 10%; AGI GMEM loads/stores per pass; Xcode load/store actions; fewer, narrower intermediates, lower Render Scale.
- **Compute sync**: Viewer fence bar, PIX timing, Nsight GPU Trace, RGP barriers; custom `EnableAsyncCompute(true)` (URP has none); batch async work or keep it on graphics.
- **Stacking cost**: several `UberPostProcess` per frame; post on several cameras; only on the last.
- **Ghosting**: inputs first: [temporal AA](temporal-aa-upscaling.md).
- **Stalls and hitches**: `ReadPixels`, `GetData`, `WaitAllRequests` (not URP post); `AsyncGPUReadback` 2-3 frames later. First-use `Shader.CreateGPUProgram`: warm via `GraphicsStateCollection`; Strip Unused Post Processing Variants drops effects enabled only at runtime.
- **Inactive effects run**: intensity 0.001 costs full; Tonemapping not None, Curves, DoF not Off stay active; Full Screen Pass has no gate; an empty Volume still runs LUT and Uber; set 0 or Off, gate custom passes before `EnqueuePass`.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/render-pipelines/universal-render-pipeline/customizing-urp/render-graph/viewer-reference, https://learn.microsoft.com/en-us/windows/win32/direct3dtools/pix/articles/timing-captures/pix-timing-captures, com.unity.render-pipelines.universal@17.7.0 Runtime/URPProfilingSamplers.cs, com.unity.render-pipelines.core@17.7.0 Runtime/RenderGraph/Compiler/PassesData.cs
