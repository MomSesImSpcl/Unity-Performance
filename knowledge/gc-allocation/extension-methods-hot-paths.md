## Extension methods on hot paths

Split from [reuse and extension methods](../design/reuse-and-extensions.md). Extension methods follow the zero-allocation rules like any other code:

- **No interface-typed `this` on structs**: `static void Foo(this IShape s)` boxes every struct receiver. Use a generic constraint: `static void Foo<T>(this T s) where T : struct, IShape` ([boxing](boxing.md)). On IL2CPP each struct type gets its own specialized C++ copy of the method, so every struct type it is called with adds code size.
- **Large structs by `in`** (`this in PathNode node`) to avoid copies; the struct should be a `readonly struct`, or member calls on an `in` receiver make defensive copies ([C# 9+ tools](../compiler-runtime/function-pointers.md)).
- **`[MethodImpl(MethodImplOptions.AggressiveInlining)]` only when a measurement shows the call matters** ([inlining](../compiler-runtime/inlining.md)).
- No LINQ, closures or hidden allocations inside an extension a hot path calls; the caller can't see them.
