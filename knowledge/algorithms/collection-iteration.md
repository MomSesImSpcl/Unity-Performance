## Iterating collections: enumerators and per-element cost

Split from [collection internals](collection-internals.md) (Unity 6.6).

| Fact | Optimization |
|------|---------|
| Struct enumerators: `foreach` over List/Dictionary/HashSet allocates nothing; **boxes once upcast to an interface reference**. Allocation-free is not cost-free: a `List<T>` costs a call per element (`get_Item` in `for`, `Enumerator.MoveNext` in `foreach`) on Mono and in IL2CPP Release (no `/GL`), while IL2CPP Master (`/LTCG`) inlines both and keeps their checks. Sums over 4,096 `int`s in Windows x64 players, against an array loop: `List<int>` `for` 3.5-3.7x on Mono, 4.5-4.7x in IL2CPP Release, 1.35-1.5x in Master; `foreach` 4.6x, 6x and 2.6x; `IList<int>` and `IEnumerable<int>` loops 7.7-10.5x on Mono and 13-21x on IL2CPP; a 2-stage struct-functor pipeline with force-inlined members still cost 2-8x a hand loop on Mono and IL2CPP. NDK clang at `-O2` without LTO also calls per element (Android Master ThinLTO not checked) | Don't widen a collection to `IEnumerable<T>` before iterating on a hot path. In hot loops iterate an array or your own array plus count (`for` and `foreach` over a local array give the same code); where a `List<T>` stays, keep `Count` in a local (4-11% faster on Mono, IL2CPP Master and Release). In Burst, `foreach` over native containers inlines fully |
