# Event envelopes, overlap and owned resources

Unity 6.7. Separate effect state from the visual formula. One owner resolves requests for a player/camera; profiles/materials do not provide gameplay arbitration on their own.

**Envelope:** event age → attack/hold/release → bounded strength. For attack duration a>0 use smoothstep(0,a,age); release uses `1-smoothstep(start,end,age)` with start<end. Zero durations need explicit immediate transitions. A pulse `sin(pi*saturate(age/duration))` returns neutral at both ends. Use a monotonic bounded event clock and choose scaled versus unscaled time deliberately.

**Overlap policy:** decide per effect: refresh duration, strongest wins, additive with clamp, or priority winner. A new poison effect should not be erased when an older damage coroutine restores a captured profile snapshot. Keep separate state channels for environment/base/feedback and combine them once. For a handful of event types, a small fixed set/state machine suffices; no generic effect framework is implied.

**Borrowed state:** record the exact original parameter value and overrideState; restore on normal completion, cancellation, disable, scene unload and pooled reuse. Only restore what the owner changed. For dedicated feedback Volumes, set weight to exact zero and clear event state instead of altering the base look. [Runtime setup](runtime-volumes.md).

**Ownership table:** own runtime-created profiles/components/materials/RenderTextures/RTHandles; release them at teardown or replacement. A profile holds component ScriptableObjects; destroy only components created/cloned for that owned profile. Shared assets/default profiles belong to the project. Detach references before destruction and avoid leaving disabled camera histories cached forever. [Temporal resources](temporal-history.md).

Renderer feature Create can run repeatedly in the Editor; material/pass setup must be idempotent and Dispose null-safe. Cache property IDs and stable references; when pass recording defers execution, capture parameter values in pass data or a distinct property block rather than reading a later-mutated Volume/material. [Renderer/Volume integration](renderer-volume.md).

**Animation examples:** damage short attack/release; low-health sustained value driven by a smoothed health fraction; underwater blend from camera-water membership; pause-menu blur often freezes a capture, so its timeline must progress independently of game time. Frame history and actual gameplay rewind are separate state.

Verify repeat trigger, overlapping requests, interrupted fade, pause/unpause, pooled reuse, multiple cameras, domain reload settings and resource recreation. Test neutral output after cleanup, not just that the object disappeared from the Inspector. [Accessibility](accessibility.md), [existing resource rules](../shaders/shader-correctness.md).

Sources: core 17.7 Volume/VolumeProfile; [existing custom-pass lifecycle](../post-processing/custom-postfx-render-graph.md).
