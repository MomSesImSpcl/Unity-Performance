# SRA-17: Halftone, hatching, sketch and painted looks

Follow [conventions](conventions.md). Choose material-space illustration or fullscreen treatment; this decides whether patterns follow objects or the camera. Inputs: luminance/lighting scalar, pattern/paper/brush textures, stable UV/world/screen basis and optional depth/normal edges.

**Controls:** `_PatternScale` units/repeat, `_InkColor`, `_PaperColor`, `_Thresholds` ordered scalar values, `_Wobble` amplitude and `_Seed`. Artistic start: halftone cells about 6 output pixels; test at the actual display resolution. Paper color texture can be sRGB; scalar coverage/index patterns are linear.

**Graph halftone:** light/luminance scalar → inverted ink coverage; repeated centered UV cell → Length → compare to a radius driven by coverage → antialiased dot mask → Lerp paper/ink. In HLSL, derive radius from desired area where possible (circle area pi*r²), but overlapping cell disks/saturation need explicit limits. [Patterns/derivative smoothing](../shader-techniques/patterns.md).

**Hatching:** project stable UV into multiple rotated stripe sets; threshold each by successively darker luminance bands; combine masks with max. Cross-hatch uses distinct directions; sketch/pencil adds stable stroke variation and paper grain. Do not generate a new random offset every frame. For hand-painted looks keep authored brushwork in base color and use controlled [toon lighting](toon.md), not high-frequency screen noise over everything.

**Paint/watercolor:** low route uses a palette/ramp, paper texture, low-frequency pigment variation and edge darkening from a chosen mask. Fullscreen oil/brush filtering can use local directional/region filtering; preserve depth boundaries when required. These produce style cues, not physical pigment diffusion. A richer pigment simulation is a separate temporal compute/texture system with defined state.

HLSL follows the same mask/ramp operations in the declared host template. Fullscreen input sampling uses [owning pass](../shader-authoring/fullscreen.md); material lighting scalar needs actual light integration. Runtime changes palette/style strength or bounded stroke phase; keep text/UI exempt where legibility matters.

Check static camera, moving objects, camera pans, minification, tiny cells, shadow bands and varied backgrounds. Swimming hatching means screen-space anchoring was chosen unintentionally; flicker means unresolved frequencies or unstable random seed. Low: baked pattern/ramp; richer: authored direction fields, edge-aware brush filtering. [Existing sampling](../shaders/texture-sampling.md).

Sources: [Book of Shaders patterns](https://thebookofshaders.com/09/), [shapes](https://thebookofshaders.com/07/), [color](../shader-techniques/color-gradients.md).
