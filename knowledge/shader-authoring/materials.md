# Build a coherent material input set

Unity 6.7. Separate the surface's physical/artistic properties from lighting and display processing. Check a material under controlled neutral light, reflected surroundings and grazing views before judging it inside a heavily graded scene.

| Input | Meaning and authoring convention |
| --- | --- |
| Base Color | Diffuse color for a dielectric; reflective tint for a metal in metallic workflow. Use color art with the intended sRGB import |
| Metallic | Ordinarily 0 for a dielectric, 1 for exposed metal. Intermediate pixels describe coverage/blends; dirt/paint on metal is a separate dielectric layer |
| Smoothness / roughness | Width/character of highlights. Unity's perceptual smoothness commonly converts as `smoothness = 1 - perceptualRoughness`; do not square again unless the selected BRDF explicitly needs its internal alpha |
| Specular / IOR | Dielectric reflection strength depends on the chosen workflow. For an air boundary `F0=((ior-1)/(ior+1))²`; a metallic color/complex IOR model is different |
| Normal | Direction detail, not height or silhouette. Import an actual normal map as Normal Map and keep its tangent/world convention consistent |
| Height | Scalar surface relief for parallax/displacement; declare units and scale. Parallax does not change the mesh silhouette |
| AO | Local occlusion input to the shading model; avoid baking directional shadows into both AO and albedo |
| Emission | Surface radiance/glow contribution. Bloom and nearby illumination are separate renderer/lighting effects |

Record channel packing explicitly. URP metallic textures commonly use R metallic and A smoothness, with separate occlusion sampling; HDRP Mask Map uses R metallic, G AO, B detail mask, A smoothness. Shader Graph textures can use other layouts when the graph defines them. Check the actual shader rather than assuming any RGBA "mask map" is interchangeable.

Import numeric masks, flow, roughness and height as linear data. Match wrapping, mips and compression to the effect; separate maps when sampling conventions differ. Reorient/blend normals appropriately rather than lerping encoded RGB as colors. [Normals](../shader-techniques/normals.md), [layer masks](../shader-techniques/masks.md), [existing sampling constraints](../shaders/texture-sampling.md).

A material recipe can work across genres: adjust texel density, palette, wear scale and highlight shape for the art direction. Metal identity does not come from hue alone: roughness, anisotropy, coating and environment reflections carry much of the cue. Specialized skin, hair, cloth, transmission and thin-film models need their matching target or a clearly labeled approximation.

Sources: [Filament materials](https://google.github.io/filament/main/materials.html), [PBR theory](https://learnopengl.com/PBR/Theory), [17.7 Lit samples](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-Production-Ready-Lit.html).
