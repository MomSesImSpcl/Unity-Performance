## Extension methods on hot paths

Split from [reuse and extension methods](../design/reuse-and-extensions.md). Extension methods follow the zero-allocation rules like any other code:

- **No interface-typed `this` on structs**: `static void Foo(this IShape s)` boxes every struct receiver. Use a generic constraint: `static void Foo<T>(this T s) where T : struct, IShape` ([boxing](boxing.md)). On IL2CPP each struct type gets its own specialized C++ copy of the method, so every struct type it is called with adds code size.
- **Structs over 8 bytes by `in`** (`this in PathNode node`) to avoid copies; the struct should be a `readonly struct`, or member calls on an `in` receiver make defensive copies ([C# 9+ tools](../compiler-runtime/function-pointers.md)). The gain depends on the backend, for a method that is not inlined: on Mono by value took 1.5x as long as `in` at 16 B, 2.1x at 32 B and 3.4x at 64 B (`long` fields; equal at 8 B, while 8-16 B `float` structs already took 2.4-2.7x); on IL2CPP Master and Release the two were within about one cycle up to 32 B, and by value, which copies the struct to a stack slot and calls the same body, cost more only at 64 B with all fields read (1.38x Master, 1.13x Release). Windows x64 players (Unity 6.6, i7-5930K); an inlined callee and Burst not measured.
- **`[MethodImpl(MethodImplOptions.AggressiveInlining)]` only when a measurement shows the call matters** ([inlining](../compiler-runtime/inlining.md)).
- No LINQ, closures or hidden allocations inside an extension a hot path calls; the caller can't see them.
