# Project map: where things are, who owns them; short pages on single systems

A map is one page in the project's documents that says where each feature is and who owns its state, so nobody loses the structure of a large project. Templates: [map](../../templates/project-docs/project-map.md), [system page](../../templates/project-docs/system.md), [decision](../../templates/project-docs/decision.md).

## When a project needs one

- **Large project** (more than one person or agent can keep in mind; the session start speaks up at about 500 scripts): the map is a fixed part. Is there none, suggest it in one line at the first task in which you had to find your way, and write it after the user's yes, from what you found. Do not search the whole project for it: list the features you know, and add others when a task reaches them.
- **Small project:** only if places or owners are hard to find out. An `INDEX.md` or README that already does the job is the map.

Name it in `unity-handbook.json` in the project root, with its path from there (an old `unity-perf.json` is renamed, never kept beside it):

```json
{ "map": "Docs/project-map.md" }
```

From then on every session, also after a long conversation was shortened, starts with the path of the map and with the lines in it whose paths no longer exist (Claude Code; elsewhere name the map in the project's `AGENTS.md`).

## Document the structure of a game: what goes in the map and what does not

- **Map:** Unity version and main packages, start-up, one row per feature: owner of its state, path, how to check it. Borders to packages, content, network and saves. Words with a special meaning in this project. Write paths in backticks, from the project root (`Assets/Scripts/Inventory/`), so that the check finds them.
- **In the map, also a table "I want to change … | go to"** for the usual tasks. Before you name a file, look at who calls it: the same rule often exists twice, and only one copy is used in the game. Name that one, and say what the other is for.
- **In the map, also what breaks without a compile error:** methods that only prefabs, scenes or animation clips call, lists filled in the Inspector, names in strings, ids in saves and network messages, code that must run the same on every client. Search the prefabs and scenes for it; the code alone does not show it.
- **System page,** only for what is expensive or unclear to find out: purpose, what it owns and does not own, entry points, [contract](owners.md#contract-of-existing-code-what-it-promises-order-failures), where additions go, what must stay true, tests.
- **Decision,** only for a choice with consequences: reason, what was rejected, when to look at it again.
- Not: lists of all classes, methods or assets, or what the code already says.

Keep apart what is **wanted**, what you have **seen** in the code, what was **tested** (and where) and what is only **planned**. One fact stands in one place; others link to it. If the project has rules for its documents, for example a wiki, they win over this page.

When the map gets hard to scan, split it by feature area, with links to the parts. Do not replace it with a generated list of all symbols.

## Keep it right

1. After a change of owner, place, interface, start-up or a rule that must hold, correct the affected line in the same change. A change inside a class that keeps all this needs no edit.
2. After moves and renames correct the paths. An existing path can still describe old behavior, so check names and owners too.
3. A statement that contradicts the code gets marked, and you find out which one is meant before you rely on it. Neither the code nor the old document is right by itself.
4. Merge doubles into one place and correct the links. Move finished tasks out of the pages people read.
