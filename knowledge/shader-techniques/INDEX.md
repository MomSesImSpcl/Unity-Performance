# Shader techniques: building blocks

Unity 6.7. Formulas, node differences and start values. Load only what a [recipe](../shader-recipes/INDEX.md) needs. Files, passes, targets: [authoring](../shader-authoring/INDEX.md). Speed: [GPU topics](../shaders/INDEX.md).

**Coordinates**
- [UV transforms](uv-transform.md): scroll, tile, spin, swirl, shine sweep
- [Mapping](mapping.md): around a ball or tube, polar, no UVs, triplanar
- [Screen mapping](screen-mapping.md): scene behind, halftone, full-screen
- [Atlas UV](atlas-uv.md): effect cut off or shifted on sprites
- [Flow](flow.md): wobble, heat haze, river, lava, flow map
- [Parallax](parallax.md): layers with depth, rooms behind windows
- [Flipbooks](flipbooks.md): sprite sheets, explosions, frame blending

**Shapes and patterns**
- [Shapes](sdf-shapes.md): circle, ring, panel, border, glow, shadow
- [Polygons, curves](polygon-shapes.md): star, hexagon, radial progress, magic circle
- [Merge, cut, morph](sdf-composition.md): melting drops, windows, repeats
- [Patterns](patterns.md): stripes, grid, bricks, hex cells, spiral, easing, pulse
- [Noise](noise.md): clouds, smoke, marble, cracks, node ranges
- [Masks](masks.md): rust, dirt, readable shapes, detail layers, stencil

**Color and light**
- [Color](color-gradients.md): ramp, palette, hue shift, recolor, glow color
- [Lighting](lighting-models.md): toon, half-Lambert, skin, leaf backlight, hair
- [Rim, matcap](fresnel-matcap.md): edge glow, force field, clay or metal without lights
- [Thin film](thin-film.md): soap, oil, pearl, rainbow shimmer
- [Normals](normals.md): bumps, emboss, ripples, facets, back faces
- [Reflection, refraction](reflection-refraction.md): glass, lens, frosted, colored depth

**Visibility and depth**
- [Transparency](transparency.md): blend modes, additive, dither, sorting, fringes
- [Dissolve](erosion.md): burn away, reveal, teleport, hot edge
- [Depth](depth.md): soft particles, foam, contact glow, fog, scan

**Motion and volume**
- [Vertex motion](vertex-deformation.md): wind, flag, bend, twist, billboard
- [Interaction](interaction-fields.md): shield hits, footprints, bending grass
- [Ray marching](raymarching.md): 3D blobs, clouds and fog in a box
