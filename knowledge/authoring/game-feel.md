# Game feel tools in Unity: juice, feedback and designer levers

Open when: looking up which Unity feature does a feedback job (random variation, curves, bursts, a screen effect pulse, camera impulse), or exposing feel values for designers to tune. Whether an event needs feedback, which kind, how strong and when: [game feel](../game-feel/INDEX.md). Whole interactions: [recipes](../game-feel-recipes/INDEX.md). Input setup: [Input System](input-system.md).

## Microinteractions

A microinteraction is a trigger (player input or a system event such as a death) plus its feedback. Start with the actions players repeat most, and keep those small. Keep the same cue for the same meaning (a flicker that means danger never means health). One channel carries the message; add another only if it says something new: [feedback plan](../game-feel/feedback-plan.md).

## Techniques

- **Randomization**: vary pitch, volume, scale, rotation and spawn offset so repeats don't look or sound identical: `Random.Range`, `Random.insideUnitCircle * radius`, `Random.rotation`. For weighted drops compare `Random.value` against cumulative weights. Audio Random Container (Unity 6) randomizes clips, pitch and volume without code.
- **Animation curves**: `[SerializeField] private AnimationCurve _accel = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);` then `_accel.Evaluate(t)` for acceleration, platform motion or UI pops. Save tuned curves as Presets to share.
- **Ease what starts or stops in view**; constant speed is right for conveyors, projectiles and values that follow the finger or stick ([easing](../game-feel/easing.md)). `Mathf.SmoothDamp` / `Vector3.SmoothDamp` for follow cameras and values chasing a target (one value never overshoots; a vector with sideways speed swings out). A tween library for UI; Animator not for single values ([animator cost](../animation/animator-cost.md)).
- **Particles**: one-shot bursts (Emission burst, Looping and Play On Awake off) triggered with `Play()` or `Emit(count)` from a pooled object ([pooling](../coding/spawning.md), [particle cost](../vfx/particles-vfx.md)).
- **Post FX pulse**: a dedicated local or global Volume (vignette, chromatic aberration) whose `weight` you animate 0 to 1 to 0 on a hit; reading `Volume.profile` clones the profile, so animate `weight` instead ([post-processing cost](../rendering-engine/post-processing.md)).
- **Camera shake**: Cinemachine: `CinemachineImpulseSource` on the emitter, Impulse Listener extension on the Cinemachine camera, call `GenerateImpulse()` or `GenerateImpulseWithForce(force)`. Without Cinemachine, turn a child of the camera rig with decaying noise, never the transform gameplay moves. When and how strong: [camera](../game-feel/camera.md).
- **Hit stop**: one owner sets `Time.timeScale` from all active requests (stop, slow motion, pause); two scripts that each save, set and restore it unpause a paused game. UI and the timer use unscaled time. Never in multiplayer: [hit stop](../game-feel/hit-stop-time.md).
- **Sound**: actions the player must notice get a sound with slight variation; frequent ones a quiet one, or none. Pair key audio cues with a visual one (accessibility). What sounds when: [sound](../game-feel/sound.md); mixer cost: [audio](../audio/audio.md).
- Offer options to reduce camera shake and flashing: [options](../game-feel/comfort-options.md).

## Designer levers

- Expose tuning values as `[SerializeField] private` fields with `[Range(min, max)]`, `[EditorTooltip]` and `[EditorHeader]`; never public fields. Cross-field rules in `OnValidate` ([serialization](../coding/serialized-fields.md)).
- Group a feel profile (speeds, curves, shake strength, clip sets) in a ScriptableObject preset so designers swap "heavy" vs "snappy" assets; runtime code never writes to it ([ScriptableObjects](../coding/scriptableobjects.md#runtime-changes-and-the-editor-persistence-trap)).
- Play Mode edits to components are lost on exit (copy with Copy Component, or tune the SO asset, which keeps the change).
