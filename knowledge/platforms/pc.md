## PC (Windows, macOS, Linux standalone)

Open only when the project ships a desktop standalone build.

- **Textures**: BC7 for high quality, DXT1 (BC1) for low or normal quality (also the choice for Xbox One and PlayStation 4). General texture rules: [assets and memory](../rendering-engine/assets-memory.md).
- **Audio**: 44.1 kHz sample rate; 48 kHz is usually unnecessary.
- **Mesh colliders**: keep **Use Fast Midphase** enabled (the faster PhysX 4.1 mid-phase algorithm for physics queries). General rules: [physics](../rendering-engine/physics.md).
- **Graphics Jobs Mode: Split** on DX12 or Vulkan, as on console (see [console](console.md)).
- **Addressables on Windows**: LZ4 bundle compression; AssetBundle CRC Enabled, Including Caching only if file tampering matters (comparison with console in [console](console.md)).
- **Frame Debugger attached to a desktop player**: enable Run In Background in the build.
- **Native profilers**: Superluminal (paid; Windows, Xbox, PlayStation), Intel VTune (Intel CPUs only), AMD uProf (AMD hardware), NVIDIA Nsight (NVIDIA GPUs), PIX (Windows, DirectX 12), Samply (open source, Firefox Profiler UI). Unity tools first: [profiling tools](../measurement/profiling-tools.md).
