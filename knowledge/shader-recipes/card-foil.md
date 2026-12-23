# SRA-30: Holographic, metallic and glitter card foil

Follow [conventions](conventions.md). Protect text/art before adding foil. Mesh cards use local UV/tangents; SpriteRenderer needs [atlas/local reconstruction](../shader-authoring/sprites-atlases.md); uGUI needs [Canvas target](../shader-authoring/ui-canvas.md); UITK needs [UI target](../shader-authoring/ui-toolkit.md). No one material is interchangeable across these hosts.

**Assets/properties:** `_Artwork` color, `_FoilMask` linear R (text exclusion), `_Spectrum` color ramp, `_StreakMap` linear direction/noise, `_FoilStrength` [0,1], `_ViewScale`, `_Phase` [0,1), `_EtchStrength` >=0. Artistic start: strength 0.25, view scale 2. Tangent-space view must follow card tilt; for overlay UI supply a deliberately defined virtual view/tilt vector.

**Graph:** UV0/local art → base; View Direction Tangent XY → Dot with normalized foil direction → Multiply ViewScale; add streak UV/noise and Phase → Fraction → spectrum sample. Multiply foil mask/strength; combine with artwork by a controlled Lerp/add/reflective model. Keep readable text outside that mask and usually as a separate layer. A pivot-to-camera vector can drive uniform foil phase while per-pixel view controls detail; declare which is used.

**HLSL:** `t=frac(dot(viewTS.xy,foilDirection)*viewScale+streak+phase)`; sample ramp and combine `lerp(art,foil,mask*strength)`. This is stylized foil, not physical spectral interference. Etch height → [normal reconstruction](../shader-techniques/normals.md) changes highlight texture; arbitrary encoded normals must not be added as RGB.

**Variations:** rainbow/prismatic/iridescent change angle ramp; gold/silver use restrained metallic palettes and reflection cues; glitter uses stable seeded cell highlights driven by view alignment with filtered/faded tiny cells; metallic cards use a Lit conductor substrate; embossed art needs normal/height/geometry. Pearl/film models link [iridescence](iridescence.md). Glitter is not frame-random sparkle noise.

Low: ramp × protected mask; richer: etched normals, separate reflection/coat and art-depth layers. Runtime owns per-card tilt/phase/seed without modifying a shared material for all cards. UI text remains stable; sorting/masking follows the host. Older articles' Graph-stencil limitations are historical, and renderer stencil bits are shared state.

Verify front/side tilt, stationary camera with rotating card, text contrast, atlas swaps and overlapping masked cards. Saturated emission can erase artwork through bloom. [Existing sampling](../shaders/texture-sampling.md).

Sources: [Cyanilux holofoil](https://www.cyanilux.com/tutorials/holofoil-card-shader-breakdown/), [Ilett holofoil](https://danielilett.com/2025-10-13-tut11-01-holofoil-cards/).
