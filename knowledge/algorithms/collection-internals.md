## 2. Collection internals and selection

| Fact | Optimization |
|------|---------|
| List/Dictionary/StringBuilder growth = a new array + a full copy (doubling) | **Whenever capacity is predictable, pass it to the constructor** — the cheapest optimization there is, one line |
| A Dictionary lookup = hash + bucket chain scan; string keys hash on every lookup | Prefer int/enum keys for hot-path dictionaries; for string keys consider pre-hashing or switching to IDs |
| `dict[key]` throws when the key is absent | `TryGetValue` does one lookup; for "look up then modify," GetValueRefOrNullRef avoids the second |
| HashSet.Contains O(1) vs List.Contains O(n) | Switch membership tests to HashSet above n ≈ 16; but at very small n (≤8), a List linear scan is faster (cache-friendly, no hashing) |
| Struct enumerators: `foreach` over List/Dictionary/HashSet allocates nothing; **boxes once upcast to an interface reference** | Don't widen a collection to `IEnumerable<T>` before iterating on a hot path |
| Read-only hot lookup tables (.NET 8+) | `FrozenDictionary` / `FrozenSet`: slow to build, faster to look up than Dictionary (optimized purely for reads); build once at startup |
| High-throughput queues | A ring buffer (array + head/tail pointers) instead of `Queue<T>`; for multiple producers use `Channel<T>` |
| Sorting | `Span.Sort` / `Array.Sort` sort in place; avoid OrderBy (it allocates a whole LINQ pipeline); use a heap for top-K rather than a full sort |
