# Dissolve, erosion and reveal boundaries

Unity 6.7. Choose a stable field n in [0,1] and threshold t. Object/local UV follows the asset; world height makes a shared scan; screen space makes a camera wipe. Combine [noise](noise.md), [masks](masks.md) and shape fields before thresholding.

**HLSL core:** `d=n-t; clip(d); edge=1-smoothstep(0,max(width,epsilon),d);`. Edge appears on the retained side. A bounded pulse/ramp colors it; `emission=edge*edgeColor*intensity`. Width is in field units, not meters unless n is a metric field. Two thresholds produce char and hot bands. Order the wider dark/char layer before the narrower hot emission.

**Graph:** texture R or procedural field → Subtract threshold. For a clipped Lit/Unlit target, connect n to Alpha and t to Alpha Clip Threshold; edge uses Subtract → Smoothstep(0,width) → One Minus → Multiply HDR color/intensity → Emission (or added unlit color). Multiply alpha by original texture coverage, but keep the erosion threshold logic consistent so transparent source areas do not acquire a rectangular burning rim.

**Endpoint policy:** explicitly bypass clipping at fully visible and discard at fully hidden, or remap t outside the field extrema. `clip(0)` survives, so t=1 is not guaranteed fully absent when the field contains 1. Use the same endpoint and texture coverage function in color, depth, normals, shadows and motion-vector passes. [Pass contract](../shader-authoring/passes.md).

For a soft transparent reveal use smoothed coverage instead of clip and match its [blend convention](transparency.md); it changes depth/sorting behavior. For height scans evaluate a plane field; for radial teleports use distance from a host-space center; for disintegration use noise modulated by a directional field. A shader changes surface coverage, not mesh topology or physical fragments. Supporting particles require separate emission/geometry.

Runtime exposes `_Dissolve` [0,1], `_EdgeWidth` (>0), HDR `_EdgeColor` and a seed/phase. Artistic start: width 0.05 of a normalized field; tune to texture distribution and viewing distance. Animate a stable seeded field with a monotonic state value; changing the seed every frame creates flicker. Reversing the threshold gives materialization; adding cracks creates a burning/damage layer.

Verify exact endpoints, original sprite/UI alpha, shadow silhouette, overlapping layers and a slow threshold sweep. If edges shimmer, inspect field filtering/derivatives and time precision before increasing width. [Existing sampling rules](../shaders/texture-sampling.md).

Sources: [Unity shader recipes](../authoring/shaders-recipes.md), [Cyanilux dissolve](https://www.cyanilux.com/tutorials/dissolve-shader-breakdown/).
