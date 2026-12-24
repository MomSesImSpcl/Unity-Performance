# How to use these recipes: run the code, find the setting, check the picture

Unity 6.7 / URP 17.7. The numbers are starting points chosen by eye on a test scene, not engine defaults. [What was rendered and looked at](../../research/post-processing-authoring/coverage.md).

## A look (pages style-*)
Copy [PostLook.cs](../../templates/PostLook.cs) into an `Editor` folder, then:
```csharp
using static UnityEngine.Rendering.Universal.TonemappingMode;
var look = new PostLook("Assets/Looks/Dark fantasy.asset");
// lines from the recipe
Volume volume = look.Apply(Camera.main);
Debug.Log(PostLook.Capture(Camera.main, volume, "Logs/look.png")); // left without, right with the look
```

| Code | Volume override in the Inspector |
| --- | --- |
| `Tone` | Tonemapping, White Balance (temperature, tint), Color Adjustments (Post Exposure, contrast, saturation) |
| `Mixer` | Channel Mixer: three numbers = red, green, blue input of the Red, Green, Blue output |
| `Split` | Split Toning: shadows, highlights, balance |
| `Regions` | Shadows Midtones Highlights: color, brightness slider |
| `ShiftHues`, `SaturateHues` | Color Curves: Hue vs Hue, Hue vs Sat |
| `Glow`, `Edges`, `Grain`, `Fringes`, `Focus` | Bloom, Vignette, Film Grain, Chromatic Aberration, Depth of Field (Bokeh) |
| `Scene` | main light, Environment Lighting, fog, skybox exposure; `sky: 0` fills the sky with the fog color, because scene fog does not touch a skybox |

## An effect (all other pages)
1. Copy [PostEffectFeature.cs](../../templates/PostEffectFeature.cs), [PostEffectVolume.cs](../../templates/PostEffectVolume.cs) and [PostEffect.shader](../../templates/PostEffect.shader).
2. Replace the part between EFFECT START and EFFECT END by the `hlsl` block of the recipe.
3. Renderer asset > Add Renderer Feature > Post Effect Feature; assign the shader.
4. The first comment of the block says the Injection Point (**Before** or **After Rendering Post Processing**) and the **Inputs**, such as Depth.
5. Camera: Post Processing on. Volume: override Post-processing Custom > Post Effect, Strength.

Two effects at once: rename class names, shader and Volume of the second copy.

**Drive it**
```csharp
volume.weight = strength;                                       // blends Strength and the grade together
Shader.SetGlobalVector("_Event", new Vector4(x, y, z, seconds)); // where and since when, if the block reads _Event
```

**Before or after post**
- Before: the picture is linear and unlimited; colors above 1 bloom and get tone mapped. For fog, light, distortion, damage.
- After: final colors, 0 to 1. For palettes, ink, scratches, wipes, because later steps would change their exact colors. Values are still linear in the shader; use `LinearToSRGB` before you compare or round them.

## Render, look, correct
Never report a look or an effect as done without having seen a picture of it. Name what you see, compare it with the wish, change the worst thing, render again. Checklist: [validation](../post-processing-authoring/validation.md). Not possible here? Then say so.
