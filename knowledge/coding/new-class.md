# New or changed C# code: class, component or script, its structure, names and documentation

Read this whole page before you write the code. It applies whenever you write or edit Unity C# code: a new `MonoBehaviour`, component, manager, service, plain class, struct, interface, enum, event or helper class, and also a method, field or property in an existing one. For several classes that work together, read [systems](systems.md) too. Repository conventions take precedence over [DEFAULT] items; [HARD RULE] items are what a review will fail. Where to find the project's conventions: [which rule wins](project-conventions.md).

## Before you write

- State the scope first: hot or cold, and which project conventions you follow.
- **Hot path** = runs every frame or at high frequency: Update/LateUpdate/FixedUpdate, coroutine loop bodies, combat, UI refresh, network send/receive, spawn/despawn peaks, and any path every user interaction goes through. Cold paths (editor tools, one-off scripts, initialization) put readability first. As a recommended default, initialization counts as cold only outside play, and loading work such as pool warm-up can still cause load hitches.
- Hot-path code ships with its complexity, the upper bound of N, and its allocation profile (0 B/frame, or what allocates and when). [HARD RULE]
- New modules state their responsibility in one sentence, their dependency direction and their interface surface.
- **[HARD RULE] Search before you write**: before you write a helper, extension method or utility, search the project's own code, the installed packages, then the engine and BCL API for one that already does it. A second copy of existing logic is rejected in review. Use `find_helper` first if it is available. If a package-first mode is set (plugin options or `promotion.mode` in `unity-handbook.json`), decide before writing whether the code belongs in the shared package; that covers types and components too ([search order, where shared logic goes, package-first](reuse.md)).
- **Build only what you need now (YAGNI);** keep it simple (KISS).

## Goals for every line

The goals must be met; the approach is yours.

- **Peak algorithmic efficiency**: think about the optimal order of magnitude before you start. What can be precomputed isn't computed at runtime, what can be incremental isn't done in full, what can be event-driven isn't polled (as a recommended default: a value that changes every frame can be cheaper to poll, and event-driven progression needs the signal-trust audit of [universal rule 10](#hard-rules-for-every-class)).
- **Space discipline**: choose by access pattern, allocate by budget. Predictable capacities must be pre-set; caches must have a cap and an invalidation policy.
- Zero GC on hot paths, high cohesion with low coupling, consistent names and style: the sections below.

## One job per class

- **The test: what changes together lives together; what doesn't, doesn't.** A class or module's single responsibility means exactly one class of requirement can force it to change.
- **One job per component** [DEFAULT]: split an entity's behavior into small components that each do one thing. Not one `PlayerController` that moves, jumps and picks things up, but `PlayerMovement`, `PlayerJump` and `PlayerPickup`. A new capability is a new component, not more code in an existing one; components talk through small interfaces, events or data, never each other's internals.
  - Components that depend on siblings declare them with `[RequireComponent(typeof(PlayerMovement), typeof(PlayerJump))]` and cache them with `GetComponent` once in `Awake`, never per frame.
  - [DEFAULT] Soft size limit: 200–300 lines per class; past it, decide whether it splits. Don't over-split into classes with a single method.
- **Thin MonoBehaviours** [DEFAULT]: game rules (damage, inventory, scoring, economy) live in plain C# classes that don't derive from `MonoBehaviour`; components only connect Unity objects, input and networking to them. The test: the rules run in EditMode tests without a scene, and swapping the input or netcode layer leaves them untouched.
- **Logic that only operates on a type's data belongs into the type itself**, not scattered across Util classes; cross-type flows stay in a Service/System. Hot data in arrays: [concrete types instead of abstractions](systems.md#hot-paths-concrete-types-instead-of-abstractions).
- **Components, not an inheritance tree**: assemble capabilities from components; when a tree has gone wrong: [components or inheritance](design-patterns.md#components-or-an-inheritance-tree).

The class exists already and does too much: [split it](refactoring.md).

## Struct, class or record

- **Struct**: for small, short-lived data processed in groups (no GC and cache friendly). A `T[]` of structs stores the values inline, but `foreach` over it and the `List<T>` indexer hand out copies, so avoid large mutable structs ([struct or class, copies](struct-copies.md)).
- **Class**: otherwise, such as components, services and the plain classes that hold the game rules. Each instance is a separate heap object, and a `T[]` of classes holds only references to them.
- **When it is a struct** [DEFAULT]: `readonly struct` with `readonly` fields is the default form; mutable structs may not be used as dictionary values or returned from properties (copy-semantics traps).
- **When it is a class**: mark classes `sealed` when not designed for inheritance, as a design marker: in Unity 6.6 it does not make override calls direct on Mono or IL2CPP.
- **Three to five parameters that always appear together** (`x,y,z`, `userId,roleId,serverId`) become one struct or record, together with the functions that only operate on them. On hot paths a struct: in Unity 6.6's C# 9 a `record` is a heap-allocated class with virtual equality calls, and `record struct` does not exist. A positional record needs an internal `IsExternalInit` declared in its assembly.
- Passing structs, calls on struct implementations: [data and types](data-layout.md#pass-read-and-change-structs-without-copies).

## Hard rules for every class

Writing code and reviewing code share these criteria.

1. [HARD RULE] **Hot-path complexity declaration**: hot-path functions with two or more levels of nesting, or that process collections, state their complexity and the upper bound of N.
2. [HARD RULE] **No unexpected allocation within a frame or within a request.**
3. [HARD RULE] **One-directional dependencies**: lower layers don't reference upper layers; reverse dependencies are decoupled by pushing an event or interface downward.
4. [HARD RULE] **Single responsibility, expressible in one sentence.**
5. [HARD RULE] **Errors are never silent**: no empty catch, no ignored error, no logging-and-continuing into a bad state. Failure paths must produce UI or state feedback, or carry an explicit comment on why they're ignorable.
6. [HARD RULE] **Magic numbers get names**: when you see a magic number, search for its authoritative definition (protocol, constant table) first — using the wrong carrier is far worse than not naming it at all.
7. [HARD RULE] **Minimize mutable shared state**: globally writable singletons, public mutable fields, and bare cross-thread sharing are rejected outright. As a recommended default, share data across threads through `lock`, `Interlocked` or immutable data.
8. [DEFAULT] Functions no longer than 50 lines, no more than 4 parameters, no more than 3 levels of nesting; comments explain *why*; in C#, every type and member is documented as in [documentation rules](#documentation-hard-rule).
9. [HARD RULE] **Lifecycle and async ordering**: for every combination of an async process (coroutine, tween, callback, timer) and a state flag, check the abort paths one by one. A callback that outlives its host needs a liveness guard on its first line. `?.` and `??` are banned on UnityEngine.Object. So are `is null` and `is not null` where a destroyed object must count as null: they test only the C# reference, so a destroyed object reads as not null. Use `== null` or the implicit bool conversion. Any entry point that fires a request on tap needs in-flight protection that resets on both success and failure. Cleanup order must be reviewed — base before self, `Clear()` before iterating, and similar patterns are "done but ineffective."
10. [HARD RULE] **Signal source trustworthiness**: event-driven progression requires a bidirectional audit for false negatives and false positives (under what conditions is it not fired, under what conditions is it fired wrongly). Global broadcasts are checked subscriber by subscriber.
11. [DEFAULT] **Consistent handling of the same state across multiple sites**: when you find twin implementations, list the feature points first and compare them item by item — don't report only the difference you happened to bump into.

**Fix the root cause, not the symptom.** A quick `if (x == null) return;` for a NullReferenceException may hide a bad call deeper down. Ask why it happens first.

## Hot paths in C# and Unity

- **[HARD RULE] Hot paths (Update / combat / UI refresh / network send-receive) hit GC Alloc = 0 B within a frame.** Check the five allocation sources by default:
  - string concatenation, LINQ, closure capture (require a static lambda or explicit state) and, at C# 9, method groups converted to a delegate (cache the delegate in a field): [strings, LINQ, closures](garbage.md);
  - boxing (a struct passed as an interface, value types passed to `params object[]`): [boxing, pools, logging](garbage.md#boxing). A `params` call allocates its argument array for any element type.
  - temporary collections: `stackalloc` ≤512 B → ArrayPool/ListPool → resident pre-allocation ([three-tier buffers](buffers.md)). `ArrayPool<T>.Shared` re-allocates after every GC on Mono (IL2CPP players: a 64 KB `byte[]` after some GCs) and never pools arrays over 1,048,576 elements, so per-frame buffers stay resident ([limits](garbage.md#arraypooltshared)). `stackalloc` on Mono: a method containing it is never inlined, so keep it out of tiny hot helpers; ARM64 always zeroes the block (skipping `localsinit` saves nothing there); on Windows x64 a block of 4080 B or more is left partly unzeroed (clear such buffers yourself).
  - `stackalloc` never inside a loop body, whatever the size: the memory is freed only when the method returns, so allocate once before the loop and reuse the span; async methods can't use it.
  - A rented array can be longer than you asked for and hold old contents: track the length and clear it when needed. Return it in `finally`/`using` only when nothing else (a job, a callback, pending async I/O, a span or pointer) can still hold it; otherwise the data is corrupted silently.
- **[HARD RULE] Struct parameter passing**: structs go by `in` from the size given per backend in [data and types](data-layout.md#pass-read-and-change-structs-without-copies); hot-path calls on struct implementations go through a generic constraint (`where T : IEffect`), never an interface-typed parameter (which boxes). In Windows x64 players, for calls that are not inlined, a `readonly struct` by `in` paid from 16 B on Mono (8 B with `float` fields), from 32 B in Burst 2.0.0 and only at 64 B on IL2CPP. Without `readonly`, a member called through `in` copies the struct first.
- **[HARD RULE] Unity API discipline**: cache `GetComponent` / `Camera.main` outside loops; use the NonAlloc physics family in 3D (in 2D the `*NonAlloc` methods are obsolete in 6.6: use the overloads that take a `ContactFilter2D` and an array or list); compare tags with `CompareTag`; no `Find` / `SendMessage` on hot paths; cache and reuse coroutine `yield` objects, and prefer UniTask for new async code. Refresh a cached `Camera.main` when the main camera can change (scene loads, camera swaps), and test it with `==` where the camera can be destroyed. Cache `WaitForSecondsRealtime` only per coroutine: it keeps per-wait state, so coroutines that wait at the same time must not share one instance ([coroutines](garbage.md#coroutines-and-async)).
- **Parameter types**: hot methods take `ReadOnlySpan<T>` or the concrete type (`T[]`, `List<T>`), not `IEnumerable<T>`, whose `foreach` allocates a boxed enumerator per loop ([narrow surfaces](systems.md#dependencies-who-may-reference-whom)).

## Events, subscriptions and async

- **Event and delegate subscriptions must be paired with unsubscription** (symmetrically in OnEnable/OnDisable in Unity), otherwise you get leaks plus ghost callbacks. `async void` is permitted only in event handlers; everything else defaults to `async UniTask` (without the package: `async Awaitable`): both are pooled, `Task` allocates per call. Use `Task` only where an API requires it (third-party or .NET library code, `Task.Run` thread-pool work) or off per-frame paths. Await each `Awaitable` once and never keep it after completion: it returns to its pool once awaited. On IL2CPP a UniTask call that completes within one frame still allocates with the workaround UniTask ships; where that decides, use `Awaitable` (0 B per same-frame resume on IL2CPP) ([async costs](async-threads.md)).
- `System.Action` covers most gameplay events (0 to 16 parameters, void return), and saves code. Names: [rule 10](#what-names-say). Frequent events: [allocation-free events](timers-events.md#events).
- Custom event data: a new `EventArgs` type only when needed (example from Unity's C# style guide: a read-only struct).
- What else a component must clean up, stop or reset (pool objects, coroutines, tweens, statics with domain reload off): [lifecycle](lifecycle.md).

## Methods

- **[DEFAULT] Early return first**: guard clauses return illegal and boundary cases at the top of the function so the main logic never grows an indentation level; delete the `else` that follows a `return`.
- **[DEFAULT] No hidden side effects**: a method named like a pure query (`Get`, `Find`, `Is`, `Has`, `Count`) doesn't change state. A method that changes state may return what it produced or found (`GetOrCreatePlayer()`, `Pop()`, `HashSet.Add` returning `bool`), as long as its name states every effect. `out`/`ref` only when that output is the method's single purpose (`TryGetItem(id, out item)`), never as a side channel of a method that does something else. The clause is about outputs: `in`, or `ref` used only to avoid copying a large struct, is not an output, so it does not limit them ([struct passing](#hot-paths-in-c-and-unity)); a `TryFormat(Span<char> destination, out int written)` shape counts as one purpose.
- **[DEFAULT] No flag parameters that switch behaviour**: `GetAngle(bool inDegrees)` becomes `GetAngleInDegrees()` and `GetAngleInRadians()`. A bool that selects a mode hides two methods in one.
- **[DEFAULT] Few overloads**: only the signatures callers actually use, and each overload takes a different number of parameters, so a call site never depends on subtle type matching.
- **[DEFAULT] One thing per line**: no comma expressions chaining multiple side effects, no nested ternaries; every step of a fluent chain should be readable and nameable (LINQ / Stream are themselves restricted on hot paths — see [hot paths](#hot-paths-in-c-and-unity)).
- **[DEFAULT] Exceptions are for exceptional cases only**: expected failures (not found, validation failed) return `bool TryXxx(out)` or a Result type. `throw` never belongs on a hot path. Entering a `try` costs little, but on Mono any exception clause (`try`/`catch`, `try`/`finally`, `using`, `lock`, and the `try`/`finally` of a `foreach` over `List<T>`) stops the method from inlining and keeps handler-live locals in memory: keep the `try` in an outer, non-hot method and use an indexed `for` in tiny hot helpers. IL2CPP emits C++ `try` blocks. Effect size not measured.
- [DEFAULT] `switch`: indent cases under the switch and add a `default`, even when all values are covered; the plugin's `default` logs or throws ([lifecycle](lifecycle.md)). On hot paths use `Debug.Assert` or a `[Conditional]` log instead.

## Names

The only purpose of a name is to **let the reader know what it is, in what unit, and in which direction, without clicking into the definition**. Format (casing) is settled once by the table below; all remaining effort goes into semantics.

PascalCase = `PlayerState`, camelCase = `playerState`, UPPER_SNAKE = `MAX_RETRY`.

| Element | C# |
|------|-----|
| Types (class/struct/enum/interface) | PascalCase; interfaces prefixed `I` (`IDamageable`); for an ability, `I` plus an adjective (`IKillable`, `IDamageable<T>`) |
| Methods / functions | PascalCase |
| Locals / parameters | camelCase |
| Private fields | `_` + camelCase (`_hpCurrent`), `[SerializeField]` fields too: the Inspector hides the `_`. A project that already uses `m_` or bare camelCase keeps it. Never rename an existing serialized field only for style: [it loses its data](serialized-fields.md) |
| Public fields / properties | PascalCase (properties); a public mutable field is itself a violation ([hard rule 7](#hard-rules-for-every-class)) |
| Constants | PascalCase (`MaxRetryCount`), or UPPER_SNAKE per project |
| Enum members | PascalCase |
| Generic parameters | `T`, or `T` + a semantic name (`TState`) |
| File names | PascalCase = the primary type's name, one primary type per file |
| Namespaces | PascalCase, no special symbols or underscores; sub-namespaces with dots; they mirror the folder path under the assembly root (`Company.Product.Gameplay.Store` in `Gameplay/Store/`); a package may opt out to one namespace per assembly, stated in its own docs |

**[HARD RULE] Within one repository, one element gets exactly one spelling.** The table is the default absent a project convention; where the project already has one (especially for C++ and Unity serialized fields), the project governs — but it must be consistent repo-wide.

- A MonoBehaviour's file name matches its class. Other types may share the file, but only one MonoBehaviour per file.
- Namespaces avoid clashes with other code and Asset Store packages. Add a `using` instead of typing prefixes; two same-named classes from different namespaces are written with the prefix.
- Class names are nouns; methods start with a verb; variable names are nouns (bools excepted); Hungarian notation is not common in Unity.
- Names must be easy to pronounce and search for.
- [DEFAULT] Avoid special characters (backslashes, symbols, Unicode) in identifiers, although C# allows them: some Unity command-line tools break. No jokes or puns in names.

## What names say

1. **[HARD RULE] Names carry units and coordinate systems**: `timeoutMs` / `delaySec`, `speedMetersPerSec`, `posWorld` / `posLocal`, `sizeBytes`. A great many production incidents historically come down to "milliseconds passed as seconds" — putting the unit in the name is the last line of defense outside the type system.
2. **[HARD RULE] Boolean names read as a question and are semantically positive**: `isReady` / `hasLoaded` / `canAttack`; no double negatives (`notDisabled`). The same goes for functions returning booleans (`IsAlive()`, not `CheckAlive()` — `Check` doesn't tell you what comes back).
3. **[HARD RULE] Function name = verb + object, and it must be honest**: `LoadConfig()` may not also mutate global state on the side; side effects belong in the name (`LoadAndCacheConfig`). Reads without side effects use a noun or Get; expensive operations may not masquerade as properties (doing IO inside a C# property is a review rejection).
4. **[DEFAULT] Use symmetric words in pairs**: `Open/Close`, `Begin/End`, `Acquire/Release`, `Push/Pop`, `Add/Remove` — no mixing like `Open/Destroy`. An asymmetric pair means the lifecycle design has a problem.
5. **[DEFAULT] No information-free words**: `data`, `info`, `manager`, `util`, `helper`, `process()`, `handle()`, `doStuff()`. A plague of `Manager` means responsibilities were never thought through — go back to [cohesion criteria](#one-job-per-class), split the responsibilities, then name them. Permitted exception: domain idioms (such as Unity's `GameManager` where the project has already made it a convention).
6. **[DEFAULT] Abbreviation rules**: a repo-wide whitelist of domain abbreviations (`HP`, `CD`, `UI`, `Id`) is fine; abbreviations longer than two letters capitalize only the first letter in camel-family names (`HttpClient`, not `HTTPClient` — Go is the exception, where `HTTPClient` / `ID` are idiomatically all-caps per official Go style). Invented abbreviations (`calcDmgMul`) are rejected; write it out as `CalcDamageMultiplier`.
7. **[DEFAULT] The larger the scope, the longer the name**: a loop variable `i` is fine; symbols exported across files must be self-explanatory; global constants spell out the full context (`BattleMaxUnitCount`, not `MaxCount`).
8. **[DEFAULT] Collection names use a plural or a quantifier**: `players`, `pendingTaskQueue`. Type-in-the-name forms like `playerList` are only for when `playerSet` / `playerMap` coexist and need distinguishing.
9. **[DEFAULT] Names don't record history**: `NewLoginPanelV2Final` is rejected. Versions and old-versus-new belong to git; the current code contains only "the one name that is correct now." Superseded implementations are either deleted or isolated in a `Legacy` namespace/directory.
10. **[DEFAULT] Event triad**: the event is a past-tense fact (`DoorOpened`), its handler is `On` + the event (`OnDoorOpened`), the method that raises it is the imperative action (`OpenDoor`). Pick one triad per repo and keep it. Only if listeners must act before the change, add an event with the same name in the present participle (`DoorOpening`, handler `OnDoorOpening`), never with a `Before` or `After` prefix.

### Enums and repeated type names

| Anti-example | Ruling | Fix |
|------|-----|-----|
| `Player.PlayerScore`, `Player.PlayerTarget` | Redundant: repeats the type name | `Player.Score`, `Player.Target` |
| `enum WeaponTypes`, `enum EWeaponType`, `enum WeaponTypeEnum` | An enum holds one value: singular noun, no prefix or suffix | `enum WeaponType` |
| `[Flags] enum AttackMode` without `None` | A flags enum holds several values: plural, with `None = 0` | `[Flags] enum AttackModes { None = 0, Melee = 1, Ranged = 2 }` |

## Documentation [HARD RULE]

These rules fix coverage and styling; what each comment says is up to you. Which tag to use when: [XML doc tags](xml-docs.md).

- Every type and member gets a `/// <summary>`, whatever its visibility: fields, properties, events, methods, constructors, nested types. Serialized inspector fields use `[EditorTooltip("…")]` instead; not Unity's `[Tooltip]`, whose text ships with the game ([where it comes from, exceptions](serialized-fields.md#tooltips-and-headers)).
- Overrides and interface implementations get no comment (they inherit the base docs), unless they add or change behavior; then document only what differs.
- Every parameter gets `<param>`, every generic parameter `<typeparam>`. Every return value except `void` and the non-generic `Task`, `ValueTask`, `UniTask` and `Awaitable` gets `<returns>`, including when it is `null`.
- Every mention of a type, member or keyword type uses `<see cref="…"/>`: `<see cref="Player"/>`, `<see cref="Player.Id"/>`, `<see cref="StartMatch"/>`, `<see cref="int"/>`. C# keywords use `<see langword="…"/>`: `<see langword="true"/>`, `<see langword="null"/>`. Other code that cannot be linked (locals, numbers, strings, expressions) uses `<c>…</c>`: `<c>count</c>`, `<c>0</c>`. Unity's compile does not check these names by default: a misspelled or renamed `cref` or `<param>` compiles silently ([when it is checked](xml-docs.md)).
- A property that only exposes a field has the summary `<see cref="field"/>.`
- Multiple lines are separated by `<br/>`; side notes and caveats go in `<i>…</i>`; warnings go in `<b>…</b>`. Put `<br/>` at the end of the line it ends.
- Booleans read "True if …, false otherwise."
- Full sentences, third person, ending with a period. Tooltips follow the same rules, without XML tags.
- Inline `//` comments only for the why: a required order, an edge case, the reason for an `#if`. TODOs are `// TODO: …`.
- Comment hygiene: a `//` comment sits on its own line above the code, not at the end of a code line. No commented-out code, no banners of asterisks or other characters, no change journals, no bylines (`// added by …`): git holds history and authorship. Delete a TODO once it is done or no longer planned.
- After any change, re-read the docs of everything you changed and of every comment that references it (crefs, tooltips, inline comments); fix any that are no longer accurate.

## Formatting, declarations and properties [DEFAULT]

**[HARD RULE] A formatter is mandatory repo-wide**: format with the project's formatter and `.editorconfig`; what they should hold: [layout](project-conventions.md#formatter-and-layout).

- Class member order: fields, properties, events, Unity messages (`Awake`, `OnEnable`, `Update`, …), public methods, private methods. Within methods, a high-level method comes before the helpers it calls.
- No `#region`: a class long enough to need folding is split into smaller classes ([cohesion](#one-job-per-class)).
- Keep braces on every `if`, `for`, `while`, also single-line and nested bodies, so later edits can add lines safely.
- One variable declaration per line.
- **[DEFAULT] Initialize at the point of declaration**, and declare variables near their first use. Drop redundant initializers: fields start as `0`, `false` or `null`.
- `var` only when the right-hand side names the type (`var enemies = new List<Enemy>();`); a method call result gets its explicit type. An explicit type in `foreach` must match the element type: a mismatched one may compile and fail at runtime.
- Access modifiers: be consistent about writing or omitting the implicit `private`. Microsoft recommends writing it; Unity's C# style guide accepts omitting it if it does not hurt readability. A later subclass needs `protected`.
- **[DEFAULT] Properties do O(1) side-effect-free reads only**; anything with IO or computation is renamed to a method (`Load…` / `Calc…`).
- A read-only value that returns a backing field is an expression-bodied property (`public int MaxHealth => _maxHealth;`); otherwise use `{ get; set; }` with a private setter where writes must stay inside. A computed `=>` body (`FullName => First + " " + Last`) is a getter that re-runs on every read and here allocates a string each time: if its inputs never change after construction, assign it once to a `{ get; }` property in the constructor; with mutable inputs, cache with explicit invalidation or keep it off per-frame reads.

## Open only if

- a `MonoBehaviour` needs another object or a service: [how it gets it](shared-access.md)
- several classes work together, notify each other, or you choose an interface, base class or pattern: [systems](systems.md)
- you write a ScriptableObject type or code that changes its data: [ScriptableObjects](scriptableobjects.md)
- you write a helper, extension method or shared utility: [reuse](reuse.md)
- you split a class (with an example), untangle references or clean up existing code: [refactoring](refactoring.md)
- you review or rename existing names: [naming mistakes](naming.md)
- the class declares an event: [how its docs look](xml-docs.md#events)
- a doc comment needs more than `<summary>`, `<param>`, `<returns>` and `<see>`: [XML doc tags](xml-docs.md)
- you want to see `<br/>`, `<i>` and `<b>` in a finished comment, or the reason for them: [line breaks, notes and warnings](xml-docs.md#line-breaks-notes-and-warnings)
- the project has `-doc` in a `csc.rsp`, or reports CS1591, CS1572, CS1573 or CS1574: [doc checks](xml-docs.md#projects-that-compile-with-doc-checks)
- you write an `.editorconfig`, set standards for a project, or the project's style and these rules differ: [project conventions](project-conventions.md)
- the file is not C# (JavaScript, `.jslib`, Python, C++, Go, Java, Lua, shell, HLSL): [other languages](other-languages-style.md)
