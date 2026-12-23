# Jobs, Burst and DOTS

Job System, batch job APIs, Burst, ECS, main-thread scheduling. Open only the topics that match the task.

- [C# Job System](job-system.md), [transforms](job-transforms.md): IJobParallelFor, NativeArray, disposal, JobHandle dependencies, parallel writes, dispatch cost, `TransformHandle`
- [Scheduling jobs](job-scheduling.md): batch size, `ScheduleBatchedJobs`, when to Complete
- [Native and Unsafe containers](native-containers.md): where safety checks run, the `NativeList` wrapper cost in Burst and managed player code, Temp, TempJob and Domain allocators
- [Engine-supplied batch job APIs](batch-job-apis.md): parallelism without writing a job
- [The Burst compiler](burst.md): what the gain depends on, safety-check menu, float modes, calling Burst from managed code
- [Burst targets](burst-targets.md): x64 and Arm targets, Editor JIT target, Arm intrinsics that fail to compile, intrinsic rules
- [Burst HPC# subset](burst-hpc-subset.md): allowed types, `static readonly` data, strings, reference-type job fields, `throw`
- [Burst math](burst-math.md): `Unity.Mathematics` against `Mathf` in and outside Burst, `Unity.Mathematics.Random`
- [Porting Mathf code](burst-math-porting.md): results that change in `Unity.Mathematics`
- [Burst aliasing](burst-aliasing.md): overlap checks, `[NoAlias]`, non-inlined helpers, the static-caller `noalias` bug
- [Burst build settings](burst-build-settings.md): Inspector with safety checks, Editor fallback to managed, the player safety-check variable, `OptimizeFor`, Native Debug Mode
- [Vectorization diagnostics](vectorization-diagnostics.md): why a loop did not vectorize in Burst and IL2CPP, remarks per compiler
- [ECS / DOTS](ecs-dots.md): adoption test, hybrid GameObject + ECS mode
- [Main-thread scheduling techniques](main-thread-scheduling.md): time slicing and spreading work without jobs
- [ECS systems and data](ecs-systems.md): structural changes and chunks, ISystem + IJobEntity, parallelism per chunk, `in`/`ref`, allocators, BlobAsset/DynamicBuffer
- [ECS baking and subscenes](ecs-baking.md): bakers, `TransformUsageFlags`, archetype budgets, subscene streaming
- [ECS chunk design and access costs](ecs-chunk-design.md): enableable and shared components, `Entity` padding, change filters, `ComponentLookup`, EntityCommandBuffer playback
- [Job rules and scaling limits](job-rules-and-scaling.md): main-thread Complete, collection kinds, scaling limits
- [DOTS ecosystem (2022 LTS)](dots-2022-lts-ecosystem.md): animation and UI gaps, authoring vs runtime, packages
