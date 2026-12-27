# Numbers: linked elements, batched lookups, prefetch, strides

Measurements behind [memory access](../knowledge/coding/memory-access.md), for doubts about a rule. You do not need them to apply it. Each section names its setup; the CPU is an i7-5930K (Haswell-E).

## Links between elements

- When one is needed, an `int` index into a struct array beat a class reference past L2 on both backends (linked-list walk, one thread, fresh heap, Windows x64 Mono and IL2CPP Master players: 1.2-1.8x in random order; in allocation order 1.1x on Mono, 3.2x on IL2CPP); in L1 class nodes won only on Mono in allocation order (1.8x).

## Batched lookups

Figures: Burst 2.0.0 (built into Unity 6.6), AVX2 target, one thread, 4 KB pages, a Windows x64 Mono player, i7-5930K (Haswell-E), a `uint` table of random values with 16 dependent steps per query; the IL2CPP Master player was within 3% except 4-lane batches at 64 and 256 MB (4-7%). Tables below 1 MB not timed.

- 16 chains in flight ran 4.4x faster than one at a time with 1-8 MB tables, 2.4x at 64 MB and 1.75x at 256 MB, and were the fastest batch from 8 MB on (32 chains 2-8% slower there); at 1 MB 32 chains were faster still (5.2x).
- In the batched lookups, a prefetch of each lane's next address one round ahead helped 4-lane batches 1.13-1.39x and 8-lane batches 1.06-1.28x, but slowed 16-lane batches 7-12% from 8 MB on (1.11x faster at 1 MB).

## Prefetch distance

- **Prefetch distance** (independent lookups `acc += Mix(T[Idx[i]])`, prefetching `T + Idx[i + d]`; Mono player only, IL2CPP not timed): with a 12-step dependent multiply-shift-add body per element, `Common.Prefetch` cut the time per lookup 2.0-2.6x at the best distance, 4 elements ahead for a 4 MB (L3-resident) table and 8-16 for a 256 MB one; distance 1 gave 53-56% of the time saved, and 64 was 11-15% slower than 4 at 4 MB.
- With a bare lookup-and-add body, `HighTemporalLocality` gained nothing at any distance and `NoTemporalLocality` 8-10% at 256 MB, none at 4 MB.

## Strides and offsets

- **Power-of-two distances and strides** (Windows x64 Mono and IL2CPP Master players on Haswell-E, 32 KB L1D and 256 KB L2; IL2CPP Release not timed): Unity's allocators put equal-size buffers at equal offsets modulo 4 KB (managed arrays of 2-4 KB, `UnsafeUtility.Malloc`, `NativeArray` Persistent and Temp; not TempJob).
- In a forward `dst[i] = f(src[i])` loop equal offsets cost nothing, but a destination 4-16 bytes after the source modulo 4 KB cost 12-14% on Mono and 12-20% on IL2CPP (4K aliasing); an offset of 64 bytes or more did not, so keep buffers read and written in step off small positive offsets (other loop shapes not timed).
- Power-of-two strides and row widths cost while the touched lines would fit a cache level: every 256th against every 257th `int` cost 3.4-4x over 32 KB of lines, 1.8x over 128 KB and nothing past L2, and binary search over 2^20 elements 1.10-1.15x 2^20 + 123.
