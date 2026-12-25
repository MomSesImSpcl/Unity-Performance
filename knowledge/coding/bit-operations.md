# Bit operations: bit counts, bitsets, trailing zeros, small lookup tables

For bitmasks and flags, counting set bits, bitboards, `ulong` sets of slots, layers or cards, occupancy grids, `popcount`, `lzcnt`, `tzcnt`, power-of-two sizes and rotations. The rules are for `Unity.Mathematics` on Mono and IL2CPP, outside Burst; where Burst differs it is named. All figures are from Windows x64 players. Building masks from bytes in Burst: [byte masks](burst-intrinsics.md#byte-masks).

## Counting, scanning, rotating

- Use `math.lzcnt`, `math.tzcnt`, `math.countbits`, `math.reversebits`, `math.ceilpow2` and `math.rol`/`ror`; per-bit loops are the slow form: at least 6x slower for `lzcnt`, `countbits`, `reversebits` and `ceilpow2`, about 2.5x for `tzcnt` ([numbers](../../numbers/bit-operations.md#bit-functions)). Nothing allocates.
- **No hand forms needed**: `math.lzcnt` beat a De Bruijn table, `math.countbits` was as fast as hand SWAR on IL2CPP and faster on Mono, and a 256-entry byte table was slower. `rol` and `ror` cost about the same as the shift form.
- Exception: `math.tzcnt(ulong)` outside Burst, in the next section.
- `System.Numerics.BitOperations` is not public in Unity 6.6.

## Bitset iteration

- Emit set-bit positions as "base plus trailing-zero count, then `m &= m - 1`", never by testing every bit position (at least 1.9x slower; [numbers](../../numbers/bit-operations.md#bitset-iteration)).
- **Outside Burst** `math.tzcnt(ulong)` runs a managed fallback (a conversion through a double), so there a De Bruijn table is faster, 1.5x or more on Mono and IL2CPP (Windows x64 players): `t[((m & (0 - m)) * 0x03F79D71B4CB0A89) >> 58]`, a 64-entry `byte` table. Fill it once from the same constant, `t[(0x03F79D71B4CB0A89UL << i) >> 58] = (byte)i` for `i` from 0 to 63: a table made for another De Bruijn constant gives wrong positions without an error.
- **In Burst** keep `math.tzcnt` (one instruction, or `rep bsf` on X64_SSE4).

## Small lookup tables

Tested with a De Bruijn trailing-zero lookup against SWAR arithmetic (not `math.tzcnt`) in Windows x64 players; Burst and ARM64 not measured ([numbers](../../numbers/bit-operations.md#small-lookup-tables)).

- **On IL2CPP** prefer the arithmetic form (or Burst) for hot bit tricks: a `static readonly byte[]` table lookup carries a method-metadata test, a class-init test and a null and a bounds check, an arithmetic form has no tests. It was about 1.1x faster than the array table in IL2CPP Master.
- **On Mono** the array table was fastest.
- **`static ReadOnlySpan<byte> T => new byte[] { ... }`** has no null or bounds check when the index is provably below the constant length, but a class-init test of its declaring class (in the test one with a static constructor) plus a metadata test for the data blob, and was still slower than the array: far slower on Mono, about 1.2x on IL2CPP Master.
