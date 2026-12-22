# Unity 6.7 shader features by graphics API

Open when: checking whether a GPU feature ships on the target APIs, and its detection and fallback.

Pragmas and keywords: [Unity shader compatibility](unity-shader-compatibility.md). WebGPU: [Web graphics](../platforms/web-graphics.md). VRS: [URP tile, VRS](../rendering-engine/urp-tile-vrs-depth-fetch.md).

| Feature | Unity 6.7 entry | APIs | Detect | Fallback |
| :- | :- | :- | :- | :- |
| Wave ops | `UNITY_DEVICE_SUPPORTS_WAVE_*` | D3D12; Vulkan, Metal experimental; not D3D11, WebGPU | keyword picked at runtime | keyword-off variant |
| Native 16-bit | `UNITY_DEVICE_SUPPORTS_NATIVE_16BIT` | as wave ops | keyword at runtime | 32-bit variant |
| Min precision | `half`; Shader Precision Model | all; desktop `half` = `float` unless Uniform | none | may run 32-bit |
| Compute | `.compute`, target 4.5 | D3D11/12, Metal, Vulkan, GL 4.3, GLES 3.1, WebGPU; not WebGL, macOS GL | `supportsComputeShaders`, `ComputeShader.IsSupported` | fragment passes |
| Async compute | `Graphics.ExecuteCommandBufferAsync` | D3D12, consoles | `supportsAsyncCompute` | graphics queue (automatic) |
| Indirect | `DispatchIndirect`, `DrawProceduralIndirect` | compute APIs | `supportsIndirectArgumentsBuffer` | none |
| Geometry | `#pragma geometry` | not Metal | `supportsGeometryShaders` | compute + indirect |
| Tessellation | `#pragma hull`/`domain` | D3D11/12, Vulkan, GL 4.x; Metal: no hull/domain | `supportsTessellationShaders` | plain SubShader |
| Ray tracing | `RayTracingShader`, `UnityRayQuery.cginc` | D3D12 | `supportsRayTracingShaders`, `supportsInlineRayTracing` | raster |
| Framebuffer fetch | `FRAMEBUFFER_INPUT_*` | Vulkan, Metal; URP D3D12 on Windows on Arm | compile-time macro | texture copy (automatic) |
| VRS | `ShadingRate` API | D3D12, Android Vulkan, PS5, Xbox Series | `supportsVariableRateShading` | full rate |
| int64 atomics | `require int64bufferatomics` | not WebGPU; others unverified | `ComputeShader.IsSupported` | 32-bit pairs |
| Mesh shaders, bindless | none | - | - | compute + indirect; arrays |

- **Wave ops**: Core RP enables them in compute only. Lane count is 4 to 128 and varies by vendor and shader: [HARD RULE] never size groups or loops from a fixed width without a size keyword.
- **Async compute** pays only when overlapped passes load different units ([Desktop GPUs](gpu-desktop-architectures.md)). [HARD RULE] `GraphicsFence.passed` throws `NotSupportedException` without async compute; fences order queues, not CPU and GPU (use `AsyncGPUReadback`).
- **Indirect** has no fallback: [HARD RULE] check the flag first. `supportsMultiDrawIndirect[CountBuffer]` gates multi-draws.
- **Tessellation**: `UNITY_CAN_COMPILE_TESSELLATION` means it compiles, not that the device runs it.
- **Framebuffer fetch** saves bandwidth only on tile GPUs in one merged pass: [Tile-based GPUs](gpu-tile-based.md).

Sources: https://docs.unity3d.com/6000.7/Documentation/Manual/UsingDX11GL3Features.html, https://docs.unity3d.com/6000.7/Documentation/Manual/SL-PragmaDirectives.html, https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/writing-custom/class-compute-shader, https://docs.unity3d.com/6000.7/Documentation/ScriptReference/SystemInfo-supportsAsyncCompute.html, https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Rendering.GraphicsFence.html, https://docs.unity3d.com/6000.7/Documentation/Manual/WebGPU-limitations.html, https://github.com/microsoft/DirectXShaderCompiler/wiki/Wave-Intrinsics, com.unity.render-pipelines.core@17.7.0 ShaderLibrary/Common.hlsl
