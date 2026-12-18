## DOTS ecosystem notes (2022 LTS edition)

Historical: the status text below is from the e-book written in spring 2024 for Unity 2022 LTS and was not re-checked for Unity 6.6, where Entities, Entities Graphics and Unity Physics ship with the Editor as version 6.6.0. Check each package before relying on it. Adoption test: [ECS / DOTS](ecs-dots.md).

### Mixing with GameObject systems
- Entities are compatible with GameObject data, so systems without native ECS support at that time (animation, navigation, input, terrain) stay usable.
- **Animation (not available for entities then):** the usual route is a full simulation in entities, with animated characters as GameObjects whose transforms and animation states sync from entities. Cost: extra code and some overhead, which suffices for most games. Custom or Asset Store solutions are the alternative.
- **UI (no ECS UI then):** use the GameObject-based UI Toolkit and coordinate it with ECS.
- Hybrid pattern from a shipped MMO: every actor GameObject (player, mob, collectible) has a matching entity; logic runs in ECS. Condition: thousands of entities coexist. Pure GameObjects or pure entities were both possible; mixing was chosen per situation. A case study, not a rule: profile the synchronization cost ([ECS / DOTS](ecs-dots.md)).

### Authoring data vs runtime data
- Baking separates what you edit (authoring GameObjects) from what loads (baked entities), so the two need not match 1:1. Authoring prefabs can carry extra editor-only data and workflow helpers without cluttering the game.
- Runtime components can be changed and optimized freely without touching the Editor data.
- Entity memory is allocated and freed by `EntityManager`; entities leak only if you never destroy them, and such leaks tend to be easy to notice.

### Packages
- **Entities Graphics**: renders entities through URP or HDRP, built on `BatchRendererGroup`; samples cover light probes, lightmaps, material property overrides and LODs.
- **Unity Physics**: rigid bodies and collision checks; the default backend is deterministic (same inputs, same results). Backends are swappable behind one API; Havok Physics is the alternative.
- **Netcode for Entities**: authoritative server plus client-side prediction; the e-book says it also scales better than Netcode for GameObjects and offers better bandwidth optimization. See [netcode choice](../guides/netcode-choice.md).
- **CharacterController package**: ECS first- and third-person controllers working with Unity Physics and Netcode for Entities.

Sources: https://unity.com/resources/introduction-to-dots-ebook (p9, p25-30, p32-35, p38)
