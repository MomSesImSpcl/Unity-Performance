# Bug report drafts

Drafts for Mark to send. Nothing here was filed by an agent. Each Unity report has its own isolated repro
project in `C:\Unity Projects\Bug Repros\` (only Assets, Packages, ProjectSettings).

Candidates found by source reading (17.7.0). Each needs its probe before it becomes a report; state per row.

| # | Package, file | Defect (source evidence) | Repro plan | State |
| :- | :------------ | :----------------------- | :--------- | :---- |
| C1 | URP, `Editor/RendererFeatures/NewPostProcessRendererFeature.cs.txt` L36-37, L68-72 | `Create` builds the pass only `if (m_Material)`; `Dispose` calls `m_FullScreenPass.Dispose()` without a null check, so a feature made from the template with no material throws `NullReferenceException` when the pipeline is disposed. In the Editor `Create` loads a default material, so a player (or a missing default asset) shows it | PP3 item 3: Development player, template feature with the material field empty, quit; read Player.log | open (PP3) |
| C2 | core, `Runtime/Volume/VolumeManager.cs` L375 | `OnVolumeComponentChanged` builds `{ globalDefaultProfile, globalDefaultProfile }`; `OnVolumeProfileChanged` checks `qualityDefaultProfile`, so the second entry should be it. Only caller: the Inspector's "Revert property" context menu (`VolumeComponent.EditorOnly.cs` L28), which also calls it before `ApplyModifiedProperties`, so the evaluation may read the old value anyway | Editor only: revert a property of a component in the URP Asset's Volume Profile, check whether the Scene view updates. Low impact; needs an interactive Editor | open (Editor check) |
| C3 | URP, `Shaders/PostProcessing/TemporalAA.hlsl` ~L9-20 | `else` without `#` between `#define TAA_GAMMA_SPACE_POST 1` and `#define TAA_GAMMA_SPACE_POST 0` inside `#if UNITY_NO_LINEAR_COLORSPACE`: in Gamma color space the stray token and the redefinition reach the compiler | PP3 item 2: compile TAA with Gamma color space | open (PP3) |
| C4 | URP, Bloom Kawase blend | Kawase blend reads `Scatter` where `KawaseScatter` is expected (URS-F09) | PP3 item 1: compare Kawase output at Scatter 0.7 vs a changed KawaseScatter | open (PP3) |
| C5 | URP, Bokeh DoF kernel cache | kernel rebuilt when `GetHashCode` of the settings changes, possibly every frame (URR-F39) | PP3 item 5: Profiler, Bokeh with static settings | open (PP3) |
| C6 | Manual, custom post effect page | the with-volume snippet's condition is inverted and dereferences null (CPU) | read the 6.7 page again, draft a docs feedback | open (docs) |
