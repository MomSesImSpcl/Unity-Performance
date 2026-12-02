# XR project setup: OpenXR, XR Origin, MR, visionOS [XR]

Open when: starting or configuring a VR, MR or AR project (plug-in providers, interaction profiles, XR rig, testing without a headset, Meta Quest MR, Apple Vision Pro). Locomotion, grabbing and XR UI: [XR interaction](xr-interaction.md).

Frame budget, Single Pass Instanced, foveated rendering, comfort, Quest settings: [XR platform rules](../platforms/xr.md).

## New project

- Fastest start: Unity Hub VR or Mixed Reality template (settings, packages and samples preconfigured). Otherwise start from Universal 3D (URP).
- Editor modules: Android Build Support with OpenJDK, SDK and NDK for Quest and other Android headsets; visionOS and iOS Build Support for Vision Pro.
- Project Settings > XR Plug-in Management: install it, then pick a provider per platform tab. OpenXR covers Quest (Android tab), PC headsets and others; Meta also ships its own SDK for device-specific features.
- OpenXR > Enabled Interaction Profiles: add one per supported controller (Oculus Touch Controller Profile for Quest, Meta Quest Touch Pro, Valve Index, HTC Vive...). No matching profile: controllers are not tracked. Enable the platform's Feature Group (e.g. Meta Quest Support).
- XR Plug-in Management > Project Validation: fix every issue (Fix All).
- Install XR Interaction Toolkit (accept the Input System backend restart), then import its Starter Assets sample; keep XRI 3.x.

## The rig

- Drop the Starter Assets XR Origin (XR Rig) prefab into the scene and delete the old Main Camera. It holds Camera Offset > Main Camera with Tracked Pose Driver (Input System), left and right controllers, locomotion, and XR Input Modality Manager (switches between hand and controller interactors).
- XR Origin Tracking Origin Mode: Floor for standing and room scale, Device for seated.
- Input Action Manager must list the XRI input actions asset, or nothing responds. Interactors and interactables register with an XR Interaction Manager in the scene.
- Size the world in meters (1 unit = 1 m); a wrong scale feels wrong at once in a headset.

## Testing without a headset

- XR Device Simulator: Package Manager > XR Interaction Toolkit > Samples > import, drop its prefab in the scene (or enable Use XR Device Simulator in scenes in the XR Interaction Toolkit project settings) and drive head and controllers with keyboard and mouse.
- Still test on the device before judging comfort or performance.

## Meta Quest mixed reality

- MR template: OpenXR, AR Foundation and XRI; Android target (MR features are standalone only; Windows target is for PCVR over Link).
- MR Interaction Setup prefab: XR Origin plus AR Session (one per app) and AR Plane Manager (Detection Mode horizontal, vertical or both; optional plane prefab). Passthrough is preconfigured.
- Plane detection needs the room set up in the headset's space settings first.

## Apple Vision Pro (visionOS)

- Needs a Mac with Apple silicon and Xcode with the visionOS simulator. XR Plug-in Management > Apple visionOS: App Mode VR (fully immersive, Metal), Mixed Reality (RealityKit via PolySpatial, package `com.unity.polyspatial.visionos`), or Windowed.
- MR: a Volume Camera (configuration asset) set to Bounded (a sized volume in the Shared Space) or Unbounded (the whole space, one at a time).
- Input: look and pinch arrives as spatial pointer touches; objects need input colliders. Hands through XR Hands.
- Play To Device previews MR apps on the device or simulator from Play mode; builds go through an Xcode project (Target SDK: Simulator or Device).
