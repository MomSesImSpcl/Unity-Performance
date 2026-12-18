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
| Strip Engine Code | **On** | Removes unused engine code, smaller build |
| Enable Exceptions | **None** when exceptions only end execution; otherwise enable WebAssembly 2023 | Less exception code (size not measured). Not for fewer checks: in 6.6 the default, Explicitly Thrown Exceptions Only, already emits C# array access without bounds or null checks |
| WebAssembly 2023 | **On** (default in new 6.6 projects); off only for browsers older than Firefox 89, Chrome 91 or Safari 16.4 | Smaller code, native Wasm exceptions, SIMD128 auto-vectorization for code Emscripten compiles (IL2CPP output, engine, plug-ins built from source); Burst code stays scalar |
| Code Optimization | **Disk Size with LTO** for release builds where mobile browsers limit Wasm size; when scripts are the bottleneck, measure **Runtime Speed with LTO** against it (LTO builds are very slow); Disk Size during development | Smallest code. It compiles at `-Oz`, which runs no loop vectorizer: in one 6.6 build (about 24% less wasm) the loops Runtime Speed with LTO vectorized stayed scalar; only `float4` struct math kept SIMD128 |

General stripping rules: [IL2CPP and compile time](../compiler-runtime/il2cpp-compile-time.md). What gets SIMD128, and threads on Web: [Web SIMD and threads](web-simd-threads.md).

### Profiling

- Besides the Unity Profiler, use **Firefox Profiler** (call stacks, flame graphs) and **Chrome DevTools** (Performance tab for frames and CPU, Network tab for load times).
- **Remote Frame Debugging does not work on WebGL**; inspect draw calls in the Editor or another platform build.
