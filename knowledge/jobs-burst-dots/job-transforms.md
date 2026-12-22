## Transforms in jobs: measured loops and `TransformHandle`

Part of [C# Job System](job-system.md). Figures: 10,000 root Transforms (no renderers, no hierarchy) given a new position each frame, 6000.7.1f1 Windows x64 Release players (IL2CPP Master and Mono), Burst 2.0.0, i7-5930K; 0 B per frame in every variant. Deep hierarchies and rotations were not measured.

- **`IJobParallelForTransform` over a `TransformAccessArray`**: 0.42-0.43 ms on both backends. A plain main-thread loop over a `Transform[]` tied it on IL2CPP (0.42 ms) and took twice as long on Mono (0.84 ms); copying positions to a `NativeArray`, a Burst loop and copying back cost 0.60 ms on IL2CPP and 0.88 ms on Mono.
- **`TransformHandle`** (`GetTransformHandle`): no faster. A Burst loop over handles on the main thread was the slowest variant on IL2CPP (0.89 ms) and tied the managed loops on Mono (0.88 ms), likely because each get and set is still a native call. Use it to keep transforms in native containers for Burst-only code, not for speed.
- **Never touch a `TransformHandle` inside a job**: Release players run it without an error (a data race). A Mono Development player threw `UnityException: Internal_GetPosition can only be called from the main thread`, and after `Run()` its later main-thread `Transform.position` reads threw too.
