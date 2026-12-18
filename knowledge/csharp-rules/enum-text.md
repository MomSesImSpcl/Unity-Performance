## Enum to and from text

Part of [zero allocation on hot paths](write-zero-alloc-strings-closures-buffers.md). Conversions that run once (load, tooling) need none of this.

- **Keep `Enum.ToString`, `Enum.IsDefined` and `Enum.TryParse` out of per-frame code.** For an 8-member enum in Windows x64 players (Mono / IL2CPP): `ToString` 639 / 457 ns and 63 / 32 B per call, `IsDefined` 752 / 789 ns and 64 B, `TryParse` 841 / 535 ns and 111 / 112 B, against 1.4-32 ns and 0 B for a `switch` returning literals, a range test or a string `switch`. `Enum.TryParse` also throws and catches internally for inputs such as `"-Foo"`.
- **Where a `switch` is impractical**, fill a `Dictionary<string, TEnum>` with an ordinal comparer at load.
- **Burst** cannot call `Enum` methods.
- **Generated methods** (NetEscapades.EnumGenerators 1.0.0-beta21, a beta; suggest it, add it only after the user says yes): in a 6.6 Editor put `Generators.dll` and `Attributes.dll` from `analyzers/dotnet/cs` in one folder labelled `RoslynAnalyzer` with no platforms, and `Attributes.dll` and `RuntimeDependencies.dll` from `lib/netstandard2.0` in another as plugins; without the analyzer copy of `Attributes.dll` the compile fails (CS8784). The generated methods cost 0 B in Windows x64 players (Mono / IL2CPP): `ToStringFast` 4.3 / 3.3 ns against 3.5 / 3.3 ns for a hand `switch`, `IsDefined` 1.4-1.9x a range test, `TryParse(string)` 2.1x / 3.6x a hand string `switch` (it compares member names one by one) and 12-24x faster than `Enum.TryParse`.
- **Span overloads** of the generated methods need `NETESCAPADES_ENUMGENERATORS_SYSTEM_MEMORY` defined (for example `-define:` in `Assets/csc.rsp`; `NETSTANDARD2_1_OR_GREATER` is not needed) and were 2-2.5x slower than the string overloads: prefer the string overload.
