# NavMesh: surfaces, agents, areas, crowds (`NavMeshAgent`, `NavMeshSurface`, AI Navigation package)

Read this whole page before you write the code or set up the scene. It applies to NPCs, enemies and units that walk to a target. Step by step (areas, links, obstacles, destinations, baking at runtime, animation): [NPC navigation](../authoring/npc-navigation.md). Many path queries without agents: [`NavWorld` in jobs](jobs-engine-apis.md#path-queries-navworld-in-jobs).

- **One `NavMeshSurface` per agent type.** Each agent type (radius, height, step height, max slope, drop height, jump distance) needs its own baked data: a large agent can't use the paths baked for a small one. Set each `NavMeshAgent` to the agent type of the surface it walks on.
- **Rebake after changing agent type settings.** Baked data doesn't update itself; a surface baked with old settings sends agents through gaps they no longer fit.
- **Limit Object Collection** to the objects and layers that form walkable ground. By default the surface collects every mesh in the scene, which bakes props and decoration into the NavMesh.
- **Exclude single objects** with a `NavMeshModifier` set to remove the object, or a `NavMeshObstacle` for objects that move. Use `NavMeshModifier` (override area) or `NavMeshModifierVolume` for area types with a different cost, instead of extra surfaces.
- **Avoidance quality is most of an agent's cost in a crowd.** With 1,000 and 5,000 `NavMeshAgent`s on open ground, Obstacle Avoidance Low and High took at least 3x the time per frame of None ([numbers](../../numbers/physics.md#navmesh-agents)). Lower it for distant agents and crowds.
- **Thousands of agents on open ground**: [Nebukam ORCA](https://github.com/Nebukam/com.nebukam.orca) 2.0.1 (MIT, Burst jobs) avoided and moved 1,000 and 5,000 agents in less than a third of the time `NavMeshAgent`s took without avoidance, Transform writes included. It does no pathfinding and does not see the NavMesh: goals come from your own paths ([NavWorld](jobs-engine-apis.md#path-queries-navworld-in-jobs)), and obstacles are its own polygons. The look of the avoidance was not compared.
- **Many agents with the same goal and a small stopping distance never all arrive**: they push each other around it for ever. [When to stop](crowds.md#stopping-at-a-common-goal). Own movement that stays on the NavMesh: [`MoveLocation`](jobs-engine-apis.md#path-queries-navworld-in-jobs).

## Open only if

- the game is built on cells (tiles, building grid, turn-based movement, tower defense), or the ground changes all the time: [grid paths, A*](grid-paths.md)
- hundreds of units walk to one goal, hordes, group orders: [crowds and flow fields](crowds.md)
