# PPA-19: Selective outlines, X-ray and through-wall targets

Follow [conventions](conventions.md). Goal: highlight intended objects with a deliberate visible/occluded policy. Inputs: selected geometry/layer/ID, scene depth and optionally selected depth/normals. A scene-color edge filter highlights all edges, not just selected enemies.

**Route:** render selected geometry into an owned mask/ID/depth using correct coverage/deformation. Edge/dilate that mask, then composite. Compare selected depth and scene depth in compatible representations to style visible versus hidden portions. Alternatively use a supported Render Objects pass with explicit Depth Test Greater/no depth write for an occluded silhouette and a normal visible draw. [Existing renderer setup](../authoring/shaders-urp-features.md).

**Graph:** mask center and neighbor samples → max/min or Sobel/Scharr gradient → outline band → Lerp scene/outlineColor by band × Strength. HLSL uses actual source texel size; width in pixels is not a world-space hull distance. Distinct IDs can separate touching selected objects; one binary union may intentionally outline only the group exterior.

**Controls:** `_OutlineColor`, `_WidthPixels` >=0, `_VisibleStrength`/`_OccludedStrength` [0,1], `_DepthBias` in declared units, selection membership. Artistic start: 2-pixel stroke, subdued hidden fill and readable selected edge. Thin-object coverage and clipping must match the actual render target/material.

Stencil route needs reserved bits, writer/read masks, pass order and bound depth-stencil; don't assume all 8 bits belong to this effect. A lens/portal mask and multiple overlapping selections can interfere. Texture/ID ownership is often clearer when independent regions overlap. [Inputs/masks](../post-processing-authoring/masks-inputs.md).

Low route: additional silhouette material/Render Objects or authored mesh hull; richer: ID/depth-aware outline, occluded styling and temporal edge treatment. Runtime maintains a bounded selected-object set and cleans resources on scene/camera changes. Respect gameplay visibility intent; visual highlighting is not game-state authority.

Verify selected/nonselected neighbors, touching objects, thin meshes, transparent/cutout coverage, hard edges, behind-wall portions, camera distance, render scale and UI. Outlining texture details suggests a color edge source; gaps/halos suggest depth/ID/normal or footprint mismatch. Missing hidden objects means the mask pass never rendered them. [Existing screen-space authority](../post-processing/screen-space-effects.md).

Sources: [Roystan outlines](https://roystan.net/articles/outline-shader/), [legacy Unity examples](https://github.com/Unity-Technologies/UniversalRenderingExamples) (concept study, not a Unity 6.7 host).
