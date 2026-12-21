## Probes, APV and Rendering Layers

Open when: placing light probes or APVs, day/night Lighting Scenarios, light leaks, reflection probes, or limiting lights to some objects.

Costs: [Lighting and lightmaps](../lighting/lighting-lightmaps.md), [Cameras, lights and shadows](../lighting/cameras-lights-shadows.md).

**Choose**: Light Probe Group: hand-placed, one probe per object (large objects light wrong), movable at runtime. APV: auto grid, per pixel, no lightmap UVs, scenarios, streaming; fixed grid. Set URP Asset > Lighting > **Light Probe System** to match.

**Light Probe Group**: GameObject > Light > Light Probe Group; Edit Light Probes; place where dynamic objects go and lighting changes sharply. Runtime moves (modular scenes): `LightProbes` API, not the Transform; 6.7 can build them in code: [runtime probes](../lighting/cameras-lights-shadows.md).

**APV setup**
1. GameObject > Light > Adaptive Probe Volume, Mode **Global** (default 1/3/9/27 m).
2. Detail where play happens: Lighting > Adaptive Probe Volumes, raise Max Probe Spacing (e.g. 81 m); Global volume Override Probe Spacing 27-81 m; a Local volume slightly larger than the hot area at 1-9 m.
3. Bake Probe Volumes; check in Rendering Debugger > Probe Volumes.

**Lighting Scenarios** (day/night)
1. URP Asset > Lighting > Light Probe Lighting > enable **Lighting Scenarios** (plus blending to blend).
2. Lighting window > Adaptive Probe Volumes > Lighting Scenarios > **+** per scenario.
3. Probe Positions **Don't Recalculate**, or later bakes invalidate earlier scenarios.
4. Select a scenario, Generate Lighting (dropdown: probes only when there are no lightmaps).
5. Runtime: `ProbeReferenceVolume.instance.lightingScenario = "Night";` or `BlendLightingScenario("Night", t)`. Only probe indirect light changes; script lights and direct lighting yourself. Preview: Rendering Debugger blend factor.

**Leaks and invalid probes**
- Invalid = probe inside geometry hitting backfaces (dark bands). Fix with Probe Invalidity Settings: **Virtual Offset** moves capture points out, **Dilation** copies from valid neighbours; bake-only. Debugger: Shading Mode Validity, **Debug Probe Sampling**.
- Leaks (light through walls): thicker walls (near local probe spacing); Volume with **Adaptive Probe Volumes Options** override (Normal Bias off surfaces, View Bias toward camera; Sampling Noise softens seams); **Probe Adjustment Volume** (Invalidate Probes forces dilation; Intensity Scale).
- Best fix: **Rendering Layers** for APV (up to 4 masks, Lighting > Adaptive Probe Volumes). Split interior/exterior meshes, mask the large ones (walls); the bake tags probes by the layer they hit most.

**Sky occlusion**: any baker but Progressive CPU; enable in the APV panel, rebake. Sky light then dims where occluded and follows the ambient probe at runtime, but URP updates it live only in Color or Gradient mode: animate that color with your sky.

**Reflection probes**: Light > Reflection Probe, position, Bake. Enable **Probe Blending** in the URP Asset (always on with Forward+). Interiors: enable **Box Projection** and match Box Size to the room.

**Rendering Layers** (lights, decals, shadows)
1. URP Asset > Lighting, Advanced Properties > **Use Rendering Layers**; name layers in Project Settings > Tags and Layers > Rendering Layers.
2. Light > Rendering Layers picks what it lights; **Custom Shadow Layers** lets objects cast this light's shadow even if unlit by it.
3. Renderer Rendering Layer Mask in Inspector or `renderer.renderingLayerMask = 1u << layer;`. Decal Projectors have the same mask.
