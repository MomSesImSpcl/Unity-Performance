# Memory access: random lookups, prefetch, index or reference, strides, buffer offsets, code cache

For loops that jump through memory instead of walking one array from start to end. Layout first: [data layout](data-layout.md). All figures are from Windows x64 players on a Haswell-E desktop CPU.

## Links between elements: index or reference

- An `int` index into a struct array beat a class reference past L2 on Mono and IL2CPP: 1.2-1.8x in random order; in allocation order 1.1x on Mono and 3.2x on IL2CPP ([numbers](../../numbers/memory-access.md#links-between-elements)). In L1 class nodes won only on Mono in allocation order (1.8x).
- Untimed on Apple, whose cores speed up reference chasing, not index walks.
- **Packed indices**: `ushort` was fastest on both backends. A 24-bit index read with `Unsafe.ReadUnaligned<uint>` plus a mask cost 1.1-1.2x an `int` index on IL2CPP but 5.5-6.2x on Mono (three byte loads 1.8-1.9x).

## Many independent random lookups in Burst

For a frame that performs many independent random lookups (hash probes, tree descents, spatial-grid queries for many agents) over data beyond L2. Tested with Burst 2.0.0, AVX2, one thread, on tables of 1 to 256 MB; smaller tables not timed ([numbers](../../numbers/memory-access.md#batched-lookups)).

- **Batch independent lookups**: advance a batch of queries one step each per iteration, with per-lane state in local variables, instead of finishing one query before starting the next. The core overlaps independent misses; a dependent chain exposes each one.
- **Batch size**: 16 queries at a time were the fastest batch from 8 MB on (32 were 2-8% slower there); at 1 MB 32 were faster still. 16 at a time ran 4.4x faster than one at a time with 1-8 MB tables, 2.4x at 64 MB and 1.75x at 256 MB.

## Prefetch in Burst

- **Default: leave prefetch out.** Exceptions that the figures below show: batches of 4 or 8 lanes, independent lookups with a heavy body, a bare lookup body over a table far beyond the cache.
- **`Common.Prefetch`** in Burst (`Unity.Burst.Intrinsics`): `Common.Prefetch(pointer, ReadWrite, Locality)` compiles to `prefetcht0`/`t1`/`t2`/`nta` by locality on X64_SSE4 and AVX2 (the write hint gives the same instructions as a read, never `prefetchw`) and to `prfm` on ARM64; which cache level each hint fills differs by microarchitecture.
- **With batched lookups**: batch first, and with 16 lanes leave prefetch out: from 8 MB on it slowed them by 7-12% (at 1 MB it helped, 1.11x). A prefetch of each lane's next address one round ahead helped batches of 4 lanes (at least 1.13x) and 8 lanes (at least 1.06x).
- **With independent lookups and a heavy body** (`acc += Mix(T[Idx[i]])`, a 12-step dependent body, prefetching `T + Idx[i + d]`): at least 2x faster at the best distance `d`, 4 elements ahead for a 4 MB (L3-resident) table and 8-16 for a 256 MB one. Distance 1 gave about half of the time saved; 64 was slower than 4 at 4 MB ([numbers](../../numbers/memory-access.md#prefetch-distance); Mono player only, IL2CPP not timed).
- **With a bare lookup-and-add body**: `HighTemporalLocality` gained nothing at any distance. `NoTemporalLocality` gained 8-10% at 256 MB and nothing at 4 MB, so leave prefetch out except for tables far beyond the cache.
- So prefetch paid only when the body left misses exposed, placed several iterations ahead (more for DRAM-resident than for L3-resident data). In other loop shapes leave it out: it can slow the code down. If you time one, keep a prefetch only when it gains.

## Power-of-two strides and row widths

- Pad power-of-two row widths and chunk strides that a loop walks across rows (down a column) when the touched lines fit L1 or L2. Such strides cost while the touched lines would fit a cache level: every 256th against every 257th `int` cost 3.4-4x over 32 KB of lines, 1.8x over 128 KB and nothing past L2 (Windows x64 Mono and IL2CPP Master players, 32 KB L1D and 256 KB L2; IL2CPP Release not timed; [numbers](../../numbers/memory-access.md#strides-and-offsets)).
- Binary search over 2^20 elements cost 1.10-1.15x as much as over 2^20 + 123.

## Two buffers read and written in step

- Keep buffers read and written in step off small positive offsets: in a forward `dst[i] = f(src[i])` loop a destination 4-16 bytes after the source modulo 4 KB cost 12-20% on Mono and IL2CPP (4K aliasing). Equal offsets and offsets of 64 bytes or more cost nothing; other loop shapes not timed ([numbers](../../numbers/memory-access.md#strides-and-offsets)).
- Unity's allocators put equal-size buffers at equal offsets modulo 4 KB (managed arrays of 2-4 KB, `UnsafeUtility.Malloc`, `NativeArray` Persistent and Temp; not TempJob), so two whole buffers of equal size from one of these allocators, walked from index 0, are fine. A destination slice that starts 4-16 bytes further in than the source slice is not.

## Code cache

- Code must be loaded from memory when not cached. Calling a function from few places, ideally in one loop per frame, means it is loaded at most about once per frame instead of at scattered call sites, which eases instruction-cache and decoded-µop-cache pressure.
- Inlining and unrolling pull the other way: they remove calls and enable vectorization but grow the code. Forcing `[MethodImpl(AggressiveInlining)]` on a large helper called from several sites makes the copies compete for instruction cache; Burst already inlines small helpers itself. Which wins depends on the workload and the core.
- Many MonoBehaviours of one type work against this: [one loop per type](data-layout.md#struct-or-class).
