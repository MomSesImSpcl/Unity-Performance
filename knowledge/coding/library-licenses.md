# Library licenses and lowest Unity versions

Read from each repository or package on 2026-12-18 (license from its `LICENSE` file, at the release named); recheck before adopting. Which library for which job: [libraries](libraries.md).

| Library | License | Lowest Unity | Source (repo path) |
|----|----|----|----|
| **UniTask** | MIT | 2018.4 (README: 2018.4.13f1) | Cysharp/UniTask 2.5.11: `src/UniTask/Assets/Plugins/UniTask/package.json` |
| **ZString** | MIT | package.json: 2018.4; README: 2021.3 | Cysharp/ZString 2.6.0: `src/ZString.Unity/Assets/Scripts/ZString/package.json`, `README.md` |
| **LinqGen** | MIT | 2022.2 (needs `com.unity.collections`) | cathei/LinqGen 0.3.1, tag of 2023-10-22 (read 2026-12-22): `LinqGen.Unity/Packages/com.cathei.linqgen/package.json` |
| **MemoryPack** | MIT | 2022.3.12f1 | Cysharp/MemoryPack 1.22.0: `src/MemoryPack.Unity/Assets/MemoryPack.Unity/package.json` |
| **PrimeTween** | Source-available: free in games shipped as binaries (source edits allowed); a template, library or asset must depend on the npm package and never include its source | 2018.4 | KyryloKuzyk/PrimeTween 1.5.3 (read 2026-12-21): `LICENSE`, npm `com.kyrylokuzyk.primetween` `package.json` |
| **R3** | MIT | 2021.3 | Cysharp/R3 1.3.1: `src/R3.Unity/Assets/R3.Unity/package.json` |
| **Unity.Collections** | Unity Companion License | 6000.0 for 2.7.1; built into the 6.7 Editor as 6.7.0, which only forwards: the types live in the engine module `UnityEngine.ManagedKernelModule` | packages.unity.com `com.unity.collections`; `LICENSE.md` of the 6.7 built-in package |
| **System.Buffers** (`ArrayPool<T>`) | ships with Unity | 2021.2 (first .NET Standard 2.1 profile) | Unity Manual, .NET profile support (2021.1 and 2021.2); .NET API docs, `ArrayPool<T>` |

Not read for this table: BurstLinq, Unio, VYaml, ObservableCollections, ZLogger, MasterMemory, Ulid, NativeCompressions, StructureOfArraysGenerator, NativeMemoryArray, Utf8StreamReader, YetAnotherHttpHandler and UnitGenerator are noted as MIT, CsvHelper as MS-PL or Apache-2.0. For VContainer no license is noted here: read its `LICENSE` file first.
