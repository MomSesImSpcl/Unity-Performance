# 2D animation

2D Animation package (skeletal sprites). Animator culling and rigs: [Animator cost](animator-cost.md). Sprite rendering: [2D rendering](../rendering-engine/2d-rendering.md).

- **[2D]** Install the **Burst** package: 2D Animation uses it to speed up deformation.
- **[2D]** Use as few bones and sprites per skeleton as the motion needs.
- **[2D]** Use as few mesh vertices as possible: every vertex position is computed from the bone rotations each frame (fewer vertices also make weights easier).
- **[2D]** In **Bone Influence**, bind each sprite only to the bones that must move it; remove the rest.
- **[2D]** Turn on culling on the Animators so offscreen characters don't update (see [Animator cost](animator-cost.md)).
- **[2D]** No skeletal animation for small or numerous objects (background birds, insects, small animals): use frame-by-frame animation or a shader. Frame-by-frame: keep frame counts and texture sizes low.
