## Baked occlusion culling setup

GPU occlusion culling (no baking): [GPU Resident Drawer conditions](gpu-resident-drawer-conditions.md). Batching overview: [DrawCalls and batching](drawcalls-batching.md).

- **Deprecated**: baked occlusion culling will be removed. Projects created in Unity 6.7 or later hide the Occlusion Culling window and its settings; upgraded projects keep settings and data, and its C# APIs, `OcclusionArea` and `OcclusionPortal` compile with deprecation warnings. Unity's replacement is GPU occlusion culling (URP/HDRP; needs GPU Resident Drawer, so no Built-In RP or OpenGL ES-only devices). The setup steps below apply to upgraded projects.
- **Without it**, a camera draws everything inside its frustum, including geometry hidden behind walls or other objects. Baked occlusion culling skips the blocked parts and cuts the geometry drawn per frame.
- **Fits when** many objects are often hidden behind others: Unity's example is a cellular corridor or maze game. The data is baked, so it applies to objects that do not move.
- **Occluder Static**: medium to large objects that hide others. An occluder must be opaque, have a Terrain or Mesh Renderer, and not move at runtime.
- **Occludee Static**: any object with a Renderer, including small and transparent ones, that does not move at runtime. It can be hidden by occluders.
- **Bake**: set the static flags (Inspector static drop-down), open Window > Rendering > Occlusion Culling > Bake tab, press Bake. Unity saves the data as an asset linked to the current scene.
- **Check**: the Visualization tab with the camera selected shows culling in the Scene view; objects should pop on and off as the camera moves. The Occlusion Culling pop-up can hide behind the small camera preview in the Scene view: collapse the preview to reach it.
- **With GPU Resident Drawer** (Unity 6), GPU occlusion culling is also an option; its requirements and limits: [GPU Resident Drawer conditions](gpu-resident-drawer-conditions.md).
- **Remove a setup** (stops Unity generating and loading the data, shrinks the project): open every scene baked together (they share one `OcclusionCullingData.asset`) and close the rest, Bake tab > **Clear**, save; then untick Occluder and Occludee Static, remove Occlusion Area and Occlusion Portal components, and turn off camera Occlusion Culling, Reflection Probe Use Occlusion Culling and renderer Dynamic Occlusion. Clearing the data alone is not enough: the next bake rebuilds it. Draw calls can rise unless GPU occlusion culling takes over: compare before and after.

Sources: https://unity.com/resources/introduction-to-urp-advanced-creators-unity-6 (p31-32, p168-170), https://docs.unity.com/en-us/engine/6000.7/manual/cameras/occlusion-culling/occlusion-culling, https://docs.unity.com/en-us/engine/6000.7/manual/cameras/occlusion-culling/remove-setup
