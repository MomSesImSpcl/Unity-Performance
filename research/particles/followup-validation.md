# Particle follow-up validation

Unity **6000.7.1f1**, graphics packages **17.7.0**, Windows x64, D3D12, GTX 1080 Ti (about 11 GB VRAM), i7-5930K (12 logical cores), about 32 GB RAM. This pass uses the Windows PC selected by the user. Work stays on `knowledge/particle-authoring`; no merge to main.

Verified project configuration: Built-in uses **Gamma**, URP/HDRP/URP2D use **Linear**. Pipeline captures therefore do not establish equal color/exposure across pipelines. The preparation script explicitly reproduces these settings.

The [original harness](validation/README.md) and selected [evidence](validation/evidence/) make the scope reviewable. The harness is a disposable research fixture, not a production VFX package or an automatically loaded plugin category. No third-party art, prefab, graph, adapter implementation or Unity package is redistributed.

## Executed scope

| Check | Result and boundary |
| --- | --- |
| Built-in, URP 17.7, HDRP 17.7 | 25 original family fixtures rendered at two times in each pipeline; shader error checks, scene creation Undo and same-path prefab rerun passed |
| Native gameplay lifecycle | Built-in Windows Mono Player: movement spaces, natural completion, delayed child, callback, trail geometry/tail, 0.25/1/4 uniform scale, clear/replay, scaled/unscaled pause and offscreen cancellation |
| Real pool | `ObjectPool` with `maxSize=2` permitted 3 active objects and retained 2 after release; a separate `CountActive` policy gates new spawns |
| URP 2D Renderer | Actual SpriteRenderers with unlit 2D material: foreground green sprite rendered over red; not merely sorting-property assignment |
| Canvas adapter | uGUI 2.7.0 + pinned MIT UI Particle 4.15.1, World Space Canvas: ten UI Images reached a counter, native simulation and 80 baked mesh vertices; actual cyan adapter pixels visible |
| RectMask2D | Diagnostic image crosses the mask edge: 63 sampled magenta pixels inside, zero outside; actual rendered assertion |
| VFX Graph | Installed official 17.7 Simple_Loop template executed in URP2D, 64 live particles and visible output in the inspected capture. This does not test arbitrary graphs, GPU events or HDRP graph outputs |
| Windows timing | See measurement results below; SRP recipe performance is not measured by this pass |

The integration scene uses a World Space Canvas because the explicit camera render request did not capture the Screen Space Camera Canvas. Other Canvas modes and layout/resolution changes are not accepted by this test. The 25-family contact sheets' UI collection is a separate world-space sphere proxy; it is not Canvas evidence.

## Images and visual limits

Contact sheets: [Built-in early](validation/evidence/Builtin-early.png), [Built-in late](validation/evidence/Builtin-late.png), [URP early](validation/evidence/URP-early.png), [URP late](validation/evidence/URP-late.png), [HDRP early](validation/evidence/HDRP-early.png), [HDRP late](validation/evidence/HDRP-late.png). [Canvas/2D/GPU capture](validation/evidence/integration.png), [mid-flight UI](validation/evidence/integration-midflight.png).

Read left-to-right, top-to-bottom: campfire, smoke/exhaust, explosion, rain, waterfall; liquids, snow/weather, ambient, ground contact, muzzle/impact; sword slash, projectile, healing, portal, lightning; beams, shields, disintegration, cosmic, confetti; fireworks, rewards, card reveal, UI collection, pixel 2D.

These are stylized mechanism fixtures with original generated masks/meshes and an unlit shader. They show layering, scrolling, erosion, rim shading and motion. They do not reproduce every recipe feature or supply realistic production art. Sparse motes/short flashes are tiny or absent at some sampled times; ring UVs visibly fade at the seam. There is no acceptance of collision against a complete environment, lit smoke, scene refraction, six-way lighting, every art style or production visual quality. **Production presets visually accepted: zero.** Changed-pixel counts detect capture content; they are not artistic acceptance scores.

## Lifecycle observations

The [record](validation/evidence/lifecycle.txt) separates assertions from observations. A delayed child extended the root hierarchy; the root callback count was zero while the child was alive and arrived after completion in this fixture. Do not generalize an earlier callback expectation or use one callback to prove unrelated siblings are done.

`Die With Particles=false` produced surviving trail geometry after head lifetimes expired. `GetParticles` still returned four expired records and `IsAlive(true)` remained true with 352 baked trail vertices in the final precheck. At the later checkpoint both records and geometry drained. Raw `particleCount` therefore did not count only living heads. The 4× scale probe required raising the renderer's screen-size cap; otherwise baked width was clamped to 3.3 instead of 4.

The offscreen finite system configured as Pause completed in this explicit-render harness; cancellation/clear passed. This does not establish automatic display-camera offscreen pause/catch-up behavior. Test that scheduling in the actual game before relying on wall-clock pool completion. Twenty reset/replay cycles and a separate active pool cap were tested; arbitrary prefab graphs/host destruction paths are not exhaustively covered.

## Windows measurement

Both runs exited 0 after all 36 windows and their native lifecycle gates. Raw results: [Development](validation/evidence/performance-development.json), [non-development](validation/evidence/performance-release.json). Selected real Player warm-up frames: [campfire](validation/evidence/player-campfire.png), [portal](validation/evidence/player-portal.png), [fireworks](validation/evidence/player-fireworks.png).

| Build | Worst window p95 | Largest sampled frame | Frames over 16.667 ms / 12960 | Peak System Used Memory |
| --- | --- | --- | --- | --- |
| Development Mono | 8.846 ms | 19.431 ms | 3 | 407.7 MiB |
| Non-development Mono | 8.836 ms | 24.258 ms | 2 | 374.0 MiB |

All windows' p95 met the 60 Hz reference, but isolated frames exceeded it: this is **not zero-hitch acceptance**. The captures do not attribute those spikes to particles or prove a speedup. Development recorded 0 B/frame in all 35 non-baseline effect windows; the inactive baseline recorded 48 B total (0.133 B/frame mean), unattributed. The non-development GC counter and both builds' GPU timing counters were unavailable (-1), not zero. No claim of release zero-GC or isolated GPU effect cost is made.

Method: Built-in Windows x64 Mono, one active fixture, explicit 960×640 camera render target, vSync off, target frame rate 120. Hidden windows did not automatically render, so the harness explicitly renders once per frame. This measures offscreen Player frame cadence, not display latency or a complete game. One inactive-fixtures baseline plus 25 families at emission factor 0.4, and the first five families at factors 1 and 2: **36 windows per build**, each with 120 warm-up frames and 360 recorded frames. Tier changes scale continuous emission only; burst counts, materials and capacities are unchanged. Finite effects restart every three seconds, including inactive tail gaps; there is no overlapping-burst stress case.

Warm-up screenshots, setup, serialization and row-boundary allocation are outside recorded windows. The 120 FPS cap imposes an approximately 8.33 ms floor; do not subtract the inactive baseline to infer isolated particle cost or claim hardware maximum throughput. FrameTimingManager GPU values of -1 mean unavailable. System Used Memory is the recorded process counter, not GPU memory or Android PSS. Development and non-development configurations are separate; neither is an IL2CPP shipping-game acceptance run. No optimization speedup is claimed.

The memory peak covers recorded windows, not startup. [Configuration snapshot](validation/evidence/configuration.json) records the package/device scope; no full machine logs or credentials are published.

The 60 Hz reference is 16.667 ms for the whole frame. Report p95 and frames over that value; it is not a user-agreed budget for an unspecified game. Thermals/current draw and long-duration stability were not measured.

## Source and repository checks

The [inventory](source-inventory.json) now has 235 URL entries: 119 inspected relevant sections, 65 catalogs, 18 partial pages, 6 blocked, 20 superseded/duplicates, 6 unavailable and 1 tree-only sample. All 126 original brief URLs remain represented. Eight videos supplied no caption text; settings are not inferred from titles or embedded media. [Scoped source notes](sources.md) retain revisions and limits.

This follow-up expands five existing technical topics (texture bake contract, VFX compute data, periodic masks, burning mesh overlay, native trail records) and corrects one core pooling rule. It adds no automatically loaded category, runtime dependency, new size allowance or weakened preservation check. The original 60-topic expansion and 459-topic repository structure remain.

Final checks passed: repository validator (**459 topics, 1380 preserved lines, 10 dropped navigation lines, no errors**); evidence consistency (**25 families × 3 pipelines, 17 lifecycle assertions, 8 integration assertions, 72 timed windows**); all local research Markdown links; all 212 baseline source URLs retained within 235 unique entries; `git diff --check`. Helper implementation/build output is unchanged; its earlier seven-test baseline is recorded in [coverage](coverage.md), not rerun as an unrelated code change.

## Mobile/XR boundary

No mobile or XR device was tested. Nominal whole-frame intervals are 33.33/16.67 ms at mobile 30/60 Hz and 13.89/11.11/8.33 ms at XR 72/90/120 Hz; these are arithmetic intervals, not particle allowances. Choose actual target devices, rendering resolution, simultaneous effects and budgets before acceptance. Measure thermals, memory, bandwidth, overdraw and stereo/render-scale behavior on device. VFX Graph additionally needs supported compute/SSBO/API/renderer features (no OpenGL ES); keep a compatible Shuriken/mesh fallback.

Remaining project-specific acceptance includes production art/style, automatic camera culling, additional Canvas modes/layout changes, scene collisions/lighting/depth features, complex GPU graphs, SRP Player timing and IL2CPP/platform builds. These limits are preserved in the knowledge guidance rather than converted into universal presets.
