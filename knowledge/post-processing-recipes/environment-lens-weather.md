# PPA-16: Rain, droplets, frost, haze and weather lenses

Follow [conventions](conventions.md). Goal: camera/lens/environment contact cues. Choose lens-fixed overlay versus world-local heat/fog/particles; they should move differently. Inputs: scene color, optional filtered image, linear mask/normal/flow textures and environment state.

**Controls:** `_Wetness`/`_Frost` [0,1], `_OffsetPixels`, `_BlurStrength`, `_Tint`, `_DropScale`, `_FlowSpeed`, `_Phase`. Artistic start: low coverage with 1–2 pixel local displacement, then tune. Numeric masks/flow must use linear import; authored color textures use intended decoding.

**Graph droplet/condensation:** stable lens UV → drop cell/noise or authored coverage → normal/slope field → masked source UV offset; Lerp clear/blurred source by a separate fogged-region mask. HLSL equivalent guard-normalizes gradients, samples the correct current color and preserves alpha. A mask alone doesn't produce blur without a real filtered input. [Filter](../post-processing-authoring/spatial-filters.md), [distortion](../post-processing-authoring/distortion.md).

**Frost/snow:** edge-growing crack/noise/distance mask → pale tint/blur/highlight, with readable center and recovery envelope. This simulates a lens/screen layer; world snow accumulation/footprints need scene material/geometry/persistent field. Rain streak particles, airborne dust and smoke similarly require a scene system when parallax/occlusion matters.

**Heat haze:** a local world/object/vector mask displaces relevant background; full-screen heat shimmer is an art approximation. Foreground may be pulled into the background because screen sampling doesn't know the hidden image. Opaque-only source misses transparents; choose current image/event or a separate owned distortion buffer deliberately.

**Weather transition:** blend environment Volume density/palette, lens coverage and scene weather state together without forcing every camera to share one wetness history. Mask/phase should persist across ordinary frame updates and reset on teleport/scene/state changes when intended. [Lifecycle](../post-processing-authoring/effect-lifecycles.md).

Low: authored overlay/tint; richer: coherent droplet field, filtered refraction and world weather/particles. Verify movement anchor, mask endpoints, sharp text, source edges, bright lights, camera cut/resize and concurrent statuses. Static lens droplets moving with world geometry indicate the wrong space. [Existing haze/UI blur authority](../post-processing/blur-backgrounds-ui.md).

Sources: installed 17.7 Production Ready RainOnLens sample (scoped structure study); [existing water/refraction](../authoring/shaders-water-refraction.md).
