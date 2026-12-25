# String building: `string.Create`, ZString, `StringBuilder`

For strings that do not go into TextMeshPro (files, network, logs, keys). Text on screen: [show numbers and composed text](text.md#show-numbers-and-composed-text). Figures from 6000.7.1f1 players ([numbers](../../numbers/text.md#building-a-string)).

## Which one

- **`string.Create` or hand span code** was the fastest on IL2CPP and CoreCLR for a log line with four integers. How to write it, and when joining strings is not faster with it: [spans](../span-simd-concurrency/span-family.md).
- **ZString on IL2CPP**: `CreateStringBuilder(true)` allocates nothing beyond the string, also with one decimal, and for integers beats a cached `StringBuilder`, whose `Append(int)` allocates.
- **CoreCLR player**: ZString and a cached `StringBuilder` take the same time and the same bytes.

## ZString

- **Which builder**: the default `CreateStringBuilder()` rents 64 KB from `ArrayPool<char>.Shared`, which Unity's Mono trims at every GC, so it allocates again after each collection, per thread (IL2CPP players re-allocated it once in 10 forced collections and never in about 1,460 automatic ones). `CreateStringBuilder(true)` uses one thread-static buffer instead. While such a builder (`notNested`) is not disposed, `ZString.Format`, `Concat` and `Join` on that thread throw.
- Builders are mutable structs: a copy disposed twice returns one array twice, so use `using` and never pass one by value.
- **Floats** format through Unity's current-culture `ToString` (lossy `G7`/`G15`, 555-759 ns on Mono x64).
- **The UTF-8 builder** allocates two strings per float and throws `NotSupportedException` for `'G'` with a precision.
- **Custom structs** box unless registered with `RegisterTryFormat`.
- **Enums**: format strings are ignored and `[Flags]` combinations allocate.
