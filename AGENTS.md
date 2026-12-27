# Extending this repository

For everyone, human or AI agent, who adds or changes something here. Projects that install the plugin never load this file.

## Goal

An agent that writes Unity code finds and applies the right rules by itself, while it works, without the user naming them, and writes the best performing code possible.

- More code or a higher cost per task is fine when the result runs faster.
- Garbage counts even where one small test shows no loss: it adds up in a large project.
- Performance is not all: project structure, best practices and architecture decisions (singleton or ScriptableObject, events, state machines) must be found and applied the same way.
- Agents apply a rule directly. Do not tell them to measure first; if the best choice depends on something, name what it depends on.
- Rules fit any Unity project: no project names, no studio habits, no private facts, no local paths. The repository is public.

## Where things go

| Place | Holds |
| --- | --- |
| `rules/unity-csharp-core.md` | the short rules that nearly every C# file needs; in the context of every Unity session, so keep them few |
| `knowledge/coding/INDEX.md` | the table "You write X, read Y"; in the context of every Unity session. Below it a list of the detail pages, which only searches read |
| `knowledge/coding/` | entry pages (one per activity) and their detail pages |
| `knowledge/project-guide/` | how to work in a project that exists: find, change, map, hand over. How to build something stands in `coding/` only |
| `numbers/` | figures that only prove a rule, with their test setup; search does not return them |
| other folders of `knowledge/` | rendering, shaders, authoring, recipes, platforms, packages; each with an `INDEX.md` |
| `optional/game-protection/` | opt-in module, off by default; never linked from `knowledge/`. Each method has a section in `switches.md` and an entry in the README table. A new method goes into a new category, or an old `true` for its category would switch it on without a decision |
| `utilities/` | a Unity package in its own small Unity project, with its own [rules](utilities/AGENTS.md), version and releases. A pull request changes either the package or the handbook, not both |
| `research/` | sources and findings; agents that use the plugin never read them |

An **entry page** holds what most code of that kind needs. Its first sentences name the cases in the words people search for, its last section, "Open only if", names each detail page with the case it is for. A **detail page** holds what only some of that code needs. Topics that only matter on demand (ECS, build settings, choosing a library, reviews) have a table row that names the trigger. One-off guides and settings stay out of the table.

## Add a rule

1. **Search first**, with the words an agent would use. The rule exists: improve it where it stands. Each rule has one place; other pages link to it.
2. **Have proof.** Write down what the source says in `research/findings/`, with address, version and date, or your own measurement with its setup. No source and no measurement means no rule. A vendor's claim is not a measurement.
3. **Pick the page by what someone writes**, not by technology. Most code of that kind needs the rule: entry page. Only some does: detail page, linked with its case. A rule whose breach fails silently stands on the entry page, because nobody looks for it.
4. **Word it so that it cannot be applied wrongly.** Condition, exception, trade-off, version, platform and backend stand next to the rule. No ranking without its condition. For libraries and packages: one measured pick per job. uGUI and UI Toolkit are not ranked. A performance rule that could cost a security check names the form that keeps both; without one, [security wins](knowledge/coding/project-conventions.md#security-before-speed).
5. **Numbers** that are needed to choose or to write the code stay in the rule. Numbers that only prove it go to `numbers/`, linked from the rule.
6. **Make it findable.** Search reads sections: a heading names the case in search words, with API names and synonyms. Then search for the case in three ways; the page must come up.
7. **Length:** as little text as does the job, but never at the cost of a condition. There are no size limits. A section over about 3.5 KB gets another heading, not a shorter rule.

A new activity gets a new entry page and a table row; a new detail page gets a line in the list below the table. Do not add a page that repeats another one from a second angle.

## Change or move rules

Move sentences, do not retell them: shortened rules lose their conditions. After a larger change, a second person or agent who did not write it compares the old and the new text rule by rule. In the last regrouping this found lost or changed conditions in every group, although a script had matched every sentence.

## Before the pull request

- Branch from a fresh `origin/main`. The owner merges.
- Links and indexes are right, moved pages are listed in [MIGRATION.md](MIGRATION.md), code examples compile with C# 9 and the Unity version in `plugin.config.json`.
- The version is raised in all files that hold it, and the checks pass: [Development](README.md#development).
- Something that must not affect normal work (an optional module) stays off by default and outside `knowledge/`, and a test shows that search and hooks do not load it.
