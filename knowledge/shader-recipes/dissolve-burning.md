# SRA-22: Burning, disintegration and materialization

Follow [conventions](conventions.md). Lit/Unlit clipped target or explicitly transparent fade; original coverage, stable noise/height field and matching color/depth/shadow/motion silhouettes. Mesh, sprite and UI hosts retain their own target/vertex/mask contracts.

**Properties:** `_Dissolve` [0,1], `_Field` linear R, `_EdgeWidth` >0 field units, `_CharWidth` >=EdgeWidth, `_HotColor` HDR, `_CharColor`, `_Direction`/`_Origin` in declared space and seed. Artistic start: hot width 0.03, char width 0.08 for normalized noise.

**Graph:** field n → Subtract threshold t → d; n → Alpha and t → Alpha Clip Threshold with original coverage handled consistently. `One Minus Smoothstep(0,CharWidth,d)` blends char; narrower edge multiplies HotColor → Emission. Shared [erosion technique](../shader-techniques/erosion.md) defines endpoints/coverage. A directional field plus noise determines burn progression, not animated random seeds.

**HLSL:** `clip(n-t)` with explicit full-visible/full-hidden endpoint policy; form `charBand` and `hotBand` from retained-side d, apply char before hot emission. Share the same field/threshold function in all silhouette passes. For a sprite/card, suppress edge emission outside the source artwork/shape; a full rectangular noise field otherwise produces an unintended burning quad.

**Variations:** burning adds char, hot border and [smoke/embers](particle-trails.md); disintegration uses sharp cells/digital squares; materialization reverses threshold; teleport/summon combines world-plane scan and particles; freezing replaces hot edge with frost/cracks; corruption shifts colors and raises branching masks. Damage cracks can be a retained overlay without clipping. Geometry fragments require a separate mesh/particle system.

Runtime drives one normalized progression and stable seed, plus event timing for optional particles. Supporting emissions from the moving boundary need an explicit CPU/GPU sampling/emission method; a fragment discard does not emit particles. Card-specific composition is [here](card-transitions.md).

Low route: baked field + edge; richer: directional/height fields, layered char and state-driven particles. Verify endpoints, slow sweeps, texture alpha, shadows, repeated reset and layered transparencies. Flickering edges suggest field filtering/time instability; intact shadows suggest an unmatched shadow pass; bloom washing out the edge suggests excessive HDR intensity/display processing. [Existing correctness](../shaders/shader-correctness.md).

Sources: [Cyanilux dissolve](https://www.cyanilux.com/tutorials/dissolve-shader-breakdown/), [existing recipe](../authoring/shaders-recipes.md).
