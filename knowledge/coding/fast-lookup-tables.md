# Faster than `Dictionary`: hand hash tables, span keys, frozen tables, sparse sets, membership filters

For lookups that are among your hottest code. The rules that come first (capacity, keys, scan or hash): [find, store and order things](lookups.md). Figures from Unity 6.6 Windows x64 players ([numbers](../../numbers/lookups.md)).

## Hand hash table

For lookup-heavy hot paths: a power-of-two chained table (fmix32 hash, `ref` return) beat `Dictionary<int,int>` at least 1.2x on IL2CPP Master at 1k to 1M random keys and on Mono at 1k and 64k, but was 1.1x slower on Mono at 1M keys with separate key, next and value arrays.

## Keys that are spans

6.6 has no alternate lookup, so a `Dictionary<string,T>` needs a string per span query. Write a span-aware hand table: `string[]` keys, `int[]` buckets, `SequenceEqual`, `ref` return. It was 2.5x (Mono) and at least 3.3x (IL2CPP Master) faster than a `Substring` per lookup and allocated nothing (`Substring`: 42-51 B per lookup), and cost about 1.2x a lookup with a ready string. Value-type id keys were faster still, so convert the text to an id once where you can.

## Frozen collections

`FrozenDictionary` and `FrozenSet`, for tables that never change after start-up:

- **`int` keys**: lookups at least 1.7x faster than `Dictionary` on Mono and IL2CPP Master.
- **String keys**: 1.2-2.1x faster on IL2CPP, only 0.95-1.35x on Mono.
- **Building is slow**: 15-27x a `Dictionary` copy, several milliseconds for a table with 4,096 string keys. Build once at startup.
- The shipped build targets netstandard2.0 (specialized string and integer strategies, no vector code).

## Entity ids and pool slots

- **Small integer handles** (entity ids, pool slots): a sparse set (2.1-11x) or a generation-handle slot pool (10-13x at 1M) answered random lookups faster than `Dictionary<int,T>` on Mono and IL2CPP, also with ids spread over 16x the live count; the limit there is memory (4 B per possible id), not speed.
- Holes cost iteration: scanning a slot pool with 11% scattered free slots took 1.7-2.9x as long per live item as a packed (swap-removed) array in managed code. So iterate a packed array where the pass over all items matters more than stable indices.

## Filters in front of an expensive lookup

**Approximate membership** in front of an expensive lookup over a static key set: a binary fuse 8 or a 12-bit word-aligned Bloom filter answered in 13-30 ns on Mono and 6-11 ns on IL2CPP Master (1.1-3.7x and 3.1-7.7x faster than `HashSet<ulong>`) at 10k and 1M keys; inside Burst jobs they beat `NativeHashSet` only at 1M keys (2.9-7.3x), and at 10k `NativeHashSet` was equal or faster.
