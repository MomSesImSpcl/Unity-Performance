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
// Pass data through state so the lambda captures nothing (C# 9 static lambdas enforce it). Text with
// numbers is where it is fast: a log line with 4 ints took 171 / 52 ns (IL2CPP / CoreCLR, 6000.7.1f1 players), a cached
// StringBuilder 434 / 70. Joining strings on Mono x64 it was not faster than string.Join or a cached StringBuilder.
// Key of 5 parts of 10 chars: string.Create 328 ns, Join 241, cached builder 254; 100 parts: 4,672 against
// 3,420 and 3,439 (Unity 6.6 Mono x64 runtime outside a player, i7-5930K, one quiet run; four loaded reruns reordered the three).

// Interop with collections:
Span<int> sl = CollectionsMarshal.AsSpan(list);        // the List<T>'s backing array (.NET 5+, CoreCLR only: not in Unity 6.6; no add/remove meanwhile)
ref var v = ref CollectionsMarshal.GetValueRefOrNullRef(dict, key);   // update a dictionary value without a second lookup (.NET 6+, CoreCLR only)
```

Limits and workarounds: `Span<T>` is a ref struct — it can't go in a field, into an async method, or into a lambda capture. When you need to "store it," use `Memory<T>` (which can be a field; take `.Span` when using it). In Unity, Span is fully available (2021.2+); CollectionsMarshal is unavailable in Unity 6.6: use an array instead of `List<T>`.

Other ref struct limits in C# 9 (Unity 6.6): no boxing or conversion to an interface, no use as a type argument, tuple element or array element, no fields outside another ref struct, no locals across `await` or `yield` (move span work into a synchronous helper; the C# 13 relaxation is unavailable). To keep span data beyond a call, store the owner (array, `Memory<T>`, pointer plus length) and recreate the span. Cost per backend (Unity 6.6, x64): in a linked IL2CPP build span indexing timed equal to array indexing; on Mono a span index loop is about 1.5x an array loop, and slicing removes no check.
