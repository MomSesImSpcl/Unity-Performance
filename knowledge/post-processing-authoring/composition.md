# Compose effects without losing their meaning

Unity 6.7. Record each layer's signal domain, input buffers, mask, blend operation, timing, owner and injection point. Effect names alone do not define a stack.

| Request | Decomposition |
| --- | --- |
| Low-health damage | Persistent health fraction vignette + short directional impact/tint envelope; protect center/semantic colors |
| Underwater | Camera-water membership + water-ray absorption/fog + subtle masked distortion + optional surface caustics/particles; UI intentionally later |
| Cozy scene | Warm scene lighting/materials + readable soft contrast + mild grade + restrained glow; no required aberration/blur |
| Shockwave | World event → screen/world center → expanding ring mask → UV displacement × decay; optional scene particles |
| Detective mode | Explicit object ID/selection mask + world/normal/depth information + selective palette/outline; visible/occluded policy |
| Paused menu | Owned world capture → normalized blur/desaturation/dim → sharp menu text; re-capture only when desired |

**Order:** source geometry/lighting first; scene-domain fog/distortion/emission treatment where appropriate; built-in grading/tonemapping at its pipeline stage; output/presentation UI afterward according to intent. Unity's built-in override list isn't a user-sortable pass chain. Custom feature order/event changes the sampled image. [Pipeline order](../post-processing/urp-post-pipeline.md), [camera/UI](camera-ui.md).

**Blending:** Lerp replaces a masked image region; Add accumulates a radiance/glow contribution; Multiply modulates. Premultiplied/straight coverage and alpha output need deliberate conventions. Do not sum several alpha masks and accidentally expose an entire rectangle. Share samples only when their spaces, timing, filtering and channel semantics agree.

**Visual hierarchy:** base grade establishes mood, feedback temporarily signals state, UI communicates stable information. Avoid simultaneous full-screen grain, colored fog, aberration and blur obscuring a clue/text just because each effect looks interesting alone. Make intensity controls preserve the information-bearing cue. [Accessibility](accessibility.md).

**Implementation:** one simple coherent pass can combine compatible per-pixel math; separate passes/resources when neighborhoods, temporal state, ordering or data sources differ. This is a semantic design decision; [existing architecture/performance](../post-processing/postfx-architecture.md) owns optimization choices. A pointwise LUT cannot encode spatial blur/history.

Develop with intermediate mask/input views, then inspect the combined scene at gameplay resolution. Verify neutral/active/full endpoints, overlapping events, scene transition/cut and resource cleanup. [Recipes](../post-processing-recipes/INDEX.md), [validation](validation.md).

Sources: [6.7 custom effects](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/with-volume), existing post-processing findings.
