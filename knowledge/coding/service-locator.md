# Service locators, scopes, start-up order

Detail page of [access to shared systems](shared-access.md). A locator finds a service by type at run time. Its price: a class no longer shows what it needs, and a missing registration fails when the line runs, not when it compiles. Use it only where the static access point of that page is not possible.

## Modules without a common class

When feature assemblies may not reference one class that knows all services, each service type gets its own static slot. No dictionary, no cast, as fast as a field:

```csharp
public static class Service<T> where T : class
{
    static T current;
    public static T Get() => current ?? throw new InvalidOperationException(typeof(T).Name + " is not registered.");
    public static void Set(T service)
    {
        if (current != null) throw new InvalidOperationException(typeof(T).Name + " is registered twice.");
        current = service;
        Services.AtReset(() => current = null);
    }
    public static void Clear(T service) { if (ReferenceEquals(current, service)) current = null; }  // in the service's OnDestroy or Dispose
}

public static class Services
{
    static Action reset;
    public static void AtReset(Action clear) => reset += clear;

    // Entering Play mode with domain reload off; also call it when the session ends.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset() { reset?.Invoke(); reset = null; }
}
```

Only the boot code calls `Set`. `Dictionary<Type, object>` only when the types are known at run time (mods, plug-ins).

## Scopes

- **Owner object instead of a locator**: a `MatchContext` or `PlayerContext` (plain class or component) with typed fields, made and disposed by the code that starts the match or spawns the player, passed on by it. Split screen, additive scenes and server worlds then need nothing special.
- **Not a walk up the hierarchy**: `GetComponentInParent` plus a dictionary per access costs one to two `GetComponent` calls ([numbers](../../numbers/shared-access.md)). If a prefab must find its scope that way, do it once when it is spawned.
- A scope may use what lives longer (match → app), never the other way round.
- **End**: whoever created a service disposes it, in reverse order of creation; subscriptions, native containers and running tasks end before the reference is cleared.

## Start-up order

- `RuntimeInitializeLoadType.SubsystemRegistration` and `AfterAssembliesLoaded`: no scene objects yet, for resetting statics. `BeforeSceneLoad`: the objects of the first scene exist, no `Awake` has run: create plain C# services that every scene needs here. Without a type the attribute means `AfterSceneLoad`, after the first `Awake` and `OnEnable`.
- The order of several methods with the same type is not defined: one method that creates everything in order, not one per service.
- **Construct first, load afterwards**: constructors do no I/O and never wait for a task. A service that has to load gets an `async` start method; the boot code awaits these in order behind the loading screen and only then loads the first content scene.
- Two services that need each other: with constructors the compiler finds the cycle. Break it with a third class or an event, not with a setter.

## In an existing locator, check

- a getter that searches the scene or creates objects when the service is missing
- no way to unregister: destroyed components are handed out
- a second registration that is ignored or overwrites the first without an error
- registration in `Awake` while others ask in their own `Awake`
- access from methods that run per frame, and access inside classes that are tested

## VContainer scopes

One `LifetimeScope` per app, scene or match, not per spawned object ([costs](../zero-gc/library-selection-di.md)). For an additive scene set the parent around the load, `using (LifetimeScope.EnqueueParent(parent))`; a scope without a parent becomes a root of its own, without the app's services (one whose parent type is set in the Inspector is an error instead). A scoped `MonoBehaviour` survives its scope unless it is a child of it or implements `IDisposable`. Only the boot code calls `Resolve`.
