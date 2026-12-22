## URP shadow cost

Casters, cull distances and reflection probes: [Cameras, lights and shadows](cameras-lights-shadows.md). Shadowmask limits: [Lighting and lightmaps](lighting-lightmaps.md). Setup steps: [Lighting setup](../authoring/lighting-setup.md).

- **[URP]** **Main light shadows**: set Max Distance to what the player actually sees (a larger value spreads the shadow map too thin); 1 cascade for small scenes, 2–3 when Max Distance is large; end the last cascade at the last shadow caster. Cost grows with casters inside the distance, visible receivers, cascade count (each extra cascade adds shadow-pass draw calls) and soft-shadow filtering; Unity 6 adds Soft Shadows Quality Low/Medium/High.
- **[URP]** **Additional light shadows**: only Per Pixel additional lights cast shadows, additional directional lights never; a point light uses 6 maps. Atlas size = tier size ×1 for 1 map, ×2 for 2–4, ×4 for 5–16; maps that overflow the atlas all shrink and the console warns. **[mobile]** keep them off and suggest shadows with light cookies.
- **[URP]** **Soft Shadows** may cost significantly on tile-based GPUs (mobile, untethered XR): profile them there. A lower shadow resolution with Soft Shadows can stand in for a high resolution where the softer look fits.
- **Shadow-casting lights by distance**: turn realtime shadow-casting lights off from script (`Light.enabled`) when far from the camera, and fade `intensity` to hide the pop.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/shadows-in-urp/shadows-optimization, https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/shadows/shadow-realtime/shadow-cascades/performance, https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/light-limits-in-urp
