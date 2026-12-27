# Numbers: bit operations

Measurements behind [bit operations](../knowledge/coding/bit-operations.md), for doubts about a rule. You do not need them to apply it. Figures: Unity 6000.6.11f1 Windows x64 players (Mono, IL2CPP Master and Release) on an i7-5930K.

## Bit functions

- Over 4,096 `uint` inputs in Mono and IL2CPP Master players `lzcnt`, `countbits`, `reversebits` and `ceilpow2` took 1.3-3.4 ns per element, 6.1-9.4x faster than per-bit hand loops, and `tzcnt` 2.5-2.6x (its loop ran about one step per value here; loop costs follow the input); `rol` cost the same as `(x << k) | (x >> (32 - k))`, and so did `ror` except on IL2CPP Master (1.86 against 1.71 ns); nothing allocated.
- Nor do `math.lzcnt` and `math.countbits` need a hand form: over 4,096-element arrays `math.lzcnt` beat a De Bruijn table 1.6-1.8x for `uint` and 1.2-1.3x for `ulong`, `math.countbits` equalled hand SWAR on IL2CPP and took 8-11% less time on Mono, and a 256-entry byte table was 1.2-3.0x slower.
- IL2CPP Master and Release inline both and emit no `lzcnt`, `bsr` or `popcnt` (SSE2 baseline); Release still calls `math.tzcnt(ulong)` out of line.

## Bitset iteration

- Decoding 1,024 words at about 2, 8 and 25 set bits per word, the table beat `math.tzcnt` per set bit 1.9-2.1x on Mono, 1.5-1.6x in an IL2CPP Master player and 2.3-2.4x in Release (MSVC at the x64 SSE2 baseline; Release did not inline the fallback: a call per set bit); testing every position was 1.9-12x slower than the `math.tzcnt` loop and 3.9-18x slower than the table.

## Small lookup tables

- **Small lookup tables**: a `static readonly byte[]` table lookup carries a method-metadata test, a class-init test and a null and a bounds check (35 instructions in a Windows x64 IL2CPP Master player, MSVC 14.52); a `static ReadOnlySpan<byte> T => new byte[] { ... }` property has no null or bounds check when the index is provably below the constant length, but a class-init test of its declaring class (here one with a static constructor) plus a metadata test for the data blob, and was still slower; an arithmetic form has no tests.
- De Bruijn trailing-zero lookup in Windows x64 players, ns per call Mono / IL2CPP Master: array 2.26 / 2.54, span property 13.1 / 3.10, SWAR arithmetic 2.81 / 2.27. Which test costs the span form its time was not isolated; Burst and ARM64 not measured.
