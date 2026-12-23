# SRA-11: Containers, slime, oil, acid and lava

Follow [conventions](conventions.md). Choose an opaque/emissive or transparent physical/stylized material; separate liquid volume geometry, top surface and particles. A shader can hide a mesh above a level, but does not automatically create a closed liquid cap.

**Inputs:** `_FillHeight` in host units, `_Tilt` Vector2, `_ViscosityLook` artist control, `_BodyColor`, `_Roughness` [0,1], `_Emission`, flow/normal/foam masks. Suggested wobble amplitude 0.02 host units is only a scale-dependent start. A named viscosity slider does not solve fluid dynamics.

**Graph container cut:** Position in container-local space → Dot with normalized surface-plane normal → Subtract FillHeight → Negate → clip/coverage. Use a separate top mesh/cap aligned to the same plane and explicit inside/backface policy. Wobble plane orientation from bounded runtime motion; collision/volume conservation requires a separate solver or geometric model. Shared cap/side masks must agree.

**HLSL:** `signedHeight=dot(localPosition,planeNormal)-fillHeight`; clip the side above the plane, with matching depth/shadow logic. Flow textures through [two-phase advection](../shader-techniques/flow.md); blend normals/material properties consistently. For a thick transparent gel use supported refraction/absorption rather than alpha alone.

**Variations:** slime/gel use broad highlights and elastic mesh motion; oil combines dark absorption with a [film](iridescence.md); acid adds designed emissive bubbles/foam; lava mixes dark crust with hot emissive cracks and slower flow; magical liquids add pulses/ramps while retaining form. Real liquid splashes require meshes/particles/flipbooks, [not just changed surface color](particle-trails.md).

Low route: static fill mesh and scrolling material; richer: a generated cap/volume model, event-driven ripples, simulation and particles. Runtime owns fill/tilt state, prevents invalid plane normals, and resets motion on teleport. Expose fill and effect phase separately so animation does not alter physical volume accidentally.

Verify container rotation, negative scale, fill endpoints, cap seams, nested glass and camera below the surface. Hollow cut edges indicate missing cap geometry; depth sorting can hide liquid behind the bottle incorrectly. Black hot cracks may mean emission is multiplied by the wrong crust mask. [Existing render-state rules](../shaders/shaderlab-render-state.md).

Sources: [existing water/flow overview](../authoring/shaders-water-refraction.md), [Unity production water](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-Production-Ready-Water.html).
