# Merged findings: concurrency

Status: done (ID check passed: 171 of 171 homed IDs placed exactly once, 0 missing, 0 duplicates, 0 IDs from other topics homed here; every "(homed in X)" citation matches homes.md or the pilot files)
Inputs: findings frozen at commit 76e4fcb; homes from research/merged/homes.md (concurrency, 171 IDs, all read in full); tagged list (117 IDs) cited only; research/fixes.md cited per knowledge target; knowledge/ at origin/main 3a16532.
Reading notes: each input finding ID has exactly one home, either in one candidate's Evidence line, in Dropped or in Re-home. Rule, Conflicts, Verify and Also relevant lines may mention IDs homed elsewhere. Knowledge line numbers refer to origin/main. ARM64 ordering and alignment claims could not be rerun (no ARM hardware, Mark's decision); they keep the evidence levels of their findings, and the Verify lines say so. Timings name the machine they came from (i7-5930K Haswell-E, Windows 10, unless stated otherwise).

## Candidates

### CONC-01: Publish shared data with Volatile.Write, Interlocked or lock, and read it once with Volatile.Read; never publish through a plain field
- Class: hard (correctness)
- Rule: When one thread hands an object, a table or "data then ready flag" to another thread without a lock, write the reference or flag with `Volatile.Write` (or `Interlocked.CompareExchange`/`Exchange`, or under a `lock` both sides take) and read it with `Volatile.Read` into a local, then work on the local. This covers lazy initialization (`_x ??= new X()` read by other threads), the double-checked lock with a plain field, config or lookup tables swapped through a static, and "immutable object with readonly fields" passed through a plain field. Do not hand-roll lock-free reader/writer structures; use `lock`, `Interlocked`, `Volatile` or job-system ownership.
- Do not apply when: the data crosses threads only through the job system (scheduling, `JobHandle` dependencies and `Complete` order it); the data is written before the reading threads or jobs start and never changed afterwards; both sides access it under the same lock.
- Backends: Mono x64 and ARM64, IL2CPP (MSVC x64, clang ARM64), Burst; CoreCLR as other-runtime evidence.
- Mechanism: ECMA-335 orders only volatile, lock and `Interlocked` operations and lets plain reads and writes be reordered, cached or merged. The CoreCLR memory model adds "a reference store is a release for the object's contents" and "no introduced reads", which .NET 9 relies on to drop `volatile` from lazy initialization. Unity's Mono happens to match that (it emits a release barrier before every reference store: nothing on x64, `dmb ish` on ARM64). IL2CPP emits plain C++ stores and loads: the C++ compiler may reorder the constructor's field stores with the reference store and serve repeated reads of a field from one load, and an ARM64 core may reorder them as well. Code that works in the Editor can therefore fail in an IL2CPP ARM64 player.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Mono x64, ARM64 | E1, E4 | A19-F01 | ECMA-335 ordering rules; Mono's release barrier before every reference store; IL2CPP gives plain reference stores no ordering |
| IL2CPP clang ARM64 `-Os`, MSVC x64 `/Ox` | E4, E1, E0 | Z055-F03 | `s_box = new Box(v)` is two plain stores with no barrier; a field read twice is loaded once; `Volatile.Write` puts a barrier call between the stores |
| All Unity backends against the .NET model | E1, E4 | Z055-F01 | Mono matches or exceeds the .NET memory model; IL2CPP is weaker for plain accesses and publication, stronger (full fences) for volatile |
| All, mapped per ISA | E2, E1, E4 | Z791-F01 | data-then-flag through plain fields breaks on Mono ARM64 and IL2CPP ARM64; x64 hides it except for compiler reordering |
| CoreCLR (.NET 9) | E2, E1, E4 | E07-F18 | the fence-free lazy-init pattern relies on CoreCLR's object-assignment rule, which IL2CPP 6.6 does not give |
| All | E4, E1 | C02-F18 | `??=` is not atomic, `Nullable<T>` tears, shared arrays need synchronization; lazy publication with `Interlocked.CompareExchange(ref f, candidate, null)` |
| All (CLR guidance) | E2, E4 | C06-F21 | lock-free-read structures in the CLR caused races that x86 hid; locks cost no serious performance there |

- Also relevant: CONC-02 (polling), CONC-03 (store-then-load), CONC-04 (what the fences cost).
- Conflicts: none among the homed findings; E07-F18 is CoreCLR-only and is evidence that the .NET 9 simplification must not be copied to Unity code.
- Knowledge target: knowledge/span-simd-concurrency/concurrency-async.md:12 (extends; fixes.md: concurrency-async.md L12 already adds the publication rule with Z055-F01, Z055-F03, Z791-F01); new file knowledge/span-simd-concurrency/memory-model.md.
- Verify: the IL2CPP ARM64 failure is inferred from generated code (E4) and the Arm memory model (E1), never observed; Z791-F02 (CONC-03) designs an ARM64 litmus probe, which needs an ARM64 device that Mark does not have. Keep the levels until someone runs it.
- Verify result (2026-12-17, class D): hardware-limited (ARM64 device and IL2CPP ARM64 player; Mark has no ARM hardware); the rule states the limit and keeps E4/E1 (CONC-01 text, Z791-F02 probe design, E4).

### CONC-02: Never wait on a plain field in a loop; read it with Volatile.Read, and prefer not to spin at all
- Class: hard (correctness)
- Rule: A loop that waits for another thread's flag must read it with `Volatile.Read` (or from a `volatile` field) on every iteration. Better: do not spin; use `ManualResetEventSlim`, `JobHandle.Complete`, or check the flag once per frame.
- Do not apply when: the loop body takes a lock, makes an `Interlocked` call or reads the field through a call the compiler cannot see through (it reloads then, but by optimizer accident, so still prefer `Volatile.Read`).
- Backends: IL2CPP clang (Android ARM64) and MSVC (Windows x64), Mono, Burst.
- Mechanism: the memory model lets adjacent non-volatile reads of one location be merged, so the compiler may read the flag once before the loop. Clang then deletes the loop as if the flag were already set (silent: the code continues with unready data); MSVC turns it into an endless jump; Burst's LLVM deletes side-effect-free loops; Mono's JIT happens to reload.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| IL2CPP clang 18 ARM64, MSVC 14.52 x64 | E4 | Z055-F02 | clang compiles `while (!Stop) n++;` to `mov w0, wzr; ret`; MSVC reads the field once, then the loop jumps to itself forever |
| Spec, all backends | E1, E4, E0 | C10-F01 | the .NET memory model allows merging the reads; its own wait-loop example needs a volatile read |
| Burst 2.0.0 | E4 | H03-F10 (homed in loops) | LLVM deletes the plain-read wait loop |

- Conflicts: C10-F01's cost line ("a full barrier on Mono ARM64") vs Z055-F08 (CONC-04): settled, Mono ARM64 lowers `Volatile.Read` to a lone `ldar`; the volatile-field path is the `dmb ish` one.
- Knowledge target: knowledge/span-simd-concurrency/concurrency-async.md:9-10 (missing: the plain-read polling trap; same target as LOOPS-28, which covers Burst only; this candidate answers LOOPS-28's Verify line for Mono and IL2CPP, so merge both into one knowledge line).
- Verify: Mono's "works by accident" comes from the Editor run in Z055-F02; a Mono player loop was not disassembled.
- Verify result (2026-12-17, class C, deferred): no rule change (a Mono player loop that reloads or hangs leaves the rule unchanged; it already requires `Volatile.Read` and calls Mono's reload an accident; Z055-F02, C10-F01, E4).

### CONC-03: Put Thread.MemoryBarrier or an Interlocked store between a store and a later load that must not pass it; on Burst ARMV8A, Interlocked does not order plain accesses
- Class: hard (correctness)
- Rule: A store-then-load handshake on two different variables ("set my flag, then read yours", Dekker-style) needs `Thread.MemoryBarrier()` between the store and the load, or an `Interlocked` operation for the store, on every backend; `volatile` fields and `Volatile.Read`/`Write` alone do not forbid that reorder. In Burst jobs on ARM64 make every shared access in a lock-free protocol an atomic or `Volatile` access, and put `Thread.MemoryBarrier()` where plain data must stay on one side of an `Interlocked` call.
- Do not apply when: the two threads use a lock, a job dependency or a single `Interlocked` variable for the handshake; the code only publishes (CONC-01) and never needs store-then-load ordering.
- Backends: Mono x64, IL2CPP (clang ARM64, MSVC x64), Burst (X64, ARMV8A_AARCH64, ARMV8A_AARCH64_HALFFP, ARMV9A); hardware rules for x86-64 and ARMv8.
- Mechanism: x86 is TSO: the only reorder it allows is a store followed by a load of a different address, so acquire and release cost nothing and only a full fence costs an instruction. IL2CPP places its full fence before a volatile store and after a volatile load, so nothing sits between a volatile store and a following volatile load. Mono x64 emits nothing for acquire and release. On Burst ARMV8A_AARCH64 an `Interlocked` call is an `ldaxr`/`stlxr` loop with no `dmb`: two half barriers, not a full one, so plain accesses around it can pass each other. Burst ARMV9A lowers `Volatile.Read` to `ldapr`, which an earlier `stlr` does not order.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Mono x64, Mono ARM64, IL2CPP | E1, E4 | A19-F03 | per-backend lowering of the `volatile.` prefix; IL2CPP drops it on `cpblk`; store-then-load needs `MemoryBarrier` or `Interlocked` |
| IL2CPP clang ARM64, MSVC x64 | E4, E1 | Z055-F05 | `Volatile.Write(a); Volatile.Read(b)` is fence, store, load, fence: no fence between store and load |
| x86-64 hardware, Burst X64 | E1, E4 | G07-F07 | SDM TSO rules; Burst emits plain moves for `Volatile.*` and `lock or [rsp], 0` for `MemoryBarrier` |
| Burst ARMV8A, HALFFP, ARMV9A | E1, E4 | Z163-F07 | Arm's herdtools model; ARMV8A `Interlocked` loops have no `dmb`; ARMV9A uses `ldapr` |
| Burst ARM64 (Arm ARM text) | E1, E4 | Z386-F05 | the Arm Architecture Reference Manual confirms the row above |
| IL2CPP ARM64 (probe design only) | E2, E0 | Z791-F02 | a message-passing and store-buffering litmus probe, not run |

- Conflicts: A19-F03 (IL2CPP's fence "happens to forbid" the store-load reorder) vs Z055-F05: settled by generated code, the fences are not between the store and the load. Z055-F05 ("Burst ARM64 orders `Volatile.Write` then `Volatile.Read`") vs Z163-F07: settled, true for ARMV8A and HALFFP only, not ARMV9A. B03-F23 and Z055-F04 ("LL/SC loops with `dmb`" on ARMV8A) vs Z163-F07: settled by Burst 2.0.0 asm and the Arm ARM (Z386-F05), the loops have no `dmb`; whether that is a Burst deviation to report or behaviour to document is Mark's open decision (HANDOFF Open decisions).
- Knowledge target: missing: store-then-load ordering and Burst ARM64 `Interlocked` semantics are not in knowledge; new file knowledge/span-simd-concurrency/memory-model.md (with CONC-01).
- Verify: every ARM64 claim here comes from generated code and Arm's documents, never from a run; Z791-F02's probe (MP and SB tests, plain vs `Volatile` vs fenced, counts per million) needs an ARM64 device and an IL2CPP ARM64 player. Mark has no ARM hardware: keep E4/E1 and do not state an observed failure rate.
- Verify result (2026-12-17, class D): hardware-limited (ARM64 device; Z791-F02's MP and SB litmus needs an IL2CPP ARM64 player); the rule states the limit and no observed failure rate (Z791-F02, E4/E1).

### CONC-04: Keep volatile and Interlocked accesses out of per-element and polling loops on IL2CPP and ARM64; read once per batch, publish once per batch
- Class: default (performance)
- Rule: On IL2CPP (every ISA) and on ARM64, read a shared volatile value once per batch, frame or job into a local and work on the snapshot; publish once per batch; accumulate counts locally and add them with one `Interlocked` call at the end. Do not mark a field `volatile` when a lock, `Interlocked` or one-time initialization already orders it. Profile IL2CPP concurrency code in the configuration you ship (Release and Master differ).
  - Settled (2026-12-18, V08-F10, IL2CPP Master timing): one thread on one `long` static, 10 million operations, ns per operation Mono / IL2CPP Master (Windows x64 players, i7-5930K): a `Volatile.Read` loop 0.279 / 5.42, `x = Volatile.Read(ref x) + 1` 1.93 / 5.38, `Volatile.Write(ref x, x + 1)` 1.83 / 5.45, `Interlocked.Increment` 5.35 / 5.52 (E5); so in Master, where the fence is inlined, each volatile access costs about one `Interlocked.Increment`, 19x a Mono `Volatile.Read`. Fenced volatile accesses also false-share on IL2CPP like atomics (LAYOUT-20).
- Do not apply when: the access runs a few times per frame; the code runs only on Mono x64 (where `Volatile.*` and volatile fields cost a plain access); correctness needs per-item visibility (then pay the fence and say why).
- Backends: IL2CPP MSVC x64 (measured), IL2CPP clang ARM64 (code only), Mono x64 (measured), Mono ARM64, Burst.
- Mechanism: IL2CPP lowers every volatile access, including `Volatile.Read`/`Write`, to a plain access plus a sequentially consistent full fence, where the CLI needs only acquire or release. On MSVC x64 the fence is `lock or dword ptr [rsp], 0`, called out of line in Release (1,306 call sites in a small program, many in class-library code) and inlined in Master; on ARM64 it is `dmb ish`, and IL2CPP Android routes each `Interlocked` read-modify-write through an outline-atomics helper plus a `dmb ish`. Mono x64 emits nothing for acquire and release; Mono ARM64 uses `ldar`/`stlr` for `Volatile.Read`/`Write` but `dmb ish` for volatile fields and before every reference store.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| IL2CPP MSVC x64, Mono x64 (i7-5930K) | E5, E4 | J15-F06 | ns per op, Mono / IL2CPP: `Volatile.Read` 0.61 / 17.6, `Volatile.Write` 0.61 / 21.0, `Interlocked.Increment` 6.6 / 8.9, `CompareExchange` 7.6 / 27.9, `MemoryBarrier` 13.2 / 37.1; the 17-21x ratio held over four runs |
| IL2CPP MSVC x64 | E4 | Z011-F12 | Release calls the fence out of line at every volatile access, Master inlines it; both use a locked instruction |
| IL2CPP MSVC x64, x86, ARM64 | E1, E4, E2 | Z011-F05 | Baselib seq_cst fence per compiler: `lock or` on x64, `dmb ish` on ARM64; acquire/release fences emit no instruction |
| IL2CPP (all ISAs) | E4, E1 | F07-F01 | `Volatile.*` and `CompareExchange`/`Exchange` inline; `Increment`, `Add`, `Read`, `Thread.Volatile*` stay runtime calls |
| IL2CPP (all ISAs) | E4, E1 | A08-F14 | a volatile read is a load plus `il2cpp_codegen_memory_barrier`; Interlocked icalls with an extra fence on ARM64 for `Add` |
| IL2CPP Android ARM64, iOS | E4, E1 | Z341-F06 | outline atomics on by default for Android (six helper instructions plus a call frame); iOS inlines Armv8.0 exclusives |
| ARM64, all backends | E2, E4, E1 | Z055-F04 | per-backend barrier cost on ARM64; Unity's `ConcurrentDictionary.Count` loop still reads two volatile fields per stripe |
| Mono ARM64 | E1 | Z055-F08 | `Volatile.Read/Write` are `ldar`/`stlr` intrinsics, not the `dmb ish` path |
| Mono x64, ARM64 | E1 | A19-F02 | the barrier before every reference store is free on x64 and `dmb ish` on ARM64 |
| Burst X64, ARMV8A, HALFFP, ARMV9A | E1, E4 | B03-F23 | `Interlocked`, `Volatile` and `MemoryBarrier` lowering per target; LSE atomics on HALFFP and ARMV9A |
| Apple Firestorm, Icestorm | E1 | Z790-F04 | uncontended lower bounds: `dmb` about 3 (P) or 4 (E) cycles, `casal` 7 against `cas` 3 |
| IL2CPP 2017.4 (historical) | E3, E4 | K08-F21 | the same shapes (monitor calls, full barriers, out-of-line thread statics) in 2017.4 |
| IL2CPP, all | E1, E4 | N01-F19 | the inspection's double-check-locking fix (`volatile`) costs a fence per read on IL2CPP |
| CoreCLR (.NET 5) | E2 | E03-F20 | .NET 5 hoisted or removed volatile accesses in library code; in Unity that is manual work |
| CoreCLR (.NET 11) | E4, E2, E1 | E09-F08 | .NET 11 removes redundant `volatile` annotations and full fences |

- Also relevant: H01-F12 (homed in compiler) for the Android ARM64 atomic helper chain; J15-F07 (homed in memory-layout) for false sharing multiplying `Interlocked` and IL2CPP `Volatile.Write` costs.
- Conflicts: A08-F14 "on x86 it is usually cheaper" vs Z011-F12 and J15-F06: settled, on x64 the fence is a locked instruction, measured at 17-21x a plain read. C10-F01 cost line vs Z055-F08: settled from Mono source.
- Knowledge target: knowledge/span-simd-concurrency/concurrency-async.md:5 (extends: the line has the contention cost, not the per-backend fence cost); fixes.md gap "Volatile and Interlocked cost per backend" (fixes.md L2031-2033) already lists F07-F01, Z011-F05, Z011-F12, Z163-F07, Z055-F06, Z163-F08, Z386-F05; add J15-F06 (E5) to it.
- Verify: ARM64 costs are instruction counts and Apple's uncontended cycle tables, not Unity timings (no ARM hardware). The x64 numbers come from one machine (i7-5930K); newer x86 cores were not measured. On IL2CPP x64 a single-thread `CompareExchange` (27.9 ns) cost three times `Increment` (8.9 ns) in J15-F06; how they compare under contention and on ARM64 is not measured.
- Verify result (2026-12-17, class A (x64 contended part), D (ARM64 and newer x86 part) and C deferred (CompareExchange against Increment under contention)): contended `Interlocked.Increment` on a shared line was timed in 6.6 release players, 4-5x two cores and 13-17x six cores against uncontended 5.5-9.5 ns, i7-5930K (Z083-F09, E5); ARM64 costs stay instruction counts and Apple uncontended tables, newer x86 untimed (hardware-limited, the rule states the limit); a contended CompareExchange probe changes no rule text (the rule already keeps both out of per-element loops) (Z083-F09, Z790-F04, E5/E1).

### CONC-05: Keep atomic targets naturally aligned and never share wider-than-word values without a lock
- Class: hard (correctness)
- Rule: Use `Interlocked` and `Volatile` only on naturally aligned fields or elements (the default for fields and arrays); never on an address computed into a byte buffer, a `[StructLayout(Pack = 1)]` struct or an odd `FieldOffset`. On 32-bit players read and write shared `long`, `ulong` and `double` values only through `Interlocked` or `Volatile`. Never share structs (`Nullable<T>`, `decimal`, `float4`, `quaternion`, `v128`) between threads through plain fields; use a lock, a versioned copy or a reference swap (CONC-01).
- Do not apply when: the value is written before the readers start and never changed; only one thread touches it.
- Backends: Mono and IL2CPP (32-bit and 64-bit players), Burst; x86-64 (Intel, AMD Zen), ARM64 (with and without FEAT_LSE2), Linux kernel policy.
- Mechanism: aligned accesses up to pointer size are atomic; 8-byte values tear on 32-bit targets. On x86, 16-byte accesses are atomic only through aligned `movaps`-class instructions, which Burst never emits for data (`movups`). A locked operation that spans two cache lines becomes a bus lock that stalls every core, raises #AC where split-lock disable is on, or (Linux default `warn` on Intel CPUs with split-lock detection) sleeps the thread 10 ms. On ARM64 a misaligned exclusive, LSE or acquire/release access faults without FEAT_LSE2, and with LSE2 faults only when it crosses a 16-byte block.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| 32-bit Mono and IL2CPP players | E1, E4, E0 | C10-F02 | 64-bit tearing; atomic 64-bit forms are runtime calls there; IL2CPP `Interlocked.Read` is a read-modify-write |
| x86-64, Burst X64 | E1, E4 | G07-F08 | only aligned `movaps`-class 16-byte accesses are atomic; Burst emits `movups` |
| x86-64 | E1 | G07-F09 | split-lock `Interlocked` becomes a bus lock or an #AC fault |
| Linux on Intel | E1 | Z162-F08 | `split_lock_detect=warn` (default) sleeps each split-lock thread 10 ms; Proton and Wine run as Linux processes |
| AMD Zen 1 to Zen 5 | E1 | G11-F17 | locked instructions must not cross 16-byte (Zen 1-3) or 64-byte (Zen 5) boundaries; PAUSE about 64 cycles on Zen 3 and 5 |
| ARM64 Mono, IL2CPP; CoreCLR | E2, E1, E4, E0 | Z055-F06 | misaligned `Volatile.Read` faults on ARM64 (dotnet/runtime #91662); x64 stays atomic inside one line |
| ARM64 (QEMU model of the Arm ARM) | E1 | Z163-F08 | with FEAT_LSE2 misaligned atomics inside one 16-byte block work |

- Also relevant: A19-F09 (homed in memory-layout) for explicit layouts with odd offsets; Z386-F05 (CONC-03) for the Arm ARM text on alignment.
- Conflicts: Z055-F06 ("a misaligned `Interlocked` faults on every ARM64 CPU" for Mono) vs Z163-F08 and Z386-F05: settled by the Arm ARM text, it works inside one 16-byte block on LSE2 cores and faults otherwise. C10-F02 (64-bit atomic forms are runtime calls on 32-bit targets) vs F07-F01 (IL2CPP inlines `Volatile.Read(long)` as a plain load plus fence): open for 32-bit IL2CPP targets, where a plain 64-bit load may not be atomic.
- Knowledge target: missing: alignment and tearing rules for shared data; new file knowledge/span-simd-concurrency/memory-model.md (with CONC-01, CONC-03).
- Verify: no ARM64 or 32-bit run (no hardware); check the IL2CPP ARMv7 lowering of `Volatile.Read(ref long)` in generated C++ and its compiled form.
- Verify result (2026-12-17, class B (IL2CPP lowering) and D (compiled ARMv7 form, 32-bit run)): libil2cpp `codegen/il2cpp-codegen.h:1867-1872` lowers `Volatile.Read` of any type, `long` included, to `T result = *location;` plus `il2cpp_codegen_memory_barrier()`, a plain 64-bit load with no `Read64`; only `Interlocked.Read` goes through `os/Atomic.h:77-83` (`Baselib_atomic_fetch_add_64_seq_cst(addr, 0)`); so the C10-F02 against F07-F01 conflict is settled by source: on 32-bit IL2CPP `Volatile.Read(ref long)` is not atomic by construction, `Interlocked.Read` is; candidate text wrong: the Rule says 32-bit `long` may be shared "through `Interlocked` or `Volatile`", which fails for `Volatile.Read(ref long)` on IL2CPP 32-bit; the ARMv7 machine code was not compiled or run (no hardware) (F07-F01, C10-F02, libil2cpp 6000.6.11f1, E1/E4).

### CONC-06: Use one Interlocked operation instead of a lock for single-word state, within Unity's narrower Interlocked surface
- Class: default (performance)
- Rule: For state that fits one word and changes in one atomic step (a counter, a flag, a reference set once), use `Interlocked.Increment`/`Add`/`Exchange`/`CompareExchange` instead of a `lock`. Unity 6.6 has these for `int` and `long` (`Add`, `Increment`, `Decrement`), `int`, `long`, `float`, `double`, `IntPtr`, `object` and `T : class` (`Exchange`, `CompareExchange`); there are no `uint`, `ulong`, `byte`, `short`, enum or `And`/`Or` overloads, so keep such state in an `int` or `long` and write `And`/`Or` as a `CompareExchange` loop.
- Do not apply when: several fields must change together (that needs a lock); the word is contended by many threads at a high rate (per-thread accumulation merged once scales, CONC-23); the code is in a Burst job (Burst supports every `Interlocked` method, but CONC-03 limits its ordering on ARMV8A).
- Backends: Mono, IL2CPP (2019 measurement and 6.6 surface), CoreCLR as other-runtime evidence.
- Mechanism: an uncontended `Interlocked` call is one atomic instruction (or a runtime call around one on IL2CPP), while Unity's `lock` is at least two atomics and on IL2CPP a monitor attach and detach (CONC-07). D14's "a single lock prefix" describes only the x86 lowering. .NET 9's wider overloads (byte/short, generic enum `CompareExchange`, `lock and`/`lock or`) do not exist in Unity.
- Evidence: Mono and IL2CPP E1, E4, E0 D14-F01 (rule maps to every backend, stronger on IL2CPP); IL2CPP E3 K07-F09 (2019 player: `lock` 4.8x and `Mutex` 7.1x the unsynchronized time uncontended, a CAS loop 1.04x; with two threads `lock` 13.4x, CAS loop 2.2x, CAS loop plus `SpinWait.SpinOnce` 1.2x); CoreCLR E2, E1, E4 E07-F17 (.NET 9 overloads and their absence in 6.6); A11-F01 (homed in unity-compat) for the 6.6 overload list.
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/concurrency-async.md:5 (agrees: "faster than lock"; extends with the 6.6 overload surface); new file knowledge/span-simd-concurrency/synchronization.md.
- Verify: K07-F09's ratios are historical (2019 IL2CPP, managed threads, one counter); a 6.6 rerun on the test machine would give current ratios for both backends.
- Verify result (2026-12-17, class A): the 6.6 rerun exists: `lock` against a shared `Interlocked.Increment` counter was timed on Mono and IL2CPP release players on i7-5930K, with the contended lock slope and the 3-6x `lock` against `SpinLock` gap at saturation (Z798-F02, Z798-F03, E5); a CAS-loop ratio was not rerun, which changes no rule text (the rule only says prefer one `Interlocked` operation); replace the 2019 K07-F09 ratios by Z798-F02 in the rules phase (Z798-F02, Z798-F03, E5).

### CONC-07: Treat every contended lock in Unity as a kernel block; keep critical sections short and rare, and lock only on a private readonly object
- Class: hard (correctness: lock targets and main-thread waits); default (performance: lock frequency)
- Rule: Unity's `lock` never spins: a contended waiter blocks in the kernel even when the holder needs only nanoseconds. Keep critical sections short and rare, take each lock at a frequency the contention curve allows, and prefer `Interlocked` (CONC-06) or per-thread data merged once. Lock on a `private readonly object`, never on `this`, a `Type`, a string or a `UnityEngine.Object`. Never let the main thread wait on a lock a worker may hold long; use `Monitor.TryEnter(obj, timeout)` where a hang must become a detectable failure. On Mono avoid locking many distinct short-lived objects from several threads (each first contention inflates the lock permanently). Never declare a type named `System.Threading.Lock` (`lock` would bind to it unchecked).
- Do not apply when: the lock is taken a few times per frame by one thread (uncontended cost is tens of nanoseconds and does not matter there).
- Backends: Mono (Boehm runtime), IL2CPP, CoreCLR as other-runtime evidence.
- Mechanism: Mono CASes a thin lock word; contention, `Wait`/`Pulse` inflate it to a monitor that is never deflated, and each first contention takes a global lock and a weak GC handle; hashing never inflates on Unity's Boehm build. IL2CPP attaches and detaches a monitor record on every uncontended lock and waits on a semaphore after one failed acquire. Neither spins, so the cost of contention rises faster with hold time and frequency than on CoreCLR. C# 13's `Lock` type is absent; `lock` stays `Monitor.Enter`/`Exit`.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Mono, IL2CPP; CoreCLR for contrast | E1, E4 | C11-F08 | no spin on either backend; IL2CPP attach and detach per uncontended lock; Mono inflation is permanent |
| Mono (Boehm), IL2CPP | E1, E4 | F07-F02 | `monitor.c` has no spin, yield or sleep; hashing never inflates on Boehm; first contention takes a global lock and a weak handle |
| Mono, IL2CPP (Haswell-E empty lock), Preshing curve | E2, E5, E1, E4 | Z798-F01 | lock cost is set by contention and frequency; empty `lock` 33.5-33.9 ns Mono, 90.7-91.7 ns IL2CPP |
| All | E1, E4 | D14-F02 | lock hygiene maps directly; no `System.Threading.Lock`; main-thread waits turn lock mistakes into frame stalls |
| Roslyn with Unity's references | E2 | A14-F31 | `lock` compiles to `Monitor`; a user type named `System.Threading.Lock` would be bound unchecked |
| CoreCLR (.NET 9) | E2, E1 | E07-F16 | the `Lock` type gains 13.86 against 14.30 ns uncontended there; Unity equivalents |

- Also relevant: Z010-F06 (homed in algorithms-collections) measured the empty `lock` times Z798-F01 uses; C11-F09 (homed in interop-unsafe) for the GC handle mutex.
- Conflicts: C11-F08 (hashing a locked object inflates it on Mono) vs F07-F02: settled from source, only SGen builds inflate on hashing; Unity ships Boehm.
- Knowledge target: knowledge/span-simd-concurrency/concurrency-async.md:9 (contradicts; fixes.md: concurrency-async.md L9 already corrects "spins then escalates" with C11-F08; add F07-F02 and Z798-F01 to that entry); new file knowledge/span-simd-concurrency/synchronization.md.
- Verify: Z798-F01's Unity contention curve is inferred from Preshing's curve and the uncontended times, not measured; a contended `lock` probe at several hold times on both backends would settle the slope.
- Phase 2 (2026-12-13, Z798-F02, Z798-F03, E5, i7-5930K): slope measured. Splitting locks does not help on IL2CPP: all monitors share one process-wide free list, so 16 striped locks top out at 3.4-4.4 M/s like one lock (Mono 20 M/s; mechanism E4, causation E0). At saturation `lock` gives 3-6x less throughput than `SpinLock`. Add Z798-F02 and Z798-F03 to Evidence in the rules phase.
- Verify result (2026-12-17, class A): answered by the Phase 2 line above: Z798-F02 and Z798-F03 measured the contended `lock` slope at several hold times on Mono and IL2CPP, so the curve is no longer inferred (Z798-F02, Z798-F03, E5).

### CONC-08: Do not use SpinLock, SpinWait loops, SemaphoreSlim or ReaderWriterLockSlim as fast locks; tune any spin by time, not by count
- Class: default (performance)
- Rule: In Unity, `SpinWait` spins a fixed 64-iteration unit that is a `pause` only on Mono x64 (nothing on Mono ARM64; on IL2CPP an empty runtime call per iteration in Release and nothing at all in Master, where the loop is compiled away) and, after 20 `SpinOnce` calls (microseconds), falls back to `Thread.Sleep(1)` on every further call: one system timer period, about 15.6 ms at the Windows default resolution and 1-2 ms while any process has raised it to 1 ms; `ReaderWriterLockSlim` has the same `Sleep(1)` fallback in its internal lock; `SemaphoreSlim` takes a monitor on every `Wait` and `Release`. Use `lock` or `Interlocked` instead. If a `SpinLock` is used at all, construct it with `false` (owner tracking is on by default), keep it in a non-`readonly` field (a `readonly` field gives each call a defensive copy, so nothing is locked), pass it by `ref` and hold it for a few instructions only. Bound any hand-written spin by elapsed time and then block.
  - Settled (2026-12-19, V12-F01): ns per call in Windows x64 players, Mono x64 / IL2CPP Master / IL2CPP Release (one thread, unpinned, i7-5930K): `Thread.SpinWait(64)` (one spin unit) 241 / 0 (loop deleted) / 82.0; per iteration of `Thread.SpinWait(1024)` 3.74 / 0 / 1.16; the first 10 `SpinOnce` calls 1,290 / 62.5 / 518 in total; the first 20 calls 1,841-18,950 ns in total across backends (back to back, or after a `Sleep(1)`); `NextSpinWillYield` false for calls 0-9 and true from call 10 on every backend; calls 20 to 25 each a `Sleep(1)` of 1.08-1.99 ms, and `Thread.Sleep(1)` itself 1.25 / 1.81 / 1.73 ms, at a system timer resolution of 1.0 ms that another process held during every run (E5). Generated C++ (E4): `Thread.SpinWait` loops over the empty libil2cpp icall `SpinWait_nop`, which `/LTCG` (Master) inlines and deletes together with the loop; Release keeps a real call per iteration (about 4 cycles); Mono x64 runs a `pause` plus the loop, about 13 cycles per iteration, so about 850 cycles per unit on this Haswell-E. Not measured: the 15.6 ms at the Windows default (one timer period by mechanism), whether the player raises the timer resolution itself (`UnityPlayer.dll` imports `timeBeginPeriod` and `timeEndPeriod`; another process already held it at 1 ms), AMD, newer Intel cores and ARM64.
- Do not apply when: profiling on the target backend shows the primitive wins for that workload (`ReaderWriterLockSlim` with long read sections, many concurrent readers and rare writers; `SemaphoreSlim` as a counted gate between threads).
- Backends: Mono x64, Mono ARM64, IL2CPP; Intel and AMD `pause` latency; the spin unit and the `SpinOnce` sequence measured in Windows x64 Mono, IL2CPP Master and IL2CPP Release players on a Haswell-E i7-5930K (V12-F01); AMD, newer Intel cores and ARM64 not measured.
- Mechanism: Unity ships the .NET Framework (referencesource) versions: no spin normalization per CPU, owner tracking on by default in `SpinLock`, and the `Sleep(1)` fallbacks .NET 7 removed. Intel's `pause` grew from about 10 to as many as 140 cycles on Skylake client and Goldmont-and-later Atom cores, so one Mono x64 spin unit lasts roughly 640 to 9,000 cycles depending on the core (measured: 241 ns, about 850 cycles, on a Haswell-E i7-5930K, V12-F01), while on IL2CPP it lasts 0 ns (Master: `/LTCG` inlines the empty `SpinWait_nop` icall and deletes the loop) to about 80 ns (Release: a call per iteration) on that machine (V12-F01), and on Mono ARM64 a few nanoseconds. So a spin count tuned on Mono spins about 3x shorter on IL2CPP Release and not at all on IL2CPP Master. `SpinOnce` (CoreRT) spins on calls 0-9, alternates yields (`Thread.Yield`, `Sleep(0)` every fifth) with full units on calls 10-19 and calls `Sleep(1)` from call 20 on, and `Sleep(1)` lasts one system timer period (V12-F01).
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Mono x64, Mono ARM64, IL2CPP | E1, E4, E0 | D14-F07 | fixed 64-iteration spin unit; `pause` only on Mono x64 |
| Mono, IL2CPP | E1, E4, E0 | D14-F08 | .NET Framework `SpinLock`: owner tracking on by default; the contended path can spin millions of units |
| Mono, IL2CPP | E1, E4 | D14-F09 | `SemaphoreSlim` takes its internal monitor on every `Wait` and `Release` |
| Mono, IL2CPP | E1, E4, E0 | D14-F10 | `ReaderWriterLockSlim` cost per contended wait: thread id, internal CAS lock, thread-static walk, kernel events |
| CoreCLR (.NET 7) vs Unity source | E2, E1 | E05-F10 | Unity's `ReaderWriterLockSlim` and `SpinWait.SpinOnce` still fall back to `Sleep(1)` |
| Intel x86 | E1 | Z162-F05 | `pause` latency about 10 cycles before Skylake, up to 140 after; Intel's time-bounded poll pattern |
| Mono x64, IL2CPP Master and Release; Windows x64 players | E5, E4 | V12-F01 | one spin unit 241 ns (Mono x64), 0 (IL2CPP Master, loop deleted), 82 ns (IL2CPP Release); the first 20 `SpinOnce` calls 1.8-19 µs, then one timer period per call (1.1-2.0 ms at a 1 ms resolution) |

- Also relevant: N01-F19 (CONC-04) for the `readonly SpinLock` inspection; G11-F17 (CONC-05) for PAUSE on Zen; B06-F09 (homed in burst-jobs) for `Common.Pause` in Burst.
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/concurrency-async.md:10 (extends: "SpinLock only for extremely short sections, measured" lacks the Unity defaults); knowledge/span-simd-concurrency/concurrency-async.md:11 (extends: add the `Sleep(1)` stall, one timer period, fixes.md: concurrency-async.md L11, V12-F01); knowledge/measurement/measurement-traps-more.md:9 (missing condition: its "`Sleep(1)` took 3-30 ms" came from a loaded machine; fixes.md: measurement-traps-more.md L9, V12-F01); new file knowledge/span-simd-concurrency/synchronization.md.
- Verify: none of the Unity spin lengths were timed; a `SpinWait` and `SpinLock` probe on both backends would give numbers for the test machine.
- Phase 2 (2026-12-13, Z798-F02, E5, i7-5930K): "use `lock` instead" holds for short holds only; `SpinLock` wins on throughput at long holds, paid for with CPU burned while waiting. `SpinWait` spin lengths are still untimed.
- Verify result (2026-12-17, class A (SpinLock part) and C kept (SpinWait part)): SpinLock at several hold times was timed on both backends (Z798-F02, E5); probe to build: managed player (Mono + IL2CPP Windows x64 Release) `SpinWait.SpinOnce` loop timed per call and per count until the `Sleep(1)` fallback, plus time of one spin unit; changes: CONC-08 Rule and Mechanism numbers ("a few nanoseconds" on IL2CPP, "roughly 640 to 9,000 cycles" on Mono x64, "about 15 ms" fallback) and the Backends line.
- Verify result (2026-12-19, class C probed): SpinWait part measured: one spin unit (`Thread.SpinWait(64)`) lasts 241 ns on Mono x64 (about 850 cycles, 3.7 ns per `pause` iteration on Haswell-E), nothing on IL2CPP Master (the empty `SpinWait_nop` icall is inlined and the loop removed under `/LTCG`) and 82 ns on IL2CPP Release (a call per iteration); the first 20 `SpinOnce` calls take 1.8-19 us on all three, then every call is a `Sleep(1)` of one timer period (1.1-2.0 ms at the 1 ms system resolution of the run; about 15.6 ms only at the Windows default). The Rule should say "an empty runtime call on IL2CPP Release, nothing on IL2CPP Master" and "`Thread.Sleep(1)`, one timer period (about 15 ms at the Windows default, 1-2 ms when any process raised the resolution)"; the Mechanism's "a few nanoseconds" on IL2CPP becomes "0 (Master) to about 80 ns (Release) per unit" and Mono x64 about 850 cycles measured; Backends gains Mono x64 and IL2CPP Master and Release measured on i7-5930K (V12-F01, E5).

### CONC-09: Read thread statics once per operation, initialize them per thread, and keep static constructors free of cross-thread waits
- Class: hard (correctness: initializers and constructor waits); default (performance: access cost)
- Rule: Read a `[ThreadStatic]` field once into a local (or take a `ref` once), work on the local and write back once; on IL2CPP each access is an out-of-line call. Do not give a `[ThreadStatic]` field an inline initializer: it runs once, on the thread that first touches the type, and other threads see the default; initialize lazily per thread. Prefer state passed explicitly (job index, worker context, `Parallel.For` `localInit`) over `ThreadLocal<T>`. Never stripe counters, pools or locks by `Thread.GetCurrentProcessorId()` (always 1 in Unity). Keep static constructors short and never let one wait for a thread that touches the same type.
- Do not apply when: the thread static is read a few times per frame; the code runs in Burst (no managed thread statics there).
- Backends: IL2CPP, Mono (x64 and other targets with fast TLS), CoreCLR as other-runtime evidence.
- Mechanism: IL2CPP fetches the thread's static data through a runtime call per access; Mono emits an inline TLS sequence where `mono_arch_have_fast_tls` holds. `ThreadLocal<T>.Value` adds two volatile reads (full fences on IL2CPP) to the thread-static read, takes a global lock on creation and has a finalizer. Unity's `GetCurrentProcessorId` body is the constant 1, so `ArrayPool<T>.Shared`'s per-core stacks collapse to one. A thread that touches a type while another thread runs its static constructor waits; IL2CPP waits in `Sleep(1)` polls and does not detect cross-thread init cycles, so such a cycle hangs, where Mono and CoreCLR break it.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| IL2CPP, Mono | E1, E4 | C11-F07 | out-of-line call per thread-static access on IL2CPP, inline on most Mono targets |
| CoreCLR 2.1 vs Unity | E2, E1, E4 | E01-F06 | thread-static cost is backend-specific in Unity; read once per operation |
| All | E1, E4 | D01-F23 | CA2019: `[ThreadStatic]` initializers run on one thread only |
| IL2CPP, Mono | E1, E4 | D14-F15 | `ThreadLocal<T>` cost per `Value`, global lock on creation, finalizer |
| Mono, IL2CPP | E4 | D01-F11 | `Environment.CurrentManagedThreadId` is `Thread.CurrentThread.ManagedThreadId` in Unity: CA1840 gains nothing |
| Mono, IL2CPP | E4 | A13-F07 | `GetCurrentProcessorId()` returns 1; `ArrayPool<T>.Shared` per-core sharding collapses |
| Mono, IL2CPP; CoreCLR | E1, E4, E0 | D14-F03 | static constructors block other threads; IL2CPP polls with `Sleep(1)` and can hang on cycles |

- Also relevant: Z031-F02 (homed in allocation-gc) for `ArrayPool` locking; M03-F03 (homed in numerics) and NUMERICS-35 for per-thread generators, which pay this thread-static cost on IL2CPP.
- Conflicts: none.
- Knowledge target: missing: thread statics, `ThreadLocal<T>` and static-constructor waits are not in knowledge; new file knowledge/span-simd-concurrency/synchronization.md.
- Verify: the IL2CPP cctor hang is from source reading (E1, E4 code shape, E0 for the hang); a two-type cross-thread cctor probe in an IL2CPP player would confirm it.
- Verify result (2026-12-17, class C, deferred): no rule change (the rule already forbids cross-thread waits in static constructors on all backends; whether an IL2CPP cycle hangs or breaks changes only the E0 level of one Mechanism clause; D14-F03, E1/E4).

### CONC-10: Use Unity's concurrent collections only for real cross-thread traffic, and only through their cheap operations
- Class: default (performance); hard (correctness) for factories with side effects
- Rule: Unity's concurrent collections are a mix of .NET Framework 4, corefx 2.x and CoreRT code, so neither D16's old thresholds nor current .NET behaviour transfer. Never poll `Count`, `IsEmpty`, `Keys`, `Values` or `ToArray` per frame (they take every lock or stop slot reuse); never enumerate, `ToArray` or `TryPeek` a `ConcurrentQueue<T>` in a per-frame path; drain with `TryDequeue`/`TryTake` until false and keep an `Interlocked` counter beside the collection if a count is needed. Guard `ConcurrentDictionary.TryRemove` with `TryGetValue` when misses are common; store references, not structs larger than a pointer, as often-updated values. `GetOrAdd` may run the factory several times per key under contention: wrap factories that load assets, open files or handles, or cost much, in `Lazy<T>` (or a lock per key); for many lazily created members prefer `LazyInitializer.EnsureInitialized`. Use `ConcurrentBag<T>` only when the adding thread also takes, avoid `ConcurrentStack<T>` for per-frame traffic (a node per push), and use `BlockingCollection<T>` only on worker threads through `GetConsumingEnumerable`. For read-mostly data, build a plain `Dictionary` once and publish it (CONC-01); for rarely changed listener lists, replace a copied array.
- Do not apply when: only one thread touches the collection (use the plain generic type); the operation runs at load time or a few times per session.
- Backends: Mono, IL2CPP (both measured for `ConcurrentDictionary`), CoreCLR as other-runtime evidence.
- Mechanism: Unity's `ConcurrentQueue` marks segments "preserved for observation" on enumeration, `ToArray`, multi-segment `Count` and `TryPeek`, which stops slot reuse; `ConcurrentDictionary` allocates a node per add and per update of non-atomic values, takes the stripe lock in `TryRemove` even on a miss, runs `GetOrAdd` factories outside any lock, and its global operations take all stripe locks; the .NET Core 3.0 and .NET 8 fixes for these are absent. `Lazy<T>` in its default mode allocates a lock helper per instance.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Mono, IL2CPP | E1, E4 | D14-F11 | Unity's concurrent types are mixed-origin code; D16's guidance does not transfer directly |
| Mono, IL2CPP | E1, E4, E0 | D14-F12 | `ConcurrentQueue<T>` allocation-free in steady state; observation operations stop slot reuse |
| Mono, IL2CPP | E1, E4, E0 | D14-F13 | `ConcurrentDictionary` node per add and per update; global operations take every lock |
| Mono, IL2CPP (Haswell-E) | E5, E4, E2 | Z031-F04 | `TryRemove` miss costs 4-6x a `TryGetValue` miss; a `TryGetValue` guard costs 13 ns Mono, 40 ns IL2CPP on a hit |
| Mono, IL2CPP (Haswell-E) | E5, E4, E2 | Z031-F06 | 8 threads racing on a new key ran the factory 5-7 times per key; all callers got one stored value |
| Mono, IL2CPP | E1, E4, E0 | D14-F14 | `ConcurrentBag<T>` fast only for same-thread add and take; finalizable; reads a `ThreadLocal` per operation |
| Unity source | E1 | D14-F16 | `ConcurrentStack<T>` allocates a node per push, counts in O(n); batch with `PushRange`/`TryPopRange` |
| Mono, IL2CPP | E1, E4 | D14-F17 | `BlockingCollection<T>` creates a linked `CancellationTokenSource` per blocking take |
| CoreCLR 3.0 vs Unity | E2, E1, E4 | E02-F15 | lock-free `IsEmpty` and non-freezing `Count` fixes are absent in Unity |
| All | E1, E4 | C02-F37 | cache rules: complete keys, distinguishable misses, single-flight recomputation, no lock during computation |
| Mono, IL2CPP | E4, E1 | F07-F05 | `new Lazy<object>(factory)` 72 B, `LazyThreadSafetyMode.None` 40 B, `LazyInitializer.EnsureInitialized` 16 B (the value) |
| CoreCLR (.NET 10) mapped | E2, E1, E4, E0 | E08-F18 | copy-on-write snapshot arrays for listener lists and three more portable rules |

- Also relevant: Z031-F05 (homed in allocation-gc) for the `GetOrAdd<TArg>` closure-free overload; Z010-F06 (homed in algorithms-collections) for `ConditionalWeakTable`'s lock per lookup; B14-F14 (homed in algorithms-collections) for the job-side queues and streams.
- Conflicts: none.
- Knowledge target: fixes.md gap "ConcurrentDictionary and timer costs" (fixes.md L2034-2036, lists Z031-F04, Z031-F05, Z031-F06, Z084-F04) covers part; missing: everything else here; new file knowledge/span-simd-concurrency/concurrent-collections.md.
- Verify: `ConcurrentQueue` and `ConcurrentBag` costs are from source, not timed; D16's "about 500 FLOPS per element" threshold was not rerun on 6.6.
- Verify result (2026-12-17, class C, deferred): no rule change (every operation ban in the rule comes from source behaviour: segment preservation, all-stripe locks, factory re-runs; a timing changes no ban, and the rule already says D16's thresholds do not transfer; B14-F07, Z031-F02, E1/E4).

### CONC-11: Hand results from workers to the main thread through a ConcurrentQueue drained once per frame; System.Threading.Channels does not exist in 6.6
- Class: default (performance); hard (correctness: never block the main thread on the handoff)
- Rule: Workers `Enqueue` into a `ConcurrentQueue<T>`; the main thread drains it with `TryDequeue` until false once per frame and never blocks on it. For a consumer that must await, use UniTask's `Channel.CreateSingleConsumerUnbounded<T>()` (one consumer, unbounded) or a reused `AwaitableCompletionSource`. Do not write `Channel<T>`: `System.Threading.Channels` is not in Unity 6.6's class library or BCL extensions. For a high-rate stream from one producer to one dedicated consumer thread, a preallocated power-of-two ring with one `Volatile.Write` of the cursor per batch is the cheap shape; the gain comes from publishing once per batch, not from padding.
- Do not apply when: the work runs as jobs (results come back through native containers and `Complete`); back-pressure or several consumers are needed (neither the drained queue nor UniTask's channel provides them; design it explicitly).
- Backends: Mono, IL2CPP (ring measured on both), UniTask 2.5.11; CoreCLR and JVM designs as other-runtime evidence.
- Mechanism: Channels' unbounded mode is a `ConcurrentQueue` plus a lock per write and pooled `IValueTaskSource` readers; a frame-driven consumer needs none of the waiting machinery, so a drained `ConcurrentQueue` (allocation-free in steady state, CONC-10) is its `TryRead` fast path. A Disruptor-style ring avoids locks and CAS by giving each sequence one writer; publishing every item pays a release store (a full fence on IL2CPP, CONC-04) per item.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Mono, IL2CPP; CoreCLR design | E1, E2, E4 | Z055-F07 | Channels' design and which 6.6 parts reproduce it: polled `ConcurrentQueue`, `AwaitableCompletionSource` (0 B per await with `Reset`) |
| Mono, IL2CPP; CoreCLR source | E2, E1 | M02-F21 | Channels missing; UniTask's single-consumer channel and a drained `ConcurrentQueue` are the equivalents |
| Mono, IL2CPP | E1, E4 | C12-F04 | async catalogue mapped: blocking deadlocks the main thread, `Awaitable` is the single-await type, Channels missing |
| UniTask 2.5.11 | E4, E1 | J06-F30 | UniTask `Channel` and `AsyncReactiveProperty`: 0 B per item in steady state; single consumer, unbounded |
| Mono, IL2CPP (Haswell-E) | E1, E5 | J15-F08 | single-producer ring: publishing every 64 items saved 5-7 ns per item on both backends; padding mattered little |
| JVM paper mapped to Unity | E2, E4 | Z555-F07 | the Disruptor case rests on lock and CAS costs, one writer per sequence and batching; a consumer belongs on a dedicated thread, not a job worker |

- Also relevant: J15-F09 (homed in unity-compat): Disruptor-net does not compile in Unity from source; B14-F14 (homed in algorithms-collections) for `NativeQueue` and `NativeStream` on the job side; I02-F24 (homed in dod) for event rings.
- Conflicts: none.
- Knowledge target: knowledge/algorithms/collection-internals.md:11 (contradicts; fixes.md: collection-internals.md L77 already marks "use `Channel<T>`" wrong with A11-F01; add M02-F21, Z055-F07, C12-F04); new file knowledge/span-simd-concurrency/concurrent-collections.md (mailbox section).
- Verify: the ring timings are from the Haswell-E test machine only; the ARM64 cost of the per-item release store was not measured (no hardware).
- Verify result (2026-12-17, class D): hardware-limited (ARM64 per-item release store cost; newer x86 not timed); the rule states the limit and keeps publishing once per batch (J15-F08 ring timings, i7-5930K, E5).

### CONC-12: Use main-thread-only APIs only on the main thread, and never block the main thread on a Task
- Class: hard (correctness)
- Rule: Call `UnityEngine` and `UnityEditor` APIs, GameObjects, Components and asset APIs only from the main thread unless their documentation says otherwise; non-development players skip the check, so misuse crashes or corrupts instead of throwing. Never block the main thread on `Task.Result`, `Wait()`, `WaitAll` or `GetAwaiter().GetResult()`: if the awaited work needs a main-thread continuation, it deadlocks. Do not enforce `ConfigureAwait(false)` analyzers (CA2007, library-mode inspections) on gameplay code; use them only in assemblies that never touch Unity API. Read Profiler `WaitFor...` markers as idle time and follow them to the thread being waited on.
- Do not apply when: the API is documented as thread-safe; the blocked-on work is guaranteed never to post to the main thread (still a frame stall, so prefer polling once per frame).
- Backends: Mono, IL2CPP (both: the rule is not Mono-specific); CoreCLR as other-runtime evidence.
- Mechanism: main-thread continuations run only when the player loop drains `UnitySynchronizationContext` once per frame; a main thread blocked on a task never reaches that drain. Unity's class library lacks .NET 10's fix in which a pool thread hands its local queue to the global queue before blocking, so sync-over-async on pool threads can also starve.
- Evidence: Mono and IL2CPP E1, E4 A09-F17 (main-thread-only APIs, non-development builds skip the check, `Result`/`Wait()` deadlock); E0, E1 K03-F09 (WaitFor markers are idle time); E1, E4, E2 D01-F22 (CA2007 wrong for Unity code, CA1849 and CA2012 guard main-thread deadlocks); E2, E4, E1 E08-F07 (.NET 10 threading changes absent; never block on tasks); E1, E4 N01-F18 (inspections: ConfigureAwait analysis in UI mode for gameplay code, eliding `async` holds).
- Also relevant: N04-F13 (homed in csharp-general) for MA0004; O01-F04 (homed in measurement) for thread-sync markers; A01-F27 (homed in unity-compat) for blocking waits on Web.
- Conflicts: none.
- Knowledge target: knowledge/gc-allocation/coroutine-cost-lifetime.md:11 (contradicts the "Mono backend" label; fixes.md: coroutine-cost-lifetime.md L11 marks it unverified; A09-F17 now backs dropping the label); knowledge/jobs-burst-dots/main-thread-scheduling.md:18 (extends; fixes.md: main-thread-scheduling.md L18 "no main-thread-only API" entry, now backed by A09-F17 and K03-F09); new file knowledge/span-simd-concurrency/async-costs.md.
- Verify: none.

### CONC-13: Keep async Task, delegate Tasks and context capture off frequent paths; flatten async chains and suppress flow for fire-and-forget work
- Class: default (performance)
- Rule: On Unity, a suspending `async Task` costs four objects per call (296 B of objects on Mono x64; 303 heap bytes in a Windows x64 Mono player, 354 on IL2CPP Master), 480 B per nested `async Task` level on the main thread (495 and 546 heap bytes), plus 144 B per await when the task completes inside another async resumption (on both backends). Every delegate `Task`, `Task.Run`, `ContinueWith` and `CancellationToken.Register` copies the execution context, on the main thread about 860 heap bytes (Mono) or 780 (IL2CPP Master) more than with flow suppressed (measured for `new Task`, `Task.Run` and `Register`). So: for frequent async work use `Awaitable` or UniTask (CONC-16, CONC-18); loop inside one long-running async method instead of calling many short ones; flatten `async Task` chains; wrap fire-and-forget `Task.Run` from the main thread in `ExecutionContext.SuppressFlow()`; avoid `AsyncLocal<T>` (and libraries built on it); queue thread-pool work with the non-generic `QueueUserWorkItem(WaitCallback, object)` and a cached static delegate (the generic `<TState>` overload allocates more in Unity). Keep synchronous early-outs in a non-async caller. Measure async allocations only with Release code optimization or in a player.
  - Settled (2026-12-19, V12-F02): heap bytes per operation (`GC.GetTotalMemory` over 20,000 operations, GC off) in Windows x64 players on the main thread (`UnitySynchronizationContext` current, pinned, i7-5930K), Mono / IL2CPP Master: suspending `async Task` or `async Task<int>` 303 / 354; inner `async Task` awaited in a loop by an outer `async Task` 495 / 546 (303 / 354 without the context); further awaits on a struct awaiter inside one call 0 / 0; a loop awaiting a new `TaskCompletionSource<int>` task 159 / 176 (111 / 128 without the context), 304 / 320 when completed inside another async method's resumption; `SynchronizationContext.Current.CreateCopy()` 779 / 696; `ExecutionContext.Capture()` 858 / 776 (80 / 80 without the context); `new Task(cachedAction)` 1,019 / 954 (flow suppressed 160 / 177); `Task.Run(cachedAction)` including the pool thread 1,099 / 1,033 (240 / 257); `token.Register(cachedAction).Dispose()` 907 / 839 (48 / 63) (E5). So the per-await continuation (+48 B) and the nested-completion copy (+144 B) are the same on both backends, and the context copy adds 859 B (Mono) and 777 B (IL2CPP) over flow-suppressed for `new Task`, `Task.Run` and `Register` alike. Reflection in both players (E4): the copy is a new `UnitySynchronizationContext` with a new `List<WorkRequest>` of capacity 20, sharing the async work queue; the captured `ExecutionContext` holds only the synchronization context. Its objects are 600 B by layout (F07-F06); why the copy costs 779 / 696 heap bytes (likely the collectors' size classes for the 512-byte array) was not isolated. Times are pinned, so the `Task.Run` cases are not meaningful; a suspending `async Task` call took 865 ns on Mono and 1,132 ns on IL2CPP. IL2CPP Release not measured.
- Do not apply when: the call runs at load time or a few times per session; the code runs on CoreCLR tools outside Unity.
- Backends: Mono x64 (measured), IL2CPP (heap bytes measured in a Windows x64 IL2CPP Master player, V12-F02; earlier derived from struct layouts, same IL; Release not measured), Editor Debug code optimization; CoreCLR as other-runtime evidence.
- Mechanism: Unity's class library builds CoreRT's `Task` against referencesource's mutable `ExecutionContext`: the .NET Core 2.1 single-box builder is absent, `ExecutionContext.Capture()` allocates a copy each time, and on the main thread the copy includes a new `UnitySynchronizationContext` with a 20-slot `WorkRequest` list (512 B). Both backends allocate the same objects; heap bytes differ by allocator rounding (IL2CPP adds a 16-byte granule to objects whose size is a multiple of 16, and its `Task` is 8 bytes larger), so task-shaped cases cost about 51 B more on IL2CPP (V12-F02). `AsyncLocal<T>` is a dictionary copied on every set. Unity passes `-optimize-` in Editor Debug mode, which makes every state machine a class. .NET 11's runtime async, which removes the intermediate tasks, is absent.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Mono x64 | E4 | Z084-F01 | objects per async call and per await by type: four objects (296 B) for a suspending `async Task`; 480 B per level on the main thread |
| Mono x64, main thread | E4, E1 | Z084-F02 | +144 B per await (`ExecutionContext` plus `LogicalCallContext`) when the task completes inside an async resumption |
| CoreCLR 2.1 vs Unity | E2, E1, E4 | E01-F09 | the single-box builder is absent; four objects on first suspension |
| Mono x64 | E4, E1 | F07-F03 | every delegate `Task`, `Task.Run` and `Register` copies the execution context; `SuppressFlow` removes it |
| Mono x64; IL2CPP derived | E4 | F07-F06 | the real main-thread copy is 672 B; IL2CPP sizes for the context, `AsyncLocal` and `Lazy` cases |
| Mono | E4, E1 | F07-F04 | `AsyncLocal<T>` copies a dictionary per set; later captures and awaits allocate |
| CoreCLR 3.0 vs Unity | E2, E1, E4 | E02-F14 | `IThreadPoolWorkItem` queueing absent; per-item queueing allocates one to four objects |
| Mono, IL2CPP | E4 | A13-F08 | the generic `QueueUserWorkItem<TState>` allocates a closure, a delegate, a boxed state and a work item |
| CoreCLR (.NET 11) | E2, E1 | E09-F02 | runtime async needs .NET 11; Unity keeps Roslyn state machines |
| Players and Editor Debug | E3, E4, E1 | K04-F14 | splitting the synchronous fast path saves CPU in players and one allocation per call in Editor Debug |
| Roslyn with Unity's flags | E1, E4 | A16-F12 | struct state machine in Release, class in Debug |
| Mono x64 and IL2CPP Master, Windows x64 players | E5, E4 | V12-F02 | heap bytes: suspending `async Task` 303 / 354, nested main-thread level 495 / 546, +144 B on both; the main-thread context copy about 860 / 780 B over flow-suppressed, not 670 |

- Also relevant: Z084-F07 (homed in allocation-gc) for pooled builder bounds; J06-F34 (homed in allocation-gc) for incremental GC inflating player async timings.
- Conflicts: F07-F07 (CONC-14) attributed the extra 144 B per nested await to two `ExecutionContext` copies; Z084-F02 corrects it by trace to one `ExecutionContext` plus one `LogicalCallContext`. Settled.
- Knowledge target: knowledge/zero-gc/frame-data-structures.md:6 (agrees; fixes.md: frame-data-structures.md L6 already gives Task 480 B against 0 B for UniTask and `Awaitable`; its "measured on Mono x64" and "measured on Mono only" now have IL2CPP Master heap bytes, fixes.md: frame-data-structures.md L6 new entry, V12-F02, V12-F04); knowledge/csharp-rules/csharp-language-rules.md:15 (extends; fixes.md: csharp-language-rules.md L15 "`Task` allocates per call" is marked unverified, now backed by Z084-F01); knowledge/jobs-burst-dots/main-thread-scheduling.md:18 (extends: `Task.Run` from the main thread copies the context; now L21 at origin/main 1fb7df3, fixes.md: main-thread-scheduling.md L21, about 860 / 780 B, not 670, V12-F02); new file knowledge/span-simd-concurrency/async-costs.md.
- Verify: IL2CPP byte counts are derived, not measured; a player run of Z084's cases on IL2CPP would confirm them.
- Verify result (2026-12-17, class C): probe to build: managed player (Mono + IL2CPP Windows x64 Release) Z084's async cases (`async Task` suspending, nested, delegate Task, context capture) with `GC.GetTotalMemory` or `GC.GetAllocatedBytesForCurrentThread` deltas on IL2CPP next to Mono; changes: CONC-13 Backends line (IL2CPP "derived" to measured) and the 296, 480, 144 and 670 B figures if IL2CPP sizes differ.
- Verify result (2026-12-19, class C probed): IL2CPP measured in a Master player (heap bytes, `GC.GetTotalMemory`): suspending `async Task` 354 B (Mono player 303), nested main-thread level 546 (Mono 495), +144 B per await completed inside an async resumption and +48 B per main-thread `Task` await on both backends; the main-thread context copy adds about 860 B on Mono and 780 B on IL2CPP over flow-suppressed (`new Task`, `Task.Run` and `Register` alike; `CreateCopy` alone 779 and 696 B), not "about 670 B". The Rule's 670 B becomes "about 860 B (Mono) and 780 B (IL2CPP)"; the 296, 480 and 144 B object figures hold (heap 303, 495, 144 on Mono); Backends "IL2CPP (sizes derived)" becomes measured (V12-F02, E5).

### CONC-14: On the main thread, choose where each continuation runs: default await waits for the next context drain, TaskCompletionSource runs inline, ConfigureAwait(false) leaves the main thread
- Class: hard (correctness: re-entrancy and thread); default (performance)
- Rule: An unconfigured `await` of a `Task` on the main thread resumes at the next `UnitySynchronizationContext` drain and allocates a context continuation per suspending await. `TaskCompletionSource.SetResult` runs awaiting continuations inline on the completer's stack (same frame, re-entering the caller's state); use `RunContinuationsAsynchronously` when that is unsafe, and when a source is completed from a foreign thread. On the main thread construct sources with the parameterless constructor (104 B); every overload with options or state captures the context (848 B with `UnitySynchronizationContext`). Use `ConfigureAwait(false)` only in code that never touches Unity API after the await; it does not move work off the main thread (a completed task keeps running there). Do no heavy CPU work before the first await of a method called on the main thread.
- Do not apply when: the code uses `Awaitable` (no `ConfigureAwait`; continuations run synchronously on completion) or UniTask (inline completion, explicit thread switches, CONC-18).
- Backends: Mono x64 (measured), IL2CPP (same IL); historical book advice.
- Mechanism: the awaiter captures a derived `SynchronizationContext` and posts the continuation to it; `UnitySynchronizationContext` runs posts once per frame. `TaskCompletionSource` completes synchronously by default; the options overloads capture the execution context, which on the main thread copies the synchronization context (CONC-13).
- Evidence: Mono x64 E1, E4 E10-F02 (context continuation per await; `ConfigureAwait(false)` effects on and off the main thread); E1, E4 E10-F04 (`SetResult` inline, `RunContinuationsAsynchronously` defers); E4, E1 F07-F07 (bytes per `TaskCompletionSource` construction: 104 parameterless, 248 with options off the main thread, 848 on it); E3, E4 K04-F15 (book's context-capture advice mapped to `Awaitable`); E4, E1 C02-F28 (ValueTask for mostly synchronous operations, no CPU work before the first await, asynchronous continuations for foreign-thread completions, observed exceptions).
- Conflicts: F07-F07's attribution of the nested-await bytes, settled by Z084-F02 (CONC-13).
- Knowledge target: missing: continuation placement on Unity's main thread is not in knowledge; new file knowledge/span-simd-concurrency/async-costs.md.
- Verify: none.

### CONC-15: Use ValueTask in Unity only for methods that usually complete synchronously, with a non-async fast path; it does not pool
- Class: default (performance)
- Rule: `async ValueTask<T>` saves only the synchronous-completion allocation in Unity (0 B against about 80 B per call on Mono and 97 heap bytes on IL2CPP Master); once it suspends it allocates like `async Task<T>`, because pooled `async ValueTask` builders need C# 10 and are not in 6.6. Put a non-async wrapper in front that checks `IsCompletedSuccessfully` and returns `new ValueTask<T>(result)` directly (163 to 47 ns per call in a Windows x64 Mono player, 107 to 25 ns on IL2CPP Master; 76 to 27 ns in a Mono host outside a player). `Task.FromResult` always allocates in Unity; cache your own completed tasks or use `default`/`new ValueTask<T>(v)`. Await each `ValueTask` once. For a steady-state allocation-free awaitable on the main thread, a pooled `IValueTaskSource<T>` over `ManualResetValueTaskSourceCore<T>` still posts a `Tuple` per captured-context completion; prefer `Awaitable` or UniTask there. Third-party pooled builders (PooledAwait) work at C# 9 off the main thread; ValueTaskSupplement's `WhenAll` allocates per call.
  - Settled (2026-12-19, V12-F03): M02-F07/F08's cases in Windows x64 players (main thread, pinned, i7-5930K), ns and heap bytes per call, Mono / IL2CPP Master: plain `NoInlining` call 1.69 / 1.40 ns, 0 B; `async ValueTask<int>` awaiting a completed `ValueTask<int>` 163 / 107 ns, 0 B; non-async `IsCompletedSuccessfully` wrapper 46.9 / 24.6 ns, 0 B; `async Task<int>` with a result outside the cache 324 / 292 ns, 79.5 / 96.7 B; with results 0-7 (cached tasks) 143 / 118 ns, 0 B; `Task.FromResult(x)` 179 / 198 ns, 79.5 / 96.7 B (E5). M02's 76, 27 and 5 ns came from a Mono host outside a player; in the Mono player the async paths were 1.6-2.1x slower, and async against the wrapper was 3.5x on Mono and 4.3x on IL2CPP. IL2CPP's task is 88 B (F07-F06) plus its 16-byte granule. IL2CPP Release not timed.
- Do not apply when: the method usually suspends (use `Awaitable` or UniTask); the result is a cached value (`bool`, small `int`) that `async Task<T>` already returns without allocating.
- Backends: Mono x64 (measured), IL2CPP (same IL; measured in a Windows x64 IL2CPP Master player, V12-F03; Release not timed), Roslyn at C# 9 with Unity's references; CoreCLR as other-runtime evidence.
- Mechanism: Unity's `Task.FromResult` is a 7-byte IL body that always allocates; only the async builders consult `AsyncTaskCache`. netstandard 2.1 restricts `[AsyncMethodBuilder]` to types, so method-level pooled builders fail with CS0592 (a shadowing internal attribute makes it compile at C# 10, which Unity does not use). `ManualResetValueTaskSourceCore<T>` is the .NET Core 3.0 code, which posts captured-context completions with a new `Tuple`. Async streams compile, with a class state machine per iterator call.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Mono, IL2CPP; CoreCLR post | E1, E2, E4 | E10-F01 | `ValueTask<T>` saves only the synchronous-completion allocation in Unity |
| Mono x64 host outside a player | E5, E2 | M02-F07 | awaiting a completed `ValueTask<int>`: 76 ns, 0 B; `async Task<int>`: 207 ns, about 80 B |
| Mono x64 host outside a player | E5, E2 | M02-F08 | non-async `IsCompletedSuccessfully` wrapper: 76 to 27 ns per call; a plain synchronous call 5 ns |
| Mono x64 and IL2CPP Master, Windows x64 players | E5 | V12-F03 | `async ValueTask<int>` completing synchronously 163 / 107 ns, 0 B; the wrapper 47 / 25 ns; `async Task<int>` with an uncached result 80 / 97 B |
| Mono, IL2CPP; CoreCLR (.NET 6) | E4, E1, E2 | E04-F13 | `Task.FromResult` always allocates; pooled builders need C# 10; C# 9 routes |
| CoreCLR (.NET 8) vs Unity | E2, E1 | E06-F08 | cached zero-valued results and a smaller async box exist only on CoreCLR |
| Mono, IL2CPP | E1, E2, E4 | E10-F03 | Unity's `ManualResetValueTaskSourceCore<T>` posts each captured-context completion with a new `Tuple` |
| Roslyn with netstandard 2.1 | E4 | A14-F18 | method-level `[AsyncMethodBuilder]` is blocked (CS0592) |
| Roslyn with Unity's references | E4 | A14-F13 | async streams compile; each iterator call allocates a class state machine |
| PooledAwait 1.0.49 on 6.6 | E4, E1 | Z484-F04 | `async PooledValueTask<T>` suspends for 0 B off the main thread; type-level builders compile at C# 9 |
| ValueTaskSupplement 1.1.0 on 6.6 | E4, E1 | Z484-F05 | `ValueTaskEx.WhenAll` over two pending tasks adds 368 B per call |

- Also relevant: A11-F04 (homed in unity-compat) for `ValueTask` without `CompletedTask`/`FromResult`; A02-F10 (homed in unity-compat) for the missing pooling builder; Z084-F07 (homed in allocation-gc).
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/concurrency-async.md:22-23 (missing condition: in Unity the saving is the synchronous path only and suspending calls allocate like `Task`; fixes.md: concurrency-async.md L22, player figures from V12-F03); knowledge/span-simd-concurrency/concurrency-async.md:24-25 (missing condition: "in Unity just use UniTask/Awaitable" holds, but a hand-written `IValueTaskSource` over Unity's `ManualResetValueTaskSourceCore<T>` posts a `Tuple` per main-thread completion; fixes.md: concurrency-async.md L24, `Awaitable` figures from V12-F04); new file knowledge/span-simd-concurrency/async-costs.md.
- Verify: M02-F07 and M02-F08 are Mono-only timings on the test machine; IL2CPP was not timed.
- Verify result (2026-12-17, class C): probe to build: managed player (Mono + IL2CPP Windows x64 Release) M02-F07 and M02-F08 cases (`async ValueTask<T>` sync completion, non-async fast path, `Task.FromResult`) timed with medians and bytes on IL2CPP; changes: CONC-15 Backends line, the 76 to 27 ns and 0 B against 80 B figures if IL2CPP differs.
- Verify result (2026-12-19, class C probed): holds on both backends, with player figures: synchronous `async ValueTask<int>` 0 B against `async Task<int>` 80 B (Mono) or 97 B (IL2CPP Master) per call; the non-async wrapper cuts 163 to 47 ns in a Mono player and 107 to 25 ns on IL2CPP Master (M02's 76 to 27 ns came from a Mono host outside a player); `Task.FromResult` 80 and 97 B. The Rule's "76 to 27 ns per call on Mono" can give the player figures; Backends can say IL2CPP measured (V12-F03, E5).

### CONC-16: Await each Awaitable exactly once and know what its pooling does not cover
- Class: hard (correctness: single await); default (performance)
- Rule: `Awaitable` instances and their state-machine boxes are pooled, so never await one twice or keep it after completion (use a `Task` wrapper or `AsUniTask` for `WhenAll`, `WhenAny` or several awaits). Suspending `async Awaitable` calls cost 0 B per call in steady state, but: a synchronously completing call costs several hundred ns (two pool rents; 520-580 ns on Mono and 740-900 ns on IL2CPP Master in Windows x64 players, against 100-131 ns for a synchronous `async Task`); a dropped result costs 104 B of objects (114 heap bytes on both backends, 137-140 if the call suspended); `BackgroundThreadAsync()` is not pooled (a `Task.Run` with a main-thread context copy, 816 B of objects per switch on Mono x64; a round trip costs 1,085 heap bytes on Mono and 1,028 on IL2CPP Master including the pool thread; `MainThreadAsync()` back adds about 0 B); cancelling pending `NextFrameAsync`/`EndOfFrameAsync` awaits scans the frame queue per cancel; and the main-thread context drains its queue with `RemoveAt(0)`, so thousands of continuations posted in one frame cost quadratic time.
  - Settled (2026-12-19, V12-F04): Windows x64 players (i7-5930K), ns and heap bytes per call, Mono / IL2CPP Master, main thread, pinned: a suspending `async Awaitable` awaited in a loop by an `async Awaitable` 913 / 1,332 ns, 0 / 0 B (by an `async Task` 1,073 / 1,473 ns, 0 B); suspending with the result dropped 712 / 866 ns, 140 / 137 B (117-146 B across runs); synchronous `async Awaitable` with `GetAwaiter().GetResult()` 522 / 832 ns, 0 B; synchronous `async Awaitable<int>` 581 / 901 ns, 0 B; synchronous with the result dropped 528 / 741 ns, 114 / 114 B; `await Awaitable.MainThreadAsync()` on the main thread 579 / 856 ns, 0 B; synchronous `async Task` 131 / 99.9 ns, 0 B. Unpinned, over frames: a `BackgroundThreadAsync` + `MainThreadAsync` round trip 1,085 / 1,028 B (all threads; about one frame each, 36.6 / 47.9 µs in batch mode with no frame cap), the same as `Task.Run` from the main thread including the pool thread (1,099 / 1,033 B, V12-F02), so `MainThreadAsync()` back adds about nothing (E5). The 104 B and 816 B are object sizes (F07-F08, Z084-F03); heap bytes include the allocator's rounding. IL2CPP Release not measured.
- Do not apply when: the code needs `WhenAll`/`WhenAny`, frame-count delays or PlayerLoop timing choice (UniTask, CONC-18); the switch to a background thread happens once per load or request (816 B of objects, about 1.0-1.1 kB of heap per round trip, does not matter there).
- Backends: Mono x64 (measured), IL2CPP (same CoreModule IL; measured in a Windows x64 IL2CPP Master player, V12-F04; Release not measured); UnityCsReference 6000.6.11f1.
- Mechanism: each `Awaitable` call rents a box and an `Awaitable` from thread-local `ObjectPool`s (capacity 10, up to 10,000 per thread and state-machine type) and returns them after the await. `BackgroundThreadAwaitable.OnCompleted` calls `Task.Run(continuation)`, which copies the main-thread execution context (CONC-13). IL2CPP runs the same CoreModule IL and was slower on the pool path in V12-F04. `Awaitable.Cancel` on a managed frame awaitable runs a capturing `List.RemoveAll` over the pending queue and completes with a new `OperationCanceledException`. `UnitySynchronizationContext.Exec` takes element 0 and removes it in a loop; its lists never shrink, and a throwing item defers the rest.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Manual 6.6 | E1 | A01-F26 | `Awaitable` is pooled; awaiting twice is undefined; continuations run synchronously on completion |
| Manual, CoreModule IL | E1, E4 | A09-F18 | pooled instances and state machines, single await, pool limits |
| Mono x64, main thread | E4, E1 | F07-F08 | per-call bytes by return type: `Awaitable` removes 480 B per suspending call; dropped result 104 B; synchronous path several hundred ns |
| Mono x64 | E4 | Z084-F03 | `BackgroundThreadAsync` round trip 816 B; `MainThreadAsync` 0 B |
| Mono, IL2CPP (same IL) | E4, E1 | Z484-F02 | cancelling n pending frame awaits costs O(n) each, 152 B plus an exception per cancel |
| Mono x64 | E4 | F07-F09 | `UnitySynchronizationContext` drains with `RemoveAt(0)`; per-item cost grows with items posted in one frame |
| Mono x64 and IL2CPP Master, Windows x64 players | E5 | V12-F04 | heap bytes: suspending `async Awaitable` 0 B on both; synchronous call 520-580 ns (Mono) and 740-900 ns (IL2CPP); dropped result 114 B (137-140 B if it suspended); `BackgroundThreadAsync` round trip 1,085 / 1,028 B, `MainThreadAsync` back about 0 |

- Also relevant: Z484-F01 (CONC-17) for `NextFrameAsync` cost and the 48 B per cancellable await; J06-F09 (CONC-18) for the Awaitable and UniTask comparison.
- Conflicts: J06-F08 (CONC-18) groups `BackgroundThreadAsync` with pooled awaitables vs Z084-F03: settled by measurement, it is not pooled (816 B per switch; in Mono and IL2CPP Master players 1,028-1,085 heap bytes per round trip, V12-F04).
- Knowledge target: knowledge/gc-allocation/coroutines-async.md:9-10 (contradicts for `BackgroundThreadAsync`; fixes.md: coroutines-async.md L9 and L10 already carry Z484-F01, Z484-F02, Z084-F03; applied in PR #31, now L11 and L23 at origin/main 1fb7df3, fixes.md: coroutines-async.md L23, IL2CPP measured, V12-F04); knowledge/gc-allocation/coroutines-async.md:L— and coroutine-cost-lifetime.md:L— (missing: single-await rule; fixes.md gap entries are unverified, now backed by A01-F26 and A09-F18); knowledge/zero-gc/library-selection.md:6 (fixes.md: library-selection.md L6 already has it; applied in PR #36 as library-selection-costs.md L6, fixes.md: library-selection-costs.md L6, V12-F04); knowledge/jobs-burst-dots/main-thread-scheduling.md:18 (missing condition: `BackgroundThreadAsync` costs 816 B per switch from the main thread; in fixes.md's L18 entry, applied in PR #35, now L21 at origin/main 1fb7df3, fixes.md: main-thread-scheduling.md L21, about 1.0-1.1 kB per round trip on both backends, V12-F04).
- Verify: IL2CPP byte counts for `Awaitable` were not measured in a player.
- Verify result (2026-12-17, class C): probe to build: managed player (Mono + IL2CPP Windows x64 Release) per-call bytes of `async Awaitable` (suspending, sync, dropped result, `BackgroundThreadAsync`, `MainThreadAsync`) on IL2CPP; changes: CONC-16 Backends line and the 104 B, 816 B and 0 B figures if IL2CPP differs.
- Verify result (2026-12-19, class C probed): holds on IL2CPP Master, in heap bytes: suspending `async Awaitable` 0 B on both backends; a synchronous call 520-580 ns on Mono and 830-900 ns on IL2CPP (async `Task` 100-131 ns); a dropped result 114 B (137-140 B when it suspended) on both; a `BackgroundThreadAsync` round trip 1,085 B on Mono and 1,028 B on IL2CPP including the pool thread, `MainThreadAsync` back about 0. The Rule's 104 B and 816 B object sizes are 114 B and 1,028-1,085 heap bytes in players; Backends "IL2CPP (not measured)" becomes measured (V12-F04, E5).

### CONC-17: Pick per-frame waits by measured cost, and use one manager loop for thousands of waiters
- Class: default (performance)
- Rule: For thousands of objects waiting one frame, one manager loop (a `MonoBehaviour.Update` or a PlayerLoop system iterating a plain list) beats per-object awaits. Among awaits, in 6.6 players `UniTask.Yield` is the cheapest next-frame wait (172 ns Mono, 320 ns IL2CPP per await in a release player on the test machine); `UniTask.NextFrame`/`DelayFrame(1)` and a coroutine `yield return null` cost about the same (750-920 ns); `Awaitable.NextFrameAsync` costs 2-5 times a coroutine yield (1,641 ns Mono, 3,766 ns IL2CPP). A cancellable token adds 48 B per `Awaitable` frame await. If UniTask is used only from `Update`, inject the `Minimum` PlayerLoop timings at startup: all 33 systems cost 10 µs (IL2CPP) to 20-26 µs (Mono) per idle frame, the `Minimum` set 2-3 µs.
- Do not apply when: a few dozen waits per frame (the differences are below a microsecond each); `NextFrame` semantics are required (`Yield` can resume within the same frame if called before its timing's system runs).
- Backends: Mono and IL2CPP release players (Haswell-E, Windows 10), UniTask 2.5.11, R3; 6.6 default player loop.
- Mechanism: `NextFrameAsync` appends to a managed double-buffered list that the engine swaps once per frame, about 1.2-1.6 µs of managed work per await; UniTask's `Yield` uses a continuation queue in a PlayerLoop system; each injected PlayerLoop system costs a native-to-managed call per frame even when empty. Coroutines resume in `ScriptRunDelayedDynamicFrameRate`, one of 144 systems in 6.6's default loop.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Mono, IL2CPP release players | E5 | J06-F23 | 10,000 loops awaiting once per frame: ns per await for `Yield`, `NextFrame`, `DelayFrame`, `Delay(1)`, `NextFrameAsync`, `yield return null`; 0 B per frame for all |
| Mono (UnityCsReference, CoreModule IL) | E4, E1 | Z484-F01 | `NextFrameAsync`/`EndOfFrameAsync` are managed queues, 1.2-1.6 µs per await on Mono; a token adds 48 B per await |
| UniTask 2.5.11 | E1 | J06-F07 | up to 33 injected PlayerLoop systems run every frame even when idle; delay promises read engine time per item |
| Mono, IL2CPP release players | E5 | J06-F25 | idle cost: 20-26 µs (Mono), about 10 µs (IL2CPP) with 33 systems; 2-3 µs with `Minimum` |
| R3 | E1 | J06-F12 | one PlayerLoop system per timing that reads the frame count once; timers allocated per use |
| 6.6 player loop | E4 | Z094-F06 | 144 systems in 8 phases; coroutines resume in `ScriptRunDelayedDynamicFrameRate` |

- Conflicts: A09-F18 (CONC-16; "Awaitable usually cheaper than iterator coroutines") vs J06-F23: settled for per-frame waits by the E5 player measurement, `NextFrameAsync` costs 2-5 times a coroutine yield.
- Knowledge target: knowledge/gc-allocation/coroutines-async.md:14 (contradicts; fixes.md: coroutines-async.md L14 already corrects it with J06-F23, J06-F24); knowledge/unity-api/event-function-cost.md:13 (extends: idle cost of injected PlayerLoop systems); knowledge/zero-gc/library-selection.md:5 (fixes.md: library-selection.md L5 already adds J06-F25).
- Verify: one test machine; times vary by tens of percent between runs, so keep ratios, not absolute values, in knowledge.
- Verify result (2026-12-17, class C, deferred): no rule change (the line itself says keep ratios and the rule cites ratios; a rerun moves absolute values by tens of percent only).

### CONC-18: With UniTask, await every task once, keep cancellation exception-free, and know which combinators and bridges allocate
- Class: default (performance); hard (correctness: thread after inline completion)
- Rule: Await every `UniTask` once or call `.Forget()`: a dropped result costs 240 B per call on Mono and 376 B on IL2CPP in players. Treat expected cancellation with `SuppressCancellationThrow` (or check the token and return): with `try/catch` a cancelled await costs 288-368 B and 6.4 µs (Mono) to 15.4 µs (IL2CPP); with `SuppressCancellationThrow` about 300 B and 1.3 µs. Poll `IsCancellationRequested` in frame-driven loops instead of registering (0 B; `RegisterWithoutCaptureExecutionContext` 48 B; the BCL `Register` 720 B on the main thread). UniTask completion sources resume the awaiting method inline on the completing thread, so call `UniTask.SwitchToMainThread` before touching engine objects; `SwitchToThreadPool` costs 48 B per switch. `WhenAll` (72 B for two) and `WhenAny` (72 B for two, 128 B through `params`) allocate a promise per call, and `WhenAny` never cancels the losers: pass a linked token and cancel them. Use async LINQ for event streams built once, not for in-memory data (about 600 B per enumeration of a three-operator chain, about 120 ns per element per layer on Mono). Await a `JobHandle` through `ToUniTask(PlayerLoopTiming.X)` for the one phase where the result is needed. Choose UniTask or `Awaitable` per call site: UniTask's synchronous path is 40 ns (Mono) and 31 ns (IL2CPP) in players, `Awaitable`'s several hundred ns.
- Do not apply when: the code must stay dependency-free (use `Awaitable`, CONC-16); the code is Burst-compiled (UniTask, R3 and ZLogger cannot run in Burst).
- Backends: Mono and IL2CPP release and Development players (Haswell-E), Editor host; UniTask 2.5.11.
- Mechanism: `AsyncUniTaskMethodBuilder` copies the struct state machine into a per-type pooled runner on first suspension and calls `MoveNext` directly (no `ExecutionContext` switch); the runner returns to the pool when awaited, and on IL2CPP only at the end of the frame (so a dropped result costs more there). `UniTaskCompletionSourceCore` completes inline with no context capture. Combinators and async LINQ enumerators are classes allocated per call or per enumeration.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Editor host, main-thread context | E4 | J06-F01 | suspending `async UniTask` 0 B per call where `async Task` allocates 480 B; dropped result 240 B |
| UniTask source, C# 9 | E1, E4 | J06-F02 | per-type pooled runner; type-level builder attribute accepted at C# 9; IL2CPP returns runners at frame end |
| Editor host | E4, E1 | J06-F04 | completion source plus await 0 B against 448 B for `TaskCompletionSource` plus `async Task`; inline completion |
| Editor host | E4, E1 | J06-F05 | cancellation: polling free, registration 48 B (720 B BCL on main thread), every cancellation allocates an exception |
| Editor host | E1, E4 | J06-F08 | `SwitchToThreadPool` 48 B per switch; back to the main thread a free enqueue |
| Editor host | E4, E1 | J06-F09 | UniTask against `Awaitable`: synchronous path, pool limits, dropped results, `WhenAll` |
| Mono, IL2CPP players | E5 | J06-F22 | player byte counts and times for the core paths, dropped result 240 / 376 B, cancellation with and without exceptions, `WhenAll` 72 B |
| Mono | E4, E1 | J06-F31 | async LINQ: about 600 B per enumeration, about 120 ns per element per operator layer |
| UniTask source | E4, E1 | J06-F32 | `WhenAny` allocates a non-pooled promise per call and never cancels the losers |
| UniTask, R3, ZLogger | E1, E4 | J06-F33 | none run in Burst; `await JobHandle` allocates a promise per await and polls in five PlayerLoop phases |

- Also relevant: J06-F03 (homed in allocation-gc) for UniTask's unbounded pools; J06-F19 (homed in unity-compat) for the IL2CPP deferred runner return; J06-F34 (homed in allocation-gc) for incremental GC in player timings.
- Conflicts: none (J06-F08's grouping of `BackgroundThreadAsync` is settled in CONC-16).
- Knowledge target: knowledge/zero-gc/library-selection.md:5 (fixes.md: library-selection.md L5 already carries J06-F01, J06-F22); knowledge/gc-allocation/coroutines-async.md:12-13 (fixes.md: coroutines-async.md L12 missing-condition entry already carries J06-F01, J06-F05, J06-F22); missing: `WhenAny` losers, async LINQ, `await JobHandle`; new file knowledge/span-simd-concurrency/async-costs.md.
- Verify: player times are single runs per backend on the test machine; keep ratios.
- Verify result (2026-12-17, class C, deferred): no rule change (the rule keeps ratios; more runs would narrow spread, not change a rule).

### CONC-19: Never use System.Threading.Timer, Task.Delay or CancelAfter for game timing; create token sources per owner and register once
- Class: default (performance); hard (correctness: `Task.Delay` and threading timers do not follow `Time.timeScale` and do not work on Web)
- Rule: Drive game timers from the main loop (a min-heap or timing wheel advanced in `Update`), `Awaitable.WaitForSecondsAsync`, coroutines, or UniTask delays and `TimeoutController`; never `System.Threading.Timer`, `Task.Delay` or `CancellationTokenSource.CancelAfter`. Create token sources per long-lived owner (`destroyCancellationToken` already is one per behaviour), register once per long-lived operation, on the main thread inside `ExecutionContext.SuppressFlow()` when nothing must flow, and poll `IsCancellationRequested` in per-frame code. Keep the number of live registrations on one source small, and do not cancel thousands of pending waits through one token (each cancellation of a pending `Awaitable.WaitForSecondsAsync` costs time linear in the pending count). For timeout arithmetic use `Stopwatch.GetTimestamp()` (`Environment.TickCount64` is missing) or wrap-safe `TickCount` differences. Never process tasks in completion order with repeated `Task.WhenAny` over a shrinking list; give each task one continuation that enqueues it.
- Do not apply when: a single timer or registration per session (load-time timeouts, an application-lifetime token).
- Backends: Mono x64 (measured), Mono and IL2CPP release players (long waits), UniTask 2.5.11; CoreCLR as other-runtime evidence.
- Mechanism: Unity's `Timer` is the pre-2.1 design: one global lock, and every firing re-sorts every live timer and allocates about 650 B on the scheduler thread; a timer due in 1 ms is serviced by spinning, longer ones round up to the OS wait period (about 16 ms at the default Windows timer resolution). Unity's `CancellationTokenSource` is the pre-2.1 lock-free design: each `Register` allocates a callback object and captures the execution context, a source's first registration allocates tables, and registration cost grows with the live registrations under FIFO churn. The token-passing `Register` overload, `TryReset` and `Task.WhenEach` are absent.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Unity source; CoreCLR 2.1 | E2, E1, E4 | E01-F07 | Unity's `Timer` runs every timer through one lock and re-sorts the list |
| Mono x64 (Windows default timer period) | E4, E2 | Z084-F04 | `Task.Delay(1)` 1.03 ms by busy-spinning (four loops used 114% of a core); 2-16 ms delays about 16 ms; a due timer took 23.8 ms with 10,000 live timers and 302 ms with 200,000 |
| Unity source; CoreCLR 2.1 | E2, E1, E4 | E01-F08 | every `Register` allocates a callback object; first registration per slot allocates arrays |
| Mono x64 | E4, E1 | Z084-F05 | 64 B per source, 120 B per registration (720 B on the main thread), 272 B tables on first registration, 136 B per linked source |
| Mono x64 | E4, E1 | Z484-F03 | registration under FIFO churn: 0.5 µs with a few live, 3 µs with 1,000, 18 µs with 10,000, 82 µs with 30,000 |
| UniTask 2.5.11 | E1, E4 | J06-F06 | `CancelAfter` uses the threading timer; `CancelAfterSlim` allocates a PlayerLoop timer per call; `TimeoutController` reuses its source |
| Mono, IL2CPP release players | E5, E1 | J06-F24 | 100,000 one-hour waits: pending `UniTask.Delay` 49 / 36 ns per frame; `Awaitable.WaitForSecondsAsync` and coroutines no per-frame cost; cancelling them through one token cost 1.0-2.5 ms per cancellation at 100,000 pending |
| Mono, IL2CPP | E4, E1 | C02-F19 | `TickCount64` and `Stopwatch.GetElapsedTime` missing; `Stopwatch.GetTimestamp` present |
| CoreCLR (.NET 6) vs Unity | E2, E4 | E04-F14 | token-passing `Register`, `TryReset` and `Interlocked.And`/`Or` intrinsics missing; reuse uncancelled sources by owner |
| CoreCLR (.NET 9) | E2 | E07-F19 | a `WhenAny` loop is O(N²) (1,000 tasks: 20.1 ms and 4.2 MB against 0.10 ms with `WhenEach`); `WhenEach` absent in 6.6 |
| CoreCLR (Toub 2012) | E2 | E10-F05 | the completion-bucket combinator replaces the quadratic `WhenAny` loop |

- Also relevant: M05-F08 (homed in allocation-gc) for undisposed timers; J06-F13 (homed in unity-compat) for R3's registration shims; A01-F27 (homed in unity-compat): on Web, `Timer` never fires and token timeouts do not work.
- Conflicts: none.
- Knowledge target: knowledge/unity-api/antipatterns-b18-b20.md:5 (extends: `Task.Delay(1)` busy-spins and longer delays round up to the OS timer period; not in fixes.md, whose L5 entry covers only the async void exception); knowledge/unity-api/code-hygiene.md:25 (missing condition: a token passed to many pending frame or time waits makes mass cancellation O(n²) and adds 48 B per `Awaitable` frame await; not in fixes.md); fixes.md gap "ConcurrentDictionary and timer costs" (fixes.md L2034-2036) already lists Z084-F04; knowledge/gc-allocation/coroutines-async.md:9 (fixes.md: coroutines-async.md L9 already carries Z484-F03, J06-F24); new file knowledge/span-simd-concurrency/async-costs.md.
- Verify: the 16 ms rounding depends on the Windows timer resolution at run time (another process can lower it); other platforms were not measured.
- Verify result (2026-12-17, class D): hardware-limited (non-Windows timer behaviour, and timer resolution another process can change at run time); the rule states the Windows condition and the limit (Z084-F04 measured on Mono x64 with the Windows default timer period, E4).

### CONC-20: Never block thread-pool threads; give long-blocking work a dedicated Thread and small recurring work to jobs
- Class: default (performance); hard (correctness: blocked pool work can stall every Task and timer for seconds)
- Rule: Do not block thread-pool threads with synchronous I/O, `Task.Wait`/`.Result`, `Thread.Sleep` or waits on the main thread. Give long-blocking work (network, audio, file I/O, logging) a dedicated `new Thread`; run small recurring compute in jobs, not as one `Task` per unit (in 6.6 Windows x64 players 1,000 `Task.Run` units took 4-8x as long as 1,000 managed jobs one by one, 17-36x as a batch and 12-21x as a dependency chain, and each task started from the main thread allocated about 1.1 kB where a job allocated 0 B).
  - Settled (2026-12-19, V12-F05): main thread, unpinned (12 logical CPUs, 11 job worker threads, thread-pool minimum 12 worker threads), i7-5930K; units: a managed `IJob` (no Burst) incrementing one `NativeArray<int>` element, or a cached `Action` doing `Interlocked.Increment`; ns and heap bytes per unit over 1,000 units, Mono / IL2CPP Master: job scheduled and completed one at a time 5,063 / 3,390 ns, 0 B; `Task.Run(a).Wait()` one at a time 20,822 / 26,890 ns, 1,153 / 1,077 B (4.1x / 7.9x; no unit ran inline on the main thread); 1,000 jobs then `ScheduleBatchedJobs` and `CompleteAll` 509 / 308 ns, 0 B; 1,000 `Task.Run` and a spin on the counter 8,838 / 11,192 ns, 1,100 / 1,034 B (17x / 36x); a chain of 1,000 dependent jobs 905 / 439 ns, 0 B; a chain of 1,000 tasks (`ContinueWith`) 10,669 / 9,030 ns, 1,134 / 1,070 B (12x / 21x); one `IJobParallelFor` over 1,000 with batch size 1 12.8 / 9.45 ns, batch 64 6.30 / 4.66 ns (E5). K07-F15's 2.8-4x (IL2CPP 2018 macOS) understates this. With flow suppressed the per-task bytes drop to about 240 B (V12-F02). Burst jobs and IL2CPP Release not measured.
- Do not apply when: the work is short, non-blocking and occasional (a load-time `Task.Run` is fine; mind CONC-13's context copy).
- Backends: Mono and IL2CPP (both use Mono's native worker pool); `Task` against job dispatch measured in 6.6 Windows x64 Mono and IL2CPP Master players with managed jobs (V12-F05; Burst jobs and IL2CPP Release not measured); CoreCLR as other-runtime evidence.
- Mechanism: Unity's pool sizes its minimum to every core, ignores the job workers it competes with, and injects a thread only after 500 ms without progress (longer under CPU load); .NET 6's blocking detection, which injects threads quickly while workers block on a task, is absent. Per-unit dispatch through `Task` costs more than through jobs: each `Task` from the main thread copies the execution context with a new `UnitySynchronizationContext` (CONC-13) and goes through a pool work item, while a job is a struct handed to the native scheduler; thread wake-up latency dominates the one-by-one cases on both (V12-F05).
- Evidence: Mono and IL2CPP E1, E4, E0 D14-F04 (pool sizing, no awareness of job workers, 0.5 s injection); CoreCLR (.NET 6) vs Unity E2, E1, E4 E04-F12 (blocking detection and pause normalization absent; blocked pool threads stall for seconds); Mono and IL2CPP Master E5 V12-F05 (6.6 Windows x64 players: 1,000 `Task.Run` units 4-8x one by one, 17-36x as a batch and 12-21x as a chain against 1,000 managed jobs; about 1.1 kB per task from the main thread, 0 B per job); IL2CPP 2018 macOS E3 K07-F15 (1000 empty `Task`s took 2.8-4x as long as 1000 empty jobs; superseded for 6.6 by V12-F05).
- Also relevant: Z555-F07 (CONC-11) for long-running consumers on dedicated threads; A01-F27 (homed in unity-compat): `Task.Run` hangs the Web player.
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/main-thread-scheduling.md:18 (extends; fixes.md: main-thread-scheduling.md L18 "thread-pool work competes with the job worker threads" is unverified, now backed by D14-F04; its Web entry gains A01-F27; now L20-21 at origin/main 1fb7df3, fixes.md: main-thread-scheduling.md L21, the measured `Task`-against-jobs ratios, V12-F05); knowledge/span-simd-concurrency/concurrency-async.md:30 (agrees: prefer the Job System over own threads for CPU-bound work; extends: dedicated threads for blocking work, as job-system.md:36 already says for I/O).
- Verify: K07-F15's ratio is 2018 IL2CPP on an i7-6820HQ; not rerun on 6.6.
- Verify result (2026-12-17, class C): probe to build: managed player (Mono + IL2CPP Windows x64 Release) 1000 empty `Task.Run` units against 1000 empty jobs, medians; changes: CONC-20 Evidence ratio (2.8-4x, IL2CPP 2018 macOS) and its Backends line ("historical dispatch timing"); no newer finding times Task dispatch against jobs.
- Verify result (2026-12-19, class C probed): rerun in 6.6 Windows x64 players (i7-5930K, unpinned, 12 logical CPUs, 11 job workers; managed jobs, no Burst): 1,000 `Task.Run` units take 4.1x (Mono) and 7.9x (IL2CPP Master) as long as 1,000 jobs one by one, 17x and 36x as a batch, 12x and 21x as a dependency chain, and each task started from the main thread allocates about 1,030-1,150 B where jobs allocate 0. Evidence's 2.8-4x (IL2CPP 2018 macOS) becomes these 6.6 ratios; Backends drops "historical dispatch timing" (V12-F05, E5).

### CONC-21: Do not use Parallel.For, PLINQ or ParallelHelper for per-frame game work; use parallel jobs
- Class: default (performance); hard (correctness: iterations that wait on each other, main-thread-only calls inside the body)
- Rule: Data-parallel game code belongs in `IJobParallelFor`/`IJobFor.ScheduleParallel` with Burst. `Parallel.For`/`ForEach` and CommunityToolkit's `ParallelHelper` run part of the loop on the calling thread (so from the main thread they block the frame, and main-thread-only calls in the body succeed or fail depending on which thread runs that iteration), allocate per call, compete with the job workers and hang on Web. In any parallel body, iterations must never wait on each other, and "thread-safe" calls inside (locks, logging) serialize the loop.
- Do not apply when: managed-only tools, editor code or load-time work with coarse, CPU-heavy items that cannot be jobs (then use the `localInit`/`localFinally` overloads and measure).
- Backends: Mono and IL2CPP (`ParallelHelper` measured on both, Haswell-E 6 cores, 12 threads); .NET Framework patterns mapped.
- Mechanism: the calling thread always participates in a `Parallel` loop; replicas are tasks on the .NET pool, which sizes itself to every core regardless of the job workers (CONC-20). `ParallelHelper` allocates about 5 KB per call (measured); its internals were not read.
- Evidence: Mono and IL2CPP E1, E4, E0 D14-F05 (calling thread participates, per-call allocation, competition with job workers, Web hang); E1 D14-F06 (iterations must never wait on each other; thread-safe calls serialize, logging included); Mono and IL2CPP E5, E1 J09-F09 (filling 65,536 ints: `ParallelHelper.For` 1.9-3.6 ms per call on Mono and 0.10-0.12 ms on IL2CPP against 65-69 µs for a plain loop; 4.5-5.3 KB per call); E2, E1, E4, E0 Z083-F03 (Toub's 2010 patterns mapped: which carry over to jobs, which only to tasks, which are wrong in Unity).
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/concurrency-async.md:14-19 (contradicts for Unity game code; fixes.md: concurrency-async.md L14 already carries D14-F05; add J09-F09 and Z083-F03, and note that L18-19's `Partitioner` granularity advice applies only to managed tools); knowledge/memory-layout/false-sharing.md:8 (the example uses `Parallel.For`; the false-sharing point stands, but a job example would match this rule).
- Verify: `Parallel.For` itself was not timed on 6.6 (only `ParallelHelper`).
- Verify result (2026-12-17, class C, deferred): no rule change (the rule bans `Parallel.For` for per-frame work on structural grounds, the calling thread participates, per-call allocation and pool competition from D14-F05; `ParallelHelper` timings J09-F09 already show the cost; a `Parallel.For` timing would not lift the ban).

### CONC-22: Schedule jobs early and flush the batch, complete late, never rely on preemption, and size batches above the wake-up cost
- Class: default (performance)
- Rule: Schedule as early as possible and call `JobHandle.ScheduleBatchedJobs()` when the main thread will not wait on the jobs right away (in 6.6 `Schedule` only queues locally until a flush or a `Complete`). Complete as late as possible, and pass a dependency instead of completing one job to schedule the next. Jobs are never preempted by the job scheduler: split long jobs, and isolate the non-parallel part in its own single-threaded job. Give parallel jobs enough batches for load balancing (Apple: at least three work items per core, assigned dynamically) while keeping each batch clearly longer than waking a core (a few microseconds); for small work, `Run()` or a direct Burst call beats `ScheduleParallel` plus `Complete` (0.8-1 µs against 4.9 µs for a 40 KB copy). Split jobs by the data they touch so fewer jobs conflict. On iOS and macOS, `Complete` spins with `sched_yield` for up to 300 µs before sleeping and job workers use raw `SCHED_RR` priorities without QoS; C# code cannot change either, so avoid chains of tiny dependent jobs there.
- Do not apply when: the work is a single small computation (a plain loop or a direct Burst call); the result is needed immediately and nothing else can run meanwhile.
- Backends: Manual and ScriptReference 6.6, Entities docs, Burst jobs (2022.3 measurement), iOS and macOS runtime (Unity binaries and Apple documents); OpenMP as other-runtime evidence.
- Mechanism: the native scheduler splits an `IJobParallelFor` range into batches, one native job per core, with idle workers stealing half of another's remaining batches; waking workers is expensive, so scheduling is batched until a flush. The main thread may run jobs while it waits in `Complete`. Per-batch and wake-up costs dominate small jobs.
- Evidence:

| Backend | Level | IDs | What it shows |
| --- | --- | --- | --- |
| Manual 6.6 | E1 | A01-F32 | batch stealing, no preemption, jobs on the main thread during `Complete`, batch-count trade-off |
| ScriptReference 6.6 | E0, E1 | B13-F18 | schedule early, complete late; jobs wait for `ScheduleBatchedJobs` |
| Entities docs | E0, E1 | B13-F19 | split jobs by data to reduce conflicts; dependency over `Complete` |
| Entities docs | E0, E1 | B13-F22 | isolate the non-parallel part; parallel is not always faster |
| Burst jobs, 2022.3 Development player | E3 | K10-F05 | 10k-float copy: direct Burst call 0.8 µs, `IJob.Run` 1 µs, `ScheduleParallel` plus `Complete` 4.9 µs |
| OpenMP (C++) | E2, E1, E3 | I16-F06 | static contiguous chunks need no coordination; dynamic assignment balances skew at a per-chunk cost |
| iOS runtime | E1, E4 | Z163-F02 | job workers use `SCHED_RR` with raw priority, no QoS API; P/E placement follows priority and QoS |
| Apple tuning page, iOS and macOS runtime | E1, E4 | Z680-F06 | never spin or yield while waiting; three or more work items per core; Unity's `Complete` spins with `sched_yield` up to 300 µs |
| Apple tech talk | E2, E1 | G14-F07 | work items of a few microseconds cost about as much as waking a core; busy waiting and yield hurt |
| Burst and jobs | E0, E4 | B13-F13 | use all cores with jobs and SIMD per core with Burst |

- Also relevant: A01-F33, A01-F34 (homed in burst-jobs) for further Manual job facts; B13-F14 (homed in burst-jobs) for the Burst speed-up rule of thumb.
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/job-system.md:25 (fixes.md: job-system.md L25 batch-count entry is unverified; A01-F32, K10-F05, G14-F07 and Z680-F06 now back it); knowledge/jobs-burst-dots/job-system.md:27 and :34 (agrees: complete late; extends: without `ScheduleBatchedJobs` a job scheduled early may not start until `Complete`; fixes.md: job-system.md L34 entry is unverified); knowledge/jobs-burst-dots/job-rules-and-scaling.md:6 (fixes.md: job-rules-and-scaling.md L6 "never preempted" entry is unverified; A01-F32 states no preemption by the scheduler); fixes.md: job-system.md L— gap already lists `ScheduleBatchedJobs`.
- Verify: K10-F05 is a single 2022.3 sample; the iOS spin and priority facts come from binaries and Apple documents, not from a device run (no Apple hardware).
- Verify result (2026-12-17, class C kept (Burst job part) and D (iOS part)): probe to build: Burst job, Windows x64 Release player, 10k-float copy as direct Burst call, `IJob.Run` and `ScheduleParallel` plus `Complete` (medians, 6.6); changes: CONC-22 Rule figures ("0.8-1 µs against 4.9 µs") and the K10-F05 Evidence row (2022.3 Development player); iOS spin and priority facts: hardware-limited (no Apple hardware), the rule states the limit (K10-F05, Z163-F02, Z680-F06, E3/E1/E4).

### CONC-23: Declare read-only access precisely and look for superfluous dependencies and sync points; the safety system only catches missing ones
- Class: default (performance)
- Rule: Mark job inputs `[ReadOnly]` and use `in`/`RefRO`, `GetComponentTypeHandle<T>(true)` and `GetComponentLookup<T>(true)` for data a job or system only reads, so read-read access creates no dependency. Check the Timeline for jobs waiting on jobs whose data they do not touch: in Entities a system inherits dependencies from every system that writes a component type it accesses. On the main thread, use the `IgnoreFilter` variants of query operations on queries with enableable components when disabled entities may be counted (otherwise each call waits for every job writing those types). When one job writes data another reads, record changes in a side buffer and apply it afterwards so both can run together, if profiling shows the overlap pays.
- Do not apply when: the jobs must run in order anyway; most elements change (then a full double buffer is cheaper than a change list).
- Backends: Collections and Entities (Unity 6.6 docs and source), Burst jobs.
- Mechanism: the job safety system reports missing dependencies, never superfluous ones; Entities builds system dependencies per component type and access mode; enabled bits are filter data, so filtered synchronous query operations must complete the jobs that write them.
- Evidence: Entities E0, E4, E1 B13-F17 (superfluous dependencies are not caught; read-read access creates none); Entities E1, E4 B16-F07 (enableable types add sync points; `IgnoreFilter` avoids them); jobs E0, E4 B13-F21 (side buffer so the main data stays read-only; workload-dependent).
- Also relevant: B13-F20 (homed in burst-jobs) for `[ReadOnly]`; B16-F17 (homed in burst-jobs) for `SystemAPI.Query` completing dependencies before the loop.
- Conflicts: none.
- Knowledge target: knowledge/jobs-burst-dots/ecs-systems.md:16 (agrees: "[HARD RULE] Declare access precisely"; extends: superfluous dependencies and enableable sync points); knowledge/jobs-burst-dots/job-system.md:33 (agrees on `[ReadOnly]` and chained dependencies).
- Verify: none.

### CONC-24: Never update shared state per item from parallel workers; combine per-thread or per-batch partials once, and reserve ParallelWriter capacity before scheduling
- Class: hard (correctness: `ParallelWriter` overflow corrupts memory without checks); default (performance)
- Rule: Parallel reductions and counters: give each worker or batch its own partial (a `NativeArray` slot per batch or worker index, padded if written in a loop) and combine once on one thread; for cheap reductions give each worker a contiguous slice (associativity is enough, keep order for non-commutative combines; float addition is not associative). Variable-size output: per-thread buffers (`NativeStream`, `NativeQueue`) plus a prefix sum of the counts for offsets, then one copy pass. `NativeList<T>.ParallelWriter.AddNoResize` takes one shared atomic per element and cannot grow: use it only for sparse output, and reserve capacity before scheduling, because players run without the capacity check and an overflow writes past the buffer. For statistics that need not be exact, an approximate (probabilistic) counter scales where `Interlocked` on one counter does not.
- Do not apply when: contention is low (one `Interlocked.Increment` per job is fine); output order and exactness are not needed and the output is sparse (then `ParallelWriter` is the simple choice).
- Backends: Collections 6.6 (source), Burst jobs; C++ and CoreCLR measurements as other-runtime evidence.
- Mechanism: a lock per update serializes the workers, a shared atomic makes every core fight for one cache line, and per-thread partials touch shared memory once. `ParallelWriter` reserves a slot by an atomic increment of the shared length; the capacity check exists only where the collections checks define is set (the Editor).
- Evidence: Collections E4, E1 B14-F07 (one shared atomic per element, no growth, overflow caught only in checks builds); E2 I02-F16 (associativity suffices; contiguous slices and one combine for cheap reductions); E2 I02-F17 (per-worker buffers plus prefix sum); C++ E2 I16-F07 (a histogram: 3 s sequential, about 40 s with a lock per increment, under 0.8 s with atomics on four cores; per-thread partials avoid both); CoreCLR E1, E2, E4, E0 C10-F09 (exact shared counters do not scale; per-thread or approximate counters do).
- Also relevant: J15-F07 and D14-F18 (homed in memory-layout) for false sharing between per-thread slots and the 64-byte `CacheLineSize`; B14-F14 (homed in algorithms-collections) for `NativeQueue`/`NativeStream` internals; LOOPS-14 for independent accumulators inside one worker; NUMERICS-35 for per-thread random generators.
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/concurrency-async.md:6-7 (agrees: accumulate per thread and merge); knowledge/memory-layout/false-sharing.md:14-15 (agrees); fixes.md: job-system.md L— gap already lists `ParallelWriter`; missing: capacity reservation and the player overflow risk, prefix-sum output; target job-system.md.
- Verify: the player overflow behaviour follows from the missing define (Z001-F03, homed in burst-jobs), not from a run that overflowed.
- Verify result (2026-12-17, class A (define part) and C deferred (overflow run)): no 6.6 player build defines `ENABLE_UNITY_COLLECTIONS_CHECKS` in any probed flag combination, read from the player rsp files (Z001-F03, E4); an overflowing run would only show a crash or silent write and changes no rule text (Z001-F03, E4).

### CONC-25: Do not size parallel work to a fixed core count; read the worker count when scheduling, and expect less from SMT and memory-bound jobs
- Class: default (performance)
- Rule: Do not size work splits to `JobsUtility.JobWorkerCount` read once at startup: on Android Unity changes it at run time when the OS reports a change in available cores (setting it by hand stops that until `ResetJobWorkerCount()`). Give parallel jobs several batches per worker so faster cores steal the tail on hybrid CPUs. `SystemInfo.processorCount` counts logical processors and Unity has no physical-core or core-type API. Expect SMT to help latency-bound and branchy jobs, not throughput-bound vector jobs, and memory-bound jobs to stop scaling once per-thread data leaves L2: shrink the data or fuse passes before adding workers. For your own thread pools on desktop, AMD's guidance is physical cores on Ryzen with 8 or more cores and all logical processors below that, more while loading than during gameplay.
- Do not apply when: the work is one single-threaded job.
- Backends: Unity 6.6 ScriptReference (Android adaptation), AMD Zen 3 and Zen 5 guides, AMD GPUOpen sample; C++ measurements as other-runtime evidence.
- Mechanism: SMT siblings share caches, execution units, the op cache and branch predictor, and split the retire, store and op queues, so a second thread on a core adds no arithmetic throughput; shared L3 and DRAM bandwidth cap memory-bound scaling.
- Evidence: Android E1 G14-F04 (`JobWorkerCount` adapts to reported cores; big, medium and little core counts and thermal warnings through Adaptive Performance); AMD Zen E1 G11-F16 (SMT resource sharing; start game pools at physical cores minus one); AMD E1 Z163-F05 (physical cores on Ryzen with 8 or more cores, all logical processors below; Unity exposes only logical counts); C++ E2 I16-F08 (SMT helps latency-bound work, a parallel sort 2.3 to 1.7 s, not near-peak code); C++ E2 I01-F17 (memory-bound work stops scaling past L2; thread placement across cache groups matters).
- Also relevant: Z094-F08 (homed in burst-jobs): the default worker count is logical processors minus one on Windows x64; G04-F11 (homed in cpu-architecture) for hybrid cores.
- Conflicts: none.
- Knowledge target: knowledge/span-simd-concurrency/concurrency-async.md:30 (fixes.md: concurrency-async.md L30 "big.LITTLE, SMT, memory-bound, worker count" entry is unverified; G14-F04, Z163-F05, G11-F16, I16-F08 and I01-F17 now back it); knowledge/jobs-burst-dots/job-rules-and-scaling.md:6 (fixes.md: job-rules-and-scaling.md L6 already corrects the worker count with Z094-F08); knowledge/jobs-burst-dots/job-rules-and-scaling.md:23 (agrees; extends with I01-F17); knowledge/platforms/android-runtime.md:5-7 (extends: run-time worker count adaptation).
- Verify: Android adaptation is documented (E1), not observed; no Android, Apple or AMD hardware for a run (Mark's test machine is the Intel Haswell-E).
- Timing pass T4 (2026-12-17, Z793-F11, E5, i7-5930K): the Rule's "memory-bound jobs to stop scaling once per-thread data leaves L2" is wrong on this machine. A light Burst update over 131,072 particles split into 1 to 6 jobs (one per physical core; per-thread slices 0.5-1.4 MB at 6 threads, above the 256 KB L2, inside the 15 MB L3) scaled 4.8-5.8x at 6 threads; only DRAM-sized data (4,194,304 particles) stopped scaling, at about 3 threads (2.0-2.5x one thread at 6), where one core moved 18-22 GB/s and three 39-44 GB/s, near a shared limit of about 45 GB/s (no counters read). Past that point time followed bytes per element: SoA, a 24-byte struct and blocks came within 6%, a 64-byte record stayed 2.6x the 24-byte struct. Static equal slices, no per-pass synchronisation, SMT siblings unused; one 6-core Haswell-E with quad-channel DDR4.
- Verify result (2026-12-17, class D): hardware-limited (Android, Apple and AMD hardware; Mark's machine is the Intel Haswell-E); the rule states the limit and the documented adaptation stays E1 (CONC-25 text, E1).

## Conflicts

- A19-F03 vs Z055-F05: A19-F03 says IL2CPP's full fence and Mono ARM64's `dmb ish` happen to forbid a store-then-load reorder; IL2CPP's generated code has no fence between the store and the load. Settled by generated code (Z055-F05); the rule (fence or `Interlocked` between them) stands (CONC-03).
- Z055-F05 vs Z163-F07: "Burst ARM64 orders `Volatile.Write` then `Volatile.Read`" holds for ARMV8A and ARMV8A_AARCH64_HALFFP, not ARMV9A (`stlr` then `ldapr`). Settled by Burst 2.0.0 asm and the Arm memory model (CONC-03).
- B03-F23 and Z055-F04 vs Z163-F07: "ARMV8A `Interlocked` loops with `dmb ish`" vs no `dmb` at all. Settled by Burst 2.0.0 asm and the Arm ARM text (Z386-F05): no `dmb`, so not a full fence for plain accesses. Still open for Mark: report it to Unity as a Burst deviation or document it as Burst behaviour (HANDOFF Open decisions) (CONC-03).
- Z055-F06 vs Z163-F08 and Z386-F05: a misaligned atomic on ARM64 always faults vs works inside one 16-byte block on FEAT_LSE2 cores. Settled by the Arm ARM text; not rerunnable here (no ARM hardware) (CONC-05).
- C10-F01 vs Z055-F08: `Volatile.Read` on Mono ARM64 is a full barrier vs a lone `ldar`. Settled from Mono's `intrinsics.c` and `mini-arm64.c` (CONC-02, CONC-04).
- A08-F14 vs Z011-F12 and J15-F06: a full fence per volatile access is "usually cheaper" on x86 vs a locked instruction costing 17-21 times a plain read on IL2CPP x64. Settled by disassembly and an E5 measurement (CONC-04).
- C11-F08 vs F07-F02: hashing a locked object inflates its lock on Mono vs only in SGen builds. Settled from source: Unity ships the Boehm build (CONC-07).
- F07-F07 vs Z084-F02: the extra 144 B per nested main-thread await are two `ExecutionContext` copies vs one `ExecutionContext` plus one `LogicalCallContext`. Settled by allocation trace (CONC-13).
- J06-F08 vs Z084-F03: `BackgroundThreadAsync` grouped with pooled awaitables vs 816 B per switch, not pooled. Settled by measurement (CONC-16); confirmed in Windows x64 Mono and IL2CPP Master players, 1,028-1,085 heap bytes per round trip (V12-F04).
- A09-F18 vs J06-F23: `Awaitable` coroutines "usually cheaper than iterator coroutines" vs `NextFrameAsync` costing 2-5 times a coroutine `yield return null` in 6.6 players. Settled for per-frame waits by the E5 measurement; A09-F18's point about coroutines yielding non-null objects was not measured (CONC-17).
- C10-F02 vs F07-F01: 64-bit atomic forms are runtime calls on 32-bit targets vs IL2CPP inlining `Volatile.Read(long)` as a plain load plus fence. Open for 32-bit IL2CPP targets; settle by reading the ARMv7 generated code and its compiled form (CONC-05).

## Dropped

(none: every homed finding adds evidence to a candidate; CoreCLR-only findings carry a Unity mapping or are the only source of their rule and stay as E2 evidence)

## Re-home

(none)

## New errors

All are missing conditions on knowledge lines that fixes.md has no entry for; no new "wrong" lines were found beyond fixes.md.

- knowledge/span-simd-concurrency/concurrency-async.md L22-23 (missing condition): in Unity `async ValueTask<T>` saves only the synchronous-completion allocation; a suspending call allocates like `async Task<T>` (no pooled builders at C# 9); add the non-async `IsCompletedSuccessfully` wrapper. IDs: E10-F01, M02-F07, M02-F08, E04-F13 (CONC-15).
- knowledge/span-simd-concurrency/concurrency-async.md L24-25 (missing condition): a hand-written `IValueTaskSource` over Unity's `ManualResetValueTaskSourceCore<T>` posts a new `Tuple` per captured-context completion on the main thread; UniTask avoids it, and `Awaitable`'s synchronous path costs several hundred ns. IDs: E10-F03, J06-F09, F07-F08 (CONC-15, CONC-16).
- knowledge/span-simd-concurrency/concurrency-async.md L10 (missing condition): Unity's `SpinLock` has owner tracking on by default; construct it with `false` and keep it in a non-`readonly` field. IDs: D14-F08, N01-F19 (CONC-08).
- knowledge/span-simd-concurrency/concurrency-async.md L11 (missing condition): Unity's `ReaderWriterLockSlim` and `SpinWait` fall back to `Thread.Sleep(1)` under contention, about 15 ms on Windows (one timer period: 1.1-2.0 ms measured at a 1 ms resolution, V12-F01). IDs: E05-F10, D14-F10 (CONC-08).
- knowledge/jobs-burst-dots/main-thread-scheduling.md L18 (missing condition): `Awaitable.BackgroundThreadAsync()` is not pooled (816 B per switch from the main thread on Mono x64) and `Task.Run` from the main thread copies the context (about 670 B; in Windows x64 players 1,028-1,085 heap bytes per round trip and about 860 / 780 B over flow-suppressed, V12-F02, V12-F04). IDs: Z084-F03, F07-F03, F07-F06 (CONC-13, CONC-16).
- knowledge/jobs-burst-dots/job-system.md L34 (missing condition): in 6.6 a scheduled job may not start until `JobHandle.ScheduleBatchedJobs()` or a `Complete`, so "let it run in parallel" needs the flush. IDs: B13-F18, A01-F32 (CONC-22).
- knowledge/unity-api/antipatterns-b18-b20.md L5 (missing condition): `Task.Delay(1)` busy-spins a core, longer delays round up to the OS timer period (about 16 ms at the Windows default), and every firing re-sorts all live timers. IDs: Z084-F04, E01-F07 (CONC-19).
- knowledge/unity-api/code-hygiene.md L25 (missing condition): one token passed to many pending awaits makes each cancellation linear in the pending count (O(n²) for all), and a token adds 48 B per `Awaitable` frame await. IDs: Z484-F02, J06-F24, Z484-F01 (CONC-16, CONC-19).

## Coverage

Findings tagged concurrency but homed in another topic (research/merged/homes.md; appended by merge-coverage.cjs):

- algorithms-collections: A13-F10, B14-F11, B14-F14, C02-F09, Z010-F06, Z483-F07
- allocation-gc: A01-F35, A09-F05, A16-F10, B14-F09, C02-F36, C11-F02, C11-F10, C12-F06, D04-F21, D08-F10, D12-F09, D20-F07, D20-F08, E04-F21, F11-F07, J06-F03, J06-F11, J06-F20, J06-F34, J15-F11, K03-F31, L08-F04, L08-F07, L08-F08, L08-F11, M01-F02, M05-F08, N04-F05, Z011-F08, Z031-F02, Z031-F05, Z084-F06, Z084-F07
- burst-jobs: A01-F33, A01-F34, B03-F10, B06-F09, B13-F20, B16-F10, B16-F11, B16-F13, B16-F17, Z094-F08
- compiler: A11-F07, A16-F08, C11-F06, D12-F04, E01-F01, E07-F05, H01-F12, I02-F31, J02-F13, Z163-F06
- cpu-architecture: G04-F11, G11-F18, K03-F02, Z163-F01, Z790-F01
- csharp-general: A17-F03, C06-F05, D08-F08, N04-F13
- dod: I02-F06, I02-F13, I02-F24, I02-F28
- interop-unsafe: C11-F09, D04-F17, D17-F12, Z007-F05, Z016-F04
- loops: H03-F10
- measurement: N01-F02, N04-F08, O01-F04, Z059-F02, Z177-F09
- memory-layout: A19-F09, B13-F09, C12-F19, D14-F18, J15-F07, Z083-F04, Z326-F09, Z799-F01
- numerics: B15-F16, F10-F02, M03-F03
- simd: G07-F05
- strings-serialization: E01-F15, J06-F15
- unity-compat: A01-F05, A01-F27, A01-F40, A02-F09, A02-F10, A04-F02, A04-F03, A04-F08, A06-F18, A06-F24, A10-F07, A11-F01, A11-F04, A13-F03, C02-F03, F10-F03, J06-F13, J15-F09, Z083-F05, Z484-F07
