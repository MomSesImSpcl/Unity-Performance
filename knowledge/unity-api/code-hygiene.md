# Code hygiene: callbacks, transforms, logging, async

## Callbacks and components

- **Delete empty Unity callbacks** (`Update`, `LateUpdate`, `FixedUpdate`, ...). An empty body still costs a native-to-managed call per object per frame. Test-only callbacks go inside `#if UNITY_EDITOR`. At scale, see [B12](antipatterns-b10-b17.md) and [Update architecture](update-architecture.md).
- **No `AddComponent` at runtime**: Unity checks for duplicate and required components on every call. Instantiate a prefab that already has the components configured.

## Transforms

- **Set parent and pose when instantiating**: `Instantiate(prefab, parent)` or `Instantiate(prefab, position, rotation, parent)`, not `Instantiate` followed by `SetParent` and position writes (each write is another transform change).
- **`transform.SetPositionAndRotation(pos, rot)`** instead of setting `position` and `rotation` separately: one transform update instead of two.
- **Flat hierarchies**: don't nest GameObjects that don't need a parent. Unity updates transforms on worker threads per root hierarchy, so many small roots parallelize and deep shared hierarchies don't; deep hierarchies also cost extra transform computation and GC. Animated hierarchies: [Animator binding](../animation/animator-binding.md).

## Logging and debug drawing

- Strip `Debug.DrawLine` and `Debug.DrawRay` from builds like log calls ([B16](antipatterns-b10-b17.md): `[Conditional]` wrapper).
- **Release builds: set Stack Trace to None** for the log types you keep (Player Settings > Other Settings > Stack Trace, or `Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None)`). Collecting stack traces for errors and warnings logged in the wild (crash reporting) is expensive.

## Regex

`Regex` allocates and parses its pattern. Not on hot paths: replace it with span-based parsing, or at minimum create one `static readonly Regex` (with `RegexOptions.Compiled` where the runtime supports it) instead of the static `Regex.IsMatch(input, pattern)` helpers.

## Async work on MonoBehaviours

Pass `destroyCancellationToken` (Unity 2022.2+; `Awaitable` needs 2023.1+ / Unity 6) to every await that belongs to a MonoBehaviour, so the work stops when the object is destroyed instead of touching a dead object (the risk in [B18](antipatterns-b18-b20.md)):

```csharp
private async Awaitable BlinkAsync()
{
    await Awaitable.WaitForSecondsAsync(0.5f, destroyCancellationToken);
    // Not reached after destruction: the await throws OperationCanceledException.
    _renderer.enabled = false;
}
```

Let the `OperationCanceledException` end the method; don't catch-and-continue.
