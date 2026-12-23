# Shader creation validation

Executed in **Unity 6000.7.1f1**, URP/HDRP/Shader Graph **17.7**, linear project color space, Windows **Direct3D12**, **NVIDIA GeForce GTX 1080 Ti**. These are bounded authoring checks, not performance benchmarks or production visual certification.

## Executed native checks

| Increment | Observed result | Limits |
| --- | --- | --- |
| Pipeline prepare | URP and HDRP exit 0; public pipeline assets created and original gradient imported | Disposable projects; no changes to user Unity projects/license configuration |
| Pipeline renders | URP and HDRP exit 0; explicit render requests, nonbackground/monotonic green assertions; both PNGs viewed | HDRP default processing produces glow/color differences; not a neutral equivalence test |
| Selected Graph imports | 13 local assets across all 11 requested sample sets: 11 Shader Graphs and 2 Sub Graphs | Read-only structure study plus actual dependency import; not all sample files |
| Default pass compilation | `ShaderUtil.CompilePass(material, pass, true)` for each selected Graph and exact documented URP template; no shader errors; exit 0; 14 report rows including 2 import-only Sub Graphs | Current default material variant and active D3D12 API; not every keyword variant/API. [Report](evidence/sample-compilation.json) |
| Original fragment fixtures | Exit 0: phase changes foil, protected region stays stable, dissolve removes bottom, cyan sprite/white outline excludes magenta atlas neighbor, palette bins and rounded progress coverage correct | Independent math fixtures rendered with Graphics.Blit; not complete SpriteRenderer/card/UI integration |
| Original compute kernel | Exit 0: exact [documented kernel](../../knowledge/shader-authoring/compute.md), 19x13 output, 8x8 groups, **all 247 pixels** within 0.0001 numeric tolerance | Gradient dispatch/output, not simulation stability |
| Actual Canvas sample | Exit 0: real Image with installed Simple Button Graph; red tint, RectMask2D clip, CanvasGroup alpha 1→0.5; captured red ratio 0.729885 | Screen Space Camera only. Display-encoded capture ratio is not linear alpha=0.5; no Overlay/TMP/UITK/stencil-nesting claims |

The 13 selected local assets are listed in [sample inventory](sample-inventory.json). Two external Graph assets were inspected structurally only (15 total structures). No external Graph assets entered repository deliverables. Public API signature checked against UnityCsReference 6000.7.1f1; graph material/pass/property names come from the actual imported assets.

## Captures actually viewed

- [URP gradient](evidence/urp-gradient.png), [HDRP gradient](evidence/hdrp-gradient.png)
- [Foil phase A](evidence/foil-a.png), [phase B](evidence/foil-b.png): different spectrum, identical protected gray region, removed bottom and warm retained edge
- [Atlas outline](evidence/atlas-outline.png): cyan interior, white dilation, no magenta neighbor
- [Palette](evidence/palette.png): black/red/green/blue bands
- [Rounded progress](evidence/rounded-progress.png): green fill, dark track, rounded transparent exterior
- [Compute](evidence/compute.png): small deterministic red/green gradient, numerically checked independently
- [Canvas full](evidence/canvas-full.png), [faded](evidence/canvas-faded.png): real clipped red Image, visibly darker inherited fade

The captures are deliberately simple mechanism fixtures. They do not prove professional artwork quality, physical material calibration, text readability, shader variant inclusion in Player or broad renderer/device compatibility. [Remaining gaps](limits.md).

## Repository checks

`node scripts/validate-skills.cjs` checks size budgets, links, manifests, preservation, hooks and retrieval behavior. Added cases cover the brief's representative creation requests plus glowing mobile sword selectivity, unrelated C#/card logic and session deduplication. [Coverage data](coverage.json) maps all **362** explicit section-7 family/host bullets to existing topic files; the recipe set contains unique IDs SRA-01–39. Native evidence and source/coverage consistency are reviewed separately from routing success.

Final repository result: **522 topics, 1378 preserved lines, 10 existing dropped navigation lines, errors []**. All budgets are unchanged (new topic maximum 3229 B). `claude plugin validate . --strict` passed with a pre-existing missing-icon advisory. Finite consistency checks passed for all source rows, coverage targets, research links, recipe IDs and equality of the two tested documentation code blocks. No helper-index implementation changed.

Original test sources and extraction/staging instructions live in [validation fixtures](validation/README.md); evidence checksums are in [manifest](evidence/manifest.json). Full native logs and cached external sources remain outside the repository. No Frame Debugger capture, Player build, profiling or target-device acceptance was performed in this shader task.
