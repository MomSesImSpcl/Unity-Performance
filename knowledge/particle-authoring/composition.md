# Compose and time effects

Guidance: begin with the gameplay event and readable silhouette, then add detail. Draw a timeline for anticipation, release, contact and dissipation. Record which clock drives it: gameplay scaled time, UI unscaled time, animation or Timeline. A flash that starts after the hit feels disconnected even with more particles.

Example blockout, **suggested**, 2 m stylized explosion viewed from 8 m, one world unit = 1 m:

| Layer / purpose | Start / emission | Lifetime / evolution |
| --- | --- | --- |
| Flash / contact | 0 s, 1 burst particle | 0.06 s, white to orange, alpha 1 to 0 |
| Fireball / volume | 0 s, 8 burst particles | 0.35–0.6 s, rapid growth, orange to dark red |
| Ring / scale | 0.02 s, 1 mesh | 0.3 s, diameter 0.2 to 4 m, fade late |
| Sparks / direction | 0 s, 16 burst particles | 0.2–0.7 s, ballistic streaks, fade tail |
| Debris / weight | 0.03 s, 6 meshes | 0.6–1.5 s, gravity, sparse collisions |
| Smoke / aftermath | 0.12 s, 6 puffs | 1–2.5 s, dark to grey, rise, expand, dissolve |

Use a root coordinator with children for layers, not a deep transform hierarchy. Emission burst times are system time; lifetime curves are each particle's normalized age. Start Delay shifts the whole system. Keep independently timed smoke from restarting when only the flash repeats.

Reserve the brightest value and sharpest contrast for the focal action. Secondary motion follows it with lower contrast; staggered tails suggest weight. An expanding ring describes area, directed streaks describe force, smoke explains aftermath. Remove layers that add neither information nor visual identity.

Feed all layers the same impact position/normal, scale and seed. Derive a stable tangent basis from the normal for surface effects. Use gameplay for hit authority; animation events or Timeline can request presentation without duplicating damage. Synchronize audio and optional camera feedback on the same event, with project accessibility settings. Test interrupted casts, repeated hits, pause and slow motion. [Replay](lifecycle.md), [curves](curves-gradients.md).

Sources: [VFX timing](https://www.vfxapprentice.com/blog/the-soul-of-effects-what-is-timing-in-vfx), [style guide](https://www.vfxapprentice.com/blog/creating-vfx-style-guides-for-games), [Main](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysMainModule.html).
