# Diagnose motion, lifecycle, UI and culling

Unity 6.7. Reproduce with fixed seeds, then test motion, teleport, pause, low frame rate, pooling and the target Player separately. [Main](modules-main.md), [pooling](lifecycle.md).

| Symptom | Cause → diagnostic → correction / cost |
| --- | --- |
| Follows host incorrectly / stays behind | Inspect Simulation Space, Velocity Space, Custom transform and Trails World Space independently. Local for attached core, World for detached smoke; changing root parenting is not a universal fix |
| Trail stretches, connects instances, dies early | Inspect last pose/history, sampling distance, Die With Particles and lifetime multiplier. Clear before teleport, reset renderer history, allow tail drain. Denser sampling costs geometry |
| Sub-emitter silent | Check assigned child, enabled module, condition, parent lifetime/collision/trigger, probability and child's single burst. Prevent independent Play On Awake emission; [Sub Emitters](modules-sub-emitters.md) |
| Collision misses / no trigger callback | Check 2D/3D mode, layers, dynamic colliders, speed/radius, Send Collision Messages vs trigger Callback. Inspect cached contact list. Raise accuracy only for visible decorative needs; gameplay uses its own queries |
| Pops at camera edge / under scaling | Visualize bounds, include long-lived particles and shader displacement; check near plane, max particle size and culling mode. Record/pad VFX bounds, don't make them enormous |
| Never stops | Inspect looping children, repeat bursts, Ring Buffer, delayed/sub-emitter births, offscreen pause and trail tails. Stop all intended emitters; use one completion owner, not Duration-only timeout |
| Reuse changes / fails after replay | Compare reset state, stop actions, material instances, event subscriptions, seed and detached children. Clear and reset before moving/replaying; don't let Disable/Destroy bypass the pool |
| Frame-rate-dependent appearance | Compare scaled/unscaled time, simulation speed, force randomization, trail sampling, missed events and quality. Fixed-step previews aid diagnosis; they do not prove cross-platform determinism |
| UI behind elements / masks ignored | Identify Canvas mode and camera. Ordinary ParticleSystemRenderer is not a Canvas Graphic. Use camera compositing, a tested Canvas adapter or pooled UI Images; budget bake/rebuild/mask work |
| Pixel shimmer | Check camera snapping, point filtering, resolution/PPU, subpixel motion and mip/compression settings. Use discrete motion/frames intentionally, not universal texture settings for all styles |
| VFX Graph missing on device | Check compute/graphics API, renderer/output support, capacity cap, bounds, shader build errors and package version. Provide a compatible Shuriken/mesh fallback rather than silently dropping the effect |

Sources: [Main](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysMainModule.html), [Trails](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysTrailsModule.html), [UGUI particles](https://github.com/mob-sakai/ParticleEffectForUGUI), [VFX 17.7](https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.7/manual/index.html).
