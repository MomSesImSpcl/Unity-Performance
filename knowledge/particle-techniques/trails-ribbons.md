# Trails, ribbons and directional stretching

Unity 6.7. Use Trail Renderer for a moving object's history, particle Trails for histories of many independent particles, a procedural ribbon for controlled weapon edges, VFX Graph strips for GPU ribbons. A Line Renderer is a current path, not automatically a history.

For a trail: define head motion, width envelope, tail lifetime, minimum distance and UV mode. World-space history should remain after the host moves. Fade width/alpha toward the tail and give the head a readable core. Clear history before teleport/reuse; let it drain before returning to pool. Trail Lifetime in the particle module multiplies particle lifetime; TrailRenderer.time is seconds.

For a slash: sample weapon base/tip over the active animation window. Connect successive pairs to quads with U along sweep, V across blade. Subdivide only enough to avoid visible corners at gameplay distance; zero-length samples need a safe fallback. At low frame rate, sample known animation poses when possible rather than hoping more vertices reconstruct missing motion.

For streak particles: Renderer Stretched Billboard aligns stretch with velocity; compare speed and length scales with a debug texture. Keep streak life short and fade before it becomes a stationary bright dash. Camera-speed scaling can make stationary particles stretch during camera motion; use it only deliberately.

Cost: sample density, number of histories, tail duration and lit normals multiply geometry. Use simpler material and larger vertex spacing for distant trails; preserve main direction/timing. [Lights/Trails](../particle-authoring/modules-lights-trails.md), [mesh construction](../particle-authoring/meshes.md), [VFX strips](../authoring/vfx-graph-techniques.md).

Sources: [Trails](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysTrailsModule.html), [Renderer](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysRendererModule.html), [slash discussion](https://realtimevfx.com/t/sword-slash-in-unity/11830).
