# Post-processing per platform

Open when: a post chain ships on a specific GPU class, or costs differ between platforms.

[Tile GPUs](../shaders/gpu-tile-based.md), [desktop GPUs](../shaders/gpu-desktop-architectures.md), [bandwidth math](bandwidth-math.md), [compute or fragment](postfx-compute.md).

- **No vendor rule transfers**: AMD's guide: full-screen compute up to ~2% faster than a quad; Arm and Qualcomm advise fragment post on tilers (compression, tile write-back). Verify each platform: GPU time and DRAM bytes A/B.
- **Desktop discrete**: a 1080p RGBA16F pass at 60 Hz is ~2 GB/s (read, write), ~0.3% of RTX 2080 Ti's 616 GB/s (theory): taps, ALU and resolution dominate. Sampled targets compress less on AMD; `ColorMask RGB` on RGBA is a partial write (decompress). NVIDIA compresses only targets above 512x512 and prefers R11G11B10 to RGBA16F.
- **Integrated**: DRAM (Intel: also the last-level cache) is shared with the CPU, so measure under game CPU load. Intel Gen11+ bins too, so don't-care loads and stores pay there; an unused UAV flag can cost compression.
- **Mali**: compute or storage writes disable AFBC; Bifrost compresses neither B10G11R11 nor RGBA16F, Valhall RGBA16F only from G710; MSAA surfaces never compress, so resolve on tile. Grain, dither or jitter change every tile and void transaction elimination (theory). Verify: Streamline external bytes.
- **Adreno**: compute, alias or mutable-format images disable UBWC; a lone full-screen pass may run unbinned (direct mode); more targets and samples mean more bins. On GLES 3.0 Adreno 3xx URP swaps ACES for Neutral in HDR grading. Verify: AGI GMEM loads and stores per pass.
- **Apple**: compute-written (`shaderWrite`) or `pixelFormatView` textures lose lossless compression; Apple's demo post was sampler-bound, and RGBA32F samples at quarter rate: keep LUTs and noise in RGBA8 or RGBA16F. Verify: Xcode limiter counters.
- **Consoles (public only)**: no public post guidance; use the native profiler. STP picks its higher-quality filter on PC and console; Switch runs `half` as 16-bit; HDRP advises Quarter Bloom at 4K.
- **[XR]**: two 2048² eyes are about 4K of pixels per pass (theory), every effect per eye. Uber and FinalPost draw the visibility mesh: masked pixels skip shading, but the target is loaded or cleared (`Write`). TAA needs MSAA off; STP is not supported untethered: use on-tile post or none there. Foveation: [XR resolution](../platforms/xr-resolution-foveation.md).
- **Web**: WebGPU renders B10G11R11 only with an optional feature; without it the HDR target likely falls back to RGBA16F, doubling post bytes (log `SystemInfo.IsFormatSupported` for Blend). No framebuffer fetch on WebGPU; no Tile-Only on WebGL.
- **URP 2D Renderer**: same per-frame LUT and Uber; no temporal upscalers; renderer Post-processing off strips passes and shaders. Any URP renderer: Nearest-Neighbor upscaling fails with post on.
- **[mobile] High-DPI**: cost follows pixels (3120x1440 is 2.2x 1080p): lower Render Scale (UI stays native) before trimming effects; Fixed DPI also scales UI. Compare GPU time at minute 1 and 10 (throttling); drop post first.

Sources: https://documentation-service.arm.com/static/67a62b17091bfc3e0a947695, https://docs.qualcomm.com/bundle/publicresource/80-78185-2/topics/mobile_best_practices.md, https://developer.apple.com/documentation/metal/optimizing-texture-data, https://gpuopen.com/learn/rdna-performance-guide/, https://www.w3.org/TR/2026/CRD-webgpu-20261116/, https://docs.unity.com/en-us/engine/6000.7/manual/xr/graphics/untethered-device-optimization
