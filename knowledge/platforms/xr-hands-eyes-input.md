# XR hands and eyes first: input setup, sockets, grab tips [XR]

Open when: building a controllerless (hands and eyes) XR app, adding hand tracking or gaze, or setting up grabbable objects and sockets. Rig basics: [XR setup](xr-setup.md); locomotion and UI: [XR interaction](xr-interaction.md); Meta VR Glasses tuning: [Meta VR Glasses](xr-meta-vr-glasses.md).

## Input design
- An app that requires controllers is only discoverable by users who own them; a hands-first mode widens reach. Keep controller support if the design needs precise or competitive input.
- Look and Pinch: look at an element to target it, pinch to select. Eye tracking is private by default (permission prompt): plan a fallback such as hand raycasting.
- Hands-first devices: build teleport first, then add other locomotion.
- XR Input Modality Manager ([XR setup](xr-setup.md)) is useful even without hands: it stops showing untracked controllers at their default pose.
- Hand Visualizer animates a hand mesh from tracking data; XR Transform Stabilizer smooths jittery tracking on a target transform.

## OpenXR hand and eye features (XR Plug-in Management)
- Gaze: enable the Eye Gaze Interaction Profile and the Gaze Interactor child prefab.
- Meta Hand Tracking Wide Motion Mode estimates hands outside the normal camera volume; Frequency Hint requests faster hand updates.
- Hand Tracking Data Source (default Both: runtime picks real hands or hands simulated from controllers), Hand Joints Motion Range (natural range or as if holding a controller), Extrapolated Hand Poses, and uninterpolated data when physics accuracy needs it.
- Hand tracking may need a runtime permission; the template prefabs handle it.

## Grab and socket tips
- Put scripts and the XR Grab Interactable on a parent; keep the art as a child so it can be swapped. Give the parent its own collider and assign it in the interactable's Colliders list; if empty, it searches child colliders.
- XR General Grab Transformer allows one- or two-hand move and rotate.
- XR Knob turns hand motion into rotation on an axis (wheels, valves).
- Sockets (basics: [XR interaction](xr-interaction.md)): an Attach Transform on the socket sets the exact snap pose; filter also per interactor type (for example gaze only, not Near-Far). Socket scaling: No, Fixed or Dynamic Scaling.
- Teleportation Provider has a delay time, usable for fade or vignette comfort effects.

## Testing
- Disable Unity's XR Interaction Simulator while using Meta XR Simulator, and keep the Game view open.
- Meta Horizon Link (Windows) launches the app from the Editor on the headset without building and deploying each time. Simulator checks do not replace comfort, tracking and performance tests on hardware.
- World-space UI: UI Toolkit elements are not GameObjects, which the book says usually performs better on large or complex UIs than uGUI.

Sources: https://unity.com/resources/build-xr-with-unity-meta-xr (p7-8, p19, p21-28, p31, p33-34, p42-45, p60-62, p65), https://unity.com/resources/create-virtual-mixed-reality-experiences-unity (p51-52, p76-79, p127)
