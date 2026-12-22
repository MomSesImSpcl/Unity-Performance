# Skinned character modelling budget

Rig type, Avatar Mask, culling: [Animator cost](animator-cost.md).

- **Bones**: extra bones add build size and may add per-bone processing. 15 extra bones on a 30-bone rig means 50% more operations to solve in Generic mode. Extra bones that no playing animation uses cost negligibly, less if their attachments are absent or hidden.
- **Skinning**: for performance, linear blend skinning with at most **4 influences per vertex**. Some DCC tools allow more: weigh the cost against the extra control.
- **One skinned mesh per character** where possible: two skinned meshes instead of one can roughly double the model's render time. Use one Animation component and one SkinnedMeshRenderer per character so visibility culling and bounds updates work.
- **Vertices**: Unity's count is usually higher than the DCC count, because vertices split for different normals, UVs or vertex colors. Budget in Unity's numbers, not the modeling tool's.
- **Materials**: as few as possible; use several only when parts need different shaders (e.g. an eye shader).
- **IK nodes**: Unity bakes IK into FK and still counts unused IK nodes. Remove redundant IK nodes in the DCC or in Unity, and keep IK and FK hierarchies separate while modeling.
- **Optimize Game Objects** (Rig tab, Avatar created from this model): removes the bone Transform hierarchy into the Avatar and Animator and makes skin matrix extraction multi-threaded. Expose bones gameplay needs (weapon sockets) through Extra Transforms to Expose; ragdolls and code that walks bone Transforms need real Transforms. **Strip Bones** adds only bones with skin weights.
- **Skin Weights**: set the influence limit at import (Standard, 4 bones, is the recommended default; Custom allows 1-32 at rising cost), not with the SkinnedMeshRenderer's runtime Quality cap.
- **Skinned Motion Vectors** double-buffers skinning data (more GPU memory). More materials than sub-meshes re-render the last sub-mesh per extra material: pure waste when opaque.
- **Mesh deformation**: Unity 6.7 deprecates `PlayerSettings.gpuSkinning` for `PlayerSettings.meshDeformation` (`MeshDeformation.CPU` or `GPUBatched`).
- **Many objects on screen**: consider fewer polygons per mesh. Fewer polygons run faster, more give finer shape; the manual gives no count.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/assets-and-media/asset-types/models/creating-dccassets/modeling-optimized-characters, https://docs.unity.com/en-us/engine/6000.7/manual/assets-and-media/asset-types/models/importing/fbximporter-rig, https://docs.unity.com/en-us/engine/6000.7/manual/assets-and-media/asset-types/mesh/components-reference/class-skinned-mesh-renderer
