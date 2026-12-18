## PC (Windows, macOS, Linux standalone)

Open only when the project ships a desktop standalone build.

- **Textures**: BC7 for high quality, DXT1 (BC1) for low or normal quality (also the choice for Xbox One and PlayStation 4). General texture rules: [assets and memory](../rendering-engine/assets-memory.md).
- **Audio**: 44.1 kHz sample rate; 48 kHz is usually unnecessary.
- **Mesh colliders**: keep **Use Fast Midphase** enabled (the faster PhysX 4.1 mid-phase algorithm for physics queries). General rules: [physics](../physics/physics.md).
- **Graphics Jobs Mode: Split** on DX12 or Vulkan, as on console (see [console](console.md)).
- **Addressables on Windows**: LZ4 bundle compression; AssetBundle CRC Enabled, Including Caching only if file tampering matters (comparison with console in [console](console.md)).
- **Frame Debugger attached to a desktop player**: enable Run In Background in the build.
- **Native profilers**: Superluminal (paid; Windows, Xbox, PlayStation), Intel VTune (free; user-mode Hotspots also runs on non-Intel CPUs, hardware event sampling such as Microarchitecture Exploration needs a genuine Intel CPU), AMD uProf (AMD hardware), NVIDIA Nsight (NVIDIA GPUs), PIX (Windows, DirectX 12), Samply (open source, Firefox Profiler UI), Tracy (free; samples on Windows and Linux; Unity markers need a native plug-in), Linux perf (free; hardware counters on any CPU vendor). Unity tools first: [profiling tools](../measurement/profiling-tools.md).
- **Symbols for native profilers**: add IL2CPP's `GameAssembly.pdb` from the `<Product>_BackUpThisFolder_ButDontShipItWithYourGame` folder and the Editor's engine PDBs to the symbol path. C# line mapping needs `--emit-source-mapping` in the additional IL2CPP arguments; readable Burst names need Force Debug Information or a Development build.
- **Mono JIT frames** get names only on Windows: in ETW-based tools (WPR/WPA, PerfView, Superluminal; `UNITY_DISABLE_ETW_PROFILING=1` removes the providers) and in VTune for Development players started with the undocumented `-profiler-enable-vtune-markers` flag (which also forwards Unity markers). No tool names them on Linux players; profile IL2CPP there.
- **Burst CPU targets**: a default 6.6 Windows x64 player ships X64_SSE2 and AVX2 Burst code, not SSE4 as the 6.6 Manual says. At startup Burst runs the best compiled target the CPU supports, else the lowest (SSE2). 95.32% of Steam machines have AVX2 (Steam Hardware Survey, November 2026).
