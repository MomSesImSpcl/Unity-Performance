# Research coverage audit

Status: done (979 cited finding IDs re-checked by script: all exist, evidence levels match the findings files)

Audit of what the research round covers before the merge phase. Inputs: [TASK.md](TASK.md) sections 2, 3 and 4, [sources.md](sources.md), `findings/*.md` (2,074 findings parsed from 133 files on 2026-12-12; Z578.md was untracked and in progress). Method: a script digest (heading, Topics, Claim, Applies to, Unity 6.6, Evidence per finding), regex search of titles and claims per item, then the top hits read to check that the finding says what the item asks. Nothing was measured for this audit.

Notation: `ID E<n> <backends>`; backends from the finding's Applies to line (M = Mono, I = IL2CPP, B = Burst, g = general managed). "thin" = only E0-E2, or only one backend although the item matters on all three, or no timing where the item is a cost question. "gap" = no finding says what the item asks. "x64 only" = every E5 timing comes from the one probe machine (i7-5930K Haswell-E, Windows 10).

## 1. Section 3 sources

- TASK.md section 3 names 231 source URLs (228 ledger IDs; three URLs repeat). Every one is in the ledger: A 19, B 19, C 14, D 21, E 13, F 13, G 23, H 14, I 19, J 19, K 13, L 9, M 10, N 6, O 16.
- Status: 228 of 228 `done`; none todo, partial, skipped or missing. Every row has a findings file (its own or a named group file), and every grouped row's ID or URL appears in its group file.
- Rows marked done with open items in the note:
  - A01 Unity 6.6 User Manual: note lists "open: ENABLE_UNITY_COLLECTIONS_CHECKS in players, TempJob ceiling". B14 and Z094-F08 later report collections checks are Editor-only; the TempJob ceiling is still not settled anywhere.
  - A07 and B07: the TASK URL returned 404; the working URL used instead is recorded in the note (reason holds).
- Section 3 instructions that name sources without a URL:
  - G, line 572 "additional AMD optimization manuals covering supported Zen architectures": done (Z395-Z398 Zen 1, Zen 2, Zen 3, Zen 5 guides read by G11; Zen 4 guide 57647 not found online, G11).
  - G, line 594 "ARM Cortex and Neoverse processor optimization manuals": **gap**. G14 records that the Cortex Software Optimization Guide PDFs returned 404 and developer.arm.com is script-only; per-core numbers come only from LLVM 21 scheduling models (G14-F06, H01-F11). Apple CPU Optimization Guide (Z403) skipped: gated, Mark decides (HANDOFF open decision).
  - K, line 934 "search specifically for additional articles": followed through Z rows; not audited item by item here.
- Discovered (Z) rows that are not finished (outside section 3, listed for completeness): partial Z275, Z386, Z451, Z578 (in progress), Z620, Z661 (Arm ARM unreadable), Z667, Z771, Z772, Z773; todo Z728, Z782, Z786, Z787. Totals for Z: 403 done, 372 skipped, 10 partial, 4 todo.

## 2. Section 4 coverage

312 items checked (TASK.md section 4 lists 312 bullets).

### General C# performance (21)
- Value vs reference types: M02-F11 E5 B/I/M, M01-F05 E5, K10-F04 E3, K07-F13 E3
- Boxing/unboxing: M01-F06 E5 B/I/M, F01-F02 E5 I/M, K04-F03 E4, K08-F13 E4 I
- Closures: M05-F03 E5, Z083-F06 E5, Z031-F05 E5 I/M, A09-F07 E4
- Delegate allocation/invocation: J09-F13 E5 I/M, A09-F07 E4, A15-F06 E4 I/M, A08-F13 E4, B19-F24 E4 (FunctionPointer.Invoke)
- Interface/virtual dispatch: F01-F01 E5 I/M, Z771-F02 E5, F03-F01 E4 M, A08-F08 E4 I, A08-F10 E4 I
- Static vs instance calls: A08-F02 E4 I (NullCheck per instance call), F03-F06 E5 M (indirect) - thin: no direct timing
- Reflection/dynamic invocation: J05-F21 E5 I/M, M05-F05 E5 I/M, A16-F14 E4, A06-F05 E4
- Exception overhead: M03-F06 E5 M, Z118-F05 E5 I, B03-F02 E4 B
- Generic methods/types: F03-F06 E5 M, Z040-F05 E5 I, A08-F09 E4 I
- Generic constraints/constrained calls: M01-F06 E5, A14-F11 E4, A16-F14 E4, A08-F10 E4
- Generic specialization/sharing: J02-F14 E5 I, Z555-F05 E5 I, F03-F06 E5 M, A06-F07 E1
- Properties/accessor inlining: M05-F01 E5 I/M, A16-F03 E4, A15-F12 E4, A07-F05 E1
- Static initialization: F01-F06 E5, A08-F05 E4 I, A16-F25 E4, A19-F11 E4, B03-F06 E4 B
- Nullable types: A16-F27 E4, C02-F18 E4 - thin: no timing
- Enum handling: F01-F02 E5, M03-F02 E5, J02-F19 E5, A14-F11 E4
- Pattern matching: Z094-F03 E5 I/M, A14-F06 E4, K08-F13 E4 I, A15-F15 E4
- Enumerators: M03-F04 E5 I/M, M02-F01 E5, F01-F03 E5
- Iterator state machines: J06-F23 E5 I/M (coroutine `yield`), A16-F11 E4, A14-F13 E4
- Async state machines: J06-F23 E5, M02-F07 E5, M02-F08 E5, A16-F12 E4
- Allocation-free API design: F02-F05 E5, J09-F06 E5, Z092-F03 E5, A09-F11 E4
- Compiler-generated hidden operations: M02-F10 E5, A05-F13 E4, A14-F07 E4, A16-F02 E4

### Memory and allocation (29)
- Stack vs heap vs unmanaged: K04-F16 E4, D20-F05 E4, Z010-F04 E4, B14-F19 E3
- Stack allocation limits and lifetime: A14-F09 E4, A15-F07 E4 I, Z007-F01 E4 M (4080 B), Z059-F11 E4 B - thin: no thread stack sizes (main, worker, job threads) per platform
- Object pooling: J09-F15 E5, J06-F03 E4, L01-F12 E4, B13-F11 E3
- Buffer pooling: M01-F01 E5, Z031-F02 E5 I/M, J09-F06 E5
- Arena allocation: Z091-F02 E5 (Editor only), B14-F09 E4 B, B13-F11 E3, C08-F01 E1 - thin for managed code
- Bump allocation: B14-F09 E4 B, Z091-F02 E5 (Editor only) - thin
- Scratch memory: J02-F02 E5, Z059-F11 E4 B, K07-F01 E3
- Buffer reuse: M02-F03 E5, J09-F15 E5, F01-F05 E5
- Memory ownership: J09-F06 E5, J02-F03 E5 M, B14-F12 E4
- Memory lifetime: M05-F07 E5, B14-F12 E4, D04-F01 E4, D04-F12 E4
- Memory pinning: M01-F08 E5, D04-F01 E4, D04-F02 E4, D04-F04 E4
- Pointer arithmetic: Z016-F06 E5 M, Z131-F09 E5, H02-F07 E4 B, H03-F09 E4 B
- Managed reference arithmetic: J05-F12 E5 I/M, F02-F11 E5, Z016-F06 E5
- Span and Memory: M01-F09 E5, F02-F11 E5, C06-F05 E4
- Ref returns/locals: M01-F08 E5, A14-F03 E4
- Ref readonly: M05-F02 E5, M02-F01 E5, A16-F02 E4
- In/out parameters: M01-F07 E5 I/M, A16-F06 E4, Z059-F09 E4, Z059-F10 E4 B
- Defensive struct copying: M05-F01 E5, A16-F02 E4, A14-F07 E4
- Struct size/copy cost: M01-F07 E5, C11-F11 E4, D08-F01 E4, G02-F02 E4 B
- Blittability: F03-F05 E5, D17-F01 E4, C02-F15 E4
- Memory alignment: J05-F12 E5 (x64 only), A19-F07 E4, B14-F04 E4, B15-F18 E4 (Android unaligned variant) - thin: nothing run on ARM
- Struct padding: A16-F24 E4, A19-F08 E4, C02-F30 E4
- Field ordering: Z010-F01 E5, Z016-F01 E4 M, A19-F08 E4
- Explicit/sequential layouts: A19-F08 E4, A19-F09 E4, J05-F02 E4
- Memory reinterpretation: F02-F11 E5, C02-F17 E4, A14-F11 E4
- Efficient memory copying: F03-F05 E5, Z016-F06 E5, J05-F14 E5, Z031-F07 E5 (x64 only)
- Efficient memory initialization: Z016-F06 E5, A15-F07 E4, A03-F08 E4, H03-F13 E4 B
- Reference clearing: M05-F07 E5, A09-F12 E4, F03-F07 E4, L01-F12 E4
- Allocation-free collections: J09-F15 E5, Z031-F03 E5, B14-F06 E4, A09-F16 E4

### CPU architecture (26)
- CPU pipelines: G14-F06 E4 (LLVM models), G04-F05 E4, I16-F01 E2 - thin: models and docs only
- Out-of-order execution: I16-F01 E2, Z163-F03 E2, H05-F01 E1 - thin
- Instruction latency: Z326-F08 E5 B, G04-F08 E4, G14-F06 E4
- Instruction throughput: G04-F09 E4, I01-F30 E4, H05-F04 E4
- Instruction-level parallelism: Z326-F08 E5 B, D06-F09 E4, I01-F30 E4
- Dependency chains: G04-F03 E4, B06-F07 E4, I01-F31 E4
- Execution ports: I01-F30 E4, G14-F06 E4, H05-F04 E4 - thin: no counter data
- Register pressure: G07-F02 E4 B, H02-F02 E4 B, Z118-F02 E4 M, C10-F12 E1
- Register spilling: M06-F03 E5 B, D08-F01 E4 M, C10-F12 E1
- Instruction caches: G04-F05 E4, G11-F07 E4, H01-F15 E4 I - thin: no measured code-size effect
- Data caches: Z326-F01 E5 I/M, I16-F05 E4, I01-F09 E2
- Cache lines: J15-F07 E5, B14-F04 E4, C12-F19 E4
- Cache associativity: Z326-F04 E5 I/M (power-of-two Fenwick stride), I01-F13 E2
- Cache misses: M01-F05 E5, B13-F25 E4, I01-F11 E2
- Hardware prefetching: I01-F12 E4 B, I16-F03 E2, Z162-F05 E1 - thin: Burst x64 only
- Software prefetching: Z326-F02 E5 B (x64 only), G07-F12 E4, I01-F12 E4
- TLB: I01-F14 E2, I16-F03 E2, Z326-F09 (Drepper) - thin
- Memory latency/bandwidth: F03-F05 E5, Z326-F05 E5, I01-F09 E2, I01-F17 E2 (x64 only)
- Branch prediction: M02-F04 E5, F02-F10 E5, I01-F27 E4, G04-F01 E1
- Branch misprediction: M02-F04 E5, Z326-F01 E5, G11-F08 E1
- Cache coherence: Z326-F09 (read-for-ownership), C10-F09 E4, J15-F07 E5 (via false sharing) - thin
- False sharing: J15-F07 E5 I/M, C12-F19 E4
- Store-to-load forwarding: G04-F02 E4, G04-F03 E4, G11-F09 E1 - no timing
- Arithmetic execution costs: F02-F10 E5, G04-F09 E4, G11-F10 E4
- Front-end/back-end bottlenecks: G04-F05 E4, H05-F05 E4, G11-F07 E4 - thin: no counter data
- Compute- vs memory-bound: Z326-F05 E5, H05-F05 E4, I01-F09 E2, I01-F17 E2

### Loop optimization (25)
- Loop structure: Z118-F04 E5 I (il2cpp `goto` loops), C07-F10 E4, G02-F09 E4 B, E01-F04 E2
- Canonical counted loops: Z118-F04 E5 I, H02-F07 E4 B, H02-F08 E4 B
- Loop-invariant computation: F03-F06 E5 M, H03-F05 E4 B, Z118-F02 E4 M, A08-F02 E4 I
- Loop-invariant branches: H03-F05 E4 B - thin: Burst only (IL2CPP clang/MSVC untested)
- Loop unrolling: M06-F03 E5 B, Z118-F04 E5 I, H03-F06 E4 B, G04-F05 E4 (Mono never unrolls)
- Partial unrolling: M06-F01 E5 B, H03-F06 E4 B, H02-F02 E4 B
- Loop peeling: H03-F07 E4 B, Z069-F05 E4 B - thin: Burst only
- Loop fusion: I17-F12 E4, H03-F01 E4 - thin: Burst asm only, no timing
- Loop fission: H03-F01 E4, H03-F14 E4 - thin: Burst asm only, no timing
- Loop interchange: J09-F03 E5 I/M (row-major vs 2D indexer), H03-F01 E4, I16-F03 E2
- Loop tiling: I16-F05 E4 B (E2 course) - thin
- Loop unswitching: H03-F05 E4 B - thin: Burst only
- Strength reduction: I06-F05 E4 M, A08-F04 E4 I, E08-F06 E4
- Induction variables: H03-F09 E4 B, E08-F06 E4, E07-F03 E2
- Bounds-check elimination: Z131-F04 E5, Z118-F04 E5 I, A02-F17 E4 I, A07-F03 E4 M, A09-F16 E4
- Multiple accumulators: Z326-F08 E5 B, D06-F09 E4 B, G04-F08 E4, I01-F30 E4
- Dependency-chain breaking: G04-F03 E4, B06-F07 E4 B, I01-F31 E4
- Pointer increment vs indexing: M01-F08 E5, M06-F06 E5, H03-F09 E4 B, H02-F07 E4 B
- Sequential vs random access: M01-F05 E5 (27x shuffled), Z555-F02 E5, B13-F25 E4
- Strided access: J05-F12 E5, H02-F07 E4 B, H02-F09 E4 B, I01-F13 E2
- Loop-carried dependencies: G04-F03 E4, I01-F30 E4, I01-F31 E4, H03-F14 E4
- Early exits and vectorization: M06-F06 E5, H02-F05 E4 B, I01-F01 E4, E01-F04 E2
- Scalar remainder handling: C07-F10 E4, C07-F11 E4, H02-F02 E4 B, H02-F08 E4 B
- Iteration batching: J15-F08 E5, K07-F04 E4, B16-F10 E4, A01-F32 E1
- Empty/small input specialization: M06-F08 E5 M, Z326-F04 E5, H02-F08 E4 B, C07-F10 E4

### SIMD and vectorization (39)
- Automatic vectorization: Z092-F02 E5, Z118-F04 E5 I (MSVC never), B01-F04 E4, H02-F05 E4, Z341-F05 E4 I (Android clang)
- Explicit vectorization: M06-F01 E5 B, B06-F07 E4, I11-F09 E4
- Portable vector operations: M02-F04 E5, Z771-F03 E5 (`Vector<T>` not accelerated on Mono/IL2CPP), C07-F01 E4
- Unity.Mathematics: Z326-F03 E5, F02-F10 E5 (managed), B15-F06 E4, B15-F10 E4
- Unity.Burst.Intrinsics: M06-F01 E5, Z326-F08 E5, B06-F01 E4, B06-F02 E4
- SSE families: Z326-F08 E5, M06-F03 E5, B01-F11 E4
- AVX/AVX2: M06-F01 E5, Z326-F05 E5, G07-F02 E4 (Haswell only)
- FMA: B01-F08 E4, B06-F05 E4, Z163-F04 E4 - thin: no timing
- ARM NEON: G14-F01..F10 E4, M06-F03 E5 (x64 timing, ARM asm only), I11-F03 E4 - thin: no ARM timing
- Additional instruction sets: B06-F01 E4 (F16C, BMI, POPCNT), G14 E4 (dot, CRC, FP16 on Apple), B06-F16 E4 (WASM32 no SIMD), G11-F06 E4 (AVX-512 Zen 5)
- Vector loads/stores: I11-F02 E4, I01-F05 E4, G07-F05 E4
- Aligned vs unaligned access: C07-F14 E4, C07-F09 E4, J05-F12 E5 (scalar, x64) - thin: no SIMD or ARM timing
- Vector-width selection: M06-F01 E5, C07-F01 E4, Z341-F05 E4
- Horizontal reductions: D06-F11 E4, I11-F05 E4, C07-F23 E4
- Vertical reductions: D06-F09 E4, I11-F05 E4, Z341-F05 E4
- Lane extraction/insertion: M06-F03 E5, B06-F06 E4, C07-F21 E4
- Shuffles: Z131-F10 E5, I11-F08 E4 (no auto pshufb/tbl), B15-F13 E4
- Broadcast: C07-F19 E4, B06-F06 E4, B15-F13 E4
- Mask creation: M06-F06 E5, B15-F10 E4, C07-F21 E4
- Mask processing: M06-F03 E5, C07-F21 E4, E09-F07 E4, B16-F10 E4
- Comparison masks: M06-F06 E5, B15-F10 E4
- Blend/select: Z326-F03 E5, M02-F04 E5, B15-F10 E4
- SIMD branching: M06-F03 E5, B15-F10 E4, I01-F01 E4
- Gather/scatter: I01-F06 E4, G07-F10 E4, G11-F03 E4, I11-F10 E4 - no timing, x86 only
- AoS to SoA: B15-F14 E4, H02-F09 E4, I11-F09 E4, I02-F14 E4 - thin: no 6.6 timing
- SIMD transposition: I11-F09 E4, B15-F13 E4
- Saturating arithmetic: Z131-F10 E5, I11-F07 E4
- Widening/narrowing: Z131-F04 E5, I11-F07 E4, G14-F05 E4
- SIMD filtering: I01-F05 E4, B15-F11 E4 - no timing
- SIMD searching: M06-F01 E5, Z131-F05 E5 (SWAR), H02-F05 E4
- SIMD parsing: Z131-F10 E5, Z131-F07 E5, I08-F02 E4, I08-F03 E4
- Vectorized bit operations: Z326-F05 E5, Z326-F08 E5, F02-F09 E5
- Vectorized math: B01-F10 E4, Z069-F06 E4, I17-F07 E4 - thin: no timing of Burst math variants
- Vectorized sorting: Z092-F07 E4, I02-F21 E2 - thin
- Vectorized compaction: B15-F11 E4, I01-F05 E4, I11-F03 E4
- Scalar fallback implementations: Z771-F03 E5, J09-F05 E5, B06-F04 E4
- ISA detection and dispatch: B06-F02 E4, B06-F04 E4, I11-F11 E4
- Alignment and tail-handling safety: C07-F11 E4, I11-F02 E4, C07-F07 E1
- Vectorization profitability thresholds: H02-F08 E4, Z069-F03 E4, E03-F15 E4 - thin: no break-even timing

### Data-oriented design (23)
- Array of structures: M01-F05 E5, H02-F09 E4 B, I01-F16 E2
- Structure of arrays: B15-F14 E4 B, I02-F14 E4, G14-F08 E4 - thin: no 6.6 timing
- Array of structures of arrays: I01-F16 E2 (one mention) - gap
- Hot/cold data splitting: C02-F30 E4, I02-F03 E4, K07-F13 E3 - thin: no 6.6 timing
- Cache-conscious layouts: Z326-F01 E5 I/M, Z326-F02 E5 B, I01-F19 E4
- Contiguous storage: M01-F05 E5, D01-F18 E4, I02-F01 E2
- Data locality: M01-F05 E5, I01-F16 E2
- Dense and sparse representations: B16-F06 E4, I02-F30 E4, E08-F14 E4
- Sparse sets: I02-F30 E4, B14-F06 E4 (RemoveAtSwapBack) - thin
- Flat containers: Z031-F01 E4, I01-F21 E2, I02-F01 E2 - thin
- Ring buffers: Z031-F03 E5 I/M, J15-F08 E5, I02-F24 E4
- Bitsets: Z326-F05 E5, Z131-F09 E5, B13-F09 E4, E03-F18 E4
- Packed data: M02-F02 E5, M02-F11 E5, Z555-F10 E4, K07-F07 E3
- Chunk-based processing: B16-F01 E4, B16-F05 E4, B16-F10 E4
- Cache-aware traversal: J09-F03 E5, I16-F05 E4, I15-F06 E4
- Cache blocking: I16-F05 E4 B - thin: Burst only, no timing
- Handle-based object access: B14-F03 E4, I02-F05 E2 - thin
- Index-based references: M02-F11 E5, I01-F10 E2, M06-F11 E2
- Pointer-chasing avoidance: M01-F05 E5, A08-F07 E4 I, B13-F25 E4, K10-F10 E3
- Data lifetime grouping: Z091-F02 E5 (Editor), B14-F09 E4, B13-F11 E3, C08-F01 E1
- Work batching: J15-F08 E5, Z092-F05 E5, K07-F04 E4
- Entity processing: B16-F01..F26 E4, B13-F25 E4 - no Entities timing
- Memory bandwidth reduction: M02-F11 E5, Z326-F05 E5, K07-F07 E3, I01-F09 E2

### Algorithms and collections (29)
- Algorithmic complexity: F03-F08 E5, F03-F10 E5, C02-F09 E4
- Cache-aware algorithm design: Z326-F01 E5, Z326-F02 E5, I01-F19 E4
- Capacity planning: F01-F05 E5, B14-F06 E4, E09-F14 E4
- Collection resizing: F01-F05 E5, F02-F04 E5, J05-F04 E5
- Hash-table implementation techniques: M06-F08 E5, Z555-F02 E5, D12-F03 E4, B14-F10 E4
- Open addressing: Z010-F06 E5 (runtime table), M02-F17 E4, E04-F24 E4, Z680-F02 E4 - thin: no timed custom map vs Dictionary
- Collision resolution: F03-F09 E5, B14-F10 E4, Z555-F01 E4
- Hash functions: J15-F04 E5, F01-F06 E5, Z555-F01 E4, Z069-F07 E4
- Equality comparers: J02-F13 E5, F01-F02 E5, C02-F06 E4, F05-F02 E4
- Redundant hash calculations: E09-F14 E4, D12-F03 E4, I01-F31 E4 - thin: no timing
- Redundant dictionary lookups: Z031-F04 E5, Z031-F05 E5, E09-F14 E4
- Efficient lookup tables: Z092-F02 E5, C12-F14 E4, G02-F08 E4, I15-F10 E4 I
- Binary search: F01-F01 E5, Z326-F01 E5, Z326-F02 E5 B
- Linear and SIMD search: M06-F01 E5, M06-F05 E5, M06-F08 E5, F03-F08 E5
- Sorting algorithms: F01-F07 E5, F02-F03 E5, J02-F16 E5
- Partial sorting: J02-F16 E5 (library internals), I02-F22 E4, I02-F21 E2 - thin
- Selection algorithms: J02-F16 E5 (ZLinq quickselect), I02-F21 E2 - thin
- Radix sorting: M02-F03 E5 (Mono only) - thin for IL2CPP and Burst
- Counting sort: I02-F21 E2, I02-F17 E2 - thin
- Priority queues: M03-F05 E5, E04-F24 E4
- Heap structures: M03-F05 E5, I01-F19 E4
- Graph traversal: Z031-F03 E5 (queue use only) - gap
- Spatial data structures: B16-F21 E4, B16-F23 E3, I02-F25 E2 - thin
- Dense and sparse grids: Z555-F02 E5, J09-F03 E5, Z555-F01 E4
- Compact indexing: M02-F11 E5, I01-F22 E4, I01-F10 E2
- Bitmask-based processing: F02-F09 E5, B15-F10 E4, B16-F10 E4
- Allocation-free iteration: M03-F04 E5, J09-F08 E5, M02-F10 E5
- Batch insertion and removal: F01-F05 E5, F03-F05 E5, E09-F14 E4
- Efficient collection initialization: E09-F14 E4, A17-F07 E4, A05-F13 E4 - no timing

### Arithmetic and numerical optimization (28)
- Integer arithmetic: Z092-F03 E5, A16-F18 E4, I06-F06 E4 (64-bit multiply helper on 32-bit Mono)
- Floating-point arithmetic: F02-F10 E5, A07-F04 E4 M (float in double), D06-F02 E4, G04-F08 E4
- Integer division: Z092-F03 E5, I06-F01 E4, I06-F05 E4, G11-F10 E4, H03-F16 E4 B
- Floating-point division: G04-F09 E4, B01-F08 E4, I01-F29 E4 - no timing
- Reciprocal multiplication: J02-F05 E5, Z092-F03 E5, Z092-F05 E5, I06-F03 E4
- Fused multiply-add: B01-F08 E4, Z163-F04 E4 - thin: no timing
- Strength reduction: I06-F05 E4 M, A08-F04 E4 I
- Bit shifts: A16-F18 E4 (masked shifts), E02-F16 E2
- Bit rotations: F01-F06 E5 (Rol inlining), E01-F18 E1 - thin: no rotate codegen check per backend
- Population count: F02-F09 E5, Z326-F05 E5, Z326-F08 E5
- Leading/trailing zero count: F02-F09 E5, Z092-F02 E5
- Bit scanning: F02-F09 E5, C07-F21 E4
- Bit packing: Z131-F10 E5, I01-F15 E4, Z555-F10 E4
- Power-of-two operations: Z031-F03 E5, F02-F09 E5
- Branchless arithmetic: Z092-F02 E5, M02-F04 E5, B15-F10 E4, I01-F27 E4
- Fixed-point arithmetic: I01-F36 E4 - thin: one finding, no timing
- Approximation algorithms: I01-F29 E4, B01-F10 E4, I17-F01 E1 - thin: no timing
- Polynomial evaluation: F02-F10 E5 (managed Taylor), B01-F10 E4, I17-F03 E1
- Horner's method: I17-F09 E4 B, I17-F04 E2 - thin
- Lookup tables: Z092-F02 E5, I15-F10 E4 I, E04-F18 E4
- Trigonometric approximations: F02-F10 E5, Z326-F06 E5, Z326-F07 E5, B01-F10 E4, I17-F02 E1
- Sqrt and rsqrt approximations: F02-F10 E5, Z326-F07 E5, I01-F29 E4
- Denormal handling: B01-F09 E4, G02-F07 E4, G11-F13 E1 - no timing
- Fast math: B01-F08 E4, B15-F06 E4, B15-F07 E4, I17-F09 E4
- Precision vs performance: Z326-F07 E5, B01-F10 E4, Z069-F06 E4
- Numerical stability: I01-F32 E4 B (Kahan) - thin
- Floating-point determinism: B01-F09 E4, B15-F08 E4, A07-F04 E4, Z163-F04 E4
- Cross-platform reproducibility: Z326-F07 E5 (Mono vs IL2CPP ulp), Z680-F05 E5 (signed zero), Z163-F04 E4, I01-F36 E4 - thin: no ARM run

### Compiler optimization (27)
- Method inlining: F01-F06 E5, A07-F05 E1, F05-F06 E4 M, H03-F04 E4 B, H01-F14 E4 I
- Inlining barriers: Z326-F06 E5 (icall blocks inlining), F01-F06 E5, H01-F14 E4 I
- AggressiveInlining: Z040-F04 E5, A07-F06 E1, H03-F02 E4 B
- NoInlining: F02-F10 E5, F02-F05 E5
- Hot/cold code separation: B06-F10 E4 B, H01-F13 E4 I, H03-F01 E4, C02-F01 E4
- Constant folding: B03-F06 E4 B, B03-F25 E4, C02-F11 E4, E04-F08 E4
- Constant propagation: H03-F17 E4 B, A07-F03 E4 M
- Dead-code elimination: C02-F11 E4, Z055-F02 E4 I, Z091-F01 E4
- Common subexpression elimination: H03-F03 E4 B, H01-F08 E4 I
- Escape analysis: C10-F03 E4 (no Unity backend does it), E08-F01 E4
- Devirtualization: J02-F13 E5, F03-F01 E4 M, F05-F03 E4, A08-F08 E4 I
- Alias analysis: B08-F01 E4 B, B08-F06 E4, H05-F05 E4 B/I
- Generic specialization: J02-F14 E5, Z555-F05 E5, A08-F09 E4
- Bounds-check elimination: Z118-F04 E5, M01-F09 E5, A02-F17 E4
- Redundant null-check elimination: A08-F02 E4 I, A08-F03 E4, B06-F11 E4 B
- Zero-initialization elimination: A02-F04 E4, A15-F07 E4 I, A03-F08 E4 M, Z007-F01 E4
- Register allocation: H01-F11 E4, A07-F03 E4 M, G07-F02 E4 B
- Instruction scheduling: H01-F11 E4, H05-F02 E4
- Compiler intrinsics: Z040-F03 E5 I, J15-F06 E5, A02-F13 E4, A11-F07 E4 M
- Compiler optimization hints: B06-F10 E4, B06-F11 E4, B06-F12 E4, B06-F13 E4, B08-F15 E4 (Burst only by nature)
- Code size: Z555-F05 E5 I, J02-F14 E5, A04-F11 E5, H01-F15 E4
- Debug vs release: M05-F01 E5, Z040-F01 E5, A16-F12 E4
- JIT vs AOT: A06-F02 E1, F11-F06 E4, A06-F05 E4
- Link-time optimization: H01-F09 E4, H01-F14 E4, K12-F05 E4 I
- Safety checks: Z094-F08 E5, A02-F17 E4, B01-F07 E4, B08-F18 E4
- Generated IL: A16 series E4, A18 series E4, H05-F13 E4
- Generated C++ and assembly analysis: J02-F13 E5, H05-F16 E4 (Burst Inspector), H05-F13 E4

### String processing and serialization (18)
- Allocation-free string processing: J02-F02 E5, F02-F05 E5, J09-F08 E5
- Span-based parsing: J09-F08 E5, F02-F07 E5, Z131-F01 E5
- Allocation-free formatting: F02-F06 E5, Z092-F03 E5, J02-F17 E5
- UTF-8 vs UTF-16: J02-F03 E5, Z011-F09 E4, D17-F04 E4
- Encoding and transcoding: F02-F08 E5, Z131-F02 E5, Z131-F04 E5, E03-F15 E4
- String concatenation: F02-F12 E5, M02-F12 E5, A05-F13 E4
- Reusable character buffers: F02-F04 E5, F02-F05 E5, J02-F02 E5
- Buffer writers: J02-F04 E5, J09-F06 E5, J05-F04 E5
- Numeric formatting: F02-F06 E5, Z092-F03 E5, Z680-F03 E5
- Numeric parsing: F02-F07 E5, Z131-F01 E5, Z680-F03 E5
- Binary serialization: J05-F13 E5, J05-F14 E5, J05-F21 E5
- Variable-length encoding: J05-F13 E5, I06-F13 E4
- Endianness: F02-F11 E5, J05-F12 E5
- Zero-copy parsing: J05-F18 E5, Z131-F07 E5, J05-F20 E4
- Batched data conversion: J05-F14 E5, J05-F06 E4
- Avoiding temporary strings: M02-F14 E5, F03-F08 E5, F02-F06 E5
- String hashing and comparison: F02-F01 E5, F02-F02 E5, F02-F03 E5, F03-F09 E5
- SIMD string operations: Z131-F05 E5 (SWAR), Z131-F04 E5, E03-F15 E4, I08-F02 E4 (Burst untimed)

### Concurrency and synchronization (27)
- Atomic operations: J15-F06 E5 I/M, B03-F23 E4 B, C10-F02 E4
- Memory ordering: A19-F01 E4, A19-F03 E4, Z055-F02 E4 I, Z163-F01 E2 - thin: no ARM64 hardware test (Z661 partial)
- Volatile operations: J15-F06 E5, A08-F14 E4 I
- Interlocked operations: J15-F06 E5, J15-F07 E5, A08-F14 E4, B03-F23 E4
- Memory barriers: J15-F06 E5, J02-F13 E5, Z010-F05 E5 (GC write barrier)
- Lock contention: Z010-F06 E5 (uncontended only), C10-F09 E4, I16-F07 E2 - thin: no contended timing
- Lock granularity: Z031-F02 E5, Z031-F04 E5 (library internals), E01-F07 E4 - thin
- Spinlocks: Z031-F02 E5, D14-F08 E4, N01-F19 E4
- Spin waiting: D14-F07 E4, Z680-F06 E4, Z162-F05 E1, G11-F17 E1 - no timing
- Lock-free data structures: Z031-F02 E5, J06-F03 E4, C06-F21 E4
- Wait-free algorithms: gap
- Concurrent queues: J15-F08 E5, Z555-F07 E4, D14-F17 E4
- Ring buffers: J15-F08 E5, Z031-F03 E5
- Producer-consumer: J15-F08 E5, Z555-F07 E4
- Work stealing: B14-F24 E4, Z163-F02 E4, A01-F32 E1
- Thread-local storage: J02-F02 E5, D14-F15 E4, D01-F23 E4, C11-F07 E4
- Thread-local accumulation: C10-F09 E4, B14-F07 E4, B14-F11 E4, Z083-F03 E4 - no timing
- False sharing: J15-F07 E5 I/M (x64), C12-F19 E4
- Cache-line contention: J15-F07 E5, C10-F09 E4
- Synchronization batching: J15-F08 E5, K07-F04 E4, E09-F08 E4
- Parallel reduction: Z083-F03 E4, I16-F07 E2, I02-F16 E2 - thin
- Work partitioning: B16-F10 E4, Z680-F06 E4, A01-F32 E1, G14-F04 E1, K10-F05 E3 - thin: no player timing of batch counts
- Task scheduling overhead: J06-F20 E5, F07-F03 E4, D14-F05 E4
- Job scheduling overhead: Z091-F02 E5 (Editor only), K10-F05 E3 (historical), J06-F33 E4 - thin: no 6.6 player timing
- Thread pool behavior: Z094-F08 E5 (worker count, Windows x64), D14-F04 E4, A13-F08 E4
- Allocation-free async operations: J06-F23 E5, M02-F07 E5, J06-F01 E4, E10-F03 E4
- Unity main-thread constraints: J06-F20 E5, Z094-F03 E5, C12-F04 E4

### Native interoperability and unsafe code (20)
- P/Invoke overhead: Z016-F04 E5 M, B03-F28 E4 B, D17-F01 E4 - thin: IL2CPP not timed
- Marshalling: D17-F01 E4, D17-F04 E4, D17-F06 E4, Z011-F09 E4
- Blittable parameters: F03-F05 E5, D17-F01 E4, C06-F19 E4, C02-F15 E4
- Native function pointers: Z016-F02 E5 M, Z016-F04 E5, A15-F03 E4 I, B19-F24 E4, K07-F04 E4
- Native call batching: K07-F04 E4, B19-F13 E4, B19-F17 E4 - no timing
- Unmanaged memory: B14-F04 E4, Z011-F08 E4 (mimalloc), D20-F05 E4
- Pointer lifetime: B14-F12 E4, D04-F03 E4, D04-F17 E4
- Pinning requirements: D04-F01 E4, D04-F02 E4, D04-F04 E4
- Managed reference safety: D04-F02 E4, C07-F15 E4, Z010-F04 E4
- Alignment requirements: J05-F12 E5 (x64), A19-F07 E4, A19-F09 E4, B03-F23 E4, B15-F18 E4 - thin: no ARM run
- Memory aliasing: B08-F01 E4, B08-F06 E4, B08-F09 E4
- Memory overlap: F03-F05 E5, Z031-F07 E5, H03-F14 E4
- Buffer overreads/overwrites: Z131-F09 E5, B14-F07 E4, B14-F15 E4, C07-F07 E1
- Integer overflow: A03-F04 E4, A14-F09 E4, A16-F18 E4, H03-F16 E4 B
- Undefined behavior in native dependencies: B03-F23 E4, B06-F11 E4, B08-F09 E4, Z055-F02 E4
- Unsafe API preconditions: C07-F17 E4, C02-F17 E4, D04-F13 E1
- Lifetime violations: D04-F12 E4, D04-F17 E4, B14-F12 E4, K07-F01 E3
- Thread safety: C02-F18 E4, B13-F20 E4
- AOT compatibility: J15-F09 E5, M03-F04 E5, J05-F15 E5, A06-F04 E4
- Managed code stripping: A04-F11 E5, Z771-F06 E5, J02-F14 E5

### Section 4 totals

312 items: 3 gaps (AoSoA, graph traversal, wait-free algorithms), 55 thin (marked above). Notes "no timing" without "thin" mark E4 codegen evidence judged enough for a rule but not for a cost figure.

## 3. Section 2 targets

| Target | Findings mentioning it (E5) | What the evidence is |
| --- | --- | --- |
| x64 | 771 (177) | All E5 timings on one machine: i7-5930K Haswell-E, Windows 10 (Mono player runtime, IL2CPP Release MSVC, Burst SSE4/AVX2 via bcl DLLs). No AMD, no hybrid Intel, no AVX-512 timing; Zen and newer Intel only E1 from manuals (G11, G07). |
| x86 32-bit | 191 (17) | Win32 Mono/IL2CPP codegen (E4) and some timings; mostly 64-bit helper calls and tearing (I06-F06, C10-F02). |
| ARM64 | 464 (0 measured on ARM) | Burst ARMV8A asm (E4), Android IL2CPP clang `-O2/-Os` output (Z055, Z341, H01), LLVM scheduling models (G14-F06). Every "E5" that names ARM64 timed x64 and only read ARM asm. Only ARM timings are historical: Pixel 3a/4a (K04, E3). |
| ARMv7 | 50 (2) | Codegen only (I06-F06, B06 guard ladder). |
| Android | 134 (3) | E4 build-output probes; no device run. |
| iOS / Apple silicon | 84 / 70 | Burst target sets (G14), IL2CPP `__Internal` (Z483); no device or Mac run. Apple core tables gated (Z403). |
| Web/WebAssembly | 113 (7) | Docs and Burst WASM32 asm (B06-F16 no SIMD), GC behaviour from source (L01-F10); whether IL2CPP Web with WebAssembly 2023 emits SIMD128 for C# loops is E1 only (H01-F07, B06). Nothing run in a browser. |
| Linux, macOS (desktop) | 91, 70 (0) | Codegen and docs only. |
| Consoles | 52 (8) | Inferred from MSVC/clang toolchains (Xbox via MSVC, Z326-F05); no console data, as expected without dev kits. |
| XR | 14 (1) | Incidental. |

Summary: every measured claim is x64 Haswell-E Windows. ARM64 (the main mobile target), Web and any second x86 microarchitecture have no Unity 6.6 timing at all.

## 4. Gaps ranked by value for Unity 6.6 game code

1. No measurement on ARM64 hardware (Android, iOS, Apple silicon): every ARM rule rests on asm or models. Needs a probe: rerun the existing E5 probes (Z326, M06-F01, J15-F06/F07, F02-F10, Z031-F03, M01-F05) as IL2CPP ARM64 players on one Android device (big and little cores pinned) and as macOS ARM64 Mono/IL2CPP/Burst on an M-series Mac.
   - Apple Firestorm microarchitecture (Dougall Johnson) | https://dougallj.github.io/applecpu/firestorm.html | public per-instruction latency and buffer data for Apple cores; substitute for the gated Apple guide (Z403)
2. ARM64 memory ordering untested on hardware: IL2CPP plain reference stores are unordered (A19-F01/F03), so publication bugs only show on ARM. Needs a probe: a publish/poll litmus test as an Android IL2CPP player, plain store vs `Volatile.Write`, counted failures.
   - Weak vs. Strong Memory Models (Preshing) | https://preshing.com/20120930/weak-vs-strong-memory-models/ | which reorderings ARM allows that x86 hides; frames the probe
3. Web/WebAssembly performance unmeasured: no browser timing, wasm SIMD128 use by IL2CPP unverified. Needs a probe: Web build with WebAssembly 2023 on and off, inspect the wasm for v128 ops, time the Z326 loops in a browser.
   - Emscripten: Using SIMD with WebAssembly | https://emscripten.org/docs/porting/simd.html | `-msimd128`, autovectorization and which SSE/NEON forms emulate or scalarize on wasm
4. Job system costs in players: schedule/complete overhead and `IJobParallelFor` batch count are Editor-only E5 (Z091-F02) or E1. Needs a probe: Windows x64 and Android players, empty and light jobs, batch counts 1-1024, per-job and per-batch cost.
5. DOD layouts untimed in 6.6: SoA vs AoS vs AoSoA, hot/cold split, sparse sets, handles (all E2-E4). Needs a probe: one particle update in Mono, IL2CPP and Burst over AoS, SoA, AoSoA(4/8) and hot/cold split; sparse set vs `Dictionary<int,T>` lookups.
   - ISPC Performance Guide | https://ispc.github.io/perfguide.html | SoA and blocked (AoSoA) layouts versus gathers, with the trade-offs
   - ECS back and forth, part 2: where are my entities? (skypjack) | https://skypjack.github.io/2019-03-07-ecs-baf-part-2/ | sparse-set storage (sparse plus packed arrays) as EnTT uses it
   - Handles are the better pointers (Andre Weissflog) | https://floooh.github.io/2018/06/17/handles-vs-pointers.html | index-plus-generation handles, cache friendliness, use-after-free detection
6. Graph traversal and spatial structures (pathfinding, neighbour queries): gap and E2/E3 only.
   - Implementation of A* (Red Blob Games) | https://www.redblobgames.com/pathfinding/a-star/implementation.html | BFS, Dijkstra, A* with C# code and priority-queue choices
   - Spatial Partition (Game Programming Patterns) | https://gameprogrammingpatterns.com/spatial-partition.html | fixed grid first, quadtrees and others as variants
7. Lock contention, lock granularity, parallel reduction: only uncontended locks timed (Z010-F06). Needs a probe: 2-16 threads on one lock vs striped locks vs per-thread partials, Mono and IL2CPP players.
   - Locks Aren't Slow; Lock Contention Is (Preshing) | https://preshing.com/20111118/locks-arent-slow-lock-contention-is/ | measured lock cost versus hold time and contention
8. Loop transforms beyond Burst: unswitching, peeling, fusion, fission, tiling known only for Burst (H03) and untimed; IL2CPP clang (Android) and MSVC (Windows) behaviour unknown. Needs a probe: il2cpp output through NDK clang `-O2`/`-Os` and MSVC `/Ox` for these loop shapes, plus manual fused/tiled versions timed.
9. Stack size limits: no per-platform thread stack data for stackalloc rules. Needs a probe for Unity job worker and main-thread stacks; OS defaults from:
   - Thread Stack Size (Microsoft Learn) | https://learn.microsoft.com/en-us/windows/win32/procthread/thread-stack-size | 1 MB default reserve, guard page, how size is set
   - Threading Programming Guide: Thread Management (Apple) | https://developer.apple.com/library/archive/documentation/Cocoa/Conceptual/Multithreading/CreatingThreads/CreatingThreads.html | iOS main 1 MB, macOS main 8 MB, secondary threads 512 KB
10. IL2CPP P/Invoke and function-pointer call cost untimed (Mono only, Z016-F04). Needs a probe: IL2CPP Release player, DllImport vs `delegate* unmanaged` vs Burst function pointer, ns per call.
11. Second x86 microarchitecture: all timings Haswell-E. Needs a probe: rerun the x64 E5 set on one Zen 3+ and one Intel hybrid (P/E) machine.
12. CPU background items only E1/E2 (out-of-order, ports, front end, TLB, coherence). Low rule value; one source ties them together:
    - Performance speed limits (Travis Downs) | https://travisdowns.github.io/blog/2019/06/11/speed-limits.html | width, ports, loads/stores, bandwidth, dependency chains, front end, OoO buffers as separate limits
13. Numerics thin spots: Kahan/compensated sums (I01-F32 only), Horner/Estrin, fixed-point, cross-platform FP reproducibility (no ARM). Needs a probe: same float kernels on x64 and ARM64 IL2CPP (clang `-ffp-contract`) and Burst, compare bits.
14. Vectorization profitability, vectorized sorting, vectorized math timing: asm only. Needs a probe: time Burst loops at n = 4-64 per target; time FloatPrecision Standard/Low/High.
15. Wait-free algorithms: gap; low value for game code (lock-free and SPSC rings are covered). No source proposed.

## 5. Counts

Findings parsed: 2,074 (Z177-F15 is an audit note without an evidence level).

Per evidence level: E0 23, E1 282, E2 154, E3 37, E4 1,376, E5 201, none 1.

Per topic tag (a finding can carry several; E0/E1/E2/E3/E4/E5):

| Tag | Findings | E0 | E1 | E2 | E3 | E4 | E5 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| unity-compat | 1002 | 3 | 125 | 48 | 5 | 691 | 129 |
| compiler | 762 | 1 | 76 | 45 | 6 | 576 | 58 |
| allocation-gc | 614 | 5 | 78 | 42 | 14 | 385 | 90 |
| burst-jobs | 480 | 1 | 33 | 19 | 18 | 389 | 20 |
| measurement | 420 | 11 | 74 | 16 | 21 | 198 | 99 |
| algorithms-collections | 357 | 4 | 20 | 47 | 5 | 211 | 70 |
| csharp-general | 337 | 2 | 39 | 34 | 7 | 219 | 36 |
| memory-layout | 305 | 2 | 50 | 41 | 9 | 175 | 28 |
| simd | 280 | 0 | 19 | 24 | 2 | 220 | 15 |
| concurrency | 277 | 2 | 43 | 22 | 5 | 182 | 23 |
| strings-serialization | 265 | 0 | 23 | 30 | 3 | 152 | 57 |
| numerics | 247 | 0 | 22 | 24 | 4 | 173 | 24 |
| cpu-architecture | 243 | 5 | 37 | 42 | 0 | 148 | 11 |
| interop-unsafe | 234 | 2 | 39 | 5 | 3 | 173 | 12 |
| loops | 185 | 2 | 8 | 20 | 1 | 140 | 14 |
| dod | 76 | 5 | 8 | 30 | 1 | 29 | 3 |

Non-standard tags used (should be mapped at merge): unity-api 4, gc 4, strings-text 2, tooling 2, threading 1, async 1, burst 1, build-size 1, gc-allocation 1.

Per backend named on the Applies to line (a finding can name several): IL2CPP 1,365, Mono 1,322, Burst 899, general managed 359, none named 175. By evidence: Mono E5 185, IL2CPP E5 181, Burst E5 58, general managed E5 7. Burst E5 timings are 58 findings, all from bcl-built DLLs on the same x64 machine.
