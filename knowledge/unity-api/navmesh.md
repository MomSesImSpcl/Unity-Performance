# NavMesh setup (AI Navigation package)

- **One `NavMeshSurface` per agent type.** Each agent type (radius, height, step height, max slope, drop height, jump distance) needs its own baked data: a large agent can't use the paths baked for a small one. Set each `NavMeshAgent` to the agent type of the surface it walks on.
- **Rebake after changing agent type settings.** Baked data doesn't update itself; a surface baked with old settings sends agents through gaps they no longer fit.
- **Limit Object Collection** to the objects and layers that form walkable ground. By default the surface collects every mesh in the scene, which bakes props and decoration into the NavMesh.
- **Exclude single objects** with a `NavMeshModifier` set to remove the object, or a `NavMeshObstacle` for objects that move. Use `NavMeshModifier` (override area) or `NavMeshModifierVolume` for area types with a different cost, instead of extra surfaces.
