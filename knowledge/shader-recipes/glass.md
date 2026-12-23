# SRA-07: Clear, frosted, stained and cracked glass

Follow [conventions](conventions.md). Transparent Lit/custom target; specify blend, culling, sorting and ZWrite policy. Mesh normals, thickness/absorption mask, optional crack/frost normal and a valid background/reflection source are required. No universal cross-pipeline GrabPass.

**Controls:** `_Tint` Color, `_Absorption` Vector3 >=0 inverse meters, `_Thickness` >=0 m or a labeled artist mask, `_Distortion` Float in UV/pixels, `_Roughness` [0,1]. An IOR 1.5 is a plausible example for some glass, not a universal material default. [Reflection/refraction contract](../shader-techniques/reflection-refraction.md).

**Graph URP approximation:** Screen Position Default XY + view-oriented normal XY × Distortion → Scene Color; thickness × Absorption → Negate → Exponential → transmission T; background × T plus chosen scattered tint; Fresnel → reflection mix. Use the supported transparent target and Opaque Texture. Connect coverage to Alpha according to the blend contract; do not make a physically plausible transmission claim from opacity alone. HDRP supported refraction uses its own material/volume settings.

**HLSL:** pipeline scene-color helpers, `T=exp(-absorption*pathLength)`, reflection from probe/environment and Fresnel weighting; scene UV follows stereo/dynamic-resolution rules. A front/exit interface ray model is richer than normal-offset screen refraction. Camera depth difference is not solid thickness for a bottle/pane at every angle.

**Variations:** clear is low absorption/smooth; colored/stained uses absorption/color-region masks; distorted uses normal deformation; frosted needs rough transmission/prefiltered blur; cracks modulate normal, scattering/roughness and possibly geometry. A rough specular highlight does not automatically blur the background. Thin panes and solid volumes need different thickness policies.

Low route: tinted transparent surface plus reflection probe; richer: supported rough refraction/thickness, backface/exit geometry or offline-derived assets. Runtime animates cracks/frost/wetness through a stable mask. Keep depth/shadow behavior deliberate; many transparent effects do not cast physically transmitted colored shadows automatically.

Verify foreground crossings, nested surfaces, edge-of-screen samples, multiple panes, object movement and reflected surroundings. Missing transparent objects in URP scene-copy refraction is a source limitation; inverse tint suggests sRGB data/absorption mistakes. Check both XR eyes before accepting screen distortion. [Existing render-state guidance](../shaders/shaderlab-render-state.md).

Sources: [Scene Color](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Scene-Color-Node.html), [Filament transmission](https://google.github.io/filament/main/materials.html).
