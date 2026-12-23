# Validate a created shader at the right level

Unity 6.7. State what was tested and what remains uncertain. A correct formula, successful import, selected material, visible render and production visual acceptance are separate evidence levels.

1. **Contract review**: target/pipeline/API/stages; mesh attributes; coordinates; texture import/channel meaning; properties/units; passes, blend/depth/stencil and resource ownership. Verify reconstructible Graph ports/connections or HLSL declarations, not just a list of node names.
2. **Import/compile**: import the actual source/dependencies, inspect errors/warnings and exercise relevant variants/passes. Check shader inclusion and runtime keyword changes in a Player. Record Unity/package versions and active renderer.
3. **Functional output**: compare meaningful expected regions or data. An atlas outline must avoid a contrasting neighbor; compute output needs correct edge pixels; a mask must clip outside while showing inside; a foil must respond to tilt without obscuring protected text. Generic changed-pixel counts are only capture diagnostics.
4. **Visual review**: inspect gameplay distance and representative art/lighting. Compare phases, grazing views, high contrast, transparencies, outline width, gradients and silhouette. A primitive fixture proves mechanisms, not production quality for every material family/style.
5. **Integration**: test moving/negative/non-uniform transforms, pause/replay, scene reload, shader/material regeneration and resource resize/destruction. For sprites use the actual atlas/mask/sorting path. For UI include real text, masks, fade, aspect/layout changes and relevant Canvas/panel modes.
6. **Target acceptance**: run the shipping renderer/backend/API on intended devices; inspect both eyes/render scales for XR. Existing [shader verification](../shaders/shader-verification.md) owns performance comparisons when requested; creation tests do not establish device budgets or speedups.

Use a controlled scene with an explicit light/reflection environment and neutral display processing; add bloom/grading deliberately after judging the surface. Capture source UV/depth/normal views when diagnosing coordinate/resource problems. Keep render-target size and test time/phase recorded.

A useful evidence record identifies original vs external assets, revisions/licenses, compile result, expected outcome, inspected captures and limits. Read-only Graph structure inspection does not validate all dependencies; compiling one variant does not validate every stage/feature. Preserve inaccessible sources and unsupported paths as explicit gaps.

For generators, rerun at the same paths and verify owned asset GUIDs/references and scene Undo separately. For GPU resources, include non-multiple dispatch sizes, zero/maximum configured inputs, replacement and cancellation lifetimes where relevant.

Sources: [existing verification method](../shaders/shader-verification.md), [Unity Frame Debugger](https://docs.unity3d.com/6000.7/Documentation/Manual/FrameDebugger.html), [ShaderUtil](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ShaderUtil.html).
