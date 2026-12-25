# Reduce the cost of realtime shadows: fewer and cheaper shadow casters

Unity 6.7 / URP 17.7. Open when shadows are too expensive, for a high **Shadow Casters Count**, or a shadow pass with many draws or triangles. If the receivers cost more, see [filtering](shadow-filtering-pcf.md).

**Settings first, in this order:**

1. **GPU Resident Drawer**: URP Asset > Rendering > GPU Resident Drawer: Instanced Drawing (`gpuResidentDrawerMode`). Needs Forward+ or Deferred+; for many objects that share meshes: [conditions](../rendering-engine/gpu-resident-drawer-conditions.md).
2. **Cascade 1–4 Small-Mesh Screen-Percentage** (URP Asset > Shadows, `shadowSmallMeshScreenPercentages`, 0–50 %, default 0): drops small casters per cascade. Only with the Resident Drawer; ignored for renderers in a LODGroup. Start at 1, 1.5, 2, 3.
3. **Without the Resident Drawer**: put small props on their own layer and give that layer a shorter shadow distance:

```csharp
var distances = new float[32];      // one per layer, 0 = unchanged
distances[smallPropsLayer] = 40;    // metres
sun.layerShadowCullDistances = distances;
```

4. **Cast Shadows Off** for what throws no visible shadow: pebbles, tufts, the ground, a ceiling.

| Forest, 13,700 casters | Frame | GPU | Shadow draws |
| --- | --- | --- | --- |
| before | 5.4 ms | 3.1 ms | 14,800 |
| 1 | 3.7 ms | 3.5 ms | 220 |
| 1 and 2 | 3.3 ms | 3.1 ms | 210 |
| 3 alone | not clear | not clear | 7,200 |

The still pictures did not change ([conditions](../../research/lighting-shadow-performance/measurements.md)). Two solutions that added their own mesh LODs and LOD Cross Fade raised the GPU time to 3.8 and 4.2 ms: measure before adding them.

**Then the content:**

- **Shadows Only proxy**: a simpler mesh casts, the visible mesh stops casting. Keep the outline, the contact with the ground and the motion. A proxy per object adds a draw: it helps with triangles, not on a CPU-bound scene.
- **Merged casters**: merge static casters per cell of 8–16 m, never the whole level (it can no longer be culled). In a market this cut all draws from 1,287 to 546 and 260, but the frame time only from 3.8 to 3.6 and 3.1 ms: check that draws are the bottleneck.
- **Foliage** needs the same cutout and vertex motion in its ShadowCaster pass. Replace far leaves with a canopy proxy.
- **Skinned meshes** are skinned for the shadow too; check bounds and far characters.
- **Off-screen objects** may cast into the picture: never cull casters by the main camera's view.
- **Point lights** draw casters for up to six faces, a spot for one; frame time does not grow exactly sixfold.

Check contact at the lowest LOD, a low sun and moving characters. [Atlas](shadow-atlas.md), [bias](shadow-bias-precision.md).

Sources: UniversalRenderPipelineAsset.cs, InstanceCuller.cs, Scripting Reference `Light.layerShadowCullDistances`; [measurements](../../research/lighting-shadow-performance/measurements.md)
