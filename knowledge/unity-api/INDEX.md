# Unity API and lifecycle anti-patterns

Baseline anti-patterns B1–B24, update architecture. Open only the topics that match the task.

- [Anti-patterns B1–B9](antipatterns-b1-b9.md): lookups in Update, LINQ, strings, closures, boxing, Instantiate, Raycast arrays, renderer.material, string parameters
- [Anti-patterns B10–B17](antipatterns-b10-b17.md): tags, Distance, many Updates, WaitForSeconds, SetActive UI, sync loading, log arguments, reflection
- [Anti-patterns B18–B20](antipatterns-b18-b20.md): async void timing, Animator.Rebind, polling waits without timeout
- [Anti-patterns B21–B22](antipatterns-b21-b22.md): timeout closures without generation guard, sync system calls on critical frames
- [Anti-patterns B23–B24](antipatterns-b23-b24.md): singleton getters with side effects, storing whole messages
- [Update architecture](update-architecture.md): one manager loop instead of thousands of Updates; invisible objects, `CullingGroup`, time slicing; `Transform` span methods, `SetGameObjectsActive` cost
- [Projectiles, area damage, status effects, timers](many-object-gameplay.md): C# for many towers or enemies, damage over time, cooldowns, first delay so timers do not fire in one frame
- [Scenes and object lifetime](scenes-lifetime.md): persistent scene + additive loading instead of DontDestroyOnLoad, boot scene, owner destroys, missing `OnTriggerExit`, clean shutdown, light startup callbacks
- [Serialization and Inspector data](serialization.md): FormerlySerializedAs, SerializeReference, interfaces, OnValidate, one field one purpose
- [Serialized dictionaries and TypeTrees](serialization-loading.md): `Dictionary` fields and load cost, `HashSet`, comparer on load, TypeTree memory and slow reads
- [Code hygiene](code-hygiene.md): empty callbacks, AddComponent, Instantiate with parent/pose, SetPositionAndRotation, flat hierarchies
- [Code hygiene: logging, Regex, async](code-hygiene-logging-async.md): debug drawing, stack trace settings and cost, caller info, static Regex, match timeout, destroyCancellationToken and its cancellation cost
- [NavMesh setup](navmesh.md): one surface per agent type, rebake, object collection, crowd avoidance cost
- [Event function cost](event-function-cost.md): update manager conditions, OnGUI, LateUpdate, Player loop
- [Time delta handling](time-delta-handling.md): maximumDeltaTime, smoothDeltaTime, unscaled time, hitches
