# Animator Controller and Animation window

Open when: building an Animator Controller (states, parameters, transitions, layers, Avatar Masks, blend trees), setting up root motion, keyframing clips, editing curves or adding Animation Events.

Cost, events, root motion and transition pitfalls: [Animator cost](../animation/animator-cost.md), [Animator binding](../animation/animator-binding.md). Hash parameter names: [B9](../coding/unity-api-calls.md#animator-parameters-shader-properties-and-materials).

## States and transitions

- Create > Animator Controller; the object needs an `Animator` with Controller (and Avatar). Dragging a clip onto an object in the Hierarchy creates both.
- Animator window (Window > Animation > Animator). Orange = default state. Right-click a state > Make Transition. A state with no path from the default state or Any State never plays.
- Parameters: Float, Int, Bool, Trigger; set with `SetFloat`/`SetBool`/`SetTrigger`. State Tag: `GetCurrentAnimatorStateInfo(0).IsTag("Motion")`.
- Transition: Conditions; Has Exit Time only when there is no condition; Transition Duration is the blend (drag its arrows).
- Any State with Can Transition To Self on re-enters the target every frame its condition holds: use a Trigger or turn it off.
- Editor script (`UnityEditor.Animations`): `AnimatorController.CreateAnimatorControllerAtPath`, `AddParameter`, `layers[0].stateMachine.AddState`, `state.motion`, `AddTransition(dst)`, `AddCondition(AnimatorConditionMode.If, 0, "Walking")`, `AddAnyStateTransition`.

## Layers and Avatar Masks

- Create > Avatar Mask. Humanoid: click body parts to exclude (red). Transform (generic): assign the Avatar, Import skeleton, tick the bones the layer drives.
- Layer gear: Mask, Weight, Blending (Override/Additive). Added layers start at weight 0; set it or call `SetLayerWeight(index, w)`. E.g. lower body walk, upper body shoot.

## Blend trees

- Right-click > Create State > From New Blend Tree, double-click to enter. 1D: one Float; 2D: two (X, Y).
- Untick Automate Thresholds to set them (-1 back, 0 idle, 1 forward). Smooth input: `SetFloat(id, v, dampTime, Time.deltaTime)`.

## Root motion

Apply Root Motion on the `Animator`; Bake Into Pose rules in [Animator binding](../animation/animator-binding.md). To move a `CharacterController` or `Rigidbody` yourself, implement `OnAnimatorMove` and apply `animator.deltaPosition` / `deltaRotation`.

## Animation window keyframing

- Window > Animation > Animation. Clip dropdown > Create New Clip. FBX clips are read-only: duplicate (Ctrl+D) and put the copy in the state's Motion field.
- Record (red): every Scene/Inspector change becomes a key. Preview: nothing is keyed until you add keys (right-click property > Add Key, or Add Keyframe; Filter by selection limits it to selected objects) (p47).
- Hold a pose: same value keyed at two times.
- Dopesheet or Curves (bottom). Default tangents Clamped Auto (ease in/out); right-click > Both Tangents > Linear removes easing. Curves view: Enter on selected keys types exact time/value.
- Keys any property: transform, material values, light intensity, camera FOV, enabled flags, script float/int/enum/bool/vector fields.
- Editor script: `AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, typeof(Transform), "m_LocalPosition.x"), curve)`. `AnimationClip.SetCurve` at runtime works only on legacy clips.

## Animation Events

Event button at the playhead, then pick the function in the Inspector. One parameter max (float, int, string, object or `AnimationEvent`). Script: `AnimationUtility.SetAnimationEvents(clip, events)`.
