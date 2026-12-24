# Which pipeline, target and shader type

Unity 6.7. Open when it is unclear what the project renders with. Find out first:

| Question | Where to look |
| --- | --- |
| Pipeline | `Packages/manifest.json`: `com.unity.render-pipelines.universal` or `.high-definition`; active asset in Project Settings > Graphics and in every Quality level |
| Renderer | the URP Asset's Renderer List: Universal Renderer or 2D Renderer |
| Rendering path | Universal Renderer asset: Forward, Forward+, Deferred, Deferred+ |
| Extras a shader depends on | URP Asset: Depth Texture, Opaque Texture, HDR; Renderer: Depth Priming Mode, Renderer Features |

| Host | Graph (Create > Shader Graph) | HLSL start |
| --- | --- | --- |
| 3D object, URP | URP > Lit or Unlit | [templates](templates.md): `UrpUnlit`, `UrpLit`, `UrpToon` |
| Sprite, 2D Renderer | URP > Sprite Unlit, Sprite Lit, Sprite Custom Lit | `UrpSprite` |
| uGUI on a Canvas | URP > Canvas | `UguiEffect` |
| UI Toolkit | URP > UI | no supported handwritten route |
| Particles | From Template > Particle Unlit, Particle Lit | `UrpParticle` |
| Full screen | URP > Fullscreen | `UrpFullscreen` |
| Decal, terrain | URP > Decal, Terrain Lit | use the graph |
| Texture or buffer computed on the GPU | none | [compute](compute.md) |

**URP HLSL**: tag `"RenderPipeline" = "UniversalPipeline"`, include `Core.hlsl`; never `UnityCG.cginc` in the same pass, both define the same names. Own lighting needs the pass tag `UniversalForwardOnly`, otherwise the object is missing or wrongly lit in Deferred: [passes](passes.md).

**HDRP 17.7**: tag `"HDRenderPipeline"`. Use a Lit, Unlit, StackLit, Hair, Fabric or Eye graph. A handwritten lit HDRP shader needs many generated passes; the URP templates and `Lighting.hlsl` do not work there. The math of the techniques and recipes does, inside a Custom Function.

**Built-in pipeline**: deprecated in Unity 6.7, still supported through the 6.7 LTS lifetime. `UnityCG.cginc`, Surface Shaders (`#pragma surface`), `GrabPass` and `OnRenderImage` exist only there; a shader that uses them is magenta or without effect in URP. UI Shader Graph and Filter Shader Graph do not exist for it. For new work suggest URP.

**Convert Built-in code to URP**

| Built-in | URP |
| --- | --- |
| `UnityObjectToClipPos(v.vertex)` | `TransformObjectToHClip(input.positionOS.xyz)` |
| `sampler2D _MainTex; tex2D(_MainTex, uv)` | `TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);` `SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv)` |
| `fixed4` | `half4` |
| `_WorldSpaceLightPos0`, `_LightColor0` | `GetMainLight()` |
| `GrabPass` | Scene Color, Opaque Texture on |
| `OnRenderImage` | [Full Screen Pass](fullscreen.md) |

Feature support per device: [compatibility](../shaders/unity-shader-features.md); headsets: [XR](../platforms/xr-shaders.md).

Sources: Manual, render pipelines and Built-in Render Pipeline deprecation notes; URP `Core.hlsl`, `SpaceTransforms.hlsl`.
