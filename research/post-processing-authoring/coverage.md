# Coverage matrix

All **411 explicit bullets** in required knowledge coverage (Phase 3), reusable building blocks (Phase 4) and troubleshooting (Phase 5) are mapped, including effect/style names and format/integration requirements. Mapping means written construction guidance, not that every effect/style was run. See [native evidence](validation.md), [limits](limits.md) and [conventions](../../knowledge/post-processing-recipes/conventions.md). The 14 Phase-8 example requests also have routing tests.

## 1. Post-processing fundamentals

| ID / brief bullet | Topic |
| --- | --- |
| C001: What post-processing can and cannot achieve | [workflow](../../knowledge/post-processing-authoring/workflow.md) |
| C002: When to use post-processing | [workflow](../../knowledge/post-processing-authoring/workflow.md) |
| C003: When to use material shaders instead | [workflow](../../knowledge/post-processing-authoring/workflow.md) |
| C004: When to use lighting instead | [workflow](../../knowledge/post-processing-authoring/workflow.md) |
| C005: When to use particles instead | [workflow](../../knowledge/post-processing-authoring/workflow.md) |
| C006: When to use UI overlays instead | [camera-ui](../../knowledge/post-processing-authoring/camera-ui.md) |
| C007: Render pipeline differences | [pipeline-setup](../../knowledge/post-processing-authoring/pipeline-setup.md) |
| C008: HDR versus SDR | [color-science](../../knowledge/post-processing-authoring/color-science.md) |
| C009: Linear versus gamma color space | [color-science](../../knowledge/post-processing-authoring/color-science.md) |
| C010: Scene-referred versus display-referred effects | [color-science](../../knowledge/post-processing-authoring/color-science.md) |
| C011: Rendering order | [workflow](../../knowledge/post-processing-authoring/workflow.md) |
| C012: Injection points | [workflow](../../knowledge/post-processing-authoring/workflow.md) |
| C013: Depth texture availability | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C014: Normal texture availability | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C015: Motion vector availability | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C016: Screen-space coordinate systems | [distortion](../../knowledge/post-processing-authoring/distortion.md) |
| C017: World position reconstruction | [depth-world](../../knowledge/post-processing-authoring/depth-world.md) |
| C018: Camera-relative rendering | [depth-world](../../knowledge/post-processing-authoring/depth-world.md) |
| C019: Orthographic versus perspective cameras | [depth-world](../../knowledge/post-processing-authoring/depth-world.md) |
| C020: Transparent object limitations | [camera-ui](../../knowledge/post-processing-authoring/camera-ui.md) |
| C021: UI inclusion and exclusion | [camera-ui](../../knowledge/post-processing-authoring/camera-ui.md) |
| C022: Dynamic resolution | [validation](../../knowledge/post-processing-authoring/validation.md) |
| C023: XR compatibility | [validation](../../knowledge/post-processing-authoring/validation.md) |

## 2. Unity Volume system

| ID / brief bullet | Topic |
| --- | --- |
| C024: Global Volumes | [volumes](../../knowledge/post-processing-authoring/volumes.md) |
| C025: Local Volumes | [volumes](../../knowledge/post-processing-authoring/volumes.md) |
| C026: Volume profiles | [volumes](../../knowledge/post-processing-authoring/volumes.md) |
| C027: Volume priorities | [volumes](../../knowledge/post-processing-authoring/volumes.md) |
| C028: Blend distances | [volumes](../../knowledge/post-processing-authoring/volumes.md) |
| C029: Volume weights | [volumes](../../knowledge/post-processing-authoring/volumes.md) |
| C030: Volume layers | [volumes](../../knowledge/post-processing-authoring/volumes.md) |
| C031: Volume masks | [volumes](../../knowledge/post-processing-authoring/volumes.md) |
| C032: Camera triggers | [volumes](../../knowledge/post-processing-authoring/volumes.md) |
| C033: Default profiles | [volumes](../../knowledge/post-processing-authoring/volumes.md) |
| C034: Runtime profile instances | [runtime-volumes](../../knowledge/post-processing-authoring/runtime-volumes.md) |
| C035: Shared profile modification | [runtime-volumes](../../knowledge/post-processing-authoring/runtime-volumes.md) |
| C036: Custom Volume components | [volumes](../../knowledge/post-processing-authoring/volumes.md) |
| C037: Custom parameter interpolation | [volumes](../../knowledge/post-processing-authoring/volumes.md) |
| C038: Smooth transitions | [volumes](../../knowledge/post-processing-authoring/volumes.md) |
| C039: Combining multiple environmental effects | [volumes](../../knowledge/post-processing-authoring/volumes.md) |
| C040: Temporary gameplay effects | [effect-lifecycles](../../knowledge/post-processing-authoring/effect-lifecycles.md) |
| C041: Per-camera effects | [volumes](../../knowledge/post-processing-authoring/volumes.md) |
| C042: Multiplayer and split-screen handling | [volumes](../../knowledge/post-processing-authoring/volumes.md) |
| C043: Creating a Volume at runtime | [runtime-volumes](../../knowledge/post-processing-authoring/runtime-volumes.md) |
| C044: Accessing an existing Volume | [runtime-volumes](../../knowledge/post-processing-authoring/runtime-volumes.md) |
| C045: Changing an override | [runtime-volumes](../../knowledge/post-processing-authoring/runtime-volumes.md) |
| C046: Smoothly animating effect parameters | [runtime-volumes](../../knowledge/post-processing-authoring/runtime-volumes.md) |
| C047: Blending between different profiles | [volumes](../../knowledge/post-processing-authoring/volumes.md) |
| C048: Temporarily applying an effect | [effect-lifecycles](../../knowledge/post-processing-authoring/effect-lifecycles.md) |
| C049: Restoring the previous state | [effect-lifecycles](../../knowledge/post-processing-authoring/effect-lifecycles.md) |
| C050: Managing overlapping effects | [effect-lifecycles](../../knowledge/post-processing-authoring/effect-lifecycles.md) |

## 3. Built-in Unity effects

| ID / brief bullet | Topic |
| --- | --- |
| C051: Bloom | [builtin-bloom-flares](../../knowledge/post-processing-authoring/builtin-bloom-flares.md) |
| C052: Depth of field | [builtin-dof-motion](../../knowledge/post-processing-authoring/builtin-dof-motion.md) |
| C053: Motion blur | [builtin-dof-motion](../../knowledge/post-processing-authoring/builtin-dof-motion.md) |
| C054: Vignette | [builtin-lens](../../knowledge/post-processing-authoring/builtin-lens.md) |
| C055: Chromatic aberration | [builtin-lens](../../knowledge/post-processing-authoring/builtin-lens.md) |
| C056: Film grain | [builtin-lens](../../knowledge/post-processing-authoring/builtin-lens.md) |
| C057: Lens distortion | [builtin-lens](../../knowledge/post-processing-authoring/builtin-lens.md) |
| C058: Lens flares | [builtin-bloom-flares](../../knowledge/post-processing-authoring/builtin-bloom-flares.md) |
| C059: Panini projection | [builtin-lens](../../knowledge/post-processing-authoring/builtin-lens.md) |
| C060: White balance | [builtin-color-tools](../../knowledge/post-processing-authoring/builtin-color-tools.md) |
| C061: Color adjustments | [builtin-color-tools](../../knowledge/post-processing-authoring/builtin-color-tools.md) |
| C062: Color curves | [builtin-color-tools](../../knowledge/post-processing-authoring/builtin-color-tools.md) |
| C063: Color lookup | [lut-authoring](../../knowledge/post-processing-authoring/lut-authoring.md) |
| C064: Channel mixer | [builtin-color-tools](../../knowledge/post-processing-authoring/builtin-color-tools.md) |
| C065: Lift, gamma and gain | [builtin-color-tools](../../knowledge/post-processing-authoring/builtin-color-tools.md) |
| C066: Shadows, midtones and highlights | [builtin-color-tools](../../knowledge/post-processing-authoring/builtin-color-tools.md) |
| C067: Split toning | [builtin-color-tools](../../knowledge/post-processing-authoring/builtin-color-tools.md) |
| C068: Tone mapping | [tone-exposure](../../knowledge/post-processing-authoring/tone-exposure.md) |
| C069: Visual purpose | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C070: Appropriate situations | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C071: Required Unity settings | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C072: Important parameters | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C073: Parameter interactions | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C074: Practical starting values | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C075: Common effect combinations | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C076: Common mistakes | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C077: Troubleshooting | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C078: Performance references | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C079: Pipeline limitations | [conventions](../../knowledge/post-processing-recipes/conventions.md) |

## 4. Custom post-processing implementation

| ID / brief bullet | Topic |
| --- | --- |
| C080: Fullscreen Shader Graph | [fullscreen-graph](../../knowledge/post-processing-authoring/fullscreen-graph.md) |
| C081: Full Screen Pass Renderer Feature | [renderer-volume](../../knowledge/post-processing-authoring/renderer-volume.md) |
| C082: Custom ScriptableRendererFeature | [renderer-volume](../../knowledge/post-processing-authoring/renderer-volume.md) |
| C083: Custom ScriptableRenderPass | [renderer-volume](../../knowledge/post-processing-authoring/renderer-volume.md) |
| C084: Unity 6.7 Render Graph | [renderer-volume](../../knowledge/post-processing-authoring/renderer-volume.md) |
| C085: HLSL fullscreen shaders | [fullscreen-hlsl](../../knowledge/post-processing-authoring/fullscreen-hlsl.md) |
| C086: ShaderLab | [fullscreen-hlsl](../../knowledge/post-processing-authoring/fullscreen-hlsl.md) |
| C087: Custom Volume components | [renderer-volume](../../knowledge/post-processing-authoring/renderer-volume.md) |
| C088: Compute shaders | [compute](../../knowledge/post-processing-authoring/compute.md) |
| C089: Multi-pass rendering | [renderer-volume](../../knowledge/post-processing-authoring/renderer-volume.md) |
| C090: Persistent history textures | [temporal-history](../../knowledge/post-processing-authoring/temporal-history.md) |
| C091: Sampling scene color | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C092: Sampling depth | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C093: Sampling normals | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C094: Sampling motion vectors | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C095: Reconstructing world positions | [depth-world](../../knowledge/post-processing-authoring/depth-world.md) |
| C096: Reconstructing view positions | [depth-world](../../knowledge/post-processing-authoring/depth-world.md) |
| C097: Using screen-space UVs correctly | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C098: Handling reversed Z | [depth-world](../../knowledge/post-processing-authoring/depth-world.md) |
| C099: Depth linearization | [depth-world](../../knowledge/post-processing-authoring/depth-world.md) |
| C100: Camera texture inputs | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C101: Render texture creation | [renderer-volume](../../knowledge/post-processing-authoring/renderer-volume.md) |
| C102: Intermediate textures | [renderer-volume](../../knowledge/post-processing-authoring/renderer-volume.md) |
| C103: Material parameters | [renderer-volume](../../knowledge/post-processing-authoring/renderer-volume.md) |
| C104: Blitting | [renderer-volume](../../knowledge/post-processing-authoring/renderer-volume.md) |
| C105: Pass scheduling | [renderer-volume](../../knowledge/post-processing-authoring/renderer-volume.md) |
| C106: Runtime activation | [effect-lifecycles](../../knowledge/post-processing-authoring/effect-lifecycles.md) |
| C107: Resource cleanup | [effect-lifecycles](../../knowledge/post-processing-authoring/effect-lifecycles.md) |
| C108: Camera filtering | [renderer-volume](../../knowledge/post-processing-authoring/renderer-volume.md) |
| C109: Scene View and Game View behavior | [renderer-volume](../../knowledge/post-processing-authoring/renderer-volume.md) |

## 5. Cinematic and photographic effects

| ID / brief bullet | Topic |
| --- | --- |
| C110: Cinematic color grading | [cinema-film](../../knowledge/post-processing-recipes/cinema-film.md) |
| C111: Filmic tone mapping | [cinema-film](../../knowledge/post-processing-recipes/cinema-film.md) |
| C112: Film grain | [cinema-film](../../knowledge/post-processing-recipes/cinema-film.md) |
| C113: Film halation | [cinema-glow](../../knowledge/post-processing-recipes/cinema-glow.md) |
| C114: Diffusion | [cinema-glow](../../knowledge/post-processing-recipes/cinema-glow.md) |
| C115: Soft glow | [cinema-glow](../../knowledge/post-processing-recipes/cinema-glow.md) |
| C116: Bloom | [cinema-glow](../../knowledge/post-processing-recipes/cinema-glow.md) |
| C117: Cinematic bloom | [cinema-glow](../../knowledge/post-processing-recipes/cinema-glow.md) |
| C118: Anamorphic bloom | [cinema-glow](../../knowledge/post-processing-recipes/cinema-glow.md) |
| C119: Lens dirt | [cinema-glow](../../knowledge/post-processing-recipes/cinema-glow.md) |
| C120: Lens flares | [cinema-glow](../../knowledge/post-processing-recipes/cinema-glow.md) |
| C121: Anamorphic lens flares | [cinema-glow](../../knowledge/post-processing-recipes/cinema-glow.md) |
| C122: Light streaks | [cinema-glow](../../knowledge/post-processing-recipes/cinema-glow.md) |
| C123: Chromatic aberration | [cinema-optics](../../knowledge/post-processing-recipes/cinema-optics.md) |
| C124: Lens distortion | [cinema-optics](../../knowledge/post-processing-recipes/cinema-optics.md) |
| C125: Barrel distortion | [cinema-optics](../../knowledge/post-processing-recipes/cinema-optics.md) |
| C126: Pincushion distortion | [cinema-optics](../../knowledge/post-processing-recipes/cinema-optics.md) |
| C127: Depth of field | [cinema-optics](../../knowledge/post-processing-recipes/cinema-optics.md) |
| C128: Bokeh | [cinema-optics](../../knowledge/post-processing-recipes/cinema-optics.md) |
| C129: Tilt shift | [cinema-optics](../../knowledge/post-processing-recipes/cinema-optics.md) |
| C130: Rack focus | [cinema-optics](../../knowledge/post-processing-recipes/cinema-optics.md) |
| C131: Camera exposure adaptation | [tone-exposure](../../knowledge/post-processing-authoring/tone-exposure.md) |
| C132: Motion blur | [cinema-optics](../../knowledge/post-processing-recipes/cinema-optics.md) |
| C133: Shutter effects | [cinema-optics](../../knowledge/post-processing-recipes/cinema-optics.md) |
| C134: Vignette | [builtin-lens](../../knowledge/post-processing-authoring/builtin-lens.md) |
| C135: Letterboxing | [cinema-optics](../../knowledge/post-processing-recipes/cinema-optics.md) |
| C136: Sharpening | [spatial-filters](../../knowledge/post-processing-authoring/spatial-filters.md) |
| C137: Film scratches | [cinema-film](../../knowledge/post-processing-recipes/cinema-film.md) |
| C138: Film flicker | [cinema-film](../../knowledge/post-processing-recipes/cinema-film.md) |
| C139: Light leaks | [cinema-film](../../knowledge/post-processing-recipes/cinema-film.md) |
| C140: Lens condensation | [cinema-film](../../knowledge/post-processing-recipes/cinema-film.md) |
| C141: Water droplets | [cinema-film](../../knowledge/post-processing-recipes/cinema-film.md) |
| C142: Frosted lenses | [cinema-film](../../knowledge/post-processing-recipes/cinema-film.md) |

## 6. Stylized and artistic effects

| ID / brief bullet | Topic |
| --- | --- |
| C143: Pixelation | [pixel-palette](../../knowledge/post-processing-recipes/pixel-palette.md) |
| C144: Pixel-perfect screen effects | [pixel-palette](../../knowledge/post-processing-recipes/pixel-palette.md) |
| C145: Retro console rendering | [pixel-palette](../../knowledge/post-processing-recipes/pixel-palette.md) |
| C146: CRT | [crt-vhs](../../knowledge/post-processing-recipes/crt-vhs.md) |
| C147: VHS | [crt-vhs](../../knowledge/post-processing-recipes/crt-vhs.md) |
| C148: Scanlines | [crt-vhs](../../knowledge/post-processing-recipes/crt-vhs.md) |
| C149: RGB separation | [crt-vhs](../../knowledge/post-processing-recipes/crt-vhs.md) |
| C150: Color quantization | [pixel-palette](../../knowledge/post-processing-recipes/pixel-palette.md) |
| C151: Palette mapping | [pixel-palette](../../knowledge/post-processing-recipes/pixel-palette.md) |
| C152: Posterization | [pixel-palette](../../knowledge/post-processing-recipes/pixel-palette.md) |
| C153: Ordered dithering | [pixel-palette](../../knowledge/post-processing-recipes/pixel-palette.md) |
| C154: Bayer dithering | [pixel-palette](../../knowledge/post-processing-recipes/pixel-palette.md) |
| C155: Blue-noise dithering | [pixel-palette](../../knowledge/post-processing-recipes/pixel-palette.md) |
| C156: Halftone | [illustration](../../knowledge/post-processing-recipes/illustration.md) |
| C157: Comic book rendering | [illustration](../../knowledge/post-processing-recipes/illustration.md) |
| C158: Manga rendering | [illustration](../../knowledge/post-processing-recipes/illustration.md) |
| C159: Ink outlines | [illustration](../../knowledge/post-processing-recipes/illustration.md) |
| C160: Depth discontinuity outlines | [illustration](../../knowledge/post-processing-recipes/illustration.md) |
| C161: Normal discontinuity outlines | [illustration](../../knowledge/post-processing-recipes/illustration.md) |
| C162: Sobel edge detection | [illustration](../../knowledge/post-processing-recipes/illustration.md) |
| C163: Scharr edge detection | [illustration](../../knowledge/post-processing-recipes/illustration.md) |
| C164: Cel shading through image processing | [illustration](../../knowledge/post-processing-recipes/illustration.md) |
| C165: Watercolor | [illustration](../../knowledge/post-processing-recipes/illustration.md) |
| C166: Oil painting | [illustration](../../knowledge/post-processing-recipes/illustration.md) |
| C167: Kuwahara filtering | [illustration](../../knowledge/post-processing-recipes/illustration.md) |
| C168: Pencil sketch | [illustration](../../knowledge/post-processing-recipes/illustration.md) |
| C169: Crosshatching | [illustration](../../knowledge/post-processing-recipes/illustration.md) |
| C170: Paper texture | [illustration](../../knowledge/post-processing-recipes/illustration.md) |
| C171: Stippling | [ascii-mosaic](../../knowledge/post-processing-recipes/ascii-mosaic.md) |
| C172: Monochrome | [color-math](../../knowledge/post-processing-authoring/color-math.md) |
| C173: Sepia | [color-math](../../knowledge/post-processing-authoring/color-math.md) |
| C174: Duotone | [color-math](../../knowledge/post-processing-authoring/color-math.md) |
| C175: Selective color | [color-math](../../knowledge/post-processing-authoring/color-math.md) |
| C176: Gradient mapping | [color-math](../../knowledge/post-processing-authoring/color-math.md) |
| C177: Color inversion | [color-math](../../knowledge/post-processing-authoring/color-math.md) |
| C178: Low-color retro styles | [pixel-palette](../../knowledge/post-processing-recipes/pixel-palette.md) |
| C179: ASCII rendering | [ascii-mosaic](../../knowledge/post-processing-recipes/ascii-mosaic.md) |
| C180: Mosaic effects | [ascii-mosaic](../../knowledge/post-processing-recipes/ascii-mosaic.md) |
| C181: Glitch effects | [glitch](../../knowledge/post-processing-recipes/glitch.md) |
| C182: Datamoshing | [glitch](../../knowledge/post-processing-recipes/glitch.md) |
| C183: Digital interference | [glitch](../../knowledge/post-processing-recipes/glitch.md) |
| C184: Holographic screen effects | [glitch](../../knowledge/post-processing-recipes/glitch.md) |

## 7. Gameplay and feedback effects

| ID / brief bullet | Topic |
| --- | --- |
| C185: Damage flash | [gameplay-damage](../../knowledge/post-processing-recipes/gameplay-damage.md) |
| C186: Directional damage indicators | [gameplay-damage](../../knowledge/post-processing-recipes/gameplay-damage.md) |
| C187: Low-health vignette | [gameplay-damage](../../knowledge/post-processing-recipes/gameplay-damage.md) |
| C188: Blood overlays | [gameplay-damage](../../knowledge/post-processing-recipes/gameplay-damage.md) |
| C189: Healing effects | [gameplay-damage](../../knowledge/post-processing-recipes/gameplay-damage.md) |
| C190: Poison | [gameplay-status](../../knowledge/post-processing-recipes/gameplay-status.md) |
| C191: Burning | [gameplay-status](../../knowledge/post-processing-recipes/gameplay-status.md) |
| C192: Freezing | [gameplay-status](../../knowledge/post-processing-recipes/gameplay-status.md) |
| C193: Electrocution | [gameplay-status](../../knowledge/post-processing-recipes/gameplay-status.md) |
| C194: Stun | [gameplay-status](../../knowledge/post-processing-recipes/gameplay-status.md) |
| C195: Blindness | [gameplay-status](../../knowledge/post-processing-recipes/gameplay-status.md) |
| C196: Confusion | [gameplay-status](../../knowledge/post-processing-recipes/gameplay-status.md) |
| C197: Intoxication | [gameplay-status](../../knowledge/post-processing-recipes/gameplay-status.md) |
| C198: Hallucinations | [gameplay-status](../../knowledge/post-processing-recipes/gameplay-status.md) |
| C199: Fear | [gameplay-status](../../knowledge/post-processing-recipes/gameplay-status.md) |
| C200: Sanity loss | [gameplay-status](../../knowledge/post-processing-recipes/gameplay-status.md) |
| C201: Adrenaline | [gameplay-time](../../knowledge/post-processing-recipes/gameplay-time.md) |
| C202: Slow motion | [gameplay-time](../../knowledge/post-processing-recipes/gameplay-time.md) |
| C203: Time stop | [gameplay-time](../../knowledge/post-processing-recipes/gameplay-time.md) |
| C204: Time rewind | [gameplay-time](../../knowledge/post-processing-recipes/gameplay-time.md) |
| C205: Speed boost | [speed-impact](../../knowledge/post-processing-recipes/speed-impact.md) |
| C206: Dash effects | [speed-impact](../../knowledge/post-processing-recipes/speed-impact.md) |
| C207: Impact frames | [speed-impact](../../knowledge/post-processing-recipes/speed-impact.md) |
| C208: Hit stop presentation | [speed-impact](../../knowledge/post-processing-recipes/speed-impact.md) |
| C209: Shockwaves | [shockwave](../../knowledge/post-processing-recipes/shockwave.md) |
| C210: Explosion distortion | [shockwave](../../knowledge/post-processing-recipes/shockwave.md) |
| C211: Screen pulses | [shockwave](../../knowledge/post-processing-recipes/shockwave.md) |
| C212: Radial blur | [speed-impact](../../knowledge/post-processing-recipes/speed-impact.md) |
| C213: Zoom blur | [speed-impact](../../knowledge/post-processing-recipes/speed-impact.md) |
| C214: Speed lines | [speed-impact](../../knowledge/post-processing-recipes/speed-impact.md) |
| C215: Tunnel vision | [speed-impact](../../knowledge/post-processing-recipes/speed-impact.md) |
| C216: Focus mode | [gameplay-time](../../knowledge/post-processing-recipes/gameplay-time.md) |
| C217: Target acquisition | [gameplay-time](../../knowledge/post-processing-recipes/gameplay-time.md) |
| C218: Enemy highlighting | [selection-occlusion](../../knowledge/post-processing-recipes/selection-occlusion.md) |
| C219: Object highlighting | [selection-occlusion](../../knowledge/post-processing-recipes/selection-occlusion.md) |
| C220: Interaction highlighting | [selection-occlusion](../../knowledge/post-processing-recipes/selection-occlusion.md) |

## 8. Environmental and atmospheric effects

| ID / brief bullet | Topic |
| --- | --- |
| C221: Distance fog | [environment-fog](../../knowledge/post-processing-recipes/environment-fog.md) |
| C222: Height fog | [environment-fog](../../knowledge/post-processing-recipes/environment-fog.md) |
| C223: Depth-based fog | [environment-fog](../../knowledge/post-processing-recipes/environment-fog.md) |
| C224: Gradient fog | [environment-fog](../../knowledge/post-processing-recipes/environment-fog.md) |
| C225: Atmospheric perspective | [environment-fog](../../knowledge/post-processing-recipes/environment-fog.md) |
| C226: Underwater rendering | [environment-underwater](../../knowledge/post-processing-recipes/environment-underwater.md) |
| C227: Underwater distortion | [environment-underwater](../../knowledge/post-processing-recipes/environment-underwater.md) |
| C228: Underwater light absorption | [environment-underwater](../../knowledge/post-processing-recipes/environment-underwater.md) |
| C229: Underwater caustic overlays | [environment-underwater](../../knowledge/post-processing-recipes/environment-underwater.md) |
| C230: Heat haze | [environment-lens-weather](../../knowledge/post-processing-recipes/environment-lens-weather.md) |
| C231: Heat distortion | [environment-lens-weather](../../knowledge/post-processing-recipes/environment-lens-weather.md) |
| C232: Rain on camera | [environment-lens-weather](../../knowledge/post-processing-recipes/environment-lens-weather.md) |
| C233: Snow accumulation overlays | [environment-lens-weather](../../knowledge/post-processing-recipes/environment-lens-weather.md) |
| C234: Frost | [environment-lens-weather](../../knowledge/post-processing-recipes/environment-lens-weather.md) |
| C235: Sandstorms | [environment-fog](../../knowledge/post-processing-recipes/environment-fog.md) |
| C236: Dust | [environment-fog](../../knowledge/post-processing-recipes/environment-fog.md) |
| C237: Smoke overlays | [environment-fog](../../knowledge/post-processing-recipes/environment-fog.md) |
| C238: Toxic environments | [environment-fog](../../knowledge/post-processing-recipes/environment-fog.md) |
| C239: Darkness adaptation | [tone-exposure](../../knowledge/post-processing-authoring/tone-exposure.md) |
| C240: Volumetric light shafts | [screen-space-lighting](../../knowledge/post-processing-recipes/screen-space-lighting.md) |
| C241: God rays | [screen-space-lighting](../../knowledge/post-processing-recipes/screen-space-lighting.md) |
| C242: Sun shafts | [screen-space-lighting](../../knowledge/post-processing-recipes/screen-space-lighting.md) |
| C243: Screen-space clouds | [environment-fog](../../knowledge/post-processing-recipes/environment-fog.md) |
| C244: Screen-space reflections | [screen-space-lighting](../../knowledge/post-processing-recipes/screen-space-lighting.md) |
| C245: Screen-space refraction | [screen-space-lighting](../../knowledge/post-processing-recipes/screen-space-lighting.md) |
| C246: Ambient occlusion | [screen-space-lighting](../../knowledge/post-processing-recipes/screen-space-lighting.md) |
| C247: Contact shadows | [screen-space-lighting](../../knowledge/post-processing-recipes/screen-space-lighting.md) |

## 9. Special vision modes

| ID / brief bullet | Topic |
| --- | --- |
| C248: Night vision | [vision](../../knowledge/post-processing-recipes/vision.md) |
| C249: Thermal vision | [vision](../../knowledge/post-processing-recipes/vision.md) |
| C250: Infrared-inspired vision | [vision](../../knowledge/post-processing-recipes/vision.md) |
| C251: X-ray-inspired rendering | [vision](../../knowledge/post-processing-recipes/vision.md) |
| C252: Sonar visualization | [vision](../../knowledge/post-processing-recipes/vision.md) |
| C253: Echolocation | [vision](../../knowledge/post-processing-recipes/vision.md) |
| C254: Scanner pulses | [vision](../../knowledge/post-processing-recipes/vision.md) |
| C255: Radar sweeps | [vision](../../knowledge/post-processing-recipes/vision.md) |
| C256: Detective vision | [vision](../../knowledge/post-processing-recipes/vision.md) |
| C257: Magical vision | [vision](../../knowledge/post-processing-recipes/vision.md) |
| C258: Enemy detection | [vision](../../knowledge/post-processing-recipes/vision.md) |
| C259: Object classification masks | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C260: Depth visualization | [vision](../../knowledge/post-processing-recipes/vision.md) |
| C261: Normal visualization | [vision](../../knowledge/post-processing-recipes/vision.md) |
| C262: Silhouette rendering | [vision](../../knowledge/post-processing-recipes/vision.md) |
| C263: Occluded object highlighting | [vision](../../knowledge/post-processing-recipes/vision.md) |
| C264: Selective outlines | [vision](../../knowledge/post-processing-recipes/vision.md) |
| C265: Selective desaturation | [vision](../../knowledge/post-processing-recipes/vision.md) |
| C266: Depth buffers | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C267: Stencil buffers | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C268: Rendering layers | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C269: Object ID textures | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C270: Additional render passes | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C271: Replacement materials | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C272: Custom masks | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C273: World-space position reconstruction | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |

## 10. Screen transitions and UI effects

| ID / brief bullet | Topic |
| --- | --- |
| C274: Fade to black | [transitions](../../knowledge/post-processing-recipes/transitions.md) |
| C275: Fade to white | [transitions](../../knowledge/post-processing-recipes/transitions.md) |
| C276: Crossfade | [transitions](../../knowledge/post-processing-recipes/transitions.md) |
| C277: Dissolve | [transitions](../../knowledge/post-processing-recipes/transitions.md) |
| C278: Noise dissolve | [transitions](../../knowledge/post-processing-recipes/transitions.md) |
| C279: Directional wipe | [transitions](../../knowledge/post-processing-recipes/transitions.md) |
| C280: Radial wipe | [transitions](../../knowledge/post-processing-recipes/transitions.md) |
| C281: Iris transition | [transitions](../../knowledge/post-processing-recipes/transitions.md) |
| C282: Circular reveal | [transitions](../../knowledge/post-processing-recipes/transitions.md) |
| C283: Diamond reveal | [transitions](../../knowledge/post-processing-recipes/transitions.md) |
| C284: Pixelation transition | [transitions](../../knowledge/post-processing-recipes/transitions.md) |
| C285: Glitch transition | [transitions](../../knowledge/post-processing-recipes/transitions.md) |
| C286: Blur transition | [transitions](../../knowledge/post-processing-recipes/transitions.md) |
| C287: Zoom transition | [transitions](../../knowledge/post-processing-recipes/transitions.md) |
| C288: Distortion transition | [transitions](../../knowledge/post-processing-recipes/transitions.md) |
| C289: Portal transition | [transitions](../../knowledge/post-processing-recipes/transitions.md) |
| C290: Scene capture transitions | [transitions](../../knowledge/post-processing-recipes/transitions.md) |
| C291: Frozen background | [menu-blur](../../knowledge/post-processing-recipes/menu-blur.md) |
| C292: Pause menu blur | [menu-blur](../../knowledge/post-processing-recipes/menu-blur.md) |
| C293: Frosted glass | [menu-blur](../../knowledge/post-processing-recipes/menu-blur.md) |
| C294: Background desaturation | [menu-blur](../../knowledge/post-processing-recipes/menu-blur.md) |
| C295: Selective UI blur | [menu-blur](../../knowledge/post-processing-recipes/menu-blur.md) |
| C296: UI background dimming | [menu-blur](../../knowledge/post-processing-recipes/menu-blur.md) |
| C297: Animated gradient overlays | [menu-blur](../../knowledge/post-processing-recipes/menu-blur.md) |
| C298: Selective bloom | [menu-blur](../../knowledge/post-processing-recipes/menu-blur.md) |

## 11. Advanced temporal effects

| ID / brief bullet | Topic |
| --- | --- |
| C299: Frame accumulation | [temporal-art](../../knowledge/post-processing-recipes/temporal-art.md) |
| C300: Frame blending | [temporal-art](../../knowledge/post-processing-recipes/temporal-art.md) |
| C301: Temporal trails | [temporal-art](../../knowledge/post-processing-recipes/temporal-art.md) |
| C302: Afterimages | [temporal-art](../../knowledge/post-processing-recipes/temporal-art.md) |
| C303: Long exposure | [temporal-art](../../knowledge/post-processing-recipes/temporal-art.md) |
| C304: Motion echoes | [temporal-art](../../knowledge/post-processing-recipes/temporal-art.md) |
| C305: Temporal feedback | [temporal-art](../../knowledge/post-processing-recipes/temporal-art.md) |
| C306: Datamoshing | [temporal-art](../../knowledge/post-processing-recipes/temporal-art.md) |
| C307: Frame persistence | [temporal-art](../../knowledge/post-processing-recipes/temporal-art.md) |
| C308: Temporal noise reduction | [temporal-art](../../knowledge/post-processing-recipes/temporal-art.md) |
| C309: Temporal reprojection | [temporal-art](../../knowledge/post-processing-recipes/temporal-art.md) |
| C310: History-based distortion | [temporal-art](../../knowledge/post-processing-recipes/temporal-art.md) |
| C311: Previous-frame sampling | [temporal-art](../../knowledge/post-processing-recipes/temporal-art.md) |
| C312: Camera cut detection | [temporal-art](../../knowledge/post-processing-recipes/temporal-art.md) |
| C313: History reset | [temporal-art](../../knowledge/post-processing-recipes/temporal-art.md) |

## 12. Artistic style recipes

| ID / brief bullet | Topic |
| --- | --- |
| C314: Photorealistic | [style-cinematic](../../knowledge/post-processing-recipes/style-cinematic.md) |
| C315: Cinematic | [style-cinematic](../../knowledge/post-processing-recipes/style-cinematic.md) |
| C316: Warm cinematic | [style-cinematic](../../knowledge/post-processing-recipes/style-cinematic.md) |
| C317: Cold cinematic | [style-cinematic](../../knowledge/post-processing-recipes/style-cinematic.md) |
| C318: Teal and orange | [style-cinematic](../../knowledge/post-processing-recipes/style-cinematic.md) |
| C319: Noir | [style-cinematic](../../knowledge/post-processing-recipes/style-cinematic.md) |
| C320: Dark fantasy | [style-fantasy](../../knowledge/post-processing-recipes/style-fantasy.md) |
| C321: High fantasy | [style-fantasy](../../knowledge/post-processing-recipes/style-fantasy.md) |
| C322: Dreamlike | [style-fantasy](../../knowledge/post-processing-recipes/style-fantasy.md) |
| C323: Ethereal | [style-fantasy](../../knowledge/post-processing-recipes/style-fantasy.md) |
| C324: Cozy | [style-cozy-cartoon](../../knowledge/post-processing-recipes/style-cozy-cartoon.md) |
| C325: Pastel | [style-cozy-cartoon](../../knowledge/post-processing-recipes/style-cozy-cartoon.md) |
| C326: Vibrant cartoon | [style-cozy-cartoon](../../knowledge/post-processing-recipes/style-cozy-cartoon.md) |
| C327: Anime | [style-cozy-cartoon](../../knowledge/post-processing-recipes/style-cozy-cartoon.md) |
| C328: Comic book | [style-cozy-cartoon](../../knowledge/post-processing-recipes/style-cozy-cartoon.md) |
| C329: Horror | [style-horror](../../knowledge/post-processing-recipes/style-horror.md) |
| C330: Psychological horror | [style-horror](../../knowledge/post-processing-recipes/style-horror.md) |
| C331: Abandoned environments | [style-horror](../../knowledge/post-processing-recipes/style-horror.md) |
| C332: Dystopian | [style-horror](../../knowledge/post-processing-recipes/style-horror.md) |
| C333: Cyberpunk | [style-neon](../../knowledge/post-processing-recipes/style-neon.md) |
| C334: Neon | [style-neon](../../knowledge/post-processing-recipes/style-neon.md) |
| C335: Science fiction | [style-neon](../../knowledge/post-processing-recipes/style-neon.md) |
| C336: Retro futurism | [style-neon](../../knowledge/post-processing-recipes/style-neon.md) |
| C337: Vintage film | [style-retro](../../knowledge/post-processing-recipes/style-retro.md) |
| C338: VHS | [style-retro](../../knowledge/post-processing-recipes/style-retro.md) |
| C339: Retro console | [style-retro](../../knowledge/post-processing-recipes/style-retro.md) |
| C340: Pixel art | [style-retro](../../knowledge/post-processing-recipes/style-retro.md) |
| C341: Underwater | [style-environment](../../knowledge/post-processing-recipes/style-environment.md) |
| C342: Desert | [style-environment](../../knowledge/post-processing-recipes/style-environment.md) |
| C343: Arctic | [style-environment](../../knowledge/post-processing-recipes/style-environment.md) |
| C344: Toxic | [style-environment](../../knowledge/post-processing-recipes/style-environment.md) |
| C345: Magical | [style-fantasy](../../knowledge/post-processing-recipes/style-fantasy.md) |
| C346: Monochromatic | [style-environment](../../knowledge/post-processing-recipes/style-environment.md) |
| C347: Intended visual impression | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C348: Lighting prerequisites | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C349: Appropriate color palette | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C350: Exposure | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C351: White balance | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C352: Contrast | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C353: Saturation | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C354: Shadow treatment | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C355: Highlight treatment | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C356: Tone mapping | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C357: Recommended effect stack | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C358: Effect ordering | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C359: Suggested parameter starting points | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C360: Optional custom effects | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C361: Common mistakes | [conventions](../../knowledge/post-processing-recipes/conventions.md) |
| C362: Performance considerations | [conventions](../../knowledge/post-processing-recipes/conventions.md) |

## Phase 4: Reusable effect building blocks

| ID / brief bullet | Topic |
| --- | --- |
| C363: Screen-space masks | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C364: Radial masks | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C365: Directional masks | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C366: Depth masks | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C367: Luminance masks | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C368: Color masks | [color-math](../../knowledge/post-processing-authoring/color-math.md) |
| C369: Object masks | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C370: Edge detection | [spatial-filters](../../knowledge/post-processing-authoring/spatial-filters.md) |
| C371: Noise | [color-math](../../knowledge/post-processing-authoring/color-math.md) |
| C372: UV distortion | [distortion](../../knowledge/post-processing-authoring/distortion.md) |
| C373: Polar coordinates | [distortion](../../knowledge/post-processing-authoring/distortion.md) |
| C374: Gradient mapping | [color-math](../../knowledge/post-processing-authoring/color-math.md) |
| C375: Color remapping | [color-math](../../knowledge/post-processing-authoring/color-math.md) |
| C376: Convolution kernels | [spatial-filters](../../knowledge/post-processing-authoring/spatial-filters.md) |
| C377: Thresholding | [color-math](../../knowledge/post-processing-authoring/color-math.md) |
| C378: Soft thresholds | [color-math](../../knowledge/post-processing-authoring/color-math.md) |
| C379: Fresnel-inspired screen effects | [masks-inputs](../../knowledge/post-processing-authoring/masks-inputs.md) |
| C380: Texture sampling | [spatial-filters](../../knowledge/post-processing-authoring/spatial-filters.md) |
| C381: Blur pyramids | [spatial-filters](../../knowledge/post-processing-authoring/spatial-filters.md) |
| C382: Temporal feedback | [temporal-history](../../knowledge/post-processing-authoring/temporal-history.md) |
| C383: Animated envelopes | [effect-lifecycles](../../knowledge/post-processing-authoring/effect-lifecycles.md) |

## Phase 5: Troubleshooting

| ID / brief bullet | Topic |
| --- | --- |
| C384: Post-processing having no visible effect | [troubleshoot-setup](../../knowledge/post-processing-authoring/troubleshoot-setup.md) |
| C385: Incorrect Volume blending | [troubleshoot-setup](../../knowledge/post-processing-authoring/troubleshoot-setup.md) |
| C386: Effects affecting the UI | [troubleshoot-setup](../../knowledge/post-processing-authoring/troubleshoot-setup.md) |
| C387: Effects affecting the wrong camera | [troubleshoot-setup](../../knowledge/post-processing-authoring/troubleshoot-setup.md) |
| C388: Effects applying multiple times | [troubleshoot-setup](../../knowledge/post-processing-authoring/troubleshoot-setup.md) |
| C389: Missing depth textures | [troubleshoot-setup](../../knowledge/post-processing-authoring/troubleshoot-setup.md) |
| C390: Missing normal textures | [troubleshoot-setup](../../knowledge/post-processing-authoring/troubleshoot-setup.md) |
| C391: Incorrect depth reconstruction | [troubleshoot-image](../../knowledge/post-processing-authoring/troubleshoot-image.md) |
| C392: Incorrect orthographic behavior | [troubleshoot-image](../../knowledge/post-processing-authoring/troubleshoot-image.md) |
| C393: Pink shaders | [troubleshoot-setup](../../knowledge/post-processing-authoring/troubleshoot-setup.md) |
| C394: Black screen output | [troubleshoot-setup](../../knowledge/post-processing-authoring/troubleshoot-setup.md) |
| C395: Incorrect UV orientation | [troubleshoot-image](../../knowledge/post-processing-authoring/troubleshoot-image.md) |
| C396: Resolution-dependent artifacts | [troubleshoot-image](../../knowledge/post-processing-authoring/troubleshoot-image.md) |
| C397: Dynamic resolution artifacts | [troubleshoot-image](../../knowledge/post-processing-authoring/troubleshoot-image.md) |
| C398: HDR clipping | [troubleshoot-image](../../knowledge/post-processing-authoring/troubleshoot-image.md) |
| C399: Washed-out colors | [troubleshoot-image](../../knowledge/post-processing-authoring/troubleshoot-image.md) |
| C400: Excessive saturation | [troubleshoot-image](../../knowledge/post-processing-authoring/troubleshoot-image.md) |
| C401: Color banding | [troubleshoot-image](../../knowledge/post-processing-authoring/troubleshoot-image.md) |
| C402: Bloom affecting unintended objects | [troubleshoot-image](../../knowledge/post-processing-authoring/troubleshoot-image.md) |
| C403: Outline artifacts | [troubleshoot-image](../../knowledge/post-processing-authoring/troubleshoot-image.md) |
| C404: Temporal ghosting | [troubleshoot-image](../../knowledge/post-processing-authoring/troubleshoot-image.md) |
| C405: Transparent object limitations | [troubleshoot-image](../../knowledge/post-processing-authoring/troubleshoot-image.md) |
| C406: Scene View differences | [troubleshoot-setup](../../knowledge/post-processing-authoring/troubleshoot-setup.md) |
| C407: Editor versus build differences | [troubleshoot-setup](../../knowledge/post-processing-authoring/troubleshoot-setup.md) |
| C408: Shader stripping | [troubleshoot-setup](../../knowledge/post-processing-authoring/troubleshoot-setup.md) |
| C409: XR rendering problems | [troubleshoot-image](../../knowledge/post-processing-authoring/troubleshoot-image.md) |
| C410: Render Graph validation errors | [troubleshoot-setup](../../knowledge/post-processing-authoring/troubleshoot-setup.md) |
| C411: Material and texture resource leaks | [troubleshoot-setup](../../knowledge/post-processing-authoring/troubleshoot-setup.md) |
