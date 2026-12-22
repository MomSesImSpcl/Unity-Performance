## Web: SIMD and threads [Web]

Open when hot C# code must run fast in a Unity Web build or code uses threads. Settings: [Web](web.md). Memory and job scheduling: [Web memory, loading](web-memory-loading.md).

### SIMD
- Wasm SIMD128 has one fixed 128-bit width. Emscripten maps SSE (up to SSE4.2) and Neon headers onto it; only lane-wise 128-bit forms are native, while variable shifts, gathers, float-to-int conversions and most 64-bit Neon forms are slow or scalar.
- Unity 6.6 compiles IL2CPP output and the engine with `-msimd128 -msse4.2` only when Target WebAssembly 2023 is on (default for new projects) or implied by wasm64 (Maximum Memory Size over 4 GB). With it off, no code gets SIMD128.
- C# gets SIMD on Web only from clang auto-vectorizing IL2CPP code, with WebAssembly 2023 on and Code Optimization Runtime Speed with LTO. In built 6000.6.11f1 players that vectorized `int` sum and min/max, a `Span<float>` saxpy and `float4` math, but not array store loops (the array length is reloaded after every store under `-fno-strict-aliasing`, so iterate a `Span<T>`) or an early-exit byte search. Maximum Size Reduction compiles at `-Oz`, which in one 6.6 build (Disk Size then) left the loops Runtime Speed with LTO vectorized scalar, only `float4` struct math kept SIMD128; Disk Size is now `-Os` (vectorization not checked).
- Burst has no SIMD128 option: Burst code on Web is scalar under every setting. Its output is a finished WASM32 object that Emscripten's LTO cannot re-optimize, and it is linked only with WebAssembly 2023 on; with it off a Burst job runs as IL2CPP code.

### Threads
- Managed C# threads are unavailable on Web. `System.Collections.Concurrent` synchronization is replaced by empty functions; `Interlocked` and `Volatile` have real effect only inside Burst jobs; `Monitor` and most wait handles do nothing; `Task.Run`, `TaskFactory.StartNew`, async file I/O, `HttpClient` and `WebClient` cause an unrecoverable browser hang; `System.Timers.Timer` and `System.Threading.Timer` callbacks never run, so `CancellationTokenSource` timeouts never cancel, and `Task.Delay` never completes (6000.7.1f1, Chrome): time out waits with `Awaitable` (`WaitForSecondsAsync` completes) and frame or `Time` checks instead.
- Use `Awaitable`, `UnityWebRequest` and Burst jobs instead. Burst jobs run multithreaded since 6.4 with Enable Native C/C++ Multithreading and the cross-origin isolation headers.
