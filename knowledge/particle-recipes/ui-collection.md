# Coins, gems and XP travelling to a UI counter

ID: fx.ui-collection. Family: UI/rewards. Keywords: coin burst, pickup attraction, reward counter, gem collection. [Conventions](reading-recipes.md); suggested 8–12 decorative coins, 0.6–1 s travel, reference-resolution Canvas. Assets: project-owned coin/gem sprites, optional star. Prefer pooled UI Images for a few exact target trajectories.

Ordinary ParticleSystemRenderer does not integrate with Overlay Canvas sorting, layout or masks. Choices: pooled RectTransform Images, a compatible particle-to-Canvas adapter, or camera/world particles composited intentionally with Screen Space Camera/World Space Canvas. The inspected ParticleEffectForUGUI renderer bakes particle/trail meshes into CanvasRenderer through MaskableGraphic; this has mesh-bake/UI cost and is not built-in renderer behavior. A ParticleSystem on a Screen Space - Camera canvas took less main-thread time; use the adapter for masks or sorting between elements ([measured](../coding/ugui-effects.md#particles-between-ui-elements)). Check its current license/version before adoption; do not add it silently.

Convert world pickup to screen using the correct world camera, then into target RectTransform local coordinates with `RectTransformUtility.ScreenPointToLocalPointInRectangle`; Overlay uses null UI camera, camera canvases use their event/render camera. Keep endpoints/control points in one common coordinate space. Handle resolution/layout/safe-area changes and destroyed targets.

Suggested timeline: 0–0.15 s radial burst 20–50 logical pixels; stagger starts 0–0.15 s; travel 0.45–0.7 s along quadratic Bezier `p=(1-t)^2*p0+2*(1-t)*t*c+t^2*p1`, eased toward counter; shrink slightly near arrival. One small target pulse on clustered completion, not a flash per coin every frame.

Gameplay credits the actual reward once. Decorative coin count need not equal currency amount; cancellation, skip and target destruction must still finish/release each pooled visual once. Cache arrays/references; no per-frame LINQ/material instantiation. Minimal/low: 3–5 Images; high: richer art/trails with explicit Canvas rebuild budget. Masking/sorting problems → debug Canvas hierarchy/camera before particle sort mode. [Lifecycle](../particle-authoring/lifecycle.md), [quality](../particle-authoring/quality.md).

Sources: [ParticleEffectForUGUI](https://github.com/mob-sakai/ParticleEffectForUGUI), [screen conversion](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/RectTransformUtility.ScreenPointToLocalPointInRectangle.html).
