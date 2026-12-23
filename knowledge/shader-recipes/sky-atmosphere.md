# SRA-15: Sky, atmosphere, fog and clouds

Follow [conventions](conventions.md). Choose skybox/background, fullscreen atmosphere or bounded volume; they require different passes/depth. Supported HDRP atmosphere/cloud/fog systems may be preferable to building replacements. URP does not acquire those systems by copying a shader.

**Controls:** `_Zenith`/`_Horizon` Color, `_SunDirection` normalized world vector, `_SunRadius` radians, `_CloudScale` world/angular units, `_Coverage` [0,1], `_FogDensity` >=0 inverse meters, `_Weather` [0,1] and bounded phase. Artistic starts: fog density 0.01 inverse meters and sun disk radius 0.005 rad; neither establishes physical atmosphere fidelity.

**Graph sky:** normalized world view ray → dot world-up → remap/ramp → horizon/zenith color; dot with sun direction → smooth disk threshold; add masked star/cloud layers. HLSL uses the same ray math; correct sky render order/depth/culling and no camera-translation parallax for infinitely distant layers. A sky cube's mesh UV is not a world view ray.

**Clouds/aurora:** low route samples a scrolling noise sheet in spherical/planar coordinates, thresholds coverage and softens edges. Aurora uses world/directional curtains with a height/flow ramp; stars use stable direction-cell seeds and filtered small disks; moon needs a directional disk/texture and deliberate phase lighting. Volumetric clouds/nebulae need bounded [ray integration](../shader-techniques/raymarching.md), extinction/light and step-size normalization. A noise alpha sheet is not a volumetric model.

**Fog:** reconstruct depth/world ray segment; `T=exp(-density*distance)` and mix radiance with a chosen fog color. Height fog integrates a height-varying density; a midpoint sample is an approximation. Real volumetric shafts need light/occlusion integration, not a screen gradient. Background/no-depth and transparent objects need explicit handling.

Runtime weather/day-night changes sky colors, sun/moon direction/intensity, cloud coverage, fog and surface wetness consistently. Keep star field anchored while rotating the intended celestial frame. Low: gradients/sheets; richer: physical sky/volumes and supported weather systems.

Check horizon seams/poles, camera translation, sun/moon alignment with actual lights, day/night endpoints, depthless sky, near-plane fog, moving clouds and both XR eyes. A swimming sky often uses position rather than direction; opacity changing with march steps means integration ignores ds. [Existing fullscreen integration](../shader-authoring/fullscreen.md).

Sources: [Book of Shaders noise](https://thebookofshaders.com/11/), [depth](../shader-techniques/depth.md), [volume tracing](../shader-techniques/raymarching.md).
