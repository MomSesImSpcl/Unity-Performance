# Recipe contracts and evidence labels

Unity 6.7 / URP 17.7 first. IDs PPA-01–29 identify consolidated families, not one preset per effect/color. Use one recipe plus its linked [authoring blocks](../post-processing-authoring/INDEX.md). General across game genres/styles.

**Shared baseline:** camera's actual pipeline/renderer/post enabled, Volume layer/mask/trigger understood, a neutral reference and declared SDR/HDR/linear/display domain. Built-ins use supported matching overrides. Custom image effects use Fullscreen Graph/HLSL plus a renderer feature/Render Graph owner; source RGB/alpha, actual dimensions, viewport/eye and injection point are explicit. [Setup](../post-processing-authoring/pipeline-setup.md).

Graph arrows specify nodes/ports/math; HLSL uses equivalent equations in the [original template](../post-processing-authoring/fullscreen-hlsl.md) or linked filter/history algorithm. Texture sampling is not pass scheduling. Default custom path is pre-post scene-linear with original alpha preserved, unless a recipe chooses a display/UI route. Do not copy Built-In OnRenderImage/legacy Blit hosts into URP. HDRP/Built-In/custom SRP require their own integration.

**Controls:** `_Names` are suggested stable property references with type/units/ranges. Numbers labeled starts are **artistic suggestions**, not engine defaults, physical constants, comfort guarantees or measured device acceptance. A source-extracted/engine default is labeled separately. Set intensity 0 to identity where defined, use exact endpoints and bound event clocks.

**Animation/ownership:** runtime uses cached references/IDs, owned profiles/materials/resources and explicit attack/hold/release plus overlap/reset policy. [Volume control](../post-processing-authoring/runtime-volumes.md), [lifetime](../post-processing-authoring/effect-lifecycles.md), [accessibility](../post-processing-authoring/accessibility.md). A separate player's effect/history needs separate ownership.

**Stack:** lighting/materials/geometry establish the scene; post forms an image and communicates context. Unity built-in pass order is fixed; override list order is not a custom effect chain. Custom events/order define input contents and UI/transparency inclusion. [Composition](../post-processing-authoring/composition.md), [camera/UI](../post-processing-authoring/camera-ui.md).

Every family names simpler/richer routes and visible failure checks. Existing [post-processing algorithms/performance](../post-processing/INDEX.md) and [sampling](../shaders/texture-sampling.md) stay authoritative. Native [evidence and limits](../../research/post-processing-authoring/validation.md) distinguish source, compile, isolated math, real camera and production/device acceptance.
