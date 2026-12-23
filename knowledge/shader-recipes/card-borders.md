# SRA-32: Card borders, rarity, shine and interaction

Follow [conventions](conventions.md) and [host-specific card setup](card-foil.md). Border art/SDF uses stable card-local units; text remains separate/protected. Mesh, SpriteRenderer, uGUI and UITK require their matching targets, alpha/tint and clip contracts.

**Controls/assets:** `_BorderColor`, `_BorderWidth` local units/pixels, `_CornerRadius`, `_SweepWidth` >0 normalized units, `_SweepPhase`, `_GlowColor` HDR, `_Hover`/`_Selected` [0,1], linear border/emboss mask and rarity symbol texture/atlas. Artistic start: 2 px stroke at reference size; scale policy must be explicit.

**Graph:** aspect-correct local coordinates → rounded-box [distance](../shader-techniques/sdf-shapes.md) d → border band `abs(d)-halfWidth` → antialiased coverage. UV Dot with sweep direction + phase → narrow smooth band → Multiply border mask → add highlight. For an animated perimeter, map a deliberate edge-path coordinate; a diagonal shine band is not constant-speed perimeter motion.

**HLSL:** `sweep=1-smoothstep(0,width,abs(dot(uv,dir)-phase))`; borderColor + sweep*highlight, constrained by mask. Gold/engraved borders use a Lit conductor or a stylized ramp; height-to-normal gives emboss cues, geometry changes silhouette. [Metals](metals.md), [normals](../shader-techniques/normals.md). Color an unlit gold border with controlled light/dark bands if physical reflections are unavailable.

**Variations:** legendary rarity adds a restrained moving highlight/glow and animated symbol; gold/silver palettes change finish; engraved border uses inward normal/height detail; selection/hover increases a masked outline/highlight; upgrades/enchantment animate state blend and supporting effects. Rarity cannot rely only on hue: preserve symbol/shape/text distinctions.

Runtime input/state drives Hover/Selected and bounded phase, with an explicit transition envelope; avoid changing all cards through one shared material. Unique per-card materials/data affect host batching per existing guidance. Overlay UI may need virtual light direction; UITK retains text/render-type branches. Border clipping/margin must support outer glow without bleeding into neighboring cards.

Low route: baked border plus sweep; richer: SDF width/radius, etched normals, multi-layer foil and supporting geometry. Verify narrow/wide cards, resize/DPI, corner width, tiny rarity symbols, overlapping cards, text contrast and Canvas/panel fade. Uneven strokes suggest incorrect aspect/distance units; clipped glow needs geometry/clip margin. [Existing sampling](../shaders/texture-sampling.md).

Sources: [17.7 UI samples](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-UGUI-Shaders.html), [Ilett cards](https://danielilett.com/2025-10-13-tut11-01-holofoil-cards/).
