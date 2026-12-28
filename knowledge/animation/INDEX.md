# Animation

Animator CPU cost: culling, rigs, curves, constraints, crowds, rebinding, clips played by code. Open only the topics that match the task.

- [Animator cost](animator-cost.md): culling when invisible, generic vs humanoid rigs, Avatar Mask, scale curves, constraints, crowds, tweens for UI
- [Animator binding and hierarchies](animator-binding.md): rebinding churn, separate animated root hierarchies
- [Clips played by code](clips-by-code.md): which clip plays is decided in C#: CrossFadeInFixedTime, PlayableGraph, fades, one-shot over a loop, clips from data, speed, unscaled time, events
- [2D animation](2d-animation.md): 2D Animation package: Burst, bones, vertices, Bone Influence, sprite masks, frame-by-frame for small or numerous objects
- [Clip compression and curves](clip-compression-curves.md): Anim. Compression, Resample, import masks, Dense/Stream, Update Mode, pose sampling in jobs
- [Skinned character budget](skinned-character-budget.md): bones, 4 influences, one skinned mesh, IK nodes, Optimize Game Objects, mesh deformation
