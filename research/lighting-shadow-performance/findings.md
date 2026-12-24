# Facts from the installed URP source

URP and Core RP 17.7.0 as installed with 6000.7.1f1. Paths are below `com.unity.render-pipelines.universal/Runtime/` unless they start with `Core:` (`com.unity.render-pipelines.core/Runtime/`), `Editor:` or `ShaderLibrary/`. Read, not run, unless [measurements](measurements.md) says so.

## Light modes and paths

| Fact | Source |
| --- | --- |
| Additional Lights Disabled: no additional lights, in every path | `UniversalRenderPipeline.cs:2476-2487` |
| Per Vertex: no shadows of additional lights in any path, also in Forward+. The manual says Forward+ ignores the setting | `UniversalRenderPipeline.cs:2316-2319, 2488` |
| Main light not on Per Pixel: no main light shadows | `UniversalRenderPipeline.cs:2313` |
| Lights per camera: 16 on mobile with a minimum of OpenGL ES 3.0, 32 on other mobile, OpenGL Core, GLES and WebGPU, 256 elsewhere | `UniversalRenderPipeline.cs:249-263` |
| In clustered paths the main light counts inside the limit | `UniversalRenderer.cs:691-695` |
| Clustering runs in CPU jobs; tiles start at 8 pixels and double until all lists fit a fixed buffer | `ForwardLights.cs:333-385`, `UniversalRenderPipeline.cs:279-282` |
| Deferred falls back to Forward, Deferred+ to Forward+ | `UniversalRenderer.cs:109-125`, `DeferredLights.cs:459-464` |
| Rendering Layers are tested after the shadow was read | `ShaderLibrary/Lighting.hlsl:304-313` |
| More than two reflection probes per pixel only with Probe Blending; GPU Resident Drawer forces it on | `Data/UniversalRenderPipelineAsset.cs:1489-1535` |
| Visible probes are copied uncompressed into an atlas | `ReflectionProbeManager.cs:205-300` |
| Marker names carry `Inl_`, for example `Inl_Forward+ Setup` | `ForwardLights.cs:45-50`, `Core: Debugging/ProfilingScope.cs:142-162` |

## Shadow atlas of additional lights

| Fact | Source |
| --- | --- |
| Every light starts on tier High (1024); the atlas default is 2048 | `UniversalAdditionalLightData.cs:71`, `Data/UniversalRenderPipelineAsset.cs:678-688` |
| One shared power-of-two factor shrinks all tiles | `Passes/AdditionalLightsShadowAtlasLayout.cs:179-189, 211-289, 333-346` |
| Smallest tile 8 px hard, 16 px soft | `ShadowUtils.cs:956-962` |
| Dropped first: lowest requested tier, then soft, then farthest | `Passes/AdditionalLightsShadowAtlasLayout.cs:348-365` |
| Lights without shadows or with strength 0 take no tile; lights without casters in range do | `ShadowUtils.cs:918-928`, `Passes/AdditionalLightsShadowCasterPass.cs:666-686` |
| Console texts | `Passes/AdditionalLightsShadowCasterPass.cs:569, 576, 582, 652` |
| The texture is trimmed to the used area | `Passes/AdditionalLightsShadowCasterPass.cs:768-780, 1016-1019` |
| Shadow maps are 16-bit; with Shadowmap Stencil D16_S8, D24_S8 or D32_S8 | `ShadowUtils.cs:966-989` |

## Main light, bias, filtering, casters

| Fact | Source |
| --- | --- |
| Tile edge: full with 1 cascade, half with 2, 3 or 4 | `ShadowUtils.cs:413-423` |
| Cascades are fitted to spheres | `ShadowUtils.cs:146-150, 484` |
| Conservative Enclosing Sphere is on in new assets, off as field default | `Data/UniversalRenderPipelineAsset.cs:575, 730` |
| Depth Bias Mode: Slope-Scale 0 to 1, Legacy 0 to 10 | `Settings/URPShadowBiasSettings.cs:8-53`, `ShadowUtils.cs:257-315` |
| Bias counts in texels times the soft radius 1 / 1.5 / 2.5 / 3.5; Normal Bias is 0 for point lights | `ShadowUtils.cs:518-533, 550-589` |
| 1 / 4 / 9 / 16 comparisons for hard, Low, Medium, High | `ShaderLibrary/Shadows.hlsl:366-562` |
| Small-mesh culling per cascade, 0 to 50 %, not for LODGroups | `Data/UniversalRenderPipelineAsset.cs:1873-1887`, `Core: GPUDriven/Culling/InstanceCuller.cs:605-624` |
| `useCachedShadowMap` exists only for XR quad views; URP has no public shadow cache | `UniversalRenderPipeline.cs:1222` |
| Screen Space Shadows: full-size R8 texture, unsafe pass, main shadow map stays | `RendererFeatures/ScreenSpaceShadows.cs:173-189` |

## Probes, cookies, 2D

| Fact | Source |
| --- | --- |
| APV: the pool is created at full size from Memory Budget | `Core: Lighting/ProbeVolume/ProbeBrickPool.cs:216, 572-636` |
| APV Disk Streaming needs GPU Streaming | `Core: Lighting/ProbeVolume/ProbeReferenceVolume.cs:1080-1083` |
| A full cookie atlas shrinks all cookies, then drops some | `LightCookieManager.cs` |
| 2D: Max Light and Max Shadow Render Textures are read by nothing | `2D/Renderer2DData.cs:59-62, 81-82` |
| 2D: lights are never batched; "Light Batches" counts light draws | `2D/Passes/Utility/LightBatch.cs:69`, `2D/Rendergraph/DrawLight2DPass.cs:168-183` |
| 2D: normal, light and shadow textures share one size | `2D/Rendergraph/Renderer2DRendergraph.cs:503-516` |

## From outside sources

- **PCSS** divides by the number of blockers before its own early return: guard the count first. The paper assumes raw, readable depth and a light distance.
- **Variance and exponential maps** trade storage, a preprocessing pass and light bleeding for cheap filtering. MJP's correction of January 2016 replaces the older, unfair result for 16-bit EVSM.
- **SDSM** needs a depth reduction and a readback; a delayed result can miss newly visible receivers.
- **Moment shadow maps**: the errata and the supplement were read, not the main paper.
