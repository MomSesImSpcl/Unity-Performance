# Fresnel rims, matcaps and view-dependent masks

Unity 6.7. Fresnel controls interface reflection; an arbitrary colored rim is an artistic use of a similar facing term. Normalize N and V in the same space.

**Rim:** `r=pow(1-saturate(dot(N,V)),power)`, power>0. Graph Fresnel Effect has Normal, View Dir and Power inputs; connect r × mask × HDR color to Emission or unlit color. Higher power narrows the rim. It does not create an exterior silhouette or automatically trigger bloom/nearby lighting. [Outline recipes](../shader-recipes/outlines-selection.md).

**Schlick:** `F=F0+(1-F0)*pow(1-cosTheta,5)`. At a dielectric air interface `F0=((ior-1)/(ior+1))²`; metals have colored reflectance/complex IOR. Use the angle required by the BRDF (often VdotH for microfacet reflection), not an arbitrary geometric NdotV substituted everywhere. Let the physical target handle its complete lighting model.

**Matcap Graph:** Normal Vector View → Split XY → Multiply 0.5 → Add 0.5 → Sample Texture 2D.UV. The texture stores a camera-facing sphere lighting impression; blend/add its result with a surface mask. HLSL: `uv=normalVS.xy*0.5+0.5`, with the package-correct normal transform. This basic orthographic-normal projection is an approximation; perspective-correct matcaps can construct a camera-aligned reflection basis.

Matcaps rotate lighting with the camera; they do not receive actual scene lights/shadows unless combined with another lighting path. They suit stylized metals, icons, gems, sculpture and mobile art direction when this behavior is intended. Texture artwork controls highlight position/shape, while normal maps distort it. Declare whether the map is color art or HDR radiance.

For a foil card use tangent-space view direction rather than world NdotV alone: moving the eye sideways should move streaks in card-local axes. [Card foil](../shader-recipes/card-foil.md). For double-sided transparent shields choose whether backface facing uses abs(NdotV) or separately oriented normals; avoid hiding the back merely because saturate discards its sign.

Artistic starts: rim power 3, strength 1, white matcap blend 0.5; tune under the final tone mapper. Compare front/grazing views, moving camera versus moving object, perspective versus orthographic, normal maps and mirrored scale. A constant rim usually indicates mismatched spaces or a zero/incorrect view vector. [Existing numerics](../shaders/shader-numerics.md).

Sources: [Fresnel node](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Fresnel-Effect-Node.html), [Filament reflectance](https://google.github.io/filament/main/materials.html).
