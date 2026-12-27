# Update loops in detail: visibility, many Transform points, activating many GameObjects, Player loop systems

The manager pattern itself and when it pays: [timers and events](timers-events.md#many-objects-that-update-every-frame).

## Visibility for many objects

Visibility for many objects, no library needed: `OnBecameVisible`/`OnBecameInvisible` where every target has a renderer (they count every camera), else one `CullingGroup` per camera over a preallocated `BoundingSphere[]` (referenced, not copied: update spheres in place and share the array across groups; `SetBoundingSphereCount` for the live count), with distance bands from one reference point. React in `onStateChanged`, called after that camera culls and only for spheres whose visibility or band changed, so results are one cull late. It tests the frustum and baked occlusion only: dynamic objects never occlude. Remove entries with `EraseSwapBack` on the group and the array, then lower `SetBoundingSphereCount` before writing new spheres: otherwise the new ones inherit old states and send no event. `Dispose` the group when done.

## Many points or vectors through one Transform

Batch engine calls: for many points or vectors use the 6.6 `Transform` span methods (`TransformPoints`, `InverseTransformPoints`, `TransformDirections`, `InverseTransformDirections`, `TransformVectors`, `InverseTransformVectors`; input and output spans, or one span converted in place). In Windows x64 Mono and IL2CPP Master players (Release not timed) `TransformPoints` was at least 3.9x faster than per-point `TransformPoint` at 10 points, at least 8.6x from 100 points on, and never slower than a loop over a cached `localToWorldMatrix` (1.1-6.5x faster): no size threshold, no allocation ([numbers](../../numbers/update-loops.md#transform-span-methods)).

## Activating many GameObjects

`GameObject.SetGameObjectsActive` (`ReadOnlySpan<EntityId>` or `NativeArray<EntityId>`) is not a speed-up: 2-6% faster than a `SetActive` loop on Mono and not faster on IL2CPP Master at 10 to 10,000 objects, because the per-object native activation dominates ([numbers](../../numbers/update-loops.md#setgameobjectsactive)).

## Player loop systems

- **Player loop customizing**: inserting a custom system is the lowest-risk change. `PlayerLoop.SetPlayerLoop` replaces the whole loop, so the passed loop must contain every system you keep. Start from `GetCurrentPlayerLoop` if the loop was already changed. Removing systems (for example Physics, AI, XR updates in a mobile game) is possible; replacing a system removes its default functionality. Install at startup with `[RuntimeInitializeOnLoadMethod]`; a system is identified by its `PlayerLoopSystem.type` (the sample uses an empty class).

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/scripting/managing-update-order/events-per-frame-optimization, https://docs.unity.com/en-us/engine/6000.7/manual/scripting/managing-update-order/event-functions, https://docs.unity.com/en-us/engine/6000.7/manual/scripting/managing-update-order/player-loop-customizing
