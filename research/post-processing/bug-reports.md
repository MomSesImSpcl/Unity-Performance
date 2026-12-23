# Bug report drafts

Drafts for Mark to send. Nothing here was filed by an agent. A Unity report goes out only with its own isolated repro
project under `Bug Repros/` (only Assets, Packages, ProjectSettings), sent through the Editor's bug
reporter.

Environment for all: Unity 6000.7.1f1, URP and core 17.7.0, Windows 10 19045 x64, Direct3D 12, GTX 1080 Ti
(driver 576.40), i7-5930K. Evidence: `findings/PRB.md`.

| # | Report | Repro project | State |
| :- | :----- | :------------ | :---- |
| C1 | URP post-processing template: NullReferenceException in `Dispose` without a material | 22 | confirmed 2026-12-23 (CoreCLR Development player of the repro project; IL2CPP player of the probe project) |
| C5 | Bokeh Depth of Field ignores blade changes at runtime | 23 | confirmed visibly 2026-12-23 (CoreCLR Development player of the repro project) |
| C4 | Kawase bloom blends with the remapped Scatter | none | confirmed by image difference in the probe project, low impact; no isolated project yet |
| C3 | `TemporalAA.hlsl`: `else` without `#` | none | latent: fails only where `UNITY_NO_LINEAR_COLORSPACE` is defined; no isolated project |
| C6 | Manual, "Custom post-processing with Volume support": inverted condition | none needed (documentation) | confirmed on the 6.7 page, 2026-12-23 |
| C2 | `VolumeManager.OnVolumeComponentChanged` lists the global profile twice | none | source only, Editor only; not confirmed at runtime, so not a report yet |

Duplicate search (2026-12-23, not signed in): Unity Issue Tracker search page (`https://issuetracker.unity.com/?q=...`,
issues from unsupported versions included, default area filter), plus a web search over the tracker and Discussions.
- C1: "Renderer Feature Dispose NullReferenceException" 0 results, "ScriptableRendererFeature Dispose" 0, "Post-process
  Volume NullReferenceException" 0, "URP Post-process Volume template" 1 (UAL0010 and UAL0013 analyzer warnings from the
  same template, Fixed; a different problem). No duplicate found.
- C5: "Bokeh blade" 1 result (HDRP "PBR DoF doesn't support bokeh shape (blade count)", Fixed; a different problem),
  "Depth of Field Bokeh" 3 (that one, a Vulkan crash with Bokeh and an Android black screen with Gaussian). No duplicate
  found.
- C4: "Kawase" 1 result (warnings in the Universal 3D Sample Template, Fixed; unrelated).

## C1. URP post-processing template: `Dispose` throws NullReferenceException when the feature has no material

- Where: Universal RP 17.7.0, `Editor/RendererFeatures/NewPostProcessRendererFeature.cs.txt` L28-37 and L68-72, the
  template behind Create > Scripting > URP Post-process Volume Scripts.
- Steps: open `Bug Repros/22-urp-post-template-dispose-nre`, menu Repro > Setup and Build Player, run `Builds/Repro.exe`
  (it quits after 120 frames), read Player.log. The project holds the two generated template scripts unchanged, one URP
  Asset whose renderer has the feature with an empty material field, and a scene with one cube.
- Actual: at quit `NullReferenceException` at `MyPostEffectFeature.Dispose(Boolean)`, called by
  `ScriptableRendererFeature.Dispose()` and `ScriptableRenderer.Dispose()`. `Create` builds the pass only
  `if (m_Material)`, but `Dispose(bool)` calls `m_FullScreenPass.Dispose()` without a check.
- Expected: no exception; without a material there is nothing to dispose, and `AddRenderPasses` already returns early.
- Fix: `m_FullScreenPass?.Dispose();`.
- Impact: low. Rendering is not affected; from the source, the exception comes with every teardown of the renderer
  (player quit, URP Asset switch, renderer data change). The Editor hides it, because `Create` refills an empty field from
  `FullscreenInvertColors.mat` inside `#if UNITY_EDITOR`. In a build the field is empty only if it was saved empty: feature
  added by a script, or field cleared by a tool. The repro clears it by reflection, since the field is
  `[HideInInspector]`.

## C5. Bokeh Depth of Field ignores Blade Count, Curvature and Rotation changes at runtime

- Where: Universal RP 17.7.0, `Runtime/Passes/PostProcess/DepthOfFieldBokehProcessPass.cs` L99-110; core 17.7.0,
  `Runtime/Volume/VolumeComponent.cs` L345-362.
- Steps: open `Bug Repros/23-urp-bokeh-blade-change-ignored`, menu Repro > Setup and Build Player, run
  `Builds/Repro.exe -autotest`, read Player.log. Or enter Play mode in `Assets/Scenes/Repro.unity`: a script switches Blade
  Count between 3 and 9 every 2 seconds; then resize the Game view.
- Actual: after Blade Count goes from 3 to 9 the picture does not change at all (0 of 518,400 pixels, 960x540) and the
  bokeh stays triangular; after resizing the window away and back, the same settings give nearly round bokeh (40,943
  pixels changed). Control: the same resize with Blade Count left at 3 changes 0 pixels.
- Expected: the bokeh shape follows the settings.
- Cause: the pass rebuilds its kernel only when `depthOfField.GetHashCode()`, the maximum radius or the aspect changes.
  In core 17.7 the parameter hash is `VolumeComponent.GetStateHash()`, whose documentation sends readers to
  `object.GetHashCode` for a stable key, so `GetHashCode()` stays the same when parameters change.
- Fix: compare `depthOfField.GetStateHash()`.
- Impact: blended, scripted or Play mode edits of the three blade settings do nothing until the frame height or aspect
  changes.

## C4. Kawase bloom blends with the remapped Scatter, so the slider covers 0.05-0.95 and jumps near 1

- Where: Universal RP 17.7.0, `Shaders/PostProcessing/Bloom.shader`, `FragKawase` (L184-202) and L18-27.
- Actual: the centre-tap blend is gated by `KawaseScatter < 0.999` (the raw slider value) but lerps by `Scatter`
  (`lerp(0.05, 0.95, scatter)`). At Scatter 0.998 every pass keeps about 5% of the unblurred centre; at 0.999 it drops
  to 0. The 8-bit image changes by mean 0.19 and max 4 levels in that one step, against 0.05 and max 2 for the step
  0.990 to 0.998 (Intensity 2, Threshold 0.5, 1920x1080).
- Expected: a continuous slider. Fix: lerp by `KawaseScatter`.
- Impact: low; at the default 0.7 the weight differs by 0.02.

## C3. `TemporalAA.hlsl`: `else` without `#` inside `#if UNITY_NO_LINEAR_COLORSPACE`

- Where: Universal RP 17.7.0, `Shaders/PostProcessing/TemporalAA.hlsl` L13-19.
- Actual: wherever that built-in define is set, the include fails ("syntax error: unexpected token 'else'" on D3D,
  vertex and fragment, and on Vulkan vertex; Vulkan fragment compiles with `TAA_GAMMA_SPACE_POST` redefined to 0).
  Gamma color space alone does not set it on D3D12 or Vulkan (compile check, PRB-F05).
- Expected: `#else`.
- Impact: none seen on D3D12 or Vulkan; only a platform that sets the define would show it.

## C6. Documentation: the Volume snippet for custom post-processing has its condition inverted

- Where: https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/with-volume
  (read 2026-12-23).
- Actual: `if (myVolume == null || !myVolume.IsActive()) s_SharedPropertyBlock.SetFloat("_Intensity", myVolume.intensity.value);`
  sets the property only when the volume is missing or inactive, and dereferences null in the first case. The page also
  says to change it in `AddRenderPasses`.
- Expected: `if (myVolume != null && myVolume.IsActive())`, as the generated template does with its early return.

## C2. `VolumeManager.OnVolumeComponentChanged` checks the global default profile twice (not a report yet)

- Where: core 17.7.0, `Runtime/Volume/VolumeManager.cs` L375: `new List<VolumeProfile> { globalDefaultProfile, globalDefaultProfile }`.
  `OnVolumeProfileChanged` just above checks `globalDefaultProfile` and `qualityDefaultProfile`, so the second entry
  looks meant to be `qualityDefaultProfile`.
- Only caller found: the Inspector's "Revert property" menu (`VolumeComponent.EditorOnly.cs` L28).
- Open: whether reverting a property in the URP Asset's own Volume Profile leaves the Scene view stale. Needs an
  interactive Editor.
