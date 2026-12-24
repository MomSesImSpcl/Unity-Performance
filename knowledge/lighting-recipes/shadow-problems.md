# Shadow problems: missing, too hard, blocky, flickering, or a gap under the feet

Unity 6.7 / URP 17.7, 3D. Settings with defaults and cost: [URP shadow settings](../lighting/urp-shadows.md). 2D: [2D light](2d-light-setup.md).

## An object or character casts no shadow
Check in this order: light > Shadow Type not None; for lamps also URP asset > Lighting > Additional Lights > **Cast Shadows (off in a new asset)**; Mesh Renderer > Cast Shadows On; the object is within Shadow Distance; the shader has a ShadowCaster pass. A second Directional light never casts shadows in URP.

## Light shines through walls and floors
A lamp without shadows lights everything in its range. Turn its shadows on, or shorten the range, or use a Spot that does not point at the wall. After a bake: [leaks](../authoring/lighting-probes-gi.md).

## A window pane blocks the sun, the room behind the glass is dark
The pane is opaque. URP Lit: Surface Type **Transparent** casts no shadow. Shader Graph: Cast Shadows off in the material. Else Mesh Renderer > Cast Shadows Off.

## Shadows disappear at a distance, far from the camera
URP asset > Shadows > Max Distance, 50 m by default. A low sun needs more: at 10° a 9 m house throws a shadow of 51 m.

## Shadows are too hard, too soft or too black
- Hard, stepped edges: Soft Shadows is off in the URP asset (default of a new asset) or the light says Hard.
- URP blurs every shadow by the same amount; it does not get softer with distance. Soft edges as from a big window need a baked Area light.
- Softer look without a bake: Shadow Strength 0.6 to 0.8, or more ambient light.
- Black shadows: raise the ambient light, which colors them. URP has no shadow color setting.

## Blocky or pixelated shadows
Sun: fewer meters per pixel; lower Max Distance or use 4 cascades. Lamps: too many shadow lamps share one atlas, a Point light needs six tiles: [atlas](../lighting/shadow-atlas.md). Give shadows to one to three lamps and use Spots.

## A gap between a character and its shadow, or stripes on surfaces
Both come from bias: too much makes a gap, too little makes stripes. [Values](../lighting/shadow-bias-precision.md). Then add contact with [ambient occlusion](../post-processing-recipes/screen-space-lighting.md) or a [blob shadow](cookies-and-fake-light.md).

## Shadows flicker or crawl when the camera moves
Sun: a border between two cascades, or a very low resolution: [cascades](../lighting/shadow-cascades.md). Lamps: the atlas gives a lamp another size as you walk; lower the number of shadow lamps. A flickering flame that moves (sway) shakes all shadows: set the sway to 0.

## Shadows point in too many directions
Two or three shadow lamps in one view are enough. Keep the strongest and turn the others' shadows off.

## Shadow length
Length per meter of height: sun at 10° 5.7 m, 20° 2.7, 30° 1.7, 45° 1.0, 60° 0.6.

URP has no contact shadows and no colored shadows through glass; both exist in HDRP.
