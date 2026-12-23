# Sources reviewed

Every source the eight findings files read, once. All retrieved 2026-12-22. `Domains` lists the findings files that
used it. A source read through a summarizing fetch or a search summary is marked; recheck its figures before quoting.
"Unity docs terms" = Unity Documentation Terms of Use; "UCL" = Unity Companion License.

## Unity documentation (6000.7)

- Unity 6.7 manual, offline copy in Editor 6000.7.1f1 (compile path, targets, pragmas, keywords, variants, loading, PSO, compute, SRP Batcher, DOTS instancing, RSUV, platform pages, WebGPU, shader debugging, importer): https://docs.unity.com/en-us/engine/6000.7/manual ; built 2026-12-14, job 82336011; Unity docs terms; U67, HLC, DSK, MOB, PRF; partial: SL-Shader-object, writing-custom landing pages and URP analyze-your-project not read, profiling pages landing only
- DirectX Shader Compiler in Unity: https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reducing/shader-dxc-compiler ; 6000.7 LTS; Unity docs terms; U67, HLC, DSK; done
- New in Unity 6.7: https://docs.unity.com/en-us/engine/6000.7/manual/whats-new/unity67 ; 6000.7; Unity docs terms; U67; done
- Unity 6.7 Scripting API, offline and online (SystemInfo, ComputeShader, GraphicsBuffer, ComputeBuffer, AsyncGPUReadback, GraphicsFence, CommandBuffer, PSO, Recorder, ProfilerRecorder, Matrix4x4, RenderTextureMemoryless): https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ ; 6000.7 LTS; Unity docs terms; U67, HLC, DSK, MOB, ALG, PRF; partial: Material, shader keyword APIs, CommandBuffer beyond the members used

## Unity source (bundled with Editor 6000.7.1f1)

- `CGIncludes/HLSLSupport.cginc`: Editor install, no public URL; 6000.7.1f1; licence not stated in file (Unity source, read only); U67, HLC; done for compiler, precision and wave sections
- `com.unity.render-pipelines.core`: https://github.com/Unity-Technologies/Graphics/tree/master/Packages/com.unity.render-pipelines.core ; 17.7.0 bundled; UCL (RadeonRays kernels AMD copyright, MIT text); U67, UGS, HLC, DSK, MOB, ALG, PRF, NUM; partial: the files and sections each findings file names
- `com.unity.render-pipelines.universal`: https://github.com/Unity-Technologies/Graphics/tree/master/Packages/com.unity.render-pipelines.universal ; 17.7.0; UCL (mip-gen kernels carry MiniEngine MIT header); UGS, MOB, NUM; partial
- `com.unity.render-pipelines.high-definition`: https://github.com/Unity-Technologies/Graphics/tree/master/Packages/com.unity.render-pipelines.high-definition ; 17.7.0; UCL; U67, HLC, ALG; partial: 16-bit keyword, light loop gate, GPUSort, GPUPrefixSum, line rendering; other HDRP compute not read
- `com.unity.shadergraph` (source and Documentation~): https://github.com/Unity-Technologies/Graphics/tree/master/Packages/com.unity.shadergraph ; 17.7.0; UCL; UGS, PRF, NUM; partial: subgraph inlining and sampling-node codegen not read
- `com.unity.visualeffectgraph` (Sort.compute, VFXPrefixSum.compute, CHANGELOG): https://github.com/Unity-Technologies/Graphics/tree/master/Packages/com.unity.visualeffectgraph ; 17.7.0; UCL; ALG; done for the files named
- `com.unity.test-framework.performance` docs: bundled package; 6.7.0; UCL; PRF; partial
- `com.unity.shaderanalysis` readme: bundled package; 1.0.0; UCL; PRF; partial: supported targets unknown
- Unity Graphics repository (cross-check only): https://github.com/Unity-Technologies/Graphics ; master 09e812d2 (2026-11-25), no 6000.7 branch found; UCL; UGS; partial
- Unity HLSLcc: https://github.com/Unity-Technologies/HLSLcc ; 3ea1fcd6 (2020-09-23); MIT (bstring BSD); HLC; partial: precision, precise, coherent, barriers; older than Unity's shipped build

## Microsoft, HLSL and DXC

- Optimizing HLSL Shaders: https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/dx-graphics-hlsl-optimize ; 2025-03-11; CC BY 4.0; HLC; done
- Using HLSL minimum precision: https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/using-hlsl-minimum-precision ; 2025-03-11; CC BY 4.0; HLC; done
- Packing rules for constant variables: https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/dx-graphics-hlsl-packing-rules ; 2025-03-11; CC BY 4.0; HLC; done
- Shader Model 6.0: https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/hlsl-shader-model-6-0-features-for-direct3d-12 ; 2026-08-28; CC BY 4.0; HLC; done
- Scalar data types, if, for, variable syntax: https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/dx-graphics-hlsl-scalar (and -if, -for, -variable-syntax) ; 2021-06-30 to 2025-04-15; CC BY 4.0; HLC; done
- ddx: https://learn.microsoft.com/en-us/windows/win32/direct3dhlsl/dx-graphics-hlsl-ddx ; 2024-11-19; CC BY 4.0; NUM; done
- D3D11 floating-point rules: https://learn.microsoft.com/en-us/windows/win32/direct3d11/floating-point-rules ; 2025-04-15; not stated; PRF; done
- D3D11.3 Functional Specification: https://microsoft.github.io/DirectX-Specs/d3d/archive/D3D11_3_FunctionalSpec.htm ; archived 11.3; CC BY 4.0 per DirectX-Specs repo (not stated in file); HLC, ALG, NUM; partial: float rules, conversions, temporaries, memory model, integer and atomic sections, append buffers
- HLSL Shader Model 6.6 spec: https://microsoft.github.io/DirectX-Specs/d3d/HLSL_ShaderModel6_6.html ; no revision recorded; licence not recorded; HLC; used for WaveSize (cited in HLC-F33)
- HLSL specs site and proposals index (incl. 0009 Math Modes, 0013 Wave Size Range): https://microsoft.github.io/hlsl-specs/proposals/ ; undated; CC BY 4.0 per repo; HLC; done for the status list
- DXC wiki, 16 Bit Scalar Types: https://github.com/microsoft/DirectXShaderCompiler/wiki/16-Bit-Scalar-Types ; 2024-10-10; NCSA with LLVM exceptions; HLC; done
- DXC wiki, Wave Intrinsics: https://github.com/microsoft/DirectXShaderCompiler/wiki/Wave-Intrinsics ; 2026-06-22; NCSA; HLC; done
- DXC wiki, Porting from FXC to DXC: https://github.com/microsoft/DirectXShaderCompiler/wiki/Porting-shaders-from-FXC-to-DXC ; 2021-01-30; NCSA; HLC; done
- DXC docs/SPIR-V.rst and DXIL.rst: https://github.com/microsoft/DirectXShaderCompiler/tree/main/docs ; 9c9779de (2026-12-18); NCSA; HLC; partial: optimization, types, layout, control flow, barriers, wave; DXIL precise, denormals, fma
- LLVM DirectX back end usage: https://llvm.org/docs/DirectXUsage.html ; LLVM 24 dev; Apache-2.0 with LLVM exception; HLC; done

## NVIDIA

- Advanced API Performance: Shaders: https://developer.nvidia.com/blog/advanced-api-performance-shaders/ ; 2023-09-01; not stated; DSK; done (summarizing fetch)
- Advanced API Performance: Async Compute and Overlap: https://developer.nvidia.com/blog/advanced-api-performance-async-compute-and-overlap/ ; 2021-10-22; not stated; DSK; done (summarizing fetch)
- Advanced API Performance: Barriers: https://developer.nvidia.com/blog/advanced-api-performance-barriers/ ; 2021-10-22; not stated; DSK; done (summarizing fetch)
- Peak-Performance-Percentage method: https://developer.nvidia.com/blog/the-peak-performance-analysis-method-for-optimizing-any-gpu-workload/ ; 2019-06-21; not stated; DSK, PRF; done
- Thread-group ID swizzling: https://developer.nvidia.com/blog/optimizing-compute-shaders-for-l2-locality-using-thread-group-id-swizzling/ ; 2020-07-16; not stated; DSK; done (summarizing fetch)
- CUDA C++ Best Practices Guide: https://docs.nvidia.com/cuda/pdf/CUDA_C_Best_Practices_Guide.pdf ; release 13.5; NVIDIA terms; DSK; partial: coalescing, banks, occupancy
- Nsight Graphics page and Shader Profiler guide: https://docs.nvidia.com/nsight-graphics/UserGuide/shader-profiler.html ; 2026.4.1; not stated; PRF; partial

## AMD

- RDNA Performance Guide: https://gpuopen.com/learn/rdna-performance-guide/ ; 2023-03-22; not stated; DSK; done (summarizing fetch)
- Occupancy explained: https://gpuopen.com/learn/occupancy-explained/ ; updated 2024-06-26; not stated; DSK; done (summarizing fetch)
- GPC 2024 occupancy slides: https://gpuopen.com/download/GPC24_Occupancy_explained.pdf ; 2024; not stated; DSK; partial: part of the text
- Occupancy with large thread groups: https://gpuopen.com/learn/optimizing-gpu-occupancy-resource-usage-large-thread-groups/ ; 2017-05-24; not stated; DSK; done (summarizing fetch)
- FidelityFX SDK, SPD and Parallel Sort: https://github.com/GPUOpen-LibrariesAndSDKs/FidelityFX-SDK ; v1.1.4, c6efa6b; MIT; DSK, ALG; partial: other effects not read
- Radeon GPU Analyzer (page and README): https://gpuopen.com/rga/ ; 2.15.1; MIT (repo); PRF; partial
- Radeon GPU Profiler: https://gpuopen.com/rgp/ ; version not recorded; not stated; PRF; partial: search summary only

## Arm

- Arm GPU Best Practices Developer Guide: https://documentation-service.arm.com/static/67a62b17091bfc3e0a947695 ; 3.4 (101897_0304_10_en, 2025-01-31); Arm proprietary, facts only; MOB; partial: chapters 2, 3, 5, 7-10
- Immortalis-G925 Fragment Prepass: https://developer.arm.com/community/arm-community-blogs/b/mobile-graphics-and-gaming-blog/posts/immortalis-g925-the-fragment-prepass ; undated; not stated; MOB; done
- Mali Offline Compiler learning path: https://learn.arm.com/learning-paths/mobile-graphics-and-gaming/ams/malioc/ ; undated; not stated; MOB; partial
- Mali Offline Compiler User Guide: https://documentation-service.arm.com/static/64d48d03d266282e0131d8f7 ; 8.1 (101863_0801_00_en); Arm non-confidential; PRF; partial

## Qualcomm

- Adreno GPU on Mobile: Best Practices: https://docs.qualcomm.com/bundle/publicresource/80-78185-2/topics/mobile_best_practices.md ; 80-78185-2, revision not seen; Qualcomm proprietary; MOB; partial: last ~30k characters unread
- Adreno low-power gaming blog: https://www.qualcomm.com/developer/blog/2025/08/optimize-performance-and-graphics-for-adreno-gpu-low-power-gaming ; 2025-08; not stated; MOB, PRF; done (PRF: partial)
- Meta RenderDoc fork, Vulkan shader stats: https://developers.meta.com/horizon/documentation/unreal/ts-renderdoc-shaderstats/ ; undated; not stated; MOB; done (Adreno statistics)

## Android

- Game optimization tips: https://developer.android.com/games/optimize/optimization-tips ; undated; not stated; MOB; done
- AGI, ADPF thermal, fixed performance mode: https://developer.android.com/agi ; undated; CC BY 4.0 site default (not checked); PRF; done

## Apple

- Tech Talk 111373, Metal shader performance: https://developer.apple.com/videos/play/tech-talks/111373/ ; undated; Apple proprietary; MOB; done
- WWDC23 10127, optimize GPU renderers: https://developer.apple.com/videos/play/wwdc2023/10127/ ; 2023; Apple proprietary; MOB; done
- GPU occupancy, inspecting shaders, TBDR articles: https://developer.apple.com/documentation/xcode/inspecting-shaders ; undated; Apple proprietary; MOB; done
- Optimizing GPU performance: https://developer.apple.com/documentation/xcode/optimizing-gpu-performance ; undated; not stated; PRF; partial: index page

## Intel

- Xe-LP API developer guide: https://www.intel.com/content/www/us/en/developer/articles/guide/lp-api-developer-optimization-guide.html ; 2023-03-31; not stated; DSK; done (summarizing fetch)
- Arc A-series (Xe-HPG) guide: https://www.intel.com/content/www/us/en/developer/articles/guide/arc-a-series-gaming-api-developer-optimization.html ; 2022-06-20; not stated; DSK; done (summarizing fetch)
- GPA Optimize Shaders: https://www.intel.com/content/www/us/en/docs/gpa/user-guide/2023-2/optimize-shaders.html ; 2023.2; not stated; DSK; done (summarizing fetch)
- GPA Optimize Shader Execution: https://www.intel.com/content/www/us/en/docs/gpa/cookbook/2024-4/optimize-shader-execution.html ; 2024-12-12; not stated; DSK; done (summarizing fetch)
- oneAPI GRF modes: https://www.intel.com/content/www/us/en/docs/oneapi/optimization-guide-gpu/current/small-register-mode-vs-large-register-mode.html ; current; not stated; DSK; done (summarizing fetch)
- GPA overview (end-of-life notice): https://www.intel.com/content/www/us/en/developer/tools/graphics-performance-analyzers/overview.html ; 2025.1 final; not stated; PRF; done

## PowerVR

- PowerVR Graphics Recommendations: https://docs.imgtec.com/performance-guides/graphics-recommendations/html/index.html ; undated; not stated; MOB; partial: precision, Z pre-pass, sorting, sampling, registers, MSAA, on-chip memory, flow control, scalar (some text via summarizing fetch)

## Khronos

- Vulkan Guide: tile-based rendering, shader memory layout, subgroups, HLSL: https://docs.vulkan.org/guide/latest/ ; latest; CC BY 4.0 per repo (not stated on page); HLC, MOB; done for those pages
- Vulkan Tutorial, mobile compute optimization: https://docs.vulkan.org/tutorial/latest/Advanced_Vulkan_Compute/12_Mobile_and_Embedded_Compute/03_mobile_optimization.html ; latest; licence not stated; MOB; done
- SPIRV-Cross README: https://github.com/KhronosGroup/SPIRV-Cross ; no revision recorded; Apache-2.0; HLC; partial: README only

## Algorithms

- GPU Gems 3 ch. 39, parallel prefix sum: https://developer.nvidia.com/gpugems/gpugems3/part-vi-gpu-computing/chapter-39-parallel-prefix-sum-scan-cuda ; 2007; not stated; ALG; done
- GPU Gems 2 ch. 46, improved GPU sorting: https://developer.nvidia.com/gpugems/gpugems2/part-vi-simulation-and-numerical-algorithms/chapter-46-improved-gpu-sorting ; 2005; all rights reserved; ALG; done
- Levien, Prefix sum on portable compute shaders: https://raphlinus.github.io/gpu/2021/11/17/prefix-sum-portable.html ; 2021-11-17; not stated; ALG; done
- Merrill and Garland, decoupled look-back: https://research.nvidia.com/publication/2016-03_single-pass-parallel-prefix-scan-decoupled-look-back ; NVR-2016-002; not stated; ALG; done
- b0nes164 GPUPrefixSums: https://github.com/b0nes164/GPUPrefixSums ; 98d93a4; MIT; ALG; done for README and the Unity port
- b0nes164 GPUSorting: https://github.com/b0nes164/GPUSorting ; 09a6081; MIT; ALG; partial: benchmark chart images not read
- GPU Programming Primitives course notes: https://gpuopen.com/download/publications/GPU_Programming_Primitives_for_Computer_Graphics.pdf ; SIGGRAPH Asia 2023; authors, ACM personal and classroom use; ALG; partial
- Vello compute stages: https://github.com/linebender/vello ; b14c41d; Apache-2.0 OR MIT OR Unlicense; ALG; partial: stage list, bump allocator, one setup kernel
- NVIDIA CCCL CUB block_load.cuh: https://github.com/NVIDIA/cccl ; 88352de; Apache-2.0 / BSD-style per component; ALG; partial: load notes only
- Crossref metadata for Sorensen et al. (OOPSLA 2021) and Smith, Levien, Owens (SPAA 2025): https://doi.org/10.1145/3485508 , https://doi.org/10.1145/3694906.3743326 ; n/a; n/a; ALG; partial: metadata and abstracts, papers not read

## Independent research

- Lagarde, inverse trigonometry on GCN: https://seblagarde.wordpress.com/2014/12/01/inverse-trigonometric-functions-gpu-optimization-for-amd-gcn-architecture/ ; "Version 2.0"; not stated; NUM; done
- Drobot, ShaderFastLibs: https://github.com/michaldrobot/ShaderFastLibs ; v0.41; MIT; NUM; done
- Drobot, Low Level Optimizations for GCN: https://michaldrobot.com/wp-content/uploads/2014/05/gcn_alu_opt_digitaldragons2014.pdf ; 2014-05-11; not stated; NUM; done
- Persson, Low-level Shader Optimization (2014): https://www.slideshare.net/DevCentralAMD/lowlevel-shader-optimization-for-nextgen-and-dx11-by-emil-persson ; 2014; not stated; NUM; done from the slide transcript
- Jarzynski and Olano, Hash Functions for GPU Rendering: https://jcgt.org/published/0009/03/02/ ; JCGT 9(3), 2020; CC BY-ND 3.0; NUM; partial: supplemental code not read
- Reed, Hash Functions for GPU Rendering: https://www.reedbeta.com/blog/hash-functions-for-gpu-rendering/ ; 2021-05-21; CC BY 4.0; NUM; done
- Quilez articles (noacos, smin, normalsSDF, morenoise, raymarchingdf): https://iquilezles.org/articles/ ; undated; not stated; NUM; done for those five
- Giesen, A trip through the Graphics Pipeline, parts 7 and 8: https://fgiesen.wordpress.com/2011/07/08/a-trip-through-the-graphics-pipeline-2011-part-7/ ; 2011-07; not stated; NUM; done for those two parts
- Aaltonen, No Graphics API: https://www.sebastianaaltonen.com/blog/no-graphics-api/ ; 2025-12-16; not stated; NUM; partial: first 100k characters
- Keinert et al., Enhanced Sphere Tracing: https://doi.org/10.2312/stag.20141233 ; STAG 2014; not stated; NUM; partial: abstract only
- Williams, Waterman, Patterson, Roofline: https://www2.eecs.berkeley.edu/Pubs/TechRpts/2008/EECS-2008-134.pdf ; 2008; not stated; PRF; partial: search summary only
- NUM's own CPU float32/float16 emulation: [num/](num/) ; this repository; n/a; NUM; done (E2, no GPU)

## Engines

- Filament, Physically Based Rendering: https://google.github.io/filament/main/filament.html ; no version; not stated on page (repo Apache-2.0); NUM; partial: mediump, clamping, pre-exposure sections

## Compilers

- LLVM AMDGPU usage: https://llvm.org/docs/AMDGPUUsage.html ; LLVM 24 dev; Apache-2.0 with LLVM exception; HLC; partial: first 100k characters
- Mesa NIR docs and source: https://gitlab.freedesktop.org/mesa/mesa ; dda9bd99; MIT; HLC; partial: pass list, unroll, peephole select, preamble, uniform atomics, ALU division

## Profiling tools

- RenderDoc counter docs: https://renderdoc.org/docs/window/performance_counter_viewer.html ; no version; not stated; PRF; done
- PIX GPU captures: https://learn.microsoft.com/en-us/windows/win32/direct3dtools/pix/articles/gpu-captures/pix-gpu-captures ; 2025-07-10; not stated; PRF; done
- Shader Playground README: https://github.com/tgjones/shader-playground ; no revision; licence not checked; PRF; partial
- FLIP: https://github.com/NVlabs/flip ; v1.7; BSD-3-Clause; PRF; done

Vendor tool pages (RGA, RGP, Nsight, Mali and Adreno compilers, Intel GPA) are listed under their vendor.

## Not reviewed

Task-file section 3 sources no domain read. "No reason given" means no findings file says why.

- Unity: UnityCsReference; unity.com how-to and blog pages, including the high-end graphics and shader-variant articles (no reason given). Shader object fundamentals and writing-custom landing pages (landing pages); URP analyze-your-project (URP package docs). All 6000.6 URLs were replaced by 6000.7 (decision in PROGRESS.md). Shader Graph's online docs and Custom Function page (bundled 17.7.0 source read instead).
- Microsoft: HLSL reference root, programming guide, intrinsic function list, shader constants, DirectX developer blog, DirectX-Graphics-Samples and MiniEngine (MiniEngine seen only as the named origin of Unity's color pyramid) (no reason given).
- NVIDIA: CUDA programming guide and tuning guides, GPU Gems 1 and other GG2/GG3 chapters, RTX whitepapers, MathLib, NRD, RTXDI (no reason given). DSK: no current game-oriented guide found for RTX 50.
- AMD: GPUOpen performance index, FidelityFX manuals and the denoising, ambient occlusion, upscaling and filtering shaders, Radeon GPU Detective, ISA documentation, publications index (no reason given). DSK: no current game-oriented guide found for RDNA4.
- Arm: support article 102643, the best-practices introduction blog post, Performance Studio pages and counter docs (PRF: Streamline counter names not fetched).
- Qualcomm and Android: developer root, documentation 80-80020-19 (MOB read 80-78185-2 instead), game optimization landing page, gpuinspector.dev (the developer.android.com AGI page was read).
- Apple: Metal resources, Metal documentation and video index pages (no reason given).
- Intel: Gen11 guide, Intel Graphics Compiler (no reason given). DSK: no Battlemage/Xe2 guide found.
- PowerVR: Native_SDK; further guide topics (particles, sprites, lighting) listed by MOB as unread.
- Khronos: Vulkan-Samples, SPIR-V registry, SPIRV-Tools source, Vulkan memory model and synchronization documents (no reason given).
- Independent: Self Shadow, Advances in Real-Time Rendering, SIGGRAPH, HPG, Real-Time Rendering and Haines resource pages, GDC Vault (no reason given). Persson GDC 2013 deck: bot-check page, not opened.
- Engines: The Forge, Wicked Engine, Godot, Diligent Engine, Filament source (no reason given).
- Compilers: llvm-project source (no reason given).
- Tools: PIX devblog and hardware-counters page; Shader Playground site (PRF: uploading project source sends it to a third party).
