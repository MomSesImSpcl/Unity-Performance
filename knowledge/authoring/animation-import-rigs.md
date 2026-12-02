# Animation import and rigs

Open when: importing an FBX character or animation, picking Generic or Humanoid, setting up an Avatar, exporting from Maya or Blender, retargeting motion-library clips, blend shapes.

Runtime cost of the rig choice: [Animator cost](../animation/animator-cost.md). Root motion import flags: [Animator binding](../animation/animator-binding.md).

## Export from the DCC tool

- Maya: IK handles don't export; bake. Select the hips, Select > Hierarchy, Shift-select the meshes, File > Export Selected > FBX, tick animation plus Bake Animation with start and end frame (p17).
- Blender: hide everything else, select the Armature (not control rigs), File > Export > FBX: Visible Only, object types Armature + Mesh, Only Deform Bones on, Add Leaf Bones off, Bake Animation on (off exports the mesh only). NLA strips become separate clips (p18).
- Export characters in T pose (or A pose): Humanoid setup needs it.

## What an FBX holds

Model prefab with Mesh asset (vertices, normals, blend shapes, UVs), `SkinnedMeshRenderer`, materials, a hidden skeleton (show it with the Animation Rigging Bone Renderer), Avatar and clips. An animation-only FBX holds skeleton and clips. Settings live on the root asset: Model, Rig, Animation, Materials tabs.

## Rig tab

- **Generic** (default): bound to this bone layout; clips play only on the same skeleton. Allows FK keyframing in Unity. Animation-only FBX: Avatar Definition Copy From Other Avatar, pick the character's Avatar.
- **Humanoid**: retargets across bipeds; no FK keyframing in Unity (animate IK targets instead). Animation Type Humanoid, Avatar Definition Create From This Model, Apply. Unmapped bones are listed: Configure maps them by hand; very complex skeletons may not convert.
- A generic clip on a humanoid character shows the setup pose: clip and character types must match.
- Motion libraries (Mixamo: FBX for Unity, with T pose): import the T-pose model of that skeleton, make its Humanoid Avatar, then set every clip FBX to Humanoid + Copy From Other Avatar with it. Never use the Avatar of a character with a different skeleton (p58).

## Animation tab

- + under Clips splits a take into clips; set Start/End or drag the markers, then Apply. Loop Time; Cycle Offset fixes a loop seam.
- Humanoid loop-match lamps: green = first and last key match (in place), red = motion keyed in or a pop.
- Clips inside the FBX are read-only. Ctrl+D duplicates for editing, but the copy's animation type can't change later. Events on read-only clips: Events section here (type the function name).

## Blend shapes

Shape keys / morph targets export with the mesh. Mix them with the BlendShapes sliders on the `SkinnedMeshRenderer`, key them in the Animation window, or call `SetBlendShapeWeight(sharedMesh.GetBlendShapeIndex(name), w)`. Uses: faces, cloth secondary motion, simple wing flaps (p53-54).

## Scripted import

Enforce team settings with Presets or an `AssetPostprocessor` (`OnPreprocessModel`, `OnPreprocessAnimation`) (p9). `ModelImporter` fields: `animationType` (`ModelImporterAnimationType.Generic` / `Human`), `avatarSetup = ModelImporterAvatarSetup.CopyFromOther` + `sourceAvatar`, `importBlendShapes`, `clipAnimations` (`ModelImporterClipAnimation`: `name`, `firstFrame`, `lastFrame`, `loopTime`, `events`); start from `defaultClipAnimations`, then `SaveAndReimport()`.
