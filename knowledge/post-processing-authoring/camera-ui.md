# Camera stacks, split screen and UI inclusion

Unity 6.7. Specify **which image** an effect owns: one camera's world, a completed stack, one UI subtree, an offscreen capture or the final presentation. Camera.postProcessing and a Full Screen feature are separate activation mechanisms unless custom code deliberately links them.

**URP:** inspect Base/Overlay cameras, active renderer and each post toggle. Camera stacks share intermediate state; applying a feature to every camera can repeat tint/blur. Base-only processing occurs before later Overlay content; it is not automatically a once-at-end whole-stack effect. Use the actual stack order/resolve policy and [existing camera setup](../authoring/cameras-stacking-capture.md).

For custom passes, filter preview/reflection/depth-only cameras and explicit game/Scene View policy. For per-player effects check the camera's Volume stack/mask/trigger, viewport and owned history. A static global material/texture property is not per-camera state. Split-screen pixel offsets use each source/viewport dimensions rather than assuming one full-screen camera.

**UI choices:** Screen Space Overlay Canvas usually renders after camera post; Screen Space Camera and World Space UI can be in the processed image depending on order. Overlay cameras may deliberately supply sharp UI later. UI Toolkit panel composition/backdrop filters have their own integration; don't assume all UI is exempt. [UI filter guidance](../ui/ui-toolkit-filters-materials.md).

**Blurred menu:** capture/blur world before drawing sharp menu text; freeze it only if the desired background is static. A panel-only blur needs the correct behind-panel source and clip mask, not a generic Scene Color read from an Overlay Canvas. Prevent a capture sampling itself. [Menu recipe](../post-processing-recipes/menu-blur.md).

**Selective bloom:** an HDR object can bloom in the world pass, while sharp UI renders later. True per-object bloom often needs an emission/ID mask or separate buffer/controlled render path; a luminance threshold cannot distinguish equal-brightness objects by identity. [Mask inputs](masks-inputs.md), [glow recipe](../post-processing-recipes/cinema-glow.md).

Capture transitions need old/new images with matching dimensions, color/output domain, alpha and UV orientation. Avoid rendering the full world twice just to draw a previously captured texture. Handle resize, camera changes and cancellation lifetimes. [Transitions](../post-processing-recipes/transitions.md).

Test a labeled world object, transparent object and UI text, then identify which layers each effect changes. Verify stacked cameras, split-screen player isolation, render textures, editor Scene View and build inclusion. [Existing architecture](../post-processing/postfx-architecture.md).

Sources: [6.7 camera stacking](https://docs.unity.com/en-us/engine/6000.7/manual/cameras/urp/multiple/camera-stacking-concepts), [Full Screen Pass](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass).
