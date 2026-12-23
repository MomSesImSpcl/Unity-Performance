# Planar, polar, cylindrical and triplanar mapping

Unity 6.7. Choose a stable [coordinate space](../shader-authoring/coordinates.md) before constructing UVs. Attached patterns use object/host coordinates; world-aligned terrain/snow uses world coordinates. HDRP camera-relative values need the correct absolute-world conversion for anchored patterns.

| Mapping | Construction / use |
| --- | --- |
| Planar | Select two position components or dot position with two basis axes, then scale/offset; useful for ground grids, water and projected decals |
| Polar 2D | For centered p, angle `atan2(p.y,p.x)/(2*pi)+0.5`, radius `length(p)`; rotate/scroll runes, rings and vortices |
| Cylindrical | Around a declared up axis, angular U plus height V; pipes, beams and wrapped surfaces need seam handling |
| Spherical | Normalize nonzero direction; for Y-up, U from atan2(z,x), V from acos(clamp(y,-1,1))/pi; skies/planets need pole and seam treatment |
| Triplanar | Sample the YZ, XZ and XY projections; blend by normalized weights derived from absolute surface normal |

**Triplanar HLSL**: in one common space set `w=pow(abs(normal),blendExponent)` with nonnegative exponent, then `w/=max(w.x+w.y+w.z,epsilon)`. Sample three corresponding projections and weight their colors. Define orientation/mirroring consistently on opposite faces. A zero blend exponent gives equal weights; increasing it selects more strongly aligned faces.

**Graph**: Triplanar node Texture/Sampler, Position, Normal, Tile and Blend; explicitly choose Input Space. For normal textures set Type Normal and select Normal Output Space. Manual blending of three encoded RGB normal samples is not equivalent to reorienting their vectors into one shared basis. [Normals](normals.md).

Polar/cylindrical/spherical mappings have an angular seam and a singular center/pole. Use repeating sources and suitable padding/filtering, fade an undefined center where appropriate and inspect derivative/mip artifacts near the seam. Arbitrarily wrapping UVs does not make the source texture itself seamless.

World projection preserves world texel density but can slide through a moving object. Object projection follows it but changes world density under scale. For a moving vehicle/card/character choose a deliberate host basis; for a world landscape choose a documented world scale in meters per repeat.

Applications: terrain/rock/wood, sky backgrounds, magic circles, pipes and holograms. Check a labeled directional texture on rotated, mirrored and non-uniformly scaled geometry. [Existing sample/precision constraints](../shaders/texture-sampling.md).

Sources: [Triplanar node](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Triplanar-Node.html), [Catlike triplanar](https://catlikecoding.com/unity/tutorials/advanced-rendering/triplanar-mapping/).
