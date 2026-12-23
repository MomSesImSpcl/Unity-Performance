# Minimal textured URP HLSL template

Unity 6.7 / URP 17.7. Original opaque unlit starting point; companion lighting/shadow/depth/motion passes are selected separately in [passes](passes.md). Rename the shader and properties for the project.

```shaderlab
Shader "Creation/URP/TexturedUnlit"
{
    Properties
    {
        _BaseMap("Color", 2D) = "white" {}
        _BaseColor("Tint", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float4 _BaseColor;
            CBUFFER_END
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            // Mesh input; instancing setup precedes object transforms.
            struct A { float4 positionOS : POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            // Raster position and interpolated texture coordinates.
            struct V { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            // Produces clip position and material-transformed UVs.
            V Vert(A input)
            {
                V output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                return output;
            }
            // Samples color once; alpha remains opaque in this template.
            half4 Frag(V input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                return half4(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb * _BaseColor.rgb, 1);
            }
            ENDHLSL
        }
    }
}
```

Save as .shader, wait for import, create a material and assign it to UV-mapped geometry. `_BaseMap_ST` carries tiling/offset; texture/sampler declarations remain outside the material constant buffer. This establishes a surface for UV/mask/color techniques, rather than a complete Lit implementation.

For transparent output, configure the [blend/depth/queue contract](../shader-techniques/transparency.md) and alpha together. For vertex color, add COLOR through both structures and multiply intentionally. Additional passes must retain the same material layout and surface logic. Instancing/stereo macros are integration scaffolding; actual instanced/XR rendering still requires validation.

Source: [URP shader structure](https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/writing-custom-shaders-urp/writing-shaders-urp/basic-unlit-structure), [URP Core source](https://github.com/Unity-Technologies/Graphics/tree/6000.7/staging/Packages/com.unity.render-pipelines.universal/ShaderLibrary).
