---
name: csharp-zero-gc
description: C# zero-GC engineering plans. Use when the user asks to make a system allocation-free, or mentions zero-GC, zero allocation, GC spikes, per-frame allocation budgets, object pooling systems, or preventing GC regressions. Produces a plan with commitment levels, acceptance criteria and regression guards, not a one-off code fix. For general stutter or FPS problems, or a single allocation found while optimizing, use unity-performance instead.
---

# csharp-zero-gc

Knowledge lives in small topic files behind a two-level index. Read [the knowledge index](../../knowledge/INDEX.md), open only the matching category index, then only the matching topics. Do not bulk-load folders or sibling skills. Topics contain binding rules, not optional background; loading less must not omit an applicable requirement.

## Choose the task

- **Focused explanation of an allocation pattern, library or guardrail:** read only the matching [zero-gc](../../knowledge/zero-gc/INDEX.md) or [gc-allocation](../../knowledge/gc-allocation/INDEX.md) topic. For commitment tiers and acceptance criteria, read [commitment tiers](../../knowledge/zero-gc/commitment-tiers.md).
- **Allocation inventory, remediation, engineering plan or rough lead list:** follow the [zero-GC workflow](../../knowledge/workflows/zero-gc-plan.md). Narrow code fixes still require applicable evidence and guardrails.

Conceptual answers do not constitute project findings or acceptance. Do not initiate a project review for a conceptual question. Once making project-specific findings, proposing code changes or claiming a path is clean, apply the full relevant evidence, validation and reporting rules of the matching workflow.

Related skills: unity-performance covers bottlenecks and engine optimization; csharp-zero-gc covers system allocation commitments and regression guards; code-standards covers conventions, design and orchestrated reviews; unity-authoring covers content and editor how-to. Load a sibling only when that distinct workflow is needed.
