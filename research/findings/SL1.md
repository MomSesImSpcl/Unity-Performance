# SL1: Service locators and dependency management: sources

- URL: https://github.com/adammyhre/Unity-Service-Locator and the sources listed under each finding
- Retrieved: 2026-12-25; Unity-Service-Locator f8e6fc2 (2024-07-05, no release), VContainer 71932d2 (1.20.0, 2026-12-17), Reflex 78d8477 (14.5.0), Extenject 47ec2e6; Unity 6000.7.1f1 offline documentation
- License: Unity-Service-Locator: none stated (describe only, copy nothing); VContainer, Reflex, Extenject: MIT; articles: copyrighted, described in own words
- Status: done

## Findings

### SL1-F01: The authors agree on one thing: who creates and wires services must be separate from who uses them; they disagree on locator against injection
- Topics: csharp-general
- Claim: Fowler rates both patterns about equal inside one application and prefers injection for components used by several applications; he puts the separation of configuration from use above that choice, and does not see injection as easier to test, only code that can be stubbed at all. Seemann calls the locator an anti-pattern, because a class hides what it needs: a missing registration fails when the code runs instead of when it compiles, and adding a locator call to a class can break callers without any visible change of its signature. Nystrom asks first to pass the object as a parameter and keeps the locator for one-of-a-kind, ambient systems (audio, logging) that would otherwise pass through many layers. Microsoft's guidelines tell users of a container not to call `GetService` themselves and not to reach services through statics.
- Conditions: opinions of experienced authors, not measurements. The failure mode behind Seemann's argument is a fact of the pattern: registration is only checked at run time.
- Applies to: general managed; every backend
- Unity 6.7: available as is
- Evidence: E2 (design literature)
- Sources: https://martinfowler.com/articles/injection.html, https://blog.ploeh.dk/2010/02/03/ServiceLocatorisanAnti-Pattern/, https://gameprogrammingpatterns.com/service-locator.html, https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines (updated 2026-12-08)
- Overlaps: `knowledge/design/coupling.md:15`, `knowledge/design/decoupling-moves.md:5`, `knowledge/design/design-anti-patterns.md:5`

### SL1-F02: Scoped Unity locator (Unity-Service-Locator): every lookup walks components and dictionaries, a missing service creates objects or throws at first use, and nothing can be unregistered
- Topics: csharp-general, unity-compat
- Claim: `ServiceLocator.For(component)` runs `GetComponentInParent`, then a `Dictionary<Scene, ...>`, then walks the root objects of the scene with LINQ `Where` and `GetComponent`, then falls back to a global instance whose getter searches the scene and, if nothing is found, creates a GameObject. `Get<T>()` looks into a `Dictionary<Type, object>` and repeats the walk at each parent. There is no method to unregister a service: a destroyed component stays in the dictionary and is handed out. Registering a type twice logs an error and keeps the first. Statics are reset with `SubsystemRegistration`, so it works with domain reload off.
- Conditions: read at f8e6fc2, not run. Bootstrappers register in `Awake`, so a consumer that asks in its own `Awake` depends on execution order (`BootstrapOnDemand` covers the scene and global locators, not services that register themselves).
- Applies to: general managed; Unity objects
- Unity 6.7: `FindFirstObjectByType` is obsolete (CS0618; the reference names `FindAnyObjectByType` instead); code not compiled here
- Evidence: E1 (source: `ServiceLocator.cs` lines 48-103 and 155-190, `ServiceManager.cs`, `Bootstrapper.cs`)
- Overlaps: `knowledge/unity-api/antipatterns-b23-b24.md:5` (getter that creates a system)

### SL1-F03: Lifetime rules that hold for every container and every hand-written registry
- Topics: csharp-general
- Claim: (1) An object may only hold services that live at least as long as itself; a long-lived object that keeps a shorter-lived one ("captive dependency") uses it after its scope ended. (2) Whoever creates a disposable object disposes it; objects handed to a container ready-made are not disposed by Microsoft's container. (3) Dispose in reverse order of creation. (4) Construction is synchronous: a factory that waits on a task blocks; construct first, then run an async start step. (5) Singletons used by several threads must be thread-safe themselves, the container does not make them so.
- VContainer 1.20.0 follows (3): it pushes disposables on a stack and pops them (`Internal/CompositeDisposable.cs`). It disposes scoped and singleton `IDisposable` instances with their `LifetimeScope`; a scoped MonoBehaviour is not destroyed when only the scope is destroyed (docs: make it a child of the scope or implement `IDisposable`).
- Evidence: E1 (Microsoft guidelines, VContainer docs lifetime overview, source at 71932d2)
- Overlaps: none

### SL1-F04: VContainer checks circular dependencies while building; a child scope finds its parent by type or by an enqueued parent, else it becomes a root of its own
- Topics: unity-compat
- Claim: `ContainerBuilder.Build` calls `TypeAnalyzer.CheckCircularDependency` and throws with the whole path (`ContainerBuilder.cs` line 167, `Internal/TypeAnalyzer.cs` lines 376-485). `LifetimeScope` runs at execution order -5000, builds in `Awake` when `autoRun` is on, and looks for its parent in `GetRuntimeParent` (`Unity/LifetimeScope.cs` lines 10, 145-160, 329-350). For an additive scene the docs show `LifetimeScope.EnqueueParent(parent)` in a `using` block around the load; a parent type set in the Inspector that is not found when the scene is loaded is an error.
- Conditions: hand-written code gets the cycle check from the compiler when it uses constructors: two classes that need each other in their constructors cannot be written without a null or a later setter.
- Evidence: E1 (source and docs)
- Overlaps: `knowledge/zero-gc/library-selection-di.md` (costs, stripping, statics)

### SL1-F05: Start-up order: `SubsystemRegistration` and `AfterAssembliesLoaded` run before the first scene's objects exist, `BeforeSceneLoad` runs when they exist but before any `Awake`; the order of several methods with the same load type is not defined
- Topics: unity-compat
- Claim: per the 6000.7 Scripting Reference. The attribute without a type means `AfterSceneLoad`, that is after the first `Awake` and `OnEnable`. The Editor's Play mode calls them like a player. So services that every scene needs can be created in one `BeforeSceneLoad` method and are ready in the first `Awake`; two such methods must not depend on each other. Methods in packages need `[assembly: AlwaysLinkAssembly]` to survive stripping.
- Evidence: E1 (https://docs.unity3d.com/6000.7/Documentation/ScriptReference/RuntimeInitializeOnLoadMethodAttribute.html, offline reference of 6000.7.1f1)
- Overlaps: `knowledge/csharp-rules/static-init-players.md` (module initializers), `static-reset-no-domain-reload.md`

## Coverage audit

- Covered: container costs, stripping and the one library pick (`knowledge/zero-gc/library-selection-di.md`; Z802, V43-F02, V44-F09, V44-F11, S01-F07 to F09); injection as the default (`design/coupling.md:15`); against singletons (`design/design-anti-patterns.md:5`, `unity-api/antipatterns-b23-b24.md:5`); persistent scene and boot scene (`unity-api/scenes-lifetime.md`); static reset (`csharp-rules/static-reset-no-domain-reload.md`, `write-lifecycle.md`); ScriptableObject held by serialized reference (`design/scriptableobjects.md:12`).
- Missing: service locator (no page names it), what each kind of access costs per call without a container, when several ways fit and which to take, scopes (scene, session, player, world) without a container, unregistering, Burst and ECS as the end of managed access.
- Not a contradiction but open for a reader: `scenes-lifetime.md:5` puts long-lived systems into a persistent scene, `scriptableobjects.md:12` into a ScriptableObject asset; neither says when to take which.

## Decision facts

| Situation | Choice | Why | Findings |
| --- | --- | --- | --- |
| Both objects are in the same scene or prefab | serialized reference | visible in the Inspector, no lookup, no start order | F01 |
| Object made by code (spawner, pool, factory) | creator passes it (constructor, `Init`) | the creator already has it | F01 |
| One system for the whole app, needed in many places, passing it on would go through layers that do not use it | static access point set at one place, read once and kept | only case Nystrom leaves for a locator | F01, SL2 |
| One per scene, player or world | pass it, or a registry per scope | a static holds only one, the second overwrites the first | F02, F03 |
| Many plain C# services with constructor chains | container, if the project agrees | wiring by hand grows with every constructor change | F04, V43-F02 |
| Burst job or ECS system | data copied into the job, singleton component | no managed objects there | existing pages |

## Probes wanted

Cost of one access per form, IL2CPP and CoreCLR: SL2.

## Remaining uncertainties

- From which project size a container repays its set-up is a matter of taste in all sources; no number exists.

## Discovered sources

- VContainer, generate child via scene: https://vcontainer.hadashikick.jp/scoping/generate-child-via-scene (parent of additive scenes)

## Excluded

- Compile-time injection libraries (StrongInject, Jab, Pure.DI): need newer Roslyn or C# features than the plugin's one container pick, which already has a source generator; not examined further.
- Runtime type handles as dictionary keys, delegate-based resolution, struct services: none is faster than a static field or a kept reference, which SL2 measures; a design that resolves so often that they matter should keep the reference.
- Lock contention and memory visibility: services are created on the main thread before use; general rules in `knowledge/span-simd-concurrency/concurrency-*.md`.
