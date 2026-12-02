## §2 CPU: UPA's four-way attribution split

Official experience: **"logic scripts costing more than rendering is the common ailment of 90% of projects"** — check scripts before suspecting the engine.

| Report signal | Attribution action |
|---------|---------|
| High RenderingTime | Driven by DrawCall count → reduce material variety and batch ([DrawCalls and batching](../rendering-engine/drawcalls-batching.md)) |
| High ScriptTime | Read **both tables: the top-10 costliest functions and per-frame GC Alloc**; **fix the functions that appear in both first** (one fix, two diseases) |
| High PhysicsTime | Physics configuration ([physics](../rendering-engine/physics.md)) |
| High Loading.UpdatePreloading | Correlates with the number of GameObjects and assets being instantiated → spread across frames / go async (§2.1 below) |

### 2.1 Treating single-frame overload (official case criteria)

- The case: one loading function costing 400 ms in a single frame (which players felt as a full second of hitching) — the root cause was "crudely stuffing every loading task into the same frame."
- **The official fix**: load across frames (time slicing; template in [main-thread scheduling techniques](../jobs-burst-dots/main-thread-scheduling.md)); for scrolling UI lists, **"load a few at a time"** — build only the visible area and spread construction across frames (that is, virtualization, [raycasting and scrolling lists](../ui/raycasts-scroll-lists.md)).
- **Process recommendations** (the direction the talk gave): plan the preloading layout early in the project; **automate config-table screening** — use tooling to scan for assets referenced by config tables that exceed volume or size limits, catching the problem at commit time rather than in QA. The modern equivalent: bulk InstantiateAsync + SetIntegrationTimeMS ([startup and scene transitions](../rendering-engine/startup-scene-transitions.md)) is exactly this idea built into the engine.
- Bottleneck criterion: high frameTime + low GPU busy = CPU bound (corroborating the split method in [CPU-bound vs GPU-bound](../measurement/cpu-vs-gpu-bound.md)).
