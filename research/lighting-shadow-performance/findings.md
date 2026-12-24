# Lighting and shadow findings

Target: Unity 6000.7.1f1 (`d6f3d73be958`), installed URP/Core 17.7.0. [Source bytes](source-code.json), [source catalog/review scopes](sources.json), [native checks and benchmark limits](benchmarks.md). Documentation/source verification does not imply a native speedup.

## Architecture and assignment

URP has Forward, Forward+, Deferred and Deferred+ in the installed enum. Forward's per-object cap and the per-camera configuration caps are distinct. Forward+ and Deferred+ share the clustered light loop. ForwardLights schedules CPU jobs for min/max depth ranges, Z bins, tile ranges and expansion; it completes and uploads those results. A generic GPU clustered-shading paper is therefore not a description of URP's implementation. Source markers are Forward+ Setup, Forward+ Complete, Forward+ Upload and Setup Light Constants.

The public light-limit page describes broad desktop/mobile limits; installed UniversalRenderPipeline additionally selects the mobile-sized cap for desktop OpenGL Core, GLES and WebGPU. A stock per-object cap removal does not remove all capacity limits. Forward+ ignores the asset's main/additional light modes and per-object limit. Raising configuration limits changes buffer/variant/setup pressure, not just artistic capacity.

Deferred's G-buffer can trade repeated material/light work for bandwidth; forward-only materials/transparency and camera fallback still matter. A lower Forward cost caused by omitted lights isn't an equal-quality comparison. Rendering Layers can reject contribution without eliminating list construction, atlas slices or every caster draw. Cookies add texture/atlas work and approximate static projected occlusion; they are not free lights.

## Atlas, cascades and caster work

AdditionalLightsShadowAtlasLayout sorts requested size, hard/soft state, camera distance and light/slice indices. Its scale estimate, minimum useful hard/soft sizes, platform slice cap, whole-light removal and square-subdivision packing are more precise than the old “all shadows shrink” summary. One point requests six slices; one spot one. Equal-tier grid capacity is an example, not a general mixed-tier allocation formula.

Cascade count repeats caster work and partitions the available atlas. PSSM's log/uniform split blend and stable extent/texel snapping explain distribution and shimmer; URP's normalized split controls are not an automatic custom PSSM/SDSM implementation. SDSM adds receiver-depth reduction and synchronization/latency decisions. Off-screen casters remain relevant to visible receivers. Proxy/LOD savings must include extra renderer/submission cost and preserve deformation/contact.

Constant/slope/normal and receiver-plane bias solve different finite-resolution errors. Receiver-plane derivatives can become degenerate; a bilinear comparison instruction cannot independently bias its four underlying comparisons. Pancaking retains light-near casters but large crossing triangles can distort. Lower distance/tighter depth range can improve quality before adding bits or resolution.

## Filtering mathematics and bandwidth

PCF filters comparisons, not depth. Installed Low/Medium/High soft helpers use 4/9/16 comparison instructions; the tent footprints are 5×5 and 7×7 for Medium/High. The runtime-quality implementation uses corresponding 3×3/4×4 fetch grids. These counts exclude atlas generation, light/cascade selection, texture-cache behavior and additional lights; a hardware bilinear comparison can involve multiple texels.

The PCSS paper's algorithm searches raw depth, estimates blocker distance, and applies variable PCF. Its distance/projection assumptions and raw-readable depth are essential. Guard zero blocker count before division; the paper's sample performs the average division before its later no-blocker return. The new scalar example guards its denominator and is original; it isn't a complete port of that sample. A fixed B/F sample budget is an experiment, not a recommended universal quality setting. Historical D3D9/10 format claims are not current Unity capability guarantees.

VSM stores first/second moments and uses a one-sided variance bound, with inevitable bleeding/precision limits. ESM's exponential estimate, EVSM's warped moments and MSM's four-moment reconstruction move cost into storage/preprocessing and reconstruction. Filtered lookup count excludes producer/blur/mip work. FP16 EVSM must keep squared moments representable. MJP's 2016 correction invalidates the earlier unfair EVSM16 comparison. The MSM landing page's two errata and supplementary conditioning/quantization/solver structure were reviewed; the main PDF extraction failed, so it isn't claimed as fully read. No third-party solver is copied.

## Caching and visibility histories

Installed URP has `useCachedShadowMap`, but its assignment is tied to XR quad-view inner-pass reuse. This does not expose a general On Demand cross-frame static-light cache. A proposed URP cache needs persistent resources, atlas identity, complete dirty/invalidation rules, removal clears, filter borders and stale-quality bounds. HDRP facilities and Unreal virtual pages are separate architectures. Static/dynamic depth composition must preserve nearest-depth semantics; multiplying separately filtered visibility is not generally equivalent.

URP Screen Space Shadows still uses the main shadow map, with a depth input/prepass, resolve and extra texture. Opaque receivers consume the screen result; transparent receivers sample maps. It isn't screen-space ray-marched contact shadows. Contact rays miss off-screen/hidden geometry. Temporal filtering needs caster/light/atlas invalidation as well as receiver motion/depth; unchanged receivers can acquire changed shadows.

Irregular Z buffers, virtual pages and ray-traced/hybrid shadows remain custom architecture research. The compact topics explain adoption costs and verification; no complete Unity integration, device speedup or production readiness is asserted. ReSTIR/RTXDI and generic GPU light-list algorithms are similarly separate from stock URP.

## Lightmaps, probes and GI

Memory equations are format arithmetic, not measured allocations. Include directional/Shadowmask maps, mip/block rounding, streaming/set-transition overlap and alignment. Texel-density changes scale area, but packed atlas count changes discretely. Bake trace samples, denoising, acceleration data and peak memory are separate from runtime resident maps. Compute Light Baker's emulated-RT path can be slower than Progressive GPU; backend deprecation doesn't prove a speed ranking.

APV costs depend on bricks/pools/coefficient sets, validity/leak data, scenarios and residency. Its Quality leak reduction samples one to three times; Performance once. Scenario cell budgets smooth processing at a latency/data cost. Legacy probe topology updates retain the existing measured sync/async results. SH is diffuse low-frequency representation; it isn't sharp specular visibility.

Surface Cache GI replaces opaque baked/APV indirect and has tracing and screen-filter halves. Its requirements, custom GIParams/positionSS contract and known limitations are retained. The existing Mono Development GPU/memory/toggle findings are unchanged and remain qualified by their original configuration. No new estimate supersedes those measurements.

Realtime reflection capture, filtering and receiver sampling need separate budgets. Returned capture IDs/completion protect scheduling; slicing lowers per-frame concentration but can mix times across faces. Cubemap byte equations exclude buffering/filter/depth overhead. DDGI/voxel/screen GI/radiance caches move work and error differently; AO sources do not establish full GI.

## 2D and hardware

The 2D batch equivalence rule applies to relevant light/caster sets across sorting layers. Blend styles and group count multiply texture work. Normal/shadow/light attachments can differ; inspect actual extents. Composite grouping and custom materials aren't automatic draw-count savings. Enhanced shadow geometry is a project-wide rebuild boundary. The 2D profiler provides per-object draw counts and per-pass/texture statistics; no new native 2D timing is claimed.

Tile GPUs, depth compression, early depth, comparison hardware, occupancy and thermal behavior need target evidence. Vendor tool landing pages or inaccessible ARM shells aren't proof of a bandwidth/energy claim. This PC cannot establish mobile/XR/Metal performance or hardware ray-tracing costs. Tool/source availability and unused starting references are explicitly cataloged.
