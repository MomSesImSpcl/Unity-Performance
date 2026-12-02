## 2. Structure and data layout

- **struct vs class**: use struct for small, short-lived data processed in groups (no GC + cache friendly); pass by value at ≤16 B, and above that use an `in` parameter plus `readonly struct` (which eliminates defensive copies). Avoid copying large mutable structs around.
- **Span<T> / stackalloc**: for small temporary buffers use `Span<byte> tmp = stackalloc byte[64]` — zero heap allocation. For slicing and parsing (network packets, strings) use `ReadOnlySpan<char>` + `slice` instead of Substring. Both IL2CPP and modern Mono support it.
- **Jagged vs multidimensional arrays**: `T[][]` or a flattened 1-D array is faster than `T[,]` (the latter goes through a slower bounds-checking path).
- **Cache locality**: for large volumes of homogeneous data, [SoA](aos-to-soa.md) (splitting a struct array into several arrays) plus sequential iteration is an order of magnitude faster than jumping randomly through an object graph — this is exactly the theoretical basis of ECS; see [ECS / DOTS](../jobs-burst-dots/ecs-dots.md).
- **Avoid exception-based control flow on hot paths**: try/catch itself is free, but `throw` is extremely expensive; use `TryGetValue` on a dictionary rather than catching KeyNotFound.
