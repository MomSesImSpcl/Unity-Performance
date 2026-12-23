# Particle texture production and import

Unity 6.7. Define the silhouette and alpha before detail. A smoke texture needs irregular internal density; a streak needs a narrow bright axis and soft tapered ends. A soft disc alone rarely reads as fire.

**Native route**: generate a small Texture2D once in Editor, fill colors, `SetPixels`, `Apply`, encode PNG and save; import as an asset and release the temporary texture. Sample texel centers `(x+0.5)/width`. Build a radial mask or combine low-frequency noise with a height falloff. [Procedural masks](../particle-techniques/procedural-masks.md). Avoid generating noise textures per frame.

**Paint route**: use a transparent canvas; paint large silhouette → internal value groups → broken edge. Keep RGB color extended under transparent edges for straight-alpha filtering. Make flow/noise repeat seamlessly at all edges. Pack independent masks into RGBA only when their sampling/import settings agree.

**Bake route**: optional Blender/Houdini/other licensed tool; render fire/fluid or mesh animation with fixed camera, scale, lighting and bounds to equal-size frames. Include the whole tail; smoke cut by frame borders remains cut in Unity. Pack with gutter extrusion between frames; verify atlas frame order, background removal and alpha convention. Six-way lighting and motion-vector flipbooks require matching baker/output conventions; see [VFX techniques](../authoring/vfx-graph-techniques.md).

Write a bake manifest: frame count/order, grid, FPS, camera/scale, color space and each channel's meaning. SideFX Labs can export separate volume/surface alpha, directional lighting, normals and motion passes; these are not interchangeable. Motion direction, units and frame timing must match the decoding shader. Test first/last frames and looping seams before packing a full atlas.

Import color art as sRGB; masks, flow, packed numeric data and distance fields as linear (sRGB off). Normal maps use the appropriate normal importer. Clamp non-repeating cards; Repeat tiled noise/flow. Bilinear/trilinear for soft art, Point for intentional pixel art. Mipmaps reduce distant shimmer but can bleed neighboring atlas cells: padding must survive lower mips. Compression can destroy soft alpha or packed channels; compare target formats at actual camera size, then choose the smallest acceptable asset.

Alpha Is Transparency dilates color for straight-alpha edges; do not blindly use it on packed data or premultiplied workflows. Enable Read/Write only for CPU sampling/generation that needs it; shader sampling does not. [Materials](materials.md), [flipbooks](modules-flipbooks.md), [pixel art](../particle-recipes/pixel-2d.md).

Sources: [Texture importer](https://docs.unity3d.com/6000.7/Documentation/Manual/class-TextureImporter.html), [SetPixels](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Texture2D.SetPixels.html), [shader shapes](https://thebookofshaders.com/07/), [Labs flipbook exporter](https://www.sidefx.com/docs/houdini/nodes/out/labs--flipbook_textures-1.0.html).
