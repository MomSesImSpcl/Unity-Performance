# Numbers: struct parameters, copies, operators, returns

Measurements behind [data layout](../knowledge/coding/data-layout.md#pass-read-and-change-structs-without-copies) and [struct copies](../knowledge/coding/struct-copies.md), for doubts about a rule. You do not need them to apply it. Setup unless stated: Windows x64 players, i7-5930K.

## Parameters

- Timed in Windows x64 players (non-inlined call per element, 8-16 B `float` structs): on Mono `in` pays from 8 B (5.9 against 14.2-15.7 ns per call by value); on IL2CPP Master by value and `in` cost the same up to 16 B (the ABI copy is real but cheap); larger structs and ARM64 not timed.
- In time (Windows x64 players, non-inlined calls, 8-16 B structs) `in` was 2.4-2.7 times faster than by value on Mono already at 8 B, while IL2CPP Master showed no difference up to 16 B ([data and types](../knowledge/coding/data-layout.md#pass-read-and-change-structs-without-copies)).

## Elements of arrays and lists

Rule: [elements](../knowledge/coding/struct-copies.md#elements-of-arrays-and-lists).

- Over 4,096 32-byte structs in Windows x64 players, copies cost 1.6-1.8x a `ref` loop for reads and 4.2x for updates on Mono; on IL2CPP a copying array `foreach` cost no more than a `ref` loop in Master and Release (in Master it loads only the fields it reads), while copy-modify-write-back cost 1.45x a `ref` update and a `List<T>` get-modify-set 2.4x in Master and 13x in Release.

## Operators

Rule: [operators](../knowledge/coding/struct-copies.md#operators-on-large-structs).

- Summing a 256-element struct array into a local accumulator in Windows x64 players, the operator cost 3.6x (32 B), 4.4x (64 B) and 12x (128 B) the instance form on Mono, and 1.0x, 2.8x and 1.6x on IL2CPP Master (Release not timed; no form allocated); a static `Add(ref a, in b)` was 1.2-1.6x slower than the instance form at 64-128 B on both backends.

## Returns

Rule: [returning structs](../knowledge/coding/struct-copies.md#returning-structs).

- Burst does the same only above 16 B, so return at most 16 B there: a non-inlined 24 B return cost 6.6-6.8 against 1.8 ns by `ref` (3.7x; Burst 2.0.0, AVX2, Windows x64 Mono and IL2CPP Master players, i7-5930K).

## Reading binary layouts

Rule: [file and network formats](../knowledge/coding/struct-layout.md#file-and-network-formats).

- **Reading network/file binary layouts per backend** (Windows x64 players): `BinaryPrimitives.ReadInt32LittleEndian` cost 15.8 ns per read on Mono against 0.86 ns for `Unsafe.As<byte, int>` after one record check, and 0.68 against 0.55 ns on IL2CPP Master: keep it out of Mono hot loops ([serialization and packets](../knowledge/coding/bytes-files.md#read-messages-and-binary-files)).
