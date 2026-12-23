# Native authoring checks and repository validation

Unity **6000.7.1f1**, URP/core/Shader Graph **17.7**, linear projects, **Windows D3D12 / NVIDIA GTX 1080 Ti**. Original functional/image probes, not a benchmark campaign. Existing optimization measurements on main remain separate evidence.

| Increment | Observed result | Boundary |
| --- | --- | --- |
| Prepare | UniversalRendererData and Renderer2DData projects prepared, exit 0 | New disposable projects, existing license; no user Unity project/licensing changes |
| Built-ins / Volumes | Exit 0: actual camera Post Exposure 0→+1 brightens (green 0.404→0.804); vignette edge darkens while center remains. Effective stack checks clone isolation/local half-weight priority/overrideState/mask | Selected built-ins and finite Volume cases, not every effect/parameter |
| Custom Render Graph | Exit 0: original component/feature/shader, repeated Create; neutral (0.303,0.404,0.152)→gray (0.365 each)→restored neutral | One final Base Game camera, pre-post |
| Color Lookup | Exit 0: identity table within 0.02 numeric tolerance; R/B-swapped output matches expected channels within 0.025; mismatched N rejected | In-memory 32³ strip. Initial fixture lifetime failure corrected before acceptance |
| 2D Renderer | Exit 0: actual green SpriteRenderer→grayscale with Color Adjustments; orthographic camera | Initial post-data omission corrected; other 2D depth/features untested |
| Compute | Exit 0: 19x13, 8x8 groups, **all 247 pixels** checked, HDR-valued input and alpha 0.4, tolerance 0.0002 | Isolated 2D kernel, not camera integration |
| GPU image math | Exit 0: exact pixel-cell centers, shockwave center/ring/exterior checks, 32768 white pixels for half-coverage ordered dither, expected red/blue/green feedback and reset | Isolated Graphics.Blit formulas, not reprojection/temporal manager |
| Official Graphs | Exit 0: selected HalfTone, EdgeDetection, RainOnLens, Underwater, VHS imported with 12-file dependency closure; all current default passes compiled using ShaderUtil.CompilePass | No external Graph import or all-variant/API/sample visual acceptance |

See finite [text reports and checksums](evidence/manifest.json), [graph structure data](sample-structures.json), [original sources/reproduction](validation/README.md) and [limits](limits.md). Raw Editor logs, source caches, account/license data and external source assets remain outside the repo.

## Captures actually viewed

All **18** published PNGs were viewed. They are simple diagnostics; linear/numeric captures are not calibrated display-reference artwork and PNGs clip/quantize HDR values. Numeric assertions use original floating-point output independently.

- [Neutral](evidence/neutral.png), [Post Exposure +1](evidence/exposure-plus-one.png), [vignette](evidence/vignette.png)
- [Custom neutral](evidence/custom-neutral.png), [grayscale](evidence/custom-grayscale.png), [restored](evidence/custom-restored.png)
- [LUT original](evidence/lut-original.png), [identity](evidence/lut-identity.png), [R/B swap](evidence/lut-swapped.png)
- [2D sprite neutral](evidence/sprite-neutral.png), [2D grayscale](evidence/sprite-grayscale.png)
- [Compute grayscale](evidence/compute-gray.png)
- [Pixel grid](evidence/pixel-grid.png), [shockwave](evidence/shockwave.png), [ordered dither](evidence/ordered-dither.png)
- [Feedback step one](evidence/feedback-purple.png), [step two](evidence/feedback-sequence.png), [reset](evidence/feedback-reset.png)

## Repository checks

Baseline: 453 topics, 1378 preserved lines, 10 existing dropped navigation lines. Final topic set adds 60 topics (30 foundations/integration, 29 consolidated effect/style families plus conventions). All existing budgets and preservation checks remain unchanged. The [coverage matrix](coverage.md) maps **411** explicit Phase 3–5 bullets, including effect/style names and generic format/integration requirements; mapping is not native execution.

The validator exercises all 14 Phase-8 example requests plus a cozy style, narrow low-health selection, unrelated C#/theme words and session deduplication. Existing performance-intent examples remain covered; a plain “profile” noun does not request profiling. Normal creation requests do not load the GPU review checklist or entire recipe category.

Final `node scripts/validate-skills.cjs`: **513 topics, 1378 preserved lines, 10 existing dropped navigation lines, errors []**. Strict plugin validation passed with a pre-existing missing-icon advisory. Finite source/coverage/research-link/recipe-ID/exact-template/evidence checks passed, including 43 checksummed files. New topic maximum 3318 B; all budgets unchanged. No helper implementation changed. These checks do not upgrade source review to device/production acceptance.
