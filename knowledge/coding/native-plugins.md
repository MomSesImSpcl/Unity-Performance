# Native plug-ins: `[DllImport]`, P/Invoke, marshaling, call cost, calls from Burst

For C# that calls C, C++ or system libraries. The timings and the results for `bool`, `char` and arrays come from Windows x64 Mono and IL2CPP Master players (6000.6.11f1); ARM64 was not measured. Native code that calls C#: [callbacks](build-runtime.md#native-code-that-calls-c) and [`[UnmanagedCallersOnly]`](function-pointers.md#function-pointers).

## Parameters and return values

- **Strings and structs differ per backend**: `CharSet.Auto` passes UTF-16 on every IL2CPP platform and UTF-8 on Mono outside Windows (parameters, `char[]`, struct fields); a `LayoutKind.Auto` struct throws on every P/Invoke; IL2CPP marshals a plain array field in a struct as a COM SAFEARRAY, which fails outside Windows desktop.
- **`bool` return**: declare `[return: MarshalAs(UnmanagedType.U1)]` or return `byte`/`int`. A default `bool` return reads a 4-byte `BOOL` on IL2CPP, so a 1-byte native `bool` returning false read `true` 1,000 times of 1,000 (garbage above the low byte), while the Mono player reads the low byte only.
- **`char` parameter**: declare `CharSet.Unicode` or pass `ushort`. A default `char` parameter reaches native code truncated to 8 bits on IL2CPP only (0x141 arrives as 0x41).
- **Arrays**: pass blittable arrays or a `fixed` pointer. **Non-blittable arrays**: Mono copies a non-blittable array argument (`bool[]`, structs with `bool`) onto the calling thread's stack: at 1 MB of native copy on the main thread (1 MB reserve) it threw `StackOverflowException`, while IL2CPP copied 128 MB through the heap.

## Call cost

- **Mono**: every native call goes through a non-inlined wrapper (6-9 ns) with no GC transition, so `[SuppressGCTransition]` does nothing. The wrapper costs about as much as cheap native work ([`Math.Sin` against native `sin`](../../numbers/method-calls.md#math-calls-on-mono)), so batching native calls pays more there than on IL2CPP.
- **IL2CPP**: for a trivial C function `delegate* unmanaged[Cdecl]` was 1.6x faster than `[DllImport]` (on Mono both cost the same), and `[DllImport("__Internal")]` to an IL2CPP C++ source plug-in was the cheapest, because MSVC link-time code generation inlined it ([numbers](../../numbers/native-plugins.md#cost-per-call)).
- `[DllImport("__InternalDynamic")]` (IL2CPP) resolves the symbol at runtime instead of link time, for plug-ins linked in only in some builds; the Unity Manual says it costs slightly more per call than `__Internal` (not timed).

## Calls from Burst

Tested in the 6000.6.11f1 Editor (Burst 2.0.0, Windows x64), not in players.

- **Errors**: `SetLastError = true` compiles without a message and is ignored (`Marshal.GetLastWin32Error` read 0 after the job), so have the plug-in return its error: a result code, an `out` parameter, or its own `GetLastError` wrapper called right after in the same job, which read the right value.
- Never call `Marshal.GetLastWin32Error` inside a Burst job: it compiles, then cannot bind at load and turns Burst off for the jobs compiled with it ([Editor fallback](burst-build-settings.md)).
- `v64`, `v128` and `v256` by value fail with BC1064; by `ref` they compiled and gave correct results.
