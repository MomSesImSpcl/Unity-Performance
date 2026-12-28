---
name: project-guide
description: Work in an existing Unity project without losing its structure. Use to find where something is or who owns it in an unfamiliar or large project, to see what a rename, move, delete or replaced system would break (also prefabs, scenes, saves, clients), to migrate old or contradictory code in steps, to write or correct a project map, to hand work over or resume it in a new session, or when the user asks for an architecture audit. How to write the code itself belongs to code-standards.
---

# project-guide

Read [work in an existing project](../../knowledge/project-guide/INDEX.md) and open only the page for the situation; never load the whole folder. The project's own instructions, decisions and documents win.

- If `unity-handbook.json` in the project root (or the older `unity-perf.json`, if only that exists) names a `map`, read that map first. Check what your change depends on in the current files.
- Look only at the part the task touches and what is connected to it. A check of the whole project needs the user's request.
- Templates for a [map](../../templates/project-docs/project-map.md), a [system page](../../templates/project-docs/system.md), a [decision](../../templates/project-docs/decision.md) and a [handover](../../templates/project-docs/handover.md): use them only where the project has no place for these facts; create documents only after the user says yes. A handover with no place and no yes yet goes into your last answer.

Related skills: code-standards covers C# conventions, design and reviews; unity-performance covers bottlenecks and optimization. For how to build what you add, read the table [While you write C#](../../knowledge/coding/INDEX.md).
