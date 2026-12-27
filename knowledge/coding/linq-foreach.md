# LINQ calls and `foreach`: what allocates, and what to write instead

For code that replaces or judges LINQ (`Any`, `First`, `Count`, `Where`, `Select`, `ToList`, `All`, `FirstOrDefault`), `yield return` methods and `foreach` loops.

- LINQ is **banned** on hot paths as a policy, though not every call allocates. Use for loops plus a reused List.
- What the calls allocate in Unity 6.6, which ships the pre-.NET 5 System.Linq, on sources held as `IEnumerable<int>` (Windows x64 Mono and IL2CPP Master players, Release not timed; [numbers](../../numbers/garbage.md#linq-calls)):

  | Call | Garbage per call |
  | --- | --- |
  | `Count()`, `First()`, `Last()`, `ElementAt()` on a `List<int>` or `int[]`; `Count()` also on a `HashSet<int>` | 0 B |
  | `Any()` on a non-empty collection | one enumerator, 32-48 B (0 B on an empty array): replace it with `Count` or `Length` |
  | `Any(p)`, `First(p)`, `Count(p)` | one enumerator, 32-48 B |
  | `Where(p).Any()`, `.First()`, `.Count()` | one iterator, 48-80 B |

- `Where`, `Select` and `ToList` allocate an iterator or a result container, plus a delegate when the lambda captures ([closures and delegates](delegates.md)).
- A `yield return` method allocates a state machine on every call.

## `foreach`

- **Hot-path parameters take concrete types** wherever possible (`List<T>`, `T[]`, `Dictionary<K,V>`): over an interface reference such as `IEnumerable<T>` or `IList<T>`, `foreach` boxes the enumerator. Which types have struct enumerators, and `foreach` over a `Transform`: [zero garbage](garbage.md#linq-foreach-and-iterators).

## Where a predicate stays

- Where a predicate stays, the methods of the concrete `List<T>` or array (`Find`, `FindIndex`, `Exists`, `TrueForAll`, `RemoveAll`, and the `Array` statics) are the allocation-free middle ground: an index loop over the backing array in the class-library source, with no enumerator, unlike `First(p)`, `Any(p)` or `All(p)`.
- `List<T>.ForEach`, `RemoveAll` and `Find` make one delegate call per element; they allocate only for a capturing lambda or a method group.
- `TrueForAll` and `Find` ran at least 3.6x faster than `All(p)` and `FirstOrDefault(p)`, which allocated a 33-41 B enumerator per call (Windows x64 players; [numbers](../../numbers/garbage.md#predicate-methods-of-listt)).
- **Against a hand loop over a `List<T>`**: the hand loop skips the delegate call, but it was only as fast as `TrueForAll` and `Find` on IL2CPP, and slower on Mono, as the `List<T>` indexer checks version and bounds.
