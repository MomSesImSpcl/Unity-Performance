# Compose an original shader from smaller techniques

Unity 6.7. Begin with a visual hierarchy, then make the layer contracts explicit. The same process applies to a vehicle coating, a platformer character, a strategy-game highlight, a procedural planet or an animated card.

For every layer record its coordinate space, source data, scalar mask, color/normal contribution and timing. A practical order is coordinates/deformation → surface sampling → material masks → light response → emission/detail → visibility. Compute the final alpha/clip decision deliberately; summing several alpha masks can expose an entire rectangle.

Examples:

| Request | Decomposition |
| --- | --- |
| Worn painted vehicle | Metal substrate + dielectric paint coverage + scratches + roughness variation + clear coat; preserve physical layer meaning |
| Freezing character | Character surface + directional/fresnel ice mask + crystal normal/detail + restrained rim + timed reveal; keep shadow/motion agreement |
| Stylized interactive landscape | World mapping + height/slope blends + wind rooted by vertex data + interaction field + weather mask; retain local species/material differences |
| Holographic card | Readable artwork/text + local/parallax layers + masked tangent-view foil + border sweep + optional dissolve; choose per-card masking strategy |
| Tactical selection | Existing surface + world/local range mask + screen/world-width outline + short pulse; signal selection without changing gameplay authority |

Use lerp for a coverage blend, additive contribution for emission, and the shading model's layer combination for coat/sheens/normals. Do not mix normal vectors as arbitrary RGB colors or tint metal diffuse/specular as if both were independent paint layers. [Materials](materials.md), [masks](../shader-techniques/masks.md), [normal blending](../shader-techniques/normals.md).

Keep parameter meanings independent: foil density controls pattern spacing; a uniform view/pivot term can move the pattern without stretching it. A dissolve threshold controls visibility; an edge width controls the surviving band. Share samples/calculations only when spaces, filtering and channel interpretation agree.

Prefer one coherent material when the layers share geometry/state. Use separate geometry/passes/cameras when they need different sorting, masking, depth or lighting. Multiple stencil windows can reveal each other's objects; multiple transparent shells can sort incorrectly. Every additional pass has an explicit compositing purpose and renderer contract.

Develop with debug outputs for one mask/layer at a time, then inspect the combined effect at real viewing size. Preserve silhouette, artwork/text clarity and color accessibility. [Troubleshooting](troubleshoot-surface.md), [existing render-state constraints](../shaders/shaderlab-render-state.md).

Sources: [Production Ready composition tutorial](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-Production-Ready-Tutorial.html), [holofoil layer study](https://danielilett.com/2025-10-13-tut11-01-holofoil-cards/).
