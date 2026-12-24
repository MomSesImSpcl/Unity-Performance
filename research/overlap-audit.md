# Overlap audit: one pick per job

For Mark's rule (HANDOFF.md Decisions, 2026-12-22): one measured pick per job; uGUI against UI Toolkit excluded (Q8). 2026-12-22.

- Read: knowledge/ on `origin/main` (default for line numbers), `origin/kn67-csharp` (C), `origin/kn67-packages` (P); `research/findings`.
- Own measurements: 6000.6.11f1, Windows x64, i7-5930K unless stated. Mono class libraries are IL-identical in 6000.7.1f1 (V42-F01), so Mono figures carry to 6.7 (Q6); 6.7 IL2CPP adds a `this` null test before inherited-member calls (V42-F03). Nothing timed on CoreCLR.
- Verdict: **Decided** (own same-harness numbers pick one), **Partial**, **Open**; probe ID in each heading.

## 1. Tweening: Open (T1)

| | |
|---|---|
| Knowledge | zero-gc/library-selection.md:10; C library-selection-tweens.md:5-12; library-combinations.md:5 (C: "LitMotion or PrimeTween"); ui/rebuild-triggers.md:12; animation/animator-cost.md:30; authoring/game-feel.md:13; workflows/perf-review-method.md:46, zero-gc-plan.md:20 |
| Candidates | LitMotion 2.0.2, PrimeTween 1.5.3, DOTween 1.3.045; hand easing loop; USS transitions (UI Toolkit) |
| Evidence | None of ours. Vendor (S01-F03; 2022.3 IL2CPP, Apple M1/M2): LitMotion and PrimeTween start several times faster than DOTween, 0 B against about 730 B; update LitMotion leads. No hand-loop comparison (S01-F12) |
| Leader | LitMotion, vendor numbers only (start, update, allocation) |
| Blockers | PrimeTween source-available: a library, template or asset must depend on its npm package (S01-F01); Burst only in PRO. DOTween download deferred (Asset Store sign-in, Decisions 2026-12-17); CoreCLR load untested. LitMotion: `main` fixes CoreCLR pinning (S01-F05) |

## 2. DI containers: Decided on 6.6, held by Mark (D1)

| | |
|---|---|
| Knowledge | C library-selection-di.md:1-11; C library-selection.md:18; library-selection-more.md:7 ("VContainer, Zenject or its built-in one") |
| Candidates | VContainer (generator), Reflex 14.5.0, Extenject master (baked) |
| Evidence | Z782-F02, Z802-F09 to F13: Mono and IL2CPP **Release** (not Master), Medium stripping, VContainer 1.19.0. Resolve ns Mono/IL2CPP, VContainer, Reflex, Extenject: singleton 88/147, 110/139, 1,039/764; chain of 6 633/857, 2,433/4,377, 13,082/11,501. 25-contract build: Reflex 18 µs, VContainer 36-43, Extenject 57-66 |
| Leader | VContainer with generator (resolve CPU); Reflex slightly ahead on IL2CPP singletons and builds |
| Blockers | Extenject: no release since 2022. Reflex below 14.4.0 throws on CoreCLR. VContainer 1.20.0 needed with domain reload off (6.7 default) |

## 3. Async: Open, dimensions split (A1)

| | |
|---|---|
| Knowledge | library-selection.md:5-6; gc-allocation/coroutines-async.md:13, 24-25; csharp-rules/csharp-language-rules.md:15 ("`async Awaitable` or `async UniTask`"), write-zero-alloc-pools-boxing-logging.md:8; span-simd-concurrency/concurrency-async.md:31, 34; C async-method-costs.md:6; zero-gc/pr-checklist.md:9; unity-api/antipatterns-b10-b17.md:8 |
| Candidates | UniTask 2.5.11, `Awaitable` |
| Evidence | J06-F01, F09, F22-F25; V12-F04; V06-F14. Both suspend for 0 B. UniTask ahead: synchronous completion 13-21 ns (Mono outside a player) against 522-581 ns Mono, 832-901 IL2CPP; next-frame waits. `Awaitable` ahead: no idle cost (UniTask's 33 systems: 10-26 µs per frame); long waits; dropped result 114 B against 240/376; IL2CPP same-frame UniTask calls 471-1,332 B (Development, shipped workaround) |
| Leader | None: UniTask per-call CPU, `Awaitable` idle cost and allocation |
| Blockers | library-adoption.md:5 ("Official before third-party") competes with this rule. UniTask on CoreCLR untested |

## 4. Text building: Partial, Mono only (S1)

| | |
|---|---|
| Knowledge | csharp-rules/write-zero-alloc-strings-closures-buffers.md:3 ("TMP `SetText`, a cached number-string table, or ZString"); gc-allocation/strings.md:7-11, 18; zero-gc/string-system.md:6-7; library-selection.md:7; library-combinations.md:3, 5 |
| Candidates | ZString 2.6.0, `StringBuilder` + `TryFormat`, hand span writer, TMP `SetText(format, float)`, number-string table |
| Evidence | J02-F04 (Mono only, "HP 123/456"): hand span writer 125 ns, hand `ValueStringBuilder` 147, ZString `notNested` builder 226, `Concat` 278, `Format` 301, `string.Format` 481. V02-F01: pair-table integer writer beats `TryFormat` on both backends. No IL2CPP comparison; TMP `SetText(format, float)` untimed |
| Leader | Hand span writer into `SetText(ReadOnlySpan<char>)` (CPU, 0 B); ZString best library, about 2x slower |
| Blockers | ZString: no release since 2024-03; lossy current-culture floats (J02-F05). Smart Strings (plurals) are another job |

## 5. Struct LINQ: Open (L1)

| | |
|---|---|
| Knowledge | library-selection.md:8 (ZLinq only); C library-selection-costs.md:8; library-combinations.md:3, 10; library-adoption.md:9 (LinqAF) |
| Candidates | ZLinq 1.6.1, LinqGen 0.3.1 (not in knowledge); NoAlloq, StructLinq, LinqAF, LinqFaster, Cistern also measured (Z555, Z771, Z782) |
| Evidence | Different harnesses. ZLinq (J02-F08, F12): 1.2-3x faster than System.Linq on Mono, 2-4x on IL2CPP Release, 2-5x slower than a loop. LinqGen (Z782-F05): struct functions 1.3-2x a loop, 0 B. Code size per site, one method (Z555-F05, Z782-F06): LinqGen 3.0 KB, ZLinq 5-7, System.Linq 12.9, loop 0.9 |
| Leader | LinqGen (CPU, code size), not same-harness; a hand loop beats all |
| Blockers | LinqGen unmaintained since 2023-10; its `ToList` relies on `List<T>`'s field order (breaks silently on a class-library change, CoreCLR included) |

## 6. Events and pub/sub: Partial (E1)

| | |
|---|---|
| Knowledge | zero-gc/allocation-free-events.md:3-35; library-selection.md:11 (R3); library-selection-more.md:7 (MessagePipe), 8; library-combinations.md:6 (UniRx to R3) |
| Candidates | Cached C# event or `Action`, interface list, static `Channel<T>`, `UnityEvent`, MessagePipe, R3 `Subject`; UniRx (migration only) |
| Evidence | V18-F03: `UnityEvent<int>.Invoke` 7.4-8.5x a cached `Action<int>`. Z483-F02: MessagePipe publish 2.4-4x a C# event. J06-F26: R3 0 B per event, `OnNext` ns untimed. Interface list and channel not timed against `Action`; UniRx never measured |
| Leader | Cached C# event, ahead of both libraries and `UnityEvent` |
| Blockers | MessagePipe needs UniTask and a DI container; R3 brings four NuGet dependencies (J06-F13) |

## 7. Binary serialization: Open (B1)

| | |
|---|---|
| Knowledge | zero-gc/serialization-packets.md:3-7, 10; serialization-packets-libraries.md:5-8; library-selection.md:9; library-selection-more.md:10 (MasterMemory on MessagePack) |
| Candidates | MemoryPack 1.22.0, MessagePack v4.1.1, FlatSharp 7.9.0, protobuf-net 3.4.51, hand `BinaryPrimitives`/`Unsafe` code |
| Evidence | J05: source reading and primitive costs (F12-F14, F21); V04-F02: FlatSharp modes only. No two serializers timed on one message |
| Blockers | protobuf-net on IL2CPP drops `List<T>` members silently (V04-F03); FlatSharp and protobuf serve cross-language schemas (a feature) |

## 8. JSON: Open (J1)

| | |
|---|---|
| Knowledge | zero-gc/serialization-packets.md:8; design/scriptableobjects-runtime.md:28; packages/modules-core.md:19 |
| Candidates | System.Text.Json 8.0.18 (generated contexts), `JsonUtility` |
| Evidence | M02-F20, V02-F13: STJ generated 4-8.7x faster than its reflection path. A01-F43, V02-F12: `JsonUtility` costs. Never compared (M02 follow-up open) |
| Blockers | `JsonUtility` follows Unity serializer rules (no dictionaries); STJ's IL2CPP reflection path writes `{}` at Medium/High stripping |

## 9. Logging: Partial, console decided (G1 optional)

| | |
|---|---|
| Knowledge | csharp-rules/write-zero-alloc-pools-boxing-logging.md:9; zero-gc/string-system.md:8; library-selection-more.md:9; library-selection-more-io-costs.md:5 |
| Candidates | `Debug.Log` behind a `[Conditional]` wrapper, ZLogger 2.6.2 |
| Evidence | J06-F16, F27, F29: ZLogger's Unity sink builds a string and calls `Debug.Log`; an enabled call costs 1.6-2.7 µs, 2-5x building the string |
| Leader | Console: the `[Conditional]` wrapper (ZLogger adds work on top of `Debug.Log`). File logging not compared |
| Blockers | ZLogger needs C# 10 in every calling assembly (CS8773 at C# 9) |

## 10. Netcode: Open, scope question (N1)

| | |
|---|---|
| Knowledge | P guides/netcode-choice.md:9-13 ("Never pick one silently"); P packages/multiplayer.md:5-7 |
| Candidates | Replication: NGO 3.x, Mirror, Fish-Net, Photon PUN, DarkRift 2, Forge. Transport: Unity Transport, LiteNetLib 2.1.5 |
| Evidence | None timed; J15-F11: LiteNetLib's `ReceiveFrom` allocates four objects per datagram |
| Blockers | Features differ (prediction, topology, hosting); PUN is a paid service |

## 11. Physics: Open (Ph1, Ph2)

| | |
|---|---|
| Knowledge | 2D: packages/modules-core.md:24, P modules-more.md:7-8, P 2d.md:7. DOTS: jobs-burst-dots/dots-2022-lts-ecosystem.md:18; networking/latency-prediction.md:22 |
| Candidates | 2D: Physics 2D, Physics Core 2D (6.7). DOTS: Unity Physics, Havok Physics |
| Evidence | None; P01-F33, P10 vendor claims |
| Blockers | Physics Core 2D is a new 6.7 API (switching is a rewrite). Havok license terms not in research |

## 12. Smaller overlaps

| Job (knowledge) | Candidates | Evidence | Verdict |
|---|---|---|---|
| Pools (zero-gc/pool-family.md:7-27) | `UnityEngine.Pool`, `ArrayPool<T>.Shared`, hand pool, `MemoryPool<T>` | D08-F09, F10, V02-F18: Shared re-allocates after GCs on Mono; `MemoryPool` allocates per rent | Decided per data type; CPU against a hand stack untimed |
| Hashing (algorithms/content-hashing.md:5-7) | `Hash128`, XXH64 (K4os or hand port), `System.IO.Hashing`, `xxHash3` | J15-F04 | Decided per context; K4os (unmaintained) and hand port not separated |
| UTF-8 lines (library-selection-more.md:15) | Utf8StreamReader, `StreamReader` | Z483-F11: 3.6x Mono, 1.6x IL2CPP, 0 B | Decided: Utf8StreamReader |
| Master data (library-selection-more.md:10) | MasterMemory 4.0.0, `Dictionary` | Z483-F10: `Dictionary` faster on exact keys | Decided: `Dictionary` for exact keys; MasterMemory for range or multi-key queries |
| IDs (library-selection-more.md:11) | Ulid, `Guid` | Z483-F03: parse 3-4.5x faster; equality 2-3x slower on Mono | Partial: depends on the dominant operation |
| Input (P packages/replacements.md:7) | Input System, Input Manager | None; docs pick (P04-F21) | Open: I1 |
| Compression (library-selection-more.md:12; P assets-delivery.md:10) | `System.IO.Compression`, NativeCompressions, SharpZipLib | None | Open: C1; NativeCompressions has no Web or console library |
| HTTP (library-selection-more.md:16; P replacements.md:8) | `UnityWebRequest`, `HttpClient` + YetAnotherHttpHandler | None (6.7 routes `HttpClient` through `UnityHttpMessageHandler`, P03-F20) | Open, optional; YAHH is for HTTP/2 |
| Asset builds (P replacements.md:9) | Addressables, SBP AssetBundles | None; docs pick | Open, optional |
| Native profilers (measurement/native-profilers.md:9-25) | Superluminal, VTune, uProf, Tracy, PIX | Overhead unmeasured | Picked by OS and CPU (line 13); in scope? |

## Probes needed

Setup: Unity 6000.7.1f1, Windows x64 non-development players, Mono and IL2CPP Master (OptimizeSpeed, Incremental GC, Minimal stripping unless stated), i7-5930K, median of 5 runs; bytes as `GC.GetTotalMemory` delta over N calls with `GarbageCollector.GCMode = Disabled` (`GetAllocatedBytesForCurrentThread` reads 0 on Unity). Add the CoreCLR player (Q1) where the library loads, first call and warmed apart. Scratch projects only.

1. **T1 Tweening** (S01 probes 1-3): LitMotion 2.0.2, PrimeTween 1.5.3 (`PRIME_TWEEN_DISABLE_ASSERTIONS`, capacity preset), DOTween 1.3.045 (safe mode, recycling on and off; needs Mark's download decision), hand easing loop over a struct array: start ns and B per position tween at 1, 100, 10,000; update ns per frame at 10 to 50,000 live (`ProfilerRecorder` on each update marker); PrimeTween growth past 200.
2. **D1 DI** (Z802-F10/F11 harness, S01 probes 4d, 5): VContainer 1.20.0 with generator, Reflex 14.5.0, Extenject master baked, Medium stripping: singleton, `T0`, chain-of-6 resolve ns and B; 25-contract build; `CreateScope`; 4-GameObject prefab injection.
3. **A1 Async**: UniTask 2.5.11 and `Awaitable`, same players: synchronous call ns and B; suspend-resume ns; `Yield`/`NextFrame` against `NextFrameAsync`; 1,000 pending long waits per frame; dropped result B; idle PlayerLoop cost; same-frame completion B on IL2CPP Master with the shipped workaround.
4. **S1 Text**: "HP 123/456" plus a float into a TMP label: `string.Format`, `StringBuilder` + `TryFormat` + `SetText(StringBuilder)`, hand span writer + `SetText(ReadOnlySpan<char>)`, ZString `SetText`, TMP `SetText(format, float)`; ns and B per update, with and without mesh regeneration.
5. **L1 LINQ**: J02 shapes (`Where.Select.Sum` over 10,000 `int`s, a `List<int>`, 1,024 one-field structs), one harness: ZLinq 1.6.1 `static` lambdas, LinqGen 0.3.1 struct functions and delegates, System.Linq, hand loop; ns per element, B per call, `GameAssembly.dll` bytes per site (Z555-F05 method); LinqGen `ToList` correctness.
6. **E1 Events**: 1, 8, 64 listeners: cached `Action`, interface list, static `Channel<T>`, `UnityEvent`, MessagePipe, R3 `Subject<T>.OnNext`; ns and B per publish, subscribe, unsubscribe.
7. **B1 Binary**: V04's 64-entity message and an unmanaged-struct array: MemoryPack 1.22.0, MessagePack v4.1.1 (`DefaultAot`), FlatSharp 7.9.0 (Lazy, Greedy), protobuf-net 3.4.51 (arrays only), hand writer; ns and B each way, payload bytes, `GameAssembly.dll` bytes.
8. **J1 JSON**: M02-F20's five-property class with a nested object: `JsonUtility` (`ToJson`, `FromJson`, `FromJsonOverwrite`) against STJ 8.0.18 generated contexts (string and reused `Utf8JsonWriter`); ns and B per call; IL2CPP also at Medium stripping.
9. **Ph1 2D physics** (P10 probe): 5,000-body pile plus 1,000 raycasts per frame, Physics 2D against Physics Core 2D; step ms per Profiler marker, B per frame.
10. **Ph2 DOTS physics**: 5,000 stacked bodies, Unity Physics against Havok, step ms; after the Havok license check.
11. **I1 Input**: Input System (Dynamic Update) against Input Manager, 20 actions polled (keyboard, mouse, gamepad): ms and B per frame.
12. **C1 Compression**: 64 KB and 4 MB through GZip, Brotli, NativeCompressions LZ4 and Zstd, SharpZipLib: MB/s each way, ratio, B per call.
13. **N1 Netcode** (if in scope): loopback processes; Unity Transport against LiteNetLib, 1,000 64-byte datagrams per second (ns, B per datagram); NGO against Mirror and Fish-Net, 100 and 1,000 moving objects (server tick ms, B per tick, wire bytes).
14. **G1 File logging** (optional): ZLogger file sink against a hand queue plus `StreamWriter` on a worker: caller-thread ns and B per call.

## Questions for Mark

- library-adoption.md:5 ("Official before third-party") and netcode-choice.md ("Never pick one silently") conflict with this rule: which wins?
- Hand-written code leads text, LINQ and events: name it, the best library, or both?
