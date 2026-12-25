# Dependency injection with a container: VContainer and its source generator

Read this whole page before you write the code. It applies when a project uses or wants a DI container: registrations, `LifetimeScope`, `[Inject]`, `ITickable`, scopes per scene or object. Constructor injection without a container, and who may depend on whom: [systems](systems.md#dependencies-who-may-reference-whom).

- **The pick**: VContainer 1.20.0 with its source generator: the fastest resolves on Mono and IL2CPP, allocating only the objects it creates. Suggest it in one line with why; add it only after the user says yes.
- **Install the generator**: The 1.20.0 GitHub release ships no `VContainer.SourceGenerator.dll`: build it from the 1.20.0 tag source and label it `RoslynAnalyzer`.
- **Inject once, never resolve per frame**: take dependencies through the constructor (or `Inject` when an object is created) and keep the reference; inject pooled objects once, not per spawn. A scope per spawned object is expensive (VContainer `CreateScope` 3-4 µs and 2.5-3 KB in 6000.6.11f1).
- **Cost** (Mono and IL2CPP): a singleton resolve is about 0.1 µs and 0 B, a chain of 6 transients takes 2-3x as long as plain `new`, injecting a 4-GameObject prefab adds about 4 µs to `Instantiate`, and building 25 registrations takes 35-47 µs per scope ([numbers](../../numbers/libraries.md#dependency-injection)).
- **Stripping**: at Medium or High, reflection-based injection fails silently or throws on IL2CPP, Mono and CoreCLR players; Minimal and Low inject everything. The source generator's injectors survive; without it `[Inject]` members are skipped and constructors need `[Inject]`.
- **Version**: 1.20.0 or later. It resets its statics on entering Play mode and clears the last build's buffers, which kept every registration and instance alive until the next build.
- **Many tickables**: a system with many of them owns one `ITickable` that loops its own array, because the container's tick loop costs 10-18 ns per `ITickable` against 2.3-2.7 ns for a plain interface array (6000.6.11f1). The first `LifetimeScope` adds 10 PlayerLoop systems for the app's lifetime.
