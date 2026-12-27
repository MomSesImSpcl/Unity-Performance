# Animator binding and hierarchies

## Rebinding churn

Binding (resolving which transforms and properties each curve drives) is one of the most expensive operations in the animation system. These runtime actions trigger a rebind; don't do them frequently:

- adding clips to an Animator or Animation at runtime (prefer an AnimatorController that already holds every state, or an `AnimatorOverrideController` assigned once at spawn)
- adding or removing GameObjects or components inside an animated hierarchy
- enabling or disabling animated objects, or toggling `animator.enabled` (see [B19](../coding/state-machines.md#reset-an-animation-animator) for `Rebind()` used as a reset)

Pooled animated characters: configure every component in the prefab, and reset the pose with `Play(stateHash, layer, 0f)` instead of re-enabling the Animator.

## Separate animated hierarchies

Animated hierarchies must not share a common parent, unless that parent is the scene root. The animation system writes its results back to transforms in parallel per root hierarchy; siblings under one shared parent cause threading conflicts with significant performance penalties. Put each character or animated prop under its own root (see also flat hierarchies in [Code hygiene](../coding/unity-api-calls.md#transforms)).

## Ragdoll handoff

While the Animator drives the character, every bone `Rigidbody` is `isKinematic = true`. On death: disable the Animator first, then set `isKinematic = false` on the bones; switching straight from animation to physics gives erratic results. Re-enabling the Animator afterwards (a get-up) pays the rebind above, so pool or delay it, never per frame.

## Root motion and Rigidbody characters

- Use root motion only when foot contact matters (complex footwork, combos); otherwise in-place clips moved by code. A red loop-match indicator on import means motion is keyed into the clip.
- Root-motion clips need Apply Root Motion on the Animator, or the character snaps back to the origin when the clip loops.
- With a `Rigidbody`: Bake Into Pose on Root Transform Rotation and Root Transform Position (Y), not on Position (XZ). Gameplay jumps use `Rigidbody.AddForce`, not root-motion Y.
- Move `Rigidbody` characters in FixedUpdate with `Rigidbody.Move` (Unity: more efficient than `MovePosition` plus `MoveRotation` when both change) or forces, never by writing `transform`.

## Events and transitions

- Animation Event receivers are methods on a component of the Animator's GameObject. The function name is a string: a rename isn't caught by the compiler and only shows as a "has no receiver" error when the event fires. Add events to read-only FBX clips in the import settings' Animation tab, not by duplicating the clip (a duplicate can't change its animation type later).
- Cutscene sync (footsteps, effects): a Timeline Signal track calling the receiver, instead of polling the playhead.
- Input-driven transitions: Has Exit Time off, so they react immediately. An Any State transition can fire from every state: gate it with a trigger and give the target an explicit transition back.
