# SL2: Probe: cost of one access to a shared service

- URL: none (own probe, scratch project)
- Retrieved: 2026-12-25; Unity 6000.7.1f1, IL2CPP Master and CoreCLR
- License: own code
- Status: done

Setup: Windows 10 x64 non-development players, i7-5930K, High performance plan. 1,000,000 accesses per sample (200,000 for dictionaries, 20,000 for `GetComponent`, 2,000 for `FindAnyObjectByType`), each followed by the same tiny call through the interface (the first row: through the sealed class); loop and call are in every figure. 15 samples per run, median; first run dropped, median of 5 runs. Warm-up 1 s per row on CoreCLR.

Noise: other programs used 13-74 % of the processor during the runs, and the runs of one row spread (highest minus lowest, divided by the median) by up to 117 % on IL2CPP and 142 % on CoreCLR. The slow runs pull upwards only: the lowest run is within 15 % of the median in every row. Differences below about 1.5 times are not used.

## Findings

### SL2-F01: A field, a static field and a generic static slot cost the same; a dictionary by type costs 6 times (CoreCLR) to 25 times (IL2CPP) a static slot, whatever its size
- Topics: csharp-general, algorithms-collections
- Claim: ns per access and call, median (lowest-highest run), 0 B in all rows:

| Access | IL2CPP | CoreCLR |
| --- | --- | --- |
| field, sealed class | 1.7 (1.7-1.9) | 1.7 (1.7-2.0) |
| field, interface | 3.1 (3.1-5.4) | 1.7 (1.7-2.1) |
| static field, interface | 3.4 (3.4-6.0) | 1.7 (1.7-1.7) |
| `static readonly` field, interface | 3.4 (3.4-5.6) | 1.7 (1.7-2.5) |
| `Service<T>` generic static | 3.3 (3.1-4.0) | 1.7 (1.7-2.0) |
| the same with a null check that throws | 4.4 (4.2-6.2) | 1.7 (1.7-1.8) |
| array indexed by a generic static id, with cast | 13.2 (13.1-19.5) | 2.3 (2.2-2.5) |
| `Dictionary<int, object>`, 10 to 1,000 entries | 28.5-29.0 | 5.9-8.3 |
| `Dictionary<Type, object>`, 10 / 100 / 1,000 entries | 83.8 / 84.1 / 84.7 | 9.9 / 10.1 / 9.8 |
| the same, service missing | 70-73 | 5.4-6.7 |
| four services in turn, generic static | 3.7 (3.7-5.2) | 0.8 (0.7-1.7) |
| four services in turn, `Dictionary<Type, object>`, 1,000 entries | 92.8 (90.5-107.5) | 11.1 (10.2-25.7) |

- Conditions: one call site, everything in the cache: the best case for a dictionary. The call through the interface can be inlined by CoreCLR after profiling, not by IL2CPP; that is the gap between the first two IL2CPP rows.
- Applies to: IL2CPP, CoreCLR, Windows x64
- Evidence: E5

### SL2-F02: `GetComponent` costs 40 to 60 static accesses, a locator in the parents plus its dictionary one to two `GetComponent`, `FindAnyObjectByType` 250 to 950 static accesses and garbage
- Topics: unity-compat
- Claim: ns per access and call:

| Access | IL2CPP | CoreCLR |
| --- | --- | --- |
| field, `MonoBehaviour` | 1.7 (1.7-2.1) | 1.7 (1.7-1.9) |
| the same after `if (x != null)` | 2.3 (2.2-4.9) | 1.7 (1.7-2.8) |
| `GetComponent<T>()` | 141 (139-266) | 104 (102-230) |
| `GetComponentInParent<Locator>()` 3 levels up, then `Dictionary<Type, object>` | 264 (260-291) | 107 (105-247) |
| `FindAnyObjectByType<T>()`, 200 other objects | 850 (761-1,232), 32-49 B | 1,605 (1,566-3,304), 32 B |

- Conditions: 200 other objects with two components; `Find…` grows with the scene. Bytes on IL2CPP are heap growth, so not exact.
- Applies to: IL2CPP, CoreCLR, Windows x64
- Evidence: E5

### SL2-F03: A destroyed component held through an interface looks alive
- Topics: unity-compat
- Claim: after `DestroyImmediate`, `service == null` is false, `service?.Add(1)` runs, `service is UnityEngine.Object o && !o` is true. Same on both backends.
- Mechanism: `==` on an interface type compares references; Unity's operator belongs to `UnityEngine.Object`.
- Evidence: E4 (runtime check)

## Excluded

- Dependency injection containers: measured earlier (`knowledge/zero-gc/library-selection-di.md`).
- Cold calls (cache misses) and calls from worker threads: not measured.
