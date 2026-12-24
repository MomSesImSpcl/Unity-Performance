# ShaderLab structure and material properties

Unity 6.7. Open for the frame around the HLSL code: properties, tags, state, pragmas. Complete files: [templates](templates.md). Values and cost of render state: [render state](../shaders/shaderlab-render-state.md).

```shaderlab
Shader "Project/Family/Name"            // menu path and the name for Shader.Find
{
    Properties { [MainColor] _BaseColor("Tint", Color) = (1, 1, 1, 1) }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        HLSLINCLUDE
        // material buffer, textures and functions that all passes share
        ENDHLSL
        Pass
        {
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Cull Back  ZWrite On  ZTest LEqual  Blend Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            ENDHLSL
        }
    }
    CustomEditor "Project.Editor.MyShaderGUI" // optional
}
```

| Property line | HLSL | Note |
| --- | --- | --- |
| `_Tint("…", Color) = (1,1,1,1)` | `half4` | converted from sRGB to linear for you |
| `_Dir("…", Vector) = (0,1,0,0)` | `float4` | not converted: do not use it for colors |
| `_Amount("…", Range(0, 1)) = 0` | `float` | the range limits the Inspector only, not a script: `saturate` in code |
| `_Index("…", Integer) = 0` | `int` | `Int` is an old type and stored as a float |
| `_Map("…", 2D) = "white" {}` | `TEXTURE2D`, `SAMPLER` | defaults `white`, `black`, `gray`, `bump`, `red`; any other word gives gray |
| tiling and offset of `_Map` | `float4 _Map_ST` | needed by `TRANSFORM_TEX(uv, _Map)`; in the material buffer |
| size of `_Map` | `float4 _Map_TexelSize` | `(1/w, 1/h, w, h)`; in the material buffer |

**Attributes**: `[HDR]` allows color values above 1, `[Normal]` warns about a wrong import type, `[NoScaleOffset]` hides tiling, `[Header(Text)]`, `[Space]`, `[HideInInspector]`, `[MainTexture]` and `[MainColor]` for `material.mainTexture` and `material.color`, `[PerRendererData]` for a value that a Graphic, SpriteRenderer or property block sets, `[Toggle(_KEYWORD)]`, `[KeywordEnum(A, B)]`, `[Enum(UnityEngine.Rendering.CullMode)] _Cull` with `Cull [_Cull]`.

**Glow strength**: a `Color` for the hue and a separate `Float` for the intensity are easier to animate than one `[HDR]` color.

**Switches**: use a float and `lerp` for anything that fades. A keyword (`#pragma shader_feature_local_fragment _USE_RIM`) is for whole blocks of code; `shader_feature` keeps only variants that a material in the build uses, so a keyword that a script turns on at runtime needs `multi_compile`.

**What goes wrong**
- Pink object in URP: the `RenderPipeline` tag or the includes belong to another pipeline.
- A property has no effect: its name differs between `Properties`, HLSL and script, or the C# side uses the display text.
- Alpha has no effect: `Blend`, `ZWrite Off` and the Transparent queue must be set together: [transparency](../shader-techniques/transparency.md).
- Lit back faces are dark with `Cull Off`: flip the normal, `normalWS *= IS_FRONT_VFACE(face, 1, -1)` with `FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC`.

Further passes: [complete URP shader](unlit-template.md). Inspector: [ShaderGUI](shadergui.md).

Sources: Manual `SL-Properties`, `SL-PropertiesInPrograms`, `SL-MultipleProgramVariants`.
