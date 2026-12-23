# PPA-09: Damage, low health, blood and healing feedback

Follow [conventions](conventions.md). Goal: communicate health/impact without hiding threats/UI. Inputs: player-local health/event direction, camera basis, optional blood mask; no depth needed for a simple overlay. Prefer a dedicated Volume/UI overlay when built-in vignette/tint suffices.

**Controls:** `_Damage` [0,1], `_LowHealth` [0,1], `_Direction` screen Vector2, `_EdgeWidth`, `_Tint`, `_BloodMask`, attack/hold/release seconds. Artistic start: 0.03 s attack, 0.15 s release, modest edge strength 0.2; not a universal feedback or accessibility threshold.

**Graph:** aspect-correct centered screen distance → soft outer vignette; normalized direction dot radial direction → directional sector with guarded center; multiply event envelope → controlled color/mask blend. HLSL same masked Lerp/add with original alpha. A world attacker direction must be projected into the current camera/view basis; reject behind/undefined cases or choose a separate indicator.

Low health is sustained from a smoothed health fraction; damage is a short pulse; blood is an authored edge mask with a decay/clear policy; healing can be a restrained edge tint/pulse plus a redundant UI indicator. Do not encode poison/burning/healing only as hue. [Status recipe](gameplay-status.md).

Use unscaled time if hit stop/pause should not freeze a flash indefinitely. Resolve overlap once (strongest/refresh/add-clamp by design), rather than multiple coroutines restoring old profile values. Separate environment/base look from feedback. [Volume runtime](../post-processing-authoring/runtime-volumes.md), [lifetime](../post-processing-authoring/effect-lifecycles.md).

Low route: vignette/color overlay; richer: directional/blood masks and short masked distortion. Keep center, enemies, reticles and text legible. User settings can reduce flash/motion while retaining icon/direction cues.

Verify health endpoints, repeat/overlap, attacker around/behind camera, camera rotation, split-screen isolation, pause/cancel and clean reset. Effect persisting after respawn suggests pooled/lifetime state, not the vignette formula. An entire image tinted red suggests missing edge/direction mask. [Existing per-pixel guidance](../post-processing/per-pixel-effects.md), [accessibility](../post-processing-authoring/accessibility.md).

Sources: [6.7 Vignette](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list/vignette), [mask/envelope blocks](../post-processing-authoring/masks-inputs.md).
