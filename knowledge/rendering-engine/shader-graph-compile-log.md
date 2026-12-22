# Shader Graph tips and the compile log

Variant stripping basics and Shader Graph rules: [GPU load](gpu-load.md). Tooling: [Project Auditor](../measurement/project-auditor-analyses.md).

## Shader Graph (only if GPU-bound)

- If the frame is CPU-bound, shader work will not raise the frame rate (it may still save battery on mobile). Check [CPU vs GPU bound](../measurement/cpu-vs-gpu-bound.md) first.
- Unused features compile out automatically, so do not change defaults or connect nodes without need.
- Convert properties that do not need to appear in the Inspector into in-line nodes. Use constants and combine scalar values before applying vectors.
- Half precision can be set in the Output node when the result allows it. It helps only where the GPU runs 16-bit: by default `half` becomes `float` on non-mobile targets unless Player > Shader Precision Model is Unified (`min16float`; WebGPU stays 32-bit either way, 6000.7.1f1); a `half` in a buffer still takes 32 bits, and HLSL `h` suffixes are ignored. Check for banding on a 16-bit device; keep world positions `float`.
- A graph not connected to the master node is removed at compile, so you can keep a small preview branch to iterate faster on a slow-compiling graph.
- **Copy Shader** (context menu on the asset) gives HLSL boilerplate for hand optimization. It is a one-way operation.

## Reading the Editor.log shader lines

Search for "Compiled shader" and "Compressed shader":

- "total internal programs" is the variant count from `multi_compile` and `shader_feature` (the example shader: 482).
- The game data holds roughly the sum of each API's compressed size. The example sums 0.14 + 0.12 + 0.20 + 0.15 = 0.61 MB.
- At runtime Unity keeps that compressed data in memory, plus the uncompressed data of the graphics API in use (Metal in the example: 2.56 MB).
- Variants actually used at runtime, and stripping: [Project Auditor](../measurement/project-auditor-analyses.md). Keyword types and build settings: [Shader build settings](shader-build-settings.md).
- **Shader memory**: loading a scene loads every variant it references into CPU memory and by default decompresses them into a second buffer. Player > Shader Variant Loading caps chunk size and the decompressed chunks kept (default 0: no limit; `Shader.maximumChunksOverride` at runtime). Materials in several AssetBundles can each carry a copy of one shader: put shaders in one shared bundle loaded first.

Sources: https://unity.com/resources/console-pc-game-performance-optimization-unity-6 (p59-p62), https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/writing-custom/shader-writing/sl/writing-shader-writing-shader-programs-hlsl/sl-use16bit-precision-in, https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reducing/shader-memory, https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reducing/avoid-shader-duplication
