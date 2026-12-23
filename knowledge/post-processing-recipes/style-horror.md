# PPA-26: Horror, psychological unease, abandoned and dystopian

Follow [conventions](conventions.md). Goal: deliberate uncertainty/atmosphere while retaining required gameplay cues. Scene lighting, composition, material age, environment/audio/animation and threat placement create the foundation; post cannot supply all narrative mood.

**Base artistic sweep:** stable tone mapper, expose the required subject/path, Contrast +5–15, modest desaturation (e.g. -10), optional low vignette/grain. These are suggestions. Lowering Exposure until enemies disappear is not a universal horror recipe; protect useful shadow levels and display variance.

| Variation | Scene / palette / stack |
| --- | --- |
| Horror | Motivated pools of light, strong shape hierarchy; limited palette, deep but navigable shadows and restrained highlights; mild grade/fog/vignette, contextual feedback |
| Psychological horror | Stable readable base scene with deliberate local deviations; controlled color/echo/scan/warping episodes rather than constant arbitrary full-screen jitter |
| Abandoned environment | Aged materials, dust/overgrowth and light shafts/reflections that match the location; restrained earthy/cool palette, atmosphere and selective practical-light glow |
| Dystopian | World architecture/prop/lighting design first; chosen industrial/neon/bleached palette, intentional midtone contrast and controlled bright sources; no required green filter |

Temperature/tint should reinforce motivated scene lighting; split-tone shadows/highlights without recoloring every semantic indicator. Film texture or chromatic fringes are optional presentation choices, not prerequisites for fear. For altered perception use [status](gameplay-status.md), [temporal art](temporal-art.md) or [glitch](glitch.md) with bounded events and recovery.

Custom Graph/HLSL uses explicit masks, distortion/filter/history resources and [lifetime policy](../post-processing-authoring/effect-lifecycles.md). Keep Base/region/feedback independent; effects must clear after scene/respawn/owner changes. A full-screen black/white flash needs user-adjustable intensity/reduced-effects options.

Low: scene light/material design + supported grade/vignette; richer: true atmosphere, contextual masks and narrative state-aware effects. Unity built-in order stays fixed; UI/text may need later sharp presentation.

Verify low-end/dark displays, bright contrast transitions, camera movement, necessary threat recognition, UI and overlapping damage/status feedback. Crushed blacks, halation haze and heavy blur can make a scene unreadable rather than tense. [Accessibility](../post-processing-authoring/accessibility.md), [existing diagnosis](../post-processing/postfx-diagnosis.md).

Sources: [Unity effect reference](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list), [picture formation](https://chrisbrejon.com/articles/what-makes-a-good-picture-formation/).
