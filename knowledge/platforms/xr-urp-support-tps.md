## XR: temporal pixel synthesis, URP feature support [XR]

Open when choosing anti-aliasing or upscaling on Meta headsets, or when a URP feature misbehaves in XR. Checklist: [XR URP settings](xr-urp-untethered.md).

### Temporal pixel synthesis (TPS)
- **TPS** (Meta runtime, Vulkan, single-pass instanced) moves anti-aliasing and upscaling into the compositor; URP then drops its TAA and upscalers. It saves GPU time only through a URP Render Scale below 1 that you set yourself. Unity's guide: Deferred needs it; with Forward, TPS suits simple geometry (its motion-vector pass grows with geometry), upscaling or Application SpaceWarp (same motion vectors), MSAA suits complex geometry. Custom shaders need an `XRMotionVectors` pass or they smear.
- Runtime control: `MetaTemporalPixelSynthesisFeature.SetPixelSynthesis` (start from `PixelSynthesisFrameParams.Default`, for example on camera cuts), `ClearPixelSynthesis` to return to defaults. Submitting 16-bit depth removes the stencil exclusion of transparent pixels.

### Unsupported or different in URP XR
- Unsupported in XR: orthographic projection, Physical Camera values (ignored), Screen Space - Overlay canvases (mirror view only; use World Space), per-light Soft Shadows Quality on Meta (use the URP Asset value).
- Unsupported on untethered devices: STP, split-screen or partial-viewport cameras, VRS while foveated rendering is on.
- TAA needs MSAA off in the URP Asset and keeps its limits (no camera stacking, no dynamic resolution); with TPS active URP ignores TAA. URP draws the provider's occlusion mesh before opaques and post-processing only over the visible area (`XRSRPSettings.useVisibilityMesh`).

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/xr/graphics/render-pipeline-compatibility, https://docs.unity.com/en-us/engine/6000.7/manual/xr/graphics/tps/introduction, https://docs.unity.com/en-us/engine/6000.7/manual/xr/graphics/tps/configure, https://docs.unity.com/en-us/engine/6000.7/manual/xr/graphics/tps/issues-troubleshooting
