## Post-processing, LUT grading, SSAO, flares

Open when: adding or scripting post-processing Volumes, color grading with a LUT, setting up SSAO, lens flares or motion blur.

Costs and cheap settings: [Post-processing](../rendering-engine/post-processing.md), [GPU load](../rendering-engine/gpu-load.md). Overlay cameras and captures: [Camera stacking and captures](cameras-stacking-capture.md).

**Volumes** (**[URP]**)
1. Camera > Rendering > **Post Processing** on (off by default); keep post-processing enabled on the Universal Renderer Data.
2. Project-wide base: Default Volume (Project Settings > Graphics) and the URP Asset's Volume profile (Unity 6); scene Volumes override both.
3. Create > Volume > **Global Volume** (always applies) or Box/Sphere/Convex Mesh Volume (**Local**: applies while the camera's Volume Trigger is inside the collider). **New** profile, **Add Override** > Post-processing > effect, tick each property you change.
4. Local Volume: **Blend Distance** fades in from that far outside the collider; **Weight** 0-1 caps strength; **Priority** decides ties, higher wins: Global 0, Local 1+.
5. The camera only sees Volumes on layers in its **Volume Mask** (Camera > Environment).

**From code** (`UnityEngine.Rendering`, `UnityEngine.Rendering.Universal`)
```csharp
if (volume.profile.TryGet(out Vignette vignette))
    vignette.color.Override(Color.red); // sets value and overrideState
```
- Cache the override once; set `.value` only on a property already overridden, else it is ignored.
- `volume.profile` clones the asset per Volume (destroy the clone when done); `sharedProfile` edits the asset itself, and in the Editor that change persists.
- For flashes and fades (damage, underwater), animate `volume.weight` of a dedicated Volume instead of changing many parameters.

**LUT color grading**
1. URP Asset > Post-processing: Grading Mode, **LUT Size** 32 (1024x32 strip) or 16 (256x16). Use one size project-wide: Volumes blend LUTs only if sizes match.
2. Screenshot the scene, grade it in Photoshop, Krita or similar using only global color adjustment layers (curves, levels, gradient map, hue/saturation); blur or local edits cannot live in a LUT.
3. Copy those adjustment layers onto the neutral LUT image of the same size (Photoshop: Duplicate Layer, destination the LUT document); save as PNG.
4. Import: **sRGB (Color Texture) off**, Compression None, no mipmaps.
5. Volume > Add Override > **Color Lookup**: Lookup Texture, **Contribution** (0-1). A neutral LUT must show no change: use it to verify the setup.

**SSAO** is a renderer feature, not a Volume effect: Universal Renderer Data > Add Renderer Feature > Screen Space Ambient Occlusion. Tune Intensity, Radius (small), Falloff Distance, Direct Lighting Strength (only with After Opaque off). Source Depth Normals looks best; Depth avoids the DepthNormals pass in custom shaders. Other quality options: performance page.

**Lens flares**
- Per light: Create > Rendering > **Lens Flare (SRP)** data asset (elements: Circle, Polygon or Image; Tint, Intensity), then Add Component > Rendering > Lens Flare (SRP) on the light and assign it. Package Manager samples ship presets. Elements can use the light's color, so one asset serves many lights.
- Any bright pixel (highlights, emissives): Volume override **Screen Space Lens Flare** (Unity 6); Intensity must be above 0. Combine both for control.

**Motion Blur**: Volume override. Mode **Camera Only** (camera motion, cheaper) or Camera and Objects (motion vectors); Quality, Intensity 0-1, Clamp 0-0.2 limits blur at high speed.
