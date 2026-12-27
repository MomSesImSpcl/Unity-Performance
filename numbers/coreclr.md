# Numbers: CoreCLR player

Measurements behind the rules of the [CoreCLR player](../knowledge/coding/coreclr-player.md), for doubts about a rule. You do not need them to apply it. Figures: 6000.7.1f1 Windows x64 release players, CoreCLR with stripping Disabled against Mono and IL2CPP Master, i7-5930K; single-method micro-loops, so they move with code shape.

## JIT warm-up

- **JIT warm-up**: a method with a loop starts as quick-JIT code; a 4,096-element integer loop ran 3.6-5x slower than its optimized form, calls 1 and 3 cost 45x and 90x (compiles included). Called once per frame it reached full speed from call 68 (about 1.1 s at 60 fps), back to back after 0.2-0.7 s, then ran 12% faster than IL2CPP Master (3.0 against 3.4 µs). `[MethodImpl((MethodImplOptions)512)]` (`AggressiveOptimization`, absent from the .NET Standard 2.1 reference but honoured) compiles one method optimized at its first call (about 0.23 ms, no dynamic PGO); `DOTNET_TC_QuickJitForLoops=0` does so for every loop method. Time only warmed code.

## Calls

- **Calls**: sealed-typed and exact-type receivers cost a direct call (0.52-0.58 ns against 1.6-2.1 ns on Mono and IL2CPP; inlining and devirtualization not separated); an interface call with one implementation 0.64 ns (Mono 1.80, IL2CPP 3.00). `DynamicMethod` and `Expression.Compile` emit real code: a compiled expression delegate cost 1.78 ns (IL2CPP interprets it: 577 ns).

## `Vector<T>`

- **`Vector<T>`**: hardware-accelerated (AVX2 here, 8 floats): a float sum took 0.13 ns per element against 0.44 with four scalar accumulators and 0.91 with one. Mono and IL2CPP: [SIMD](../knowledge/coding/managed-simd.md).

## Contended lock

- **Contended `lock`**: `Monitor` spins before it blocks: 23, 40, 65 and 53 ns per operation at 1, 2, 6 and 12 threads, against 64-267 ns on Mono and 99-345 ns on IL2CPP; .NET's `SpinLock` lost to `lock` from 6 threads (86 and 164 ns). Mono and IL2CPP: [locks](../knowledge/coding/thread-sync.md#lock-and-spinlock).

## Strings and dictionaries

- **Strings**: `string.GetHashCode` is randomized per process (never persist or send it), but `new Dictionary<string,T>()` starts on the non-randomized ordinal comparer: a string-key hit cost 16.6 ns (Mono 85.2, IL2CPP 29.9) and an `int`-key hit 4.1 ns (14.7, 15.2).

## GC

- **GC**: generational: a gen-0 collection took 0.02 ms with 1,000,000 live objects, where every Boehm collection took 17-20 ms; a full collection 22.7 ms. Allocating 12,000 small objects per frame for 300 frames cost 0.20 ms per frame (Boehm incremental 0.87-0.88 ms), with 18 gen-0 collections pausing 1.9-3.0 ms in total; the worst frame's allocation section took 3.7 ms (Boehm incremental 4.4-4.7, non-incremental 31-43).

## Stripping level Medium

- **CoreCLR player**: Medium also strips the shipped `System.Private.CoreLib.dll`, which loses its ReadyToRun precompiled code. A small project's player shrank from 117 to 83 MB, but about 2,600 more methods were JIT-compiled by the same point and PrimeTween's first pool-growth hitch doubled (27.6 against 13.2 ms); warmed timings did not change (6000.7.1f1, Windows x64, i7-5930K). Reflection-only members are stripped as on Mono.
