# Merged findings: cpu-architecture

Status: done (ID check passed: 28 of 28 homed IDs placed exactly once, 27 in candidate Evidence lines and tables, 0 in Dropped, 1 in Re-home (Z031-F07); none missing, none duplicated, no other ID homed here). 15 candidates, none hard.
Inputs: research/findings at commit 76e4fcb ("research: frozen merge input set"); homes.md; 28 homed findings read in full; tagged IDs opened only where cited; research/fixes.md; knowledge/ at origin/main 3a16532; pilot candidates in merged/loops.md and merged/numerics.md and the finished merges compiler.md, concurrency.md, measurement.md for cross-references; 2026-12-12.

Reading notes: each input finding ID has exactly one home, either in one candidate's Evidence line, in Dropped or in Re-home. Rule, Conflicts and Verify lines may mention IDs homed elsewhere. Knowledge line numbers refer to origin/main. Every number names its core; all timings in these findings are vendor tables, uops.info, Agner Fog, Dougall Johnson or Burst code generation, none from Mark's test machine (i7-5930K, Haswell-E, Windows 10) unless a candidate says so, and no other hardware is available for reruns (HANDOFF Decisions). No knowledge/ folder covers CPU microarchitecture; the candidates propose `knowledge/cpu-architecture/` with four files (store-forwarding.md, x86-vector-isa-costs.md, core-variation.md, memory-throughput.md) plus additions to existing files.

## Candidates

### CPU-01: Do not write a value in narrow pieces and read it back wide at once; let struct-returning Burst helpers inline
- Class: default (hardware, every backend); conditional on the shape sitting in a hot path
- Rule: In hot code, do not store a value as narrow pieces and load it straight back as one wider value: filling `float` fields or a `stackalloc`/fixed buffer element by element and then reading `float4` or `v128`; writing bytes and reading an `int` or `long` (serialization over a just-written buffer); writing two `int` fields of an explicit-layout union and reading the `long`; reading a 12-byte `float3` or an 8-byte pair at a non-half offset of a just-written 16-byte vector. Build the wide value in registers (`new float4(a, b, c, d)`, shifts and ors) or write the buffer well before it is read. In Burst, a non-inlined helper that returns a struct larger than 16 bytes through a hidden buffer writes it with mixed-width stores and the caller copies it with loads that each span two stores: let such helpers inline, pass the destination by `ref` or pointer so the callee writes the final location, or return structs of 16 bytes or less. The reverse (one wide store, then narrow loads of its aligned halves or quarters) forwards on current cores. Read the Burst Inspector before rewriting: inside one function with a visible local buffer Burst already turns the element stores plus vector load into register inserts. Also avoid keeping a store and a later load in flight whose addresses differ by a multiple of 4 KiB (4K aliasing; G04-F07, homed in memory-layout).
- Do not apply when: the store is long committed before the read (written in an earlier pass); the code is not hot; the Inspector shows Burst already merged the stores.
- Backends: Burst 2.0 X64_SSE4 and ARMV8A_AARCH64 (probed shapes); IL2CPP (the C++ compiler decides the same way, not probed); Mono (copies structs with register-sized moves or `memcpy`, A07-F13 homed in compiler; not probed).
- Mechanism: a load is served from the store buffer only when one pending store covers all its bytes in a layout the forwarding network supports; otherwise it waits until the stores reach L1.
- Evidence:

| Core or backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Skylake-family, Ice/Tiger Lake, Goldmont/Tremont, Zen 1 to Zen 5, Jaguar; Burst X64_SSE4 and ARMV8A | E1, E4 | G04-F02 | per-core round trip and failure cost (Skylake-family 4-5 cycles, failed wider or two-store read about +11; Ice Lake failures 19-20 cycles write-to-read; Zen 4 +11, Zen 5 +12; Zen 1 to 3 forward nearly every shape, partial overlap 6-7 or about 10); Burst probe: local buffer round trip removed, 24-byte sret return written 4+16+4 and reloaded 16+8 |
| AMD Zen 1, 2, 3, 5 | E1 | G11-F09 | one store must contain all load bytes, alignment irrelevant; eligibility by address bits 11:0 (4K aliasing); store queue 44 (Zen 1), 48 (Zen 2), 64 (Zen 3), 104 (Zen 5) |
| x86 (VCL manual) | E1 | I11-F13 | building a vector from scalars just written to a small array stalls; insert lanes or write the array well ahead |

- Also relevant: G04-F03 (homed in LOOPS-01) for a loop-carried value in memory; Z790-F03 (homed in CPU-09) for Apple cores; G02-F02 (homed in burst-jobs) for Burst's struct-return convention.
- Conflicts: I11-F13 names the element-fill-then-vector-load shape as a risk in Burst (unverified there); G04-F02's probe (E4) shows Burst removes it for a visible local buffer and keeps it only across non-inlined struct returns and data written by other code. Settled in favour of G04-F02 for local buffers.
- Knowledge target: new file knowledge/cpu-architecture/store-forwarding.md (no knowledge file mentions store forwarding; grep `store.forward` finds nothing); knowledge/span-simd-concurrency/simd.md (missing: build vectors in registers, not from a just-written array).
- Verify: Burst timing of the sret helper inlined versus not on Haswell-E (possible on the test machine); the same shapes in IL2CPP clang and MSVC output; Arm cores other than Apple (no source covers their forwarding rules).

### CPU-02: Leave `vzeroupper` to Burst; check native AVX plug-ins for SSE/AVX transition penalties
- Class: conditional (Burst AVX2 target; native plug-ins built with AVX)
- Rule: Write no `X86.Avx.mm256_zeroupper()` calls by hand: on the AVX2 target Burst emits `vzeroupper` before calls to non-inlined code and before every return from a function that used 256-bit registers, emits 128-bit intrinsics in VEX form, and ends auto-vectorized loops with it, so Burst code leaves no dirty upper state to Mono, IL2CPP or engine code. The remaining risk is a native plug-in or third-party library built with AVX that returns to SSE code without `vzeroupper`; if an Intel profile shows `ASSISTS.SSE_AVX_MIX` events (TMA metric Mixing_Vectors above about 5%), fix that library's build.
- Do not apply when: X64_SSE2 and X64_SSE4 targets (legacy SSE only, never dirty the state); ARM.
- Backends: Burst 2.0 AVX2 target (probed); native plug-ins called from Mono or IL2CPP; whether IL2CPP Windows players are compiled with `/arch:AVX` or `/arch:AVX2` was not checked.
- Mechanism: legacy SSE instructions must preserve bits 255:128 of their destination, so with a dirty upper state the core saves it (Haswell, Broadwell, Ice Lake Client, Zen 2, Zen 3), merges it per instruction (Skylake, Zen 5) or runs a microcode assist (Golden Cove); `vzeroupper` returns the core to the clean state at zero latency.
- Evidence:

| Core or backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Intel Haswell, Broadwell, Ice Lake Client, Skylake, Golden Cove; Burst AVX2 | E1, E2, E4 | G07-F01 | Intel manual: state-copy penalty (Haswell, Broadwell, Ice Lake Client), dependency plus blend per SSE instruction (Skylake), several hundred cycles per mix (Golden Cove, measured on Sapphire Rapids); Agner: about 70 cycles per transition Sandy Bridge to Broadwell; probe: `vzeroupper` before call and `ret`, none before a later function-pointer call, VEX.128 for 128-bit intrinsics |
| AMD Zen 2, Zen 3, Zen 5; Burst AVX2 | E1, E4 | G11-F14 | about 100-cycle micro-fault per transition on Zen 2 and Zen 3, a merge dependency on Zen 5, none described for Zen 1; GDC 2023 case 60% faster after adding the missing `vzeroupper`; four `vzeroupper` in the probe |

- Also relevant: G04-F06 (homed in CPU-03) for Agner's per-core transition figures (about 70 cycles Haswell/Broadwell, about 130 Zen 2 and Zen 3, none on Zen 1 and Jaguar); B06-F06 (homed in simd) and D06-F04 (homed in NUMERICS-15) for the same `vzeroupper` placement.
- Conflicts: Zen 2 and Zen 3 transition cost about 100 cycles (AMD guides, G11-F14) against about 130 (Agner, G04-F06); same advice, no code consequence; quote both as a range.
- Knowledge target: new file knowledge/cpu-architecture/x86-vector-isa-costs.md; knowledge/span-simd-concurrency/simd.md:27-29 (Route B; fixes.md: simd.md L29 missing condition lists the Burst intrinsics; add that `vzeroupper` is automatic).
- Verify: which `/arch` switch IL2CPP Windows player builds use; Mono x64 JIT float encodings (legacy SSE expected, not verified).

### CPU-03: Measure Burst AVX2 against SSE4 with the real job length, spacing and target CPUs before relying on AVX2
- Class: benchmark-dependent; architecture-specific
- Rule: Do not assume the AVX2 target, or an AVX2-only intrinsic path, beats SSE4. (a) Skylake-family client cores (6th to 10th generation Core) keep the upper 128-bit lanes powered down: the first 256-bit instruction after about 2.7 million cycles (about 675 µs at 4 GHz) without one starts a warm-up of about 56,000 cycles (about 14 µs) at about 4.5 times lower 256-bit throughput, so a short AVX2 job run once per frame after a pause can gain little or lose; Burst exposes no control. (b) Zen 1 and Zen+ execute 256-bit operations as two 128-bit halves (`vaddps ymm` 2 ops at one per cycle against `xmm` 1 op at two per cycle): AVX2 gives fewer instructions and FMA there, not FP throughput, and 16-byte alignment is enough; from Zen 2 the datapath is 256-bit and 32-byte-aligned 256-bit data helps. (c) On Skylake-SP and Cascade Lake Xeons (dedicated server builds) 256-bit FP multiply and FMA "heavy" work raises the core's frequency license (up to 500 µs to switch, about 2 ms before it drops back, reset by every qualifying instruction), slowing the scalar code that follows on that core. Compare AVX2 and SSE4 builds with the real job length and spacing on the slowest supported CPU class, and keep a 128-bit path for AVX2-only intrinsic code.
- Do not apply when: long or back-to-back AVX2 work on Zen 2 and later or Intel Ice Lake and later client cores (their warm-up applies only to 512-bit instructions, which Burst never emits); client desktop CPUs for point (c) (Intel documents no license behaviour there).
- Backends: Burst x64 AVX2 against X64_SSE4; Mono and IL2CPP code compiled at SSE level stays unaffected unless it runs right after such a burst on the same core.
- Mechanism: power gating of the upper vector lanes (Skylake-family); a 128-bit FP datapath (Zen 1, Zen+); current-limited frequency licenses with hysteresis (Skylake Server).
- Evidence:

| Core | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Skylake-family client (warm-up); Haswell, Broadwell, Zen 2, Zen 3 (transitions) | E1, E4 | G04-F06 | warm-up of about 56,000 cycles at about 4.5x lower throughput, power-down after about 2.7M cycles, Ice/Tiger Lake only for 512-bit; Burst AVX2 probe places `vzeroupper` before calls and returns |
| Skylake-SP, Cascade Lake, Broadwell Xeon, Ice Lake Client | E1, E2 | G07-F03 | license levels 0 to 2, up to 500 µs to raise, about 2 ms to drop; Burst has no AVX-512 target, so 256-bit heavy work (level 1) is the exposure; Agner: upper-half warm-up typically 10-20 µs, power-down after about 1 ms |
| AMD Zen 1, Zen+ (Zen 2 and later for contrast) | E1, E2 | G11-F05 | 256-bit ops and loads as two halves, `vdivps ymm` latency 12 at one per 6 cycles, F16C conversions microcode on Zen 1; uops.info `vaddps ymm` 2 µops on Zen+, 1 on Zen 2 to Zen 4 |

- Also relevant: G04-F11 (homed in CPU-07) for Gracemont E-cores that also split 256-bit operations; Z790-F10 (homed in CPU-11) for Zen 1 counting each 32-byte load twice; Z059-F06 and B15-F05 (homed in burst-jobs) for the default x64 target set; G11-F06 (homed in simd) for AVX-512 absence.
- Conflicts: whether the default x64 Burst target set includes AVX2 (B15-F05, Manual: SSE2 plus SSE4; Z059-F06, 6.6 IL: SSE2 plus AVX2) decides whether default builds meet (a) to (c) at all; already listed in numerics.md Conflicts; settle by reading the target list of a player build's Burst output.
- Knowledge target: knowledge/jobs-burst-dots/burst.md:3 (fixes.md: burst.md L3 "targeting the CPU ... (ARM NEON)" is an unverified entry that asks to name targets and conditions; this adds per-core AVX2 conditions); new file knowledge/cpu-architecture/x86-vector-isa-costs.md.
- Verify: Mark's i7-5930K is Haswell-E: no Skylake-family warm-up, no Zen 1 halves, no server license, so none of (a) to (c) can be timed on the test machine (hardware-limited); the default target set (Conflicts).

### CPU-04: Ship scalar pdep/pext in Burst only where the target population excludes Zen 1, Zen+ and Zen 2; Burst cannot tell them apart at run time
- Class: architecture-specific
- Rule: Under the AVX2 target, `X86.Bmi2.pdep_u32/u64` and `pext_u32/u64` run on every CPU with the AVX2 feature set, including Zen 1, Zen+ and Zen 2, where they are microcode (64-bit `pdep` 6 µops, about 18 (Zen+) and 19 (Zen 2) cycles per instruction); Burst dispatches by CPU features and 6.6 has no CPUID class, so a job cannot tell Zen 2 from Zen 3. Keep the magic-number spread as the default for Morton codes and bit spreading (about 25 to 30 instructions on every x86 core; Burst vectorizes it in array loops, where it can beat scalar `pdep` even on Zen 3 and later), and ship scalar `pdep`/`pext` only when the shipped hardware is known to be Intel Haswell or later big cores, Gracemont or Zen 3 and later, or after measuring both on Zen 2. This turns NUMERICS-31's Zen 1 and Zen 2 exception (E0 there) into a deployment condition.
- Do not apply when: the target population is known (console or fixed hardware with fast BMI2); SSE targets and ARM (no `pdep`; `IsBmi2Supported` is false).
- Backends: Burst AVX2 target only; Mono and IL2CPP have no `pdep` and use the magic numbers.
- Mechanism: on Family 17h (Zen 1, Zen+, Zen 2) PDEP/PEXT are a microcode sequence; from Zen 3 they are one ALU op with latency 3 (one per cycle; three per cycle on Zen 5).
- Evidence: AMD Zen E1, E2 G11-F01 (AMD latency sheets for Families 17h and 19h and Zen 5; uops.info 64-bit `PDEP` on Zen+ to Zen 5).
- Also relevant: G04-F10 (homed in CPU-06) for the same figures from G05 plus Intel and Gracemont; I15-F06 (homed in NUMERICS-31) for the magic-number and `pdep` code generation; B01-F12 (homed in burst-jobs) for feature-based dispatch.
- Conflicts: I15-F06's E0 note that pre-Zen 3 `pdep` is slow is settled by G11-F01 and G04-F10 (E1, E2): about 18-19 cycles per `pdep` on Zen+ and Zen 2.
- Knowledge target: proposed knowledge/compiler-runtime/bit-operations.md (NUMERICS-31; add the deployment condition); new file knowledge/cpu-architecture/x86-vector-isa-costs.md (per-core table).
- Verify: `pdep` against the magic numbers in a Burst loop on Zen 2 (no AMD hardware available).

### CPU-05: Prefer a layout change over hand-written AVX2 gathers; keep trigonometric arguments range-reduced in AVX2 Burst code
- Class: architecture-specific
- Rule: Do not hand-write `X86.Avx2.*gather*` intrinsics as a speed-up; restructure the data instead (SoA, sorted or blocked indices). An 8-lane gather costs about 11 cycles on Haswell, 5 on Skylake-family, 3 on Golden Cove, about 30 on Gracemont, 20 on Zen 1/Zen+, 16 on Zen 2, 8 to 9 on Zen 3 and Zen 4, about 6 on Zen 5, with about 50 cycles latency on Crestmont E-cores; Intel's Gather Data Sampling microcode fix (on by default) slows gather-heavy code by up to 50%. If a gather path stays, keep an SSE4 or scalar path and measure on the slowest supported CPU (a hybrid client may run the job on an E-core). Burst's vectorizer never forms gathers from user indexed loads, but the AVX2 SLEEF `math.sin` takes a `vgatherdps` path for large arguments: keep angles and phases range-reduced (accumulate phase modulo 2π instead of passing a growing time).
- Do not apply when: Intel Broadwell to Skylake big cores with data in cache and more than two elements per gather (Intel measured the hardware gather ahead of a software insert sequence there); SSE4 and ARM targets (no gathers; Neon has none).
- Backends: Burst AVX2 target (intrinsics and SLEEF); Mono and IL2CPP have no gather.
- Mechanism: a gather issues one load per lane plus merge and mask bookkeeping, in microcode on several cores; it does not make scattered reads cheaper.
- Evidence:

| Core or backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Intel Haswell to Skylake, Crestmont, GDS-affected parts; Burst AVX2 | E1, E4 | G07-F10 | Intel usage rules (loads plus shuffles for sequential, small-stride, transposed or repeated patterns), Crestmont about 50 cycles, GDS up to 50%; probe: `mm256_i32gather_ps` becomes `vgatherdps` with the destination zeroed first |
| AMD Zen 1 to Zen 5 (Intel for comparison); Burst AVX2 and X64_SSE4 | E1, E2, E4 | G11-F03 | microcode on Zen 1 to Zen 3; uops.info `vpgatherdd ymm` 20, 16, 8, 8, 5.7 cycles (Zen+ to Zen 5) against 11, 5, 3 (Haswell, Skylake, Alder Lake-P); `SinF4` has four `vgatherdps` behind magnitude checks, `SinLoop` 20; SSE4 calls the SSE4 SLEEF kernel without gathers |

- Also relevant: G04-F10 (homed in CPU-06) for per-core gather figures from G05; I01-F06 (homed in simd) for gathers tying scalar indexed loads; Z162-F07 (homed in simd) for the GDS fix; Z069-F01 (homed in simd) for when LLVM forms gathers at all.
- Conflicts: none (G04-F10 and G11-F03 give the same order per core from different instruction forms).
- Knowledge target: knowledge/span-simd-concurrency/simd.md:3 (agrees: SoA prerequisite, gather overhead; fixes.md: simd.md L3 missing condition entry is unverified, G11-F03 and G07-F10 back the gather part); new file knowledge/cpu-architecture/x86-vector-isa-costs.md.
- Verify: the argument threshold of the AVX2 SLEEF sine's gather path and whether `SinLoop`'s gathers sit behind the same test (G11-F03 left both open); gather timing on Haswell-E (possible on the test machine).

### CPU-06: In hand-written AVX2 code, avoid masked stores and lane-crossing permutes where Zen 1 to Zen 4 matter, and interleave 32-bit vector multiply chains
- Class: architecture-specific
- Rule: Before writing an AVX2 intrinsic path, check the per-core cost of the instructions it relies on; the AVX2 ISA level says nothing about speed. (1) 256-bit masked stores (`X86.Avx.mm256_maskstore_ps`, `X86.Avx2.mm256_maskstore_epi32`, and what Burst's AVX2 vectorizer emits for if-converted stores and folded tails) cost 1 cycle on Skylake-family and Golden Cove, 2 on Gracemont, 0.5 on Zen 5, but 11 to 12 (42 to 44 µops) on Zen 1 to Zen 4 and 22 on Jaguar: use LOOPS-11's read-select-unconditional-store form where legal. (2) Lane-crossing 8x32 permutes (`mm256_permutevar8x32_ps`/`_epi32`, `vpermps`/`vpermd`) have latency 3 on Intel big cores and 4 on Zen 4 and Zen 5 but up to 8 on Zen 2 and Zen 3 and one per 4 cycles on Zen+: for left-packing, transposes and in-register AoS-to-SoA on those cores prefer in-lane shuffles or the 128-bit pattern. (3) 32-bit vector multiply (`pmulld`, `int4 * int4`, `uint4` hash mixing) has latency 10 on Skylake-family, Ice Lake and Golden Cove against 3 to 4 on Zen: interleave independent hash streams so the chain is not latency-bound. (4) Scalar 64-bit multiply is 3 cycles at one per cycle on big cores but 5 on Tremont and Gracemont and 6 at one per 4 cycles on Jaguar: prefer 32-bit hashes where those cores matter.
- Do not apply when: the target population is Intel big cores or Zen 4 and later only (points 1 and 2 are cheap there); masked loads (cheap on every listed core except Jaguar, where an all-zero mask takes over 300 cycles).
- Backends: Burst AVX2 target (intrinsics and auto-vectorized masked stores); IL2CPP and Mono only for point 4.
- Mechanism: instructions implemented in microcode or split into many µops on some cores; Zen 1 to Zen 3 FP units are built from 128-bit halves, so a full 8-lane permute crosses them.
- Evidence: x86 E1 G04-F10 (G05 sheets and uops.info for `pdep`/`pext`, gathers, `vmaskmovps`, `vpmulld`, `vpermps`, 64-bit `imul` on Skylake, Ice Lake, Alder Lake P and E, Zen+ to Zen 5, Jaguar, Tremont); AMD Zen E1, E2 G11-F04 (AMD sheets list `vpermps`/`vpermd` as microcode on Zen 2 and Zen 3; uops.info Zen+ to Zen 5).
- Also relevant: G11-F02 and G07-F11 (homed in LOOPS-11) for masked stores from Burst's vectorizer; H02-F08 (homed in LOOPS-12) for folded tails; I15-F06 (homed in NUMERICS-31).
- Conflicts: none.
- Knowledge target: new file knowledge/cpu-architecture/x86-vector-isa-costs.md; knowledge/span-simd-concurrency/simd.md:27-29 (Route B; missing per-core instruction costs).
- Verify: which auto-vectorized loop shapes Burst lowers to `vpermps`/`vpermd` (G11-F04: not probed); timings on Zen (no AMD hardware).

### CPU-07: Expect the same job to take different time on different workers; size for and benchmark on the slowest core class you ship to
- Class: conditional (hybrid x86, SMT, Android big.LITTLE and Apple P/E devices)
- Rule: Builds on CONC-25 (several batches per worker, no fixed core count). (1) Per-core speed of the main thread matters more than core count: Unity's game loop and most scripts run serially on it. (2) Size job batches and per-job working sets for the slowest core class that may run them: Alder Lake Gracemont E-cores split 256-bit operations and have higher FP latencies; Goldmont and Tremont are 3-wide without AVX (Burst runs the SSE4 variant there); Apple Icestorm retires 4 µops per cycle against Firestorm's 8, with an out-of-order window of about one fifth (about 60 against 330 retire groups, 30 against 130 loads in flight). (3) On small cores, hand-interleaving independent chains (several accumulators, batched lookups; LOOPS-14) matters more, because their window cannot overlap the work for you. (4) Benchmark in wall time after a warm-up, never in TSC cycles across machines, and include an E-core or Atom-class laptop, a Zen 2 machine and an Apple E-core when per-core differences matter (Zen clocks vary from about 8% to 120% of nominal with load and temperature). (5) Do not read a per-core hardware property once and cache it on asymmetric CPUs (line size, feature flags, core type): Mono's JIT crashed on Exynos big.LITTLE phones that way (fixed in Unity's Mono); `JobsUtility.CacheLineSize` is a constant 64, not a per-core read.
- Do not apply when: homogeneous desktop CPUs without SMT; a single short job.
- Backends: all (hardware); Burst's load-time dispatch picks the target by CPU features, so Goldmont/Tremont run SSE4 code.
- Mechanism: heterogeneous cores and SMT siblings sharing µop cache, execution units and caches give different instruction throughput per worker; frequency management changes cycles per second, not cycles per instruction.
- Evidence:

| Core or platform | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Alder Lake (Golden Cove, Gracemont), Goldmont/Tremont, SMT cores, Zen CCX layouts, Jaguar | E1 | G04-F11 | E-cores split 256-bit ops, Atom cores 3-wide without AVX or macro-fusion, SMT gives nothing above about 2 IPC per thread, Zen clocks 8-120% of nominal |
| Apple M1 Firestorm and Icestorm | E1 | Z790-F01 | 8 against 4 µops per cycle; 6 integer, 4 load/store, 4 SIMD units against 3, 2, 2; window and load/store buffers several times larger on the P core |
| mobile big.LITTLE (book) | E0 | K03-F02 | the main loop is serial; core counts do not predict throughput |
| Mono ARM64 JIT on Exynos big.LITTLE | E2, E1 | Z163-F01 | instruction-cache line size cached on a big core broke flushes on little cores; Unity's Mono uses a fixed stride; no 6.6 Mono ARM64 target reaches the path |

- Also relevant: G14-F04, G11-F16, I16-F08, I01-F17 (homed in CONC-25) for worker counts and SMT; G14-F07 and Z163-F02 (homed in CONC-22) for Apple P/E scheduling; G14-F06 (homed in LOOPS-14) for in-order Arm little cores; Z790-F09 (homed in MEAS-28) for speed limits per core; D14-F18 (homed in memory-layout) for 128-byte padding.
- Conflicts: none among the findings. Z163-F01 corrects a source chain, not a finding: crossbeam cites the Mono post for 128-byte padding on aarch64, but the post shows only instruction-cache lines, so 128-byte data padding on Android Cortex cores has no support from it (D14-F18 rests on Apple and Intel sources instead; see memory-layout.md).
- Knowledge target: new file knowledge/cpu-architecture/core-variation.md; knowledge/jobs-burst-dots/job-rules-and-scaling.md:6 (fixes.md: job-rules-and-scaling.md L6 wrong worker count; extends with core classes); knowledge/measurement/measurement-traps.md (missing: cycle counts across machines, one run per core class).
- Verify: hardware-limited (no hybrid Intel, Zen 2, Atom or Apple device; HANDOFF Decisions).

### CPU-08: On Apple cores, treat the x86 division and reciprocal-estimate rules as core-specific
- Class: architecture-specific (Apple M1/A14 cores; inferred from measured latencies, not measured in Unity)
- Rule: On the Apple P core (Firestorm) single-precision `fdiv` is 8 cycles at one per cycle (double 10) and `sdiv`/`udiv` 7 to 9 cycles at one per 2, about the same for 32 and 64 bits. So hoisting a reciprocal out of a throughput-bound Burst loop still pays (divide issues on one unit, multiply on four), but keeping integer division 32-bit gains nothing there, and estimate-plus-Newton forms (`math.rcp` under `FloatMode.Fast`, `vrecpeq_f32` plus steps, NUMERICS-33) do not pay: `frecpe` runs on the same single unit as `fdiv`, and two Newton steps (`frecps` plus `fmul`, 4 cycles each) take longer than one 8-cycle divide. On the Apple E core (Icestorm) integer division is unpipelined, 7 to 21 cycles each (64-bit slow cases worst), so a hash `% length` in a job is several times dearer on E cores: use power-of-two masks. Filling Firestorm's four 128-bit FP pipes (add 3, multiply and FMA 4 cycles) needs about 12 independent add chains or 16 FMA chains (Icestorm, two pipes: 6 and 8); 4 to 8 `float4` accumulators (LOOPS-14) already remove most of the latency bound. Per clock, Firestorm's four 128-bit pipes give the same float lanes as two 256-bit AVX2 pipes, so Burst Neon code is not at a width disadvantage there.
- Do not apply when: x86 cores (NUMERICS-24's figures: 64-bit division 4 to 14 times slower than 32-bit on Skylake-family); Android Arm cores (not covered by this source).
- Backends: Burst ARMV8A_AARCH64 (iOS) and ARMV8A_AARCH64_HALFFP (macOS), IL2CPP clang and Mono ARM64 alike; Apple M1/A14 cores only.
- Mechanism: one pipelined divide, square-root and estimate unit on the P core against four multiply/FMA pipes; an iterative, unpipelined integer divider on the E core.
- Evidence: Apple M1 E1 Z790-F02 (Dougall Johnson's counter-based latency and throughput tables for Firestorm and Icestorm).
- Also relevant: G04-F09, G11-F10, G11-F11 (homed in NUMERICS-24) for x86 division; I01-F29, I01-F35 (homed in NUMERICS-33) for estimates; G04-F08 (homed in LOOPS-14) for x86 add latency.
- Conflicts: NUMERICS-33 allows estimate-plus-Newton where precision permits; Z790-F02 infers that it does not pay on Firestorm. Not a contradiction but a missing core condition; settle by timing `math.rcp` under `FloatMode.Fast` against a divide in a Burst job on an M-series Mac (no Apple hardware available).
- Knowledge target: new file knowledge/cpu-architecture/core-variation.md (Apple section); the numerics files proposed by NUMERICS-24 and NUMERICS-33 (add the Apple exception).
- Verify: hardware-limited; whether clang (IL2CPP) and Burst emit `madd` for `acc + a * b`, which runs at 1 cycle per step through the addend on both Apple cores.

### CPU-09: On Apple cores, keep latency-critical chains in one register file and out of memory; do not judge float loops from the Mono Apple-silicon Editor
- Class: architecture-specific (Apple M1/A14 cores; inferred, not measured in Unity)
- Rule: Moves between the float/vector and integer register files cost 7 to 13 cycles on Firestorm (`fmov`/`umov` up to 10, `scvtf` and `fcvtzs` with a general register up to 13; up to 7 to 10 on Icestorm): keep float-to-int index computations (`(int)(x * invCell)` used as an array index, `math.asint` feeding an address) off latency-critical chains, or compute such indices in vector form in Burst. Loads take 4 cycles (3 when the loaded value is the next load's base), and the store-to-load round trip is about 5 cycles with no zero-latency forwarding (Zen 3, Tiger Lake and Golden Cove have one), so a loop-carried value kept in memory costs about 5 cycles per iteration on top of its arithmetic: copy fields, array elements and `ref` targets into locals (LOOPS-01). Mono ARM64 keeps float and struct locals in memory, so a float accumulator in the Apple-silicon Editor or a Mono Mac player costs about 8 cycles per step instead of 3: Editor timings on an M-series Mac overstate float-loop cost against IL2CPP and Burst players.
- Do not apply when: x86 cores (CPU-01 and LOOPS-01 give those numbers); chains that are not latency-bound.
- Backends: Mono ARM64 (Editor on Apple silicon, Mono Mac players), IL2CPP and Burst on iOS and macOS arm64.
- Mechanism: separate integer and FP register files with slow crossings; inferred from a 6.36-cycle store, reload and add recurrence minus a 4-cycle load and 1-cycle add, about 1.4 cycles remain for forwarding; memory renaming on the P core lets reuse of one slot run without waiting for the earlier store.
- Evidence: Apple M1 E1, E0 Z790-F03 (Dougall Johnson's latency tables; Ertl's memory-dependency measurements: the recurrence at 6.36 cycles on Firestorm and 6.0 on Icestorm against 5.53 Skylake, 6.05 Haswell, 8.0 Zen 1/2, 1.0 Zen 3, about 0.65 Golden Cove; E0 for a commenter's claim of zero-cycle reloads of recent stack stores).
- Also relevant: A07-F12 (homed in LOOPS-08) for Mono keeping float locals in memory; G04-F03 (homed in LOOPS-01) for the x86 counterpart; G02-F04 (homed in NUMERICS-03) for conversion costs.
- Conflicts: the E0 claim of zero-cycle stack reloads (patent reading) against Ertl's register-based test, which does not exercise stack slots; affects only stack-slot recurrences; settle with a stack-slot store-reload recurrence on M1 (no Apple hardware available).
- Knowledge target: new file knowledge/cpu-architecture/core-variation.md (Apple section); knowledge/measurement/measurement-traps.md (missing: the Mono Editor on Apple silicon overstates float loops).
- Verify: hardware-limited.

### CPU-10: Keep the common path of hot loops fall-through, keep indirect call targets uniform per loop, and inline small hot calls
- Class: conditional (hot loops; branch facts from AMD Zen 1 to Zen 5 and Intel)
- Rule: Use with LOOPS-20 (make branches predictable first). Per-core facts that change code: a mispredict costs 11 to 18 cycles on Zen 1 to Zen 5 (common case about 16 on Zen 2, 13 on Zen 3, 15 on Zen 5). Intel cores take one taken branch per cycle only in very small single-branch loops, otherwise one per two cycles, so a loop whose frequent path is a taken branch costs at least 2 cycles per iteration whatever its µop count: lay out the frequent case as fall-through (Burst `Hint.Likely`/`Hint.Unlikely` only change layout, B06-F10; Mono and IL2CPP layout not checked). Virtual and interface calls in a loop over mixed types are multi-target indirect branches (Zen 5: 2 bubbles even when predicted, mispredicts when the type sequence is irregular): sort or bucket elements by type, or loop over one concrete type at a time. Calls and returns cost fetch bubbles even when predicted (Zen 5: 2 bubbles per return), so small hot callees with few callers should inline. For values computed from unpredictable data the AMD guides advise compare plus select, which LOOPS-20's test (about 25 to 75 percent taken) covers.
- Do not apply when: branches are already predictable and laid out fall-through; loop alignment (not significant on Zen 3, compiler territory: COMP-51).
- Backends: Burst, IL2CPP, Mono (hardware); AMD Zen 1 to Zen 5 and Intel for the taken-branch rule; no Arm or Apple mispredict figures in these sources.
- Mechanism: a mispredict flushes the work after the branch; predicted taken branches, calls and returns still cost fetch bubbles; never-taken branches do not enter Zen 3's global history.
- Evidence: AMD Zen E1 G11-F08 (55723, 56305, 56665 and 58455 section 2.8: mispredict penalties, BTB sizes and bubbles, return stacks, inlining and select advice).
- Also relevant: Z790-F10 (homed in CPU-11) for Intel's taken-branch rule; I01-F27 and B06-F10 (homed in LOOPS-20); G04-F01 (homed in LOOPS-24) for per-core predictor limits; C10-F04 (homed in COMP-24) for guarded devirtualization.
- Conflicts: G11-F08's "avoid branches when computing values" against LOOPS-20's "branch-free only for conditions between about 25 and 75 percent taken" (I01-F27): settled by LOOPS-20's condition (a predictable branch is nearly free; the guides address data-dependent choices).
- Knowledge target: knowledge/compiler-runtime/branch-optimization.md:9 (agrees: bucket by condition); branch-optimization.md L— (fixes.md: branch-optimization.md L— gap says misprediction cost per CPU is missing, audit claim unverified: G11-F08 gives the Zen figures); knowledge/algorithms/cache-friendly-layout.md:7 (agrees: concrete-type dispatch in long loops).
- Verify: Mono and IL2CPP block layout of an `if` whose frequent case is the taken branch; mispredict penalties on Arm and Apple cores (no source).
- Build pass (2026-12-12, Z821-F04, Z821-F06, E2, Unity mapping E0; folded 2026-12-17): per-call floor for "inline small hot calls": an empty predicted call and return costs 3.3 cycles on Haswell and 4.25 on Sandy Bridge, and Sandy Bridge to Haswell hold at most 14-15 calls in flight (Z821-F04). branch-optimization.md L— gap: Apple Firestorm and first-generation Qualcomm Oryon use TAGE predictors of about 44K and 40K entries with 100 taken branches of history against about 6K on Skylake, so rates measured on Apple or Snapdragon X machines understate an Intel desktop's; code placement alone moves branchy code 2-7% (Z821-F06; fixes.md: branch-optimization.md L—). Mispredict penalties on Arm and Apple cores stay unsourced.

### CPU-11: Count memory operations per cycle in write-heavy and copy-like loops: write bytes as words, align vector outputs for Zen 2 and Zen 3
- Class: architecture-specific; conditional (L1-resident loops bound by loads and stores)
- Rule: Loops with one store per element and little arithmetic (clears, copies, conversions) are capped by store throughput: one store per cycle on Haswell, Skylake, Zen 1 (128-bit) and Zen 2 (256-bit), one vector store per cycle on Zen 3, two on Ice Lake and Tiger Lake only for consecutive stores to the same cache line, two on Zen 4 and Zen 5; Sandy and Ivy Bridge allow only 2 memory accesses per cycle in total. Pack byte results into wider words (four `byte` into a `uint`) or let Burst vectorize the byte loop and check that it did; consolidated, aligned accesses also avoid L1 bank conflicts (banks by address bits 5:3 on Zen, 5:2 on Ivy Bridge and earlier). For Burst AVX2 stores on Zen 2 and Zen 3 a 32-byte store that crosses a 32-byte boundary pays a split, so storing into a managed array (16-byte aligned) splits every vector store there, against every second one on Intel (line crossings only): allocate outputs 32- or 64-byte aligned (Collections allocators, `UnsafeUtility.Malloc` with an alignment). On Zen 1 every 32-byte load counts as two accesses (three when not 16-byte aligned) and a store crossing any 16-byte boundary runs at about one per five cycles. Ice Lake's second store helps sequential output streams (SoA writes, fills), not scatters.
- Do not apply when: the loop is bound by arithmetic, a latency chain or bandwidth beyond L2; scaled-index addressing (one extra cycle of load latency on Zen 1 to Zen 3) is compiler territory.
- Backends: Burst, IL2CPP, Mono alike (hardware); x86-64 Intel Sandy Bridge to Ice Lake and Cannon Lake, AMD Zen 1 to Zen 5; Graviton 2 (2 accesses per cycle, `ldp`/`stp` counting once) is the only Arm row.
- Mechanism: a fixed number of load and store ports, address units and L1 banks per cycle; a split access uses two of them; the Zen 2 and Zen 3 store path is 32 bytes wide.
- Evidence: AMD Zen E1 G11-F15 (55723, 56305, 56665 and 58455 load-store sections; GDC 2023 Zen 4 slide); Intel, AMD, Graviton 2 E1, E2 Z790-F10 (Downs' speed-limit tables: accesses per cycle, split rules per generation, L2 and L3 lines per cycle, taken branches, buffer sizes; his own Skylake-X and Graviton 2 measurements E2).
- Also relevant: Z790-F09 (homed in MEAS-28) for the speed-limit method; G07-F04 and I01-F07 (homed in memory-layout) for split cost and the 16-byte alignment of managed arrays; B14-F04 (homed in ALLOC-20) for 64-byte aligned Collections allocations.
- Conflicts: Z790-F10 reports that Downs' page gives Zen 1 and Zen 2 three accesses per cycle in one table and two in another; G11-F15 (AMD guides) gives two loads and one store per cycle but no total. Unresolved; settle from a load-plus-store throughput test on Zen 1/Zen 2 or a third source.
- Knowledge target: new file knowledge/cpu-architecture/memory-throughput.md; knowledge/memory-layout/cost-model.md:13 (fixes.md: cost-model.md L13 missing condition is an unverified audit claim that latencies depend on architecture; G11-F18 and Z790-F03 back it).
- Verify: a Burst AVX2 store loop into a managed array against a 64-byte aligned `NativeArray` on Zen 2 or Zen 3 (no AMD hardware); the Haswell-E side (one store per cycle, line-crossing splits only) can be timed on the test machine.

### CPU-12: Size per-job working sets and tiles by the smallest L2 among target CPUs, and state CPU and data size with every layout benchmark
- Class: architecture-specific
- Rule: L2 per core is 256 KB on Skylake client cores (I16-F05's machine), 512 KB on Zen 1 to Zen 3 and 1 MB on Zen 4 and Zen 5 (L2 latency at least 12 cycles on Zen 3, 14 on Zen 5); L3 is shared only inside a CCX: 8 MB per 4 cores (Zen 1), 16 MB per 4 cores (Zen 2), 32 MB per 8 cores (Zen 3, Zen 4). Choose per-job working sets, batch sizes and tile sizes (LOOPS-30) for the smallest L2 among target CPUs, not the development machine; on Zen 2, jobs that write shared data from more than 4 workers pay cross-CCX traffic. L3 bandwidth per core differs by vendor (about 0.2-0.3 lines per cycle on Intel client cores, about 0.1 on Skylake-X, 0.5 on Zen 1 to Zen 3; Z790-F10), so a ranking of two data layouts measured on one vendor at L3-sized data may not hold on the other: state CPU and data size with every such result. Lines fetched with `prefetchnta` are marked for quick eviction from L2 and not put into L3 on Zen 3 and Zen 5; on Zen 4 T1 and T2 fill L2 (CPU-13).
- Do not apply when: the working set fits L1 or is streamed once (prefetch and bandwidth decide, CPU-13 and CPU-11).
- Backends: all backends for cache sizes; Burst for prefetch and streaming-store intrinsics (non-temporal stores: G07-F05, homed in simd).
- Mechanism: L3 is a victim cache shared inside a CCX; data written by a core in another CCX comes through the data fabric.
- Evidence: AMD Zen E1 G11-F18 (55723, 56305, 56665 and 58455 sections 2.6 and 2.13.1; GDC 2023 cache, prefetch and coherency slides).
- Also relevant: Z790-F10 (homed in CPU-11) for L2 and L3 lines per cycle; I16-F05 (homed in LOOPS-30) for L2-sized slices; I01-F17 (homed in CONC-25) for memory-bound scaling; I01-F09 (homed in memory-layout) for counting cache lines.
- Conflicts: none.
- Knowledge target: knowledge/memory-layout/cost-model.md:13 (missing condition, as CPU-11); knowledge/jobs-burst-dots/job-rules-and-scaling.md:21-23 (agrees: memory-bound jobs scale worse; extends with per-core L2 sizes and CCX boundaries); new file knowledge/cpu-architecture/memory-throughput.md.
- Verify: no Zen hardware; on Haswell-E (256 KB L2, 15 MB shared L3) a working-set sweep of one job is possible.

### CPU-13: Use `Common.Prefetch` only in Burst, only for misses whose address is known early, and keep it only if measured
- Class: conditional; benchmark-dependent
- Rule: Rely on the hardware prefetcher for forward and backward linear streams and small strides. Add software prefetch only for data that does not fit in cache and whose address is known several iterations ahead (index-driven lookups, linked structures that miss), place it far enough ahead (more than one iteration for small bodies), and keep it sparse: each prefetch takes a load port and a fill buffer, and under SMT many prefetches can evict the sibling thread's working set. Burst maps `Common.Prefetch(ptr, rw, locality)` on X64_SSE4 and AVX2 alike to `prefetcht0` (High), `prefetcht1` (Moderate), `prefetcht2` (Low) and `prefetchnta` (NoTemporalLocality); T1 and T2 behave the same on every Intel microarchitecture, and `ReadWrite.Write` never yields `prefetchw` (same instruction as a read). Use NTA for single-pass data and T0 for multi-pass data. What each hint fills differs per core: Skylake client T0 into L1 and L2, T1/T2 into L2 only, NTA into L1 but not L2; Xeon Scalable also fills L3; Zen 4 T1/T2 into L2 (CPU-12). `Common.Prefetch` does nothing outside Burst; Mono and IL2CPP have no prefetch.
- Do not apply when: the access is sequential or small-stride; the address is known only just before the load; Jaguar (prefetch instructions are very slow there, CPU-15).
- Backends: Burst on x64 (all targets; ARM `prfm` mapping in B06-F09, homed in burst-jobs); Mono and IL2CPP none.
- Mechanism: a prefetch is a load that does not retire into a register: it fetches one line, never faults (it is dropped instead), and does nothing if the line is already closer.
- Evidence: Intel E1, Agner E2, Burst E4 G07-F12 (optimization manual 9.1, 9.3.2, 9.3.3, 9.5; Agner's assembly manual 11.8; probe `Prefetches` on X64_SSE4 and AVX2).
- Also relevant: G11-F18 (homed in CPU-12) for Zen hint behaviour; I01-F12 (homed in memory-layout) for the hardware prefetcher; B06-F09 (homed in burst-jobs) for `Write` with `None` giving `prefetchnta` and the ARM mapping; I16-F05 (homed in LOOPS-30) for a measured prefetch gain after cache blocking.
- Conflicts: none (B06-F09's `Write`/`None` to `prefetchnta` and G07-F12's `Write` with High/Low to `prefetcht0`/`t2` describe different locality arguments).
- Knowledge target: knowledge/algorithms/cache-friendly-layout.md:8 (hands prefetching off; fixes.md: cache-friendly-layout.md L— gap says no topic covers prefetching and the Burst intrinsic is unverified: G07-F12 settles the intrinsic, E4); knowledge/memory-layout/cost-model.md:13 (agrees: sequential access is prefetcher-friendly); new file knowledge/cpu-architecture/memory-throughput.md.
- Verify: a prefetch-distance sweep in a Burst index-lookup job on Haswell-E (possible on the test machine).

### CPU-14: On Skylake through Comet Lake Intel CPUs, treat a few-percent shift of a tight loop after an unrelated edit as code placement (JCC erratum); confirm on an unaffected CPU
- Class: benchmark-dependent; architecture-specific (Intel 6th to 10th generation Core, Skylake-SP and Cascade Lake with the erratum microcode)
- Rule: Builds on COMP-51 and LOOPS-29. With the JCC erratum microcode (the default in current BIOS and OS updates), jumps that cross or end on a 32-byte boundary are kept out of the µop cache, and no Unity backend avoids them: Burst passes none of LLVM's branch-alignment options (7.7% of conditional jumps on such boundaries on X64_SSE4, 6.7% on AVX2 in a probe), IL2CPP's MSVC builds omit `/QIntel-jcc-erratum` (9.8% Release, 10.1% Master of the jumps in a 6.6 `GameAssembly.dll`), and Unity's Mono JIT has no mitigation. So on those CPUs a tight Burst, IL2CPP or Mono loop can move by a few percent (Microsoft: up to about 10% on outlier microbenchmarks; SpiderMonkey: up to about 11%) after an unrelated edit. Confirm such a change on an unaffected CPU (Haswell-generation or earlier Intel, Ice Lake or later, any AMD Zen) or across small layout perturbations before acting; never pad code by hand.
- Do not apply when: the difference is larger than layout noise and reproduces across builds; unaffected CPUs (Mark's i7-5930K, Haswell-E, is outside Intel's affected list).
- Backends: Burst 2.0 Windows X64_SSE4 and AVX2, IL2CPP Windows x64 (MSVC 14.52, Release and Master), Mono x64 JIT; Intel only.
- Mechanism: a jump the µop cache refuses runs from the legacy decoders; whether a hot loop's jumps land on a boundary depends on code layout, which any edit moves; padding costs code size everywhere, which is why SpiderMonkey and RyuJIT did not ship it.
- Evidence: Burst and IL2CPP E4, Intel and Microsoft E1 Z162-F06 (objdump boundary counts on two Burst targets, string scans of bcl and the IL2CPP Bee toolchains, `GameAssembly.dll` disassembly; Intel article 000055650; MSVC team blog); Mono source E1, SpiderMonkey and RyuJIT E2 Z680-F04 (Unity mono 2afa1186 has no erratum handling; Mozilla bug 1596565 measurements; the unshipped RyuJIT design).
- Also relevant: Z118-F06 (homed in COMP-51) for loop-head alignment per compiler; E04-F07 and Z341-F05 (homed in LOOPS-29).
- Conflicts: none.
- Knowledge target: knowledge/measurement/measurement-traps.md (fixes.md: measurement-traps.md L— gap already lists a code-placement row with Z162-F06; add the affected CPU list and "confirm on an unaffected CPU").
- Verify: none on the test machine (unaffected); Mono's boundary rate was not counted.

### CPU-15: For Jaguar consoles (PlayStation 4, Xbox One), avoid 256-bit code, 16-byte splits, division, subnormals, 64-bit multiplies, prefetch and masked loads in hot code
- Class: platform-specific (Jaguar; Unity 6.6 support for these consoles not checked)
- Rule: Only for projects that still target 8-core Jaguar consoles: 256-bit AVX gives no throughput over SSE (128-bit units; no AVX2, FMA or BMI2), so do not write 256-bit paths for it; keep vector data 16-byte aligned (an access crossing a 16-byte boundary costs about 3 cycles, and store forwarding fails across it) and prefer SoA over 12-byte `float3` strides; hoist divisions and square roots (not pipelined) and snap decaying values to zero (subnormals cost 40 cycles in additions and 170 to 210 in multiplications; NUMERICS-32); prefer 32-bit hashes and indices (64-bit multiply has 6 cycles latency at one per 4 clocks); avoid software prefetch (very slow) and masked AVX loads (over 300 cycles with an all-zero mask); never feed a `double` result straight into `float` math (40 cycles); keep hot loop bodies small (2-wide decode from about 16 bytes per clock, no µop cache).
- Do not apply when: any other x86 core (CPU-03 to CPU-06 give those costs).
- Backends: IL2CPP and Burst on Jaguar consoles; which Burst target the console toolchains use was not checked.
- Mechanism: a low-power 2-wide out-of-order core with half-width vector units, unpipelined dividers and a 2-way L1 code cache.
- Evidence: Jaguar E1 G04-F12 (Agner's microarchitecture manual chapter 26; G05 Jaguar sheet; the console mapping is general knowledge, not from the sources).
- Also relevant: G04-F04 and G11-F13 (homed in NUMERICS-32) for subnormals; G04-F09 (homed in NUMERICS-24) for division; G02-F06 (homed in NUMERICS-18) for mixing float and double.
- Conflicts: none.
- Knowledge target: knowledge/platforms/console.md (missing: no CPU section for Jaguar consoles; its "GPU and CPU rendering" section has no core facts); new file knowledge/cpu-architecture/core-variation.md (Jaguar section).
- Verify: whether Unity 6.6 still supports PlayStation 4 and Xbox One, and which Burst target their toolchains use (G04-F12: not checked).

## Conflicts

- I11-F13 versus G04-F02: whether the element-fill-then-vector-load stall survives Burst; settled by G04-F02's probe (E4): removed for a visible local buffer, kept across non-inlined struct returns and for data written by other code (CPU-01).
- G11-F14 versus G04-F06: SSE/AVX transition cost on Zen 2 and Zen 3, about 100 cycles (AMD guides) against about 130 (Agner); same advice, quote as a range (CPU-02).
- B15-F05 versus Z059-F06 (both homed in burst-jobs): whether the default x64 Burst target set includes AVX2, which decides whether CPU-03 to CPU-06 apply to default builds; open, already in numerics.md Conflicts; settle with a player build's Burst target list.
- I15-F06 (E0) versus G11-F01 and G04-F10: `pdep` on Zen 1, Zen+ and Zen 2 is microcode at about 18-19 cycles; settled by the E1/E2 tables (CPU-04).
- NUMERICS-33 versus Z790-F02: estimate-plus-Newton reciprocals do not pay on Apple Firestorm (inferred); open, settle by timing on an M-series Mac, which is not available (CPU-08).
- Z790-F03's E0 zero-cycle stack reload claim versus Ertl's register-based measurement; open, settle with a stack-slot recurrence on M1 (CPU-09).
- G11-F08 versus I01-F27 (homed in LOOPS-20): select versus branch for computed values; settled by LOOPS-20's predictability condition (CPU-10).
- Z790-F10 internal: Zen 1 and Zen 2 total memory accesses per cycle, 3 or 2 in two tables of the same page; open, settle by a load-plus-store throughput test or a third source (CPU-11).

## Dropped

- none

## Re-home

- Z031-F07 | compiler | evidence for COMP-52 (IL2CPP links the CRT `memmove` statically; no left-shift penalty on Haswell-E for IL2CPP or Mono), which already cites it as its Haswell-E timing; its rule (fix overlapping-copy hot spots by algorithm, measure on the affected CPU) is COMP-52's, and a CPU candidate would duplicate it.

## New errors

- knowledge/algorithms/cache-friendly-layout.md L— gap in fixes.md says "a Burst prefetch intrinsic is unverified": G07-F12 (E4) and I16-F05 (E4) show `Common.Prefetch` exists in Burst 2.0 and compiles to `prefetcht0/t1/t2/nta` on x64 and `prfm` on ARM64; the fix entry should drop "unverified" for that part.

## Coverage

Findings tagged cpu-architecture but homed in another topic (research/merged/homes.md; appended by merge-coverage.cjs):

- algorithms-collections: B13-F05, E03-F18, I01-F19, I01-F22, I02-F21, J15-F01, M02-F03, Z092-F07, Z118-F07, Z326-F01, Z326-F02, Z555-F03
- burst-jobs: B01-F11, B01-F12, B06-F09, B06-F15, B15-F05, Z059-F06, Z059-F07
- compiler: A05-F07, A06-F13, A18-F03, C10-F04, E05-F09, E07-F05, F05-F10, G02-F01, G02-F08, H01-F11, H01-F12, H01-F13, H01-F15, I02-F31, Z011-F04, Z118-F06, Z162-F04, Z163-F06, Z386-F06
- concurrency: A19-F02, B03-F23, B13-F22, C06-F21, C10-F02, D14-F01, D14-F07, D14-F08, E03-F20, E04-F12, G07-F07, G07-F08, G07-F09, G11-F16, G11-F17, G14-F04, G14-F07, I01-F17, I16-F08, J06-F07, Z011-F05, Z011-F12, Z055-F01, Z055-F04, Z055-F05, Z055-F06, Z162-F05, Z162-F08, Z163-F02, Z163-F05, Z163-F07, Z163-F08, Z341-F06, Z386-F05, Z555-F07, Z680-F06, Z790-F04, Z791-F01, Z791-F02
- dod: A09-F14, B13-F03, B13-F25, I02-F01, I02-F02, I02-F23
- interop-unsafe: A19-F07
- loops: A07-F12, B06-F10, B06-F16, D06-F09, E01-F04, E04-F07, E06-F04, E07-F03, E08-F06, G04-F01, G04-F03, G04-F05, G04-F08, G07-F11, G11-F02, G11-F07, G14-F06, H02-F02, H02-F11, I01-F02, I01-F08, I01-F18, I01-F24, I01-F27, I01-F30, I01-F31, I02-F20, I11-F02, I16-F01, I16-F03, I16-F04, I16-F05, I17-F14, K03-F01, K07-F04, Z326-F08, Z341-F05, Z483-F10
- measurement: C09-F14, H05-F01, H05-F03, H05-F04, H05-F05, M01-F11, O05-F06, O13-F05, O13-F06, O13-F08, O13-F09, Z162-F09, Z163-F03, Z177-F05, Z177-F13, Z341-F09, Z386-F03, Z790-F09
- memory-layout: B13-F08, C12-F19, D14-F18, F03-F05, G04-F07, G07-F04, I01-F07, I01-F09, I01-F10, I01-F11, I01-F12, I01-F13, I01-F14, I01-F16, I02-F14, I02-F19, J15-F07, K03-F03, M01-F05, Z326-F09
- numerics: A07-F18, A16-F18, A16-F19, B06-F14, B15-F12, E01-F05, E04-F09, E07-F07, E07-F21, F02-F09, G02-F04, G02-F05, G02-F07, G04-F04, G04-F09, G11-F10, G11-F11, G11-F13, H03-F16, I01-F26, I01-F35, I06-F01, I06-F03, I17-F04, I17-F08, M02-F04, Z118-F08, Z162-F01, Z162-F02, Z163-F04, Z386-F01, Z386-F02
- simd: B06-F02, B06-F04, B06-F06, C07-F02, C07-F14, D06-F11, E06-F02, E07-F06, E07-F09, E08-F08, E09-F07, F05-F07, G07-F05, G11-F06, G14-F02, G14-F09, I01-F06, I01-F25, I06-F10, I08-F03, I08-F05, I08-F07, I11-F03, I11-F04, I11-F05, I11-F06, I11-F08, I11-F11, I11-F12, I17-F13, M06-F02, Z069-F01, Z162-F07, Z680-F02, Z792-F01
- strings-serialization: J05-F10
- unity-compat: A02-F12
