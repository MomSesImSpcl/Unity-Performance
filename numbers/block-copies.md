# Numbers: block copies, clears and fills

Measurements behind [block copies](../knowledge/coding/block-copies.md), for doubts about a rule. You do not need them to apply it. Each entry names its setup.

## Small blocks

- **Small block copies and clears** (Mono x64 player runtime and Windows x64 IL2CPP Master players, 6000.6.11f1; Burst and ARM64 not measured): for 16-64 B assign a struct of that size through typed pointers or refs, or on IL2CPP use a constant-size `Unsafe.CopyBlock`.
- On Mono a struct-typed pointer copy was 6-40x faster than `Unsafe.CopyBlock`, `Buffer.MemoryCopy` or `Span.CopyTo` at 16-64 B; `Unsafe.InitBlock` is a managed 4-byte loop (295 ns per 4 KB) while `Span<T>.Clear` uses native memset from 512 B, so clear with `Span<T>.Clear`.
- On IL2CPP (MSVC 14.52) constant-size `Unsafe.CopyBlock` and `InitBlock` up to 64 B compile to inline SSE moves and cost the same as a struct assignment (1.10 and 1.59 ns for a 16- and 64-byte copy, loop of 0.69 ns included), and from 512 B they call `memcpy`/`memset` (4 KB copy 37.9 ns, clear 36.2 ns); `Buffer.MemoryCopy`, `Span<byte>.CopyTo` and `Span<byte>.Clear` stay calls (4-12 ns at 16-64 B), and `Span.Clear` keeps its step (511 B 20.3 ns, 512 B 9.1 ns; 6000.7.1f1, i7-5930K).

## Arrays

- **Array copy, clear and fill APIs** (`int[]` in Windows x64 Mono and IL2CPP Master players; IL2CPP Release and reference-type arrays not timed): from 256 elements every built-in copy beat a `for` loop 1.6-15x, but each call has a fixed cost (about 26-39 ns on Mono, 10-18 ns on IL2CPP), so at 16 elements a hand loop beat every API on Mono.
- Clear with span `Clear()`: it beat `Array.Clear(a, 0, n)` at every size on Mono, equalled it on IL2CPP from 256 elements and beat `Fill(0)` from 256 elements on both; below about 16 elements a hand loop (Mono) or span `Fill(0)` (IL2CPP) was fastest.
