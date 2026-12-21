# Merged findings: allocation-gc

Status: done (ID check passed: 218 of 218 homed IDs placed exactly once, 214 in candidate Evidence lines of 44 candidates, 1 in Dropped, 3 in Re-home; none missing, none duplicated, no other ID homed in this file).
Inputs: 218 findings read in full (the allocation-gc list of research/merged/homes.md; research/findings frozen at 76e4fcb and unchanged at f4029d4), the allocation-gc related entries of research/fixes.md, and the titles of the 409 tagged findings (opened only where cited); 2026-12-12.

Reading notes: each input finding ID has exactly one home, either in one candidate's Evidence line, in Dropped or in Re-home. Rule, Conflicts and Verify lines may mention IDs homed elsewhere. Knowledge line numbers refer to origin/main (3a16532). Each Evidence ID carries its own levels in parentheses. E5 timings come from the single test machine (Intel i7-5930K, Haswell-E, Windows 10) unless the finding names other hardware.

## Candidates

### ALLOC-01: Never apply CoreCLR generational, LOH, POH or compaction advice to Unity's managed heap
- Class: hard (correctness)
- Rule: Mono and IL2CPP in Unity 6.6 both run Unity's fork of bdwgc 7.7.0: one non-moving, non-compacting mark-sweep heap with no generations, no large object heap, no pinned object heap, no card table and no background GC thread. Drop every piece of advice built on those structures: the 85,000-byte LOH threshold, gen0 budgets, "short-lived objects are free", mid-life crisis, the POH and `GC.AllocateArray(pinned: true)`, LOH compaction, GC polls and safe points. What still holds: allocation causes collections, live reference-holding data sets the mark cost, freed space is never compacted, and pinning moves nothing because nothing ever moves.
- Do not apply when: the code runs on CoreCLR outside Unity (tools, servers); a future Unity CoreCLR player (not 6.6).
- Backends: Mono and IL2CPP, all platforms, 6000.6.11f1; Burst allocates no managed objects.
- Mechanism: Both runtimes link the same bdwgc copy (IL2CPP compiles it as one translation unit, Mono ships `mono-2.0-bdwgc.dll`), built without parallel marking, thread-local allocation or OS dirty bits (`MANUAL_VDB`). Unity's Mono builds use preemptive thread suspension, so there are no GC polls; a collection stops the world from the allocating or calling thread.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Mono and IL2CPP (Manual) | E1 | A01-F24 (E1), A02-F15 (E1), A06-F17 (E1) | Boehm on both backends, not generational, not compacting, incremental by default |
  | Mono and IL2CPP (source, shipped binaries) | E1, E4 | L08-F01 (E4, E1), C11-F01 (E1), C11-F10 (E1), F11-F07 (E1, E4) | bdwgc 7.7.0 fork and its build flags; no safe points, GC polls or cooperative mode; preemptive suspension |
  | CoreCLR mapped to Unity | E2, E1, E4 | C02-F07 (E1, E4), E03-F01 (E2, E1) | POH advice and the .NET 5 GC changes have no Unity counterpart |

- Conflicts: C11-F01's "each collection marks the whole heap" is limited by D20-F02 (homed in ALLOC-05); see there.
- Knowledge target: knowledge/memory-layout/cost-model.md:10 and :11 (contradicts; fixes.md: memory-layout/cost-model.md L10, L11); knowledge/memory-layout/cost-model.md:17, :18, :19 (contradicts for Unity; fixes.md: memory-layout/cost-model.md L17, L18, L19); knowledge/gc-allocation/gc-modes-heap-behavior.md:10 (agrees: non-compacting).
- Verify: nothing for 6.6; re-check when Unity ships a CoreCLR player (K12-F06 (homed in unity-compat)).
- Verify result (2026-12-17, class A: nothing is open for 6.6; the re-check waits for a supported CoreCLR player (Unity 7; 6.7 LTS has only an experimental one, no measurements) (K12-F06, E1).

### ALLOC-02: Do not use CoreCLR GC control or introspection APIs in Unity; they throw, do nothing or report a single generation
- Class: hard (correctness)
- Rule: `GC.TryStartNoGCRegion`/`EndNoGCRegion`, full-GC notifications, `GCSettings.LatencyMode`, LOH compaction mode and server or concurrent GC switches have no Unity effect; the no-GC region and notification workers are throwing stubs in the 6.6 mscorlib. `GCSettings.LatencyMode` ignores writes and always reads Interactive. `GC.MaxGeneration` and `GC.GetGeneration` return 0, `GC.CollectionCount(n)` returns the same bdwgc cycle number for every `n` (partial cycles included), and `GC.GetTotalMemory(false)` reports heap size minus free blocks, so unswept dead objects and empty slots count as used; `GetTotalAllocatedBytes`, `GetGCMemoryInfo` and `AllocateUninitializedArray` do not exist in Unity's mscorlib. Use Unity's own controls: `GarbageCollector.GCMode`, the incremental time slice and `GarbageCollector.CollectIncremental` (ALLOC-13).
- Do not apply when: none in Unity 6.6.
- Backends: Mono and IL2CPP (unityjit and unityaot class library profiles), all platforms.
- Mechanism: The APIs compile against netstandard 2.1, but the runtimes have one bdwgc heap and nothing the generation, latency or region switches could map to.
- Evidence: Mono and IL2CPP E4/E1 A11-F06 (E4, E1), D20-F04 (E4, E1), D20-F06 (E1, E4).
- Conflicts: none.
- Knowledge target: knowledge/gc-allocation/gc-modes-heap-behavior.md:11 (extends: names the Unity controls but not that the CoreCLR ones are stubs); missing: no file lists which `System.GC` and `GCSettings` members are stubs in Unity.
- Verify: nothing beyond the measurement APIs settled in A12-F04 (homed in measurement).
- Verify result (2026-12-17, class A: nothing further is open; the measurement APIs are settled in A12-F04 (IL of the 6.6 unityjit and unityaot mscorlib and libil2cpp icalls, E4).
- Also relevant: MEAS-09 (measurement.md) for reading heap sizes and collection counts.

### ALLOC-03: Hold gameplay frames at 0 B of managed allocation; allocation volume sets how often the GC runs, live reference data sets what each run costs
- Class: default
- Rule: Treat frequency and cost separately. An automatic collection starts from the allocation slow path once the bytes allocated since the last collection reach a threshold derived from what must be scanned: about (2 x live pointer-containing bytes + live pointer-free bytes / 4 + 2 x thread stack size + static roots) / 3, halved with Incremental GC on (Mono and IL2CPP players measured 77-85% of this value). So 0 B per gameplay frame removes the trigger, while a smaller live reference graph shortens every cycle that still runs. Allocation also costs without a collection (a runtime call, a lock, clearing, heap growth). During loading, drop intermediate references after each step so short-lived peaks do not grow the heap.
- Do not apply when: loading screens and other phases where a collection is acceptable; editor tooling.
- Backends: Mono and IL2CPP (same bdwgc policy code); Web uses the same trigger but collects only between frames (ALLOC-14).
- Mechanism: bdwgc's `GC_should_collect` compares bytes allocated since the last collection (minus explicit frees, plus bytes queued for finalization) with `min_bytes_allocd`; below it the heap grows instead (ALLOC-06). With the same live bytes, a pointer-free heap triggers collections about eight times more often than a pointer-heavy one with Incremental GC on, and three to six times more often with it off.
  - Settled (2026-12-18, V01-F01): the trigger follows the formula in shape at 77-85% of its value on both backends and GC modes (E5), so the Rule keeps "about" and names the measured share; the pointer-free weighting was written in the wrong direction (a smaller threshold means more frequent collections) and as unmeasured: measured 8-9x more collections per MB with Incremental GC on, 3-6x with it off.
- Evidence: Mono and IL2CPP E1 D20-F01 (E1), L01-F05 (E1); general E0/E1 B13-F10 (E0, E1), K03-F04 (E0, E1).
- Conflicts: settled: D20-F01's growth step (16 to 2048 blocks) is corrected by L01-F02 (homed in ALLOC-06) from the shipped `LARGE_CONFIG`.
- Knowledge target: knowledge/gc-allocation/gc-modes-heap-behavior.md:5 (contradicts; fixes.md: gc-allocation/gc-modes-heap-behavior.md L5); knowledge/gc-allocation/gc-modes-heap-behavior.md:6 (agrees on the 0 B target; extends: it removes the trigger, not the cost per cycle); knowledge/gc-allocation/gc-modes-heap-behavior.md:7 (agrees).
- Verify: collections per MB allocated in a player with pointer-free versus pointer-heavy live data (the threshold weights are read from source, not measured).
- Verify result (2026-12-17, class C: probe to build: "managed player" (Mono + IL2CPP Windows x64 Release) with two live-data shapes of equal size (a pointer-free `byte[]`/struct array against a reference-linked object graph), allocate a fixed volume of garbage in each and count collections per MB with `GC.CollectionCount(0)` (Incremental GC off, then on); changes: ALLOC-03's trigger formula weights (2 x pointer-containing + 1/4 x pointer-free, halved with Incremental GC on) if the counts do not follow it.
- Verify result (2026-12-18, class C probed): holds in shape, not in value: MB of garbage per automatic collection measured 77-85% of the formula on both backends and modes (Mono 64 MB pointer-holding live: 18.1 with Incremental on, 32.8 off; IL2CPP pads objects, so the same object count is more live data), Incremental on halves it (1.8-1.95x), and pointer-free data triggers 8-9x more often per MB with Incremental on but only 3-6x with it off; the rule should say "about" for the formula and "about eight times with Incremental GC on" (V01-F01, E5).

### ALLOC-04: Do not expect any Unity backend to remove a `new`, a box or a closure; every managed allocation is a locked runtime call
- Class: default
- Rule: Mono, IL2CPP (clang at `-O2` included) and Burst do no escape analysis or object stack allocation: a non-escaping `new`, a box, a closure, a delegate, a `params` array or an enumerator obtained through an interface is a real heap allocation every time. There is no inline pointer-bump path: each allocation calls into Boehm under its global lock and clears the memory, and with Incremental GC on the allocating thread may also do marking steps. Remove allocations in the source (structs, spans, cached objects); .NET 9 and 10 escape-analysis results do not transfer.
- Do not apply when: CoreCLR outside Unity; Burst code, where managed allocation is not allowed at all.
- Backends: Mono, IL2CPP, Burst; all platforms; C# 9.
- Mechanism: Mono's managed allocator wrapper and IL2CPP's `il2cpp_codegen_object_new` both end in bdwgc's `GC_malloc` or typed `GC_gcj_malloc`. When a free list is empty, `GC_allocobj` first calls `GC_collect_a_little_inner`, so whichever thread refills a free list or allocates a large object during a cycle does the marking work.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Mono and IL2CPP (source) | E1, E4 | C11-F02 (E1, E4), L08-F04 (E1) | allocation is a runtime call under the GC lock; marking is charged to the allocating thread |
  | IL2CPP (generated C++, clang) | E4, E1 | H01-F10 (E4, E1) | clang keeps the allocation call for a non-escaping `new` |
  | Mono, IL2CPP, Burst | E1, E2, E4, E0 | C10-F03 (E1, E2, E4, E0) | no escape analysis on any Unity backend |
  | CoreCLR mapped to Unity | E2, E1, E4, E0 | E07-F12 (E2, E1, E4, E0), E08-F01 (E2, E4, E0, E1) | .NET 9 and 10 object stack allocation; the IL2CPP probe keeps the allocations |

- Conflicts: none.
- Knowledge target: knowledge/memory-layout/cost-model.md:9 (contradicts; fixes.md: memory-layout/cost-model.md L9).
- Verify: the cost of a plain small allocation on IL2CPP and Mono players with Incremental GC on and off; M05-F12 (homed in ALLOC-15) gives only a Mono x64 baseline of 80-94 ns per allocation including amortized collections.
- Verify result (2026-12-17, class A (x64 part) and D (mobile part): M05-F12 already holds both backends and both modes on the i7-5930K, ns per plain small allocation including amortized collections: Mono non-incremental 80-94, incremental 117; IL2CPP Release non-incremental 49-54, incremental 61 (M05-F12, E5), so this Verify line's statement that only a Mono x64 baseline exists is out of date (candidate text wrong: ALLOC-04 Verify and the M05-F12 reference; ALLOC-15's Rule already cites the IL2CPP 49-54). Mobile cost is hardware-limited; the rule states the limit.

### ALLOC-05: Expect most automatic collections to be partial in incremental mode and every 20th to be full
- Class: backend-specific (Incremental GC on, not Web)
- Rule: With Incremental GC on (the default), bdwgc keeps mark bits between cycles: 19 of every 20 automatic cycles are "sticky mark" partial collections that trace only from the roots and from marked objects on pages dirtied since the previous cycle, and reclaim only unmarked (new) objects. A full collection runs every 20th cycle, or once the heap in use has grown by more than one trigger amount since the last full one. So garbage that dies young is reclaimed by cheap cycles, dead long-lived objects can wait up to 19 cycles, and writing references into old objects makes partial cycles dearer. Whole-heap marking on every collection holds for Incremental GC off, `GC.Collect` and Web. There is no promotion, generation size or other setting to tune.
- Do not apply when: Incremental GC off, Web, or `GC.Collect`; these always mark the whole heap.
- Backends: Mono and IL2CPP with Incremental GC on; all platforms except Web.
- Mechanism: `GC_full_freq` is 19 in both bdwgc copies with no override; partial cycles start from roots plus objects on dirty pages (set by the write barriers, ALLOC-10) without clearing earlier marks.
- Evidence: Mono and IL2CPP E1 D20-F02 (E1); historical book E0/E1 K03-F11 (E0, E1).
- Conflicts: settled: D20-F02 (source reading) against C11-F01 (homed in ALLOC-01) and the Manual, which say every collection marks the whole live heap (fixes.md Conflicts: sticky-mark partial collections).
  - Settled (2026-12-18, V01-F02): D20-F02 holds in Mono and IL2CPP players with Incremental GC on: objects that died after surviving a collection were reclaimed only at collection numbers exactly 20 apart (1-20 cycles after the drop), young ones at the next cycle; with it off every cycle reclaimed both (E5). C11-F01 and the Manual hold for Incremental GC off only. The growth-triggered full cycle stays unprobed.
- Knowledge target: knowledge/memory-layout/cost-model.md:19 (contradicts its whole-heap model; fixes.md: memory-layout/cost-model.md L19 and the sticky-mark entry under Conflicts); knowledge/gc-allocation/gc-modes-heap-behavior.md:8 (extends: what an incremental cycle collects).
- Verify: a player run with `GC_print_stats`, or the `gc took N usecs` log of Z118-F10 (homed in measurement), counting full and partial cycles with Incremental GC on.
- Verify result (2026-12-17, class C: probe to build: "managed player" (Mono + IL2CPP Windows x64 Release, Incremental GC on) that allocates steadily and counts collections that start from sticky-mark partial against full cycles (`GC_print_stats` or the `gc took N usecs` log); changes: ALLOC-05's "19 of every 20 automatic cycles are partial, every 20th is full" and its growth-triggered full cycle. Partial answer so far: Z118-F10 counted 24,449 incremental collections against 1,325 non-incremental for the same allocation on the hosted Mono player runtime, without a full/partial split (Z118-F10, E4).
- Verify result (2026-12-18, class C probed): holds: with Incremental GC on, objects that died after surviving a collection were reclaimed 1-20 cycles later at collection numbers exactly 20 apart, young ones at the next cycle, on Mono and IL2CPP players; with it off every cycle reclaimed them; the growth-triggered full cycle was not probed (V01-F02, E5).

### ALLOC-06: Preallocate pools and buffers while the heap is small; with Incremental GC a burst grows the heap instead of being collected first
- Class: backend-specific (Incremental GC on)
- Rule: Under Incremental GC an allocation that misses the free lists while a cycle runs takes a marking step, sweeps, takes a new block and then expands the heap; in the source it does not collect first (a burst of live objects grew the heap identically with Incremental GC on and off in players, with more collections on; a garbage burst never grew an empty heap in either mode and over 64 MB of live data grew it less with Incremental GC on, 16-32 MB in 11 collections, than off, 48-64 MB in 5). Each expansion adds about a third of the current heap, at least 256 KB and at most 16 MB unless one request is larger, and the expansion is kept. A heap that keeps expanding is forced into a collection after about 32 MB plus one trigger amount of growth. So keep allocation bursts (spawn waves, mid-game loads) out of gameplay, preallocate pools and buffers during loading, and near a device's memory limit drop large managed structures and call `GC.Collect` before a known peak instead of trusting incremental mode to collect in time. With Incremental GC off the slow path collects before it expands.
  - Settled (2026-12-18, V01-F03): the growth steps hold in Mono and IL2CPP players (about a third of the heap per step, 256 KB rising to a 16 MB cap, E5), but "grows instead of being collected first" showed no difference for a burst of live objects (same steps with Incremental GC on and off, 16-18 collections on against 11 off), so it stays a source-read statement, not a measured difference; garbage bursts and the forced collection after about 32 MB plus one trigger were not probed.
  - Settled (2026-12-18, V02-F19): a garbage burst (8M two-reference objects dropped at once) never grew an empty heap in either GC mode on Mono or IL2CPP players; over 64 MB of live data it grew the heap by 16-32 MB with Incremental GC on (11 collections) and 48-64 MB with it off (5 collections), identical in 5 runs except one IL2CPP run (E5). "Grows instead of being collected first" is contradicted for garbage bursts: Incremental GC on grew less; the growth steps and the preallocation advice hold in both modes.
- Do not apply when: the incremental growth path needs Incremental GC on (collect-then-grow in the source with it off; no growth difference measured for a live burst, and a garbage burst grew the heap more with it off, so the preallocation advice holds in both modes).
- Backends: Mono and IL2CPP (same bdwgc policy code; Unity's gcconfig.h forces `LARGE_CONFIG`); on Web the managed heap grows the same way inside the Wasm heap, without incremental mode.
- Mechanism: `GC_collect_or_expand` collects only when not incremental; the step is (heap size minus the heap at the last forced unmap) / (3 x 4 KB) plus the needed blocks, bounded by `MINHINCR` 64 blocks and `MAXHINCR` 4096 blocks; each expansion sets `GC_collect_at_heapsize` to the new size plus one threshold plus 2 x `MAXHINCR` blocks, and widens the plausible heap bounds used for black-listing.
- Evidence: Mono and IL2CPP E1 L01-F02 (E1), L08-F02 (E1).
- Conflicts: settled: the Manual's "collect first, then double the expansion" (A01-F24 (homed in ALLOC-01)) and D20-F01's 16 to 2048 block step (D20-F01 (homed in ALLOC-03)) are corrected by the shipped source (L01-F02: 64 to 4096 blocks; collect-first only with Incremental GC off).
- Knowledge target: knowledge/gc-allocation/gc-modes-heap-behavior.md:5 (contradicts; fixes.md: gc-allocation/gc-modes-heap-behavior.md L5); knowledge/gc-allocation/gc-modes-heap-behavior.md:7 (agrees); knowledge/zero-gc/pool-family.md:24 (agrees: warm up during loading).
- Verify: managed heap size across a spawn burst in a player with Incremental GC on and off (growth steps are read from source, not measured).
- Verify result (2026-12-17, class C: probe to build: "managed player" (Mono + IL2CPP Windows x64 Release) that spawns a burst of live objects mid-run with Incremental GC on and off and logs `GC.GetTotalMemory(false)` and the process private bytes per step; changes: ALLOC-06's growth numbers (a third of the heap, 256 KB minimum, 16 MB maximum, forced collection after about 32 MB plus one trigger) and its "grows instead of collecting first" claim.
- Verify result (2026-12-18, class C probed): growth numbers hold (steps of a third of the heap from 256 KB to a 16 MB cap, same sequence on both backends), but a burst of live objects grew the heap identically with Incremental GC on and off and ran more collections with it on (16-18 against 11), so "grows instead of being collected first" is not visible for live bursts and should not be stated as a measured difference (V01-F03, E5).
- Verify result (2026-12-18, class C probed): a garbage burst (8M two-reference objects dropped at once) never grew an empty heap in either GC mode; over 64 MB of live data it grew the heap by 16-32 MB with Incremental GC on (11 collections) and by 48-64 MB with it off (5 collections) on both backends, so the "grows instead of being collected first" contrast is contradicted for garbage bursts: drop it, or say garbage bursts grew the heap less with Incremental GC on (V02-F19, E5).

### ALLOC-07: Treat the managed heap's peak as its footprint; memory goes back to the OS only after six more collections, and never on Windows Mono or Web
- Class: backend-specific (backend and platform)
- Rule: bdwgc never shrinks the heap's address range. It decommits a free heap block only after the block has stayed free through 6 further collections (partial cycles count), and only on IL2CPP players outside Web and on Mono for Android, Linux and macOS; Mono on Windows (players and the Editor) and Web never give managed heap memory back. A game that reaches an allocation-free steady state runs few collections and so keeps its post-spike footprint resident. Control the peak (load in chunks, drop references early); seven back-to-back `GC.Collect` calls would unmap sooner, but each is a full blocking collection. Do not take "the heap never returns memory" measured in the Windows Editor as player behaviour.
- Do not apply when: never; the backend and platform only decide how permanent the peak is.
- Backends: IL2CPP all platforms except Web (from shipped source and build defines); Mono per platform from the shipped binaries; Web never unmaps.
- Mechanism: Unity's `GC_unmap_old` hard-codes `UNMAP_THRESHOLD` 6 (2 on PS3, PS Vita and Xbox One in the source) instead of the tunable upstream threshold and runs at the end of each completed collection; it releases whole OS pages of free runs (`VirtualFree(MEM_DECOMMIT)`, `madvise(MADV_DONTNEED)`, or an `mmap(PROT_NONE)` remap) while keeping the address range reserved. IL2CPP builds bdwgc with `USE_MMAP=1;USE_MUNMAP=1`.
- Evidence: IL2CPP and Mono E1/E4 K12-F01 (E1, E4), L01-F03 (E1, E4).
- Conflicts: settled: the Unity engineer's forum estimate of "about 6" in K12-F01 matches the shipped source.
- Knowledge target: knowledge/gc-allocation/gc-strategy.md:3 (contradicts; fixes.md: gc-allocation/gc-strategy.md L3); knowledge/memory-layout/cost-model.md:19 (fixes.md: memory-layout/cost-model.md L19, "once the heap grows"); knowledge/measurement/memory-leak-snapshots.md:7 (fixes.md: measurement/memory-leak-snapshots.md L7); knowledge/unity-api/antipatterns-b23-b24.md:6 (fixes.md: unity-api/antipatterns-b23-b24.md L6).
- Verify: resident memory (PSS) of an Android IL2CPP player after a load spike and seven collections (unmapping is read from source, not measured on a device).
- Verify result (2026-12-17, class D: hardware-limited (Android IL2CPP PSS after a load spike and seven collections); the rule states the limit (ALLOC-07 Backends: decommit read from source, not measured on a device).

### ALLOC-08: Size large managed arrays to whole 4 KB blocks and keep allocation sizes stable; the large-object line is about 2 KB
- Class: default
- Rule: An object larger than half a 4 KB heap block (about 2 KB including the 16-byte object header or 32-byte array header on 64-bit) takes whole blocks, rounded up and fully cleared: `byte[2016]` stays small, `byte[2017]` takes a block, `byte[4096]` takes two. Payloads of k x 4096 - 32 bytes waste nothing (one byte less on IL2CPP and on Mono outside Windows, which pad every request by one byte). Smaller objects round to 16-byte granules in blocks that hold one size class only, so fragmentation shows as half-empty blocks of one size and as gaps between large runs, and nothing ever compacts it. Reuse fixed-size buffers, allocate long-lived large arrays early, and avoid phases that leave a few survivors spread over many blocks. The 85,000-byte LOH limit means nothing here, and C# has no way to free a managed object explicitly.
- Do not apply when: native memory (NativeArray, UnsafeUtility) and Burst; one-off small allocations.
- Backends: Mono and IL2CPP, 64-bit (32-bit headers are 8 and 16 bytes); 4 KB blocks on every target, mobile included.
- Mechanism: bdwgc uses `CPP_LOG_HBLKSIZE` 12; objects over half a block go to `GC_alloc_large`; size classes step by 16 bytes up to 383 or 384 bytes, then block-fitting classes up to 2 KB; blocks more than 7/8 live are skipped by the sweep, the rest are swept lazily by later allocations; a small-object block returns to the free-block pool only when the sweep finds nothing marked in it; `ALL_INTERIOR_POINTERS` adds the one-byte pad; `GC_free` is used only by the runtime for its own blocks.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Mono and IL2CPP (source) | E1 | C11-F03 (E1), L01-F04 (E1), L08-F03 (E1), L08-F05 (E1), L08-F12 (E1) | large threshold and rounding, size classes, per-block fragmentation, lazy sweep, no explicit free |
  | IL2CPP (shipped binary and headers) | E1, E4 | D20-F09 (E1, E4), Z094-F01 (E4, E1) | the one-byte pad shifts every boundary; 4 KB blocks on mobile too; clearing dominates large-array cost |
  | general (book) | E0, E1 | K03-F05 (E0, E1) | repeated allocation fragments a non-compacting heap, which then grows |

- Conflicts: settled: C11-F03 (no pad, Windows Mono project) and D20-F09 (pad on IL2CPP) agree once L08-F01 (homed in ALLOC-01) read the shipped binaries: pad on IL2CPP and on Mono outside Windows. Settled: Z094-F01 corrects an article's 16 KB mobile block and 8 KB large-object threshold from the shipped headers. Settled: whether `class Point` is 32 B on Windows Mono without the pad (fixes.md Conflicts: `class Point` size).
  - Settled (2026-12-18, V01-F04): `class Point { float x, y; }` is 32 B on both Windows Mono and IL2CPP players (24 B rounded to the next 16-byte granule, no pad needed), and the pad split holds: Windows Mono `object` 16 B, `byte[2016]` 2 KB, `byte[4064]` one block; IL2CPP `object` 32 B, `byte[2016]` one block, `byte[4064]` two (E5).
- Knowledge target: knowledge/memory-layout/cost-model.md:17 (contradicts for Unity; fixes.md: memory-layout/cost-model.md L17); knowledge/memory-layout/cost-model.md:12 (fixes.md: memory-layout/cost-model.md L12); knowledge/gc-allocation/gc-strategy.md:4 (agrees for large objects, wrong reasoning for small ones; see New errors).
- Verify: a heap-delta probe for `class Point` on Windows Mono and IL2CPP (fixes.md); the memory a realistic size mix wastes (L01-F04 is not measured).
- Verify result (2026-12-17, class C: probe to build: "managed player" (Mono + IL2CPP Windows x64 Release): allocate 1 million `class Point { float x, y; }` and a mix of sizes around 2 KB, read `GC.GetTotalMemory` deltas and process memory, with arrays of `byte[2016]`, `byte[2017]` and `byte[4096]`; changes: ALLOC-08's 32-byte size and the one-byte pad claim (Windows Mono no pad, IL2CPP and non-Windows Mono padded), plus the block rounding examples.
- Verify result (2026-12-18, class C probed): holds: Windows Mono no pad (`object` 16 B, `byte[2016]` 2 KB, `byte[4064]` one block), IL2CPP one-byte pad (`object` 32 B, `byte[2016]` and `byte[4063]` one block, `byte[4064]` two); `class Point` is 32 B on both, which settles the Conflict (V01-F04, E5).

### ALLOC-09: Keep large long-lived data pointer-free; reference-free arrays and objects are never scanned
- Class: default
- Rule: Mark cost follows reference-holding memory. Strings, arrays of primitives or reference-free structs, and classes without reference fields are allocated pointer-free and never examined. A class whose last reference field lies at word 60 or lower (byte offset below 488 on 64-bit) gets a precise bitmap; beyond that, and for every reference array, each word is checked as a possible pointer. Store big long-lived data as arrays of unmanaged structs addressed by int indices, not as object graphs: on Mono x64 a full collection with 1M live class objects took 22.5-24.3 ms, the same records as a pointer-free struct array 0.15 ms, and as a struct array with one `object` field 7.8-10.7 ms (IL2CPP players within about 10% of these). Keep reference fields first in very large classes (Mono already reorders them first; IL2CPP keeps declaration order, so a reference after 63 `long` fields doubled the full collection there) or split the class.
  - Settled (2026-12-18, V01-F05): IL2CPP keeps declaration order for class fields (generated C++ and `UnsafeUtility.GetFieldOffset`: a reference after 63 `long` at offset 520, Mono 16), and that layout took 10.5 against 5.4 ms per 100k objects in a full collection on IL2CPP, Mono unaffected (E5, E4); M02-F11's layouts time within about 10% on IL2CPP (`List<Cust>` 19.1 ms, struct array with a reference 7.5 ms, pointer-free 0.18 ms). Conservative words that look like heap addresses black-list whole 4 KB blocks and can keep dead objects alive; a mark-stack overflow costs one extra pass over every marked object. The Manual's "pointer-sized fields count as pointers in arrays over 10,000 elements" does not describe 6.6.
- Do not apply when: small or short-lived data; data that must hold references (then keep the reference count low).
- Backends: IL2CPP (verified in libil2cpp; declaration-order layout and collection times measured in a player), Mono players (same word-60 limit, references-first layout in the root domain); the Editor's child domain scans every reference-holding object conservatively, so Editor mark times and retention do not carry over to players.
- Mechanism: Pointer-free types go through `GC_MALLOC_ATOMIC`; types with references get gcj bitmap descriptors; arrays of reference-holding structs are pushed in chunks of 256 elements through the element bitmap; objects without a descriptor use plain `GC_MALLOC` and conservative scanning. Roots are thread stacks and registers, registered ranges and uncollectable blocks (static fields live in such blocks; data segments are not scanned). Stack and register words keep an object alive through interior pointers on both backends.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | IL2CPP (libil2cpp source) | E1, E4 | A09-F10 (E1, E4), L08-F06 (E1), L08-F08 (E1, E4) | pointer-free allocation, word-60 bitmap limit, conservative fallback, roots |
  | Mono (Unity fork source, probes) | E1, E4, E5 | Z010-F01 (E1, E4, E5), Z010-F02 (E1, E4, E5), M02-F11 (E5, E2, E1) | same limit, references-first layout; conservative Editor domain; 1M-object collection times on Mono x64 |
  | Mono and IL2CPP (bdwgc source) | E1, E4, E0 | L08-F09 (E1), L08-F10 (E1), Z010-F04 (E1, E4), F11-F02 (E1, E4, E0) | black-listing, mark-stack overflow, interior pointers, 16-byte header and mark work per live object |

- Conflicts: settled: the Manual's blanket "treats pointer-sized fields as pointers" (quoted in A09-F10) is contradicted by both runtimes' typed allocation (A09-F10, L08-F06, Z010-F01).
- Knowledge target: knowledge/gc-allocation/managed-allocation-checklist.md:7 (contradicts; fixes.md: gc-allocation/managed-allocation-checklist.md L7); knowledge/memory-layout/cost-model.md:10 (fixes.md: memory-layout/cost-model.md L10); knowledge/memory-layout/struct-layout.md:19 (fixes.md: memory-layout/struct-layout.md L19).
- Verify: IL2CPP field order for mixed classes (L08-F06 left it open); M02-F11's layouts timed on IL2CPP.
- Verify result (2026-12-17, class C: probe to build: "managed player" (IL2CPP, and Mono for comparison; Windows x64 Release) with a class that mixes reference and value fields past byte offset 488, dump the generated C++ struct field order and time the M02-F11 layouts (class list, struct array, struct array plus index) on IL2CPP; changes: ALLOC-09's references-first advice and its Backends line (IL2CPP "verified in libil2cpp"; Mono references-first layout) and the 22.5-24.3 ms against 0.15 ms numbers if IL2CPP differs.
- Verify result (2026-12-18, class C probed): IL2CPP keeps declaration order (a reference after 63 `long` sits at offset 520 and doubled the full collection, 10.5 against 5.4 ms per 100k objects), so the rule should say "IL2CPP keeps declaration order" instead of "IL2CPP order not checked"; M02-F11's layouts time within about 10% on IL2CPP (`List<Cust>` 19.1 ms, struct array with reference 7.5 ms, pointer-free 0.18 ms) (V01-F05, E5).
- Also relevant: Z016-F01 and M01-F04 (homed in memory-layout) for Mono field layout and header sizes; Z010-F03 (homed in measurement) for heap counters moving in 4 KB blocks.

### ALLOC-10: With Incremental GC on, count every reference store into the heap as a barrier call; keep hot store loops on values and indices
- Class: backend-specific (Incremental GC on), benchmark-dependent
- Rule: While Incremental GC is on, each store of a reference into a heap location (field, static, array element, struct with references copied into the heap, and on both backends a store through a `ref` even when it targets the stack) runs a write barrier that marks the 4 KB page dirty: about 14 ns per store on Mono and 9.3-10 ns on IL2CPP (Master and Release) on the i7-5930K test machine (IL2CPP without incremental: 0.3-0.9 ns). Null stores pay too. 100,000 reference stores per frame cost about 1 ms (IL2CPP) to 1.5 ms (Mono). Code that only reads references or stores values pays nothing. In hot loops that link objects, fill or shuffle reference arrays or lists, or drive many `async` state machines, prefer int indices into struct arrays; sealing array element classes also removes IL2CPP's covariance check. There are no read barriers.
  - Settled (2026-12-19, V18-F05): Windows x64 players (6000.6.11f1, OptimizeSpeed, managed stripping Minimal, i7-5930K), one object stored into the reference field of 256 class objects: 14.6 ns per store on Mono, 9.48 ns on IL2CPP Master and 9.32 ns on IL2CPP Release with Incremental GC on, 0.51-0.73 ns with it off (Mono, IL2CPP Master), an `int` field store 0.50-0.73 ns in every build; IL2CPP builds made in the order Master on, Master off, Release on had the barrier compiled in, gone and back. In the Master machine code the barrier is inlined after the store: a test of the global `GC_incremental` and, when set, a `bts` plus `lock cmpxchg` loop that sets the stored-to page's bit in a dirty-page bitmap (address shifted by 12 and 18); no out-of-line `Il2CppCodeGenWriteBarrier` call; with Incremental GC off the plain `mov` store (E5, E4; Release machine code not read).
- Do not apply when: Incremental GC is off (IL2CPP compiles the barrier to an empty inline; Mono emits none; check `GarbageCollector.isIncremental`, not the `ENABLE_SCRIPTING_GC_WBARRIERS` define, which stays set with it off, V18-F05); Burst and native containers (no GC references).
- Backends: Mono (JIT-time barriers, players and Editor), IL2CPP (compile-time `IL2CPP_ENABLE_WRITE_BARRIERS`, set only when the time slice is non-zero; it follows the Incremental GC setting at each build, on to off and back, V18-F05), all platforms except Web; CoreCLR barrier changes do not transfer.
- Mechanism: bdwgc in Unity has no card table and no OS dirty bits (`MANUAL_VDB`), so incremental marking learns about changed pages only through explicit `GC_dirty` calls: Mono's JIT emits a `wbarrier_conc` call per reference store (struct copies up to five words unrolled, larger ones through a range-copy helper); il2cpp.exe follows each reference store with `Il2CppCodeGenWriteBarrier`, which in the libil2cpp source hashes the page and sets its dirty bit atomically (A08-F15); in the 6000.6.11f1 Windows x64 IL2CPP Master machine code the barrier is inlined after the store, guarded by a test of the global `GC_incremental`, then a `lock cmpxchg` loop sets the page's bit in a dirty-page bitmap, with no out-of-line call (V18-F05; Release machine code not read).
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Mono | E1, E4, E5 | A07-F11 (E1, E4), J06-F34 (E5, E4) | a barrier call per reference store; about 14 ns per store, measured in release players on and off |
  | IL2CPP | E4, E1, E5 | A08-F15 (E4, E1), Z010-F05 (E4, E5) | barrier and covariance check in generated C++; 9.5-10 ns per store, null and `ref` stores included |
  | Mono and IL2CPP (Manual and source) | E1, E4, E5 | L01-F06 (E1, E4), Z094-F11 (E1, E4, E5) | barrier only with Incremental GC on, compiled out on IL2CPP otherwise; no read barriers, e-book claims corrected |
  | Mono, IL2CPP Master and Release players | E5, E4 | V18-F05 (E5, E4) | reference-field store 14.6 ns (Mono) and 9.3-9.5 ns (IL2CPP) with Incremental GC on, 0.5-0.7 ns off; the barrier follows the setting at each IL2CPP build; inlined `GC_incremental` test plus `lock cmpxchg` in Master machine code; `ENABLE_SCRIPTING_GC_WBARRIERS` stays defined with it off |
  | CoreCLR mapped to Unity | E2, E1, E4 | E07-F11 (E2, E1, E4), E08-F05 (E2, E4, E1) | .NET 9 and 10 cheaper or elided barriers; Unity keeps one call per store, `ref struct` fields included |

- Conflicts: settled: the Manual's "up to about 1 ms per frame" and "barriers on some C# calls" (L01-F08 (homed in ALLOC-12), Z094-F11) are replaced by the per-store cost (fixes.md: guides/project-settings-checklist.md L22).
- Knowledge target: knowledge/gc-allocation/gc-modes-heap-behavior.md:9 (fixes.md: gc-allocation/gc-modes-heap-behavior.md L9); knowledge/gc-allocation/gc-strategy.md:5 (fixes.md: gc-allocation/gc-strategy.md L5); knowledge/guides/project-settings-checklist.md:22 (fixes.md: guides/project-settings-checklist.md L22).
- Verify: the per-store cost on an ARM64 device (both measurements are x64 desktop).
- Verify result (2026-12-17, class D: hardware-limited (ARM64 device write-barrier cost per store); the rule states the limit (ALLOC-10 numbers are x64 desktop, i7-5930K).

### ALLOC-11: Treat the incremental time slice as the target for typical steps, not a frame budget; the final remark and the finish phase are unbounded
- Class: backend-specific (Incremental GC on, not Web)
- Rule: `incrementalTimeSliceNanoseconds` (default 3 ms) bounds only world-stopped marking. Later steps do a fixed amount of mark work each, and every cycle ends with a stop-the-world remark of all dirty pages plus a finish phase under the GC lock (a pass over all heap blocks, every live finalizable object and every weak link) with no time limit. A reference written into a large `object[]`, `List<T>` backing array or reference-holding struct array during a cycle makes that whole object rescanned in the remark. Profile the longest single GC stop, not the average; keep reference writes into large arrays and the number of live finalizable and weakly referenced objects low; slices below about 1 ms do not help.
- Do not apply when: Incremental GC off or Web (every collection is one full stop).
- Backends: Mono and IL2CPP (same bdwgc code), all platforms except Web.
- Mechanism: `GC_time_limit` is checked only in `GC_stopped_mark` through `GC_timeout_stop_func`; `GC_collect_a_little_inner` does `GC_rate` units of work per step; dirty bits are kept per 4 KB block in a 256 KB global table; `GC_finish_collection` runs with the allocation lock held on every collection, partial ones included.
- Evidence: Mono and IL2CPP E1 L01-F07 (E1), L08-F07 (E1), L08-F11 (E1).
- Conflicts: unresolved Manual inconsistency: the `incrementalTimeSliceNanoseconds` page says the platform timer may resolve to a whole millisecond, the `CollectIncremental` page says a few microseconds (L01-F07).
- Knowledge target: knowledge/gc-allocation/gc-modes-heap-behavior.md:8 (extends: the slice is not a hard cap); knowledge/gc-allocation/gc-modes-heap-behavior.md:9 (agrees on the fallback; extends with the unbounded remark).
- Verify: the remark length after writing into a large reference array during a cycle, measured in a player (L08-F07 is source reading).
- Verify result (2026-12-17, class C, deferred: no rule change; ALLOC-11 states the remark qualitatively (unbounded, profile the longest stop) and cites no number, and the measured length would depend on the heap and workload.

### ALLOC-12: Turn Incremental GC off only when gameplay allocates nothing and its hot code stores many references; compare two player builds
- Class: conditional (allocation-free gameplay)
- Rule: The Incremental GC switch changes four things at once. Off: no write barriers (ALLOC-10), half as many collections for the same allocation rate (the threshold is no longer halved), every collection one full stop of the whole heap (hundreds of ms on large heaps), and collect-before-grow. On: barriers, partial cycles, time slices, and heap growth during a cycle. Off pays only when gameplay allocates nothing, so collections happen only where you put them (loading, `GC.Collect`, `GCMode.Manual`), and the hot code stores references heavily. Judge it by profiling the same section in two player builds (on IL2CPP the setting is compiled in), compared in Profile Analyzer.
- Do not apply when: gameplay allocates; Web (no incremental mode); the Editor (Mono decides at start-up, Editor scanning differs, ALLOC-09).
- Backends: Mono and IL2CPP, all platforms except Web.
- Mechanism: `min_bytes_allocd` halves the threshold only in incremental mode; `GC_collect_or_expand` collects before expanding only when not incremental; IL2CPP compiles barriers in or out by the time-slice setting.
- Evidence: Mono and IL2CPP E1/E4 L01-F08 (E1, E4).
- Conflicts: none.
- Knowledge target: knowledge/gc-allocation/gc-strategy.md:5 (fixes.md: gc-allocation/gc-strategy.md L5); knowledge/guides/project-settings-checklist.md:22 (fixes.md: guides/project-settings-checklist.md L22); knowledge/gc-allocation/gc-modes-heap-behavior.md:9 (agrees: "in some projects it can be better off").
- Verify: a game-scale comparison of both builds on a mobile device (only per-store microbenchmarks exist).
- Verify result (2026-12-17, class D: hardware-limited (game-scale comparison of Incremental GC on and off on a mobile device); the rule states the limit.

### ALLOC-13: Every `GC.Collect` is one full blocking collection; drive collections yourself with `GCMode.Manual` and a real `CollectIncremental` budget
- Class: default
- Rule: All `GC.Collect` overloads run one full, blocking collection on both backends: the generation argument, `Optimized`, non-blocking and compacting requests are ignored, and a running incremental cycle is first finished in back-to-back slices. Call it only where a full stop is acceptable (loading, results screens), never per frame or per pooled-object return. To drive the GC by hand, set `GarbageCollector.GCMode = Manual` (no automatic cycles; an already running cycle still advances on allocation slow paths) and call `GarbageCollector.CollectIncremental(nanoseconds)` with a non-zero budget, such as the frame time left, every frame while it returns true; with no argument it does nothing, and with Incremental GC off it returns false at once and collects nothing. Slices keep to the budget except the first of a cycle, which overran by about 3.5 ms in players: leave room for it. `Disabled` makes `GC.Collect` a no-op, so every allocation grows the heap: keep `Manual` and `Disabled` sections bounded, allocate what they need before entering, and restore the mode on every exit path. Every Single-mode scene load also stalls a frame for `Resources.UnloadUnusedAssets`, whose liveness walk scales with the reachable managed graph even though it is not a GC cycle.
  - Settled (2026-12-18, V01-F06): in Manual mode `CollectIncremental` kept 1, 3 and 10 ms slices at the budget (median 1.02, 3.05 and 10.2 ms) except the first slice of a cycle (4.6-4.7, 6.2-6.6 and 13.2-13.8 ms), on Mono and IL2CPP players; with Incremental GC off one call returned false in 0.13 ms or less and collected nothing (E5). The engine loop stays closed source.
- Do not apply when: Web and the Editor for `GCMode` (not supported); calling internal `GC_disable` through `DllImport` (the 2018 workaround) is unsupported in 6.6.
- Backends: Mono and IL2CPP, all platforms (Web defers `GC.Collect` to the frame end, ALLOC-14).
- Mechanism: Mono's `mono_gc_collect` and IL2CPP's `GarbageCollector::Collect` both call `GC_gcollect` whatever the generation; `Manual` sets Unity's `GC_disable_automatic_collection` so `GC_should_collect` answers no, while `GC_allocobj` still calls `GC_collect_a_little_inner`; `Disabled` maps to `GC_disable`. A non-moving mark-sweep collection costs per reachable object and root, not per garbage byte.
- Evidence: Mono and IL2CPP E4/E1/E5 D20-F03 (E4, E1), L01-F11 (E1), Z094-F02 (E5, E4, E1); historical E3 K07-F18 (E3).
- Conflicts: settled: the `GCMode` API page's sample calls `CollectIncremental()` with no budget, so its incremental branch never runs, and labels `GC.Collect(0)` a quick collection (L01-F11, D20-F03).
- Knowledge target: knowledge/gc-allocation/gc-strategy.md:6 (fixes.md: gc-allocation/gc-strategy.md L6); knowledge/gc-allocation/gc-modes-heap-behavior.md:11 (agrees; fixes.md: gc-allocation/gc-modes-heap-behavior.md L— gap on `CollectIncremental`); knowledge/zero-gc/mopping-up-spikes.md:4 (agrees; extends: each call is a full stop); knowledge/gc-allocation/gc-strategy.md:7 (agrees).
- Verify: how the engine combines `GC_start_incremental_collection` with the timed loop behind `CollectIncremental` (engine code, L01-F11 left it open).
- Verify result (2026-12-17, class C: probe to build: "managed player" (Mono + IL2CPP Windows x64 Release, GCMode Manual) that allocates a large live graph and calls `CollectIncremental(budget)` every frame with budgets of 1, 3 and 10 ms, logging the return value, frames until false and the per-call time against the budget; changes: ALLOC-13's advice to drive Manual mode with `CollectIncremental` and a real budget (and the claim that the call runs bounded steps). The engine code is closed, so the source cannot settle it (L01-F11 left it open, E1).
- Verify result (2026-12-18, class C probed): holds: in Manual mode `CollectIncremental` kept slices at 1, 3 and 10 ms budgets except the first slice of a cycle (about 3.5 ms over), on both backends; with Incremental GC off it returned false at once and collected nothing, which the rule should add (V01-F06, E5).
- Also relevant: D20-F06 (homed in ALLOC-02) maps CoreCLR latency knobs to these controls.

### ALLOC-14: On Web, budget managed memory by the largest single frame's total allocation; the GC runs only between frames and the heap never shrinks
- Class: backend-specific (Web)
- Rule: On Web the GC can run only when no managed code is on the stack, at the end of a frame, and then as one full stop-the-world collection (no incremental mode; `GC.Collect` only records a request). Everything a frame allocates must fit at once, so a long single-frame operation (level generation, JSON parsing, building a large string) needs peak memory equal to its total allocation, and repeated growth such as `str +=` in one frame becomes quadratic. The Wasm heap grows up to Maximum Memory Size (2048 MB default and recommended, up to 16384 MB) and never shrinks; a resize can fail if the browser finds no contiguous block, and a failed growth aborts the app. Chunk long work over frames, presize builders, lists and arrays, reuse buffers, move bulk temporary data to native containers, use Geometric growth and set Initial Memory Size to the app's typical heap on mobile browsers.
- Do not apply when: non-Web platforms.
- Backends: IL2CPP Web (wasm32 and wasm64), all browsers.
- Mechanism: Emscripten builds define `STACK_NOT_SCANNED`; libil2cpp enables deferred GC (`IL2CPP_ENABLE_DEFERRED_GC`) and runs pending work from `CollectALittle` at the top of the frame; the build passes `MAXIMUM_MEMORY`, `ALLOW_MEMORY_GROWTH` and `ABORTING_MALLOC=1` to Emscripten, with a fixed 512 KB main-thread stack.
- Evidence: Web E1/E4 L01-F09 (E1, E4), L01-F10 (E1, E4).
- Conflicts: none.
- Knowledge target: knowledge/platforms/web-memory-loading.md:11 (agrees); knowledge/platforms/web-memory-loading.md:6 (fixes.md: platforms/web-memory-loading.md L6; L01-F10 supplies the 16384 MB limit); knowledge/platforms/web-memory-loading.md:13 (fixes.md: platforms/web-memory-loading.md L13).
- Verify: peak Wasm heap of a chunked versus single-frame load in a Web build (not measured).
- Verify result (2026-12-17, class D: hardware-limited (peak Wasm heap in a Web build, chunked against single-frame load); the rule states the limit (ALLOC-14 Backends: not measured).
- Also relevant: COMPAT-16 (unity-compat.md) for threads on Web.

### ALLOC-15: Never give frequently allocated or numerous types a finalizer, and never write an empty one; use `Dispose` and one small handle object per native resource
- Class: hard
- Rule: Every allocation of a type with a finalizer registers the object with Boehm under the GC lock (Mono also takes a domain lock and inserts it into a hash table), and `GC.SuppressFinalize` undoes that with a second locked operation. On the test machine a small finalizable allocation cost 8-17 times a plain one (Mono x64 1,035-1,646 ns against 80-94; IL2CPP 425-430 against 49-54), still about 3-8 times on Mono and 3 times on IL2CPP when suppressed in the constructor. An unreachable finalizable object keeps its whole graph alive until a later collection after the single finalizer thread ran it (with Incremental GC on, one that survived a collection is found dead only at the next full collection, up to 20 cycles later), and every full collection walks all live registrations: 100,000 live finalizable objects tripled a full collection (about 4.3-4.7 ms against 1.4 ms), also with Incremental GC on, because that phase is not sliced. Finalizers also run off the main thread (Unity APIs are not allowed), may never run, and an exception in one can stop the app. For frequent or pooled types use explicit `Dispose` and no finalizer; keep a finalizer, if one is needed as a safety net, on one small handle object per native resource and call `GC.SuppressFinalize` in `Dispose`.
  - Settled (2026-12-18, V01-F07): with Incremental GC on, finalizable objects that died after surviving a collection were finalized 1-20 cycles after the drop at collection numbers 20 apart, young ones after 1 cycle; with it off after 1 cycle (Mono and IL2CPP players, E5), as D20-F07 inferred.
- Do not apply when: a rare long-lived wrapper around a native resource that has no other owner (then one small handle object, as above).
- Backends: IL2CPP (generated code and libil2cpp), Mono (Unity fork source); both timed on x64 Windows in both GC modes; Web runs finalizers on the main thread.
- Mechanism: bdwgc is built with `JAVA_FINALIZATION`: an unreachable finalizable object is marked with everything it reaches, queued, and freed only after its finalizer ran and a later cycle found it dead; queued bytes count toward the next trigger (ALLOC-03); `GC_finish_collection` visits every registration under the lock (ALLOC-11).
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | IL2CPP | E1, E4 | A09-F05 (E1, E4), D01-F17 (E4) | registration at every allocation; finalizer thread; Manual's reasons to avoid finalizers |
  | Mono | E1 | D12-F09 (E1) | domain lock, hash-table insert and Boehm registration per allocation |
  | Mono and IL2CPP (source, probes) | E1, E5, E4 | D20-F07 (E1), M05-F12 (E5, E1), M05-F13 (E5, E1), N01-F21 (E1, E4) | extra cycle and graph retention; allocation and per-collection costs measured; the empty-finalizer inspection holds |

- Conflicts: none.
- Knowledge target: missing: no knowledge file covers finalizer cost (fixes.md Gaps: sweep "`new T()`, finalizers and leak tests"); proposed new file knowledge/gc-allocation/object-lifetime.md.
- Verify: the per-collection cost on a mobile device; whether dead finalizable objects wait for the next full sticky-mark cycle (inferred in D20-F07, not observed).
- Verify result (2026-12-17, class C and D: C part: probe to build: "managed player" (Mono + IL2CPP Windows x64 Release, Incremental GC on): create finalizable garbage and log after which collection (partial against the 20th full cycle) its finalizer runs; changes: ALLOC-15's "until a later collection" wording (D20-F07 inferred it, not observed). D part: per-collection cost on a mobile device is hardware-limited; the rule states the limit.
- Verify result (2026-12-18, class C probed): with Incremental GC on, a finalizable object that died after surviving a collection was finalized only at the next full cycle (1-20 cycles later), a young one at the next cycle; the rule's "until a later collection" can say "until the next full collection (up to 20 cycles with Incremental GC on)" (V01-F07, E5).

### ALLOC-16: Keep `WeakReference` counts in the hundreds and dispose every `System.Threading.Timer` explicitly
- Class: default
- Rule: A `WeakReference` or `WeakReference<T>` in Unity is a finalizable object plus a weak GC handle plus a bdwgc disappearing link; reading its target takes the handle mutex and the GC allocation lock. Creating one cost about 1,300-2,700 ns on the test machine, and 100,000 live weak references made a full collection 9-14 ms against 1.4 ms (19-20 ms with Incremental GC on). Replace per-item weak references (weak event lists, caches) with explicit unsubscription or id lookups. An undisposed `System.Threading.Timer` that nothing references keeps firing and stays reachable on both backends, so a finalizer meant as its safety net never runs: dispose timers, or use coroutines, `Awaitable` or per-frame time checks.
- Do not apply when: a handful of long-lived weak references (a cache root); timers owned and disposed by one system.
- Backends: Mono and IL2CPP (shared class library), x64 Windows probes.
- Mechanism: `WeakReference` allocates a Weak or WeakTrackResurrection `GCHandle` in its constructor and frees it in its finalizer; every collection walks all disappearing links; the timer scheduler holds each active timer from a static list.
- Evidence: Mono and IL2CPP E1/E4/E5 D20-F08 (E1, E4), M05-F08 (E5, E4, E2).
- Conflicts: none.
- Knowledge target: missing: no knowledge file covers weak references or timers (fixes.md Gaps: `GCHandle` and `ConditionalWeakTable` cost; `ConcurrentDictionary` and timer costs); proposed new file knowledge/gc-allocation/object-lifetime.md.
- Verify: `WeakReference` costs on IL2CPP mobile.
- Verify result (2026-12-17, class D: hardware-limited (`WeakReference` cost on IL2CPP mobile); the rule states the limit (ALLOC-16 numbers are x64 Windows, M05-F12, E5).
- Also relevant: C11-F09 and Z007-F05 (homed in interop-unsafe) for `GCHandle` costs; Z010-F06 (homed in algorithms-collections) for `ConditionalWeakTable`; Z084-F04 (homed in concurrency) for the timer scheduler.

### ALLOC-17: In leak tests allocate and drop the object in a separate non-inlined method and confirm with a path to root; on Boehm a dead or nulled local can keep its object alive
- Class: hard (correctness of tests)
- Rule: Boehm scans stacks and registers conservatively, so in the method that calls `GC.Collect` a dead local, or one set to null, kept its object alive in every run on Mono and IL2CPP (5 of 5), in both GC modes; an array allocated in a `[MethodImpl(NoInlining)]` callee that returned only a `WeakReference` was collected 5 of 5. Write leak tests that way, treat "still alive" as unproven until a Memory Profiler path to root confirms it, and do not remove `GC.KeepAlive` from interop code because Mono kept objects alive here. In async methods, a local used across an `await` lives in the state machine until the method completes, even when dead after that await (and every local does in Debug code optimization): put large temporaries in a block that ends before a long await, or null them after their last use.
- Do not apply when: none for test design.
- Backends: Mono and IL2CPP (x64, both GC modes; Roslyn 4.10 output is the same for both).
- Mechanism: stale copies of a pointer in spill slots or registers are roots for a conservative scan, and Mono's JIT reports no precise liveness; Roslyn hoists locals live across a suspension into state-machine fields and clears them only at scope exit or completion; main-thread continuations run inline, so outer frames of an inline chain also stay scanned.
- Evidence: Mono and IL2CPP E5/E4 M05-F07 (E5, E2), Z084-F06 (E4, E1).
- Conflicts: none.
- Knowledge target: missing: no knowledge file covers leak-test design under a conservative collector (fixes.md Gaps: sweep "`new T()`, finalizers and leak tests"); knowledge/measurement/memory-leak-snapshots.md:5 (fixes.md: measurement/memory-leak-snapshots.md L5 on Path to Root).
- Verify: why IL2CPP did not finalize an object whose own method had called `GC.Collect`, even after that method returned (0 of 5; not traced to a stack slot or register).
- Verify result (2026-12-17, class C, deferred: no rule change; ALLOC-17 already tells readers to treat "still alive" as unproven until a Memory Profiler path to root confirms it, whatever the stack slot or register that holds the object.

### ALLOC-18: Null references to destroyed engine objects and to level data; a destroyed object's C# wrapper keeps everything it references
- Class: default
- Rule: After `Destroy`, a field that held the object still points to a live C# wrapper; Unity's `==` reports it null, but the wrapper and everything it references (lists, master data, other objects) stay reachable until the field is cleared. Static references to large assets keep them alive across scenes and block unloading; cached component references must be guarded across scene unloads. Hierarchy shape costs the GC nothing: GameObjects and Transforms are native, and a full collection grows only with live managed wrappers and script components (about 5-12 ns per GameObject plus Transform wrapper pair and 12-20 ns per MonoBehaviour per full collection in release players on the test machine).
- Do not apply when: objects whose managed fields hold only values.
- Backends: Mono and IL2CPP, all platforms; timings from release players on Windows x64.
- Mechanism: the managed wrapper of a `UnityEngine.Object` is an ordinary managed object; `Destroy` frees only the native side.
- Evidence: Mono and IL2CPP E0/E4/E1/E5 K03-F08 (E0, E4), A09-F04 (E1), Z094-F14 (E5).
- Conflicts: none.
- Knowledge target: knowledge/unity-api/code-hygiene.md:12 (contradicts; fixes.md: unity-api/code-hygiene.md L12); knowledge/unity-api/antipatterns-b23-b24.md:6 (agrees on not keeping large data in fields).
- Verify: none.

### ALLOC-19: Give every native allocation and runtime-created engine object one owner that disposes or destroys it; the GC never frees it and never runs earlier because of it
- Class: hard (correctness)
- Rule: The GC frees only managed memory. C# unmanaged memory (`Unity.Collections` containers, `UnsafeUtility.Malloc`) is released only by `Dispose`/`Free`; engine objects created at run time (`new Texture2D`, `Sprite.Create`, materials, `PlayableGraph`, the copies `Renderer.material` and `MeshFilter.mesh` hand out) only by `Destroy` or asset unloading. `GC.AddMemoryPressure` does nothing in Unity, so a small managed object can hold any amount of native memory without bringing a collection forward. Loading from a C# `byte[]` keeps the data twice (managed and native); load by path where possible and drop the array.
- Do not apply when: none.
- Backends: Mono and IL2CPP, all platforms; Burst and jobs for the unmanaged layer.
- Mechanism: native and C# unmanaged memory live outside bdwgc's heap, and its trigger counts only its own heap (ALLOC-03); asset reachability for unloading is computed by the engine, separately from the GC's mark.
- Evidence: Mono and IL2CPP E1/E4/E3/E0 L01-F01 (E1), K04-F23 (E1, E4, E3), K03-F07 (E0, E1), D20-F05 (E4, E1).
- Conflicts: none.
- Knowledge target: knowledge/platforms/web-memory-loading.md:13 (fixes.md: platforms/web-memory-loading.md L13); missing: no gc-allocation file states the ownership rule or that `AddMemoryPressure` is a no-op.
- Verify: none.

### ALLOC-20: Choose the native allocator by lifetime: Temp within a frame, TempJob within four frames, Persistent or a rewindable allocator beyond; avoid many tiny containers
- Class: default
- Rule: `Allocator.Temp` is a per-thread stack allocator reset every frame: 4 MB on the main thread and 256 KB on workers in players (16 MB and 256 KB in the Editor); overflow silently goes to a fallback (the 2019 cost, about 3 times an in-block allocation and slower than TempJob, did not reproduce in 6.6 players: 256 B C# Temp allocations cost the same past 4 MB on the main thread and past 256 KB in a job). TempJob is a shared linear pool for data passed between jobs within four frames; its cost rises with size and thread count. Persistent goes to the main allocator (mimalloc 3.3 by default in 6.6 players). Every Collections allocation is aligned to at least 64 bytes, so many one-element containers waste memory: batch them, use a rewindable allocator (lock-free bump, contended across threads) or the world update allocator for per-update scratch. Size the Temp and fixed allocators from the usage reports rather than defaults. In 6.6 players Temp was the cheapest per allocation and TempJob the costliest (256 B, Windows x64, no Burst); older rankings come from 2019 and 2022 desktop runs.
  - Settled (2026-12-18, V01-F08): ns per 256 B allocation in 6.6 Windows x64 players (Mono / IL2CPP): Temp main thread 31 / 15 before 4 MB and 32 / 16 past it, Temp in a job 19 / 12 and 20 / 13 past 256 KB, TempJob 138 / 140, Persistent 40 / 23 (E5); the allocator stats showed no `ALLOC_TEMP_MAIN` overflow at 8 MB per frame, so C# Temp is likely served by another per-thread allocator and where it overflows stays open (the A01-F25 against A01-F35 Conflict is not settled). The job may have run on the main thread.
- Do not apply when: managed memory; data whose lifetime fits none of the labels (then Persistent with an owner, ALLOC-19).
- Backends: Mono, IL2CPP and Burst (the allocators are engine and package code); all platforms; Collections and Entities 6.6.0.
- Mechanism: Temp and the thread-safe linear allocators free by resetting a pointer; `AllocatorManager` sends handles below 64 straight to the engine allocator and looks custom handles up in a 32,768-entry table (an indirect call from Burst); mimalloc keeps one heap per thread, and a free from another thread is an atomic push whose memory is reused only when the owning thread allocates again.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | engine (Manual, 6.6) | E1 | A01-F25 (E1), A01-F35 (E1), A01-F36 (E1) | Temp sizes and fallbacks, allocator types, defaults and tuning from usage reports |
  | engine (player binaries) | E4, E1 | Z011-F08 (E4, E1) | players embed mimalloc 3.3; cross-thread frees |
  | Collections and Entities source | E4, E3, E1, E0 | B14-F04 (E4), B14-F08 (E4), B14-F09 (E4, E3), B16-F25 (E1, E4), B13-F11 (E0, E1, E3) | 64-byte alignment, custom allocator dispatch, rewindable and world update allocators, arenas |
  | historical and package benchmarks | E3, E1 | K07-F02 (E3, E1), K07-F03 (E3), B14-F19 (E3, E1) | overflow, free cost and locality per allocator; Temp flat, TempJob degrading |
  | general (runtime conventions) | E1 | C08-F01 (E1) | an arena grows when containers are created inside loops |

- Conflicts: unresolved: the Manual disagrees with itself on where Temp overflows go (A01-F25: TempJob on the main thread, a Temp Overflow allocator on workers; A01-F35: the thread-safe linear allocator). Unresolved: the TempJob ceiling (A01-F36: a quoted 16-64 MB against 64 blocks of 2 MB that may grow eightfold).
- Knowledge target: knowledge/jobs-burst-dots/job-system.md:32 (agrees); knowledge/zero-gc/frame-data-structures.md:5 (agrees); missing: allocator types, Temp sizes and overflow (fixes.md Gaps: native allocator in players).
- Verify: Temp overflow and TempJob costs in a 6.6 player; where Temp overflows go.
- Verify result (2026-12-17, class C: probe to build: "managed player" (Mono + IL2CPP Windows x64 Release, 6.6): allocate Temp on the main thread past 4 MB and on a worker past 256 KB and TempJob in bulk, time each per allocation and report which allocator the overflow lands in (read `Allocator` handle and a profiler marker); changes: ALLOC-20's "about 3 times an in-block allocation and slower than TempJob" (a 2019 number), the Temp overflow destination and the TempJob figures; resolves the A01-F25 against A01-F35 Conflict.
- Verify result (2026-12-18, class C probed): the 2019 numbers do not reproduce in a 6.6 player: 256 B C# Temp allocations cost the same past 4 MB on the main thread and past 256 KB in a job (15-32 ns), TempJob was the slowest (about 140 ns) and Persistent 23-40 ns; the allocator stats showed no `ALLOC_TEMP_MAIN` overflow, so where C# Temp overflows stays open and the Conflict is not settled (V01-F08, E5).

### ALLOC-21: Never keep a Temp pointer or container past its frame; Temp memory is recycled, not cleared
- Class: hard (correctness)
- Rule: The main thread's Temp allocator is discarded as a whole at the end of each frame, and each job gets one per thread that is discarded when the job ends; never pass main-thread Temp memory into a job. Reclaiming resets a position: the next frame's allocation gets the same address with the old contents still there. A Temp pointer kept in a field, static, cache or long-lived job silently reads and writes the next owner's data. Through `UnsafeUtility.Malloc` and Unsafe containers nothing ever reports it; only builds with collections checks catch writes through an old Native container, and a standalone player reports nothing. `NativeArrayOptions.UninitializedMemory` exposes the previous owner's bytes by design.
- Do not apply when: none.
- Backends: Mono, IL2CPP and Burst (engine allocator), all platforms; Collections 6.6.0.
- Mechanism: a per-thread bump allocator reclaims by moving one pointer back and writes nothing to the block.
- Evidence: engine E3/E1 K07-F01 (E3, E1).
- Conflicts: unresolved: the Collections 6.6.0 docs say an explicit Temp deallocation does nothing, while the engine Manual describes a LIFO stack that can reset early only when frees come in reverse order (K07-F01, A01-F35 (homed in ALLOC-20)); whether a strictly reverse-order `Dispose` returns Temp space in 6.6 is unverified.
- Knowledge target: knowledge/jobs-burst-dots/job-system.md:32 (extends: Temp lifetime is the frame or job, and stale pointers are silent).
- Verify: a 6.6 player that disposes Temp allocations in reverse order and checks whether the space is reused within the frame.
- Verify result (2026-12-17, class C, deferred: no rule change; ALLOC-21 never keeps a Temp pointer past its frame and says nothing about reverse-order reuse, so either answer leaves the rule text as it is (only the Conflicts line, K07-F01 against A01-F35).

### ALLOC-22: At C# 9 cache method-group delegates in a field yourself; every method-group conversion allocates, non-capturing lambdas are cached
- Class: default
- Rule: With Unity's Roslyn at C# 9, converting any method group to a delegate (`Func<int,int> f = Square;`, passing `Foo` where a delegate is expected, `return Twice;`) allocates a new delegate on every evaluation, for static and instance methods alike. A lambda that captures nothing is cached once in the compiler's static `<>c` field, also inside generic methods (once per generic instantiation). A lambda that touches only `this` allocates a delegate per evaluation. On hot paths store the delegate in a `static readonly` or instance field once, or pass a non-capturing (preferably `static`) lambda. Do not accept analyzer rewrites of lambdas into method groups: Rider's `ConvertClosureToMethodGroup` and Roslynator RCS1207 in `method_group` mode add an allocation per evaluation; set RCS1207 to `anonymous_function`. C# 11 caches static method groups, but Unity compiles at C# 9.
  - Settled (2026-12-19, V24-F06): IL of the shipped 6000.6.11f1 `MonoBleedingEdge/lib/mono/unityjit-win32/mscorlib.dll` and `unityaot-win32/mscorlib.dll` (same bodies in both), read from the metadata with a System.Reflection.Metadata decoder: `List<T>.Sort(Comparison<T>)` (53 IL bytes) checks the delegate for null, then, when `_size > 1`, passes it straight to the static `ArraySortHelper<T>.Sort(T[], int, int, Comparison<T>)` and increments `_version`, with no `newobj`; that helper (37 bytes) calls `IntrospectiveSort` directly and its only `newobj` is `InvalidOperationException` on the bad-comparer path. The instance `ArraySortHelper<T>.Sort(T[], int, int, IComparer<T>)` (62 bytes) reads `Comparer<T>.Default` when the comparer is null and executes `newobj Comparison<T>::.ctor` (the comparer's `Compare` as a new delegate) on every call; `List<T>.Sort()` and `Sort(IComparer<T>)` go through `Sort(int, int, IComparer<T>)` to `Array.Sort<T>(T[], int, int, IComparer<T>)` (the route from there to that helper not traced) (E4, code reading, not run).
- Do not apply when: code run once (initialization); a future Unity at C# 11 or later (static method groups only).
- Backends: Mono and IL2CPP (Roslyn output); not Burst (no managed delegates).
- Mechanism: Roslyn 4.10 at `-langversion:9` emits `ldnull; ldftn; newobj` for each method-group conversion and a lazily filled `<>c` static field for non-capturing lambdas; IL2CPP reads that field through a class-init check.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Roslyn IL (all backends) | E4, E1 | A09-F07 (E1, E4), A14-F17 (E4), A14-F20 (E4) | method groups allocate per conversion at C# 9 and 10; non-capturing lambdas cached; C# 11 caching of static method groups |
  | IL2CPP (generated C++) | E4, E1, E3 | A08-F13 (E4, E1), K08-F14 (E4, E3) | delegate creation paths; a lambda is cached after the first call, a method group allocates every time |
  | Mono (run) | E4, E5 | Z083-F06 (E4, E5) | a non-capturing lambda in a generic method is cached per instantiation |
  | analyzers | E1, E4 | N01-F04 (E1, E4), N05-F13 (E1, E4) | method-group rewrites add an allocation at C# 9 |
  | class library IL (Mono and IL2CPP) | E4 | V24-F06 | `List<T>.Sort(Comparison<T>)` passes the delegate to the sort helper without a wrapper or any allocation; the `IComparer<T>` helper builds a new `Comparison<T>` per call |

- Conflicts: whether `List<T>.Sort(Comparison<T>)` wraps the delegate in a new comparer per call; A09-F07 (the 6.6 Manual) calls a non-capturing lambda passed to it garbage-free (fixes.md Conflicts: `List<T>.Sort(Comparison<T>)` allocation, settled there from the sort IL and player runs). Settled by V24-F06 (E4, IL of the shipped unityjit and unityaot mscorlib): it does not wrap the delegate and allocates nothing, so A09-F07's "garbage-free" holds for the Sort call with a cached or non-capturing `Comparison<T>`; only the delegate conversion at the call site allocates (a method group per evaluation).
- Knowledge target: knowledge/gc-allocation/closures-delegates.md:6 (contradicts; fixes.md: gc-allocation/closures-delegates.md L6); knowledge/gc-allocation/closures-delegates.md:9 (agrees: non-capturing lambda cached once); fixes.md: gc-allocation/closures-delegates.md L— gap (method groups allocate per conversion); knowledge/csharp-rules/write-zero-alloc-strings-closures-buffers.md:5 (fixes.md: csharp-rules/write-zero-alloc-strings-closures-buffers.md L5).
- Verify: the `List<T>.Sort(Comparison<T>)` IL in the 6.6 unityjit and unityaot mscorlib (fixes.md).
- Verify result (2026-12-17, class C: probe to build: "Editor-only": load the 6.6 unityjit and unityaot mscorlib in a small Editor script and dump the IL bytes of `List<T>.Sort(Comparison<T>)` (no disassembler for Windows ships in the editor folder: `monodis` there is a macOS binary, so reading alone cannot settle it); changes: ALLOC-22's Conflicts line and, if Sort wraps the delegate in a new comparer per call, an added Sort(Comparison) example to the rule, plus knowledge/gc-allocation/closures-delegates.md:6 (fixes.md).
- Verify result (2026-12-19, class C probed): read from the metadata of the shipped 6000.6.11f1 unityjit-win32 and unityaot-win32 `mscorlib.dll` with a System.Reflection.Metadata decoder (no Editor script needed): `List<T>.Sort(Comparison<T>)` does not wrap the delegate (no `newobj` on its path), so a cached or non-capturing-lambda `Comparison<T>` sorts without allocating and no Sort example is added to the Rule; the per-call delegate belongs to the `IComparer<T>` path. The Conflicts line is settled; knowledge/gc-allocation/closures-delegates.md L11 and L14 at origin/main 74b7ee4 (applied in PR #31) agree (V24-F06, E4).
- Also relevant: E03-F02 (homed in algorithms-collections) on sorting through a delegate; D12-F10 and A15-F06 (homed in compiler) on delegate creation and invoke costs; B19-F24 (homed in burst-jobs) on `FunctionPointer<T>.Invoke`.

### ALLOC-23: Keep capturing lambdas off hot paths; pass state through static lambdas, or use local functions that are only called directly
- Class: default
- Rule: A lambda that captures a local or parameter allocates a closure object and a delegate on every evaluation, and the closure is created at the start of the capturing scope, not where the lambda is written; a variable declared inside a loop body (including the `foreach` variable) gets a new closure per iteration. A capturing local function that is only called directly gets a stack struct closure and allocates nothing, unless a lambda anywhere in the same scope captures too: then one heap closure holds both, is allocated unconditionally on entry, and a returned delegate keeps every captured object alive. On hot paths use a `static` lambda (C# 9 rejects captures with CS8820) plus an explicit state argument, APIs with a `TArg` overload (`ConcurrentDictionary.GetOrAdd(key, factory, arg)`: the capturing form allocated 160-178 B per call, hits included), or an `IComparer<T>`-style class with the data in fields; move rare capturing paths into their own method; design your own APIs with state-passing overloads.
- Do not apply when: cold code; code where the capture is needed and allocated once (a subscription made at start-up).
- Backends: Mono and IL2CPP (Roslyn output; timings on x64); not Burst.
- Mechanism: Roslyn hoists captured variables into a display class per scope; a delegate conversion forces it onto the heap; no Unity backend removes the allocation (ALLOC-04).
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Roslyn IL (all backends) | E4, E1, E5 | A14-F04 (E4), A16-F09 (E1, E4), M05-F03 (E4, E5) | struct closures for local functions; per-iteration closures; a lambda in scope turns them into one heap closure |
  | IL2CPP (2022.3 timing) | E3 | K10-F09 (E3) | a capturing lambda per element was 85-89 times slower than a cached static delegate |
  | Mono and IL2CPP (6.6 timing) | E5, E4, E2 | Z031-F05 (E5, E4, E2) | capturing `GetOrAdd` allocates per call, hits included; the `TArg` overload does not |
  | guidance and analyzers | E1, E4, E3 | C02-F04 (E1, E4), C06-F02 (E1, E4), K04-F02 (E3, E4), N01-F03 (E1, E4) | static lambdas with state; state-passing API design; the book's cases hold at C# 9; capture inspections hold (`[RequireStaticDelegate]` needs a self-declared attribute) |

- Conflicts: none.
- Knowledge target: knowledge/gc-allocation/closures-delegates.md:4 and :5 (agrees); knowledge/gc-allocation/closures-delegates.md:11 (agrees); fixes.md: gc-allocation/closures-delegates.md L— gap (display class at scope entry); knowledge/zero-gc/allocation-free-events.md:19-22 (agrees); knowledge/csharp-rules/write-zero-alloc-strings-closures-buffers.md:5 (fixes.md: csharp-rules/write-zero-alloc-strings-closures-buffers.md L5); rules/unity-csharp-core.md:14 (fixes.md: rules/unity-csharp-core.md L14).
- Verify: a local function and a lambda capturing the same variable (A16-F09 did not probe it; M05-F03 probed different variables).
- Verify result (2026-12-17, class C: probe to build: "managed player" (Mono + IL2CPP Windows x64 Release): compile with Unity's Roslyn a method where one local is captured by both a lambda and a local function, read the IL (one heap closure, allocated at scope start), and count `GC.GetTotalMemory` deltas per call; changes: ALLOC-23's sentence that one heap closure holds both and is allocated unconditionally.
- Verify result (2026-12-18, class C probed): holds: with a lambda capturing the same local, one heap display class (31 B) was allocated on every call even when the lambda's branch was not taken, on Mono and IL2CPP; the local function alone allocated nothing (V01-F09, E5).

### ALLOC-24: Subscribe once, not per frame: each event subscription allocates, invoking does not
- Class: default
- Rule: A field-like C# event's `+=` and `-=` each allocate a new delegate through `Delegate.Combine`/`Remove` inside an `Interlocked.CompareExchange` retry loop; invoking allocates nothing. `UnityEvent` typed runtime listeners invoke without boxing, but persistent (Inspector) listeners with a static argument, or a parameter type different from the event's, box value arguments on every invoke, persistent listeners are rebuilt by reflection after any change, `AddListener`/`RemoveListener` allocate and `RemoveListener` scans the list. R3 allocates per subscription and nothing per event (on Mono and IL2CPP players 112 B for a plain subscription, 272 B for `Where.Select.Subscribe`; its `RegisterTo` cancellation shim 720 B per registration). Subscribe at start-up and unsubscribe at teardown; for per-frame code-only events prefer a C# delegate or an interface callback list over `UnityEvent`.
- Do not apply when: subscriptions made once per object lifetime.
- Backends: Mono and IL2CPP; R3 1.3.1 and UniTask 2.5.11 timed on Windows x64 players.
- Mechanism: delegates are immutable, so every change to a multicast list builds a new delegate; `UnityEvent` type-tests each invokable call and falls back to an `object[]` path; R3's observers double as their subscription objects.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Roslyn IL (all backends) | E4 | A16-F10 (E4) | event accessors call `Delegate.Combine`/`Remove` in a retry loop |
  | Unity CoreModule (6.6 source, player IL) | E4 | B19-F23 (E4) | `UnityEvent` typed, persistent and boxing paths; listener changes allocate |
  | R3 on Mono and IL2CPP players | E1, E5, E4 | J06-F11 (E1), J06-F26 (E5, E4, E1), J06-F20 (E5) | per-subscription allocations, 0 B per event; `RegisterTo` 720 B |

- Conflicts: none.
- Knowledge target: knowledge/zero-gc/allocation-free-events.md:3 (contradicts; fixes.md: zero-gc/allocation-free-events.md L3); knowledge/unity-api/antipatterns-b1-b9.md:10 (fixes.md: unity-api/antipatterns-b1-b9.md L10); knowledge/zero-gc/library-selection.md:11 (fixes.md: zero-gc/library-selection.md L11).
- Verify: none.

### ALLOC-25: Give hot `params` methods fixed-arity overloads; any `params` call with arguments allocates an array, and `params` spans would not help on Unity's profile
- Class: default
- Rule: At C# 9 every call to a `params T[]` method with at least one argument allocates a new array (on IL2CPP 2022.3 about 37-58 ns per call against 0.1 ns for a three-parameter overload); a call with no arguments passes `Array.Empty<T>()`, so only an explicit `new T[0]` allocates there. Hidden `params` calls count too (`string.Split('a', 'b')`; `Mathf.Max(a, b, c, d)`, whose `params float[]` and `params int[]` overloads remain in 6.6): hoist constant argument arrays into `static readonly` fields or call the two-argument overload repeatedly. Add overloads for the common counts (1 to 4) plus a `ReadOnlySpan<T>` overload that callers feed from `stackalloc` or a cached array. C# 13 `params ReadOnlySpan<T>` and C# 12 collection expressions into spans compile to heap arrays against netstandard 2.1 anyway, and the .NET 6-9 allocation removers (`GetAlternateLookup`, `CollectionsMarshal`, `EnsureCapacity` on `Stack`/`Queue`, span `Split`, `SearchValues`, `TryWrite`) are missing in 6.6.
- Do not apply when: cold code; a call with no `params` arguments.
- Backends: Mono and IL2CPP (Roslyn output); Burst has no managed arrays.
- Mechanism: Roslyn builds the `params` array at the call site; the collection-expressions design stores spans in compiler-synthesized inline arrays, which need runtime support absent from netstandard 2.1, so the compiler falls back to heap arrays (lazily cached only when every element is constant).
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Roslyn IL at C# 9 (all backends) | E1, E4 | A09-F08 (E1, E4), D01-F20 (E4), C12-F15 (E4) | one array per call with arguments; empty `params` uses `Array.Empty`; which .NET 6-9 removers fail in 6.6 |
  | Roslyn 5.12 and design notes | E2, E1, E4 | A14-F30 (E2), A17-F07 (E1, E4) | `params ReadOnlySpan<T>` builds a heap array on Unity's references; why |
  | older .NET and Unity cross-check | E2, E0, E5, E1 | M02-F10 (E2, E0, E5, E1) | `Split` `params` arrays and other 2013 hidden allocations still apply |

- Conflicts: none.
- Knowledge target: knowledge/gc-allocation/managed-allocation-checklist.md:8 (fixes.md: gc-allocation/managed-allocation-checklist.md L8); knowledge/zero-gc/commitment-tiers.md:3 (fixes.md: zero-gc/commitment-tiers.md L3).
- Verify: none.
- Also relevant: K10-F09 (homed in ALLOC-23) for the IL2CPP 2022.3 per-call timing; K07-F10 (homed in ALLOC-33) for `Mathf.Max` and other historical `params` cases.

### ALLOC-26: Declare constant lookup tables as `ReadOnlySpan<byte>` over constants, or as `static readonly` arrays; a writable `Span<T>` initializer allocates every time
- Class: default
- Rule: With Unity's compiler, `ReadOnlySpan<T> s = new T[] { constants }` points straight at static data only for byte-sized elements (including byte-based enums); for `int`, `char`, `double`, int-based enums and constant strings it fills a cached array on first use and then costs a static load and null check per access; a non-constant element or a writable `Span<T>` target (even `Span<byte>`) allocates a new array every execution. For hot tables keep elements constant and byte-sized where possible, or use a `static readonly T[]` read through `AsSpan()` (same cost, explicit). Never write through such a span. Collection expressions (C# 12) are unavailable; where tried they allocate per execution for `Span<T>` targets, variables, `IEnumerable<T>` and `List<T>` targets.
- Do not apply when: tables built at load time from data.
- Backends: Mono and IL2CPP (Roslyn output, netstandard 2.1 profile).
- Mechanism: Roslyn emits RVA static data only for single-byte element types on this profile (multi-byte static data needs `RuntimeHelpers.CreateSpan`, absent in netstandard 2.1), otherwise a lazily created array in `<PrivateImplementationDetails>`.
- Evidence: Roslyn IL (all backends) E4/E1 A18-F08 (E4, E1), A14-F27 (E4).
- Conflicts: none.
- Knowledge target: missing: no knowledge file covers constant span data; knowledge/zero-gc/string-system.md:6 (fixes.md: zero-gc/string-system.md L6, the number-cache example).
- Verify: none.
- Also relevant: E06-F13 and Z040-F02 (homed in compiler) for initializer lowering.

### ALLOC-27: Slice spans instead of using ranges on arrays and strings; `array[a..b]` and `str[a..b]` allocate a copy
- Class: default
- Rule: `array[a..b]` lowers to `RuntimeHelpers.GetSubArray`, which always allocates a copy, and in Unity's class library takes a reflection path (`GetType().GetElementType()` and `Array.CreateInstance`) for every reference-type array; `str[a..b]` is `Substring`. `span[a..b]` is `Slice` and allocates nothing; `a[^1]` and `list[^1]` are plain index arithmetic. In hot code use `AsSpan(range)`, `Slice` or `ArraySegment<T>.Slice`. The same holds for list patterns: a slice pattern on an array copies, on a span it slices. The CA1831-CA1833 analyzers apply at C# 9.
- Do not apply when: a real copy is wanted and the code is cold.
- Backends: Mono and IL2CPP (unityjit and unityaot IL).
- Mechanism: Roslyn binds ranges on arrays to `GetSubArray<T>` (new in netstandard 2.1); Unity's implementation predates the .NET Core version that uses a plain `new T[]` for non-covariant arrays.
- Evidence: Roslyn IL and Unity class library E4/E1 A13-F06 (E4), A14-F12 (E4), A16-F26 (E1, E4), D01-F21 (E4), A14-F23 (E4).
- Conflicts: none.
- Knowledge target: missing: no knowledge file mentions ranges; proposed addition to knowledge/gc-allocation/managed-allocation-checklist.md.
- Verify: none.

### ALLOC-28: Call interfaces on structs through constrained generics, never through an interface-typed variable or cast; override the `ValueType` members you call
- Class: default
- Rule: Casting a struct to an interface, passing it to an interface-typed parameter or storing it in an interface-typed local boxes it on every conversion (a heap allocation plus an IMT interface call on Unity's Mono in the 6.6 probe); Unity's Mono lacks the upstream "box + callvirt" peephole and no Unity backend removes the box from `if (t is IFoo) ((IFoo)t).M()` (Mono boxes twice, IL2CPP once). Constrain the type parameter (`where T : IFoo`) and call the member on `T`: a constrained call boxes on no backend (a `using` on a struct `IDisposable` is such a call). Calling `GetHashCode`, `Equals` or `ToString` that the struct does not override boxes the receiver on Mono (32 B per `GetHashCode` of an all-`int` struct, 112 B with a `long` field; IL2CPP uses a stack fake box, still the slow base path, which allocates for every field other than `int`: 0 B for an all-`int` struct, 80 B per `GetHashCode` of a `{ int; long }` struct), and `Equals(object)` always boxes its argument: override them, with `IEquatable<T>`, on structs that are hashed, compared or logged. A method group of a struct instance method boxes a copy. A default interface method called on a struct runs on a boxed copy. Library "struct function" pipelines that test their functor with `box; isinst` box per element (Cistern.ValueLinq 0.0.11), and C# 15 `union` declarations box value-type cases.
  - Settled (2026-12-18, V01-F10 with Z680-F01): a non-overridden `GetHashCode` on a `{ int; long }` struct allocated 111 B and took about 500 ns per call on Mono, 80 B and 219 ns on IL2CPP (direct and through `where T : struct`), against 0 B with an override (E5); `if (t is IFoo) ((IFoo)t).M()` allocated 63 B on Mono and 31 B on IL2CPP. V01-F10 reads the IL2CPP bytes as "no fake box seen", but Z680-F01 (E5) measured 0 B for an all-`int` struct and 80-128 B for `float`, enum or nested-struct fields on IL2CPP; the 80 B match one boxed `long` (32 B) plus a one-element `object[]` (48 B) with IL2CPP's pad, so the fake box holds and the allocation is the base path boxing fields other than `int` (byte arithmetic, not isolated).
  - Settled (2026-12-18, V02-F20): a non-overridden `GetHashCode` allocated nothing on IL2CPP for all-`int` structs (8 and 16 B, 13-14 ns) and 80 B with a `long` field; Mono boxed the receiver even for all-`int` structs (32 B, 99-109 ns) and allocated 112 B with a `long` field (E5). Z680-F01's 0 B holds for IL2CPP only; the IL2CPP fake box holds, and V01-F10's "no fake box seen" reading is corrected.
- Do not apply when: cold code; Burst (rejects managed boxing).
- Backends: Mono and IL2CPP (Roslyn emits `constrained.` calls; boxing elision differs per backend); CoreCLR's box removal does not transfer.
- Mechanism: the language requires a boxing conversion to reach an interface or `object` member unless the call is constrained to a type parameter; removing it needs a JIT or AOT pattern match that Unity's backends lack (except IL2CPP's fake box for non-overridden `ValueType` members).
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Roslyn IL and spec (all backends) | E1, E4 | A16-F04 (E1, E4), A14-F08 (E4) | which struct calls box; `using` on struct `IDisposable` is constrained, no box |
  | Mono (probe and fork source) | E4, E1 | F03-F03 (E4, E1) | interface cast allocates and makes an IMT call; upstream peephole missing |
  | CoreCLR and design notes mapped to Unity | E2, E1, E4, E0 | E01-F02 (E2, E1, E4), C06-F15 (E2, E0), A14-F36 (E2, E1) | box removal is CoreCLR-only; DIMs run on a boxed copy; unions box value cases |
  | library on Mono and IL2CPP | E5, E4 | Z771-F02 (E5, E4) | struct-functor pipelines box per element |

- Conflicts: none.
- Knowledge target: knowledge/gc-allocation/boxing.md:18 (agrees; fixes.md: gc-allocation/boxing.md L— gap on default struct equality cost and generic-to-interface casts); knowledge/gc-allocation/boxing.md:22 (fixes.md: gc-allocation/boxing.md L22).
- Verify: Mono boxing of non-overridden `GetHashCode` on a struct receiver (A16-F04 did not re-verify it); IL2CPP elision of `box` + interface call (F03-F03 notes IL2CPP also boxes, not timed).
- Verify result (2026-12-17, class C: probe to build: "managed player" (Mono + IL2CPP Windows x64 Release): call a non-overridden `GetHashCode` on a struct receiver (direct, constrained generic and interface), and `box` + interface call, reading `GC.GetTotalMemory` deltas and ns per call; changes: ALLOC-28's Mono-box claim for non-overridden `GetHashCode` and its IL2CPP statement (fake box, no allocation, A16-F04 and A08-F11; F03-F03 says IL2CPP boxes).
- Verify result (2026-12-18, class C probed): Mono boxes a non-overridden `GetHashCode` (111 B per call) and so does IL2CPP (80 B, no stack fake box seen), so the IL2CPP statement should say it allocates; `if (t is IFoo) ((IFoo)t).M()` boxed twice on Mono and once on IL2CPP; constrained calls 0 B (V01-F10, E5).
- Verify result (2026-12-18, class C probed): holds: IL2CPP allocated nothing for a non-overridden `GetHashCode` on all-`int` structs (8 and 16 B, 13-14 ns) and 80 B with a `long` field; Mono boxed the receiver even for all-`int` structs (32 B, 99-109 ns) and allocated 112 B with a `long` field; Z680-F01's 0 B applies to IL2CPP only (V02-F20, E5).
- Also relevant: K04-F03 (homed in csharp-general) for unconstrained `Equals(T)`; Z680-F01 and D01-F09 (homed in csharp-general) for default struct equality costs; A08-F11 and K08-F13 (homed in compiler) for which casts are cheap; M01-F06 (homed in csharp-general).

### ALLOC-29: Find boxing in the IL or the Profiler; value types passed as `object` box even where no warning appears
- Class: default
- Rule: Passing a value type to an `object` parameter (`object.Equals(int)`, `ArrayList`, `Debug.Log(value)`, `StringBuilder.Append(object)`, interpolation holes at C# 9, `string.Format`) boxes, and compilers do not warn. Find it in CPU traces (`Box(...)` frames per backend), in IL (`box`), and with the Profiler's GC.Alloc column; enable Roslynator RCS1198 for interpolation holes and `Append(object)`. Some old box sources are gone: constant patterns (`n is 42`) compile to a compare, `o is 42` to a type test with no box. Others remain in Unity's class library: the non-generic `Array.Reverse(Array)` boxes every element of a value-type array (a netstandard 2.0 DLL or an `Array`-typed argument still binds to it). The .NET Framework "boxing costs 20 times a reference assignment" figure only shows the direction, not a Unity cost.
- Do not apply when: cold code.
- Backends: Mono and IL2CPP; Burst has no managed boxes.
- Mechanism: every box is a heap allocation through the runtime (ALLOC-04); unboxing is a type-checked copy.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Manual and IL (all backends) | E1, E4, E0 | A09-F09 (E1, E4), K03-F13 (E0, E4), M05-F04 (E4) | box sources and their trace names; constant patterns no longer box |
  | Unity class library IL | E4 | A13-F05 (E4) | non-generic `Array.Reverse` boxes per element |
  | analyzers | E4, E1 | N05-F07 (E4, E1) | RCS1198 fires on interpolation holes and `Append(object)` at C# 9 |
  | older .NET mapped to Unity | E2, E1, E4, E5 | D12-F08 (E2, E1, E4), F11-F03 (E1, E4, E5) | boxing and string-building tips hold; the ratios are not Unity numbers |

- Conflicts: none.
- Knowledge target: knowledge/gc-allocation/boxing.md:15 (fixes.md: gc-allocation/boxing.md L15); knowledge/gc-allocation/boxing.md:16 (agrees); knowledge/gc-allocation/managed-allocation-checklist.md:9 (fixes.md: gc-allocation/managed-allocation-checklist.md L9).
- Verify: none.
- Also relevant: STR-01 (strings-serialization.md) for interpolation at C# 9; N05-F16 (homed in measurement) on what IDE allocation viewers miss.

### ALLOC-30: In generic hot code test `T` with `typeof(T) == typeof(X)` and branch-only null checks; type patterns on an unconstrained `T` box on Mono
- Class: backend-specific (Mono boxes; IL2CPP folds most)
- Rule: For an unconstrained `T`, Roslyn starts `t == null`, `t is null`, `t is int`, `t is int i` and `t.Equals(x)` with a `box`. Both backends fold the box when a null test feeds a branch directly (`if (t == null)`), so write null checks only as `if`/`while` conditions, or add `where T : class`. Value forms (`bool b = t == null`) and type patterns box on Mono; IL2CPP folds most of them in specialized code. To specialize for known value types use `if (typeof(T) == typeof(int)) { int v = (int)(object)value; ... }`: allocation-free on both backends in specialized code. `a.Equals(b)` in `where T : struct, Enum` code boxes both operands on every backend; compare through the underlying integer or `UnsafeUtility.EnumEquals`. A nullable `T` boxes in generic type tests on Mono. Do not accept Roslynator RCS1165's rewrite of `t == null` to `EqualityComparer<T>.Default.Equals(t, default)`: for value types it changes the meaning and can box.
- Do not apply when: IL2CPP full generic sharing (`_fshared` bodies), where the idiom was not probed; reference-type instantiations (shared code, no box).
- Backends: Mono (folds only branch forms and the `typeof` idiom), IL2CPP specialized generics (folds most); Burst for the enum forms.
- Mechanism: Mono turns `ldtoken` + `GetTypeFromHandle` into a constant and `Type.op_Equality` into a pointer compare, and cancels `box T` + `unbox.any T`; its `box` + `isinst` fold exists only in the netcore build. IL2CPP sees a concrete `T` per value-type instantiation.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Roslyn IL (all backends) | E4, E0 | A14-F06 (E4, E0) | a type pattern on `T` emits two boxes |
  | Mono and IL2CPP | E4, E1 | A16-F13 (E4, E1), A18-F06 (E4, E1), N01-F13 (E1, E4) | per-backend folding; the `typeof` idiom is allocation-free; null-check inspection |
  | Mono, IL2CPP, Burst (enum) | E4, E2, E1, E0 | E09-F05 (E4, E2, E1, E0) | generic enum `Equals` boxes both operands |
  | CoreCLR mapped to Unity | E2, E1, E4, E0 | E07-F02 (E2, E1, E4), E07-F22 (E2, E1, E0) | .NET 9 box removals do not exist in Unity; branch-form null checks are free on both backends |

- Conflicts: settled: A14-F06 left open whether the backends fold the `typeof` idiom; A18-F06 shows both do in specialized code.
- Knowledge target: knowledge/gc-allocation/boxing.md:22 (fixes.md: gc-allocation/boxing.md L22); fixes.md: gc-allocation/boxing.md L— gap (generic-to-interface casts); missing: no knowledge file gives the `typeof(T)` specialization idiom.
- Verify: the `typeof` idiom under IL2CPP full generic sharing (A18-F06 did not probe it).
- Verify result (2026-12-17, class C: probe to build: "managed player" (IL2CPP with and without full generic sharing, `Code Generation` at OptimizeSize, Windows x64 Release): the `typeof(T) == typeof(int)` idiom in a hot generic method, generated C++ of the shared body plus ns per call and allocation deltas; changes: ALLOC-30's "allocation-free on both backends" for the typeof idiom (A18-F06 probed only specialized generics).
- Verify result (2026-12-18, class C probed): holds: the `typeof` idiom allocated nothing under IL2CPP full generic sharing (OptimizeSize) too, at about 10 ns per call against 1.4 ns specialized (V01-F11, E5).
- Also relevant: F05-F01 and F05-F11 (homed in compiler) for `typeof(T)` folding; E05-F12 and F01-F02 (homed in algorithms-collections) for nullable-enum and enum comparers; K04-F03 (homed in csharp-general); N05-F09 (homed in ALLOC-31) for RCS1165.

### ALLOC-31: Write enum flag tests as bit operations; `Enum.HasFlag` boxes on Mono unless the flag is a constant
- Class: backend-specific (Mono)
- Rule: `f.HasFlag(flag)` boxes both operands in IL. IL2CPP turns every `HasFlag` into a bit test; Unity's Mono removes the boxes only when the flag argument is a constant of the same enum type, so `f.HasFlag(g)` with a variable `g` allocates twice and makes a slow call. Write `(f & flag) == flag` (or `!= 0` for any bit) in shared code: free on every backend and Burst-compatible. Set Meziantou MA0192 (which rewrites bit tests into `HasFlag`) to `none` for Unity code; Roslynator RCS1096 (the reverse rewrite) helps Mono-targeted code and is neutral on IL2CPP.
- Do not apply when: IL2CPP-only code (neutral there); constant flag arguments on Mono (already folded).
- Backends: Mono (boxes with variable flags), IL2CPP (always a bit test), Burst (bit form).
- Mechanism: `HasFlag` takes `Enum`, a class, so the language requires the boxes; removal is a backend pattern match (Mono's intrinsic needs a boxed constant as the second argument).
- Evidence: Mono and IL2CPP E4/E1 A16-F15 (E4, E1), N04-F10 (E4), N05-F09 (E4, E1); CoreCLR mapped to Unity E2/E4/E1 E01-F03 (E2, E4, E1).
- Conflicts: none.
- Knowledge target: missing: no knowledge file mentions `HasFlag`; proposed addition to knowledge/gc-allocation/boxing.md.
- Verify: none.

### ALLOC-32: Write `default(T)` instead of `new T()` for structs, and use a cached factory for classes; on IL2CPP `new T()` is a reflection call plus a box
- Class: backend-specific (IL2CPP)
- Rule: Both `where T : new()` and `where T : struct` forms of `new T()` compile to `Activator.CreateInstance<T>()`. Unity's Mono JIT replaces it with zero-initialization for a value type without a default constructor in non-shared code; IL2CPP keeps the call, whose body does a reflection lookup, creates a boxed object and copies it out: a heap allocation and a reflection call per `new T()` for a plain struct. Write `default(T)` for structs; for classes take a cached factory delegate or a pooled instance.
- Do not apply when: cold code; Mono-only code with struct `T` (already zero-initialized).
- Backends: IL2CPP (generated C++), Mono (JIT intrinsic).
- Mechanism: Roslyn has no struct-specific lowering for `new T()`; only Mono's JIT pattern-matches it.
- Evidence: Mono and IL2CPP E4/E1 A16-F14 (E4, E1).
- Conflicts: none.
- Knowledge target: missing: no knowledge file covers `new T()` (fixes.md Gaps: sweep "`new T()`, finalizers and leak tests").
- Verify: whether the newer CoreLib-based class library changes the IL2CPP body (A16-F14 left it open).
- Verify result (2026-12-17, class E: Mark must provide a Unity install that ships a CoreLib-based class library (6.7 LTS or later; K12-F06 puts it in the Unity 7 IL2CPP player, none in 6.6) and say whether ALLOC-32 should be re-checked there; nothing can change on 6000.6.11f1 (K12-F06, E1).
- Also relevant: M05-F05 (homed in csharp-general) for measured `new T()` costs on both backends.

### ALLOC-33: Enumerate concrete collections in hot code; interface-typed `foreach`, iterator methods, repeated enumeration and `foreach` over a Transform allocate
- Class: default
- Rule: `foreach` over a `List<T>`, `Dictionary<,>`, `HashSet<T>` or array typed as itself binds the public struct enumerator and allocates nothing at C# 9. The same loop through `IEnumerable<T>` or `IList<T>` boxes the enumerator once per loop (48 B on Unity's Mono and IL2CPP) and makes two interface calls per element; non-generic collections allocate a class enumerator. Every call to a `yield` method allocates its iterator object, and every pass over an `IEnumerable<T>` allocates a new enumerator, so enumerating twice allocates twice (Rider's `PossibleMultipleEnumeration` is a real cost here). `foreach (Transform child in t)` allocates a class enumerator per loop and makes two native calls per child: use `for` over `childCount` with `GetChild(i)`. Keep parameters typed as the concrete collection or a span; type-test for a known collection type before falling back to the interface. Pre-creating a coroutine `IEnumerator` moves only the iterator allocation, not the rest. Library materialisation (ZLinq `ToArray` with an unknown count) rents pool segments that Unity's shared pool drops after every collection; prefer filling a caller-owned array or list.
- Do not apply when: cold code; the static type is already the concrete collection.
- Backends: Mono and IL2CPP (Roslyn lowering; both timed on x64); Burst iterates native containers without these costs.
  - Settled (2026-12-18, V01-F12): IL2CPP boxes the `List<int>` enumerator at the same 48 B per loop through `IEnumerable<T>` or `IList<T>`, at 9.0-9.3 ns per element against 1.17 ns for the struct enumerator (Mono 7.6-7.9 against 3.6 ns), E5.
- Mechanism: without escape analysis or guarded devirtualization (ALLOC-04), an interface `GetEnumerator()` must return a heap object; an iterator method lowers to a class with its locals as fields; `Transform.GetEnumerator` returns a private class.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Roslyn IL and spec (all backends) | E1, E4 | A16-F11 (E1, E4), N01-F05 (E1, E4) | iterator object per call; enumerator per pass |
  | Mono (probe) | E5, E2 | M03-F04 (E5, E2) | boxed `List<T>.Enumerator` via `IEnumerable<T>`, per-element cost |
  | Unity CoreModule (6.6 source) | E4 | B19-F12 (E4) | Transform `foreach` allocates a class enumerator, two native calls per child |
  | historical and library | E3, E4, E1, E5 | K07-F10 (E3, E4), J02-F15 (E1, E5) | 2015-2017 hidden-garbage list re-checked for 6.6; ZLinq `ToArray` segments |

- Conflicts: settled: write-zero-alloc-pools-boxing-logging.md lists Transform under boxing; B19-F12 shows a class allocation, not boxing (pilot loops.md Coverage note).
- Knowledge target: knowledge/gc-allocation/linq-iterators.md:5 (agrees); knowledge/gc-allocation/linq-iterators.md:3 (agrees; fixes.md: gc-allocation/linq-iterators.md L3); knowledge/csharp-rules/write-zero-alloc-pools-boxing-logging.md:6 (fixes.md: csharp-rules/write-zero-alloc-pools-boxing-logging.md L6); rules/unity-csharp-core.md:14 (fixes.md: rules/unity-csharp-core.md L14); fixes.md: gc-allocation/enumerator-boxing-coverage.md L— gap (Transform `childCount`/`GetChild`).
- Verify: the boxed enumerator size and per-element cost on IL2CPP.
- Verify result (2026-12-17, class C: probe to build: "managed player" (IL2CPP Windows x64 Release, Mono for comparison): `foreach` over `List<T>` typed as `IEnumerable<T>` and `IList<T>`, 1 million iterations, `GC.GetTotalMemory` delta per loop and ns per element; changes: ALLOC-33's "48 B on Unity's Mono" (adds the IL2CPP size) and its Backends line.
- Verify result (2026-12-18, class C probed): holds; IL2CPP boxes the enumerator at the same 48 B per loop and costs 9.0-9.3 ns per element against 1.17 ns for the struct enumerator (V01-F12, E5).
- Also relevant: LOOPS-05 (loops.md) for loop shapes; K08-F03 (homed in loops) and A16-F07 (homed in loops); C12-F13 and E03-F19 (homed in csharp-general) for LINQ.

### ALLOC-34: Hoist Unity APIs that return arrays or strings out of loops and use the overloads that fill a caller-owned list or array
- Class: default
- Rule: Every Unity API that returns an array returns a new copy per access: `GetComponents*`, `FindGameObjectsWithTag`, `mesh.vertices`/`normals`/`uv*`/`colors`/`triangles` (each also costs native checks, so `mesh.vertices[i]` in a loop copies the whole channel per element), `renderer.sharedMaterials`, `Input.touches`, `Camera.allCameras`. Use the `List<T>` overloads (`GetComponents(list)`, `GetVertices(list)`, `GetSharedMaterials(list)`), which write into the list's backing array and allocate only when its capacity is too small: pre-size the list for the peak. Array-filling overloads stop at the array length and drop the rest. `renderer.material`/`materials` also instantiate copies the caller must destroy (ALLOC-19). `name` and `tag` build a new managed string on every read: cache names, compare tags with `CompareTag`. `Camera.main` has no managed cache in 6.6 (a native lookup per access): cache it. Keep collections in fields and `Clear()` them instead of `new` per frame (and first ask whether the collection is needed). Design your own APIs the same way: no array-returning properties, offer fill-a-list or span methods.
- Do not apply when: initialization code; results whose count must be complete and unbounded (use a list, not an array).
- Backends: Mono and IL2CPP, all platforms (6.6 source and player IL).
- Mechanism: engine data lives in native memory; the binding layer marshals each result into a fresh managed array or string; list overloads write native results straight into `List<T>`'s internal array and set its count.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Unity bindings (6.6 source, player IL) | E4, E1 | B19-F07 (E4), B19-F08 (E4), B19-F20 (E4), B19-F21 (E4), B19-F16 (E4, E1) | plural queries, list overloads, mesh and material getters, `Camera.main` |
  | Manual and analyzers | E1, E4, E0 | A09-F11 (E1, E4, E0), A09-F06 (E1), N04-F04 (E4, E1), D01-F19 (E1, E4) | copies per access; hygiene list; UNT rules hold in 6.6; CA1819 matches Unity's own APIs |
  | historical (book) | E3, E4 | K04-F20 (E3, E4), K04-F01 (E3, E4) | `name`/`tag` allocate per read; keep and `Clear()` collections |

- Conflicts: none.
- Knowledge target: knowledge/gc-allocation/unity-api-allocations.md:6, :7, :8, :9, :12 (agrees); knowledge/gc-allocation/managed-allocation-checklist.md:5 and :6 (agrees); knowledge/unity-api/antipatterns-b1-b9.md:7 (fixes.md: unity-api/antipatterns-b1-b9.md L7); fixes.md: gc-allocation/unity-api-allocations.md L— gap (Unity 6 APIs).
- Verify: none.
- Also relevant: B19-F04 (homed in strings-serialization) for string results; N02-F08 (homed in strings-serialization) for tag comparison; Z762-F06 (homed in measurement) for `Camera.main` rules; K03-F06 (homed in interop-unsafe).

### ALLOC-35: Query physics into reused buffers: 3D `*NonAlloc` (current), 2D the `ContactFilter2D` overloads; keep collision callbacks reused
- Class: default
- Rule: `Physics.RaycastAll`, `SphereCastAll`, `CapsuleCastAll`, `BoxCastAll` and `Overlap*` return a new array per call; the 3D `*NonAlloc` variants are current in 6.6 and fill a caller-owned array (sized for the maximum hit count, kept in a field), dropping hits beyond its length; use `Physics.Raycast` without a hit when only yes or no matters (10-14% cheaper when the ray hits, no cheaper on a miss; neither form allocates). In 2D every `*NonAlloc` method is `[Obsolete]` (warning) and hidden; use the `Raycast`/`Linecast`/`Overlap*` overloads that take a `ContactFilter2D` and an array or `List<T>`. Analyzer quick fixes that rewrite 2D calls to NonAlloc trade an allocation for an obsolete call. Keep `Physics.reuseCollisionCallbacks` on (the default), or every `OnCollision*` allocates a `Collision`. `Physics.ContactEvent` is cheaper than callbacks only with `Physics.invokeCollisionCallbacks = false`; with the default both paths run.
  - Settled (2026-12-18, V01-F13): with 16 box colliders, the hit-less `Physics.Raycast` took 334 against 372 ns (Mono) and 254 against 296 ns (IL2CPP) when the ray hit and the same on a miss (222/234 and 122/121 ns), with no allocation in any form (E5); in scenes with many colliders the broad phase takes a larger share, so the saving shrinks.
- Do not apply when: initialization code; batched queries through `RaycastCommand` (separate path).
- Backends: built-in 3D physics (PhysX) and Physics2D on Mono and IL2CPP; ContactEvent timings from release players on Windows x64.
- Mechanism: array-returning queries marshal results into a new array; the managed collision dispatcher messages both sides of every reported pair unless callbacks are off globally.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | PhysicsModule and Physics2DModule (6.6 source, player IL) | E4 | B19-F17 (E4), B19-F19 (E4) | 3D NonAlloc current; 2D NonAlloc obsolete with named replacements |
  | analyzers and book | E1, E4, E0 | N02-F06 (E1, E4), K03-F30 (E0, E4) | `PreferNonAllocApi` maps 2D calls to obsolete methods; NonAlloc and callback reuse |
  | release players | E5, E4 | Z094-F15 (E5, E4) | ContactEvent against callbacks per setting |

- Conflicts: none.
- Knowledge target: knowledge/gc-allocation/unity-api-allocations.md:5 (fixes.md: gc-allocation/unity-api-allocations.md L5); knowledge/physics/physics-colliders-2d.md:10 (fixes.md: physics/physics-colliders-2d.md L10); knowledge/physics/physics.md:11 (fixes.md: physics/physics.md L11); knowledge/workflows/zero-gc-plan.md:18 (fixes.md Conflicts: Physics2D NonAlloc); knowledge/unity-api/antipatterns-b1-b9.md:13 (fixes.md: unity-api/antipatterns-b1-b9.md L13).
- Verify: whether the hit-less `Physics.Raycast` native path is cheaper (B19-F17: not visible).
- Verify result (2026-12-17, class C: probe to build: "managed player" (Mono + IL2CPP Windows x64 Release, a scene with colliders): time `Physics.Raycast` with and without an `out RaycastHit` for hits and misses, median of repeated runs; changes: ALLOC-35's advice to use the hit-less overload when only yes or no matters (kept as a cost claim only if it is cheaper; B19-F17 could not see it, E0).
- Verify result (2026-12-18, class C probed): holds for hits only: the hit-less `Physics.Raycast` was 10-14% cheaper when the ray hit (Mono 334 against 372 ns, IL2CPP 254 against 296) and no cheaper on a miss (V01-F13, E5).

### ALLOC-36: Strip hot-path logging at compile time with your own `[Conditional]` wrapper; `Debug.Log` allocates even for a literal and runs in release players
- Class: default
- Rule: When the log type is allowed, `Debug.Log(message)` allocates at least an `object[]` and a new formatted string even if `message` is already a string, then the native logger collects a stack trace unless disabled. `Debug.Log` is not `[Conditional]`, so it runs in release players; with `logEnabled = false` or a filter the call-site work (argument building, boxing) still runs. Route hot-path logs through your own `[Conditional("...")]` method so the whole call, arguments included, is removed; for logs that stay, cut stack-trace cost per call (`LogOption.NoStacktrace`) or per log type in Player settings. Logging libraries are not free either: ZLogger's enabled path allocated 96 B per call on Mono and 32 B on IL2CPP in Development players.
- Do not apply when: logs off hot paths; error logs that must stay in release.
- Backends: Mono and IL2CPP (6.6 source and player CoreModule IL); ZLogger 2.6.2 measured on Windows x64 Development players.
- Mechanism: `Debug.Log` goes through `Logger.Log`, `GetString`, a new `object[]` and `string.Format("{0}", args)` before the native call.
- Evidence: Unity CoreModule E4 B19-F22 (E4); ZLogger on Mono and IL2CPP E5/E4/E1 J06-F21 (E5, E4, E1).
- Conflicts: none.
- Knowledge target: knowledge/csharp-rules/write-zero-alloc-pools-boxing-logging.md:6 and :8 (fixes.md: csharp-rules/write-zero-alloc-pools-boxing-logging.md L6, L8); knowledge/unity-api/antipatterns-b10-b17.md:11 (fixes.md: unity-api/antipatterns-b10-b17.md L11); knowledge/zero-gc/string-system.md:8 (fixes.md: zero-gc/string-system.md L8); knowledge/unity-api/code-hygiene.md:17 (fixes.md: unity-api/code-hygiene.md L17).
- Verify: none.
- Also relevant: K04-F26 (homed in strings-serialization); J06-F27 and J06-F29 (homed in strings-serialization) for ZLogger timings and stack traces; Z762-F07 (homed in measurement).

### ALLOC-37: Cache `WaitForSeconds` freely; cache `WaitForSecondsRealtime` only per coroutine
- Class: hard (correctness)
- Rule: In 6.6 `WaitForSeconds` holds only its duration, so one cached instance can serve any number of coroutines. `WaitForSecondsRealtime` is a `CustomYieldInstruction` with per-wait state (`m_WaitUntilTime`, set on the first poll and reset when the time is reached): one instance shared by coroutines that wait at the same time makes them wake at the wrong time. Cache it per coroutine (a local before the loop) or per owner that never runs two such waits at once. The Microsoft.Unity.Analyzers rule UNT0038 and its code fix treat both types alike and move the instance to a static field: do not accept that fix for `WaitForSecondsRealtime`. In async code `Awaitable.WaitForSecondsAsync` avoids the question.
- Do not apply when: none.
- Backends: Mono and IL2CPP (managed CoreModule code); not Burst.
- Mechanism: the scheduler polls `keepWaiting` through `MoveNext` each frame, and the shared field is mutated by every coroutine that polls it.
- Evidence: Unity CoreModule IL E4/E0 N04-F05 (E4, E0).
- Conflicts: none.
- Knowledge target: knowledge/csharp-rules/write-zero-alloc-pools-boxing-logging.md:7 (fixes.md: csharp-rules/write-zero-alloc-pools-boxing-logging.md L7, an unverified audit claim that N04-F05 now supports); knowledge/gc-allocation/coroutines-async.md:4-6 (agrees for `WaitForSeconds`); knowledge/unity-api/antipatterns-b10-b17.md:8 (agrees for `WaitForSeconds`).
- Verify: none.

### ALLOC-38: Do reflection in the Editor or at build time; runtime reflection objects are kept and scanned for the app's life, and type names build new strings
- Class: default
- Rule: Mono and IL2CPP cache every `System.Reflection` object they create and never collect it, so APIs that create many (`Assembly.GetTypes`, `Type.GetMethods`) add permanent heap and mark work. `Type.Name`, `ToString()` and `AssemblyQualifiedName` build a new string per access in Unity (.NET 10 caches the latter; Unity does not). Scan in the Editor, generate code or tables, and cache any type name you need at run time.
- Do not apply when: one-time initialization where the retained objects are acceptable.
- Backends: Mono and IL2CPP, all platforms.
- Mechanism: the runtimes keep reflection objects in caches that are never freed, so every collection scans them.
- Evidence: Mono and IL2CPP E1/E4/E2 A09-F23 (E1, E4), E08-F19 (E2, E4, E1).
- Conflicts: none.
- Knowledge target: knowledge/gc-allocation/managed-allocation-checklist.md:11 (agrees; extends with type-name strings).
- Verify: none.
- Also relevant: COMPAT-13 and COMPAT-14 (unity-compat.md); E04-F23 (homed in csharp-general).

### ALLOC-39: Use `UnityEngine.Pool` knowing its limits: `defaultCapacity` creates nothing, `maxSize` caps only idle objects, the double-release check runs only in the Editor, and it is main-thread only
- Class: default
- Rule: `ObjectPool<T>.Get` calls `createFunc` whenever the pool is empty, without limit, so live objects are unbounded; `maxSize` (default 10,000) only limits how many inactive objects `Release` keeps and destroys the surplus through `actionOnDestroy`; `defaultCapacity` (default 10) only sizes the internal list and creates no objects, so prewarm explicitly during loading (Get then Release up to the expected peak). `collectionCheck` exists only in the Editor; add your own debug-only check if players must detect double releases. The pools are not thread-safe. Treat pool size and overflow as design: size critical pools so they never overflow, refuse or evict for cosmetic objects (particles, quiet sounds), and keep one pool per object type as a memory budget; set `maxSize` to the real peak so a burst does not stay resident. A free list threaded through dead slots (a `next` index in each struct or object) gives O(1) get and release without a side table.
- Do not apply when: worker-thread code (use a thread-safe pool of your own); objects cheap to create and rare.
- Backends: Mono and IL2CPP (player CoreModule IL, Android IL2CPP variant); free-list pattern also Burst over struct slots.
- Mechanism: the pool's backing list plus a one-slot fresh-release cache; release into a full pool calls `actionOnDestroy`.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Unity CoreModule (Manual, player IL) | E1, E4 | A09-F13 (E1, E4), L01-F12 (E1, E4) | callbacks, Editor-only collection check, main thread only, retention trade-off |
  | Unity CoreModule IL and pattern | E2, E4 | I02-F08 (E2, E4) | `Get` unbounded, `maxSize` caps idle objects, `defaultCapacity` creates nothing; overflow policies |
  | general pattern | E2, E1 | I02-F07 (E2, E1), I02-F09 (E2, E1) | why pool on a non-compacting heap; free list through dead slots |

- Conflicts: none.
- Knowledge target: knowledge/gc-allocation/pooling.md:14 (fixes.md: gc-allocation/pooling.md L14); knowledge/gc-allocation/pooling.md:21 (fixes.md: gc-allocation/pooling.md L21); knowledge/gc-allocation/pooling.md:25 (fixes.md: gc-allocation/pooling.md L25); fixes.md: gc-allocation/pooling.md L— gap (main thread only); knowledge/zero-gc/pool-family.md:21 (fixes.md: zero-gc/pool-family.md L21); knowledge/gc-allocation/pooling.md:27 (agrees).
- Verify: none.

### ALLOC-40: Clear reference slots when an object or array goes back to a pool, and reinitialize every field when it comes out
- Class: hard (correctness)
- Rule: A recycled object or array still holds its previous life's state. On release, null the reference fields (and unsubscribe events, stop coroutines) so the pool does not keep the previous user's object graph alive, add it to every full mark and block its heap blocks from being unmapped; on get, set every field. In your own array-backed stacks, ring buffers and free lists clear the vacated slot on pop (`buffer[--count] = default`), and clear the used range of a rented array of references before `Return` (`ArrayPool<T>.Return` does not clear by default). Skip clearing for unmanaged element types: no references, nothing retained (Unity's `List<T>.Clear` skips it too). A debug mode that fills released slots with a marker value finds forgotten fields.
- Do not apply when: unmanaged element types (clearing only costs stores).
- Backends: Mono and IL2CPP; Burst and native containers hold no GC references.
- Mechanism: Boehm marks everything reachable from any slot of a live array or pooled object; each cleared reference slot is itself a store and pays the write barrier under Incremental GC (ALLOC-10).
- Evidence: Mono and IL2CPP E1 K12-F03 (E1); general pattern E2 I02-F10 (E2).
- Conflicts: none.
- Knowledge target: knowledge/zero-gc/pool-family.md:22 (agrees); knowledge/memory-layout/advanced-allocation.md:5 (agrees); knowledge/gc-allocation/pooling.md:18 (fixes.md: gc-allocation/pooling.md L18).
- Verify: none.
- Also relevant: A09-F12 (homed in algorithms-collections) for `List<T>.Clear`.

### ALLOC-41: Pool only what profiling shows; for a collection rebuilt every frame by one owner, keep one instance and `Clear()` it
- Class: default
- Rule: A pool turns garbage into retained live data: a large cache or pool of managed references is re-marked on every full collection and keeps the heap at its peak. Before adding a pool or cache, check that it cannot grow without bound, that it does not live much longer than it is useful, and that it needs no caller hints; otherwise move it closer to the caller that knows the lifetime. For a collection one owner rebuilds every frame, a resident `List<T>` cleared and kept is both fastest and allocation-free (1,000 adds: 2.8 / 1.8 ns per `Add` on Mono / IL2CPP against 21.7 / 8.0 ns and 14.9 KB for a new list each time, and 4.9-6.0 / 2.8-3.1 ns for Collections.Pooled's `PooledList<T>`). Pooled collections fit temporaries whose owner or size varies. Collections.Pooled is unmaintained since 2019 and its netstandard 2.0 build clears value-type arrays on every return. A pre-created coroutine `IEnumerator` serves exactly one run (an iterator cannot be reset), and `StartCoroutine` still allocates a `Coroutine` per call.
- Do not apply when: objects whose creation is expensive or frequent (projectiles, effects, UI rows): pool them (ALLOC-39).
- Backends: Mono and IL2CPP (x64 timings on the test machine).
- Mechanism: Boehm's mark cost scales with live reference-holding data (ALLOC-09); a reused list keeps its backing array, so `Add` after `Clear` never grows it.
- Evidence: guidance E1/E4 C09-F02 (E1, E4); Mono and IL2CPP E5/E4/E1 J09-F15 (E5), J09-F14 (E4, E1); historical E3 K04-F07 (E3, E1, E4, E0); K04-F01 (homed in ALLOC-34).
- Conflicts: none.
- Knowledge target: knowledge/gc-allocation/pooling.md:3 (agrees; extends with retention); knowledge/zero-gc/pool-family.md:7 (fixes.md: zero-gc/pool-family.md L7); knowledge/gc-allocation/coroutine-cost-lifetime.md:5 (fixes.md: gc-allocation/coroutine-cost-lifetime.md L5).
- Verify: none.
- Also relevant: C02-F23 (homed in measurement) on measuring before adding a pool.

### ALLOC-42: Keep per-frame scratch buffers resident or in a pool you own; `ArrayPool<T>.Shared` in Unity suits occasional and worker-thread use
- Class: backend-specific (Mono trims every collection), benchmark-dependent
- Rule: Unity's class library ships the .NET Core 3.0 `TlsOverPerCoreLockedStacksArrayPool<T>`: 17 power-of-two buckets up to 1,048,576 elements (larger rents allocate and are dropped on return); one thread-local array per bucket, then locked per-core stacks of 8 arrays, and since every thread starts at the same stack they all contend on one lock; `Rent` and `Return` are virtual calls. Its trim callback runs after every collection at permanently "high" pressure and empties the thread-local slots, so on Mono a buffer rented and returned every frame is re-allocated after each GC (and once more per extra bucket size), an allocation stream that zero-allocation tests miss when no collection happens during the test; IL2CPP did not re-trim 1024-element `byte` and `char` or 64K-`char` arrays, in a probe host or in players (at most one new array in 10 forced and none in about 1,400 automatic collections), but in players it re-allocated a 64 KB `byte[]` after most forced and some automatic collections (cause not isolated). On the test machine (Mono x64) `Shared` rent plus return cost 25-60 ns flat up to 2^20 elements and beat `new byte[n]` at every size from 16 bytes (with a 256 MB heap: n=16 25 against 45 ns, n=1024 52 against 596 ns; IL2CPP not timed there); `ArrayPool.Create()` pools (one `SpinLock` per bucket, no trimming) cost 70-160 ns and were slower than `new` below about 128 bytes, but keep arrays across collections and serve arrays above 2^20 elements. `MemoryPool<T>.Shared` allocates an owner object per `Rent` and hands out the whole bucket array; `SpanOwner<T>` is a 0 B lease over `ArrayPool`, `MemoryOwner<T>` allocates its owner. Rules: per-frame main-thread scratch goes in a resident field or a small pool owned by the system that uses it; more than about 8 arrays per core of one size checked out at once need their own pool; use `Shared` for occasional use and worker threads; slice rented arrays to the requested length (they are larger and not zeroed).
- Do not apply when: one-off buffers at load time; code outside Unity (CoreCLR's pool trims by age and real pressure).
- Backends: Mono (timed x64, trims after every collection), IL2CPP (same IL; timed in a probe host; re-trim not observed for 1024-element and 64K-`char` arrays in that host or in Windows x64 players; a 64 KB `byte[]` was re-allocated after most forced and some automatic collections in those players); not Burst.
- Mechanism: the trim callback is a `Gen2GcCallback` finalizer object that Boehm runs after every collection, and the class library's internal `GC.GetMemoryInfo` is a zero stub, so pressure always reads as high.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | Unity class library (IL, Mono runs) | E4 | D08-F10 (E4), D08-F09 (E4) | pool design, trim after every collection on Mono; `MemoryPool` owner per rent |
  | Mono and IL2CPP (timed) | E5, E4, E1, E2 | Z031-F02 (E5, E4, E1), M01-F01 (E5, E2), M01-F02 (E5, E4, E2), J09-F06 (E5, E1) | lock-free first array, locked stacks; rent and return against `new`; `Create()` cost; `SpanOwner` and `MemoryOwner` |
  | IL2CPP (probe host) | E5, E4 | J09-F16 (E5, E4) | pooled arrays reused after forced collections on IL2CPP, not on Mono |
  | CoreCLR mapped to Unity | E1, E4, E2 | Z118-F01 (E1, E4), E04-F21 (E2, E4) | later pool changes (32 arrays per core, uninitialized arrays, age-based trim) that Unity lacks |

- Conflicts: settled: D08-F10 (Mono trims every collection) against J09-F16 (an IL2CPP embedding host kept reusing pooled arrays), by an IL2CPP player test. Settled: Z031-F02's reading of dotnet/runtime #121851 is corrected by Z118-F01 (the PR narrowed uninitialized rents; it did not introduce them).
  - Settled (2026-12-18, V01-F14): both findings hold, per backend: in Windows x64 players one `Rent(1024)`/`Return` per frame was re-allocated after each forced collection on Mono (10 of 10) and at most once per frame with automatic collections (117 new arrays in 400 frames), while IL2CPP took one new array in 10 forced and none in about 1,400 automatic collections (E5); the IL2CPP cause is not isolated.
  - Settled (2026-12-18, V02-F18): `ArrayPool<char>.Shared` (ZString's pool) behaves like the byte pool on Mono (a 64K-char buffer re-allocated after each of 10 forced collections and up to every frame under steady garbage; 1024-char runs bimodal); on IL2CPP the char pool re-allocated once in 10 forced and never in about 1,460 automatic collections, but a 64 KB `ArrayPool<byte>` buffer took 6 arrays in 400 frames with 10 forced collections (5 re-allocations counting the first rent as one) and 54-58 with about 1,500 automatic ones (E5). J09-F16's "kept reusing" holds for char and 1024-element buffers, not for 64 KB byte buffers.
- Knowledge target: knowledge/gc-allocation/pooling.md:18 (fixes.md: gc-allocation/pooling.md L18); knowledge/zero-gc/three-tier-buffers.md:8 (fixes.md: zero-gc/three-tier-buffers.md L8); knowledge/memory-layout/advanced-allocation.md:3 (fixes.md: memory-layout/advanced-allocation.md L3, "medium uses ArrayPool"); knowledge/csharp-rules/write-zero-alloc-strings-closures-buffers.md:6 (fixes.md: csharp-rules/write-zero-alloc-strings-closures-buffers.md L6, pools); knowledge/zero-gc/pool-family.md:14 (fixes.md: zero-gc/pool-family.md L14); knowledge/zero-gc/ci-allocation-assertions.md:34 (missing condition; see New errors).
- Verify: an IL2CPP player that rents and returns per frame across collections (fixes J09-F16 against D08-F10).
- Verify result (2026-12-17, class C: probe to build: "managed player" (IL2CPP Windows x64 Release, Mono for comparison): rent and return one `ArrayPool<T>.Shared` buffer per frame across forced collections, count array identity changes and allocation deltas; changes: ALLOC-42's "re-allocates after every GC on Mono" and the IL2CPP statement (J09-F16 saw IL2CPP reuse 18/19 and 10/10 in an embedding host, not a Unity player; D08-F10 is IL only).
- Verify result (2026-12-18, class C probed): holds in players: Mono re-allocated the per-frame `Shared` buffer after each forced collection (and at most once per frame with automatic ones), IL2CPP once in 10 forced and never in about 1,400 automatic collections (V01-F14, E5).
- Verify result (2026-12-18, class C probed): `ArrayPool<char>.Shared` (ZString's pool) matches the byte pool on Mono: a 64K-char buffer was re-allocated after each of 10 forced collections in all runs, and up to every frame under steady garbage; on IL2CPP the char pool re-allocated once in 10 forced collections and never in about 1,460 automatic ones, but a 64 KB `ArrayPool<byte>` buffer was re-allocated after 6 of 10 forced and about 57 of 1,500 automatic collections, so the IL2CPP "did not re-trim" needs the condition "char buffers and small byte buffers" (V02-F18, E5).
- Also relevant: A13-F07 (homed in concurrency) for the shared stack index; C02-F13 (homed in compiler); M01-F03 (homed in unity-compat) for the `BufferAllocated` event.

### ALLOC-43: Return a pooled buffer exactly once, and only when nothing (span, pointer, job, callback or pending I/O) still uses it
- Class: hard (correctness)
- Rule: After `ArrayPool<T>.Return` (or a `UnityEngine.Pool` release, or `NativeArray.Dispose`) the memory can be handed out again at once, so any span, pointer, job or pending async operation still referring to it corrupts someone else's data silently; returning twice hands one array to two users. Return in `finally` only when no other party can still hold the buffer after an exception; otherwise let a managed array be collected, or dispose after the consumer completes. Make ownership explicit: an owner type that remembers the requested length and swaps the array out (`Interlocked.Exchange`) before returning makes double disposal harmless; for writers, let the buffer owner hand out spans (`IBufferWriter<T>`, a reused `ArrayBufferWriter<T>`) instead of building and copying intermediate arrays. Pin buffers for the whole native operation (a `Memory<T>` alone does not pin), and keep steady-state I/O paths allocation-free (handshake-time allocations are acceptable).
- Do not apply when: buffers never shared beyond one synchronous method.
- Backends: Mono and IL2CPP (netstandard 2.1 types present; no System.IO.Pipelines); Collections catches `NativeArray` misuse only with safety checks.
- Mechanism: pools hand out the same array object; nothing tracks outstanding views of it.
- Evidence: guidance E1 D04-F21 (E1); guidance mapped to Unity E1/E4 C12-F06 (E1, E4), C02-F36 (E1, E4); older .NET mapped to Unity E2/E4 M02-F05 (E2, E4).
- Conflicts: none.
- Knowledge target: knowledge/gc-allocation/pooling.md:17 (fixes.md: gc-allocation/pooling.md L17); knowledge/csharp-rules/write-zero-alloc-strings-closures-buffers.md:6 (fixes.md: csharp-rules/write-zero-alloc-strings-closures-buffers.md L6, "always return them in finally/using"); rules/unity-csharp-core.md:14 (fixes.md: rules/unity-csharp-core.md L14, "pools returned in finally/using"); knowledge/zero-gc/three-tier-buffers.md:8 (agrees: slice to the requested length).
- Verify: none.
- Also relevant: D08-F07 and D08-F08 (homed in csharp-general) for `Memory<T>` ownership; C06-F20 (homed in interop-unsafe) for pinning.

### ALLOC-44: Before adopting a library pool, check its bound, its thread behaviour and what it keeps after a burst
- Class: default
- Rule: Library pools trade allocation for retained memory on their own terms. UniTask's pools are unbounded intrusive stacks behind a try-lock: under contention they allocate instead of waiting, and peak concurrency per async method stays resident for the session unless capped (`TaskPool.SetMaxPoolSize`; a cap set later trims the pool at that method's next burst). .NET's pooled async builders bound their cache at one box per thread plus one per core; a custom builder should do the same. Microsoft.IO.RecyclableMemoryStream never drops free buffers by default (set both maximum free sizes), creates a `Guid` per stream unless given one, and has a leak-reporting finalizer; one `MemoryStream` or buffer writer owned and reset by the system was simpler and faster in the probe. MemoryPack keeps a 256 KB thread-static first buffer and rents further segments from `ArrayPool<byte>.Shared` (re-allocated after collections on Mono, ALLOC-42). LiteNetLib pools packets and events but Unity's managed socket receive path allocates per packet (about 240 short-lived objects per second per peer at 60 packets per second); turn on its native sockets where supported. Tween libraries allocate per tween: create replayed tweens once and kill them explicitly.
  - Settled (2026-12-18, V01-F15): in Windows x64 players UniTask 2.5.11 kept 10,000 pooled runners after a 10,000-call burst (used heap +3.3 MB on Mono, +5.4 MB on IL2CPP) until `TaskPool.SetMaxPoolSize(100)`; a cap set after the burst trimmed that method's pool to 100 at its next burst (E5). DOTween stays unprobed (class E).
- Do not apply when: the library is used only at load time.
- Backends: Mono and IL2CPP (library code); UniTask 2.5.11, MemoryPack 1.22.0, RecyclableMemoryStream 4.0.1 (Mono measured), LiteNetLib at f5a2ed75; DOTween facts as of 2020-2022.
- Mechanism: a pool's policy (bound, shrink, locking) decides whether a burst's peak becomes permanent and whether contention turns into allocation.
- Evidence:

  | backend | level | IDs | what it shows |
  | --- | --- | --- | --- |
  | UniTask and async builders | E4, E1, E2 | J06-F03 (E4, E1), Z084-F07 (E2, E1, E4) | unbounded try-lock pools; bounded .NET builder caches; Unity's `Awaitable` pool |
  | serializers and streams | E1, E4, E5 | J05-F04 (E1, E4, E5), Z484-F06 (E4, E1) | MemoryPack buffer growth; RecyclableMemoryStream retention and per-stream costs |
  | networking and tweens | E1, E4, E0 | J15-F11 (E1, E4), K03-F31 (E0) | LiteNetLib per-packet allocations; tween reuse |

- Conflicts: none.
- Knowledge target: knowledge/zero-gc/library-selection.md:5 (fixes.md: zero-gc/library-selection.md L5); knowledge/zero-gc/library-combinations.md:3 (fixes.md: zero-gc/library-combinations.md L3); knowledge/zero-gc/library-adoption.md:8 (fixes.md: zero-gc/library-adoption.md L8).
- Verify: UniTask pool retention after a level-load burst in a player; DOTween behaviour in its current version (K03-F31 is 2022-era).
- Verify result (2026-12-17, class C and E: C part: probe to build: "managed player" (Mono + IL2CPP Windows x64 Release): an async method called by many concurrent tasks, then idle, reading UniTask pool size and `GC.GetTotalMemory` against `TaskPool.SetMaxPoolSize`; changes: ALLOC-44's claim that peak concurrency stays resident unless capped. E part: neither UniTask nor DOTween is installed in the Unity projects here, so Mark must approve adding UniTask (and DOTween, an Asset Store package, current version) to a probe project; K03-F31 is 2022-era, E0.
- Verify result (2026-12-18, class C probed): holds for UniTask 2.5.11: 10,000 runners stayed pooled after a 10,000-call burst (3.3 MB Mono, 5.4 MB IL2CPP) until `SetMaxPoolSize` capped them, and a cap set later trimmed the pool at the method's next burst (V01-F15, E5).
- Also relevant: J06-F01, J06-F02 and J06-F22 (homed in concurrency) for UniTask allocations; Z484-F01 (homed in concurrency) for `Awaitable`.

## Conflicts

- Sticky-mark partial collections (ALLOC-05): D20-F02 (bdwgc source: 19 of 20 incremental cycles are partial) against C11-F01 and the Manual (every collection marks the whole heap). Settled by V01-F02 (E5, Windows x64 Mono and IL2CPP players): with Incremental GC on, objects that died after surviving a collection were reclaimed only at collection numbers exactly 20 apart (1-20 cycles after the drop) and young ones at the next cycle, so D20-F02 holds; with it off every cycle reclaimed both, so C11-F01 and the Manual hold for Incremental GC off only. The growth-triggered full cycle stays unprobed.
- Heap growth step (ALLOC-06): the Manual's "collect first, then double" (A01-F24) and D20-F01's 16-2048 block step against L01-F02 and L08-F02. Settled by the shipped source: one third of the heap, 64-4096 blocks under `LARGE_CONFIG`, collect-first only with Incremental GC off.
- One-byte interior-pointer pad (ALLOC-08): C11-F03 (no pad in the Windows Mono project) against D20-F09 (pad on IL2CPP). Settled by L08-F01's reading of the shipped binaries: pad on IL2CPP and on Mono outside Windows, none on Windows Mono.
- Heap block size on mobile (ALLOC-08): an article's 16 KB block and 8 KB threshold against Z094-F01. Settled by the shipped headers: 4 KB on every target.
- `class Point` size (ALLOC-08): 32 B with or without the pad on Windows Mono. Settled by V01-F04 (E5): `class Point { float x, y; }` is 32 B on both Windows Mono and IL2CPP players (24 B rounded to the next 16-byte granule, no pad needed); Windows Mono adds no pad (`object` 16 B), IL2CPP does (`object` 32 B).
- Pointer-sized fields treated as pointers (ALLOC-09): the Manual's statement against A09-F10, L08-F06 and Z010-F01. Settled by both runtimes' typed allocation.
- Incremental time slice resolution (ALLOC-11): one API page says whole milliseconds, the other a few microseconds (L01-F07). Unresolved Manual inconsistency.
- `GCMode` sample and `GC.Collect(0)` (ALLOC-13): the API page's sample and labels against L01-F11 and D20-F03. Settled: the sample's incremental branch never runs, and `GC.Collect(0)` is a full collection.
- Temp overflow destination (ALLOC-20): A01-F25 against A01-F35 (Manual pages disagree). Unresolved.
- TempJob ceiling (ALLOC-20): a quoted 16-64 MB against 64 blocks of 2 MB that can grow eightfold (A01-F36). Unresolved.
- Temp deallocation order (ALLOC-21): Collections docs (explicit deallocation does nothing) against the Manual's LIFO stack (K07-F01, A01-F35). Unresolved.
- `List<T>.Sort(Comparison<T>)` allocation (ALLOC-22): audit claim of a comparer wrapper per call against A09-F07. Settled by V24-F06 (E4, IL of the shipped 6000.6.11f1 unityjit and unityaot mscorlib): no wrapper and no allocation in `Sort(Comparison<T>)`; the per-call delegate comes from the `IComparer<T>` path (fixes.md Conflicts, settled there from the sort IL and player runs).
- `typeof(T)` idiom folding (ALLOC-30): A14-F06 left it open; settled by A18-F06 for specialized code on both backends.
- Transform `foreach` (ALLOC-33): listed under boxing in write-zero-alloc-pools-boxing-logging.md; settled by B19-F12 as a class enumerator allocation.
- `ArrayPool<T>.Shared` trimming (ALLOC-42): D08-F10 (Mono re-allocates after every collection) against J09-F16 (IL2CPP probe host kept arrays). Settled per backend by V01-F14 (E5, Windows x64 players): both hold; one `Rent(1024)`/`Return` per frame was re-allocated after each forced collection on Mono, while IL2CPP took one new array in 10 forced and none in about 1,400 automatic collections (cause not isolated). V02-F18 (E5) limits J09-F16's side: on IL2CPP a 64 KB `ArrayPool<byte>` buffer was re-allocated after most forced and some automatic collections.
- dotnet/runtime #121851 (ALLOC-42): Z031-F02 against Z118-F01. Settled by Z118-F01's reading of the PR and its review.

## Dropped

- C06-F01: dotnet/runtime's generic guideline to minimize allocations, branches and work in library code; no Unity-specific content beyond ALLOC-03 and ALLOC-04.

## Re-home

- E08-F20 | strings-serialization | allocation-free hashing of string bytes; its Unity rule is that the span hashing overloads (`IncrementalHash.AppendData(ReadOnlySpan<byte>)`) copy to an array, a strings and hashing API fact.
- E08-F21 | strings-serialization | the .NET 10 formatting, interpolation, span `Split` and hex items are string and text API facts with no GC mechanism.
- K04-F16 | memory-layout | `stackalloc` instead of temporary arrays; the stackalloc rules (C02-F21, C06-F06, A16-F21) are homed in memory-layout.

## New errors

- knowledge/gc-allocation/gc-strategy.md:4 "Allocate large before small ... small fragments claiming space first shatter the pool ... then let small allocations fill the gaps" — missing condition: Boehm serves objects up to about 2 KB from 4 KB blocks dedicated to one size class, so small allocations never fill gaps between large objects and do not shatter space for them; allocating long-lived large arrays early holds only for large objects, and small-object fragmentation is half-empty blocks of one size. Findings: L01-F04 (E1), C11-F03 (E1), L08-F03 (E1).
- knowledge/zero-gc/ci-allocation-assertions.md:34 "Count after warm-up — the one-time allocation from lazy initialization on the first frame is allowed" — missing condition: on Mono `ArrayPool<T>.Shared` empties its thread-local slots after every collection, so code that rents and returns per frame re-allocates after each GC; a warmed-up test with no collection inside the measured window passes while gameplay allocates. Force a collection after warm-up and inside the window, or keep such buffers resident. Findings: D08-F10 (E4), J09-F06 (E5, E1), J09-F15 (E5).

## Coverage

Findings tagged allocation-gc but homed in another topic (research/merged/homes.md; appended by merge-coverage.cjs):

- algorithms-collections: A09-F12, A13-F10, A14-F33, B14-F05, C02-F05, C02-F06, C02-F14, C12-F12, D12-F03, D12-F05, E01-F19, E03-F02, E04-F24, E05-F12, E06-F14, E07-F31, E08-F14, E09-F12, E09-F14, F01-F02, F01-F03, F01-F05, F01-F07, F03-F07, J02-F18, K03-F15, K10-F10, M02-F17, N05-F05, Z010-F06, Z483-F07, Z555-F11, Z796-F07
- burst-jobs: B14-F23, B16-F13, B19-F24, B19-F25, N02-F17, Z059-F11, Z094-F08
- compiler: A05-F05, A07-F15, A08-F11, A15-F06, A18-F05, A19-F14, C02-F13, D01-F14, D12-F10, E04-F03, E04-F11, E04-F29, E06-F06, E06-F13, E08-F02, E09-F01, E09-F06, F05-F01, F05-F11, H03-F13, K08-F11, K08-F13, K08-F18, Z040-F02
- concurrency: A01-F26, A09-F18, A13-F07, A13-F08, A14-F13, A14-F18, A16-F12, C02-F28, C12-F04, D14-F05, D14-F09, D14-F12, D14-F13, D14-F14, D14-F15, D14-F16, D14-F17, E01-F08, E01-F09, E02-F14, E03-F20, E04-F13, E04-F14, E06-F08, E07-F19, E08-F07, E09-F02, E10-F01, E10-F02, E10-F03, E10-F04, E10-F05, F07-F03, F07-F04, F07-F05, F07-F06, F07-F07, F07-F08, J06-F01, J06-F02, J06-F04, J06-F05, J06-F06, J06-F08, J06-F09, J06-F22, J06-F23, J06-F24, J06-F30, J06-F31, J06-F32, J06-F33, J09-F09, K04-F14, K04-F15, M02-F07, M02-F21, N01-F18, Z031-F04, Z031-F06, Z055-F07, Z083-F03, Z084-F01, Z084-F02, Z084-F03, Z084-F04, Z084-F05, Z484-F01, Z484-F02, Z484-F04, Z484-F05
- csharp-general: A02-F07, A03-F09, A03-F10, A06-F06, A07-F10, A15-F11, A15-F13, A15-F14, A16-F27, A17-F03, A17-F10, C02-F26, C06-F03, C06-F08, C06-F09, C12-F13, D01-F09, D08-F01, D08-F07, D08-F08, D08-F11, D12-F01, D12-F06, E02-F21, E03-F19, E04-F23, E04-F25, E05-F17, E07-F30, E07-F33, E08-F13, J02-F08, J02-F12, J02-F16, K04-F03, K04-F04, K04-F11, K04-F13, K07-F16, K08-F19, M01-F06, M03-F06, M05-F05, N01-F06, N01-F07, N01-F08, N01-F12, N04-F13, N05-F03, N05-F04, N05-F11, N05-F12, Z126-F11, Z483-F02, Z680-F01, Z771-F04, Z771-F06, Z771-F07, Z771-F08, Z782-F02, Z782-F04, Z782-F05
- dod: B16-F14, B16-F15, B16-F21, I02-F01, I02-F03, I02-F05, I02-F18, I02-F24, M06-F11, Z795-F06
- interop-unsafe: A01-F31, A05-F17, A14-F11, C06-F20, C07-F15, C11-F09, D01-F25, D04-F01, D04-F02, D04-F05, D04-F06, D04-F12, D04-F15, D04-F20, D17-F04, D17-F05, D17-F06, D17-F08, D17-F11, E02-F20, K03-F06, Z007-F05, Z483-F08
- loops: A16-F07, C12-F07, E08-F11, F11-F05, K08-F03, N01-F09, Z040-F04
- measurement: A01-F38, A10-F09, A12-F04, C02-F23, C09-F15, D08-F13, D20-F11, E08-F17, H05-F11, H05-F13, K03-F18, K03-F20, K07-F11, M01-F10, M02-F18, M05-F09, N01-F02, N02-F03, N05-F14, N05-F15, N05-F16, O01-F02, O01-F03, O01-F04, O01-F06, O01-F07, O01-F10, O02-F04, O02-F08, O02-F13, O05-F07, O10-F02, Z010-F03, Z059-F01, Z094-F10, Z118-F10, Z126-F02, Z177-F10, Z177-F11, Z386-F04, Z762-F05, Z762-F06, Z762-F07, Z762-F09
- memory-layout: A14-F09, A16-F21, C02-F21, C06-F06, C06-F14, I01-F10, I02-F27, K03-F03, M01-F04, M01-F05, Z016-F01, Z083-F04
- numerics: E04-F15, F02-F06, Z083-F02
- strings-serialization: A01-F41, A01-F43, A05-F13, A13-F09, A14-F16, A14-F26, A16-F16, A18-F04, B03-F12, B13-F12, B14-F16, B19-F04, C02-F27, C12-F05, C12-F08, C12-F09, C12-F16, D01-F10, D01-F24, D12-F07, E01-F12, E01-F13, E01-F14, E02-F08, E02-F12, E02-F13, E03-F14, E04-F16, E04-F19, E04-F20, E04-F22, E04-F27, E05-F14, E05-F16, E06-F09, E07-F28, E07-F29, E08-F16, F02-F04, F02-F05, F02-F08, F02-F12, J02-F02, J02-F03, J02-F04, J02-F05, J02-F06, J02-F17, J02-F19, J05-F03, J05-F09, J05-F16, J05-F18, J05-F19, J06-F15, J06-F16, J06-F27, J06-F28, J06-F29, J06-F35, J09-F07, K04-F08, K04-F09, K04-F10, K04-F25, K04-F26, M02-F06, M02-F12, M02-F13, M02-F14, M02-F15, M02-F16, M02-F20, M03-F02, M05-F06, N01-F16, N01-F17, N02-F08, N05-F06, Z092-F03, Z131-F03, Z483-F11, Z484-F08, Z484-F09, Z555-F10
- unity-compat: A01-F05, A01-F07, A02-F09, A02-F14, A11-F01, A11-F04, A13-F04, D01-F04, E03-F21, J02-F07, J05-F15, J06-F13, J06-F19, J15-F03, K03-F29, K12-F02, K12-F06, M01-F03, M06-F10, N04-F09, Z010-F07, Z126-F01, Z126-F03, Z126-F08, Z126-F09, Z483-F01, Z555-F04, Z771-F01
