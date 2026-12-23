# Shader creation validation

Executed in **Unity 6000.7.1f1**, URP/HDRP/Shader Graph **17.7**, linear project color space, Windows **Direct3D12**, **NVIDIA GeForce GTX 1080 Ti**. These are bounded authoring checks, not performance benchmarks or production visual certification.

## Executed native checks

| Increment | Observed result | Limits |
| --- | --- | --- |
| Pipeline prepare | URP and HDRP exit 0; public pipeline assets created and original gradient imported | Disposable projects; no changes to user Unity projects/license configuration |
| Pipeline renders | URP and HDRP exit 0; explicit render requests, nonbackground/monotonic green assertions; both PNGs viewed | HDRP default processing produces glow/color differences; not a neutral equivalence test |
| Selected Graph imports | 13 local assets across all 11 requested sample sets: 11 Shader Graphs and 2 Sub Graphs | Read-only structure study plus actual dependency import; not all sample files |
| Default pass compilation | `ShaderUtil.CompilePass(material, pass, true)` for each selected Graph and exact documented URP template; no shader errors; exit 0; 14 report rows including 2 import-only Sub Graphs | Current default material variant and active D3D12 API; not every keyword variant/API. |
| Original fragment fixtures | Exit 0: a phase value shifts rainbow stripes outside a protected rectangle, a fixed line cuts the bottom, a sprite outline excludes the magenta atlas neighbor, four hard-coded color bars and a progress bar are drawn | Math fixtures rendered with Graphics.Blit. They do not test a view-dependent foil, a noise dissolve or a palette texture lookup; the progress corners are ellipses |
| Original compute kernel | Exit 0: exact [documented kernel](../../knowledge/shader-authoring/compute.md), 19x13 output, 8x8 groups, **all 247 pixels** within 0.0001 numeric tolerance | Gradient dispatch/output, not simulation stability |
| Actual Canvas sample | Exit 0: real Image with installed Simple Button Graph; red tint, RectMask2D clip, CanvasGroup alpha 1→0.5; captured red ratio 0.729885 | Screen Space Camera only. Display-encoded capture ratio is not linear alpha=0.5; no Overlay/TMP/UITK/stencil-nesting claims |

Two external Graph assets were inspected structurally only (15 total structures). No external Graph assets entered repository deliverables. Public API signature checked against UnityCsReference 6000.7.1f1; graph material/pass/property names come from the actual imported assets.

## Captures actually viewed

- [Atlas outline](evidence/atlas-outline.png): cyan interior, white dilation, no magenta neighbor
- [Canvas full](evidence/canvas-full.png), [faded](evidence/canvas-faded.png): real clipped red Image, visibly darker inherited fade
- Not kept: two pipeline gradients, rainbow stripes, color bars, a progress bar and a compute gradient

The captures are deliberately simple mechanism fixtures. They do not prove professional artwork quality, physical material calibration, text readability, shader variant inclusion in Player or broad renderer/device compatibility. [Remaining gaps](limits.md).

## Repository checks

`node scripts/validate-skills.cjs` checks size budgets, links, manifests, preservation, hooks and retrieval behavior. Added cases cover the brief's representative creation requests plus glowing mobile sword selectivity, unrelated C#/card logic and session deduplication. [The file map](coverage.md) lists the 362 effects of the brief. Native evidence and source/coverage consistency are reviewed separately from routing success.

The test sources are in the Git history (commit cb518d0). Full native logs and cached external sources remain outside the repository. No Frame Debugger capture, Player build, profiling or target-device acceptance was performed in this shader task.
