## 3. Update architecture

When thousands of MonoBehaviours each have their own Update, the engine→managed per-object call overhead adds up regardless of the function body: about 95-200 ns per behaviour per frame in Mono and IL2CPP release players on Windows x64 (0.1-0.2 ms per 1,000 behaviours), 20-80 times a manager loop's 2-7 ns per object. Several milliseconds take roughly 15,000-30,000 behaviours on that desktop; mobile was not measured. Move objects that scale (units, bullets, buffs) to the **manager pattern**:

```csharp
// One UnitSystem.Update() that for-loops over List<Unit> calling unit.Tick(dt)
// Gains: a single cross-boundary call; can be spread across frames (1/N per frame);
// can be rate-reduced by distance; and can later be ported to a Job
```

Companion measures: stop updating invisible objects (`OnBecameInvisible`, or manage visibility yourself); time-slice low-priority logic; set `Application.targetFrameRate` explicitly (mobile defaults to 30).

Timers with the same interval on many objects: give them [different first delays](many-object-gameplay.md), or they all fire in one frame.

Visibility for many objects, no library needed: `OnBecameVisible`/`OnBecameInvisible` where every target has a renderer (they count every camera), else one `CullingGroup` per camera over a preallocated `BoundingSphere[]` (referenced, not copied: update spheres in place and share the array across groups; `SetBoundingSphereCount` for the live count), with distance bands from one reference point. React in `onStateChanged`, called after that camera culls and only for spheres whose visibility or band changed, so results are one cull late. It tests the frustum and baked occlusion only: dynamic objects never occlude. Remove entries with `EraseSwapBack` on the group and the array, then lower `SetBoundingSphereCount` before writing new spheres: otherwise the new ones inherit old states and send no event. `Dispose` the group when done.

Batch engine calls: for many points or vectors use the 6.6 `Transform` span methods (`TransformPoints`, `InverseTransformPoints`, `TransformDirections`, `InverseTransformDirections`, `TransformVectors`, `InverseTransformVectors`; input and output spans, or one span converted in place). In Windows x64 Mono and IL2CPP Master players (Release not timed) `TransformPoints` was 3.9-5.3x faster than per-point `TransformPoint` at 10 points and 8.6-46x from 100 points (more for a transform 8 levels deep), and 1.1-6.5x faster than a loop over a cached `localToWorldMatrix`: no size threshold, no allocation. `GameObject.SetGameObjectsActive` (`ReadOnlySpan<EntityId>` or `NativeArray<EntityId>`) is not a speed-up: 2-6% faster than a `SetActive` loop on Mono and not faster on IL2CPP Master at 10 to 10,000 objects, because the per-object native activation dominates (280-300 ns per toggle on Mono, about 650 ns on IL2CPP, for empty objects).
