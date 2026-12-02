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
| Enable Exceptions | **None** when exceptions only end execution; otherwise enable WebAssembly 2023 | Less exception code and fewer runtime checks |
| WebAssembly 2023 | **On** if you can require Firefox ≥ 89, Chrome ≥ 91, Safari ≥ 16.4 | Smaller code (BigInt, bulk memory, SIMD and more) |
| Code Optimization | **Disk Size with LTO** for release builds (LTO builds are very slow); Disk Size during development | Smallest code |

General stripping rules: [IL2CPP and compile time](../compiler-runtime/il2cpp-compile-time.md).

### Profiling

- Besides the Unity Profiler, use **Firefox Profiler** (call stacks, flame graphs) and **Chrome DevTools** (Performance tab for frames and CPU, Network tab for load times).
- **Remote Frame Debugging does not work on WebGL**; inspect draw calls in the Editor or another platform build.
