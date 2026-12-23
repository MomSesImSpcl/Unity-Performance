# Shader code inspection (static evidence)

Open when: reading compiled shader code, register counts or offline-compiler estimates before or beside GPU timing.

Timing: [verification](shader-verification.md). Debug symbols, RenderDoc: [GPU tools](../measurement/rendering-profiler-gpu-tools.md). Compiler settings: [shader build settings](../rendering-engine/shader-build-settings.md). Per-API compilers: [compatibility](unity-shader-compatibility.md).

- **Compile and show code** (shader Inspector, code shaders only): DXBC for D3D, GLSL for GLES3x and OpenGLCore, MSL, SPIR-V, WGSL; Skip unused shader_features, Preprocess only, Strip #line directives. It is intermediate code the driver compiles again, so its instruction count is not what the GPU runs. DXIL (D3D12 with DXC) is not listed. Check the keyword set you ship.
- **What to read**: cbuffer offsets ([memory layout](gpu-memory-layout.md)); `dcl_indexableTemp` (a dynamically indexed local array); `mediump` (GLSL) or `RelaxedPrecision` (SPIR-V) where `half` should be 16-bit. `#pragma hlslcc_bytecode_disassembly` embeds the DXBC listing in HLSLcc output.
- **Shader Graph**: View Generated Shader on the asset gives HLSL source for all passes; to compile it, save a `.shader` copy (it drifts from the graph).
- **Vendor offline compilers estimate machine code without the device**:
  - Mali Offline Compiler (`malioc`): work and uniform registers, stack spilling, 16-bit arithmetic share, cycles per unit on the total, shortest and longest path with the bound unit, late depth test and discard flags. Input: Unity's GLES3x listing split per stage, or a binary `.spv` from a capture (`malioc --vulkan --spirv x.spv`); Unity's Vulkan listing is text.
  - Radeon GPU Analyzer (RGA): AMD ISA, VGPR and SGPR, LDS and scratch, live registers per line. Vulkan offline modes need no AMD driver; D3D12 and live Vulkan do; live Vulkan is closer to real behaviour. Scratch above 0 suggests spilling or indexed temporaries.
  - Adreno Offline Compiler (Qualcomm Package Manager): instructions, full and half registers, memory access; match the driver family.
- **Static numbers rank edits; they are not time**: cycles are per thread per core, and the tools know no uniform values, sampler state, cache misses, overdraw or clocks. Confirm with a device timer; never gate on estimates as if they were time.
- **Nsight Shader Profiler** (D3D12, Vulkan) needs debug info for per-line registers and stall reasons; take final timings without debug symbols.
- **Shader Playground**: compiler versions and flags differ from Unity's, no Unity includes, and uploading project source sends it to a third party: tiny original snippets only. `com.unity.shaderanalysis` (bundled 1.0.0) diffs per-variant compiler reports against a reference; supported targets are unverified.
- **Two regression gates**: static (registers, spills, cycles, variant count) on every change; runtime median GPU ns on a fixed device, failing above baseline plus the A/A noise. Key baselines by device, driver, API and resolution; `-nographics` runs have no GPU. Performance Testing: `Measure.Custom` with the recorder value.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/class-shader-importer, https://documentation-service.arm.com/static/64d48d03d266282e0131d8f7, https://gpuopen.com/rga/, https://www.qualcomm.com/developer/blog/2025/08/optimize-performance-and-graphics-for-adreno-gpu-low-power-gaming, https://docs.nvidia.com/nsight-graphics/UserGuide/shader-profiler.html, https://github.com/tgjones/shader-playground
