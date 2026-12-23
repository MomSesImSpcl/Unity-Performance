# SRA-12: Underwater fog and projected caustics

Follow [conventions](conventions.md). Water surface shading and camera-underwater treatment are separate. Use a fullscreen/custom pass or supported water system plus a world/projector caustic layer; required inputs include depth, camera matrices and water volume boundaries.

**Controls:** `_Absorption` nonnegative Vector3 inverse meters, `_ScatterColor`, `_WaterLevel` world height, `_Distortion` pixel/UV units, `_CausticScale` world meters/repeat, `_CausticStrength` >=0, linear caustic textures. Artistic start: subtle distortion 1–2 pixels; not a physical constant.

**Graph underwater:** reconstruct world position from scene depth → compute the camera-ray segment inside the water volume → transmission `exp(-Absorption*distance)` → mix scene radiance with chosen scattering color. Use Fullscreen target/owning pass for color/depth. A uniform screen blue tint is a low route; correct partial submersion needs a volume/surface intersection, including sky/background policy. [Depth](../shader-techniques/depth.md).

**Caustic Graph:** world position XZ × scale → two scrolling caustic samples → Multiply or Minimum/contrast according to art → mask by depth below surface, light-facing normal and water footprint → add to the appropriate surface-light contribution. HLSL equivalent samples the same world projection; derivative filtering and stable world origin matter. Emission addition is an artistic projection, not focused photon transport or shadow-aware lighting by itself.

**Variations:** shallow pool sharp projected patterns; deep water stronger attenuation/fog; underwater distortion with bounded normal/noise; stylized broad bands; richer refracted-light simulation/precomputed caustics. For moving waves, a static ground projection is approximate. Sun shadow/occlusion needs an explicit light visibility source, not a depth-below-water mask alone.

Runtime determines camera volume membership with hysteresis/continuous boundary handling; a single camera-height boolean fails when the near plane straddles the water. Keep UI/text outside underwater processing when the product requires legibility. Use the renderer's per-camera/pass lifecycle for resources.

Verify near-surface crossings, objects above/below water, no-depth sky, transparent objects, camera tilt, orthographic/XR views and world movement. Blue objects above water suggest an incorrect segment length/volume mask. Swimming caustics suggest screen/object projection where world anchoring was intended. [Existing fullscreen integration](../authoring/shaders-urp-features.md).

Sources: [17.7 water](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-Production-Ready-Water.html), [world reconstruction technique](../shader-techniques/depth.md).
