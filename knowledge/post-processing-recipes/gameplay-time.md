# PPA-11: Slow motion, time stop, rewind and focus state

Follow [conventions](conventions.md). Goal: communicate a gameplay time/perception change. Inputs: actual gameplay state, chosen scaled/unscaled clock, optional selected-object mask and owned scene/history capture. A post image cannot rewind simulation or freeze physics.

**Controls:** `_StateBlend` [0,1], `_Saturation`, `_EdgeStrength`, `_PulseRadius`, `_Retention`, attack/hold/release seconds. Artistic start: a brief desaturation/edge pulse with readable center; no mandatory full-screen blur/flash. Keep UI that communicates time state clear.

**Graph:** source → modest grade/edge-mask branch → Lerp by StateBlend; optional stable world/screen scan mask establishes the onset. HLSL uses the same [color](../post-processing-authoring/color-math.md)/[mask](../post-processing-authoring/masks-inputs.md) blocks. Slow-motion/adrenaline can add a limited peripheral tint or [speed cue](speed-impact.md); it need not add motion blur that hides action.

**Time stop:** freeze selected visual/camera state or use a saved image only when that matches product intent. Camera movement through a frozen world requires actual frozen geometry/state; panning a screenshot is not equivalent. **Rewind:** gameplay owns prior transforms/actions; visual echoes/reversed grade/scan cue merely indicate it. History-based image playback also needs explicit bounded storage, seek/reset and per-camera ownership.

**Focus/target acquisition:** selective desaturation outside an object mask, restrained outline/tint on intended targets and optional tunnel mask. Semantic classification needs explicit data; color alone cannot identify enemies. [Vision](vision.md), [selection](selection-occlusion.md).

Runtime state transitions own input/time changes separately from visual weight. Choose unscaled time so an onset/recovery can continue at timeScale=0; record/cancel cleanly and don't restore an old time/profile snapshot over a newer owner. [Effect policy](../post-processing-authoring/effect-lifecycles.md), [temporal resources](../post-processing-authoring/temporal-history.md).

Low route: dedicated numeric grade/vignette; richer: selected masks, scene-state-aware echoes and explicit captured-history playback. Verify pause, nested hit stop/slow motion, rapid cancel/retrigger, camera motion, UI timers, scene load and player isolation. Stuck tint/history after resume is usually ownership/reset, not the color formula. [Accessibility](../post-processing-authoring/accessibility.md), [existing temporal guidance](../post-processing/temporal-aa-upscaling.md).

Sources: [6.7 Volumes](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/volumes-landing-page/volumes), [temporal-art recipe](temporal-art.md).
