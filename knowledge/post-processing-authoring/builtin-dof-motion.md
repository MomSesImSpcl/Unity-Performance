# Focus, bokeh and motion blur

Unity 6.7 / URP 17.7. Enable camera post and relevant overrides; verify depth/motion source and actual projection. Focus and blur communicate attention/movement, but important gameplay/UI must remain readable. [Existing algorithms/limits](../post-processing/dof-motion-blur.md).

**DoF modes:** Off is neutral; Gaussian is a nonphysical **far-only** blur with Gaussian Start/End in scene distance, Max Radius and High Quality Sampling. Bokeh uses Focus Distance, Aperture, Focal Length and blade Count/Curvature/Rotation. Lower f-number usually yields shallower focus; longer focal length also changes the modeled blur. An artistic start for a meter-scale close shot is focus at the subject, aperture 4–5.6 and focal length 50 mm; this is not a universal camera preset.

Focus Distance should reflect camera-to-focus-plane distance in the model's convention; blindly using arbitrary object-pivot distance can miss the intended face/plane. Rack focus animates one cached focus value smoothly between deliberate targets. Raycast focus needs layer/trigger policy, fallback when nothing hits, clamped range and damping to avoid jumps through foreground props. Change the virtual/physical camera lens consistently when the shot requires it.

Transparent objects absent from the source depth can blur incorrectly; near/far silhouette bleed is not fixed by just increasing samples. Orthographic layers may need a deliberate depth-mask blur instead of pretending they use a perspective lens. [2D/orthographic](2d-orthographic.md), [optical recipe](../post-processing-recipes/cinema-optics.md).

**Motion Blur:** Camera Only uses camera movement; Camera and Objects also uses object motion vectors. The old manual sentence “URP only blurs camera motions” conflicts with its own 6.7 modes and source. Quality, Intensity [0,1] and Clamp [0,0.2] control the look; Clamp is a screen-fraction velocity limit, not seconds. Artistic start: Intensity 0.15, Clamp 0.03; make it user-adjustable.

Motion vectors must reflect deformation, teleports and previous transforms. Camera cuts/history resets, newly visible surfaces and transparent motion need defined treatment. A temporal lerp with the previous image is a ghost trail, not equivalent to shutter-integrated motion blur. Slow motion/hit stop may need unscaled feedback animation but a deliberate velocity/shutter policy.

HDRP has different exposure/lens/DoF quality/motion controls and temporal support; use its own overrides. Verify near/in-focus/far charts, rack-focus endpoints, camera pan, moving object with stationary camera, pause/cut, transparency and UI exclusion. Missing blur on moving objects suggests mode/vectors; stationary ghosting suggests temporal history, not shutter strength.

Sources: [DoF](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list/depth-of-field-urp), [Motion Blur](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list/motion-blur), installed 17.7 override fields.
