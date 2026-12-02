# Geometry density, unseen faces and baked detail

Mesh import and memory: [Textures and meshes](textures-meshes.md). Distance simplification: [LOD](lod-mesh-lod-lod-group.md).

- **Density, not count, is the usual limit on modern GPUs**: very small (micro) triangles are a common cause of poor GPU performance. Do an art pass that cuts triangles on distant objects.
- **Delete faces the camera never sees** in the DCC package (for example the back of a cupboard that stands against a wall). Unseen polygons only add cost.
- **Move detail into textures** where the target can afford it: use textures and normal maps instead of a denser mesh, and keep background geometry low-poly. Bake as much as possible into the texture (for example a specular highlight), so the fragment shader does not compute it.
- **Trade-off**: these techniques may not suit every platform. Profile before and after on the device.
- Large, high-resolution models mean more memory and possibly longer GPU time. Ask whether background geometry needs half a million triangles.

Sources: https://unity.com/resources/console-pc-game-performance-optimization-unity-6 (p28-p29), https://unity.com/resources/mobile-xr-web-game-performance-optimization-unity-6 (p31)
