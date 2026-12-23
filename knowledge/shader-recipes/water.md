# SRA-10: Oceans, lakes, rivers and waterfalls

Follow [conventions](conventions.md). Transparent/opaque stylized or physical water target; mesh resolution, world scale, reflection/background/depth sources and passes must be explicit. Unity's Production Ready Water is a versioned starting study, not a universal ocean solver.

**Controls:** `_ShallowColor`/`_DeepColor`, `_Absorption` >=0 inverse length, `_WaveAmplitude` meters, `_WaveLength` >0 meters, `_FlowSpeed` world/UV units per second, `_FoamWidth` >0 eye-distance units, normal/flow/foam textures. Artistic start: wavelength 4 m, amplitude 0.1 m for a modest lake wave; scene scale changes the choice.

**Graph:** world XZ → two independently scrolling/flowing normal samples → Normal Blend → water Normal. [Depth interval](../shader-techniques/depth.md) → depth tint/absorption and `1-saturate(interval/FoamWidth)` shoreline mask. Noise/foam texture breaks the band; mix foam color/roughness. Fresnel/reflection and [screen refraction](../shader-techniques/reflection-refraction.md) use the selected pipeline contract. Add world-wave displacement into Vertex Position with corrected normals.

**HLSL:** simple wave `height=A*sin(dot(worldXZ,direction)*2*pi/wavelength+phase)` with analytic slopes; sum bounded waves, displace shared passes and update normals/bounds. For a Gerstner model include horizontal displacement and its derivatives/steepness limits. Absorption `exp(-coefficient*interval)` uses matching units. Shore contact is not crest foam: derive wave foam from slope/compression or an authored/simulated mask.

**Variations:** ocean uses multiple scales/LOD or a dedicated ocean system; lake gentler waves; rivers/streams use authored flow fields and shoreline control; waterfall uses vertical mesh UV flow, foam and separate splash particles. Stylized water uses bands/ramps and designed highlights; realistic water needs environment/refraction/lighting and an appropriate model. Ripples can be event-driven [interaction fields](../shader-techniques/interaction-fields.md).

Low route: opaque tinted surface with scrolling normals; richer: reflection, absorption, foam, displacement and supported water system. Transparent waves need matching depth/sort decisions; shader displacement does not update buoyancy automatically. Underwater is [separate camera treatment](underwater-caustics.md).

Verify shallow/deep geometry, shore contact, wave normals/shadows, flow reset, camera below/above, screen edges and moving camera. No depth means shoreline foam cannot infer the shore. [Existing water/performance context](../authoring/shaders-water-refraction.md).

Sources: [17.7 water samples](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-Production-Ready-Water.html), [Catlike flow](https://catlikecoding.com/unity/tutorials/flow/).
