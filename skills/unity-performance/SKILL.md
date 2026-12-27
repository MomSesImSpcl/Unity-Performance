---
name: unity-performance
description: "Unity performance optimization. Use when the user asks to optimize a class, view, function, folder or an entire module, or mentions stutter, lag, frame drops, low FPS, jank, overheating, battery drain, GC allocation, memory leaks, DrawCalls, batching, overdraw, slow loading, large build size, Profiler, PerfDog, or crash rates. Also covers pure C# micro-optimization: algorithmic complexity, memory layout, SIMD, and compiler-level tuning. Fixing individual allocations found while optimizing belongs here; a committed plan to make a whole system allocation-free with regression guards belongs to csharp-zero-gc."
---

# unity-performance

Knowledge lives in topic files behind a two-level index. For C# code read the table [While you write C#](../../knowledge/coding/INDEX.md) and open the pages whose row matches; for everything else read [the knowledge index](../../knowledge/INDEX.md), open only the matching category index, then only the matching topics. Do not bulk-load folders or sibling skills. Topics contain binding rules, not optional background; loading less must not omit an applicable requirement.

## Choose the task

- **Focused explanation or technique question:** read only the matching topic. Add [runtime compatibility](../../knowledge/coding/runtime-compatibility.md) when the answer depends on runtime or compiler support.
- **Slow lights or shadows:** start with [what to change first](../../knowledge/lighting/lighting-profiling.md): one setting, measure, then code. More: [lighting index](../../knowledge/lighting/INDEX.md).
- **Symptom diagnosis, device acceptance, live incidents, or review/optimization of project code:** follow the matching workflow: [symptom diagnosis](../../knowledge/workflows/diagnosis.md), [device acceptance or live incidents](../../knowledge/workflows/device-acceptance.md), or [performance review](../../knowledge/workflows/perf-review.md) for project code (scale the report to the target as its execution rules require).

Conceptual answers do not constitute project findings or acceptance. Do not initiate a project review for a conceptual question. Once making project-specific findings, proposing code changes or claiming a path is clean, apply the full relevant evidence, validation and reporting rules of the matching workflow.

The topics are validated criteria and standard implementations: a safety net and a source for citations, not a ceiling. Propose something better when you have it.

Related skills: unity-performance covers bottlenecks and engine optimization; csharp-zero-gc covers system allocation commitments and regression guards; code-standards covers conventions, design and orchestrated reviews; unity-authoring covers content and editor how-to. Load a sibling only when that distinct workflow is needed.
