# Compatibility and remaining gaps

The knowledge is intended for all kinds of games and art styles. Targeting Unity 6000.7.1f1 / graphics packages 17.7 does not make every technique available in every renderer/API/device. Distinguish transferable math, supported target integration and measured native behavior.

This table describes the first native checks. Later, the templates and 37 recipe scenes were rendered and looked at in URP, including cards, water, sprites, uGUI and full-screen looks: [validation](validation.md).

| Area | Evidence / practical boundary |
| --- | --- |
| URP/HDRP basic shader | Original unlit gradient imported/rendered through both pipelines, Windows D3D12; not full Lit/pass/variant coverage |
| Shader Graph samples | 13 selected local graph/subgraph structures across 11 sets; 11 Graph default variants/passes compiled, 2 Sub Graph imports; not all sample assets |
| Cards | Foil phase, protected region, clip boundary and rounded math tested in original fixtures; no production artwork/text/card-deck acceptance |
| Sprite/atlas | Point-filtered, rectangular unrotated atlas isolation/outline fixture; actual SpriteRenderer, tight/rotated packing, atlas rebuild, SpriteMask, 2D Renderer and pixel-camera acceptance remain open |
| uGUI | Actual Screen Space Camera Image using 17.7 Simple Button sample: tint, RectMask2D, CanvasGroup fade tested. Overlay/world-space, stencil Mask/nesting, layout changes, text/TMP and all card-host variants untested |
| UI Toolkit | 6.7 docs/binding code and sample default compilation inspected; panel/filter rendering, text branches, detach/repaint/resize runtime acceptance untested |
| Materials | PBR conventions and specialized model choices documented; no calibrated conductor/skin/cloth/hair/eye/gem reference scene or physical transport validation |
| Water/environment | Reconstructible appearance/math and installed water/terrain sample compilation; no ocean/atmosphere/volume/terrain-painting production acceptance |
| Fullscreen | Existing integration reused, neighbor/source math inspected; no new renderer feature implementation, Frame Debugger session, temporal reconstruction or screen-edge scene acceptance |
| Compute | Exact documented gradient kernel ran at 19x13, every pixel checked; no numerical stability claim for reaction-diffusion, wave or fluid solvers |
| Native platforms | This Windows PC, NVIDIA GTX 1080 Ti, D3D12 only. No mobile, console, Vulkan, Metal, WebGPU or XR runtime acceptance; no device frame-time budgets/speedups claimed |
| Built-In | Version-specific pipeline differences documented; no new Built-In native probe |
| Graph format | Read-only concatenated-JSON study; not a supported arbitrary JSON graph generator. Actual import/compile is required after generation/editing |
| Source catalog | 190 brief URLs cataloged; 121 non-GitHub fetch attempts include homepages/channel/redirect locators. 24 cached pages have selected-text review; 6 pinned third-party studies. Uninspected catalog entries remain research leads |

Four brief sources returned HTTP 403 (Unity forum UGUI announcement, ShaderToy, Real-Time Rendering, ArtStation); Scratchapixel fetch failed and the Acegikmo channel locator returned 404. See exact URLs/statuses in [inventory](sources.md). Videos were not viewed. Other HTTP-200 redirects/landing pages are retrieval only, not a bypass or full-content review. Additional cited URLs are recorded without claiming separate web inspection.

No external shader, graph, texture, model or sample source assets were copied into the library. Third-party repository license metadata is recorded at pinned revisions; it does not license every asset. Unknown-license examples are studies only. Unity-installed sample assets remain in the disposable local probe, under the package's Unity Companion License.

Production acceptance should use the actual artwork, renderer, passes, scene/camera stack and shipping devices with [the validation contract](../../knowledge/shader-authoring/validation.md). Fix observed failures before adding richer mechanisms. These limits are evidence boundaries, not claims that untested features are unsupported.
