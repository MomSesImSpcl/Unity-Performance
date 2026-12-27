# Architecture decisions: which way to build it, and when to ask first

Read this whole page before you decide how to build something new. It applies whenever there is more than one sensible way: singleton, ScriptableObject or reference; dependency injection container or not; event or direct call; `MonoBehaviour`, plain class or ScriptableObject; inheritance or components; state machine or behavior tree; one scene or several; Addressables or direct references; GameObjects or Entities; MVP or a plain UI component; how to save.

## Decide yourself or ask first

1. **The project already has a way**: follow it, also where this page prefers another. Look for one or two existing examples before you choose. Never add a second way next to the first; if the existing one hurts this task, say so in one line.
2. **The choice stays inside one feature** and a few files can undo it: decide yourself and name the choice and its reason in one line.
3. **The choice is stored outside a few code files**: in scenes, prefabs and assets, in files players already have, or in the signatures of most classes. Recommend one option with its reason and ask before you build on it. These are: a dependency injection container or another framework, a reactive or async library, Addressables or another content system, Entities, the scene structure, the networking model, the save format and the ids of content, ScriptableObject channels as the way systems talk, undo, replay or lockstep for the whole game, splitting an existing project into assemblies. Do not ask when the simplest option in the table below is enough (one scene, direct references, `PlayerPrefs`), or in a prototype or jam game: decide and say so in one line. If nobody can answer, take the option that is easiest to undo and say so.

[DEFAULT] The simplest option that solves the problem you have now. A pattern is only for a problem that has already appeared. Exception: data layout for many objects is decided at the start, because changing it later means a rewrite ([struct or class](data-layout.md#struct-or-class)).

## The decisions

Take the first option whose condition fits.

| You decide | Options, simplest first | Rules |
| --- | --- | --- |
| **How a class gets another object or system** | same prefab, scene or an asset: serialized reference. Created by code: the creator passes it. One system for the whole app that many classes need: one access point, filled by the boot scene. Never a singleton that creates itself | [shared access](shared-access.md) |
| **Where logic lives** | needs Unity callbacks, a Transform or the Inspector: `MonoBehaviour`. Game rules, calculations, anything worth a test: plain C# class or struct that a component calls. Stateless helper: static class | [one job per class](new-class.md#one-job-per-class) |
| **Where data lives** | differs per instance: field of the component. The same for all instances of one prefab: serialized field on that prefab. Shared by several prefabs or scenes, or one of many variants: ScriptableObject, whose serialized fields are never written at runtime. A running effect or ability: its own object, the asset is only the definition. Many entries that a loop runs over: arrays of structs | [ScriptableObjects](scriptableobjects.md), [data layout](data-layout.md) |
| **How two systems talk** | the caller knows the other and needs it to act: direct call, between two features in one direction only. Something happened, the sender must not know who reacts, and the listener can get a reference to the sender: C# event. A value that others show: getter plus changed event. There is one sender of its kind and the listener cannot get a reference to it (other scene, other prefab), or a designer wires both: ScriptableObject event channel | [call, event or mediator](systems.md#direct-call-event-or-mediator) |
| **Many variants of one thing** (items, enemies, skills) | only values differ: one class and one ScriptableObject per variant. Parts are combined freely: components. Behaviour differs: strategy. Inheritance only for a true "is a", at most two levels | [variants](systems.md#many-variants-of-one-thing-table-strategy-or-state-machine) |
| **Behaviour that depends on a mode** | a few modes: `enum` and `switch`. Modes with their own start, end and transitions: state machine. Priorities decide and most modes can interrupt most others: behavior tree | [state machine](state-machines.md#state-machine), [AI behavior](ai-behavior.md) |
| **Scenes and start-up** | one screen or a prototype: one scene. Several levels or screens and nothing that outlives them: one scene each, loaded with `LoadSceneMode.Single`. Systems that outlive a level: a persistent scene plus additive content scenes, started by a boot scene | [scenes](scenes.md) |
| **Loading content** | it ships with the game, and what each loaded scene references fits in memory: direct references. Parts of one scene's content must be loaded and unloaded separately, or it changes after release or comes from a server: Addressables. `Resources` only for a prototype or a few small assets. One system per project | [loaded assets](project-structure.md#assets-loaded-at-runtime-direct-reference-addressables-or-resources) |
| **GameObjects or Entities** | a few dozen active objects: an `Update` each. Hundreds to about a thousand: GameObjects with one manager loop, Burst jobs if the loop is heavy. Tens of thousands with regular logic: Entities. Between: weigh the points on the page | [when Entities](ecs.md#when-entities-is-the-better-choice-and-when-not) |
| **Structure of a screen** | small screen: plain component. Large or long-lived UI, or logic worth a test: presenter between model and view. Many bound values: data binding. All large screens of a project the same way | [UI structure](design-patterns.md#plain-component-or-mvc-mvp-mvvm-for-ui) |
| **State that survives a restart** | a few settings: `PlayerPrefs`. Progress: one versioned file per slot, written from plain data, not from components | [save data](save-data.md) |
| **Folders, assemblies, packages** | small project: folders only. Rules worth a test: one assembly for them and one for the tests. Compile time or unwanted references hurt: more assembly definitions | [project structure](project-structure.md) |

## Mixing them well

- **Draw the border outside the frame loop.** Interfaces, events and injection connect systems at start-up; inside a hot loop there are concrete types and flat data ([hot paths](systems.md#hot-paths-concrete-types-instead-of-abstractions)).
- **Dependencies point one way**: UI knows gameplay, gameplay knows data, never back ([who may reference whom](systems.md#dependencies-who-may-reference-whom)).
- **The same question gets the same answer everywhere** in one project. Write the choice down where the project keeps its decisions, if it has such a place.

## Open only if

- you write several classes that work together: [systems](systems.md)
- you need undo, replay, buffs, an adapter for an SDK or a facade: [design patterns](design-patterns.md)
- you have to find who owns existing code, what a change affects, or hand unfinished work over: the project's own map or guide for that, if it has one (for example the plugin Unity-Project-Architecture)
- you clean up code that already took the wrong way: [refactoring](refactoring.md), [anti-patterns](review.md#anti-patterns)
