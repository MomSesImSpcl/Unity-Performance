# Cinemachine, Recorder and FBX Exporter

Open when: setting up Cinemachine cameras for gameplay or cutscenes, recording video or image sequences with Unity Recorder, or exporting scene animation to a DCC tool with the FBX Exporter. Timeline itself: [Animation Rigging and Timeline](animation-rigging-timeline.md).

Camera render cost: [Cameras, lights and shadows](../lighting/cameras-lights-shadows.md).

## Cinemachine basics

- Package Cinemachine. Names differ by major version: CM 2 `CinemachineVirtualCamera` (GameObject > Cinemachine > Virtual Camera), CM 3 and the 6.7 version that comes with Unity 6000.7 `CinemachineCamera` (the old class is still there, but deprecated). Check the installed version before writing code.
- One real `Camera` with a `CinemachineBrain`; any number of Cinemachine cameras. The Brain applies the live one (highest Priority among active) and blends using its Default Blend.
- Follow = object to track (or a target group), Look At = object to aim at. Body (CM 3: Position Control) picks the move algorithm, Aim (Rotation Control) the rotation; tune offset, damping and screen composition; Extensions add behaviors.
- Gameplay follow camera: Follow and Look At = the player.
- Switching shots in gameplay: raise the target camera's Priority or enable it; the Brain blends.
- Dolly zoom: two identical cameras, pull one back and lower its FOV, blend between them.

## Cinemachine in Timeline

Add a Cinemachine Track and bind the Main Camera (adds the Brain). One Cinemachine Shot clip per camera: clips side by side cut, overlapping clips blend.

## Cinemachine extras

- Several Brains (split screen, picture-in-picture to a Render Texture): CM 2 puts each camera set on its own layer and includes or excludes it in each Camera's Culling Mask; CM 3 uses channels (camera output channel, Brain channel mask).
- Tilted view of a 2D (XY) gameplay plane: World Up Override on the Brain, set to a rotated empty.
- Per-shot post-processing: a local Volume (Is Global off, tiny collider) on the Cinemachine camera; keep style effects global, lens effects (Depth of Field, distortion) per shot.

## Unity Recorder

- Package Recorder. Window > General > Recorder > Recorder Window, Add Recorder: Movie (Unity Media Encoder H.264 MP4 or WebM, ProRes, GIF), Image Sequence (JPG, PNG, EXR), Audio.
- Source: Game View or a targeted camera (360 for VR). Output resolution changes the Game view aspect while recording. Keep the frame rate constant; Play mode may run slower than real time, the file still plays at the target rate.
- Recording mode Manual, or set start and end frames. In Timeline: Recorder Track + Recorder Clip records for the clip's duration.
- Files go to the project's Recordings folder unless the output path is changed.

## FBX Exporter round trip

- Package FBX Exporter. Right-click the object in the Hierarchy > Export to FBX: folder, ASCII or Binary (Binary for Blender), Model, Animation or both, LOD levels, Animated Skinned Mesh, Embed Textures.
- Edit in Maya or Blender (exported clips appear as NLA strips in Blender), export FBX again, reimport. Typical use: designers block out timing in Timeline, animators polish in the DCC tool.
- Import settings for the returning file: [Animation import and rigs](animation-import-rigs.md).
