# Roslyn analyzers that report garbage and slow Unity calls: Microsoft.Unity.Analyzers (UNT), allocation rules (HAA), `.globalconfig`

For a project in which allocations and slow Unity calls should show up in the IDE, the Console or the build. Analyzers show an allocation while the code is written; whether the code runs without garbage is checked by [tests](allocation-checks.md).

## Severity per assembly: `.globalconfig`

- **Tiering strategy (one `.globalconfig` per assembly)**: Unity 6.7 passes no `.editorconfig` to its compiles, so per-directory EditorConfig tiers reach only IDEs. Put one `<asmdef>.globalconfig` with `is_global = true` beside each asmdef (the most specific file replaces `Default.globalconfig`; nothing merges), so tiers are per assembly: in hot-path assemblies (combat, core loop) set the allocation rules to **error**; in ordinary gameplay code set them to warning; in editor and tooling code set them to none.
- `error` blocks the build only if the analyzer is attached to that assembly's compile (an analyzer in a plain `Assets` subfolder attaches to every assembly).
- Info-severity rules never reach the Console: raise them to warning.
- Zero-GC discipline is imposed only on code that committed to zero GC — otherwise universal resentment gets the rules turned off wholesale.

```ini
# Example <asmdef>.globalconfig beside a hot-path asmdef (rule IDs follow the docs of the analyzer you install)
is_global = true
dotnet_diagnostic.HAA0301.severity = error   # closure capture
dotnet_diagnostic.HAA0101.severity = error   # implicit params array
dotnet_diagnostic.HAA0601.severity = error   # value type boxing
```

With the maintained HAA package these rules report only inside [marked members](#allocation-rules-haa).

## Unity's rules (UNT)

- **Microsoft.Unity.Analyzers** (official, shipped with the VS / VSCode Unity plugin): the UNT rule set includes performance rules (UNT0028 for NonAlloc physics APIs, UNT0022 for SetPositionAndRotation, string tag comparison, and others).
- **In builds and the Console**: Unity's own compile never runs it: the IDE packages add it only to the generated `.csproj`. To get its rules in builds and the Console, copy the DLL (it references Roslyn 3.11, which 6.7's Roslyn 5.6 loads) into the project with the `RoslynAnalyzer` label and no platforms, and raise the wanted UNT IDs in the assembly's `.globalconfig`: at default severity almost every rule is Info and never reaches the Console.
- **With the DLL in the project**, the suppressors of Microsoft.Unity.Analyzers (CA1822 and IDE false positives on Unity messages and serialized fields) also act in Unity's compile. Its suppressions print only to the Editor log, never the Console (`info SP0001` with the USP ID, when that assembly recompiles): search it for `SP0001`.

## Allocation rules (HAA)

- **Heap allocation analyzers** (the HAA rules): Microsoft.CodeAnalysis.PerformanceSensitiveAnalyzers, the maintained form of the archived RoslynClrHeapAllocationAnalyzer (last release 3.0.0, 2020), keeps the HAA IDs. The HAA rule set covers closure capture, params arrays, boxing, enumerator boxing, implicit string conversion, and `new` on reference types. It is the authoring-time guardrail: it makes allocation *visible* while the code is written.
- **Mark the members to check**: PerformanceSensitiveAnalyzers reports only inside members marked with a hand-declared `Roslyn.Utilities.PerformanceSensitiveAttribute` and ignores the attribute's `Allow*` flags; the archived analyzer still loads and reports in every method, and attaching both duplicates every diagnostic.
- **Compiler version**: Unity 6.7's compiler (Roslyn 5.6) loads analyzers built against Microsoft.CodeAnalysis up to 5.6 and drops newer ones with warning CS9057; which releases of PerformanceSensitiveAnalyzers load is untested.

## IDE and CA rules

- By default Unity passes no CodeStyle or NetAnalyzers analyzer to its compile, so the IDE and CA rules they target run only if those are imported as analyzers too (CodeStyle: `Microsoft.CodeAnalysis.CodeStyle.dll` and `Microsoft.CodeAnalysis.CSharp.CodeStyle.dll`).
