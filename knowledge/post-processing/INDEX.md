# Post-processing and full-screen effects

Designing, writing, reviewing or optimizing post effects for Unity 6.7 (URP first). Confirm the frame is GPU-bound first ([CPU vs GPU bound](../measurement/cpu-vs-gpu-bound.md)); URP settings: [Post-processing](../rendering-engine/post-processing.md). Open only the topics that match the task.

- [Review checklist](postfx-review-checklist.md): ordered steps, a topic each
- [Architecture](postfx-architecture.md): triangle, fusion vs merging, targets, cameras
- [URP post pipeline](urp-post-pipeline.md): pass order, Uber, what always runs
- [Custom effects](custom-postfx-render-graph.md): Volume gating, Render Graph, Full Screen Pass
- [CPU side](postfx-cpu-side.md): Volume cost, materials, keywords, warm-up
- [Bandwidth math](bandwidth-math.md): bytes per pass, resolutions, stereo
- [Intermediate formats](intermediate-formats.md): HDR, packed, single-channel
- [Separable Gaussian](separable-gaussian.md): bilinear pairing, weights
- [Downsample, upsample](downsample-upsample-filters.md): box, 13-tap, Kawase, dual, SPD
- [Half resolution](bilateral-upsampling.md): depth-aware upsampling
- [Compute or fragment](postfx-compute.md): per vendor, tiles, groupshared
- [Bloom](bloom.md): URP filters, mobile and custom recipes
- [Backgrounds, UI, directional blur](blur-backgrounds-ui.md): caching, radial, zoom, haze
- [DoF, motion blur](dof-motion-blur.md): CoC, tiles, sample counts
- [Per-pixel effects](per-pixel-effects.md): vignette, grain, CA, retro, fusion
- [Screen-space effects](screen-space-effects.md): AO, SSR, shadows, fog, outlines
- [Temporal AA, upscaling](temporal-aa-upscaling.md): FXAA, SMAA, TAA, history, ghosting
- [Color grading, tone mapping](color-grading-tonemapping.md): LUT, exposure, banding
- [Platforms](postfx-platforms.md): desktop, mobile tilers, XR, web, 2D
- [Diagnosis](postfx-diagnosis.md): symptoms, markers, tools, fixes

[Creation/use](../post-processing-authoring/INDEX.md): visual goals, Volumes, recipes and style design.
