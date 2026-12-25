# Game feel: juice, feedback and designer levers

Open when: adding juice or feedback (hit effects, camera shake, sound variation, easing) or exposing feel values for designers to tune. Input setup: [Input System](input-system.md).

## Microinteractions

A microinteraction is a trigger (player input or a system event such as a death) plus its feedback. Start with the actions players repeat most. Recipe: time it right, keep the same cue for the same meaning (a flicker that means danger never means health), layer visuals, sound, haptics and a secondary reaction, add a little randomness, then playtest and watch reactions.

## Techniques

- **Randomization**: vary pitch, volume, scale, rotation and spawn offset so repeats don't look or sound identical: `Random.Range`, `Random.insideUnitCircle * radius`, `Random.rotation`. For weighted drops compare `Random.value` against cumulative weights. Audio Random Container (Unity 6) randomizes clips, pitch and volume without code.
- **Animation curves**: `[SerializeField] private AnimationCurve _accel = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);` then `_accel.Evaluate(t)` for acceleration, platform motion or UI pops. Save tuned curves as Presets to share.
- **Avoid linear motion**: ease instead of a plain `Lerp` over t; `Mathf.SmoothDamp` / `Vector3.SmoothDamp` for follow cameras and values chasing a target (never overshoots). A tween library for UI; Animator not for single values ([animator cost](../animation/animator-cost.md)).
- **Particles**: one-shot bursts (Emission burst, Looping and Play On Awake off) triggered with `Play()` or `Emit(count)` from a pooled object ([pooling](../coding/spawning.md), [particle cost](../vfx/particles-vfx.md)).
- **Post FX pulse**: a dedicated local or global Volume (vignette, chromatic aberration) whose `weight` you animate 0 to 1 to 0 on a hit; reading `Volume.profile` clones the profile, so animate `weight` instead ([post-processing cost](../rendering-engine/post-processing.md)).
- **Camera shake**: Cinemachine: `CinemachineImpulseSource` on the emitter, Impulse Listener extension on the Cinemachine camera, call `GenerateImpulse()` or `GenerateImpulseWithForce(force)`. Without Cinemachine, offset a child of the camera rig with decaying noise, never the transform gameplay moves.
- **Hit stop**: drop `Time.timeScale` for a few frames, then restore; UI and the restore timer use unscaled time.
- **Sound**: every important action gets a sound with slight variation; pair key audio cues with a visual one (accessibility). Mixer cost: [audio](../audio/audio.md).
- Offer options to reduce camera shake and flashing.

## Designer levers

- Expose tuning values as `[SerializeField] private` fields with `[Range(min, max)]`, `[Tooltip]` and `[Header]`; never public fields. Cross-field rules in `OnValidate` ([serialization](../coding/serialized-fields.md)).
- Group a feel profile (speeds, curves, shake strength, clip sets) in a ScriptableObject preset so designers swap "heavy" vs "snappy" assets; runtime code never writes to it ([ScriptableObjects](../coding/scriptableobjects.md#runtime-changes-and-the-editor-persistence-trap)).
- Play Mode edits to components are lost on exit (copy with Copy Component, or tune the SO asset, which keeps the change).
