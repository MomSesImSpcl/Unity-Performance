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

## Templates and recipes rendered in URP

Same machine and versions; Universal Renderer in Forward+, HDR, 4x MSAA, Bloom threshold 1, Neutral tone mapping. The recipe code was taken from the topics by a script, so the pictures show the printed code. Every picture was opened and looked at, and the topics were corrected until the picture matched the text.

| Rendered | Observed |
| --- | --- |
| Six templates (`UrpUnlit`, `UrpLit`, `UrpToon`, `UrpSprite`, `UrpParticle`, `UguiEffect`) and `UrpFullscreen` | All passes compile, among them shadow, depth, normals and motion vectors; SRP Batcher compatible (the five surface shaders). Unlit, Lit and Toon in Forward+, Deferred and with Depth Priming, where the Toon outline disappears; sprites with the Universal and the 2D Renderer; UI with Mask, RectMask2D and CanvasGroup |
| 37 recipe scenes | Brushed metal, silk, velvet, hair, fur, glass balls and panes, gems, ice, liquids, lava, ocean, shore, waterfall, skies, flame, smoke, fireball, shield, hologram, cloak, portals, stencil room, weapon glow, card frame, grass, leaf, black hole, six full-screen looks |
| `CardTilt.cs` | `_Tilt` equals the slope of the view for three pointer positions |

**With and without the knowledge.** Two makers per task got the same request, one with these topics; two other reviewers per round marked the pictures from 1 to 10 without knowing which was which. One try per side is a hint, not proof. Card, portal and the first lake used an earlier state of the topics.

| Task | With, reviewer 1 / 2 | Without, reviewer 1 / 2 |
| --- | --- | --- |
| Holographic card | 8.5 / 7.5 | 8 / 8 |
| Magic portal | 8.5 / 8 | 8 / 8.5 |
| Calm lake, first round | 6 / 5.5 | 7.5 / 8 |
| Calm lake, new maker with the corrected water recipe, two new reviewers | 8 / 8 | 6 / 6 (the same lake as before) |

Card and portal are ties. The first lake made with the knowledge was clearly worse: wide white highlights and foam scraps on open water made it look choppy. The water recipe now names both, and the lake made from it was clearly better. The marks of the unchanged lake moved by 1.5 to 2 between the rounds: compare within a round only.

**`UrpUnlit` as a sky.** With its `LightMode` tag `SRPDefaultUnlit` nothing is drawn; without the tag the sky appears. Tested with all five passes and with the color pass alone, in Forward, Forward+, Forward+ with Depth Priming, Deferred and Deferred+: only the tag decides. As an object the file draws the same pixels with and without the tag in these five. It keeps its tag, because the same test in the 2D Renderer gave black pictures, even for Unity's own sky, and so proves nothing. The sky recipe says to delete the tag; its three pictures were made that way. The Unlit graph writes no tag unless Keep Lighting Variants is on (URP 17.7 source; no graph was rendered as a sky). In the night picture a fine dot pattern stays in the low aurora.

**Two faults of the test set-up** made earlier pictures wrong, and both can happen in any project:
- Depth Texture Mode After Transparents, the default of a newly created Universal Renderer, gives transparent shaders an empty depth texture.
- A camera that renders into an ARGB32 texture cuts light above 1 before Bloom and tone mapping, because URP takes the format of the target. The knowledge now asks for a half-float target.

**Not rendered**: `UrpUnlit` in the 2D Renderer, hair cards, wireframe, scan pulse, X-ray, a portal with a second camera, the opening of the magic circle, rivers, and the recipes that say "rendered outside Unity"; nothing in HDRP, on Metal, Vulkan or mobile, or in a Player build.

## Captures actually viewed

Of the native checks above:

- [Atlas outline](evidence/atlas-outline.png): cyan interior, white dilation, no magenta neighbor
- [Canvas full](evidence/canvas-full.png), [faded](evidence/canvas-faded.png): real clipped red Image, visibly darker inherited fade
- Not kept: two pipeline gradients, rainbow stripes, color bars, a progress bar and a compute gradient

These captures are deliberately simple mechanism fixtures. They do not prove professional artwork quality, physical material calibration, text readability, shader variant inclusion in Player or broad renderer/device compatibility. [Remaining gaps](limits.md).

## Repository checks

`node scripts/validate-skills.cjs` checks size budgets, links, manifests, hooks and which topics a request opens, including everyday wording and unrelated card, shield or outline requests.

The test sources are in the Git history (commit cb518d0). Full native logs and cached external sources remain outside the repository. No Frame Debugger capture, Player build, profiling or target-device acceptance was performed in this shader task.
