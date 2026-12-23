# Vertex deformation and shared silhouettes

Unity 6.7. Work in a declared object/world/host basis and return the space expected by the target's Vertex Position block. Geometry needs enough vertices; fragments cannot bend a silhouette. [Passes](../shader-authoring/passes.md) must share the same displacement.

| Motion | Position change / required data |
| --- | --- |
| Wind | `offset=direction*amplitude*anchor*sin(dot(worldXZ,frequency)+phase)`; vertex color/UV height anchors roots |
| Bend / twist | Rotate position around a pivot with angle derived from height; rotate/reconstruct normals too |
| Squash/stretch | Scale relative to a pivot; optional transverse compensation is an artistic volume approximation |
| Inflate | `p+=normal*distance`; split normals can create seams |
| Height displacement | Sample numeric height at explicit LOD in vertex stage; displace in a defined direction and units |
| Wobble | Bounded periodic offset, weighted by a mask so attachment points stay fixed |
| Billboard | Construct right/up axes around a center from camera basis; distinguish spherical and axis-locked facing |
| Interaction | Sample a stable [field](interaction-fields.md) or bounded actor influence in world space |
| VAT | Decode per-vertex animated position/normal from textures with the exporter's exact indexing, bounds and frame interpolation |

**Graph wind:** Position World → Split XZ → Dot with wave vector → Add bounded phase → Sine → Multiply amplitude and vertex-color R anchor → Multiply world wind direction → Add to world position → Transform World→Object → Vertex Position. Do not add a world offset directly to object coordinates. For curved plants use height-dependent phase/amplitude; rotate surface normals or derive the deformed tangent basis.

**HLSL:** compute the same deformation before `TransformObjectToHClip`, using package transforms and a reusable function shared by relevant passes. For previous-frame motion vectors evaluate with previous time/object matrices. Current deformation copied into both frames produces incorrect motion. Shadow/depth/picking passes using undeformed geometry create detached silhouettes.

Bounds must include displacement or renderers can disappear. GPU displacement does not update colliders, navigation or CPU queries. Skinned meshes, VAT and billboards also have source-specific bounds/index contracts. Runtime script drives phase/amplitude or field textures; avoid per-frame mesh rebuilding for a shader-only motion requirement.

Artistic example: root weight 0 at base, 1 at tips; amplitude 0.1 m and period 3 s are starts for a roughly meter-sized plant, not universal presets. Test paused time, large/negative transforms, shadows, offscreen bounds, multi-camera and wind direction changes. Prefer a simple anchored wave before adding turbulence.

Sources: [Vertex stage](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Vertex-Context.html), [existing stage/stream constraints](../shaders/shader-stages-interpolators.md), [VAT integration](../vfx/compute-particles-baked-vertex-animation.md).
