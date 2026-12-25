# Jobs, Burst and DOTS

ECS, Burst targets and build settings. Open only the topics that match the task.

- Writing jobs, Burst and SIMD code: [heavy calculations](../coding/burst-jobs.md)
- [Burst targets](burst-targets.md): x64, Arm and Editor JIT targets, intrinsic rules, Arm intrinsics that fail to compile
- [Burst build settings](burst-build-settings.md): Inspector, managed fallback, player safety checks, `OptimizeFor`, Native Debug Mode
- [ECS / DOTS](ecs-dots.md): adoption test, hybrid mode
- [ECS systems and data](ecs-systems.md): structural changes and chunks, ISystem + IJobEntity, parallelism per chunk, `in`/`ref`, allocators, BlobAsset/DynamicBuffer
- [ECS baking and subscenes](ecs-baking.md): bakers, `TransformUsageFlags`, archetype budgets, streaming
- [ECS chunk design, access costs](ecs-chunk-design.md): enableable and shared components, `Entity` padding, change filters, `ComponentLookup`, chunk culling
- [ECS bulk changes](ecs-bulk-changes.md): mass spawn and destroy, EntityCommandBuffer
- [ECS events](ecs-events.md): events between systems
- [ECS library choice](ecs-library-choice.md): Entities or Arch
- [DOTS ecosystem (2022 LTS)](dots-2022-lts-ecosystem.md): animation and UI gaps, authoring vs runtime, packages
