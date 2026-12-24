# Create a custom lighting model

Unity 6.7 / URP 17.7. Open for toon bands, wrapped light or other own light responses. For ordinary materials use the Lit target or `UrpLit.shader`. Formulas and a complete light function: [lighting models](../shader-techniques/lighting-models.md).

**Handwritten**: start from `UrpToon.shader` ([templates](templates.md)); it has the light loop, shadows and all passes.

**Graph**: import the Shader Graph sample **Custom Lighting**. Then create a graph from the template browser section URP Custom Lighting, or put its Sub Graph **Lit Toon** into an Unlit graph, `Lit` → Base Color. Its inputs are Base Color, Normal, Smoothness, AmbientOcclusion, Emission, Alpha; there is no metallic input.

Graph Settings of every Unlit graph that computes light itself:

| Setting | Value |
| --- | --- |
| **Keep Lighting Variants** | on. It is off by default, and then shadows, additional lights and Forward+ lights are missing without any error |
| **Default SSAO**, **Default Decal Blending** | off, unless you want them applied to the finished color |

**Own graph**: take the sample's Sub Graph **Main Light** (`Direction`, `Color`, `ShadowAtten`); no built-in node gives the light color.

`Dot(Normal Vector World, Direction)` → `Smoothstep(-0.02, 0.02)` → `× ShadowAtten` → `Lerp(Base × _ShadeColor, Base, t)` → `× Color` → Base Color.

Its `Direction` points to the light, like `Light.direction` in HLSL. The built-in node **Main Light Direction** points away from the light: put Negate behind it. Lit on the wrong side means one negation too many or too few. More lights: the sample's `AdditionalLights…` Sub Graphs, because a graph has no loop node.

**Keywords of a handwritten lit pass.** A missing line gives no error, only a missing part:

| `#pragma` | Without it |
| --- | --- |
| `multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN` | no received shadow |
| `multi_compile_fragment _ _ADDITIONAL_LIGHTS` | no other lights in Forward |
| `multi_compile_fragment _ _CLUSTER_LIGHT_LOOP` | no other lights in Forward+ and Deferred+ |
| `multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS` | their shadows |
| `multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH` | soft shadow edges |
| `multi_compile_fragment _ _LIGHT_COOKIES`, `… _LIGHT_LAYERS`, `… _LIGHT_FALLOFF_QUADRATIC` | cookies, Rendering Layers, the project's Light Falloff Mode |

**Loop.** Use `LIGHT_LOOP_BEGIN(count)` … `LIGHT_LOOP_END`, never a plain `for`: in Forward+ `GetAdditionalLightsCount()` returns 0. The macro reads a local variable with the exact name `inputData` (`positionWS`, `normalizedScreenSpaceUV`). In Forward+ it skips further directional lights; add them before it:

```hlsl
#if USE_CLUSTER_LIGHT_LOOP
for (uint i = 0; i < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); i++)
    color += Shade(GetAdditionalLight(i, positionWS, half4(1, 1, 1, 1), true));
#endif
```

**Deferred**: a pass tagged `UniversalForwardOnly` keeps its own lighting there, with a `DepthNormalsOnly` pass beside it: [passes](passes.md). Sprites use Sprite Custom Lit: [sprites](sprites-atlases.md).

Sources: `Shader-Graph-Sample-Custom-Lighting-Get-Started.md`; URP `UniversalUnlitSubTarget.cs`, `RealtimeLights.hlsl`, `Lighting.hlsl`.
