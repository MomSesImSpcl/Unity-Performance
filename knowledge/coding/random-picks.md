# Weighted random picks: loot tables, spawn tables, card draws, chances

For code that picks one of several entries by weight. Where the result has value for other players (loot, card draws, paid packs) the server rolls, with another generator: [random results](rewards-time.md#random-results). Figures from Windows x64 players on one desktop CPU; changing weights measured in Unity 6.6, fixed weights in 6000.7.1f1 ([numbers](../../numbers/lookups.md#weighted-random-picks)).

## Fixed weights

The table does not change after it is built:

- **Precompute once.** A prefix-sum array with binary search and a Vose alias table were within 1.3x of each other at 5 entries; from 16 entries (Mono, Burst) or 64 (IL2CPP) the alias table won, at least 2.2x at 256.
- Draw the alias once (integer part = column, fraction = coin): with `System.Random` the two-draw form lost 1.2x to the prefix array at 5 entries on Mono and IL2CPP.
- **Cost of a hand alias table**: about 8-11 ns per pick on IL2CPP and CoreCLR and 12-26 ns on Mono, from 8 to 100,000 entries, 0 B per pick, while the prefix array grows with the size, up to 110-131 ns depending on the backend (sample generation excluded); at 8 entries the two tie on IL2CPP.
- Library pick: [Moira](https://github.com/mackysoft/Moira) 1.0.0 (MIT) `AliasWeightedSelector`, 12.2-18.7 ns on IL2CPP. It throws on a sample of exactly 1.0, which `UnityEngine.Random.value` can return: pass `Random.value * 0.99999994f` or a `[0, 1)` generator.
- **Other libraries**: check the picker before per-frame use: linear scans cost 0.6-1.0 µs per pick at 1,000 entries on IL2CPP, and one allocated 32-49 B per pick.

## Weights that change

One update plus one pick per operation, `int` weights:

- **Up to about 64 items** scan a flat weight array (in a Burst AVX2 job up to about 32).
- **Above that** use a 1-based Fenwick tree of n + 1 entries with a branch-free descent in the backend's form:
  - in Burst the shift mask `m = ~((r - v) >> 31)` (a ternary stays a branch there); it needs `r` and the node values non-negative and below 2^31;
  - on Mono and IL2CPP `m = v <= r ? -1 : 0` (compiled to `cmov`).
- With that descent the tree beat the scan from 64 items on Mono and IL2CPP (MSVC) and from 32 in a Burst AVX2 job; with an `if` descent the crossover lay between 64 and 128 on all three, so scan up to about 128 there.
- A prefix-sum array rebuilt per update lost to the tree at every size.
- Not measured: X64_SSE2 and X64_SSE4 Burst targets, clang-built IL2CPP, ARM64, skewed picks.

## Draws without replacement

A bag of counts: a Fenwick tree over the counts, 25-71 ns per draw at 8 to 1,000 entries on IL2CPP. Moira's `Bag` rescans per draw (73 ns at 8, 5.6 µs at 1,000).
