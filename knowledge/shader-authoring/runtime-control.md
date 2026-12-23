# Drive shader presentation from C#

Unity 6.7. Define a property contract before writing a controller: shader reference name, type, range/unit, ownership and reset value. Cache Shader.PropertyToID results; a Blackboard display name is not necessarily the property reference.

Choose the material owner deliberately:

- A shared material is appropriate when every renderer should change together. Editing its asset in the Editor can persist; a runtime effect must not accidentally modify all users.
- An owned `new Material(template)` gives an independently animated instance. Assign it once, retain the reference and destroy it with its owner. `renderer.material` can instantiate implicitly; do not repeatedly reacquire/replace materials during animation.
- MaterialPropertyBlock can supply selected per-renderer properties; UI uses its own material/vertex-data paths. Read the existing [material/batching policy](../authoring/shaders-decals-materials.md) when choosing between these mechanisms.

Set Float/Vector/Color/Texture/Buffer with the matching API and check the actual shader/interface when a property is optional. For an original dissolve, `_Cutoff` is a normalized scalar; for wind `_AmplitudeMeters` has a world/local unit; for foil `_ViewOffset` can be a stable card-space value. Share a clear elapsed-time/phase clock with animation and particles, including pause, replay and cancellation.

Local keywords belong to a shader's keyword space; use LocalKeyword/material keyword APIs for that shader. Global values/keywords intentionally affect a wider scope and need distinctive names and lifecycle/reset handling. Ensure runtime-selected variants are included in the Player. A float control is not a compiled keyword, and material keyword state is not the whole render-state setup.

For buffers/textures, establish layout, dimensions, format and binding names before dispatch/render. Rebind replacements, keep them alive through all GPU users/readbacks and release them at the owning lifetime boundary. A destroyed host must not receive a late callback. [Compute creation](compute.md), [existing resource-layout contract](../shaders/gpu-memory-layout.md).

Pointer-driven effects should receive normalized local coordinates from the appropriate renderer/UI event path. Mesh ray-hit UV, sprite-local coordinates, uGUI RectTransform coordinates and UI Toolkit element coordinates differ. Keep shader animation separate from authoritative health/rewards/hitboxes; alpha/deformation need not change hit testing.

Test two instances with different values, pause/resume, disabled/destroyed hosts, scene reload and a Player build. Diagnose ignored changes by checking the live assigned material, property reference/type, keyword variant and material-modifier/animation systems overwriting it.

Sources: [Material](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Material.html), [PropertyToID](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Shader.PropertyToID.html), [MaterialPropertyBlock](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/MaterialPropertyBlock.html).
