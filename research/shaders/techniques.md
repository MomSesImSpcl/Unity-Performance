# Techniques: map of every finding

One row per finding in `findings/`. Evidence levels and Unity 6.7 status: see [README.md](README.md) and the finding
(`n/a` = hardware fact or method). Files are in `knowledge/shaders/`. The mapping names where a finding belongs; it
does not check that every detail is in that file. `hlsl-precision.md`, `hlsl-arithmetic.md`,
`hlsl-control-flow.md` and `shader-correctness.md` were still being written, so their rows are placed by topic only.

## U67

| ID | Technique | Evidence | Unity 6.7 | Knowledge file |
| :- | :- | :- | :- | :- |
| U67-F01 | Unity 6.7 compiles each graphics API through a different toolchain | E1 | available | unity-shader-compatibility.md |
| U67-F02 | DXC is production-supported only for Direct3D 12 on Windows; Vulkan and Metal DXC is experimental | E1 | available | unity-shader-compatibility.md |
| U67-F03 | `#pragma target` stops at 5.0; there is no `#pragma target 6.x` in Unity 6.7 | E1 | available | unity-shader-compatibility.md |
| U67-F04 | `#pragma require` keywords in Unity 6.7, including SM6-class ones | E1 | available | unity-shader-compatibility.md |
| U67-F05 | Native 16-bit and wave ops use predefined multi_compile keywords that force DXC and pick the variant at runtime | E1, E4-source | available | unity-shader-compatibility.md, wave-intrinsics.md |
| U67-F06 | `half` is 32-bit on desktop by default; Shader Precision Model Uniform maps it to `min16float` | E1, E4-source | available | hlsl-precision.md |
| U67-F07 | Core RP limits wave operations to the compute stage and ships a portable fallback | E4-source | available | wave-intrinsics.md |
| U67-F08 | Unity's own STP keeps native 16-bit but disabled wave reductions after platform problems | E4-source | available | wave-intrinsics.md |
| U67-F09 | Async compute is implemented only for Direct3D 12 among desktop and mobile APIs | E1 | available | compute-dispatch.md, unity-shader-features.md |
| U67-F10 | GraphicsFence synchronizes queues, not CPU and GPU; it needs async compute to be readable | E1 | available | unity-shader-features.md, compute-dispatch.md |
| U67-F11 | GraphicsBuffer usage and target flags decide memory placement and legal shader access | E1 | available | gpu-memory-layout.md |
| U67-F12 | ComputeBuffer modes and AsyncGPUReadback: what each guarantees | E1 | available | gpu-memory-layout.md, compute-dispatch.md |
| U67-F13 | GraphicsStateCollection is the PSO prewarm path in 6.7, with limits worth knowing | E1 | available | not placed: fix candidate for rendering-engine/startup-scene-transitions.md |
| U67-F14 | Keyword types in 6.7: dynamic_branch, shader_feature, multi_compile; local, global and stage scopes | E1 | available | hlsl-control-flow.md |
| U67-F15 | SRP Batcher, DOTS instancing and GPU Resident Drawer shader requirements | E1 | available | shaderlab-render-state.md |
| U67-F16 | Built-In Render Pipeline is deprecated in 6.7 but supported through the 6.7 LTS | E1 | deprecated | not placed: pipeline choice, covered by rendering-engine topics |
| U67-F17 | Compute shaders: where they run, how to detect, and what limits Unity exposes | E1 | available | compute-dispatch.md, unity-shader-features.md |
| U67-F18 | Cross-platform compute rules Unity states as mandatory-style practice | E1 | available | shader-correctness.md, compute-dispatch.md |
| U67-F19 | Graphics API feature gates that matter for shaders (Metal, Vulkan, D3D11, WebGPU) | E1 | available | unity-shader-features.md |
| U67-F20 | Constant buffer layout differs across APIs; use float4-first ordering | E1, E4-source | available | gpu-memory-layout.md |
| U67-F21 | Floating-point exceptions and fast-math differ by platform | E1, E4-source | available | shader-correctness.md, hlsl-precision.md |
| U67-F22 | Framebuffer fetch and on-tile reads go through core RP macros with per-API fallbacks | E1, E4-source | available | gpu-tile-based.md, unity-shader-features.md |
| U67-F23 | Ray tracing in 6.7: shader types, keywords and detection | E1 | available | unity-shader-features.md |
| U67-F24 | Unity's "Optimize custom shaders" advice, restated with its conditions | E1 | available | gpu-optimization-ladder.md |
| U67-F25 | Per-renderer shader data in SRPs: Renderer Shader User Value, not MaterialPropertyBlock | E1 | available | not placed: covered by rendering-engine/drawcalls-batching.md (check RSUV there) |
| U67-F26 | Indirect and multi-draw indirect: detection and Unity entry points | E1 | available | compute-dispatch.md, unity-shader-features.md |
| U67-F27 | Geometry, tessellation, VRS, mesh shaders and bindless in Unity 6.7 | E1 | partial | unity-shader-features.md, shader-stages-interpolators.md |
| U67-F28 | Shader loading, SubShader selection and the legacy warmup APIs | E1 | available | unity-shader-compatibility.md |

## UGS

| ID | Technique | Evidence | Unity 6.7 | Knowledge file |
| :- | :- | :- | :- | :- |
| UGS-F01 | `real` resolves to half only on mobile, Switch or the Unified precision model | E1 | available | hlsl-precision.md |
| UGS-F02 | Native 16-bit is a per-device variant, not a global switch | E1 | available | hlsl-precision.md, unity-shader-compatibility.md |
| UGS-F03 | Wave intrinsics are compute-only in the ShaderLibrary and gated by `UNITY_HW_SUPPORTS_WAVE` | E1 | available | wave-intrinsics.md |
| UGS-F04 | `Threading.hlsl` gives portable wave and group ops with a groupshared fallback | E1 | available | wave-intrinsics.md |
| UGS-F05 | Intrinsic hooks fall back to plain HLSL on PC and mobile | E1 | available | wave-intrinsics.md |
| UGS-F06 | Unity's fast inverse trig has stated costs, but only FastATan has a stated error bound | E1 | available | hlsl-arithmetic.md |
| UGS-F07 | NaN and Inf tests are bit tests because `isnan` needs /Gic on FXC | E1 | available | shader-correctness.md |
| UGS-F08 | Safe math helpers guard the usual GPU hazards at low cost | E1 | available | shader-correctness.md |
| UGS-F09 | URP's specular term is a mobile-shaped Cook-Torrance with float where half would cancel | E1 | available | hlsl-precision.md |
| UGS-F10 | Meta Quest gets a separate, cheaper URP light path | E1 | partial | not placed: Quest-only path, figures unmeasured; fix candidate for platforms/xr-shaders.md |
| UGS-F11 | Light accumulation precision is chosen by the feature, not the platform | E1 | available | hlsl-precision.md |
| UGS-F12 | Forward+ iterates per-tile and per-depth-bin light bitmasks with `firstbitlow` | E1 | available | not placed: renderer internal of URP or core RP; no topic covers it |
| UGS-F13 | GLES3, GLCore and Switch read light data from constant buffers, with branch-free component select | E1 | available | not placed: renderer internal of URP or core RP; no topic covers it |
| UGS-F14 | Normal and data packing helpers with known encodings | E1 | available | gpu-memory-layout.md |
| UGS-F15 | Soft shadows use bilinear-PCF tent filters: 4, 9 or 16 hardware compares | E1 | available | not placed: renderer internal of URP or core RP; no topic covers it |
| UGS-F16 | URP shader code is written to work as variants or as dynamic branches from one source | E1 | available | hlsl-control-flow.md |
| UGS-F17 | GPU occlusion culling is two-pass, tests oriented boxes by default, and uses one Gather per test | E1 | available | not placed: fix candidate for rendering-engine/gpu-resident-drawer-conditions.md (OBB test, not sphere) |
| UGS-F18 | Depth pyramids build four mips per dispatch with a swizzled 8x8 tile and groupshared merges | E1 | available | not placed: no topic covers mip or depth-pyramid downsampling |
| UGS-F19 | The color pyramid blur stores fp16-packed channels in separate LDS arrays to cut bank conflicts | E1 | available | compute-sync-atomics.md |
| UGS-F20 | Shader Graph Branch and Switch nodes compute every input; they only select | E1 | available | shader-graph-performance.md |
| UGS-F21 | New Shader Graph keywords generate `if`, not `#if`, so both sides are emitted | E1 | available | shader-graph-performance.md |
| UGS-F22 | Shader Graph precision is a text token; "Half" is float on desktop | E1 | available | shader-graph-performance.md |
| UGS-F23 | Custom Function nodes call `Name_$precision`; files are included, strings are wrapped | E1 | available | shader-graph-performance.md |
| UGS-F24 | Shader Graph prunes nodes per pass; depth and shadow passes compute only alpha and vertex blocks | E1 | available | shader-graph-performance.md |
| UGS-F25 | Shader Graph packs varyings into float vectors, losing half interpolators | E1 | partial | shader-graph-performance.md |
| UGS-F26 | URP depth and shadow passes carry the minimum: no color, UV only with alpha test | E1 | available | shaderlab-render-state.md |
| UGS-F27 | DOTS instancing reads per-instance data through one metadata word and branch-free addressing | E1 | available | shaderlab-render-state.md |
| UGS-F28 | Space transforms avoid a per-vertex matrix product and the inverse-transpose when allowed | E1 | available | hlsl-arithmetic.md |
| UGS-F29 | Unity's hashes and noise are integer-based with stated op counts | E1 | available | hlsl-arithmetic.md |
| UGS-F30 | Framebuffer fetch macros fall back to texture loads per API | E1 | available | gpu-tile-based.md |
| UGS-F31 | Unity's shipped radix sort and scan use groupshared trees; their wave paths are not enabled | E1 | available | gpu-parallel-algorithms.md, gpu-sorting.md |
| UGS-F32 | Out-of-bounds guards need `UNITY_OUT_OF_BOUNDS_BRANCH` on Metal and GL paths | E1 | available | shader-correctness.md |
| UGS-F33 | Error bounds Unity documents, and where it documents none | E1 | available | hlsl-arithmetic.md |
| UGS-F34 | Full-screen passes draw one triangle from `SV_VertexID` | E1 | available | shader-stages-interpolators.md |

## HLC

| ID | Technique | Evidence | Unity 6.7 | Knowledge file |
| :- | :- | :- | :- | :- |
| HLC-F01 | Unity 6.7 compiles HLSL with FXC for every API by default; DXC only on request | E1 | available | unity-shader-compatibility.md |
| HLC-F02 | `half` means different things per Unity target; it is only a hint unless native 16-bit is on | E1 | available | hlsl-precision.md |
| HLC-F03 | Minimum precision is a lower bound, not a type size | E1 | available | hlsl-precision.md |
| HLC-F04 | Native 16-bit (`float16_t`) is SM6.2 + DXC + device support, reached in Unity only through a keyword | E1 | available | hlsl-precision.md, unity-shader-compatibility.md |
| HLC-F05 | Wave intrinsics in Unity: compute only in SRP Core, keyword-gated, and size must not be assumed | E1 | available | wave-intrinsics.md |
| HLC-F06 | cbuffer packing: 16-byte rows, arrays padded to 16 bytes per element | E1 | available | gpu-memory-layout.md |
| HLC-F07 | Structured buffer layout differs between D3D and Vulkan defaults; plain 4-byte members are portable | E1 | unverified | gpu-memory-layout.md |
| HLC-F08 | FXC and DXC give different numeric results for some intrinsics | E1 | available | unity-shader-compatibility.md |
| HLC-F09 | Guarded out-of-bounds buffer reads can be flattened; Unity's `UNITY_OUT_OF_BOUNDS_BRANCH` | E1 | available | shader-correctness.md |
| HLC-F10 | Non-D3D Unity targets do not guarantee IEEE Inf/NaN arithmetic; `disable_fastmath` is Metal-only | E1 | partial | shader-correctness.md |
| HLC-F11 | DXC-to-SPIR-V optimization is one spirv-opt `-O` recipe at every level above zero | E1 | unverified | gpu-optimization-ladder.md |
| HLC-F12 | Barrier and loop attributes as DXC lowers them to SPIR-V | E1 | available | compute-sync-atomics.md |
| HLC-F13 | D3D floating-point contract: FP32 denormals flush, rcp/rsq/exp/log are 2^-21 relative, sincos is 0.0008 absolute | E1 | available | hlsl-arithmetic.md |
| HLC-F14 | Integer division: SM5 has only unsigned divide; divide by zero is defined on D3D, `%` sign rules are not | E0, E1 | available | hlsl-arithmetic.md |
| HLC-F15 | `precise` stops fusion, reordering and IEEE-unsafe folds only for the expressions feeding the marked variable | E1 | unverified | shaderlab-render-state.md, hlsl-arithmetic.md |
| HLC-F16 | `[branch]`, `[flatten]`, `[unroll]`, `[loop]` are compiler requests; the driver has the last word | E1 | available | hlsl-control-flow.md |
| HLC-F17 | Wave ops and derivatives under divergence and helper lanes | E1 | available | wave-intrinsics.md, shader-correctness.md |
| HLC-F18 | D3D memory model: weak ordering, `globallycoherent` for cross-group loads, groupshared atomics are not atomic against plain stores | E1 | unverified | compute-sync-atomics.md |
| HLC-F19 | Out-of-bounds and uninitialized access: what D3D defines and what it does not | E1 | available | shader-correctness.md |
| HLC-F20 | Dynamically indexed local arrays become indexable temporaries | E0, E1 | available | hlsl-arithmetic.md |
| HLC-F21 | `mad` is the float multiply-add (fused or not); `fma` is double-only | E1 | available | hlsl-arithmetic.md |
| HLC-F22 | What the HLSLcc path keeps and drops (public HLSLcc source) | E1 | unverified | compute-sync-atomics.md |
| HLC-F23 | Driver compilers re-run the classic optimizations; source tweaks for them are wasted | E1 | n/a | gpu-optimization-ladder.md |
| HLC-F24 | Loop unrolling is decided twice: by FXC/DXC, then by a driver heuristic | E0, E1 | available | hlsl-control-flow.md |
| HLC-F25 | One atomic per wave: sometimes the driver does it for you | E1 | available | compute-sync-atomics.md, wave-intrinsics.md |
| HLC-F26 | Vulkan buffer layouts: std140, std430, scalar and the float3 gap | E1 | unverified | gpu-memory-layout.md |
| HLC-F27 | Vulkan subgroups are only guaranteed in compute and their size can vary per pipeline | E1 | unverified | wave-intrinsics.md |
| HLC-F28 | Unity's compute cross-platform rules: initialize, bind everything, match RWTexture types | E1 | available | shader-correctness.md, compute-dispatch.md |
| HLC-F29 | Matrix layout: Unity `Matrix4x4` is column-major, matching HLSL's default packing | E1 | available | gpu-memory-layout.md |
| HLC-F30 | Pack data with `f32tof16`/`f16tof32` and bit casts: works on the FXC path, no native 16-bit needed | E1 | available | gpu-memory-layout.md |
| HLC-F31 | Core RP `Threading.hlsl`: portable wave operations with a groupshared fallback | E1 | available | wave-intrinsics.md |
| HLC-F32 | Unity silences FXC warnings for narrowing and implicit vector truncation | E1 | available | unity-shader-compatibility.md |
| HLC-F33 | WaveSize: a shader that names a wave size fails to load where that size is unavailable | E1 | unverified | not placed: research-only: whether Unity emits [WaveSize] is unverified |
| HLC-F34 | HLSL language status: what is standardized, what is still a proposal, and what Unity can use | E1 | partial | not placed: research-only: HLSL proposal status |

## DSK

| ID | Technique | Evidence | Unity 6.7 | Knowledge file |
| :- | :- | :- | :- | :- |
| DSK-F01 | Diagnose the limiting unit before changing shader code (peak-performance-percentage) | E1 | n/a | shader-verification.md |
| DSK-F02 | Occupancy helps only latency-bound shaders | E1 | partial | gpu-desktop-architectures.md |
| DSK-F03 | Live registers set occupancy, in allocation steps | E1 | available | gpu-desktop-architectures.md |
| DSK-F04 | Spilling to memory is worse than losing occupancy; on Intel it can also lower SIMD width | E1 | available | gpu-desktop-architectures.md |
| DSK-F05 | Large thread groups can cap occupancy through LDS and register allocation per group | E1 | available | compute-dispatch.md, gpu-desktop-architectures.md |
| DSK-F06 | Group size start points differ by vendor: multiple of the widest wave, 64 as portable default | E1 | available | compute-dispatch.md |
| DSK-F07 | One-wave groups for highly variable loops | E1 | available | compute-dispatch.md |
| DSK-F08 | Wave width is not a constant: 32, 64 or 8-32 on desktop | E0, E1 | available | wave-intrinsics.md, gpu-desktop-architectures.md |
| DSK-F09 | FidelityFX Parallel Sort's two-level wave reduction assumes lanes >= 16 | E0 | available | wave-intrinsics.md |
| DSK-F10 | Wave intrinsics beat groupshared for in-wave sharing, but need SM6 and a fallback | E1 | available | wave-intrinsics.md |
| DSK-F11 | Unity's occluder depth pyramid shows the no-wave-ops pattern | E1 | available | not placed: no topic covers mip or depth-pyramid downsampling |
| DSK-F12 | Use groupshared for neighbourhood reuse; border overhead shrinks with group size | E1 | available | compute-sync-atomics.md |
| DSK-F13 | Avoid groupshared bank conflicts: SoA or stride padding | E1 | available | compute-sync-atomics.md, gpu-memory-layout.md |
| DSK-F14 | Buffer and texture access order: make a wave touch contiguous aligned memory | E1 | available | gpu-memory-layout.md |
| DSK-F15 | Thread-group ID swizzling for L2 locality | E2 | available | gpu-desktop-architectures.md |
| DSK-F16 | Single-pass downsampling (SPD) replaces per-mip dispatches | E2 | needs equivalent | not placed: no topic covers mip or depth-pyramid downsampling |
| DSK-F17 | GPU radix sort structure (FidelityFX Parallel Sort) | E2 | needs equivalent | gpu-sorting.md |
| DSK-F18 | Scalarize: keep wave-uniform data in scalar registers | E1 | partial | wave-intrinsics.md |
| DSK-F19 | Read constant buffers uniformly; divergent lookups belong in SRV buffers | E1 | available | not placed: in no current topic; candidate for gpu-memory-layout.md |
| DSK-F20 | Pack fields manually in buffers and groupshared | E1 | available | gpu-memory-layout.md |
| DSK-F21 | FP16 gain depends on the GPU; on some it is zero or negative | E1 | available | gpu-desktop-architectures.md, hlsl-precision.md |
| DSK-F22 | Transcendentals and arc functions are slower-rate on RDNA and Intel | E1 | available | hlsl-arithmetic.md |
| DSK-F23 | Gather for single-channel 2x2 fetches | E1 | available | texture-sampling.md |
| DSK-F24 | Point sampling when filtering adds nothing | E1 | available | texture-sampling.md |
| DSK-F25 | Disassembled branch hints: [branch] vs [flatten], and all-resources-bound | E1 | partial | hlsl-control-flow.md |
| DSK-F26 | Prefer pixel-kill avoidance and compute for divergent full-screen work | E1 | available | shaderlab-render-state.md, gpu-desktop-architectures.md |
| DSK-F27 | Async compute pays only when workloads load different units | E1 | available | gpu-desktop-architectures.md |
| DSK-F28 | Barriers: fewer, batched, narrow, no read-to-read | E1 | partial | compute-dispatch.md |
| DSK-F29 | ByteAddress vs structured vs typed: vendors differ | E1 | available | not placed: in no current topic; candidate for gpu-memory-layout.md |
| DSK-F30 | Vendor-selected group size is a real Unity pattern (STP) | E1 | available | compute-dispatch.md |
| DSK-F31 | Free tools per vendor; which methods port | E1 | n/a | gpu-desktop-architectures.md, shader-code-inspection.md |
| DSK-F32 | Intel GRF modes are a compute-runtime choice, not an HLSL one | E1 | unavailable | not placed: unavailable: compute-runtime setting, Intel Data Center only |

## MOB

| ID | Technique | Evidence | Unity 6.7 | Knowledge file |
| :- | :- | :- | :- | :- |
| MOB-F01 | On a tiler the unit of cost is the render pass, so keep attachments on tile | E1 | available | gpu-tile-based.md |
| MOB-F02 | Clear or discard on load and do not store what nothing reads | E1 | available | gpu-tile-based.md |
| MOB-F03 | Memoryless attachments save the allocation and the store, only inside one native pass | E1 | available | gpu-tile-based.md |
| MOB-F04 | Read the previous pass with framebuffer fetch, not a texture sample | E1 | available | gpu-tile-based.md |
| MOB-F05 | Framebuffer fetch has a price: it can switch off hidden surface removal | E1 | partial | gpu-tile-based.md |
| MOB-F06 | Resolve MSAA on tile; never store the multisampled surface or resolve by hand | E1 | available | gpu-tile-based.md |
| MOB-F07 | MSAA sample count: 2x/4x cheap on some tilers, not free everywhere | E1 | available | gpu-tile-based.md |
| MOB-F08 | Tile storage is a budget: fewer and narrower attachments | E1, E2 | available | gpu-tile-based.md |
| MOB-F09 | Prefer B10G11R11 or RGB10_A2 over RGBA16F for mobile HDR | E1 | available | gpu-tile-based.md |
| MOB-F10 | Depth prepass usually loses on HSR/FPK hardware | E1 | available | gpu-tile-based-shaders.md, shaderlab-render-state.md |
| MOB-F11 | Alpha test/discard costs HSR; it does not stop earlier opaques from rejecting it | E1 | available | gpu-tile-based-shaders.md, shaderlab-render-state.md |
| MOB-F12 | Alpha clip versus alpha blend has no universal winner | E1 | available | gpu-tile-based-shaders.md |
| MOB-F13 | Opaques must have blending off; split opaque parts out of large transparent quads | E1 | available | shaderlab-render-state.md |
| MOB-F14 | Submission order: FPK is a safety net, G625/G725/G925 prepass and PowerVR HSR reduce the need to sort opaques | E1 | available | gpu-tile-based-shaders.md |
| MOB-F15 | Draws that end Mali's Fragment Prepass: put them last | E2 | partial | gpu-tile-based-shaders.md |
| MOB-F16 | Use half for fragment work; it is real 16-bit only where the target runs it | E1 | available | gpu-tile-based-shaders.md, hlsl-precision.md |
| MOB-F17 | Unity half traps: no `h` suffix, 32-bit in buffers, avoid mixed-precision churn | E1 | available | hlsl-precision.md, gpu-tile-based-shaders.md |
| MOB-F18 | Range limits of FP16 that bite: positions, big UVs, framebuffer values, infinities | E1 | available | hlsl-precision.md, gpu-tile-based-shaders.md |
| MOB-F19 | Framebuffer-fetch and tile inputs: declare the precision that matches the target | E1 | available | gpu-tile-based.md |
| MOB-F20 | Varyings are memory traffic on tilers: fewer components, lowest precision | E1 | available | gpu-tile-based-shaders.md, shader-stages-interpolators.md |
| MOB-F21 | Compute coordinates before the fragment shader (PowerVR, Vulkan Guide) | E1 | available | texture-sampling.md |
| MOB-F22 | Texture unit cycles on Mali depend on format and filter | E1 | available | texture-sampling.md |
| MOB-F23 | ASTC plus mipmaps first; narrow data beats wide floats | E1 | available | texture-sampling.md |
| MOB-F24 | Use `Sample`/`SampleLevel`, not explicit gradients, unless needed | E1 | unverified | texture-sampling.md |
| MOB-F25 | Register footprint drives occupancy: shorten live ranges, watch unrolling and uber-shaders | E1 | available | gpu-tile-based-shaders.md |
| MOB-F26 | Specialise away uniform branches; keep branches for large skippable work | E1, E2 | partial | hlsl-control-flow.md, gpu-tile-based-shaders.md |
| MOB-F27 | Mali promotes about 128 bytes of uniforms to registers; dynamic indexing defeats it | E1 | partial | not placed: in no current topic; candidate for gpu-memory-layout.md |
| MOB-F28 | Post-processing: fragment first on Mali and Adreno; compute when it removes passes | E1 | available | gpu-tile-based-shaders.md |
| MOB-F29 | Mobile thread groups: baseline 64, small when using barriers or groupshared | E1 | available | compute-dispatch.md |
| MOB-F30 | Groupshared is not on-chip memory on Mali | E1 | available | gpu-tile-based-shaders.md |
| MOB-F31 | Compute image access on Mali: sample read-only data, match quads to the tile layout | E1 | available | not placed: in no current topic; candidate for gpu-tile-based-shaders.md |
| MOB-F32 | Judge mobile compute by bytes moved and sustained clocks | E1 | available | compute-dispatch.md |
| MOB-F33 | GPU readbacks are costly on tilers beyond the latency | E0, E1 | available | gpu-memory-layout.md |
| MOB-F34 | FlexRender and binning: some workloads push Adreno to direct mode | E1 | unavailable | gpu-tile-based.md |
| MOB-F35 | Position work runs for binning: cheap positions, positions in their own stream | E1 | available | gpu-tile-based.md |
| MOB-F36 | Mali Offline Compiler gives static cost per functional unit | E1 | unverified | shader-code-inspection.md |
| MOB-F37 | Adreno and Apple shader stats worth reading | E1 | n/a | shader-code-inspection.md |
| MOB-F38 | Tile-era features Unity cannot express (or only in part) | E0 | unavailable | not placed: research-only: features unavailable in Unity |
| MOB-F39 | WebGL cannot do URP on-tile rendering | E1 | unavailable | not placed: covered by rendering-engine/urp-tile-vrs-depth-fetch.md |

## ALG

| ID | Technique | Evidence | Unity 6.7 | Knowledge file |
| :- | :- | :- | :- | :- |
| ALG-F01 | Pick the device-wide scan by its memory traffic: ~4n, ~3n or ~2n | E2 | available | gpu-parallel-algorithms.md |
| ALG-F02 | In-group scans: Hillis-Steele/Kogge-Stone is O(n log n) work, Blelloch O(n); barriers decide in groupshared | E1, E2 | available | gpu-parallel-algorithms.md |
| ALG-F03 | Decoupled look-back: how it reaches ~2n and what it assumes | E2 | partial | gpu-parallel-algorithms.md |
| ALG-F04 | Inter-group spin waits are not portable: no forward-progress guarantee, missing device-scope ordering | E1, E2 | unavailable | compute-sync-atomics.md |
| ALG-F05 | Decoupled fallback bounds the spin and recomputes the stalled predecessor | E0, E1 | partial | gpu-parallel-algorithms.md |
| ALG-F06 | Unity ships GPUPrefixSum: hierarchical scan with GPU-generated indirect args | E1 | available | gpu-parallel-algorithms.md |
| ALG-F07 | Unity ships GPUSort: a bitonic key-value sort with O(log² n) dispatches | E0, E1 | available | gpu-sorting.md |
| ALG-F08 | VFX Graph's particle sort: LDS bitonic blocks, then merge passes by binary search; runs on GLES3 and WebGPU | E1 | available | gpu-sorting.md |
| ALG-F09 | Radix sort: reduce-then-scan per digit is the portable form; OneSweep trades portability for passes | E0, E1 | needs equivalent | gpu-sorting.md |
| ALG-F10 | Sort floats and signed ints as uints with an order-preserving bit flip | E1 | available | gpu-sorting.md |
| ALG-F11 | Cross-group data without spinning: last arriver continues, atomics replace `globallycoherent` on Metal | E1 | available | compute-sync-atomics.md |
| ALG-F12 | Reductions: many items per thread, LDS tree, one atomic or a last-group pass | E1, E2 | available | gpu-parallel-algorithms.md |
| ALG-F13 | Wave-size independence: read the width at runtime and size LDS for the smallest | E1 | available | wave-intrinsics.md |
| ALG-F14 | Correctness harness for scans and sorts: cheap closed-form inputs, boundary sizes, GPU-side error count | E1 | available | gpu-parallel-algorithms.md |
| ALG-F15 | Append, consume and counter buffers: unordered, unclamped, one direction per shader | E1 | available | compute-sync-atomics.md |
| ALG-F16 | Indirect dispatch: write args on the GPU, clamp them, and keep the 65,535-group limit | E1 | available | compute-dispatch.md |
| ALG-F17 | Stream compaction: scan-and-scatter keeps order, atomic append does not | E1, E2 | available | gpu-parallel-algorithms.md, wave-intrinsics.md |
| ALG-F18 | Histograms: privatize per wave or group, merge once; contention follows the data | E1 | available | gpu-parallel-algorithms.md |
| ALG-F19 | Uniform grids and spatial hashing: counting sort by cell, or a linear-probing table | E0, E1 | available | gpu-sorting.md |
| ALG-F20 | Work queues in Unity: multi-pass with GPU-written args; no persistent threads | E1 | partial | gpu-parallel-algorithms.md, compute-dispatch.md |
| ALG-F21 | Fixed-capacity GPU allocation: record overflow on the GPU, skip downstream, grow next frame | E1 | available | gpu-parallel-algorithms.md |
| ALG-F22 | Sorting networks: bitonic sorts fast but cannot be split across frames; odd-even merge can | E2 | available | gpu-sorting.md |
| ALG-F23 | Segmented work: batch many small sorts or scans in one dispatch, one segment per group or slice | E1, E2 | available | gpu-sorting.md |
| ALG-F24 | Memory-bound primitives need coalesced, vectorized loads; transpose through LDS when a thread owns a run | E1, E2 | available | gpu-parallel-algorithms.md, gpu-memory-layout.md |
| ALG-F25 | Where Unity's shipped algorithm kernels run, and what that says about reuse | E1 | available | gpu-parallel-algorithms.md, compute-dispatch.md |
| ALG-F26 | Determinism: atomics, append buffers and float reductions change order between runs | E1 | available | gpu-parallel-algorithms.md |
| ALG-F27 | GPU or Burst: decide by where the data lives and when the result is needed | E0, E1, E2 | available | compute-dispatch.md |

## PRF

| ID | Technique | Evidence | Unity 6.7 | Knowledge file |
| :- | :- | :- | :- | :- |
| PRF-F01 | Per-pass GPU time in code: ProfilerMarker with SampleGPU, CommandBuffer.BeginSample, ProfilerRecorder with GpuRecorder | E1 | available | shader-verification.md |
| PRF-F02 | UnityEngine.Profiling.Recorder also gives GPU time, three frames late, Editor and development players only | E1 | available | shader-verification.md |
| PRF-F03 | Treat Recorder GPU values as needing warm-up; Unity's own test waits at least 4 frames and skips Windows players | E1 | available | shader-verification.md |
| PRF-F04 | FrameTimingManager and ProfilerRecorder GPU counters give whole-frame time only; use markers for one pass | E0 | available | not placed: covered by measurement/frame-timing-manager.md |
| PRF-F05 | Isolate one workload before comparing | E0 | n/a | shader-verification.md |
| PRF-F06 | A/B by keyword or second material in the same build, interleaved | E0 | available | shader-verification.md |
| PRF-F07 | Shader Inspector "Compile and show code" is the static view per API | E1 | available | shader-code-inspection.md |
| PRF-F08 | Shader Graph: use "View Generated Shader", then compile that | E1 | available | shader-code-inspection.md |
| PRF-F09 | Debug symbols for captures: `#pragma enable_debug_symbols`, remove before release | E1 | available | shader-code-inspection.md |
| PRF-F10 | Mali Offline Compiler: registers, spilling, cycles per pipe from ESSL or SPIR-V | E0, E1 | needs equivalent | shader-code-inspection.md |
| PRF-F11 | RGA: AMD ISA, VGPR pressure, scratch use without AMD hardware for Vulkan offline and D3D11 paths | E1 | needs equivalent | shader-code-inspection.md |
| PRF-F12 | Adreno Offline Compiler: instruction counts, registers, memory access from SPIR-V, GLSL or HLSL | E1 | needs equivalent | shader-code-inspection.md |
| PRF-F13 | Shader Playground is for comparing compiler outputs, not for Unity verification | E1 | n/a | shader-code-inspection.md |
| PRF-F14 | Core RP's com.unity.shaderanalysis automates report diffs, but platform support is unverified | E1 | unverified | shader-code-inspection.md |
| PRF-F15 | RenderDoc: per-event GPU duration, pipeline statistics, vendor counters | E1 | available | shader-verification.md |
| PRF-F16 | PIX: two different durations; D3D12 captures only | E1 | available | shader-verification.md |
| PRF-F17 | Nsight Graphics: GPU Trace for unit throughput and cache rates, Shader Profiler for stall reasons | E1 | available | shader-code-inspection.md |
| PRF-F18 | RGP (wavefront occupancy, barriers, per-instruction timing) needs D3D12 or Vulkan and RDNA or newer | E1 | available | not placed: source read only as a search summary |
| PRF-F19 | Mobile and Apple: AGI, Streamline/Frame Advisor, Xcode Metal debugger | E1 | available | shader-verification.md |
| PRF-F20 | Intel GPA is end-of-life (2025.1 final) | E1 | n/a | not placed: fix candidate for the profiling-tools topic (Intel GPA is end-of-life) |
| PRF-F21 | NVIDIA Peak-Performance-Percentage: find the unit nearest its peak, then act by threshold | E1 | n/a | shader-verification.md |
| PRF-F22 | Roofline: attainable GFLOP/s = min(peak compute, peak bandwidth x intensity) | E2 | n/a | not placed: research-only: source read only as a search summary |
| PRF-F23 | Quick bound-unit tests by changing one input | E0 | available | shader-verification.md |
| PRF-F24 | Overdraw and early-Z: visual view for where, counters for how much | E1 | available | shaderlab-render-state.md |
| PRF-F25 | Sustained mobile runs: start cool, log thermal headroom, fix clocks for A/B | E1 | available | shader-verification.md |
| PRF-F26 | Energy needs its own measurement | E0, E1 | n/a | not placed: in no current topic; candidate for shader-verification.md |
| PRF-F27 | Compare quality and numbers, not just time: FLIP for images, max error for compute | E0, E2 | available | shader-verification.md |
| PRF-F28 | Do not expect bit-identical results across GPUs or compilers | E1 | available | shader-verification.md, shader-correctness.md |
| PRF-F29 | Regression check: stored per-device baseline of GPU ns, registers and variant count | E0, E1 | available | shader-code-inspection.md |
| PRF-F30 | Minimal original benchmark template (not run) | E0 | unverified | not placed: research-only: template never compiled |

## NUM

| ID | Technique | Evidence | Unity 6.7 | Knowledge file |
| :- | :- | :- | :- | :- |
| NUM-F01 | Unity `FastACos`/`FastASin` measured error: 8.2e-4 rad in float, 2.6e-3 in half; clamp the input | E1, E2 | available | hlsl-arithmetic.md |
| NUM-F02 | Choose an approximation's degree by the format's error floor: in half, beyond about 1e-3 is wasted | E1, E2 | needs equivalent | hlsl-arithmetic.md |
| NUM-F03 | `FastATan` is 1.35e-3 rad in float (comment says 1.3e-3); `FastAtan2` breaks at x = -0 and (0,0) | E1, E2 | available | hlsl-arithmetic.md |
| NUM-F04 | URP "Fast sRGB/Linear conversions" is off by up to 5 sRGB 8-bit codes in dark tones | E1, E2 | available | hlsl-arithmetic.md |
| NUM-F05 | `FastTonemap` round-trips only up to about 49 in half; `FastTonemapInvert(1)` is inf | E1, E2 | available | hlsl-precision.md |
| NUM-F06 | Unity's `Hash(uint)` can return exactly 1.0; `ConstructFloat` cannot | E1, E2 | available | hlsl-arithmetic.md |
| NUM-F07 | Pick integer hashes from the JCGT Pareto set; nest, do not linearly combine, multi-dimensional inputs | E1 | needs equivalent | hlsl-arithmetic.md |
| NUM-F08 | Avalanche test of hashes Unity ships or users write (E2) | E2 | available | hlsl-arithmetic.md |
| NUM-F09 | `frac(sin(dot(p, k)) * 43758.5453)` hashes are not portable: compiler fusion alone changes 7-9% of outputs | E1, E2 | available | hlsl-arithmetic.md |
| NUM-F10 | Bit-trick `rcp`/`rsqrt`/`sqrt` trade a quarter-rate op for full-rate integer ops, with large error and garbage special values | E1, E2 | needs equivalent | hlsl-arithmetic.md |
| NUM-F11 | Published approximation error figures need checking: Drobot's `atanFast4` is 20x worse than stated | E1, E2 | n/a | hlsl-arithmetic.md |
| NUM-F12 | Share one `rsqrt` between length and normalize; `length = d * rsqrt(d)` is NaN at zero | E0, E1 | available | hlsl-arithmetic.md |
| NUM-F13 | GCN cost model: what is full rate, quarter rate and "very expensive" | E1 | n/a | hlsl-arithmetic.md |
| NUM-F14 | Free modifiers and inline constants: `abs`/negate on inputs, `saturate`/x2/x4/x0.5 on outputs | E1 | available | hlsl-arithmetic.md |
| NUM-F15 | Avoid `sign()` and `step()` as selectors; use a compare-select or `FastSign` | E1 | available | hlsl-arithmetic.md |
| NUM-F16 | Avoid inverse-trig round trips: build rotations from dot and cross products | E1 | available | hlsl-arithmetic.md |
| NUM-F17 | `1 - NoH^2` cancels in half; compute `sin^2` as `\|cross(n, h)\|^2` (Filament's mediump GGX) | E1, E2 | available | hlsl-precision.md |
| NUM-F18 | fp16 limits that break shaders: squared lengths above 256, UVs of large textures, time, integers above 2048 | E1, E2 | available | hlsl-precision.md |
| NUM-F19 | Clamp roughness and denominators for half: perceptual roughness >= 0.089, distance^2 >= 1e-4, `abs(NoV) + 1e-5` | E1, E2 | available | hlsl-precision.md |
| NUM-F20 | Pre-expose light intensities so lighting stays inside fp16 range | E1 | unverified | hlsl-precision.md |
| NUM-F21 | Long-running time: float32 `_Time` loses phase; `frac` before `2*pi` keeps `sin` in range but cannot restore lost bits | E2 | available | hlsl-precision.md |
| NUM-F22 | Procedural noise on large world coordinates quantizes: 128 values per unit at 1e5 | E2 | available | hlsl-precision.md |
| NUM-F23 | `pow` is `exp2(y * log2(x))`: NaN at (0,0) and for negative bases; integer powers by multiplication cost less but lose more in half | E1, E2 | available | hlsl-arithmetic.md |
| NUM-F24 | Smooth minimum: polynomial forms are bounded and rigid; the exponential form underflows to inf | E1, E2 | available | not placed: procedural or ray-march technique; fix candidate for authoring/shaders-raymarch-noise.md |
| NUM-F25 | Analytic noise derivatives reuse the lattice work; Quilez puts finite differences at about 5x the cost | E1 | needs equivalent | not placed: procedural or ray-march technique; fix candidate for authoring/shaders-raymarch-noise.md |
| NUM-F26 | SDF normals: 4-tap tetrahedron, epsilon scaled with distance, and a non-unrolled loop for compile time | E0, E1 | available | not placed: procedural or ray-march technique; fix candidate for authoring/shaders-raymarch-noise.md |
| NUM-F27 | Sphere tracing: distance-scaled hit epsilon, step caps, explicit LOD sampling, and safe over-relaxation | E0, E1 | available | not placed: procedural or ray-march technique; fix candidate for authoring/shaders-raymarch-noise.md |
| NUM-F28 | Pixel shaders run in 2x2 quads: small triangles waste 25-75% of edge-quad work, and derivatives come from neighbours | E1 | n/a | shader-stages-interpolators.md |
| NUM-F29 | Shader depth output disables early Z entirely; discard and alpha-to-coverage only restrict early Z writes | E1 | unverified | shaderlab-render-state.md |
| NUM-F30 | Default fast-math division is `rcp` then multiply; IEEE-accurate division costs extra fix-up instructions | E1 | available | hlsl-arithmetic.md |
| NUM-F31 | Reconstructing z = sqrt(1 - x^2 - y^2) loses precision near the equator; Drobot's major-axis store cut large errors from 5.4% to 0.022% of normals | E1 | available | gpu-memory-layout.md |
| NUM-F32 | Replace math with a lookup texture only when the shader is ALU-bound and the table stays in cache | E0, E1 | available | texture-sampling.md |
| NUM-F33 | Moving math to the vertex shader is not free: interpolation costs ALU per float | E1 | available | shader-stages-interpolators.md |
| NUM-F34 | Manual UNORM quantization must round: `uint(x * 255)` truncates with -0.5 LSB bias | E1, E2 | available | hlsl-arithmetic.md |
| NUM-F35 | Coarse vs fine derivatives, and Unity's quad-read fallback built on `ddx_fine` | E1, E2 | available | wave-intrinsics.md |
| NUM-F36 | Shader Graph's noise hashes (`Hash_Tchou_*`) are cheap but weakly mixed, reach 1.0, and collide in half above 2048 | E1, E2 | available | not placed: in no current topic; candidate for shader-graph-performance.md |
