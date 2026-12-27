# Animator cost

## Update only when visible

- Set `Animator.cullingMode` to `AnimatorCullingMode.CullUpdateTransforms` (keeps the state machine and root motion running, skips writing transforms while no renderer is visible) or `CullCompletely` (stops everything, root motion included, while invisible). The legacy `Animation` component's equivalent is `AnimationCullingType.BasedOnRenderers`. `AlwaysAnimate` only for characters whose pose matters off-screen (cameras attached to bones, gameplay read from bone positions). Pick the most aggressive mode that still preserves gameplay behavior.
- Set `SkinnedMeshRenderer.updateWhenOffscreen = false` (the default): with it on, Unity keeps skinning the mesh to recompute its bounds even when nothing sees it.

## Rigs

- **Generic over humanoid rigs.** Humanoid rigs compute inverse kinematics and animation retargeting every frame, even when unused, and cost 30–50% more CPU than the equivalent generic rig. Use humanoid only when you need retargeting or its built-in IK.
- Humanoid animation that you keep: add an **Avatar Mask** that removes IK goals and finger animation you don't need. Humanoid **Translate DoF** adds a retargeting step: enable it only when clips animate bone translations.
- Generic rigs: root motion costs more than no root motion. If the clips don't use root motion, don't specify a root bone.
- Keep the bone weight count (bones per vertex) as low as the look allows.

## Curves

- **Avoid scale curves**: animating scale is more expensive than translation and rotation. Constant curves (the same value for the whole clip) are optimized and cheaper than normal curves, and are not written each frame when equal to the scene's default value, so a constant scale curve is fine.

## Constraints and rigging

- Component-based constraints on deep hierarchies (characters with complex skeletons) perform poorly; avoid them there.
- Every Animation Rigging constraint adds overhead. On humanoid models, prefer the built-in IK pass of the Humanoid rig over rigging constraints.

## Crowds

For many duplicates playing fixed animations (crowds), skip the Animator and bake the animation: vertex texture animation (positions plus normal and tangent buffers baked into textures), or baked bone matrices with manual skinning in a vertex shader. Both move the per-character skinning cost from the CPU to the GPU.

## Single values and UI

The Animator is built for blending skeletal animation: it uses temporary blend buffers and copies sampled curve data. Don't use it to animate single values such as a UI element's alpha. Use easing functions or a tween library, which write only while animating; for UI this is already a rule in the [rebuild trigger inventory](../coding/ugui.md#what-rebuilds-a-canvas) (Animator attached to UI). Parameter names: hash them once, see [B9](../coding/unity-api-calls.md#animator-parameters-shader-properties-and-materials).

## Rigging order and clip reuse

- Animation Rigging evaluates constraints in hierarchy order: place a hip constraint above the foot IK constraints, or the feet solve before the hips move. Each Rig in the Rig Builder is solved independently; split into several Rigs only when their constraints don't depend on each other.
- Reuse a clip at Speed −1 in a blend tree (walk backwards from walk forwards) instead of importing a second clip.
- Blender FBX export: Only Deform Bones on, Add Leaf Bones off, so control and leaf bones don't become extra transforms to animate.
- Alembic (`.abc`) stores vertex positions per frame; files easily exceed 1 GB. Cutscenes only, not gameplay.
