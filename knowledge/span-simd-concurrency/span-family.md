# The Span family, collection internals, SIMD, and concurrency


## 1. The Span family: one language for zero copying

```csharp
// The core idea: every API dealing with "a contiguous run of memory" takes ReadOnlySpan<T>
// or writes Span<T>. Callers can pass an array, a slice, stack memory, or pooled memory —
// zero copying and zero allocation throughout.

// Parsing (replaces the whole Substring/Split family):
ReadOnlySpan<char> line = raw;
int comma = line.IndexOf(',');
int id = int.Parse(line[..comma], NumberStyles.Integer, CultureInfo.InvariantCulture); // on the slice — no substring allocation
// InvariantCulture for protocol text: correctness, not speed. From UTF-8 bytes, Utf8Parser.TryParse was 1.9x (Mono) and
// 1.3x (IL2CPP) faster than int.TryParse(chars, NumberStyles.Integer, InvariantCulture) per 8-digit field (Windows x64 players)

// Formatting (replaces ToString + concatenation):
Span<char> buf = stackalloc char[32];
value.TryFormat(buf, out int written);                 // int, float, double → characters, 0 B (Unity's DateTime.TryFormat allocates)
// int: 46 / 22 ns (Mono / IL2CPP, Windows x64 players) against 172 / 95 ns and 39 / 44 B for ToString(), with or
// without InvariantCulture; float measured with "G9" and InvariantCulture on Mono x64 only (0 B, 0.57 µs)

// string.Create: string construction with one allocation, written in place
string s = string.Create(len, state, (span, st) => { /* fill span directly */ });

// Interop with collections:
Span<int> sl = CollectionsMarshal.AsSpan(list);        // the List<T>'s backing array (.NET 5+; no add/remove meanwhile)
ref var v = ref CollectionsMarshal.GetValueRefOrNullRef(dict, key);   // update a dictionary value without a second lookup (.NET 6+)
```

Limits and workarounds: `Span<T>` is a ref struct — it can't go in a field, into an async method, or into a lambda capture. When you need to "store it," use `Memory<T>` (which can be a field; take `.Span` when using it). In Unity, Span is fully available (2021.2+); CollectionsMarshal requires a matching .NET version, and where it isn't available, fall back from List to an array.
