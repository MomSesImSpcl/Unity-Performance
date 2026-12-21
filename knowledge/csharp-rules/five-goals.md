# C# coding standards: goals

## 1. Goals for every line you write

The goals must be met; the approach is yours.

1. **Peak algorithmic efficiency**: think about the optimal order of magnitude before you start. What can be precomputed isn't computed at runtime, what can be incremental isn't done in full, what can be event-driven isn't polled (as a recommended default: a value that changes every frame can be cheaper to poll, and event-driven progression needs the signal-trust audit of [universal rule 10](universal-hard-rules-8-11.md)).
2. **Space discipline**: choose by access pattern, allocate by budget. Predictable capacities must be pre-set; caches must have a cap and an invalidation policy.
3. **Zero GC on hot paths**: zero allocation within a frame in C# — eliminate boxing, closures, LINQ, string concatenation, and temporary collections. For per-language specifics see [C#/Unity language hard rules](csharp-language-rules.md).
4. **High cohesion, low coupling**: single responsibility, one-directional dependencies. For the criteria see [cohesion criteria](../design/cohesion.md) and [coupling criteria](../design/coupling.md).
5. **Consistent naming and style**: names must read as semantics, carrying units and direction. For C# specifics see [casing quick reference](../design/casing.md) and [semantic naming rules](../design/semantic-naming.md).
