# Many-light scene patterns

Use [the budget/scheduler](many-lights.md); each pattern preserves different visual information. Unity 6.7, generally applicable across games.

| Scene | Candidate reduction and replacement | Quality check |
| --- | --- | --- |
| Streets/night cities | Spatial cells, emissive fixtures and baked static direct/indirect; nearby moving shadow lights only | Pools of light, moving silhouettes, reflective wet roads; source glow alone lights nothing |
| Large interiors/shops | Room/portal candidate sets and short ranges; lightmaps/APV for static shelves | Open doors, windows, long aisles and mirrors can expose adjacent rooms |
| Torches | Emissive flame/particles, baked bounce, a bounded flickering local light pool | Motion reads through color/intensity; source position and contact must remain consistent |
| Explosions/particle lights | Merge nearby emitters or choose significant particles; short-lived unshadowed flashes, prewarmed pool | Flash direction, range and overlap; cap simultaneous bursts independently of particle capacity |
| Vehicle headlights | Spots aligned to beams, cookies and reserved shadow slots | Road contact, occluders and specular response; a cookie cannot follow dynamic occlusion |
| Multiplayer carried lights | Priority for local/visible gameplay lights, distance tiers for others | Enemies, team signals and shadows must not pop when priorities swap |
| Procedural environments | Generate bounded light metadata with cells, reuse pools; pick bake/probe strategy before runtime generation | Runtime geometry doesn't inherit valid baked lighting automatically |

Static direct light may be baked while dynamic objects use probes and a small set of direct lights. Mixed modes still have runtime direct/specular/shadow work; don't count every Mixed light as free. For changing day/night, consider scenario/sky blending plus a main realtime sun; do not rebake or update every reflection probe every frame. [Probe cost](probe-performance.md), [reflections](reflection-performance.md).

Avoid replacing a critical shadow with a fade just because the light source is far from the camera: its cone can illuminate a nearby receiver. Test conservative light bounds against visible receiver regions. Portals and sectors must include leakage paths; false negatives are a correctness failure.

Verify representative crowded and empty views, worst-case overlap, concurrent bursts and state transitions. Judge diffuse, specular, silhouettes, volumetrics and static/dynamic consistency separately. A benchmark in an evenly spaced grid does not establish a safe budget for these scenes.

Sources: [Unity light/shadow optimization](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/shadows-in-urp/shadows-optimization), [approximations](lighting-approximations.md).
