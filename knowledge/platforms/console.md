## Console (Xbox and PlayStation)

Open only when the project ships on Xbox or PlayStation. Platform-holder documentation (registered developers only) overrides this page.

### Memory

- Budget from the **lowest-spec console's RAM**, and only a share of it (for example 80%): not all physical memory is free to the game (a hypervisor may reserve some). Developer kits can report more memory than retail units.

### Addressables group settings

| Setting | Console | Windows |
|---|---|---|
| AssetBundle Compression | **Uncompressed** (the filesystem compresses better, and LZ4 blocks efficient patching) | LZ4 |
| AssetBundle CRC | **Disabled** (trusted local filesystem; CRC adds load time) | Enabled, Including Caching if tampering matters |
| Bundle Naming Mode | **Filename** (hash names break console patching) | — |

### Build

- **PlayStation** (IL2CPP only): use faster IL2CPP optimization levels during development; for profiling and release select **Optimized Compile, Remove Unused Code, Optimized link**. General IL2CPP rules: [IL2CPP and compile time](../compiler-runtime/il2cpp-compile-time.md).

### Audio

- **Xbox: XMA** instead of Vorbis or MP3 (Microsoft suggests 8:1 to 15:1 compression). **PlayStation: ATRAC9** (less CPU than Vorbis or MP3). Sample rate 44.1 kHz; 48 kHz is usually unnecessary.

### GPU and CPU rendering

- Turn on **Graphics Jobs**, mode **Split** (Player > Other Settings > Graphics Jobs Mode; DX12 and Vulkan). Gains grow with draw call count; prefer Split over the legacy and native modes.
- **Avoid tessellation shaders** except where they clearly pay off (tree bark).
- **Use compute shaders instead of geometry shaders** to generate or modify vertex data; geometry and vertex work can run twice per frame (depth prepass and shadow pass).
- Watch **wavefront occupancy** in the console GPU tools: low occupancy alone is not bad; raise it only when memory latency stalls the shader, since it does nothing for ALU-bound work (AMD); too many wavefronts thrash the cache ([occupancy](../shaders/gpu-desktop-architectures.md)).
- Use **Async Compute** to fill idle GPU time, for example running compute work during shadow map passes, which do little pixel work. It pays only when the overlapped passes load different units; two cache- or bandwidth-heavy passes collide (AMD, NVIDIA): keep measured wins.
- Post-processing assets made for PC can be too heavy on console: measure them with the native profiler. GPU rules for all platforms: [GPU load](../rendering-engine/gpu-load.md).

### Tools

- **PIX** (Xbox and Windows, DirectX 12) and **Razor** (PlayStation); Superluminal also supports Xbox and PlayStation.
