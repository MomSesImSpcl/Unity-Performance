## Lighting setup and lightmapping

Open when: lighting a new scene, choosing light modes, ambient light or shadows, or baking lightmaps.

Costs and limits: [Lighting and lightmaps](../lighting/lighting-lightmaps.md), [Cameras, lights and shadows](../lighting/cameras-lights-shadows.md). [Probes and GI](lighting-probes-gi.md). Look: [recipes](../lighting-recipes/INDEX.md).

**New URP scene**
1. Renderer (Forward, Forward+, Deferred): pick per [URP settings](../rendering-engine/urp-settings.md) and the render path rule in Cameras, lights and shadows.
2. Window > Rendering > Lighting > Scene > **New Lighting Settings**: swapping the asset swaps all bake settings.
3. Environment tab: set **Sun Source** (the main light is the brightest Directional light otherwise). Environment Lighting Source: **Skybox** needs Generate Lighting to update the ambient probe (Unity 6 gives new scenes a default Lighting Data Asset; change the sky and you must rebake); **Gradient** and **Color** update at runtime.
4. Light types: Directional (one main light), Spot, Point (6 shadow maps), Area (**[URP]** baked only).
5. Light Mode per light: **Realtime** (nothing baked), **Mixed** (baked plus lights dynamic objects), **Baked** (static only, no runtime cost). Mixed behaviour comes from Lighting Mode in the Lighting window: Baked Indirect, Subtractive or Shadowmask (trade-offs in Lighting and lightmaps).

**Shadows** (**[URP]** URP Asset)
1. Lighting: Main Light **Per Pixel**, Cast Shadows on, Shadow Resolution.
2. Shadows: **Max Distance** = how far the player sees shadows (scene units); Cascade Count 1 for small scenes, 2-3 for large Max Distance, last split at the last caster.
3. Additional Lights **Per Pixel** + Cast Shadows (Per Vertex casts none), Shadow Atlas resolution and the three resolution tiers; each light picks a tier in its Shadows section.
4. Per light: Shadow Type Soft or Hard; Unity 6 adds Soft Shadows Quality Low/Medium/High. Additional Directional lights never cast shadows.

**Lightmapping workflow**
1. Mark static geometry **Contribute GI** (Static dropdown). Thin or small props: leave off, light them with probes.
2. Lightmap UVs: each mesh needs non-overlapping UVs in `Mesh.uv2` (UV1). Tick **Generate Lightmap UVs** in the model's import settings or author them in the DCC tool.
3. Lights to Baked or Mixed; choose Lighting Mode.
4. Baker: **Unity Compute Light Baker** in URP and HDRP; Progressive GPU in the Built-In RP. Unity 6.7 marks Progressive CPU and GPU deprecated: [bake backends](lighting-bake-backends.md).
5. Iterate with low **Lightmap Resolution** (texels per unit) and few Direct/Indirect/Environment Samples; raise both only for the final bake.
6. Noise: use the denoiser; if filtering leaves gaps where objects meet, use **A-Trous** filtering.
7. **Scale In Lightmap** (Mesh Renderer > Lightmapping) lower for distant objects.
8. **Generate Lighting**. Out of VRAM: GPU **Baking Profile** (speed against memory), CPU denoiser, close other GPU apps.
9. Low-resolution maps look smoother with **Bicubic Lightmap Sampling** (Unity 6.1+, Project Settings > Graphics).

**Interactive preview** (Unity 6.1+, replaces Auto Generate): in the Scene view draw-mode menu pick a mode under Baked Global Illumination and enable Preview; tweak lights and settings and see GI update without overwriting the last bake.

Pitfalls: overlapping or missing UV1 gives blotches and bleeding; probes and lightmaps both stale after moving static geometry (rebake); Mixed-light shadows stop at Max Distance unless Shadowmask bakes the distant ones.
