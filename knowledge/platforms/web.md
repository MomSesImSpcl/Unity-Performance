## Web (Unity Web / WebGL)

Open only when the project ships a Unity Web (WebGL) build. Mobile browsers also count as mobile: open [mobile](mobile.md) too.

### Frame rate

- Keep **`Application.targetFrameRate = -1`** (the default) on Web. The browser then drives frames at its animation rate, usually the display refresh in Firefox and Chrome; **Safari always caps at 60 fps**. Browsers enforce vsync.
- The frame budget still covers everything (60 fps = 16.66 ms), and WebAssembly adds overhead: profile, do not assume.

### Publishing and Player settings

| Setting | Value | Why |
|---|---|---|
| Compression Format | **Brotli** (needs https or localhost); Gzip only when the server or CDN cannot serve Brotli | Smallest download |
| Decompression Fallback | **Disabled**, server configured to serve pre-compressed files | Fallback slows startup and drains mobile batteries |
| Strip Engine Code | **On** | Removes unused engine code, smaller build. Modules and physics: [build size modules](build-size-modules.md) |
| Enable Exceptions | **None** when exceptions only end execution; otherwise enable WebAssembly 2023 | Less exception code (size not measured). Not for fewer checks: in 6.6 the default, Explicitly Thrown Exceptions Only, already emits C# array access without bounds or null checks |
| WebAssembly 2023 | **On** (default in new projects); turning it off is deprecated and will be removed; off only for browsers older than Firefox 89, Chrome 91 or Safari 16.4 | Smaller code, native Wasm exceptions, SIMD128 auto-vectorization for code Emscripten compiles (IL2CPP output, engine, plug-ins built from source); Burst code stays scalar |
| Code Optimization | **Maximum Size Reduction with LTO** when Wasm size limits matter most; **Disk Size with LTO** is the Manual's mobile Web pick; when scripts are the bottleneck, measure **Runtime Speed with LTO** against both (LTO builds are very slow); Disk Size during development | `.wasm` against the default Shorter Build Time, one small 6000.7.1f1 project (gzip -9 in brackets): Disk Size -26.1% (-16.4%), with LTO -25.5% (-16.0%); Maximum Size Reduction -30.6% (-19.6%), with LTO -30.8% (-19.7%); Runtime Speed with LTO +4.5% (+7.1%). Headless Chrome CPU kernels (High performance power plan): LTO cut a 200k `Array.Sort` 30% in every mode (21-22 against 31-32 ms); Maximum Size Reduction with LTO matched Runtime Speed with LTO, without LTO it was slowest (up to 40%); scene frame time not measured. Unity's averages: Maximum Size Reduction about 28.5% less code for 5.25% more frame time (6.19% with LTO), Disk Size 21.35% for 4.56%. |

General stripping rules: [IL2CPP and compile time](../coding/build-settings.md#managed-stripping-and-linker-files). What gets SIMD128, and threads on Web: [Web SIMD and threads](web-simd-threads.md). WebGPU, Graphics settings stripping, GPU choice: [Web graphics](web-graphics.md).

- `StreamingAssets` on Web is a URL: read it with `UnityWebRequest`; file-system APIs fail.

### Profiling

- Besides the Unity Profiler, use **Firefox Profiler** (call stacks, flame graphs) and **Chrome DevTools** (Performance tab for frames and CPU, Network tab for load times).
- **Remote Frame Debugging does not work on WebGL**; inspect draw calls in the Editor or another platform build.
- The Player's Web diagnostics overlay shows JS memory only in Chrome and Edge (not on iOS). On cross-origin isolated pages (multithreaded builds) it reads `measureUserAgentSpecificMemory`, so Used JS Memory lags by seconds and Total JS Memory is missing: do not read it as the current frame's value.
