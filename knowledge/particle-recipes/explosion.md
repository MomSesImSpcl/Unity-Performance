# Explosion, shockwave, debris and destruction dust

ID: fx.explosion. Family: destruction. Keywords: blast, ground slam, airburst, rubble, glass, wood splinters. [Conventions](reading-recipes.md); suggested 2 m stylized blast, camera 8 m. Assets: flash, flame/smoke sheets, streaks, ring and low-poly debris meshes.

Use the layer timeline in [composition](../particle-authoring/composition.md): Flash 0 s, Fireball 0 s, Ring 0.02 s, Debris 0.03 s, Smoke 0.12 s. Non-looping sibling systems, World space; root's local forward (+Z) on the contact normal for ground bursts ([Axes](../particle-authoring/axes-units-defaults.md)), Sphere for airbursts.

- Flash: 1 particle, 0.06 s, size 1–2 m, Flash alpha.
- Fireball: Sphere/Hemisphere burst 8, life 0.35–0.6 s, speed 1–3 m/s; rapid expansion then erosion, white → orange → dark red. Flame sheet/mesh supplies volume. Keep its [glow](../particle-authoring/urp-material-script.md) at 1: at 4 the overlapping cards rendered as a white blob; ring and sparks can take 4. Size of the visible fire against the damage radius: [Explosion](../game-feel-recipes/shooting-explosion.md#explosion-grenade-barrel-ground-slam).
- Ring: one ring mesh expanding to 4 m diameter over 0.3 s, late fade; [shockwave](../particle-techniques/bursts-shockwaves.md).
- Sparks: burst 16, life 0.2–0.7 s, speed 3–7 m/s, gravity, small stretched billboards.
- Debris: burst 6 low-vertex meshes, life 0.6–1.5 s, speed 2–5 m/s, gravity and sparse collision; randomized 3D spin. Use appropriate rock/wood/glass silhouettes, not an identical cube for all surfaces.
- Smoke: burst 6 irregular puffs, life 1–2.5 s, slow rise, PuffSize/Fade, dark → grey. Dust-only collapse omits fire and spreads layered surface-colored puffs.

Gameplay triggers position/normal/scale once; camera/audio optional and independently capped. Return only after delayed smoke and trails finish. Minimal: flash + puff; low: add ring/sparks; high: richer sheets/selected light/refraction. Profile peak concurrent blasts, not one preview. Weak blast → align contact and rapid growth; overbright blur → reduce halo, maintain dark aftermath. [Quality](../particle-authoring/quality.md).

Sources: [explosion breakdown](https://danielilett.com/2022-03-05-tut5-23-botw-bomb/), [Emission](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysEmissionModule.html).
