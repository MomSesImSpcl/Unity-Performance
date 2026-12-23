# SRA-08: Faceted gems, crystals and ice

Follow [conventions](conventions.md) and [glass](glass.md). Intended result ranges from physically inspired gems to bright fantasy crystals. Faceted normals/geometry matter; changing a smooth sphere's tint does not make a diamond.

**Inputs:** `_BodyColor` Color, `_Absorption` nonnegative Vector3, `_Roughness` [0,1], `_InternalMap` linear pattern/mask, `_Dispersion` >=0 screen-offset scale and optional crack/bubble textures. Suggested artistic roughness 0.08 and dispersion 0.002 UV are starts, not optical measurements. Use transparent/refraction target or a clearly labeled opaque matcap approximation.

**Graph:** Normal World and View World → Reflection → environment sample; [Fresnel](../shader-techniques/fresnel-matcap.md) blends reflected color with transmitted/tinted background. A stable object-space internal noise/cubemap adds stylized inclusions. For fake internal facets use a second transformed local direction/normal lookup with a mask, not a claim of multi-bounce transport. Scene Color receives the supported screen UV/normal offset path.

**HLSL:** supported reflection/refraction sampling and `exp(-absorption*pathLength)` for attenuation; optionally sample background at three small RGB offsets for simulated dispersion. This approximation cannot recover offscreen rays, multiple total internal reflections or a real spectral caustic. Realistic faceted gems need exit geometry/ray tracing/precomputed transport beyond a single scene-color sample.

**Variations:** ruby/sapphire/emerald select absorption spectra approximated by RGB and appropriate cut; diamond emphasizes low body absorption, reflections and dispersion; crystal may add internal fracture planes; ice combines tinted transmission, cracks, bubbles and rough/frosted regions. Fake internal reflections use cubemap/parallax layers anchored to the object. [Parallax](../shader-techniques/parallax.md), [iridescence](iridescence.md).

Low route: opaque reflective/matcap crystal with painted interiors; richer: supported transparent volume/thickness or authored multi-layer interior. Animate magic/emission separately from the material optical properties. Multiple transparent shells need explicit sorting/depth ownership.

Check silhouette facets, front/back interfaces, rotated environment, high/low exposure, screen edges and a bright object behind. A milky gem may be excessive roughness/absorption rather than a bad hue. Interior patterns sliding with the camera indicate the wrong basis. [Existing correctness](../shaders/shader-correctness.md).

Sources: [Filament materials](https://google.github.io/filament/main/materials.html), [refraction technique](../shader-techniques/reflection-refraction.md).
