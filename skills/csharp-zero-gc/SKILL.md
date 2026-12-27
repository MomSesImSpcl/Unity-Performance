---
name: csharp-zero-gc
description: C# zero-GC engineering plans. Use when the user asks to make a system allocation-free, or mentions zero-GC, zero allocation, GC spikes, per-frame allocation budgets, object pooling systems, or preventing GC regressions. Produces a plan with commitment levels, acceptance criteria and regression guards, not a one-off code fix. For general stutter or FPS problems, or a single allocation found while optimizing, use unity-performance instead.
---

# csharp-zero-gc

Knowledge lives in topic files behind a two-level index. For C# code read the table [While you write C#](../../knowledge/coding/INDEX.md) and open the pages whose row matches; for everything else read [the knowledge index](../../knowledge/INDEX.md), open only the matching category index, then only the matching topics. Do not bulk-load folders or sibling skills. Topics contain binding rules, not optional background; loading less must not omit an applicable requirement.

## Choose the task

- **Focused explanation of an allocation pattern, library or guardrail:** read [garbage](../../knowledge/coding/garbage.md) and the detail page it names for the case; for libraries [libraries](../../knowledge/coding/libraries.md), for guardrails [allocation checks](../../knowledge/coding/allocation-checks.md). For commitment tiers and acceptance criteria, read [commitment tiers](../../knowledge/coding/zero-gc-tiers.md).
- **Allocation inventory, remediation, engineering plan or rough lead list:** follow the [zero-GC workflow](../../knowledge/workflows/zero-gc-plan.md). Narrow code fixes still require applicable evidence and guardrails.

Conceptual answers do not constitute project findings or acceptance. Do not initiate a project review for a conceptual question. Once making project-specific findings, proposing code changes or claiming a path is clean, apply the full relevant evidence, validation and reporting rules of the matching workflow.

Related skills: unity-performance covers bottlenecks and engine optimization; csharp-zero-gc covers system allocation commitments and regression guards; code-standards covers conventions, design and orchestrated reviews; unity-authoring covers content and editor how-to. Load a sibling only when that distinct workflow is needed.
