# Post-processing review checklist

Open when: reviewing any post-processing or full-screen work, before opening the detailed topics.

All topics: [INDEX](INDEX.md). Shader code: [shader checklist](../shaders/shader-review-checklist.md).

Review in order: an earlier step can make a later one moot. Each finding names its step, bottleneck and verification.

1. **GPU-bound, and post is the cost**: confirm the frame is GPU-bound ([CPU vs GPU](../measurement/cpu-vs-gpu-bound.md); URP Display Stats calls it GPU-bound above 80% of frame time). Bound the chain by switching post off in the Rendering Debugger; measure in a Release player on the device. [Diagnosis](postfx-diagnosis.md)
2. **Which passes run, on which cameras**: Render Graph Viewer per camera against the Volume values: the baseline LUT bake and UberPost, effects left at tiny values, unexpected Copy Color, Copy Depth or prepasses, FinalPost and Final Blit, post repeated on stacked, UI or reflection cameras. [URP pipeline](urp-post-pipeline.md), [architecture](postfx-architecture.md)
3. **Bandwidth**: full-screen passes x resolution x bytes per pixel; load and store actions, merges and break reasons, `WriteAll` on full writes, memoryless targets; on tile GPUs, per-pixel work kept on tile. [Bandwidth math](bandwidth-math.md), [tile passes](../shaders/gpu-tile-based.md)
4. **Resolution**: which passes run at render and which at output resolution (everything after a temporal upscaler); blurs, AO and DoF at half or quarter resolution with a matching upsample. [Temporal, upscaling](temporal-aa-upscaling.md), [reduced resolution](bilateral-upsampling.md), [filters](downsample-upsample-filters.md)
5. **Formats**: intermediates no wider than the content needs (HDR Precision, alpha output, single-channel masks) and in formats the GPU compresses. [Formats](intermediate-formats.md)
6. **Fusion and pass type**: per-pixel effects in one pass (UberPost or one custom pass), no copy back, raster or compute chosen per GPU. [Per-pixel effects](per-pixel-effects.md), [compute](postfx-compute.md), [custom effects](custom-postfx-render-graph.md)
7. **Each effect's algorithm**: taps, iterations, quality settings, or a cheaper method with the same look. [Bloom](bloom.md), [Gaussian](separable-gaussian.md), [DoF, motion blur](dof-motion-blur.md), [screen-space](screen-space-effects.md), [background blur](blur-backgrounds-ui.md), [grading](color-grading-tonemapping.md)
8. **Temporal stability and correctness**: history reset on camera cuts and reallocation, motion vectors on every moving object, ghosting and flicker, NaN sources, partial writes after don't-care, HDR-output conversion after post. [Temporal](temporal-aa-upscaling.md), [custom effects](custom-postfx-render-graph.md)
9. **CPU side**: Volume count and update mode, custom passes gated before enqueue, idempotent features, runtime keywords present in the build and warmed. [CPU side](postfx-cpu-side.md)
10. **Platform**: check each shipping GPU class (tile-based, integrated, desktop, XR, web). [Platforms](postfx-platforms.md)
11. **Measurement**: per-pass GPU time, A/B on the device with fixed clocks beside an image diff; on mobile also a sustained run for thermal throttling. [Diagnosis](postfx-diagnosis.md), [verification](../shaders/shader-verification.md)

Sources: https://developer.android.com/games/optimize/adpf/thermal, com.unity.render-pipelines.core@17.7.0 Runtime/Debugging/FrameTiming/FrameTimeBottleneck.cs, com.unity.render-pipelines.universal@17.7.0 Runtime/Debug/DebugDisplaySettingsRendering.cs
