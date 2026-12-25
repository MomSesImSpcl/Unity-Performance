## Web: memory, GC, loading, caching [Web]

Open when a Unity Web build crashes on memory, loads slowly or stutters. Settings and budgets: [Web](web.md). Allocation rules: [garbage](../coding/garbage.md).

### Memory
- The Unity heap is one contiguous block that grows up to **Maximum Memory Size** (2048 MB by default and recommended, at most 16384 MB; Firefox and Chrome have known bugs above 2048 MB). Growth can crash the app if the browser finds no contiguous block, so keep the heap small and measure with the Profiler.
- **Memory Growth Mode** defaults suit desktop. Mobile browsers need the advanced options: set **Initial Memory Size** to the app's typical heap use.
- A Maximum Memory Size above 4 GB needs WebAssembly64 (Burst works with it since 6.7), which adds code size and run-time overhead; use a lower value if not needed.

### Garbage collection
- GC runs only when no managed code runs, at the end of each frame (a WebAssembly stack-inspection limit). Per-frame garbage that grows linearly can add up to quadratic memory use: `str += "foo"` 100,000 times allocated about 15 GB in the manual's example.
- Pre-allocate final sizes (`StringBuilder` capacity, `List<T>` capacity), call `TrimExcess()` after shrinking a container that held several MB, and avoid per-frame delegate or event registration.
- Burst jobs bypass the GC, and so does `NativeArray<T>` with every allocator: the GC never frees it, so dispose each one.

### Loading
- All asset data must be downloaded before content starts. Move assets to AssetBundles or Addressables to keep the main data and loader scene small; defer non-essential assets until after load.
- A loaded bundle stays whole in memory (no file-system caching on Web): unload unused ones promptly with `AssetBundle.Unload`.
- Bundles decompress on the main thread after download and block it. LZMA is unavailable; bundles use LZ4. Add Brotli or gzip at the server for a smaller download.
- Classes used only in a bundle can be stripped from the main build: set `BuildPlayerOptions.assetBundleManifestPath`.
- **Data Caching** (Publishing Settings) keeps `.data` in IndexedDB, which can hold files over the HTTP cache limit. Override `cacheControl(url)` in a custom Web template only to change defaults: `must-revalidate`, `immutable` or `no-store`. Bundle URLs must return `must-revalidate` to stay cached. Save files on Web: [save files](../coding/save-files.md#web).

### Runtime
- Background tabs: some browsers throttle to about 1 update per second; content runs only with **Run In Background**. `Time.time` then advances slowly while `Time.maximumDeltaTime` is under 1 s.
- Jobs without Burst run on the main thread; Burst jobs (Native C/C++ Multithreading on) use workers. Schedule from the main thread; call `Complete()` late (`LateUpdate`), and schedule managed jobs that depend on Burst jobs in `LateUpdate`.
- To save fill rate on high-DPI screens, set `devicePixelRatio` (for example 1) in the Web template; `matchWebGLToCanvasSize=false` stops the automatic canvas sync.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/webgl/develop/memory, https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/webgl/develop/performance, https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/webgl/develop/caching, https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/webgl/building-distribution/assetbundles, https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/webgl/develop/web-multithreading/burst, https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/webgl/develop/canvas-size
