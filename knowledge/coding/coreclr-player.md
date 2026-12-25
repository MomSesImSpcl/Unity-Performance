# CoreCLR player (Unity 6.7, experimental)

For code that must also run in a CoreCLR player, and for speed there: compile surface, .NET 8+ libraries, garbage collector, pinning, JIT warm-up. Techniques per backend: [what works where](runtime-compatibility.md). Backend `#if` chains fall into `#else` there: [rule](build-runtime.md#which-runtime-runs-the-code).

## Platforms and compile surface

- **Where**: CoreCLR (Experimental) is a third scripting backend for Windows x86/x64/Arm64, macOS Arm64 and Linux x64 players; no other platform offers it, and Mono stays the default where several backends exist. Unity calls it a technical preview for functional testing, not for production.
- **Same compile surface**: code still compiles at C# 9 against .NET Standard 2.1, the only API level CoreCLR supports, while the player runs the .NET 10 class library. .NET 5+ APIs outside that surface (`CollectionsMarshal`, `System.Runtime.Intrinsics`, `GC.AllocateArray`) stay unavailable although the runtime has them. Project Auditor's Migrate to CoreCLR analysis flags precompiled DLLs that target anything but .NET Standard up to 2.1. A CoreCLR build always runs UnityLinker, even with stripping Disabled: a plugin that references an assembly outside the .NET 10 shared framework and the project fails there with `IL1009` while Mono and IL2CPP build; add the missing DLL (R3 1.3.1's netstandard2.0 `Microsoft.Bcl.TimeProvider` needs `Microsoft.Bcl.AsyncInterfaces` 6.0.0, netstandard2.1).
- **.NET 8+ libraries**: scripts cannot reference them (CS1705). Compile the calling code outside Unity and load it with `Assembly.LoadFrom`. In the player `AppContext.BaseDirectory` is an empty string, `NativeLibrary.TryLoad(path, assembly, searchPath, out handle)` throws `DllNotFoundException` for a missing library (the overload without an assembly returns false), and an HTTP/3 request through `HttpClient` throws `TypeInitializationException`: do not request HTTP/3 (6000.7.1f1, Windows x64).

## Stripping

- **Stripping level Medium** also strips the shipped `System.Private.CoreLib.dll`, which loses its ReadyToRun precompiled code. A small project's player (6000.7.1f1, Windows x64) got about 30% smaller, but about 2,600 more methods were JIT-compiled and the first growth of a tween library's pool took twice as long; warmed timings did not change ([numbers](../../numbers/coreclr.md#stripping-level-medium)). Reflection-only members are stripped as on Mono.

## Different behaviour

- **Different runtime**: RyuJIT with tiered compilation (a quick first compile, then a recompile of hot methods) and the generational .NET GC instead of Boehm. Incremental GC is unavailable and the `GarbageCollector` setter throws ([GC modes](gc-modes.md)); `GC.Collect` works on every backend. Burst works alongside CoreCLR. Mono and IL2CPP measurements in this knowledge base do not carry over.
- **Pinning**: `UnsafeUtility.PinGCObjectAndGetAddress` and `PinGCArrayAndGetDataAddress` are `[Obsolete]` in 6.7 (CS0618; they still work on Mono and IL2CPP) and throw `NotSupportedException` in the CoreCLR player, so third-party code that still calls them fails only there. Pin with `fixed` or `GCHandle.Alloc(obj, GCHandleType.Pinned)` plus `AddrOfPinnedObject`, released with `Free` instead of `ReleaseGCObject` ([costs](gchandle.md)).
- **String hashes**: `string.GetHashCode` is randomized per process (never persist or send it).

## Speed

Figures: 6000.7.1f1 Windows x64 release players, CoreCLR with stripping Disabled against Mono and IL2CPP Master; single-method micro-loops, so they move with code shape.

- **JIT warm-up**: a method with a loop starts as quick-JIT code, 3.6-5x slower than its optimized form in a test, its first calls (compiles included) up to 90x; called once per frame it reached full speed only after about 1.1 s at 60 fps ([numbers](../../numbers/coreclr.md#jit-warm-up)). `[MethodImpl((MethodImplOptions)512)]` (`AggressiveOptimization`, absent from the .NET Standard 2.1 reference but honoured) compiles one method optimized at its first call (about 0.23 ms, no dynamic PGO); `DOTNET_TC_QuickJitForLoops=0` does so for every loop method.
- **Calls**: sealed-typed and exact-type receivers cost a direct call, and an interface call with one implementation cost only slightly more; both were at least 2.5x faster than on Mono and IL2CPP ([numbers](../../numbers/coreclr.md#calls)). So `sealed` makes calls direct here, unlike on Mono and IL2CPP ([method calls](method-calls.md#virtual-and-interface-calls)).
- **Run-time code**: `DynamicMethod` and `Expression.Compile` emit real code; on IL2CPP the first throws and the second is interpreted ([rule](build-runtime.md#reflection-and-code-created-at-run-time)).
- **`Vector<T>`**: hardware-accelerated: a `float` sum ran more than 3x faster than with four scalar accumulators (AVX2, 8 floats; [numbers](../../numbers/coreclr.md#vectort)). Mono and IL2CPP: [SIMD](managed-simd.md).
- **Contended `lock`**: `Monitor` spins before it blocks, and .NET's `SpinLock` lost to `lock` from 6 threads ([numbers](../../numbers/coreclr.md#contended-lock)). Mono and IL2CPP: [locks](thread-sync.md#lock-and-spinlock).
- **Dictionaries**: `new Dictionary<string,T>()` starts on the non-randomized ordinal comparer; hits with `string` and `int` keys were faster than on Mono and IL2CPP ([numbers](../../numbers/coreclr.md#strings-and-dictionaries)).
- **Garbage**: the GC is generational: a gen-0 collection took 0.02 ms with 1,000,000 live objects, a full collection took slightly longer than on Boehm (22.7 against 17-20 ms). Per-frame garbage still causes spikes: with 12,000 small objects per frame the worst frame spent 3.7 ms on allocation ([numbers](../../numbers/coreclr.md#gc)).

## Timing a CoreCLR player

- **Measure in a player**: the Editor embeds Mono, so Play mode runs on Mono with its limits and domain reloads, and Editor profiling never shows CoreCLR behaviour. For a slow CoreCLR player the Manual says: compare like-for-like build types, measure start-up apart from steady state, separate first runs (JIT warm-up) from warmed-up runs, and leave Deep Profiling off. Windows CoreCLR players ship `UnityClrProfiler.dll` for Profiler support; Memory Profiler snapshots show CoreCLR VM native allocations as Untracked. Under Windows' Balanced power plan the clock drops while a core idles: sections timed right after a sleep, or short ones, ran up to 3x slower than the same code under load; use High performance or pair each timing with a reference call.
- Time only warmed code.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/scripting-backends/coreclr, https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/scripting-backends/intro, https://docs.unity.com/en-us/engine/6000.7/manual/analysis/performance-memory/managed-memory/disabling-garbage-collection
