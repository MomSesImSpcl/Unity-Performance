# C# code-level optimization: zero GC on hot paths


Hot path, defined: code that runs every frame or at high frequency — Update/LateUpdate/FixedUpdate, coroutine loop bodies, UI refresh, network send/receive, and object spawn/destroy peaks. **The target in these places is GC Alloc = 0 B/frame.** Non-hot paths (initialization, low-frequency callbacks) needn't be held to this standard; readability comes first there.

## 1. Complete inventory of GC allocation sources (identify them one by one)

### 1. Boxing

Happens when a value type converts to object or an interface reference — the most insidious allocation source:

```csharp
// ✗ Common ways to box
object o = 42;                          // explicit
string s = $"hp:{hp}";                  // C# 9: String.Format boxes hp ("hp:" + hp: no box, int.ToString() + Concat, still a temp string)
Debug.Log(someInt);                     // the parameter is object
e.Equals((object)f); e.CompareTo(f);    // enum members that box; on Mono also HasFlag with a non-constant argument, and ToString
// a struct instance calling a non-overridden Equals/GetHashCode → allocates on the ValueType base path, except IL2CPP's GetHashCode on all-int fields (GetHashCode: Mono 32 B, IL2CPP 0 B; with a long field Mono 112 B, IL2CPP 80 B)
foreach (var x in (IEnumerable<int>)list) // reference conversion, no box; foreach over the interface boxes the struct enumerator

// ✓ Fixes
// Generic APIs / concrete types, constrained: an unconstrained T.Equals(T) binds to Object.Equals(object) and boxes
// the argument for every value type, int included (Mono and IL2CPP); where T : IEquatable<T> makes it a direct call.
// Under IL2CPP OptimizeSize the shared body also pays runtime generic lookups. Use a cache or StringBuilder for strings.
// Enum dictionary keys and EqualityComparer<TEnum>.Default do not box in Unity 6.6 (Mono and IL2CPP): no custom comparer.
```

### Default struct equality

A struct without its own `Equals`/`GetHashCode` used as a key (`Dictionary`, `HashSet`, `Contains`, `IndexOf`, `EqualityComparer<T>.Default`) takes the slow `ValueType` path. Unity 6.6 x64 Mono and IL2CPP players (i7-5930K): 30-2,400 ns and 0-176 B per `Equals`/`GetHashCode` call, against 1-23 ns and 0 B with `IEquatable<T>`. Mono boxes receiver and argument, IL2CPP the argument; fields other than `int` (`long`, `float`, enums, nested structs) come back boxed in a new `object[]` on both. The hash XORs all fields, so swapped or equal values collide: key sets collapsed to 32 or 79 distinct hashes and dictionary hits ran about 100-1,800x slower. On IL2CPP the hash is a per-type constant XOR the fields (libil2cpp `ValueType.cpp`), so an `(x, y)` key on a 256 x 256 grid has only 256 distinct hashes (an A* sample: 400-600x slower per node). The hash seed is a runtime address: never persist it. Fix: `IEquatable<T>`, `Equals(object)` and a mixing `GetHashCode` (`System.HashCode.Combine`).

In `Dictionary` a struct key without `IEquatable<T>` boxes the argument per hash-matching entry (hashing bypasses the comparer); a key with only `Equals(object)` boxes per compared entry.

### Generic value cast to an interface

`value is IFoo f` or `(IFoo)(object)value` (IL `box !T`, then `isinst` or `castclass`) allocates on every call on Mono and IL2CPP, even when `T` is a struct (a struct-functor LINQ library: 32-64 B and 99-226 ns per element). Call through a constrained type parameter instead (`where TFunc : struct, IFunc<T>`): no box. `if (typeof(T) == typeof(int)) { int v = (int)(object)value; }` is folded and does not box.
