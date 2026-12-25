# Numbers: access to shared systems

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup: Unity 6000.7.1f1, Windows x64 non-development players (IL2CPP Master, CoreCLR), i7-5930K, median of 5 runs; other programs were running, so ignore differences below about 1.5 times.

Rules: [access to shared systems](../knowledge/coding/shared-access.md#rules), [service locators](../knowledge/coding/service-locator.md).

One access plus one tiny call on the result, in ns, everything in the cache:

| Access | IL2CPP | CoreCLR | Garbage |
| --- | --- | --- | --- |
| kept reference, sealed class | 1.7 | 1.7 | 0 |
| kept reference, interface | 3.1 | 1.7 | 0 |
| static field or `static readonly`, interface | 3.4 | 1.7 | 0 |
| `Service<T>` (generic static) | 3.3 | 1.7 | 0 |
| the same with a null check that throws | 4.4 | 1.7 | 0 |
| array by a generic static id, with cast | 13 | 2.3 | 0 |
| `Dictionary<int, object>` | 29 | 6-8 | 0 |
| `Dictionary<Type, object>`, the same at 10 and at 1,000 entries | 84 | 10 | 0 |
| `GetComponent<T>()` | 141 | 104 | 0 |
| `GetComponentInParent` 3 levels up, then `Dictionary<Type, object>` | 264 | 107 | 0 |
| `FindAnyObjectByType<T>()` with 200 other objects | 850 | 1,605 | about 32 B |

- Interface against class: CoreCLR can inline the call through an interface after profiling, IL2CPP cannot: 1.4 ns per call there.
- `if (component != null)` on a kept `MonoBehaviour` reference: 0.6 ns on IL2CPP, nothing measurable on CoreCLR.
