### 3. LINQ and iterators

LINQ is **banned** on hot paths (`Where/Select/Any/First/ToList` all allocate enumerators, delegates, or result containers), and a `yield return` method allocates a state machine on every call. Use for loops plus a reused List.

`foreach` itself allocates nothing over concrete types like List, arrays, and Dictionary (struct enumerators); but over an **interface reference** such as `IEnumerable<T>` / `IList<T>` it boxes the enumerator — so hot-path parameters should take concrete types wherever possible.
