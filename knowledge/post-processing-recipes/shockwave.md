# PPA-13: Expanding shockwaves, explosion distortion and pulses

Follow [conventions](conventions.md). Goal: a localized wave after an impact/explosion. Source color, event center, radius/width/envelope; optional depth/world reconstruction when the wave should interact with scene surfaces.

**Controls:** `_Center` screen UV or `_WorldOrigin` meters, `_Radius`, `_Width` >0, `_OffsetPixels`, `_Strength` [0,1], `_Age` seconds. Artistic start: radius grows over 0.4 s, width 0.04 screen-height units, a few pixels of peak distortion. Screen and world radius are different controls.

**Screen Graph:** Screen Position Default XY → subtract center → multiply X by aspect → Length r; Subtract Radius → Absolute → Smoothstep(0,Width) → One Minus ring. Guard-normalize centered vector → radial offset × ring × strength; divide X by aspect and convert pixel units if used → Add original UV → Blit Source sample. HLSL implements the same [distortion block](../post-processing-authoring/distortion.md).

**Projection:** world event → current camera viewport center, with behind-camera/outside policy. A projected center still produces a screen ring; a surface-wrapping wave reconstructs world position and evaluates `abs(length(world-origin)-radius)` instead. Optional visibility/depth masks prevent an effect intended behind a wall drawing everywhere, but don't recover missing background image data.

**Animation:** radius=initial+speed*age, strength=bounded attack/decay, width independent; exact neutral at end. A color pulse can use the same ring for a restrained Lerp/emission overlay. Actual debris/fire/pressure simulation needs geometry/particles/gameplay, not this UV field.

Low route: expanding UI ring with a short tint; richer: current-color refraction ring, world-distance mask and supporting particles. Runtime owns one event or bounded overlap policy, projection each intended camera and cleanup. Avoid a globally shared center when several players view the same world event differently.

Verify center/no-normalize singularity, ring radius/width, outside unchanged, source edges, event behind camera, camera movement, repeated events, aspect and unscaled pause. A full-screen shift means missing ring mask; ellipse means incorrect aspect/unit conversion; foreground pulling is a screen-source limitation. [Existing screen-space guidance](../post-processing/screen-space-effects.md), [validation](../post-processing-authoring/validation.md).

Sources: [mask/UV math](../post-processing-authoring/masks-inputs.md), [Book of Shaders](https://thebookofshaders.com/).
