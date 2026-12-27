---
name: code-standards
description: Unity C# coding standards, write-time performance rules and code review. Use whenever writing, editing or refactoring Unity C# scripts (MonoBehaviours, gameplay systems, UI, managers), even if the user doesn't mention performance or standards, so code is written fast and allocation-free from the start. Also use when the user mentions coding standards or conventions, writing code to spec, defining standards for a project, cohesion and coupling, design pattern selection, or naming conventions, or wants a code review on the design and standards dimension. A review aimed at speed, frame rate or memory belongs to unity-performance.
---

# code-standards

Knowledge lives in topic files behind a two-level index. For C# code read the table [While you write C#](../../knowledge/coding/INDEX.md) and open the pages whose row matches; for everything else read [the knowledge index](../../knowledge/INDEX.md), open only the matching category index, then only the matching topics. Do not bulk-load folders or sibling skills. Topics contain binding rules, not optional background; loading less must not omit an applicable requirement.

## Choose the task

- **Writing or editing Unity C# code:** apply the [core write rules](../../rules/unity-csharp-core.md) from the start rather than fixing the code afterwards. Before you write, open every page of the [table](../../knowledge/coding/INDEX.md) whose row matches the code: structure and architecture ([new classes](../../knowledge/coding/new-class.md), [systems](../../knowledge/coding/systems.md)) as well as the hot path, and the pages on requests, items, rewards and outside data when players, servers or foreign files are involved, also if the user does not mention security. Open a detail page when the page names its case. When the code touches another area (networking, animation, rendering, VFX, 2D, assets, a target platform), open only that area's category from the [knowledge index](../../knowledge/INDEX.md). Writing tasks do not load the review protocol.
- **Focused convention or design question:** read only the matching page of the [table](../../knowledge/coding/INDEX.md). State that these are plugin defaults; project conventions take precedence.
- **Code review on the design and standards dimension, or defining standards:** follow the [code review](../../knowledge/workflows/code-review.md) or [defining standards](../../knowledge/workflows/define-standards.md) workflow.
- **Other languages:** primary scope is C#/Unity. Use the optional [other-languages](../../knowledge/other-languages/INDEX.md) rules only when writing or explicitly reviewing that language.

Conceptual answers do not constitute project findings or acceptance. Do not initiate a project review for a conceptual question. Once making project-specific findings, proposing code changes or claiming a path is clean, apply the full relevant evidence, validation and reporting rules of the matching workflow.

For performance localization, the Profiler workflow and engine-layer optimization use unity-performance; for the limits of C# micro-optimization (SIMD, unsafe, memory layout) see the [optimization ladder](../../knowledge/coding/optimization-ladder.md); for dedicated zero-GC remediation use csharp-zero-gc.

Related skills: unity-performance covers bottlenecks and engine optimization; csharp-zero-gc covers system allocation commitments and regression guards; code-standards covers conventions, design and orchestrated reviews; unity-authoring covers content and editor how-to; project-guide covers finding your way in existing code, change impact and handover. Load a sibling only when that distinct workflow is needed.
