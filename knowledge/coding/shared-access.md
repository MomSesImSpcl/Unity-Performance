# Access to shared systems: references, services, injection

Read this whole page before you write the code. Where it applies: a class needs an object it does not create itself: audio, saves, input, a spawner, a manager, the player, another component. Also when you are about to write a singleton (`Instance`), `Find…`, `GetComponent` in a loop, a service locator or service registry, or to add dependency injection (DI, IoC container).

## Which form to use

Use the project's existing way. Without one, take the first that fits:

- **Both in the same scene or prefab**: a `[SerializeField]` reference. No lookup, no start order, visible in the Inspector.
- **An object made by code** (spawner, pool, factory): the creator passes what it needs, in the constructor or an `Init` method. The creator already has it.
- **Plain C# classes**: constructor parameters, all built in one place ([boot scene](scenes.md)).
- **Prefabs and assets need it, and it is data or an event channel**: a ScriptableObject held by reference ([ScriptableObjects](scriptableobjects.md)). Prefabs cannot reference scene objects. Not for a system that needs `Update`, coroutines or scene objects: that is a component in the persistent scene.
- **One system for the whole app, used in many places, that you would have to pass through classes that do not use it** (audio, saves, logging, analytics): one static access point, set in one place: [example](#example).
- **One per scene, match, player or world**: never static, the second one overwrites the first. Pass it, or keep it on the object that owns the scope: [scopes](service-locator.md#scopes).
- **Many plain C# services with long constructor chains that change often**: a container, VContainer with its source generator, after the project's owner agrees ([costs and traps](dependency-injection.md)). Not for a handful of services: the boot code below is shorter than the set-up.
- **Burst jobs and ECS systems**: no services. Copy the data into the job; in ECS a singleton component.
- **Nothing**, when the class only reports that something happened: an event ([module communication](systems.md#direct-call-event-or-mediator)).

## Example

```csharp
public static partial class Game               // partial: needed by [AutoStaticsCleanup]
{
    [AutoStaticsCleanup] static IAudio audio;  // Unity.Scripting.LifecycleManagement
    [AutoStaticsCleanup] static ISaves saves;  // interfaces here because tests and servers use other versions

    public static IAudio Audio => audio ?? throw NotReady();
    public static ISaves Saves => saves ?? throw NotReady();

    // Every service is a parameter: a new one that nobody passes does not compile.
    public static void Install(IAudio audio, ISaves saves) { Game.audio = audio; Game.saves = saves; }

    static Exception NotReady() => new InvalidOperationException("Game.Install has not run. Start from the boot scene.");
}

// In the boot scene, build index 0. It loads the first content scene additively and stays loaded.
public sealed class Boot : MonoBehaviour
{
    [SerializeField] AudioSystem audioSystem;
    [SerializeField] SaveSystem saveSystem;
    void Awake() => Game.Install(audioSystem, saveSystem);
    void OnDestroy() => Game.Install(null, null);
}
```

## `Init` for components created by code

Unity creates the component, so constructor injection does not work. Logic that needs no Unity callbacks goes into a plain C# class with a constructor.

- **The creator calls `Init(...)` right after `Instantiate` or `AddComponent`.** On an active object `Awake` and `OnEnable` have already run by then, so they must not use what `Init` passes; `Start` may. If they need it, keep the prefab inactive: `Instantiate`, `Init`, then `SetActive(true)`.
- **Pooled objects** get lasting references once, when the pool creates them, and only the values that differ on each `Get`.
- **Check in `Start`** that `Init` was called, and log a clear error if not.
- **Systems in the boot scene**: it calls each `Init` in a fixed order, because the order of `Awake` between objects is arbitrary ([start-up order](service-locator.md#start-up-order)).
- **The project already uses a DI container**: an `[Inject]` method instead ([DI containers](dependency-injection.md)).

## Rules

- **Look up once, keep the reference** in a field, in `Awake`, `Start` or `Init`. A kept reference and a static field cost the same; a dictionary lookup by type costs 6 to 25 times as much, and `GetComponent`, `GetComponentInParent` and `Find…` cost 40 to 950 times as much ([numbers](../../numbers/shared-access.md)). In a loop none of the lookups.
- **The getter never creates anything.** It returns the service or throws with a message that names the fix. A getter that builds the system does so at a random, usually busy moment and hides a wrong start order.
- **Only the boot code calls `Install`.** Classes that a test or another project should use take their dependencies as parameters; a static access hides them. Inside such a class do not reach for `Game` at all.
- **Statics survive Play mode** when domain reload is off: reset them as in the example ([static state](static-state.md)).
- **Nobody keeps something that dies earlier.** An app-wide system that stores a reference to a scene object uses it after the scene is gone: hand such objects in per call, or have them register and unregister (`OnEnable`, `OnDisable`).
- **A destroyed component behind an interface does not look destroyed**: `service == null` is false and `?.` calls it. Clear the access point when the boot scene ends, as in the example, or test `service is UnityEngine.Object o && !o`.
- **An interface only with a second implementation** (test fake, platform version, silent audio on a server). Else the class itself. Speed does not decide it: an interface call adds about a nanosecond on IL2CPP.
- **Fill it before anyone reads it**, on the main thread, from the boot scene; then workers may read it without a lock. The service itself must be safe for threads if workers call it.
- More than four dependencies in one class: split the class, do not hide them in one object that carries everything. (The [owner object](service-locator.md#scopes) of a match or player is for lifetime; pass on what a class needs, not the owner.)

## Open only if

- modules may not reference one common class, services live per scene, player or world, or you review an existing service locator: [service locators and scopes](service-locator.md)
- the start order of systems matters, or a service has to load something first: [start-up order](service-locator.md#start-up-order)
