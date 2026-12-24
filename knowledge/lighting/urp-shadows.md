## URP shadow cost

Casters, cull distances and reflection probes: [Cameras, lights and shadows](cameras-lights-shadows.md). Shadowmask limits: [Lighting and lightmaps](lighting-lightmaps.md). Setup steps: [Lighting setup](../authoring/lighting-setup.md).

- **[URP]** **Main light shadows**: set Max Distance to what the player actually sees (a larger value spreads the shadow map too thin); 1 cascade for small scenes, 2–3 when Max Distance is large; end the last cascade at the last shadow caster. Cost grows with casters inside the distance, visible receivers, cascade count (each extra cascade adds shadow-pass draw calls) and soft-shadow filtering; Unity 6 adds Soft Shadows Quality Low/Medium/High.
- **[URP]** **Additional light shadows**: Forward needs Per Pixel additional lights for shadows; clustered paths ignore that mode setting. Additional directional lights never cast shadow maps; a point uses 6 slices. Equal-tier grid estimates don't describe mixed requests: the allocator can scale slices or drop a light when minimum resolution/slice limits are reached. Inspect actual allocations; [atlas rules](shadow-atlas.md). On mobile, compare a small shadow budget against cookies/approximations on device rather than assuming a universal ban.
- **[URP]** **Soft Shadows** may cost significantly on tile-based GPUs (mobile, untethered XR): profile them there. A lower shadow resolution with Soft Shadows can stand in for a high resolution where the softer look fits.
- **Shadow-casting lights by distance**: turn realtime shadow-casting lights off from script (`Light.enabled`) when far from the camera, and fade `intensity` to hide the pop.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/shadows-in-urp/shadows-optimization, https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/shadows/shadow-realtime/shadow-cascades/performance, https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/light-limits-in-urp

For measured bottlenecks: [cascades](shadow-cascades.md), [casters](shadow-casters.md), [filtering](shadow-filtering-pcf.md), [caching scope](shadow-caching.md), [diagnosis](lighting-profiling.md).
