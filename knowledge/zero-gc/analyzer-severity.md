# Zero-GC guardrails: keeping the gains from being eaten by everyday commits

Getting to zero is a one-time investment; the guardrails are a long-term asset. Three lines of defense, from the inside out: authoring time (Analyzer) → commit time (CI assertions) → review time (checklist).

## §1 Authoring time: tiered Roslyn Analyzer severity

- **Microsoft.Unity.Analyzers** (official, shipped with the VS / VSCode Unity plugin): the UNT rule set includes performance rules (UNT0028 for NonAlloc physics APIs, UNT0022 for SetPositionAndRotation, string tag comparison, and others). Unity's own compile never runs it: the IDE packages add it only to the generated `.csproj`. To get its rules in builds and the Console, copy the DLL (1.28.0 references Roslyn 3.11 and loads under Unity 6.6's 4.10) into the project with the `RoslynAnalyzer` label and no platforms, and raise the wanted UNT IDs in the assembly's `.globalconfig`: at default severity almost every rule is Info and never reaches the Console. Its suppressors (CA1822 and IDE false positives on Unity messages and serialized fields) then also act in Unity's compile.
- **Heap allocation analyzers** (the HAA rules): Microsoft.CodeAnalysis.PerformanceSensitiveAnalyzers, the maintained form of the archived RoslynClrHeapAllocationAnalyzer (last release 3.0.0, 2020), keeps the HAA IDs and loads in Unity 6.6 up to 3.11.0-beta1.26226.5 (3.12 and 5.0 drop out silently, CS8032). It reports only inside members marked with a hand-declared `Roslyn.Utilities.PerformanceSensitiveAttribute` and ignores the attribute's `Allow*` flags; the archived analyzer still loads and reports in every method, and attaching both duplicates every diagnostic. The HAA rule set covers closure capture, params arrays, boxing, enumerator boxing, implicit string conversion, and `new` on reference types. It is the authoring-time guardrail: it makes allocation *visible* while the code is written.
- **Tiering strategy (one `.globalconfig` per assembly)**: Unity 6.6 passes no `.editorconfig` to its compiles, so per-directory EditorConfig tiers reach only IDEs. Put one `<asmdef>.globalconfig` with `is_global = true` beside each asmdef (the most specific file replaces `Default.globalconfig`; nothing merges), so tiers are per assembly: in hot-path assemblies (combat, core loop) set the allocation rules to **error**; in ordinary gameplay code set them to warning; in editor and tooling code set them to none. `error` blocks the build only if the analyzer is attached to that assembly's compile (an analyzer in a plain `Assets` subfolder attaches to every assembly). Info-severity rules never reach the Console: raise them to warning. Zero-GC discipline is imposed only on code that committed to zero GC — otherwise universal resentment gets the rules turned off wholesale.

```ini
# Example <asmdef>.globalconfig beside a hot-path asmdef (rule IDs follow the docs of the analyzer you install)
is_global = true
dotnet_diagnostic.HAA0301.severity = error   # closure capture
dotnet_diagnostic.HAA0101.severity = error   # implicit params array
dotnet_diagnostic.HAA0601.severity = error   # value type boxing
```
