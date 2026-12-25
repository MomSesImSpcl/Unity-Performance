# Light shafts, contact shadows, ambient occlusion, reflections

Unity 6.7 / URP 17.7. These bring the scene's light closer to reality. They only know what is on the screen: what is hidden or outside the picture does not exist for them.

| Wish | Use | Start |
| --- | --- | --- |
| Soft dark corners and contacts | Volume override Screen Space Ambient Occlusion; its Renderer Feature only turns it on ([set-up](../authoring/post-processing-grading.md)) | radius 0.3 m, intensity 0.8; radius above 1 m gives dirty halos |
| Sun beams through trees, windows, ruins | light shafts below | 0.3 |
| Beam of one lamp or window | a cone mesh with a [soft transparent material](../shader-techniques/depth.md); stays when the lamp is outside the picture | alpha 0.08 |
| Wet floor, polished stone | screen space reflections plus a reflection probe for everything off screen: [routes](../rendering-engine/urp-ao-ssr.md) | |
| Water, glass, ice | [refraction in the material](../authoring/shaders-water-refraction.md) | |
| Heavy mist with beams | [height fog](environment-fog.md) plus shafts | |

**Light shafts** in the [PostEffect template](conventions.md): bright sky is dragged away from the sun, everything in front of it leaves a dark line.

```hlsl
// Before post, Inputs: Depth
float3 Effect(float2 uv)
{
    float3 color = Source(uv), toSun = _MainLightPosition.xyz;
    float ahead = dot(-UNITY_MATRIX_V[2].xyz, toSun);                                    // 1 = looking into the sun
    if (ahead <= 0.05) return color;
    float2 sun = ComputeNormalizedDeviceCoordinates(GetCameraPositionWS() + toSun * 1000, UNITY_MATRIX_VP);
    float2 stride = (sun - uv) * 0.85 / 32;
    float start = InterleavedGradientNoise(uv * _ScreenSize.xy, 0), light = 0, weight = 1;
    for (int i = 0; i < 32; i++)
    {
        float2 p = uv + stride * (i + start);
        float open = Linear01Depth(SampleSceneDepth(saturate(p)), _ZBufferParams) > 0.99;  // sky
        light += open * weight * all(p == saturate(p));
        weight *= 0.96;
    }
    float near = exp(-2.2 * length((uv - sun) * float2(_ScreenSize.x / _ScreenSize.y, 1)));
    return color + _MainLightColor.rgb * light / 32 * near * smoothstep(0.05, 0.5, ahead) * 1.1 * _Strength;
}
```
- The camera must look toward the sun, and something must stand between: trees, columns, a window. In an open field there is only haze.
- Sun at 5 to 20 degrees above the horizon. Beams get their color from the main light; a warm sun over a cool scene reads best.
- Beams of 0.3 to 0.5 belong to the scene, 1 is a postcard.
- Stripes: temporal anti-aliasing on, or 48 steps.
- Beams run across a character's face: they are added light; draw the hero later or keep the strength under 0.3.

**Order of work**: real lights and shadows first, then ambient occlusion, then shafts. If corners need an intensity above 1.5, the ambient light is too bright: lower that.

Performance and fallbacks: [screen-space effects](../post-processing/screen-space-effects.md).
