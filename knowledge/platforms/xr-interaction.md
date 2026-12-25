# XR interaction: locomotion, interactors, XR UI [XR]

Open when: adding teleport, turning or movement, grabbable objects, sockets, poke buttons, gaze selection or world-space UI with the XR Interaction Toolkit (XRI 3.x). Project and rig setup: [XR setup](xr-setup.md).

Comfort and frame budget: [XR platform rules](xr.md). UI raycast cost: [raycasts and scroll lists](../coding/ugui.md#clicks-raycast-targets).

## Model

- Interactors (on the hands or controllers) hover, select and activate Interactables (on objects); the XR Interaction Manager connects them. XR Interaction Group lets only one interactor of a hand act at a time.
- Interaction Layer Mask is XRI's own filter, separate from physics layers: an interactor only works with interactables sharing a layer.
- Starter Assets rigs use Near-Far, Poke and Teleport interactors per hand; copy their setup rather than building one from scratch.

## Locomotion

- Providers live under the rig's Locomotion object and move the XR Origin one at a time: Snap Turn (fixed degrees) or Continuous Turn, Dynamic Move Provider (head- or hand-relative forward), Teleportation Provider, Climb Provider with Climb Interactables.
- Teleport targets: Teleportation Area (any point on its collider) or Teleportation Anchor (fixed spot). Match Orientation Target Up And Forward faces the player toward what matters there. Ray style: the teleport interactor's raycast configuration (projectile curve) and line visual.
- Comfort defaults: teleport plus snap turn, with the Tunneling Vignette prefab under the camera; offer continuous move and turn as options.

## Interactables

- XR Grab Interactable (needs a Rigidbody and Collider): Movement Type Instantaneous (follows exactly, passes through walls), Kinematic (moves the kinematic body in physics steps; follows physics rules without being affected by external forces such as gravity or blocking objects) or Velocity Tracking (collides, throws naturally, lags slightly). Add an Attach Transform for how it sits in the hand; Throw On Detach for throwing.
- XR Socket Interactor plus a trigger collider: snaps a grabbed object in place, shows a hover mesh (valid and invalid materials). Restrict it to one item with a dedicated Interaction Layer on both; react through its Select Entered and Select Exited events (puzzles, key slots).
- Buttons: XR Simple Interactable with XR Poke Filter (poke direction and depth) and XR Poke Follow Affordance (the visual presses in and returns). Wire hover, select and activate events.
- Gaze: XR Gaze Interactor on the rig with Gaze Input Manager (falls back to head pose without eye tracking); enable Allow Gaze Interaction on the interactable, and Allow Gaze Select for hover-to-select.
- C#: subscribe to `selectEntered`, `selectExited`, `activated` on the interactable; avoid polling in `Update`.

## XR UI

- Event System: replace the input module with XR UI Input Module (it can also accept mouse, touch and gamepad).
- Canvas: Render Mode World Space, scaled to meters (e.g. scale 0.001), with Tracked Device Graphic Raycaster; ray and poke interactors then click uGUI controls.
- Keep panels at a comfortable distance and height, not attached rigidly to the head.
