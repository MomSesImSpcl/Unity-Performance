# NPC navigation with the AI Navigation package

Open when: setting up NavMesh, agents, areas, links or obstacles, runtime baking, or animating NavMesh NPCs. Rules, crowd cost: [NavMesh setup](../coding/navmesh.md); path queries in jobs: [NavWorld](../coding/jobs-engine-apis.md#path-queries-navworld-in-jobs).

## Set up

1. **Agent types and areas**: Window > AI > Navigation. Agent type = radius, height, step height, max slope, drop height, jump distance. Areas = cost per area type (lower cost preferred) and preview colour.
2. **Surface**: GameObject > AI > NavMesh Surface, one per agent type. Set Agent Type, Default Area, Use Geometry (Render Meshes or Physics Colliders), Collect Objects + Include Layers, Generate Links (from drop height and jump distance), then Bake.
3. **Agent**: add `NavMeshAgent` to the NPC with the matching agent type; tune Speed, Angular Speed, Acceleration, Stopping Distance, Auto Braking, Obstacle Avoidance quality and Priority. Area Mask limits where it may walk.
4. **Test**: `ClickToMove` from the package Samples.

## Areas, modifiers, links, obstacles

- Area cost: `NavMeshModifier` (Override Area) on an object, or `NavMeshModifierVolume` for a box region (mud, water). Per agent at runtime: `agent.SetAreaCost(area, cost)`; area index from `NavMesh.GetAreaFromName("Water")`.
- **NavMeshLink**: connects two points the bake didn't join (ladders, gaps, doors); set width, Bidirectional, area type / cost. Custom traversal: `agent.autoTraverseOffMeshLink = false`, detect `agent.isOnOffMeshLink`, play the jump or climb, then `agent.CompleteOffMeshLink()`.
- **NavMeshObstacle**: for moving or toggled objects. Without Carve, agents only steer around it locally and paths still go through it; with Carve it cuts a hole. Turn on Carve Only Stationary so a moving obstacle carves only when it stops; carving many moving obstacles costs CPU.

## Driving the agent

- `agent.SetDestination(target)` returns false if no path can start. Snap clicked or random points first: `NavMesh.SamplePosition(point, out NavMeshHit hit, maxDistance, NavMesh.AllAreas)`.
- Arrival: `!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance`. `agent.pathStatus == NavMeshPathStatus.PathPartial` means that no complete way was found: the target is unreachable, or the search ended at its node limit, which happens between very many small obstacles ([measured](../coding/grid-paths.md)).
- Re-path when the target moved past a threshold or on a timer, not every frame.

## Baking at runtime

- Procedural or edited levels: build geometry, then `surface.BuildNavMesh()` (synchronous, blocks the frame). For partial changes use `surface.UpdateNavMesh(surface.navMeshData)`, which returns an `AsyncOperation`. Agents placed before the bake must be warped onto it: `agent.Warp(position)`.
- Bake only the layers that are ground, and keep bounds small (Collect Objects: Volume) for faster runtime bakes.

## Animation from agent velocity

- **In-place clips** (agent moves the transform): each frame, `Vector3 local = transform.InverseTransformDirection(agent.velocity);` then `animator.SetFloat(_speedXHash, local.x, 0.1f, Time.deltaTime)` and the same for Z into a 2D blend tree. Damp time hides jitter; hash parameter names once ([B9](../coding/unity-api-calls.md#animator-parameters-shader-properties-and-materials)).
- **Root motion**: `agent.updatePosition = false`; feed the blend tree from `agent.nextPosition - transform.position`; in `OnAnimatorMove` set `transform.position = animator.rootPosition` (y from `agent.nextPosition`) and then `agent.nextPosition = transform.position`, so agent and body don't drift apart.
- Foot sliding means clip speed and agent Speed disagree: match the blend tree thresholds to real clip speeds, or scale `animator.speed`.
