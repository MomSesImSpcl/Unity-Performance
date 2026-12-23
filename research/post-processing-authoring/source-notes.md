# Scoped sources, corrections and licensing

Source retrieval and selected-section review are distinct. [Inventory](sources.md) accounts for all 60 brief URLs plus 20 additional references. Prior optimization findings already on main are reused as repository evidence; they were not relabeled as new native results.

## Unity 6.7 / packages 17.7

- Add Post-processing/Volumes/Overrides and low-code Fullscreen pages: camera toggle, Volume mask, explicit override state, global/local/default profile distinction, exact grayscale Dot/Lerp node path and feature assignment. Fetch Color Buffer binds current `_BlitTexture`; Requirements Color is opaque-only. Custom events determine transparency/UI contents.
- All 18 linked effect-reference pages retrieved; relevant control sections reviewed, plus DoF's two child pages. Some are landing pages or contain contradictions; installed implementation is the version authority. The Tonemapping HDR-output section was only selectively reviewed; no complete calibrated HDR presentation acceptance is claimed.
- **Bloom intensity discrepancy:** manual describes 0–1, installed Bloom.cs is MinFloatParameter >=0. New guidance does not invent a hard upper bound. Threshold is gamma-space Inspector brightness; artistic starting values are labeled.
- **Motion Blur discrepancy:** old sentence “URP only blurs camera motions” conflicts with 6.7 Camera and Objects mode. Source MotionBlur.cs confirms CameraOnly and CameraAndObjects; new guidance retains the source-backed modes.
- **Screen-space flare discrepancy:** a page asks for nonzero Bloom intensity, while 17.7 schedules the needed pyramid for active screen-space flares without requiring nonzero bloom composite, as existing main research records. Source/observed effective state takes precedence; this task did not run a flare image test.
- Tonemapping.cs: None, Neutral, ACES, AgX; AgX Contrast/Mid Grey fields/ranges/defaults checked. ExposureVolume supports Fixed; custom adaptation is not a stock URP histogram override. ColorAdjustments Post Exposure is a grading-stage multiplier, not equivalent to changing scene exposure before all effects.
- ColorLookup.cs ValidateLUT: N matches active URP asset, width=N², height=N, 2D and nonsRGB. PostProcessing/Common.hlsl ordinary SDR user lookup uses sRGB round trips. A linear texture container does not define a scene-linear HDR lookup domain. Texture selection does not interpolate two LUT tables.
- Core Volume.cs/profile/manager/parameter code: profile clones component instances; sharedProfile remains shared; reflection finds private serialized VolumeParameter fields; priorities/weights/overrideState are distinct. Profile/component resources need explicit ownership. Defaults cached by the framework are not a general runtime animation surface.
- NewPostProcessVolumeComponent/NewPostProcessRendererFeature source inspected selectively: default intensity 1 and null-unsafe Dispose need review. The documentation's condensed conditional/property snippet is malformed/misleading; independent example uses explicit gate and neutral default 0.
- RenderGraphUtilsBlit documents deferred execution: two recorded passes cannot safely share one mutated material/MPB value. MPB textures can hide undeclared dependencies. Independent example captures scalar values and schedules one pass per camera graph; its declared scope is one final Base Game camera.
- **2D setup finding:** bare CreateInstance<Renderer2DData> has m_PostProcessData=null. Editor Renderer2DMenus/Renderer2DDataEditor explicitly assigns/toggles post data. The probe's first 2D image remained colored despite camera/Volume enable; assigning the version-checked Editor property fixed it. This is a generator/setup omission, not evidence that 2D post is unsupported.

## Selected official and external Graph structures

Read-only concatenated-JSON parsing follows GraphData node/edge references and active targets/subtargets, excluding orphan records. This is research inspection, not a supported arbitrary Graph generator API. The summaries were not kept in the repository.

- Official ProductionReady PostProcess: HalfTone 38 nodes/46 edges; EdgeDetection 79/106; RainOnLens 9/7; Underwater 101/126; VHS 104/118. All active UniversalFullscreen targets. Their 12-file dependency closure was staged only in the disposable local project, with .meta files; all five actual default material variants/passes compiled. No sample visuals are claimed accepted.
- External Cyanilux CRT: 89 nodes/101 edges, UniversalFullscreen, exposed warp/scanline/distortion/static controls. External SimplePostEffects Monochrome: 10/6, UniversalUnlit legacy target, MainTex/Threshold. Neither external asset was imported or redistributed.

## Pinned repository studies

| Repository / revision | Scope / license boundary |
| --- | --- |
| keijiro/SimplePostEffects `6410ef51532691b9bd7d85782ad5fc6a9d7fa463` | README, PostEffectFeature.cs and Monochrome Graph structure; LICENSE read (Unlicense). Old Execute/Blit host isn't copied into new 6.7 integration |
| Cyanilux/URP_RetroCRTShader `ccd515c616f409e7aabda4fd02a46fa97317de10` | README, CRT Graph structure, LICENSE.md read (MIT). 2022+ fullscreen design is not 17.7 runtime proof. Keyword inclusion advice treated as a build requirement, not a universal mandate to replace all shader_feature |
| 8izips/PostProcessingURP `48529b3a54fc781e093899804436049533ee7f1e` | README and GrayscaleCSRenderFeature.cs; LICENSE read (MIT). Its own migration states offline checks, no recorded native run; no imported acceptance inferred. Source snapshots, array/compute/fallback ownership were studied, not the whole library |
| Unity-Technologies/UniversalRenderingExamples `9ee7adab35ab42ae42f63e9127de9944dc3858fd` | README only plus listed conceptual examples. README explicitly says unsupported Unity 2022+; Gradient Fog is a historical lead. Repository license metadata absent, external assets not reused |

License metadata does not license every nested shader/art asset. No external shader/Graph/texture/model/sample source assets enter the deliverable. Unity installed package sample source stays local under its Unity Companion License; concise structural metadata and original probe captures are published. Original templates/probes/guidance are independently written.

## Written mathematical/artistic studies

- Brejon color-management selected scene-linear/display-linear/tone passages and picture-formation tonality/gamut discussion. Artistic/evaluative opinions are not universal parameter prescriptions; Unity's supported output path remains the implementation authority.
- LearnOpenGL physically based bloom selected threshold/filter/composite discussion; transfer principles, not GLSL framebuffer integration. Other catalog chapters/homepages remain retrieval/reference leads, not claimed exhaustive reviews.
- Lettier pixelization and chromatic-aberration construction inspected: cell-center sampling and separated channel UV offsets; tutorial values are artistic demonstrations. Roystan selected depth/normal neighborhoods/edges: transfer the data/edge idea, replace the old host and use 17.7 decoders.
- Ilett Mystery Dungeon selected hatching/anchor/motion and outline sections: object versus screen strokes are different designs. Old “no culling dropdown” workaround is historical, not current Graph capability guidance. No tutorial art/media was copied or treated as a new accepted visual result.

ShaderToy 403 and GPU Gems 2 contributor locator 404 remain explicit access gaps. Homepages/redirects and uninspected repository/profile locators are research leads. No videos, private documents, protected content or media were downloaded to bypass display/access restrictions.
