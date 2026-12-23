# PPA-02: Focus, tilt shift, shutter and lens geometry

Follow [conventions](conventions.md). Goal: guide attention with focus/motion/lens cues. Use [built-in DoF/motion](../post-processing-authoring/builtin-dof-motion.md) and [lens controls](../post-processing-authoring/builtin-lens.md). Required data varies: depth for focus, motion for object blur, source color and camera/lens state.

**Focus setup:** choose Bokeh for supported photographic-looking focus or Gaussian for far-only artistic blur. Meter-scale artistic start: focus on subject plane, 50 mm focal length, aperture 4–5.6. Rack focus animates cached Focus Distance between intended targets with a bounded smooth envelope; a target-pivot/raycast needs occlusion/fallback/damping. Don't blur the entire foreground clue/UI by accident.

**Tilt shift approximation Graph:** normalized screen Y or an oriented plane distance → Absolute distance to focus band → Smoothstep(inner,outer) → Lerp original/blurred image. HLSL equivalent masks a separately filtered image. This is a designed band blur; a genuine tilted focus plane needs the chosen optical/geometric model. Blur must exist in a separate input, not a material property named Radius alone.

**Bokeh/shutter:** blade shape/intensity requires the correct CoC/filter model. Long exposure/frame accumulation and frame blending are [temporal-art choices](temporal-art.md), not automatically shutter-integrated motion blur. Camera-and-Objects mode needs valid moving/deformed object vectors. A shutter-like temporal mask changes time presentation; it doesn't reconstruct intermediate physical states.

**Distortion:** built-in signed lens distortion/Panini for the intended perspective lens; crop/scale hides invalid borders. Custom barrel/pincushion/chromatic offsets follow [UV distortion](../post-processing-authoring/distortion.md). Letterboxing belongs in a controlled presentation/UI layer with resize/safe-area policy, not the physical camera FOV unless intended.

Low route: supported single focus/lens override; richer: per-shot focus tracking, valid velocities and carefully designed composition. Runtime owns shot/transition state and resets on cuts/teleports. Expose blur/distortion intensity/off options.

Verify near/in-focus/far targets, depthless glass/sprites, camera pan versus object motion, focus transitions, cut/pause, screen borders and UI. Halos suggest depth/foreground reconstruction; jumping focus suggests unstable target selection. [Existing DoF/motion algorithms](../post-processing/dof-motion-blur.md).

Sources: [6.7 DoF](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list/depth-of-field-urp), [Motion Blur](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list/motion-blur).
