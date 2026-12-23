# PPA-29: Underwater, desert, arctic, toxic and monochromatic

Follow [conventions](conventions.md). Goal: coherent environmental mood grounded in actual scene lighting/materials/visibility. Region geometry, weather/particles and supported fog/water systems establish spatial cues; post alone doesn't create a climate.

| Variation | Palette / exposure / shadows-highlights / effects |
| --- | --- |
| Underwater | Water-medium absorption/scattering and world/surface interaction; retain readable distances, shaped highlights and protected UI; [volume-ray fog/distortion](environment-underwater.md), restrained local grade/caustics |
| Desert | Bright motivated sun/bounce and suitable surface materials; preserve sunlit detail and cool/warm shadow separation; moderate grade, atmosphere/dust and local heat haze, not a universal yellow wash |
| Arctic | Snow/ice light transport/material response and environment values; preserve bright-surface detail/neutral reference and readable cold shadows; restrained cool grade, weather/frost lens only when motivated |
| Toxic | Authored materials/lighting/airborne cues and redundant hazard symbols; chosen limited palette with useful contrast; local fog/status grade, controlled noise/distortion and clean recovery |
| Monochromatic | Designed luminance hierarchy and channel/ramp response; a chosen hue/duotone rather than merely zero saturation everywhere; preserve material/semantic separation with shape/value cues |

**Artistic starts:** stable tone mapper/reference exposure, Temperature within ±10 and Saturation changes within ±10 as an exploratory grade; actual visibility/density from world units and intended range. Do not copy these values as universal environment presets. Auto adaptation is pipeline-specific; URP fixed physical exposure and Post Exposure differ from HDRP adaptation.

Built-in overrides provide numeric palette/tonal blends; world/local effects use [fog](environment-fog.md), [lens/weather](environment-lens-weather.md) and explicit [masks/depth](../post-processing-authoring/masks-inputs.md). Graph/HLSL equations transfer only with the correct camera/projection/output domain. Post order and UI/transparency inclusion remain explicit.

Runtime transitions blend region weights/parameters smoothly, isolate player-local statuses and reset camera/history at cuts/teleports. Swapping LUT/enum values isn't a smooth crossfade. Low: scene light/material + supported grade; richer: actual media/geometry/weather and controlled image effects.

Verify inside/outside boundaries, surface crossing, midday/dark variants, bright ramps, grayscale readability, UI/hazard symbols and changing projection. Global tint on objects outside the medium signals a mask/ownership issue; flat snow/highlights can be exposure/format/tone clipping. [Existing screen-space and grading authority](../post-processing/screen-space-effects.md).

Sources: [6.7 grading/Volume reference](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list), [color management](https://chrisbrejon.com/cg-cinematography/chapter-1-color-management/).
