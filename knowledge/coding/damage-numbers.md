# Floating damage numbers and combat text for hundreds of hits at once

Detail page of [text](text.md) and [many objects](many-object-gameplay.md). For numbers in the world that rise and fade: damage, healing, experience, gold.

- **Up to a few dozen at a time**: pooled TextMeshPro objects ([spawning](spawning.md)), any text, any language.
- **Hundreds**: one Particle System for all, one particle per number. The particle's color carries the value, the shader draws the digits from a sheet. 1,000 alive: 0.11 ms on the main thread instead of 4.6 / 3.0 ms with pooled TextMeshPro (IL2CPP / CoreCLR), 100 alive: 0.10 / 0.086 instead of 0.49 / 0.35 ms ([numbers](../../numbers/particles.md#damage-numbers)).
- Not one Particle System per letter, and no TextMeshPro text per digit.

What the particle cannot do: letters, thousands separators, other scripts. The shader below draws digits only. A `K` or a word ("Miss") needs more cells in the sheet (`0.1` becomes 1 / cells) and one of the six free bits of the alpha byte as a mark.

- Rising, growing and drifting are the modules (Velocity over Lifetime, Size over Lifetime, Limit Velocity).
- **Switch Emission off**: a new Particle System emits 10 white particles per second, and white is the number 16,777,215. Color over Lifetime must stay **off**: the color is data. The fade comes from the age.
- **Apply Active Color Space off**, or Unity converts the value as if it were a color, and the digits are wrong in a Linear project.
- Many hits on one target in one frame: add them up and show one number.
- Limit: 24 bits, 16,777,215. Larger values: in thousands with a `K`.

## Component: one particle per number

```csharp
using System.Collections.Generic;
using UnityEngine;

/// All floating damage numbers of the game in one Particle System: one particle per number, one draw call.
/// Particle System: Looping, Emission and Shape off, Simulation Space World, 3D Start Size, Culling Mode Always Simulate,
/// Max Particles for all numbers at a time, Renderer > Max Particle Size 5. They rise by Velocity over Lifetime (y, World).
[RequireComponent(typeof(ParticleSystem))]
public sealed class DamageNumbers : MonoBehaviour
{
    static readonly int PaletteId = Shader.PropertyToID("_Palette");
    [SerializeField] Material material;            // shader below
    [SerializeField] float digitHeight = 0.6f, digitAspect = 0.6f;
    [SerializeField] Color[] palette = { Color.white, Color.yellow, Color.green, Color.red };
    ParticleSystem numbers;
    ParticleSystem.EmitParams emit;

    void Awake()
    {
        numbers = GetComponent<ParticleSystem>();
        var view = GetComponent<ParticleSystemRenderer>();
        view.sharedMaterial = material;
        view.applyActiveColorSpace = false;   // the color is data: no gamma conversion
        view.SetActiveVertexStreams(new List<ParticleSystemVertexStream> { ParticleSystemVertexStream.Position, ParticleSystemVertexStream.Color, ParticleSystemVertexStream.UV, ParticleSystemVertexStream.AgePercent });
        var colors = new Vector4[4];
        for (int i = 0; i < 4 && i < palette.Length; i++) colors[i] = palette[i].linear;
        material.SetVectorArray(PaletteId, colors);
        numbers.Play();
    }

    public void Show(Vector3 position, int value, int color)
    {
        value = Mathf.Clamp(value, 0, 0xFFFFFF);
        int digits = 1;
        for (int rest = value; rest >= 10; rest /= 10) digits++;
        emit.position = position;
        emit.startColor = new Color32((byte)value, (byte)(value >> 8), (byte)(value >> 16), (byte)color);
        emit.startSize3D = new Vector3(digitHeight * digitAspect * digits, digitHeight, 1);
        numbers.Emit(emit, 1);
    }
}
```

## Shader: digits from a sheet

```hlsl
// One particle is one number. The particle color carries the value (24 bits) and the palette index, not a color.
Shader "Particles/Damage Numbers"
{
    Properties
    {
        [NoScaleOffset] _Digits("Digit sheet, 0 to 9 in one row, alpha", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Blend One OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        Pass
        {
            Tags { "LightMode" = "SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Palette[4];
            CBUFFER_END
            TEXTURE2D(_Digits);
            SAMPLER(sampler_Digits);

            struct Attributes
            {
                float3 positionOS : POSITION;
                float4 data       : COLOR;     // rgb value, a palette index
                float3 uvAge      : TEXCOORD0; // xy uv, z age 0 to 1
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0; // x in digits
                nointerpolation uint2 number : TEXCOORD1; // value, digit count
                nointerpolation half4 color  : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            static const uint Pow10[8] = { 1, 10, 100, 1000, 10000, 100000, 1000000, 10000000 };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                uint4 bytes = (uint4)round(input.data * 255);
                uint value = bytes.r | bytes.g << 8 | bytes.b << 16, digits = 1;
                while (digits < 8 && value >= Pow10[digits]) digits++;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = float2(input.uvAge.x * digits, input.uvAge.y);
                output.number = uint2(value, digits);
                output.color = _Palette[bytes.a & 3];
                output.color.a *= saturate((1 - input.uvAge.z) * 4);  // fades in the last quarter
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                uint cell = min((uint)input.uv.x, input.number.y - 1);
                uint digit = input.number.x / Pow10[input.number.y - 1 - cell] % 10;
                float2 uv = float2((digit + saturate(input.uv.x - cell)) * 0.1, input.uv.y);
                float2 perDigit = float2(0.1, 1);
                half alpha = SAMPLE_TEXTURE2D_GRAD(_Digits, sampler_Digits, uv, ddx(input.uv) * perDigit, ddy(input.uv) * perDigit).a * input.color.a;
                return half4(input.color.rgb * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
```
