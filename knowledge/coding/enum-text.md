# Enum text: `Enum.ToString`, `TryParse`, `IsDefined`, `GetValues`, generated methods

For enums converted to or from text more than once in a while. Conversions that run once (load, tooling) need none of this.

- **Keep `Enum.ToString`, `Enum.IsDefined` and `Enum.TryParse` out of per-frame code.** They allocate and cost hundreds of ns per call on Mono and IL2CPP (`IsDefined` 15 ns on CoreCLR, still with garbage), against 1.4-32 ns and 0 B for a `switch` returning literals, a range test or a string `switch` ([numbers](../../numbers/text.md#enum-text)). `Enum.TryParse` also throws and catches internally for inputs such as `"-Foo"`.
- **Where a `switch` is impractical**, fill a `Dictionary<string, TEnum>` at load, with the default comparer, which is ordinal already ([keys](lookups.md#keys)).
- **Burst** cannot call `Enum` methods.

## Generated methods

NetEscapades.EnumGenerators 1.0.0-beta21, a beta; suggest it, add it only after the user says yes.

- **Install in a 6.6 Editor**: put `Generators.dll` and `Attributes.dll` from `analyzers/dotnet/cs` in one folder labelled `RoslynAnalyzer` with no platforms, and `Attributes.dll` and `RuntimeDependencies.dll` from `lib/netstandard2.0` in another as plugins; without the analyzer copy of `Attributes.dll` the compile fails (CS8784).
- **Speed**: they cost 0 B; `ToStringFast` is about as fast as a hand `switch`, `IsDefined` 1.4-1.9x a range test, `TryParse(string)` 2.1x (Mono) and 3.6x (IL2CPP) a hand string `switch` (it compares member names one by one) and at least 12x faster than `Enum.TryParse`.
- **Generated `GetValues()`, `GetNames()` and `GetValuesAsUnderlyingType()`** build a new array on every call (by design, per the generator's source and its doc comment): call once and keep the array in a `static readonly` field.
- **Span overloads** of the generated methods need `NETESCAPADES_ENUMGENERATORS_SYSTEM_MEMORY` defined (for example `-define:` in `Assets/csc.rsp`; `NETSTANDARD2_1_OR_GREATER` is not needed) and were 2-2.5x slower than the string overloads: prefer the string overload.
