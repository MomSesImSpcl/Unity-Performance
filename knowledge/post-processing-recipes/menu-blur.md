# PPA-21: Pause background, frosted panels and sharp UI

Follow [conventions](conventions.md). Goal: soften/dim the intended world background while preserving menu/text clarity. Choose static frozen capture, live whole-world blur or panel-local backdrop filtering. [Camera/UI ownership](../post-processing-authoring/camera-ui.md).

**Static pause:** capture the world at the intended stage before menu UI, blur into owned output, display behind sharp UI and reuse until the background should change. Moving world/camera content requires recapture/live processing. Keep source/destination separate; avoid a camera capturing the UI texture displaying its own previous output.

**Live blur:** current world color → normalized separable/pyramid filter → optional desaturation/dim/tint → composite behind UI. Graph/HLSL sampling uses actual input texel dimensions and [existing filter algorithms](../post-processing/downsample-upsample-filters.md). Blur radius has a declared output/source pixel scale; downsample changes it.

**Panel/frosted glass:** screen-correct background sample/blur → panel mask + tint + optional subtle noise/highlight; sharp text later. Element-local UV is for shape, screen/viewport UV for background correspondence. Overlay Canvas Scene Color is not a guaranteed image of all UI behind the panel. UI Toolkit supported backdrop/filter workflows have their own composition/lifetime; [existing UI filters](../ui/ui-toolkit-filters-materials.md).

**Controls:** `_RadiusPixels` >=0, `_BlurBlend`/`_Dim` [0,1], `_Saturation`, `_GlassTint`, panel radius/shape and `_Progress`. Artistic start: radius 4–8 output pixels, dim 0.2–0.4; test readability/resolution. Background desaturation and animated gradient overlays are independent color layers. Selective bloom/UI glow needs an owned emission/mask path when brightness alone is insufficient.

Runtime owns captures/filtered outputs, validity on resize/camera changes, and open/close/retrigger animation. Use unscaled time while paused. Don't release a texture while the UI still references it; don't keep a hidden live backdrop renderer indefinitely by accident. [Resource lifecycle](../post-processing-authoring/effect-lifecycles.md).

Low: dim/soft authored background or one frozen capture; richer: live blur with correct panel masks and independent layers. Verify world/transparency/UI membership, two overlapping panels, resize/DPI, open-close-cancel, scene load and text at gameplay size. Self-feedback indicates wrong capture order; blur on text indicates it entered the source. [Existing background/UI guidance](../post-processing/blur-backgrounds-ui.md).

Sources: [existing capture setup](../authoring/cameras-stacking-capture.md), [6.7 camera stack](https://docs.unity.com/en-us/engine/6000.7/manual/cameras/urp/multiple/camera-stacking-concepts).
