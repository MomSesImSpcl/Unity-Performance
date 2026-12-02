# Animation Rigging and Timeline

Open when: adding IK or constraints with Animation Rigging, or building a Timeline cutscene or scripted sequence. Cameras, Recorder, FBX export: [Cinemachine, Recorder, FBX Exporter](animation-cameras-recorder.md).

Constraint cost and order: [Animator cost](../animation/animator-cost.md). Signals instead of playhead polling: [Animator binding](../animation/animator-binding.md).

## Animation Rigging

- Package Animation Rigging (plus its samples). Works with Generic, Humanoid and in Timeline.
- Select the character root: Animation Rigging > Rig Setup adds `Animator`, `RigBuilder` and a child `Rig 1` (`Rig`). Bone Renderer Setup only visualizes bones.
- Constraints go on children of the Rig object (Component > Animation Rigging). Two Bone IK: Tip = hand or foot, then ⋮ > Auto Setup from Tip Transform creates Target (hand/foot) and Hint (elbow/knee).
- Each constraint and each Rig has a weight 0..1 (position and rotation weights separately); drive `rig.weight` or `constraint.weight` at runtime.
- Multi-Aim (head look-at): local space, set Aim Axis and Up Axis to the bone's real axes, World Up Type Scene Up, limits such as -90..90.
- Multi-Referential: switch the foot pivot (heel, ball, toe).
- IK takes the body part over; Override Transform adds offsets on top of the playing clip (target as child of the bone, Constrained Object = bone, Override Source = target).
- Foot IK / sitting: hip constraint above the leg Two Bone IK constraints, hints for the knees.
- Several Rigs: Rig Setup again; each is listed in the Rig Builder and solved independently.
- Constraints added from code: call `rigBuilder.Build()` afterwards.

## Timeline setup

- Empty GameObject (e.g. TimelineHolder), Window > Sequencing > Timeline, Create: makes a `TimelineAsset` plus a `PlayableDirector` (Play On Awake, Wrap Mode, bindings). Asset settings: frame rate (60 default), duration mode.
- Drag a scene object onto a track's slot to bind it. Code: `director.SetGenericBinding(track, obj)`, `director.Play()`, `director.stopped += OnDone`.
- Gameplay start: a trigger collider whose `OnTriggerEnter` calls `Play()`.

## Animation tracks

- Drag clips onto an Animation Track. Character jumps to the world origin: parent it under an empty at the wanted spot (p76-77).
- Clip: pre/post extrapolation (Hold by default), Ease In/Out, overlap two clips to blend (blend curve Manual for custom easing), Speed Multiplier, Match Offsets to Previous Clip so consecutive clips don't snap back.
- ⋮ > Add Override Track with an Avatar Mask layers a second clip; the lowest override wins on shared bones. Record on a track keys an infinite clip; Convert to Clip Track; double-click opens it in the Animation window.
- Humanoid can't be FK-keyed: key the Rig targets on override tracks, after an initial transform key on the Rig Builder object.

## Other tracks

- Activation: object active during the clip.
- Audio: no AudioSource bound = 2D; bind one for 3D; ease and volume per clip.
- Control: particles or nested timelines (master timeline driving sub-timelines); post-playback Active, Inactive or Revert.
- Playable: custom `PlayableAsset` + `PlayableBehaviour`.
- Signal: Signal Asset + Signal Emitter marker + `SignalReceiver` on the bound object mapping each asset to a public method.
- Track Groups fold tracks. The Sequences package splits big cinematics and loads scenes per sequence.
