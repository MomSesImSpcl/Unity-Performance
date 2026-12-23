# PPA-06: Halftone, ink, hatching and painterly filters

Follow [conventions](conventions.md). Goal: comic/manga/pencil/watercolor/oil cues. Decide whether strokes follow the screen, object UV or world surface. An image filter cannot recreate all material lighting/brush directions.

**Inputs/controls:** source luminance/color, optional decoded depth/normals/IDs, paper/hatch textures, `_CellSizePixels`, `_InkColor`, `_PaperColor`, `_StrokeStrength`, `_RegionRadius`. Artistic start: halftone cells around 6 output pixels, stroke strength 0.2; tune at actual gameplay size.

**Halftone Graph:** pixel/cell coordinates → Fraction → centered cell distance → antialiased dot radius driven by inverse luminance → Lerp paper/ink. Dot area, not radius, is proportional to ink coverage for nonoverlapping circles. HLSL follows the same field/mask with derivative filtering; unresolved cells need fade/filtering.

**Edges:** [Sobel/Scharr](../post-processing-authoring/spatial-filters.md) on color/depth/normal → threshold → ink mask. Color finds texture detail too; depth/normal misses coplanar identical data without IDs. Outlines combine with luminance bands for cel-like image processing, but material toon lighting gives different control. [Selection/occlusion](selection-occlusion.md).

**Hatching/sketch:** stable rotated stripe/hatch layers turn on at progressively darker bands; cross-hatching uses different directions. Paper/grain modulates pigment/ink with controlled strength. A bounded frame-step offset can suggest hand-drawn boil; changing random seed every frame can shimmer. Surface-aligned strokes require material UV/direction data rather than screen post alone.

**Watercolor/oil/Kuwahara:** palette reduction + paper + designed edge pigment are a simple approximation. A bounded region mean/variance filter with lower-variance selection gives a painterly smoothing cue; directional versions need an orientation field. It is not a physical pigment diffusion simulation. [Filter block](../post-processing-authoring/spatial-filters.md).

Low: authored hatch/paper overlay and palette; richer: data-aware edges, directional strokes/filters or material-specific brushwork. Runtime animates only intended style/boil/transition controls and keeps text exempt when needed. Verify faces/important silhouettes, slow camera pans, minification, tiny cells, depth edges and bright/dark art. Swimming strokes mean the wrong anchor; halos mean filter/depth boundary policy. [Existing screen-space guidance](../post-processing/screen-space-effects.md).

Sources: [Roystan outlines](https://roystan.net/articles/outline-shader/), [Ilett hatching](https://danielilett.com/2020-10-09-tut5-11-urp-mystery-dungeon/) (older material workflow, not a current renderer template).
