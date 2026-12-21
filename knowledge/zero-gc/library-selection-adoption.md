## Library licenses and lowest Unity versions

Read from each repository or package on 2026-12-18 (license from its `LICENSE` file, at the release named); recheck before adopting.

| Library | License | Lowest Unity | Source (repo path) |
|----|----|----|----|
| **UniTask** | MIT | 2018.4 (README: 2018.4.13f1) | Cysharp/UniTask 2.5.11: `src/UniTask/Assets/Plugins/UniTask/package.json` |
| **Awaitable** | Unity's license | Unity 6 (2023.1+) | ships with Unity |
| **ZString** | MIT | package.json: 2018.4; README: 2021.3 | Cysharp/ZString 2.6.0: `src/ZString.Unity/Assets/Scripts/ZString/package.json`, `README.md` |
| **ZLinq** | MIT | 2021.3; drop-in generator 2022.3.12f1 (README), its own package (below) | Cysharp/ZLinq 1.6.1: `src/ZLinq.Unity/Assets/ZLinq.Unity/package.json`, `README.md` |
| **MemoryPack** | MIT | 2022.3.12f1 | Cysharp/MemoryPack 1.22.0: `src/MemoryPack.Unity/Assets/MemoryPack.Unity/package.json` |
| **LitMotion** | MIT | 2021.3 (package.json has no `unity` field) | annulusgames/LitMotion v2.0.2: `README.md` |
| **PrimeTween** | Source-available: free in games shipped as binaries (source edits allowed); a template, library or asset must depend on the npm package and never include its source | 2018.4 | KyryloKuzyk/PrimeTween 1.5.3 (read 2026-12-21): `LICENSE`, npm `com.kyrylokuzyk.primetween` `package.json` |
| **R3** | MIT | 2021.3 | Cysharp/R3 1.3.1: `src/R3.Unity/Assets/R3.Unity/package.json` |
| **Unity.Collections** | Unity Companion License | 6000.0 for 2.7.1; built into the 6.7 Editor as 6.7.0, which only forwards: the types live in the engine module `UnityEngine.ManagedKernelModule` | packages.unity.com `com.unity.collections`; `LICENSE.md` of the 6.7 built-in package |
| **System.Buffers** (`ArrayPool<T>`) | ships with Unity | 2021.2 (first .NET Standard 2.1 profile) | Unity Manual, .NET profile support (2021.1 and 2021.2); .NET API docs, `ArrayPool<T>` |

ZLinq's drop-in generator ships as the nuget.org package `ZLinq.DropInGenerator`; 1.6.1 runs in a 6000.6.11f1 compile when its DLL is imported with the `RoslynAnalyzer` label beside the asmdef. It reroutes only code inside the namespace named in `[assembly: ZLinqDropIn(...)]`; files there need `using ZLinq;` as well as `using System.Linq;`, or chained operators fail with CS1061. Unity compiles none of its `Span`/`ReadOnlySpan` drop-ins (`NET9_0_OR_GREATER`), and in scope every `IEnumerable<T>` query becomes a `FromEnumerable` chain. Seen in the Editor only; players not tested.
