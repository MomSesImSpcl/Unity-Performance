## Decals and material workflow

Open when: placing decals (bullet holes, footprints, blob shadows, signage), spawning decals from code, setting up Material Variants, or changing material values per object at runtime.

Costs: decal technique and fading in [URP settings](../rendering-engine/urp-settings.md); batching in [DrawCalls and batching](../rendering-engine/drawcalls-batching.md); allocation rules in [Unity API discipline](../csharp-rules/write-unity-api.md). Renderer Features: [URP features](shaders-urp-features.md).

**Decal setup** (shadersvfx p50–53, productivity p54)
1. Active Universal Renderer Data > Add Renderer Feature > **Decal** (Technique: Automatic, DBuffer or Screen Space).
2. Hierarchy > Rendering > **URP Decal Projector**. It projects orthographically along local +Z (white arrow); distance to the surface does not change size.
3. Material with shader Shader Graphs/Decal, or a Decal Shader Graph of your own (Base Map, optional Normal Map).
4. Projector: Width/Height, Projection Depth, Pivot, Tiling/Offset, Opacity, Draw Distance, Start Fade (fraction of Draw Distance), Angle Fade (stops smearing on steep faces). Scale Mode Inherit from Hierarchy adds transform scale.

**Decals from code**
```csharp
void Place(DecalProjector d, RaycastHit hit) {
  // Face into the surface, random spin around the normal.
  var rot = Quaternion.LookRotation(-hit.normal) * Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
  d.transform.SetPositionAndRotation(hit.point + hit.normal * (d.size.z * 0.5f), rot);
  d.fadeFactor = 1f;
}
```
- Keep the surface inside Projection Depth (`size.z`); with the default pivot the box starts at the transform and runs forward.
- Take projectors from a fixed-size pool and reuse the oldest; don't `Instantiate` per shot.
- Per-decal opacity: `fadeFactor`. A `new Material` per projector only when it needs its own values.

**Material Variants** (productivity p59)
- Select a material > Create > Material Variant (or set Parent in its Inspector). The variant stores only overrides; other values follow the parent, edits propagate.
- Lock a property on the parent to forbid overrides. Variants of variants are allowed.
- Use for colour/texture families of one shader (crates, team colours) instead of copy-pasted materials.

**Changing materials at runtime**
- `renderer.material` makes a hidden copy for that renderer on first access: the copy must be `Destroy`ed with its owner, and the object stops sharing edits.
- `renderer.sharedMaterial` edits the asset: every user changes, and in the Editor the change is saved.
- Many objects, same new look: create one `new Material(baseMat)` (or a variant asset) and assign it to all.
- Per-object values: `MaterialPropertyBlock` only in the Built-in RP or for explicit instancing. In URP and HDRP a renderer that uses one falls out of the SRP Batcher and the GPU Resident Drawer: use Material Variants or a few shared materials ([values that change at run time](../coding/unity-api-calls.md#animator-parameters-shader-properties-and-materials)).
- Set values through cached `Shader.PropertyToID` IDs; keyword toggles at runtime need Multi Compile or the variant may be stripped ([Shader Graph basics](shaders-shader-graph.md)).
