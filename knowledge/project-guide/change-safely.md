# Change or extend existing code: where it belongs, what it can break, what to check

For every change to something that exists. Depth follows the risk: for a private rule with known callers that no scene, prefab, animation clip or string uses, look at its owner, the method and its tests; for a public interface, a serialized field, type or asset (also a private `[SerializeField]` field), saved or network data, shared state, platform code or start-up order, go through the table below.

## Before you write: where an addition belongs

Know the behavior that is asked for, the current owner, whether it already exists elsewhere, the place meant for such additions, and how you will check it. Unknown users are a risk to name, not proof that there are none.

Take the first that fits: use what exists, extend it, combine existing parts, write it locally in the owning system, create a new system. Do not force a wrong fit: if the meaning differs, separate code is right; say what the difference is. The same code can stand for different game rules. General code without a game rule follows [reuse](../coding/reuse.md) instead; package-first wins where it is switched on.

Look for existing factories, registries, component lists, installers, bootstraps and packages first. Never add a second manager, event bus, save service, scene loader or start-up because you did not know the first. Good: a new quest condition in the existing registry. Bad: a second quest manager. Right exception: a minigame with its own lifetime and no shared state.

Keep the error handling, lifetime and checks that are there. Name an unrelated problem in one line; finding it is no permission to rewrite it. How the new code is built: [coding table](../coding/INDEX.md).

## What a change can break: callers, prefabs, saves, network, platforms

| Kind of link | Look at | Compiling does not show |
| --- | --- | --- |
| code: the signature of a method, a public interface | callers, implementations, overrides, generic uses, extension methods, assembly references | behavior of the callers, other platforms and defines |
| scenes and assets | fields, prefabs, nested prefabs, variants, ScriptableObjects, GUIDs, managed references, UnityEvents, animation events: [serialized references](serialized-references.md) | lost values and overrides, listeners that no longer bind |
| run time | factories, containers, start-up and clean-up, publishers and subscribers, reflection, generated registration | order, cancellation, disposal, code that stripping removed |
| content | Addressables keys, labels, catalogs, `Resources` paths, import and build steps | what is in the build, loading and unloading, a content update |
| platform | defines, assembly filters, editor and runtime code, native plug-ins, server build | the build for each affected target |
| lasting data and other programs | saves, network messages, RPCs, web services, package users, mods | old data, mixed versions, recovery after errors |
| behavior | who owns the state, checks, timing, order, prediction, what callers silently expect | everything of it |

A method that many classes call: add the new form beside the old one, move the callers, then remove the old one; or change all callers at once if they are all in this repository. Either way, check scenes, clips, strings and outside users before the old form goes. Search direct users first; go to their users only where the promise passes on. An inner change that keeps the behavior needs no list of the whole graph.

For each risky link note: what changes, who uses it, where you saw it, how you will check it. Say how you know it: **seen** in current files, **assumed** from a pattern, **tested** (in which setup), or **unknown**.

Example: a renamed serialized field also touches a prefab override and a key in a custom JSON save. `FormerlySerializedAs` covers the first, the save needs a migration of its own, and a clean compile proves neither.

## Remove dead or unused code

- **No C# user does not prove it is unused.** Search its name in prefabs, scenes, assets, animation clips and strings, and look for attributes that start it (`[RuntimeInitializeOnLoadMethod]`, Inspector buttons). Something switched off in a prefab can be switched on by code.
- **Follow what the removal leaves behind**: a field, base class, interface, event, `using` or file (with its `.meta`) that only the removed code needed is unused now too. Search again until nothing new turns up.
- Only remove. No rewriting, moving or renaming on the side. A value that a prefab still stores for a removed field does no harm.
- **Leave what may be wanted and name it with the reason in one line each**: empty methods that a prefab calls, commented-out tools, parameters with a TODO. Without version control, say so before you delete what nobody can restore.

## Old clients, mods, other repositories: users outside the project

Old clients, a deployed server, saves of players, mods and other repositories do not show up in any search. Before you delete or change something public, find out which versions must work together and test old with new where the project supports it. If you cannot reach a user or service, name it and what stays unchecked.

For a change across repositories note each repository, the pinned version and who maintains it. A relative path in one repository proves nothing about the other. Change the interface so that both versions work, move the users, then remove the old one. Never push to another repository without permission. No editable copy of a package: say so, and never edit `Library/PackageCache`.

Files that players already have: [formats and versions](../coding/save-formats.md). Never test a migration with their real files, only with copies.

## Which tests and checks to run after a change

| Changed | Check |
| --- | --- |
| a local rule | existing tests of it, limits and edge cases |
| a component or its lifecycle | Play Mode from the start scene, scene change, switching off and on again |
| a serialized field, type or asset | old assets: base prefab, variants, scene overrides; values kept, no missing scripts |
| assembly, package, public API | every affected user and platform compiles; tests of the package |
| loading by name, reflection | a real player build for the affected backend |
| save or network format | old data, mixed versions, failed and repeated requests; for network state also late join and reconnect ([tests](../networking/testing-debugging.md)) |
| Entities or a mix with GameObjects | right world, baking, system order, clean-up of the bridge |
| documents | paths, names and owners in them are right |

Use the project's own test commands; for a small change that only one part can feel, run the tests of that part; for shared code, also those of its users. Without Unity, check code, settings, asset text and the diff, and name the import, play and build checks that did not run. Tell an old failure from a new one. Never lower the goal silently, and never write "checked" without saying what ran.

At the end: compare with the request, read your own diff, update the [project map](project-map.md#keep-it-right) if owners, places or interfaces changed.
