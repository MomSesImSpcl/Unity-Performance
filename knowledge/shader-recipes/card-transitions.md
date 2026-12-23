# SRA-33: Card reveal, corruption and destruction

Follow [conventions](conventions.md) with [card layers/hosts](card-depth.md). Preserve readable text and masks through every state. Surface effects, transform animation, UI layout and supporting particles are separate parts of one event.

**Controls/assets:** `_Transition` [0,1], `_Field` linear R, `_BurnWidth` >0, `_HotColor` HDR, `_Freeze`/`_Corrupt` [0,1], linear crack/frost masks and stable per-card seed. Artistic start: transition 0.6 s, edge width 0.04 normalized field; timing belongs to game feedback design.

**Graph:** original local art/foil/border layers → stable field influenced by direction/height → [dissolve](../shader-techniques/erosion.md) threshold; char band then hot emission; multiply source/card-shape coverage. Apply equivalent reveal/cut to text when it should disappear; keep text separate when it should stay readable until a staged removal. Avoid burning the whole rectangular quad outside the card shape.

**HLSL:** shared coverage function receives base alpha, field and threshold with explicit endpoints; feed the same result to relevant color/depth/shadow passes. `crackMask*state` blends normal/color/roughness without necessarily removing the surface. Frozen states combine frost coverage, cracks and optional external ice geometry; corruption combines darkening/veins/phase, not a random seed every frame.

**Variations:** reveal/wipe grows a local SDF/plane mask; summon/materialization reverses erosion with particles; burning/destruction adds char/embers; freezing uses cool frost edge and a pause/clear policy; cracking uses authored fracture masks or real fragments; upgrades/enchantment interpolate border/foil controls; merging uses two source cards/art layers, an owned destination transition and transform choreography. A shader cannot create physical card fragments or merge game data.

Runtime event state drives normalized progress, owned effect/particle instances and cleanup; support cancel/replay and exact endpoints. Keep selection/hit-test/clip state consistent with visible card lifetime. Multi-card overlap uses texture/hierarchy masks or explicit stencil ownership; never assume one global stencil reference isolates cards.

Low: art wipe/color state; richer: layered burn/crack material, geometry/particles and staged text/frame transition. Verify hover/tilt during transition, atlas swap, full-hidden/full-visible states, text/border agreement, overlap and pooling/reset. Glowing remnants at hidden state suggest emission bypassing coverage. [Composition workflow](../shader-authoring/composition.md), [existing correctness](../shaders/shader-correctness.md).

Sources: [Cyanilux dissolve](https://www.cyanilux.com/tutorials/dissolve-shader-breakdown/), [card study](https://danielilett.com/2025-10-13-tut11-01-holofoil-cards/).
