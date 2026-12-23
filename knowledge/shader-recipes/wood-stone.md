# SRA-05: Wood, stone and granular surfaces

Follow [conventions](conventions.md). Opaque metallic-0 Lit surface; UV or [triplanar mapping](../shader-techniques/mapping.md). Required textures: color, numeric roughness/height/AO, normal; procedural alternatives must keep a declared spatial scale.

**Controls:** `_MetersPerRepeat` >0, `_Tint` Color, `_Roughness` [0,1], `_HeightScale` in declared units, `_Wetness` [0,1]. Artistic roughness start 0.7; wet roughness 0.2 is a tuning example. Keep structural grain/veins in a stable object basis for movable props and stable world basis for continuous terrain.

**Graph:** Position in chosen space → planar/triplanar UVs → sample material set; color × Tint → Base Color, normal → Normal, One Minus roughness → Smoothness, AO → Occlusion. Mix dry/wet properties by a linear mask. Height can feed [parallax](../shader-techniques/parallax.md) or real vertex displacement with its distinct silhouette/pass needs.

**HLSL procedural route:** wood rings derive `r=length(p.xz + warp)` around a declared trunk axis, then periodic/ramped r with longitudinal grain. Marble uses a veined periodic field warped by fBm; granite combines colored cell/grain masks; concrete/asphalt use aggregate plus sparse pits; brick combines cell IDs, mortar mask and height. These are artistic fields, not complete geological simulations. Sample/blend the same numeric/color properties into the Lit surface.

**Variations:** wood grain/end grain use different projections; marble broad veins; granite speckled minerals; concrete mottled rough aggregate; asphalt dark binder/aggregate; brick mortar and edge wear; stone layered/eroded relief; sand fine grains/ripples; mud wet color/roughness and footprints. For water films/puddles use a separate coverage/reflection policy, not arbitrary metallic. [Terrain/weathering](terrain-weather.md).

Low route: tiled texture set; richer: macro/micro scale separation, height blend, triplanar and supported displacement. Runtime drives wetness or interaction masks. Procedural random cell colors must be stable, and numeric noise amplitude must not shift world scale when the object scales unintentionally.

Check a labeled directional texture, seams, negative/non-uniform transforms, dry/wet endpoints and minification. Swimming grain means world projection on a moving prop; stretched triplanar normals mean basis/reorientation errors. Existing [sampling guidance](../shaders/texture-sampling.md) owns mips/precision tradeoffs.

Sources: [Book of Shaders noise](https://thebookofshaders.com/11/), [Catlike triplanar](https://catlikecoding.com/unity/tutorials/advanced-rendering/triplanar-mapping/).
