# 2D skeletal animation and 2D lights [2D]

Open when: rigging a PSD character (bones, weights, IK, Sprite Swap, skins) or setting up 2D lights, shadows or a day-night cycle. PSD import settings: [2D art pipeline](2d-art-pipeline.md).

Bones, vertices, culling: [2D animation](../animation/2d-animation.md). Light area, blend styles, batching: [2D rendering](2d-rendering.md).

## Rig a character

- Paint each moving part on its own layer with overlap at joints; group swap variants (all mouths in a `mouth` group). Import with Use as Rig, then open Sprite Editor > Skinning Editor.
- Bones: Create Bone (click the base, then the tip; chains continue). Select a bone first to parent new ones to it. Split Bone turns a leg into thigh and calf. Reparent in the Visibility panel's Bone tab; test with Preview Pose.
- Geometry: Auto Geometry with the sliders at 0 and Weights on, Generate For All Visible; refine with Create Vertex, Create Edge, Split Edge.
- Weights: Bone Influence lists only the bones that move the sprite; Weight Brush for speed, Weight Slider for joints. Elbows and knees: put vertices on a line through the joint at 45 degrees, weighted to the upper bone only.
- IK: IK Manager 2D on the root, + a solver: Limb (two bones, arms and legs, fastest), Chain CCD or FABRIK (tails, long chains). Add an Effector as an empty child at the last bone's tip, then Create Target; animate the Target.
- Animation window: Record, key bones, IK targets and Sprite Resolvers.

## Sprite Swap and skins

- Create a Sprite Library asset, drag the PSD into the Sprite Library Editor (categories from visible layers), add hidden variants as labels. Sprite Library on the root, Sprite Resolver on each swappable part; the Scene view Sprite Swap overlay lists the labels. Code: `resolver.SetCategoryAndLabel("mouth", "open")`.
- Reskin with shared animations: in the base character's Skinning Editor Copy (bones, mesh, weights); make a Prefab Variant; in the new PSD's Skinning Editor Paste Bones and Mesh, fix geometry and weights; on the variant swap the Sprite Library asset.

## 2D lights

- Light 2D types: Global (base light; one per Blend Style per Sorting Layer), Spot (circle or cone: torches, lamps), Freeform (polygon: lava, god rays, window light), Sprite (any texture: halos, cookies, custom falloff).
- Each light sets Target Sorting Layers, Light Order, Blend Style (one of four in the 2D Renderer Data: Additive, Multiply, Subtractive, mask channel), Overlap Operation (Additive or Alpha Blend). 3D meshes need the shader Mesh2D-Lit-Default, not URP Lit. [Moods](../lighting-recipes/2d-light-moods.md).
- Normal maps: paint sprites without directional light; flat normal is RGB (127, 127, 255). Enable Normal Maps on Spot and Freeform lights and tune Distance.
- Rim light: second Blend Style in the 2D Renderer Data (Mask Texture Channel R, Additive), a mask map with white edges, light set to that style, normal maps on, low Distance.
- Shadows: Shadow Caster 2D on the object (Unity 6 uses the sprite outline, or edit the shape), Shadows on the light with Strength, Softness, Falloff Strength. Top-down: casters on the feet bones only.
- Blob shadow: a child Sprite light, Multiply style, dark color ("negative light").
- Day-night: tint and dim the Global light from Gradients over time; large Spot lights for sun and moon on the camera, rotated by script. Moving building shadows: interpolate Freeform light points between key shapes with the same point count.
- Custom lighting: a Sprite Custom Lit Shader Graph reads the 2D Light Texture per Blend Style.
