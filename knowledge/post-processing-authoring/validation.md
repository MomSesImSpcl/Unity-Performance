# Validate a post-processing look at the right level

Unity 6.7. Separate source/API review, import/compile, functional output, visual acceptance and device acceptance. A pretty preview is not camera integration, and a compiled shader is not a validated look.

1. **Contract:** record pipeline/renderer/version/API, camera/projection/stack, input/output domain/alpha, actual texture dimensions, inputs, masks, injection event and ownership. Shader Graph needs ports/connections/settings, HLSL needs wrapper/includes/states and the real resource bindings.
2. **Compile/import:** compile the actual assets and relevant material variants; inspect warnings/errors. Use supported Editor asset paths/templates; arbitrary Graph JSON parsing is not a stable generator API. Check shader inclusion in Player separately.
3. **Expected output:** neutral is identity; LUT identity preserves the scene; blur preserves a constant and spreads an impulse; an outline excludes a different ID; a shockwave leaves center/outside unaffected; a known feedback sequence gives expected colors and resets. Test actual camera output where integration is claimed.
4. **Visual review:** inspect captures at gameplay size with intended artwork/lighting/UI and a fixed reference transform. Test shadow/highlight detail, palette, spatial/temporal stability, effect envelopes and readability. Primitive fixtures prove mechanisms, not production quality for all styles.
5. **Lifetime:** repeat/cancel/retrigger, overlap, pause/unscaled time, camera swap/cut, resize, scene reload, shared/owned profiles and teardown. Check effective stacks and surviving resources, not just properties assigned.
6. **Compatibility:** actual 2D/3D renderer, orthographic/perspective, Base/Overlay, Scene/Game View, transparent sources, render scale, SDR/HDR output and XR eyes. Explicitly document untested paths; no desktop result establishes mobile/XR compatibility.

Useful fixtures: primary/gray/HDR ramps, colored corners, depth planes, a selected mask next to a contrasting object, static/animated backgrounds and a known frame sequence. Use finite numeric tolerances tied to the source/format; don't weaken an assertion to “some pixels changed” when a specific region/output matters.

This task's [research evidence](../../research/post-processing-authoring/validation.md) records exact native checks/captures and limits. Source retrieval status is distinct from inspected content; a broad bibliography is not proof every technique was studied/run. Artistic starts and engine defaults are labeled separately.

Use [existing GPU verification](../shaders/shader-verification.md) and [post-processing diagnosis](../post-processing/postfx-diagnosis.md) when performance acceptance is requested. This creation knowledge does not require a benchmark campaign before designing a simple effect.

Sources: matching 17.7 APIs/source, [existing preservation/validation architecture](../../MIGRATION.md), [shader correctness](../shaders/shader-correctness.md).
