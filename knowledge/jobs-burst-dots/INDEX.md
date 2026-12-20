# Jobs, Burst and DOTS

Job System, batch job APIs, Burst, ECS, main-thread scheduling. Open only the topics that match the task.

- [C# Job System](job-system.md): IJobParallelFor, NativeArray, JobHandle dependencies, when to Complete, dispatch cost, batch size
- [Native and Unsafe containers](native-containers.md): where safety checks run, the `NativeList` wrapper cost in Burst and managed player code, `Allocator.Temp` cost
- [Engine-supplied batch job APIs](batch-job-apis.md): parallelism without writing a job
- [The Burst compiler](burst.md): GC-free native code that vectorizes suitable loops
- [Burst HPC# subset](burst-hpc-subset.md): allowed types, `static readonly` data, strings, reference-type job fields, `throw`
- [Burst build settings](burst-build-settings.md): Inspector with safety checks, Editor fallback to managed, the player safety-check variable, `OptimizeFor`, Native Debug Mode
- [ECS / DOTS](ecs-dots.md): adoption test, hybrid GameObject + ECS mode
- [Main-thread scheduling techniques](main-thread-scheduling.md): time slicing and spreading work without jobs
- [ECS systems and data](ecs-systems.md): structural changes and chunks, ISystem + IJobEntity, parallelism per chunk, `in`/`ref`, allocators, BlobAsset/DynamicBuffer
- [ECS baking and subscenes](ecs-baking.md): bakers, `TransformUsageFlags`, subscene streaming
- [ECS chunk design and access costs](ecs-chunk-design.md): enableable and shared components, change filters, `ComponentLookup`, EntityCommandBuffer playback
- [Job rules and scaling limits](job-rules-and-scaling.md): main-thread Complete, collection kinds, scaling limits
- [DOTS ecosystem (2022 LTS)](dots-2022-lts-ecosystem.md): animation and UI gaps, authoring vs runtime, packages
