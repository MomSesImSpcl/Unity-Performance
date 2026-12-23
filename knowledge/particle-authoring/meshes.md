# Generate meshes for VFX

Unity 6.7. Use a mesh when the silhouette is a continuous ring, cone, ribbon or slash. Use particle meshes for independent debris/confetti. Define local axes, pivot, units and front-face winding before authoring curves.

**Ring**: for N segments, create paired vertices on radii inner/outer at `theta=2*pi*i/N`, i=0..N. Duplicate seam vertices so U can be 0 and 1 at the same position; two triangles per segment. UV: U=angle fraction, V=inner/outer edge. Check normals and triangle winding in a one-sided debug material before enabling two-sided rendering.

**Arc/slash**: same strip on a partial angular range; taper width/alpha at ends. Put pivot at the weapon swing center, U along sweep, V across thickness. A crescent with a scrolling erosion mask gives stronger direction than a radial cloud.

**Cone/jet**: paired circumference rings along an axis; radius varies with axial distance, UV U around circumference/V along length. Duplicate the wrap seam; keep a nozzle pivot. Add another ring only when the silhouette/deformation needs it.

**Ribbon**: sample a moving edge or centerline; generate paired vertices from tangent and a stable width direction. Handle zero-length segments and nearly parallel view/tangent vectors. Camera-facing cross products can flip near degeneracy; preserve orientation or use a transported frame. Reset point history on teleport/reuse. [Trails](../particle-techniques/trails-ribbons.md).

**Sphere/hemisphere**: prefer existing project geometry; use low-resolution shells for shield/shockwave, not dense meshes for each tiny particle. Surface emission and rendering are separate mesh uses.

Set vertices/UVs/triangles/vertex colors, then bounds. Recalculate normals for lit surfaces when needed; tangents only for shaders that consume them. Shader displacement requires expanded bounds. A skewed pivot or negative/nonuniform scale can reverse faces or skew motion. Use an index format that can represent vertex count; choose tessellation by projected silhouette, not a universal segment count.

Persist reusable meshes at Editor time with `AssetDatabase.CreateAsset`; manage overwrite/ownership as in [Editor generation](editor-generation.md). Shared materials/meshes should not be modified by one pooled instance.

Sources: [Mesh API](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Mesh.html), [Renderer](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysRendererModule.html).
