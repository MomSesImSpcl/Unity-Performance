# Animator binding and hierarchies

## Rebinding churn

Binding (resolving which transforms and properties each curve drives) is one of the most expensive operations in the animation system. These runtime actions trigger a rebind; don't do them frequently:

- adding clips to an Animator or Animation at runtime (prefer an AnimatorController that already holds every state, or an `AnimatorOverrideController` assigned once at spawn)
- adding or removing GameObjects or components inside an animated hierarchy
- enabling or disabling animated objects, or toggling `animator.enabled` (see [B19](../unity-api/antipatterns-b18-b20.md) for `Rebind()` used as a reset)

Pooled animated characters: configure every component in the prefab, and reset the pose with `Play(stateHash, layer, 0f)` instead of re-enabling the Animator.

## Separate animated hierarchies

Animated hierarchies must not share a common parent, unless that parent is the scene root. The animation system writes its results back to transforms in parallel per root hierarchy; siblings under one shared parent cause threading conflicts with significant performance penalties. Put each character or animated prop under its own root (see also flat hierarchies in [Code hygiene](../unity-api/code-hygiene.md)).
