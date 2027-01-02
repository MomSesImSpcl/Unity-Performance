# While you write C#

Read the matching page before you write the code, not after. Several can match. Each page names its detail pages and when to open them. Editor tools, one-off setup and code that runs once need only the rows on classes, systems, architecture and project structure; leave the speed pages closed.

| You write | Read first |
| --- | --- |
| any new or changed class, component, struct, interface, event or method: structure, names, XML docs | [new-class](new-class.md) |
| anything the player does, sees, hears or feels: a jump, attack, hit, pickup, door, button, card, reward, camera, effect, sound; also when the request does not mention feedback | [game feel](../game-feel/INDEX.md), besides the row for the code |
| a choice between several ways to build something: singleton, reference or ScriptableObject; event or call; inheritance or components; one scene or several; Addressables; Entities; MVP; a dependency injection container, async or reactive library; save format; networking model. When to decide and when to ask first | [architecture](architecture.md) |
| a new project, folder, assembly definition (`.asmdef`), test assembly, scene, prefab, package or asset loaded at runtime; moved or renamed files | [project-structure](project-structure.md) |
| a system of several classes, or systems that talk to each other: dependencies, events, interfaces, variants of one thing, state machine | [systems](systems.md) |
| a class that needs a system it does not create (audio, saves, input, a manager, the player): references, singletons, service locators, dependency injection | [shared-access](shared-access.md) |
| nearly every `MonoBehaviour`: `Awake` to `OnDestroy`, subscriptions, null checks on Unity objects, callbacks and timeouts that can outlive their object | [lifecycle](lifecycle.md) |
| a script that finds or reads other objects, components or tags, uses `Camera.main`, sets Animator, material or shader values, moves Transforms, loads assets or writes logs | [unity-api-calls](unity-api-calls.md) |
| static fields or events, a singleton, a type-keyed cache, code that runs at start-up | [static-state](static-state.md) |
| a ScriptableObject type, data asset or event channel, or code that changes such an asset | [scriptableobjects](scriptableobjects.md) |
| fields shown in the Inspector or stored in scenes, prefabs and assets: `[SerializeField]`, `[SerializeReference]`, a renamed field | [serialized-fields](serialized-fields.md) |
| anything that runs every frame, later or repeatedly: `Update`, timers, cooldowns, coroutines, waiting for a condition; events and callbacks | [timers-events](timers-events.md) |
| `async`, `Task`, `Awaitable`, UniTask, cancellation, timeouts, your own threads | [async-threads](async-threads.md) |
| projectiles, area damage, burning, slows and buffs, turrets, AI ticks for many enemies | [many-object-gameplay](many-object-gameplay.md) |
| anything created or removed while the game runs: bullets, effects, popups, enemies, pickups; object pools | [spawning](spawning.md) |
| a loop over many things, every frame or over a large array, list or grid; any lookup, sort, check or refresh that repeats every frame | [loops](loops.md) |
| heavy calculations over many elements: grids, simulations, crowds, meshes, images (Burst, jobs, SIMD) | [burst-jobs](burst-jobs.md) |
| a struct, an array or list of structs, a grid, the data of many units, particles or agents | [data-layout](data-layout.md) |
| anything found by key or kept in order: inventories, item tables, registries, caches, queues, priorities, sorting | [lookups](lookups.md) |
| nearest target, range, line of sight, rays, overlaps, hits and triggers, moving a `Rigidbody` or `CharacterController`, colliders (3D and 2D) | [physics](physics.md) |
| NPCs, enemies or units that walk to a place: on a NavMesh | [navmesh](navmesh.md) |
| units that walk on cells: tiles, building grid, tower defense, turn-based movement range, A* | [grid-paths](grid-paths.md) |
| NPC decisions: behavior trees, state machines, blackboards, utility scores, planners (GOAP), AI for many agents | [ai-behavior](ai-behavior.md) |
| save games, autosave, settings, persistent worlds and loading them | [save-data](save-data.md) |
| text made at run time: score, timer and damage labels, building, comparing or parsing strings | [text](text.md) |
| code that runs per frame, per object or per event and must not create garbage: boxing, lambdas, LINQ, `foreach`, temporary lists and buffers | [garbage](garbage.md) |
| anything a player triggers in multiplayer: RPC, command, network message handler, pick up, use, chat | [player-requests](player-requests.md); for moving, shooting, hits and abilities also [movement-hits](movement-hits.md) |
| items or currency that are gained, spent, moved or traded: inventory, shop, crafting, trading, dropping, mail | [items-currency](items-currency.md) |
| rewards, waiting times and chance: daily login, cooldowns over sessions, offline earnings, quests, leaderboard, season, loot, dealing cards | [rewards-time](rewards-time.md) |
| network messages, binary or large text files, config tables, a serializer (`JsonUtility`, System.Text.Json, MemoryPack, protobuf) | [bytes-files](bytes-files.md); if somebody else wrote the data or can change it (other players, shared files, downloads, a web API) also [outside-data](outside-data.md) |
| any user interface: HUD, menu, bars, inventory, shop, chat, popup, name tag (uGUI, UI Toolkit, TextMeshPro) | [ui](ui.md) |
| sounds from code: a sound manager, footsteps, shots, volume sliders, pause of the sound, music in bars | [sounds-from-code](../audio/sounds-from-code.md) |

Only when the task is about it:

| You write | Read first |
| --- | --- |
| code for the Entities package, or the decision for or against ECS / DOTS | [ecs](ecs.md) |
| reflection, `Activator.CreateInstance`, code or generic types created at run time, `[Preserve]`, `link.xml`, native code that calls C#: what IL2CPP, CoreCLR and stripping allow | [build-runtime](build-runtime.md) |
| code with a third-party library, before you add one or choose between several | [libraries](libraries.md) |
| mods, Steam Workshop, custom levels, images or archives from players, uploads | [mods](mods.md); for scripts in mods, a modding API or mods in multiplayer also [mod-scripts](mod-scripts.md) |
| login, accounts, tokens, a web API or cloud function, admin commands, debug menu or developer console | [accounts-api](accounts-api.md) |
| the plan of a multiplayer game, online economy or persistent world: who owns which state, server, host or client | [who-decides](who-decides.md) |
| a change in code you do not know yet or in a large project: where things are, where an addition belongs, when to stop looking | [find-your-way](../project-guide/find-your-way.md) |
| rename, move, delete or replace something that other code, scenes, prefabs, saves or clients use; remove dead or unused code; a migration in steps | [change-safely](../project-guide/change-safely.md) |
| handover to another session, going on after a break, a map of the project | [project guide](../project-guide/INDEX.md) |
| no new code: a review of existing code or a pull request, or a clean-up | [review](review.md) |
| code for networking, animation, cameras and rendering, lighting, shaders, particles, 2D, audio, video or one target platform | the matching category in the [knowledge index](../INDEX.md) |

## Detail pages

The pages above link to these. Open one directly when the code is only about its case.

- options of assembly definitions, splitting a project into assemblies, client and server assemblies, an own package (`package.json`): [assemblies-packages](assemblies-packages.md)
- who may call an RPC, who sees an object, connection approval in Netcode for GameObjects, Netcode for Entities, Mirror, FishNet: [netcode-permissions](netcode-permissions.md)
- movement, shots, hits and abilities over the network, lag compensation, enemies behind walls: [movement-hits](movement-hits.md)
- items or currency in a database, shared between servers or players: transactions, repeated requests, ledger: [transactions](transactions.md)
- purchases with real money, receipts, refunds: [purchases](purchases.md)
- scripts in mods (Lua, WebAssembly), functions for modders, rights of mods, matching mods when joining, saves with mods, a mod kit: [mod-scripts](mod-scripts.md)
- running dedicated servers: containers, secrets, deployment: [server-hosting](server-hosting.md)
- cheat detection, anti-cheat products, checks against memory editors, speed hacks, wall hacks and edited saves; only when asked for: [cheat-detection](cheat-detection.md)
- service locators, services per scene, match or player, start-up order of systems: [service-locator](service-locator.md)
- behavior tree nodes, sequences, parallel, repeat, a tree as data: [behavior-trees](behavior-trees.md)
- AI for some hundred agents or more, a time budget, lockstep, Burst or ECS: [ai-scheduling](ai-scheduling.md)
- the package `com.unity.behavior`: [unity-behavior](unity-behavior.md)
- GOAP, action planner, sequences of actions an NPC finds itself, goals, costs, preconditions and effects: [ai-planning](ai-planning.md)
- flow fields, hordes, RTS group orders, units that push each other at one goal and never stop: [crowds](crowds.md)
- save files on mobile, Web or consoles, the swap of old and new, `PlayerPrefs`: [save-files](save-files.md)
- versions of a save type, its serializer, compression, saves that players edit: [save-formats](save-formats.md)
- large worlds, regions, logs, SQLite, loading a save without a freeze: [save-worlds](save-worlds.md)
- cloud saves and saves on a server: [save-sync](save-sync.md)
- saving placed and spawned GameObjects, references between them, several systems in one save, quick load: [save-objects](save-objects.md)
- several saves in a menu, pictures of the saves, overwrite, delete: [save-slots](save-slots.md)
- the engine's batch jobs: many raycasts, overlap checks, path queries, moved Transforms, generated meshes: [jobs-engine-apis](jobs-engine-apis.md)
- long work spread over frames, `Task.Run`, `Awaitable` background work: [main-thread-slicing](main-thread-slicing.md)
- counters or sums written by several threads: [false-sharing](false-sharing.md)
- byte or text search, UTF-8 checks, `Vector<T>` outside Burst: [managed-simd](managed-simd.md)
- a C# language feature or .NET API of which you are not sure that this Unity version and backend have it; projects with a hot-update framework (HybridCLR, ILRuntime, xLua): [runtime-compatibility](runtime-compatibility.md)
- build scripts, Player Settings, linker files: [build-settings](build-settings.md)
- code that sets `GarbageCollector.GCMode`, collects by hand, or keeps large or pinned managed buffers: [gc-modes](gc-modes.md)
- Burst settings: safety checks, Burst Inspector, `Loop.ExpectVectorized()`, `OptimizeFor`: [burst-build-settings](burst-build-settings.md)
- Burst intrinsics (`Arm.Neon`, `X86`), or code that depends on the SIMD level of a platform (SSE2, AVX2, ARMV8A, ARMV9A, Web): [burst-targets](burst-targets.md)
- `Span<T>`, `ReadOnlySpan<T>`, `Memory<T>`: parse, format or slice text and arrays without copies: [spans](spans.md)
- a hash or checksum of bytes: `Hash128`, xxHash, MD5, SHA-256, cache keys, message IDs: [hashing](hashing.md)
- `unsafe` code: pointers, `fixed`, `Unsafe.As`, `UnsafeUtility`, fixed buffers: [unsafe](unsafe.md)
- calls into native plug-ins: `[DllImport]`, `extern`, P/Invoke, also from Burst: [native-plugins](native-plugins.md)
- `[StructLayout]`, `Pack`, `FieldOffset`, a union, a struct read from a file or packet, `bool` in native data: [struct-layout](struct-layout.md)
- many random lookups per frame, prefetch, linked elements, walks down the columns of a grid: [memory-access](memory-access.md)
- copies, clears or fills of arrays and memory blocks (`Span.CopyTo`, `Array.Copy`, `Buffer.BlockCopy`, `Unsafe.CopyBlock`): [block-copies](block-copies.md)
- an estimate of the memory many objects take, or native memory allocated from C#: [memory-cost](memory-cost.md)
- triangles from points, outlines or polygons with holes (Delaunay triangulation, mesh refinement): [triangulation](triangulation.md)
- a struct or enum used as a dictionary key, a generic method that casts to an interface: [boxing](boxing.md)
- `GC.Collect`, loading phases with large allocations, arrays of hundreds of thousands of elements, a class with a finalizer, thousands of `WeakReference`s, types searched by reflection at run time: [gc-strategy](gc-strategy.md)
- compressing data (GZip, Brotli, LZ4, Zstandard), reading or writing CSV, reading large text files line by line or whole files without blocking the frame, structured log files: [io-libraries](io-libraries.md)
- tweens and easing in code: fades, moves, scale pops, sequences, `PrimeTween`: [tweens](tweens.md)
- springs: recoil, wobble, squash and stretch, a pop that takes a new hit in the middle, frame rate independent: [springs](springs.md)
- camera shake, hit stop, slow motion and pause together, `Time.timeScale`: [shake-hitstop](shake-hitstop.md)
- gamepad rumble, vibration and taps on phones: [haptics](haptics.md)
- hundreds of floating damage numbers: [damage-numbers](damage-numbers.md)
- coins, gems or XP that fly over a uGUI canvas to a counter: [ui-collection](../particle-recipes/ui-collection.md)
- a uGUI list with rows of different height, a horizontal list, a grid of slots, chat, endless or snapping lists, jump to a row: [ugui-variable-lists](ugui-variable-lists.md)
- dependency injection with a container: `VContainer`, `LifetimeScope`, `[Inject]`: [dependency-injection](dependency-injection.md)
- objects that search for neighbours, the nearest target or everything in range among many others, without physics colliders: [spatial-grids](spatial-grids.md)
- loot tables, spawn tables, card draws and other random picks by weight: [random-picks](random-picks.md)
- a priority queue, a heap, an A* open list, a sorted set, a sort of thousands of elements: [sorting-queues](sorting-queues.md)
- any hot code, to go through it layer by layer: algorithm, allocation, data layout, compiler, Burst and SIMD: [optimization-ladder](optimization-ladder.md)
- small helpers, interface or virtual calls, `AggressiveInlining`, `sealed` or `throw` in hot code: [method-calls](method-calls.md)
- bitsets, bit masks, bit counts, small lookup tables: [bit-operations](bit-operations.md)
- `%`, `/`, ring indexes or reciprocals per element: [division](division.md)
- branchless code, min/max/clamp or Burst's `Hint` in a hot loop: [branches](branches.md)
- 2D physics: `Rigidbody2D`, `Collider2D`, tilemap colliders, `PhysicsWorld`: [physics-2d](physics-2d.md)
- Fixed Timestep and other physics settings, `Physics.Simulate`, several physics scenes, a game without physics simulation: [physics-settings](physics-settings.md)
- a test or CI check that code does not allocate or that a struct keeps its size: [allocation-checks](allocation-checks.md)
- loading and unloading scenes, a boot scene, services that live across scene changes (`DontDestroyOnLoad`): [scenes](scenes.md)
- temporary lists, dictionaries, arrays and byte buffers: `ListPool`, `ArrayPool`, `stackalloc`: [collection-pools](collection-pools.md)
- pinned arrays, `GCHandle`, `WeakReference`, `ConditionalWeakTable`: [gchandle](gchandle.md)
- a helper, extension method or shared utility: [reuse](reuse.md)
- changes that split a large class, remove circular references or clean up existing code: [refactoring](refactoring.md)
- undo, an SDK wrapper, buff stacks, MVC, MVP or MVVM for UI, default interface members: [design-patterns](design-patterns.md)
- a source file that is not C# (JavaScript, `.jslib`, Python, C++, Go, Java, shell, HLSL): doc comments, names: [other-languages-style](other-languages-style.md)
- an `.editorconfig` or coding standards for a project, or a security rule and a performance rule clash: [project-conventions](project-conventions.md)
- `float` or `double` written to or read from text (save files, JSON, CSV, server data): [float-text](float-text.md)
- enums shown as text, saved by name or parsed from text: [enum-text](enum-text.md)
- text protocols, large text files, UTF-8 bytes, a filter for many words: [text-parsing](text-parsing.md)
- `lock`, `Interlocked`, `Volatile`, `ConcurrentDictionary`, flags or data shared between threads: [thread-sync](thread-sync.md)
- skipping work for objects off screen (`CullingGroup`), converting many points between spaces, activating many GameObjects at once, your own Player loop systems: [update-loops](update-loops.md)
- pause, slow motion, movement after a hitch, `FixedUpdate` rate, long-running clocks and tick counters: [frame-time](frame-time.md)
- a state machine, commands with undo and redo, resetting an Animator: [state-machines](state-machines.md)
- lambdas and methods passed as callbacks, `Comparison<T>`, `list.Sort`: [delegates](delegates.md)
- function pointers (`delegate*`), `[SkipLocalsInit]`, `ref` returns: [function-pointers](function-pointers.md)
- log calls and debug drawing, a log window in the game, log lines in bug reports, console commands for testers: [logging](logging.md)
- `Regex`: [regex](regex.md)
- uGUI: `Canvas`, `Image`, `Button`, `ScrollRect`, layout groups, `CanvasGroup`, TextMeshPro (`SetText`): [ugui](ugui.md)
- UI Toolkit: `VisualElement`, UXML, `PanelRenderer`, `UIDocument`, `ListView`, `Q<T>()`, `RegisterCallback`, data binding: [ui-toolkit](ui-toolkit.md)
- USS: selectors, classes, themes, transitions, class names: [ui-toolkit-styling](ui-toolkit-styling.md)
- your own UI Toolkit control: `[UxmlElement]`, `BaseField<T>`, `Manipulator`: [ui-toolkit-controls](ui-toolkit-controls.md)
- TextMeshPro fonts: font assets, atlases, Chinese and other large character sets, fallback fonts, outline: [textmeshpro](textmeshpro.md)
- UI Toolkit fonts: font assets, atlases, Chinese and other large character sets, fallback fonts, emoji, inline icons: [ui-toolkit-text](ui-toolkit-text.md)
- translated text, plurals, a language switch (Localization, Smart Strings): [localization](localization.md)
