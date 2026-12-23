# SRA-13: Terrain layers, snow, wetness and footprints

Follow [conventions](conventions.md). Use Unity 6.7 Terrain Shader Graph/component workflow for actual Terrain; an arbitrary mesh triplanar shader does not inherit terrain painting, holes, basemap/add-pass or instancing integration. Mesh landscapes can use ordinary Lit/triplanar material layers.

**Assets/controls:** albedo/normal/height/roughness sets, linear splat/coverage masks, `_SnowAmount`/`_Wetness` [0,1], `_SnowLine` world height, `_SlopeThreshold` [-1,1], stable world scale and an optional interaction RenderTexture. Artistic start: snow slope threshold 0.6 against world-up; tune with noise and landform.

**Graph:** select the Terrain target/sample components → sample layer data/control weights → optional [height weight normalization](../shader-techniques/masks.md) → blend color/roughness and correctly reoriented normals. Snow mask: world Normal dot world-up → smooth threshold; multiply altitude/weather/noise masks → Lerp base and snow. Wetness darkens/modifies roughness by an authored rule; puddles use a low-height/coverage mask and chosen reflection/transparent integration.

**HLSL:** `snow=smoothstep(lo,hi,dot(normalWS,up))*altitudeMask*weather`; blend supported Lit surface inputs. Ice accumulation can add a smoother translucent/coat-like layer with explicit model limits. Use target/package terrain integration for true Terrain rather than copying one visible pass. Keep holes/clipping consistent across depth/shadow paths.

**Dynamic footprint:** map world XZ into a persistent [interaction field](../shader-techniques/interaction-fields.md); stamp height/coverage on event, optionally recover/decay, sample for displacement/normal/color. Bounds and physics remain separate. Snow accumulation needs persistent state if it should remember history; a global amount slider only blends appearances.

**Variations:** sand ripples/dust use different material sets/airborne particles; mud includes wetness and tracks; rain includes normal ripples/streak particles; weather transitions interpolate shared state consistently across terrain, vegetation, water and sky. Exposed snow on steep cliffs may need a world layer/projector rather than the same tangent UV.

Low route: texture-weight blend; richer: height blend, slope/altitude masks and persistent deformation. Test all-zero/control endpoints, painted borders, terrain holes, far basemap, tiles, shadows, field boundaries and weather reset. Gray seams can mean different layer normalization or projection origins. [Existing terrain setup](../authoring/level-terrain.md).

Sources: [Terrain Shader Graph](https://docs.unity.com/en-us/engine/6000.7/manual/creating-environments/script-terrain/terrain-shader-graph), [triplanar](../shader-techniques/mapping.md).
