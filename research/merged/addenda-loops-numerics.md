# Merged findings: loops and numerics addenda

Status: done (ID check passed: 4 of 4 homed IDs placed exactly once, all in candidate Evidence lines; none missing, none duplicated, no other ID homed here)
Inputs: research/findings at commit 76e4fcb ("research: frozen merge input set"); homes.md (loops: I08-F11, I15-F09, I16-F05; numerics: B15-F12); 4 homed findings read in full; pilot candidates read in research/merged/loops.md (LOOPS-12, LOOPS-15, LOOPS-17, LOOPS-18, LOOPS-23) and research/merged/numerics.md (NUMERICS-29 to NUMERICS-31); 2026-12-12.

Reading notes: each input finding ID has exactly one home, either in one candidate's Evidence line, in Dropped or in Re-home. Rule, Conflicts and Verify lines may mention IDs homed elsewhere. Knowledge line numbers refer to origin/main. The pilot files are not edited: "Extends" entries add Evidence and conditions to a pilot candidate for the rules phase to fold in; new candidates continue the pilot numbering.

## Candidates

### Extends LOOPS-12: Pad buffers with a neutral filler so every block takes the same unconditional wide loads and stores
- Class: conditional (many short fields or records in vectorized or SWAR code)
- Adds to the rule: padding (LOOPS-12's first choice) has two concrete shapes. Either allocate inputs and outputs with slack past the last element (for example `NativeArray<byte>` of length plus 64 with `NativeArrayOptions.UninitializedMemory`, `UnsafeUtility.Malloc`, or a pooled managed array with slack sliced as a `Span<byte>`) so whole-vector loads and stores may run past the data; or copy only the last partial block into a fixed 64-byte stack buffer prefilled with a byte that is neutral for the operation (simdjson uses a space for JSON) and process it like any full block. A copy-then-find form also removes tail branches for writes: copy a full vector to the destination unconditionally, then locate the stop byte from compare masks (bytes copied past it are overwritten later).
- Do not apply when: the buffer has no slack and no tail copy (a pointer read past the allocation is not caught by collection safety checks and can fault at a page boundary); one long buffer (the tail cost is negligible either way); no buffer contract with the caller is possible (use LOOPS-12's overlapping last vector, D06-F10).
- Backends: Burst, Mono, IL2CPP; all architectures (an allocation pattern, not a code-generation effect; not probed).
- Mechanism: one tail copy and a buffer contract replace the per-element bounds tests and the tail loop on the hot path.
- Evidence: native C++ E2 I08-F11 (simdjson's padding contract, space-filled last block, unconditional 16- or 32-byte string copies; not probed in Unity).
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/simd.md (missing tail handling; fixes.md: simd.md L— gap already lists LOOPS-12's tail order; this entry adds the padding shapes and the neutral-filler tail copy); knowledge/compiler-runtime/unsafe.md (missing: reading past an allocation needs slack the code allocated itself).
- Verify: Burst timing of a padded short-record parser against the scalar-tail form on SSE4 and ARMV8A.
- Verify result (2026-12-17, class C (x64 part) and D (ARM64 part)): class C: probe to build: Burst job a padded short-record parser against the scalar-tail form on X64_SSE4, with the buffer-contract tail copy included; changes: Extends LOOPS-12 Rule and Backends line ("all architectures", "not probed": the padded form could lose for short records). Class D: hardware-limited (ARMV8A_AARCH64 timing, no ARM64 device); the rule states the limit.

### Extends LOOPS-18: The SWAR zero-byte test is sound and cheap on every Unity backend; locate the byte with tzcnt
- Class: default (adds codegen evidence to LOOPS-18's SWAR step)
- Adds to the rule: the zero-byte test on a 64-bit word (subtract the repeated 0x01 pattern, and with the inverted word, and with the repeated 0x80 pattern) compiles as written to about five operations on Burst, IL2CPP clang and MSVC; no single scalar instruction does it. Only the lowest flagged byte is exact (the borrow can set flags above a true zero byte), so locate the hit with `math.tzcnt(mask) >> 3` on little-endian targets and never count all flags. Burst did not vectorize a byte-by-byte early-exit search on X64_SSE2 or X64_SSE4 (one compare and branch per byte), which agrees with LOOPS-17: the eight-byte word loop is the plain-C# way to go wider; explicit Burst SIMD is wider still. Side fact, not a loop rule: swapping two values through pointers with the xor trick compiled to three dependent load-xor-store rounds on Burst, clang and MSVC (the compiler must assume the pointers alias) and zeroes the value when both pointers are equal; swap with a temporary or a tuple.
  - Settled (2026-12-18, V07-F06, timing at 4 KB only): search of a 4,096-byte array (L1) for a value at index 4,093, ns per byte Mono / IL2CPP Master / IL2CPP Release (Windows x64 players): plain loop 0.566 / 0.426 / 0.426, `AsSpan().IndexOf(byte)` 0.497 / 0.178 / 1.47, `Array.IndexOf<byte>` 0.304 / 0.194 / 0.194, SWAR over a `fixed` `ulong*` 0.183 / 0.089 / 0.089, SWAR over `MemoryMarshal.Cast<byte, ulong>` 0.220 / 0.090 / 0.090 (E5): the word loop is the fastest form on every backend and build (3.1x the plain loop on Mono, 4.8x on IL2CPP). V07's SWAR loop located the hit by scanning the hit word bytewise, not with `tzcnt`; 16 B, 256 B and 64 KB haystacks and early hits were not timed.
- Do not apply when: the scan can use explicit SIMD under Burst (LOOPS-17); the buffer is short; the word loop needs a scalar tail for the last bytes (unaligned 8-byte reads are fine on x64 and ARM64; see E02-F05 (homed in LOOPS-18) for ARMv7 and Web).
- Backends: Burst (X64_SSE2, X64_SSE4 checked for the byte loop), IL2CPP (clang, MSVC), Mono; the byte search timed at 4 KB in Windows x64 Mono, IL2CPP Master and IL2CPP Release players (V07-F06).
- Mechanism: LLVM 18 to 21 do not vectorize loops with an early exit (LOOPS-17 gives the exceptions); alias analysis keeps xor-swap operands in memory.
- Evidence: Burst and IL2CPP E4 I15-F09 (asm of the zero-byte test, the byte loop and both swap forms).
- Conflicts: none. I15-F09 says `Span<T>.IndexOf` on Mono and IL2CPP "may already" work word at a time (citing E02-F05); fixes.md simd.md L25 records Unity's `IndexOf(char)` as a 4-way unrolled loop and string and span equality as 8 bytes per step, so LOOPS-18's plain-loop advice stands; see Verify. For bytes that advice changed with V07-F06 (E5): `Array.IndexOf<byte>` and the SWAR loop beat the plain loop on every backend and build, and span `IndexOf(byte)` beat it on Mono and in IL2CPP Master (not in Release) (LOOPS-18).
- Knowledge target: knowledge/span-simd-concurrency/simd.md:25 (contradicts for Unity; fixes.md: simd.md L25 missing backend split already covers it, this entry adds the SWAR locate step); proposed knowledge/compiler-runtime/loop-optimization.md (LOOPS-18).
- Verify: IL2CPP timing of a plain byte loop, `span.IndexOf(byte)` and the SWAR word loop (LOOPS-18 Verify), and read Unity's `SpanHelpers.IndexOf(ref byte, byte, int)` to settle whether the non-vector path is unrolled bytes or words.
- Verify result (2026-12-17, class A for the read part, C for the timing part): Unity's non-vector `SpanHelpers.IndexOf(byte)` and `IndexOfAny(byte)` test one byte per compare, unrolled 8 then 4 then 1, not words, because the `Vector<T>` branches are dead (E02-F05, E1 mono/corefx 5b4edb9b `SpanHelpers.Byte.cs`; A12-F10, E4 IL; E01-F10 for the char version, unrolled by 4). Class C: probe to build: managed player (Mono + IL2CPP Windows x64 Release) timing of a plain byte loop, `span.IndexOf(byte)` and the SWAR word loop at 16 B, 256 B and 64 KB; changes: Extends LOOPS-18 Rule (plain loop against SWAR advice) and Backends line.
- Verify result (2026-12-18, class C probed, partly): at 4 KB with the hit near the end the SWAR word loop was fastest on Mono, IL2CPP Master and IL2CPP Release (0.183 / 0.089 / 0.089 ns per byte against 0.566 / 0.426 / 0.426 for the plain byte loop), and span `IndexOf(byte)` ran 0.497 / 0.178 / 1.47; the 16 B, 256 B and 64 KB sizes were not timed and stay open (V07-F06, E5/E4).

### LOOPS-30: Cache-block large compute-bound kernels after register blocking: tile to the smallest target L2 and order tiles for reuse
- Class: architecture-specific; benchmark-dependent
- Rule: When a register-blocked kernel (LOOPS-15) over operands larger than the cache still waits on memory, cut rows into slices sized so the rows a tile needs fit in L2, and visit (row block, column block) tile pairs in an order that brings recently used rows back soon, such as Z-order (interleave the two block indices with `X86.Bmi2.pdep_u32` behind `IsBmi2Supported`, magic numbers otherwise; NUMERICS-31). In a parallel job, map the job index to tiles in that order so each worker's contiguous batch covers nearby tiles. Size slices from the smallest L2 among target devices, not from the development machine. Try `Common.Prefetch` a fixed distance ahead only after blocking, and keep it only if measured.
- Do not apply when: the operands fit in L2 already; the kernel is not compute-bound after register blocking; slices so thin that partial-result overhead dominates; on Mono and IL2CPP the prefetch step (no prefetch intrinsic outside Burst).
- Backends: Burst 2.0 (`Common.Prefetch` compiled to `prefetcht0` on X64_SSE4 and `prfm` on ARM64); the blocking itself is general; the timings are native C++ on one x86 core (32 KB L1, 256 KB L2 per core, 6 MB L3).
- Mechanism: temporal locality across tiles: a slice width chosen from the cache size keeps the second operand's rows resident between consecutive tiles; prefetch hides the remaining latency when load ports have spare capacity.
- Evidence: I16-F05 (native C++ E2: Z-order tiles plus 16 KB row slices for a 256 KB L2 gave a final kernel 151x the baseline at 93% of peak, prefetch 20 iterations ahead a small further gain; Burst E4: `Common.Prefetch` code generation).
- Also relevant: I15-F06 (homed in NUMERICS-31) for the Z-order interleave; I16-F04 (homed in LOOPS-15) for the register-blocking step; I01-F12 (homed in memory-layout) and G07-F12 (homed in cpu-architecture) for what software prefetch does per core.
- Conflicts: none.
- Knowledge target: proposed knowledge/compiler-runtime/loop-optimization.md (loop tiling; LOOPS-15 already names it missing everywhere); knowledge/algorithms/cache-friendly-layout.md:8 (extends: hands prefetching off; fixes.md: cache-friendly-layout.md L— gap says no topic covers prefetching and the Burst intrinsic is unverified: I16-F05 shows `Common.Prefetch` exists and compiles in Burst 2.0).
- Verify: a tiled Burst job against the untiled one on x64 and ARM64; whether Z-order beats plain row-major tile order once slices fit L2; prefetch distance on more than one core.
- Verify result (2026-12-17, class C (x64 parts) and D (ARM64 part)): class C: probe to build: Burst job a tiled against an untiled kernel on X64_SSE4 and AVX2 with slice sizes below and above the 256 KB L2, and Z-order against row-major tile order once slices fit L2; changes: LOOPS-30 Rule (the Z-order example and the pdep step, the slice-size advice) and the Backends line (timings are native C++ I16-F05, E2). The prefetch distance on more than one core is class C, deferred: no rule change (the rule already says keep prefetch only if measured). Class D: hardware-limited (ARMV8A_AARCH64 tiled timing, `prfm` effect); the rule states the limit.

### Extends NUMERICS-29: Per-target lowering of countbits, tzcnt, lzcnt and ceilpow2
- Class: backend-specific (Burst target), default otherwise
- Adds to the rule: NUMERICS-29's "single instructions in Burst" needs three exceptions. `math.countbits` is `popcnt` on X64_SSE4 and AVX2 but a SWAR sequence on X64_SSE2, and `cnt` plus `addv` on AArch64. `math.tzcnt` is `tzcnt` on AVX2, `rep bsf` with a preset of 32 for zero on SSE2, and `rbit` plus `clz` on AArch64. `math.lzcnt` is `bsr` plus `xor 31` with a zero preset on every x86 target including AVX2 (Burst does not assume the separate LZCNT feature) and `clz` on AArch64. `math.ceilpow2` is a shift-or cascade of about 17 instructions on every target, not a count-leading-zeros form. Outside Burst the managed bodies run: SWAR `countbits` and an `lzcnt` built on a double-conversion trick.
- Do not apply when: as NUMERICS-29.
- Backends: Burst X64_SSE2, X64_SSE4, AVX2, ARMV8A_AARCH64; Mono and IL2CPP run the managed fallbacks; Unity.Mathematics module 6000.6.
- Mechanism: the SSE2 target has no `popcnt`; the AVX2 target enables BMI1 (`tzcnt`) but not LZCNT.
- Evidence: Burst E4 and module source E1 B15-F12 (asm on four targets).
- Conflicts: none; B15-F12 is a further E4 reading for the settled `lzcnt` conflict in numerics.md (I15-F03 versus I15-F01 and Z092: `bsr` plus `xor`).
- Knowledge target: proposed new knowledge/compiler-runtime/bit-operations.md (NUMERICS-29); add the per-target table and the `ceilpow2` cost.
- Verify: `tzcnt` on X64_SSE4 (B15-F12 names only SSE2 and AVX2); Mono and IL2CPP timing of the managed `lzcnt` against a De Bruijn table (NUMERICS-29 Verify).
- Verify result (2026-12-17, class A for the SSE4 part, C for the managed timing part): `math.tzcnt` on X64_SSE4 is `rep bsf` with a preset (32 for `uint`, 64 for `ulong`) for a zero input, which runs as `bsf` on CPUs without BMI1; the `tzcnt` instruction appears only on AVX2 (I08-F07, I01-F26, I06-F10, B06-F14, E4); add X64_SSE4 to this candidate's `tzcnt` line (no candidate text error, an omission B15-F12 already marked). Class C: probe to build: managed player (Mono + IL2CPP Windows x64 Release) timing of the managed `math.lzcnt` against a De Bruijn table and of `math.countbits` against SWAR; changes: this Extends Rule's managed-fallback sentence and NUMERICS-29 (use `math.lzcnt`) Backends line.

## Conflicts

- None between the four findings. The Span `IndexOf` question under "Extends LOOPS-18" is a reading gap, not a finding-against-finding conflict (settle by reading Unity's `SpanHelpers.IndexOf` byte path).

## Dropped

- none

## Re-home

- none

## New errors

- none beyond fixes.md (the cache-friendly-layout.md L— gap's "a Burst prefetch intrinsic is unverified" is answered by I16-F05: `Common.Prefetch` exists in Burst 2.0 and compiles to `prefetcht0` and `prfm`).
