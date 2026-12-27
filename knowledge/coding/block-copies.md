# Copy, clear or fill a large array or memory block fast: `Span.CopyTo`, `Array.Copy`, `Buffer.BlockCopy`, `Unsafe.CopyBlock`, `Clear`, `Fill`

For copies and clears in hot managed code, by size and backend (Mono x64 and Windows x64 IL2CPP Master players; Burst, ARM64, IL2CPP Release and arrays of references not measured; [numbers](../../numbers/block-copies.md)).

## Copy or clear an array (`int[]`)

- **About 16 elements or fewer**: each call has a fixed cost (about 26-39 ns on Mono, 10-18 ns on IL2CPP), so at 16 elements a hand loop beat every API on Mono. To clear below about 16 elements, a hand loop was fastest on Mono and span `Fill(0)` on IL2CPP.
- **From 256 elements**: every built-in copy beat a `for` loop, by at least 1.6x.
- **Copy**: For disjoint copies use `Span<T>.CopyTo` or `Buffer.BlockCopy`: `Array.Copy` cost 1.5-3x them on Mono at 256-65,536 elements and 1.5-1.8x on IL2CPP up to 256; overlapping shifts cost the same through all three.
- **Clear**: span `Clear()`. It beat `Array.Clear(a, 0, n)` at every size on Mono, equalled it on IL2CPP from 256 elements and beat `Fill(0)` from 256 elements on both.
- Fill with span `Fill`, not `Array.Fill`, a checked loop no faster than a hand loop on Mono.

## Small blocks (16-64 B) through pointers or refs

- Assign a struct of that size through typed pointers or refs, or on IL2CPP use a constant-size `Unsafe.CopyBlock`.
- **Mono**: a struct-typed pointer copy was at least 6x faster than `Unsafe.CopyBlock`, `Buffer.MemoryCopy` or `Span.CopyTo` at 16-64 B.
- **IL2CPP** (MSVC): constant-size `Unsafe.CopyBlock` and `InitBlock` up to 64 B compile to inline SSE moves and cost the same as a struct assignment. `Buffer.MemoryCopy`, `Span<byte>.CopyTo` and `Span<byte>.Clear` stay calls (4-12 ns at 16-64 B). Other C++ compilers may expand other sizes.

## Larger byte blocks

- **Mono**: clear with `Span<T>.Clear`, which uses native memset from 512 B; `Unsafe.InitBlock` is a managed 4-byte loop there.
- **IL2CPP**: constant-size `Unsafe.CopyBlock` and `InitBlock` call `memcpy`/`memset` from 512 B. `Span.Clear` has a step at 512 B: clearing 511 B took more than twice as long as 512 B.
