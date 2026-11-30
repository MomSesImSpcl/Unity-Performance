# The Span family, collection internals, SIMD, and concurrency


## 1. The Span family: one language for zero copying

```csharp
// The core idea: every API dealing with "a contiguous run of memory" takes ReadOnlySpan<T>
// or writes Span<T>. Callers can pass an array, a slice, stack memory, or pooled memory —
// zero copying and zero allocation throughout.

// Parsing (replaces the whole Substring/Split family):
ReadOnlySpan<char> line = raw;
int comma = line.IndexOf(',');
int id = int.Parse(line[..comma]);                    // Parse directly on the slice — no substring allocation

// Formatting (replaces ToString + concatenation):
Span<char> buf = stackalloc char[32];
value.TryFormat(buf, out int written);                 // number → characters, zero allocation

// string.Create: string construction with one allocation, written in place
string s = string.Create(len, state, (span, st) => { /* fill span directly */ });

// Interop with collections:
Span<int> sl = CollectionsMarshal.AsSpan(list);        // the List<T>'s backing array (.NET 5+; no add/remove meanwhile)
ref var v = ref CollectionsMarshal.GetValueRefOrNullRef(dict, key);   // update a dictionary value without a second lookup (.NET 6+)
```

Limits and workarounds: `Span<T>` is a ref struct — it can't go in a field, into an async method, or into a lambda capture. When you need to "store it," use `Memory<T>` (which can be a field; take `.Span` when using it). In Unity, Span is fully available (2021.2+); CollectionsMarshal requires a matching .NET version, and where it isn't available, fall back from List to an array.
