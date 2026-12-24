# Native validation and benchmark acceptance

## Environment and accepted scope

Windows PC: Intel i7-5930K, NVIDIA GTX 1080 Ti, D3D12 feature level 12.1, driver 32.0.15.7640; High performance power plan observed. Unity 6000.7.1f1 / URP-Core 17.7.0. Disposable project outside the repository. No user Unity project changed.

- Preparation created four renderer-path assets and selected CoreCLR successfully.
- Original 1280×720 linear, MSAA 1, VSync off CoreCLR Development player compiled and built successfully, including all four quality-referenced paths. The first build was 205,480,350 bytes and 218.2 seconds; this is a build result, not a runtime benchmark.
- Initial batch/windowed hidden runs returned no usable combined timing samples. An instrumented rebuild attached CPU/GPU counters: a batch diagnostic reported one latest record, CPU main 0.1813 ms, render 0 ms, GPU 0 ms; windowed reported CPU main 0.4209 ms, render/GPU 0 ms. Those are diagnostic readings, not accepted lighting costs. No screenshots were produced. Both instrumented runs reached the finite timing timeout; the windowed retry had the split-jobs graphics mode. No whole-frame means, ratios or rankings are accepted.
- Explicit off-screen camera/scalar checks passed on the same D3D12 GPU in the Editor. Main, point and spot neutral-versus-hard captures have more than 100 darker pixels and nonempty baseline energy. All eight captures were viewed: main none/hard 1-cascade/hard 4-cascade/soft High, point none/hard, spot none/hard. They are raw linear captures (dim when displayed without a display transform), useful for bounded visibility/edge checks, not calibrated art-direction comparisons. All eight original PCSS-penumbra/variance/guard scalar GPU results match analytic expectations. This is native functional/visual evidence, not Player performance acceptance or complete PCSS/MSM/cascade-stability validation.

## Reproducible matrix and data contract

[Original fixtures](validation/README.md) define 37 configurations, each intended for 120 warm-up frames and 240 unique positive timing records, two repeats in opposite orders (74 blocks). Fixed scene: 256 cubes, one ground plane, fixed camera/material, one main directional light and a pool of up to 64 local lights. Build includes Forward, Deferred, Forward+ and Deferred+ in enum order. No post-processing.

| Question | Controlled change | Result |
| --- | --- | --- |
| Architecture and light count | Four paths × zero/8/64 lights; sparse/dense ranges | Compiled; runtime timing unmeasured |
| Shadowed versus unshadowed | Four local points or spots; none/hard | Compiled; runtime timing unmeasured |
| Point versus spot | Same source positions/count, cone/type changes | Compiled; different illumination/face coverage; timing unmeasured |
| Soft quality | Low/Medium/High per-light setting | Compiled; timing and equal-quality acceptance unmeasured |
| Cascades | 1/2/4 at fixed 2048 main atlas | Compiled; timing unmeasured |
| Main resolution | 512/1024/2048/4096, two cascades | Compiled; timing unmeasured |
| Caster work | Same visible boxes, shadow casting on/off | Compiled; timing unmeasured; complex/proxy LOD sweep remains procedural |
| Screen-space shadow resolve | Duplicate equivalent renderer with feature on/off | Procedure only; no native timing |
| Reflection strategies | Fixed probe: Every Frame, completed scripted/sliced captures, baked baseline | Procedure only; no native timing |
| 2D batches | Same sprites: shared/different layer light sets, styles, normal/shadow toggles | Procedure only; no native timing |

The fixture rejects missing/zero GPU timings and duplicate engine timestamps rather than substituting CPU frame-loop time. Raw samples are stored per block and summaries separate CPU main, CPU render and GPU. Whole-frame draw/triangle counters don't attribute shadow-only work. The original source includes an early diagnostic, bounded timeout and screenshot transition delay; it is a reproducible research fixture, not a production lighting system.

## On-device timing procedure

Run the player with an actively rendering target and inspect a capture before accepting timings. Check FrameTimingManager capability/positive unique GPU results, counter validity, target dimensions, actual renderer fallback and nonempty output. If the hidden execution environment suppresses rendering, use a supported interactive/device run; do not treat zeros as a fast renderer. Keep this failure record until a successful run provides new evidence.

Keep camera/content/materials/API/backend/AA/scale/shadow settings fixed except the named variable. Warm shader/pipeline changes and exclude file writes/captures/configuration from sample windows. Repeat independent runs in reversed/randomized orders; retain distributions, median/p95, drift and clock/thermal state. Use profiler/captures to attribute total-frame changes to culling, list completion/upload, caster draws, receiver shading and load/store work. Pair toggles with visual references; Forward dropping lights, changing cone coverage, turning off casters and lowering resolution are quality changes, not equal-quality wins.

For proxies, hold receiver/camera/light transforms constant and compare complex caster versus matching silhouette proxy, tracking both CPU submissions and GPU vertices/alpha work. For screen shadows, include depth/prepass, resolve and retained main map. Reflection runs log completed render IDs, faces/filtering and peak memory; don't overlap unbounded requests. 2D runs inspect Light Batching Debugger and 2D Graphics texture/pass/per-object counters, not only total FPS.

Mobile/XR/Metal/other GPU APIs, thermal/power/bandwidth/occupancy counters, RT hardware, bake timings, APV streaming/scenario transitions, production cache/filter integration, many-light gameplay traversals and Player image acceptance remain unmeasured. Existing repository measurements retain their original scope; theoretical scaling/sample/byte arithmetic is labeled separately.
