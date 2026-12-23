# Compatibility and research limits

Target Unity 6000.7.1f1 / graphics 17.7; generally useful across games and art styles. The 60 topics are construction/configuration knowledge, not 60 production presets or a claim that every listed effect was rendered.

| Area | Evidence / boundary |
| --- | --- |
| URP Universal Renderer | Real camera exposure/vignette, custom Volume-controlled pre-post Render Graph and Color Lookup rendered. Main finite scene uses orthographic projection and simple original quads; no full 3D depth/lighting scene acceptance |
| URP 2D Renderer | Actual SpriteRenderer, orthographic camera, neutral/desaturated output rendered after enabling renderer post data. No claim for 2D depth/motion/SSR/arbitrary custom feature support or pixel-perfect camera acceptance |
| Volume system | Effective stack checks for clone isolation, local priority/weight, overrideState and camera mask. Not all parameter interpolation classes/default-refresh/overlap product behavior executed |
| Custom template | Original shader/feature/component compiled and actual neutral/grayscale/restored output checked, including repeated Create. Scope one final Base Game camera, pre-post; no stack, Scene View, HDR-output-after-post or compatibility-mode acceptance |
| LUT | In-memory identity/color-swap strip through actual Color Lookup plus size rejection; no PNG reimport/external grading application/color-profile workflow or HDR display calibration test |
| Official Graphs | Five selected default variants/passes compiled and structures inspected; no sample visual acceptance/all-keyword/all-API claim. Two external structures only, no import |
| Compute | All 247 pixels of a 19x13 isolated 2D grayscale kernel checked, including HDR-valued input/alpha. No complete camera/viewport/XR array compute pipeline acceptance |
| Pixel/shockwave/dither/history | Isolated GPU image math and known feedback/reset sequence. Not full per-camera reprojection/history manager, scene-aware world wave, codec datamosh or temporal denoiser acceptance |
| Cinematic/material/environment/vision styles | Detailed recipes/inputs/controls, with approximations labeled. No production art/physical film/sensor/atmosphere reference validation |
| UI/camera stacks | Construction/ownership guidance and existing source-backed integration; no new native panel/Canvas/camera-stack/capture transition/Frame Debugger acceptance |
| HDRP/Built-In/custom SRP | Appropriate distinct paths/documentation guidance; no new native projects or examples run for these pipelines in this task |
| Devices/APIs | This Windows PC, GTX 1080 Ti, D3D12 only. No mobile/XR/console/Metal/Vulkan/WebGPU runtime acceptance, HDR monitor calibration or performance budget/speedup claim |
| Player | Editor batch probes; no new Player build, stripping/variant warm-up, GPU benchmark or sustained-device test in this task |

All 60 brief URLs are cataloged; 42 non-GitHub written locators include 40 retrieved (7 prior-cache reuse), 1 blocked and 1 unavailable. Selected text/controls are distinguished from retrieval; additional child pages and four pinned studies are scoped in [sources](sources.md). Uninspected homepages/repos, actual paper implementations and advanced temporal/physical sensor models remain research leads.

Two first-failure increments were fixed before extending native checks: scene creation unloaded unattached generated LUT textures (move generation after that boundary); bare Renderer2DData omitted post data (enable the same versioned Editor setting). Neither failure was hidden by weaker changed-pixel assertions or treated as an engine bug.

Use the [validation contract](../../knowledge/post-processing-authoring/validation.md) with actual artwork, camera stack, output pipeline, build and target devices before production acceptance. The absence of a test is not a claim that a feature is unsupported.
