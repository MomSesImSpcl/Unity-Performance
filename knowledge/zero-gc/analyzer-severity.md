# Zero-GC guardrails: keeping the gains from being eaten by everyday commits

Getting to zero is a one-time investment; the guardrails are a long-term asset. Three lines of defense, from the inside out: authoring time (Analyzer) → commit time (CI assertions) → review time (checklist).

## §1 Authoring time: tiered Roslyn Analyzer severity

- **Microsoft.Unity.Analyzers** (official, shipped with the VS / VSCode Unity plugin): the UNT rule set includes performance rules (UNT0028 for NonAlloc physics APIs, UNT0022 for SetPositionAndRotation, string tag comparison, and others). Enable it project-wide.
- **Heap allocation analyzers** (Heap Allocation Analyzer / ClrHeapAllocationAnalyzer family): squiggles under every implicit allocation right in the IDE. The HAA rule set covers closure capture, params arrays, boxing, enumerator boxing, implicit string conversion, and `new` on reference types. This is the single most important tool for making allocation *visible*.
- **Tiering strategy (EditorConfig per directory)**: in hot-path assemblies and directories (combat, core loop) set the allocation rules to **error** (it won't compile); in ordinary gameplay code set them to warning; in editor and tooling code set them to none. Zero-GC discipline is imposed only on code that committed to zero GC — otherwise universal resentment gets the rules turned off wholesale.

```ini
# Example .editorconfig for a hot-path directory (rule IDs follow the docs of the analyzer you install)
[*.cs]
dotnet_diagnostic.HAA0301.severity = error   # closure capture
dotnet_diagnostic.HAA0101.severity = error   # implicit params array
dotnet_diagnostic.HAA0601.severity = error   # value type boxing
```
