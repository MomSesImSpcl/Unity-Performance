# ECS ecosystem: Entities or Arch, animation and UI for entities, Entities Graphics, Unity Physics, Netcode for Entities

For choosing libraries and packages around entities. Whether ECS fits at all: [Entities](ecs.md#when-entities-is-the-better-choice-and-when-not).

## Entities or Arch

**The pick: Unity Entities with a plain Burst `IJobEntity`.** One step of `Pos += Vel * dt` on two `float3` components, scheduled in parallel and completed ([numbers](../../numbers/ecs.md#entities-arch-and-a-hand-written-job)): Entities led Arch at 10,000 entities on IL2CPP and CoreCLR and at 100,000 on IL2CPP; at 100,000 on CoreCLR and at 1,000,000 they were within noise.

- **Structural changes** (per entity, at 10,000): Entities is fastest for batches (create, add a tag by query); one-by-one add, remove and destroy are 1.4-2x faster in Arch on IL2CPP and 5.8-7.6x on CoreCLR. In Entities change whole queries or toggle [enableable components](ecs-chunks.md#state-that-turns-on-and-off-enableable-component-tag-or-value-field).
- **[Arch](https://github.com/genaray/Arch) (Apache-2.0) instead** only where Burst or source generators are not an option (it needs neither), or where one-by-one structural changes dominate and cannot be batched. Its component storage is managed arrays on the GC heap.
- **Arch.Unity's Burst chunk jobs do not close the gap**: 0.2.0 fails the Burst build on 6.7 (BC1045) without a patch, and scheduling costs 1.2-3.8 µs per chunk on IL2CPP, 0.5-1.0 µs on CoreCLR.

Not measured: heavier work per entity, more components, Arm, consoles.

## Animation, UI and other GameObject systems

This section and the next two come from Unity's DOTS e-book, written in spring 2024 for Unity 2022 LTS, and were not re-checked for Unity 6.6, where Entities, Entities Graphics and Unity Physics ship with the Editor as version 6.6.0. Check each package before relying on it.

- Entities are compatible with GameObject data, so systems without native ECS support at that time (animation, navigation, input, terrain) stay usable.
- **Animation (not available for entities then):** the usual route is a full simulation in entities, with animated characters as GameObjects whose transforms and animation states sync from entities. Cost: extra code and some overhead, which suffices for most games. Custom or Asset Store solutions are the alternative.
- **UI (no ECS UI then):** use the GameObject-based UI Toolkit and coordinate it with ECS.
- **Hybrid pattern from a shipped MMO**: every actor GameObject (player, mob, collectible) has a matching entity; logic runs in ECS. Condition: thousands of entities coexist. Pure GameObjects or pure entities were both possible; mixing was chosen per situation. A case study, not a rule: the cost of syncing GameObjects with entities grows with their count.

## Authoring data and runtime data

- Baking separates what you edit (authoring GameObjects) from what loads (baked entities), so the two need not match 1:1. Authoring prefabs can carry extra editor-only data and workflow helpers without cluttering the game.
- Runtime components can be changed and optimized freely without touching the Editor data.
- Entity memory is allocated and freed by `EntityManager`; entities leak only if you never destroy them, and such leaks tend to be easy to notice.

## Packages

- **Entities Graphics**: renders entities through URP or HDRP, built on `BatchRendererGroup`; samples cover light probes, lightmaps, material property overrides and LODs.
- **Unity Physics**: rigid bodies and collision checks; the default backend is deterministic (same inputs, same results). Backends are swappable behind one API; Havok Physics is the alternative.
- **Netcode for Entities**: authoritative server plus client-side prediction; the e-book says it also scales better than Netcode for GameObjects and offers better bandwidth optimization. See [netcode choice](../guides/netcode-choice.md).
- **CharacterController package**: ECS first- and third-person controllers working with Unity Physics and Netcode for Entities.
