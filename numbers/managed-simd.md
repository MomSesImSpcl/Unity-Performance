# Numbers: SIMD without Burst, text and byte search

Measurements behind [SIMD without Burst](../knowledge/coding/managed-simd.md), for doubts about a rule. You do not need them to apply it.

## Vector types

- Hand-written `Vector<T>` vectorizes only in the CoreCLR player ([measured](../knowledge/compiler-runtime/coreclr-player-costs.md)): on Mono and IL2CPP it is a 16-byte software type (`IsHardwareAccelerated` false), and a library whose `Vector<T>` path skips that check runs slower than its scalar path (a `Vector<float>` sum took 7.39 ns per element on Mono and 4.89 on IL2CPP against 4.31 and 0.86 for a scalar loop; 6000.7.1f1, i7-5930K).
- The exception is `System.Numerics.Vector4` on Mono x86-64: loops made only of lane-wise operations (multiply-add, `Min`/`Max`, per-lane square root) compile to SSE and ran 5-49x faster than the same loops over `UnityEngine.Vector4`, `float4` or a plain struct in a Windows x64 Mono player (i7-5930K), but IL2CPP keeps them scalar: as fast as or up to 1.8x slower than `UnityEngine.Vector4` in an IL2CPP Master player, 2.0-4.2x slower in Release (MSVC, x64 SSE2 baseline).

## Searching

Figures: Windows x64 players on an i7-5930K; time on the target backend and IL2CPP build.

- In Unity 6.6 Windows x64 players (Mono / IL2CPP, i7-5930K): a hand SWAR first-and-last-byte filter searched 64 KB 2.3x faster than span `IndexOf(span)` over bytes (26.8 / 11.4 against 62.2 / 26.1 µs) and 3.2x / 5.2x faster than over chars (2-8x on Mono x64 on another text); a 4-char token took 28.4 / 2.0 ns with `span.SequenceEqual` against 1.6 / 1.3 ns for four char compares; a pointer-walked `bool[128]` table scanned for a 5-char set 7.5x / 22.5x faster than a span `IndexOfAny(values)` slice loop (65,536 warm chars, about one in six a member).
- Time the hand loop against the class-library call per backend and, on IL2CPP, per C++ Compiler Configuration (the IL2CPP figures above are from Master players): for a hit near the end of 4,096 elements, `AsSpan().IndexOf` ran 2.4x faster than a plain loop in IL2CPP Master (`/LTCG` inlines its helpers), 3.5-5x slower in Release and 1.5x slower for `int` on Mono; `Array.IndexOf<byte>` and a `ulong` SWAR loop beat the plain loop on all three.
- For bytes the result depends on size (hit at n-3, timed from 16 B to 64 KB): the SWAR loop beat the plain loop from 16 B (1.2x Mono, 1.5-1.6x IL2CPP) and was fastest from 256 B (2.5-3.8x Mono, 4.7-5.0x IL2CPP); at 16 B `Array.IndexOf<byte>` was 1.2-2.1x slower than the plain loop and span `IndexOf(byte)` fastest in IL2CPP Master only (3.0x slower than the plain loop in Release at 16 B and 256 B).
- Write the SWAR loop over a `fixed` `ulong*`; without unsafe code, `MemoryMarshal.Cast<byte, ulong>` is the fallback: 2.4x the plain loop's time at 16 B on Mono, about 1.3x the pointer form's at 256 B on Mono and IL2CPP Master, equal from 4 KB on IL2CPP.
- Below 16 B not timed.

## Text encoding

- A strict `UTF8Encoding`, against a validator with the ASCII skip of the rule page: Over 16 KB of ASCII, 1% non-ASCII or Cyrillic text it was 1.5-2.2x faster than a hand-written strict validator with the skip below (Mono, IL2CPP Master and Release, MSVC at the x64 SSE2 baseline) and allocated nothing for valid input.
- Finding the first non-ASCII byte in ASCII text ran 6.0x (Mono) and 7.9-8.0x (IL2CPP Master, Release) faster than a byte loop, 16 bytes per step 8.0x and 15.5-15.6x; the skip made a validator 3.7-5.2x faster on ASCII and 2.4-2.6x at 1% non-ASCII (Mono, IL2CPP Master and Release), but not on Cyrillic text (0.83x Mono, 0.99x Master, 1.04x Release).
