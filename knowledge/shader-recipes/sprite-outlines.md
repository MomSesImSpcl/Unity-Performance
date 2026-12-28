# Sprite outlines, glow, inner glow and drop shadow

Start: Sprite Unlit Shader Graph (URP), texture property named `_MainTex`, or the sprite file in [templates](../shader-authoring/templates.md), which also holds the component that sends the sprite's atlas rect. No Shader Graph sample draws a sprite outline.

**Three conditions, or nothing shows outside the art**
- Sprite Mesh Type **Full Rect** and empty pixels around the art, at least as wide as the effect. The shader cannot draw outside the mesh.
- Atlas: Allow Rotation and Tight Packing off, or each sprite outside the atlas. Samples beyond the sprite rect must return 0, else the neighbor sprite appears.
- The target multiplies the finished color, outline included, by the SpriteRenderer color. For an outline that ignores it: turn on **Disable Color Tint**, multiply art by a Vertex Color node first, and multiply only the final alpha by its A.

**Samples** (`_SpriteRect` = corner xy, size zw in the texture; `texel` = 1 / texture size, from the Texture Size node or `_MainTex.GetDimensions`; in a graph use a Custom Function)
```hlsl
float SpriteAlpha(float2 uv) {
    float2 ok = step(_SpriteRect.xy, uv) * step(uv, _SpriteRect.xy + _SpriteRect.zw);
    return SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, uv, 0).a * ok.x * ok.y;
}
float Dilate(float2 uv, float texels) {
    float m = 0;
    for (int i = 0; i < 12; i++) {
        float2 dir; sincos(i * 0.5235988, dir.y, dir.x);
        m = max(m, SpriteAlpha(uv + dir * texels * texel));
    }
    return m;
}
float Blur(float2 uv, float texels) {   // 1 inside, about 0.5 on an edge, 0 outside
    float sum = SpriteAlpha(uv), w = 1;
    for (int r = 1; r <= 3; r++) for (int i = 0; i < 12; i++) {
        float2 dir; sincos((i + 0.5 * r) * 0.5235988, dir.y, dir.x);
        float k = 1.2 - 0.3 * r; w += k;
        sum += k * SpriteAlpha(uv + dir * texels * r / 3 * texel);
    }
    return sum / w;
}
```

| Effect | With art color `c`, art alpha `a` | Start (64 to 128 px sprite) |
| --- | --- | --- |
| Outer line | `m = Dilate(uv, w)`; `rgb = lerp(lineColor, c, a)`; `alpha = max(a, m)` | w 2 texels; above 4, add a second ring at w/2 |
| Pixel-art line | the 4 neighbors at exactly 1 texel, Point filter | w 1 |
| Inner line | `a * (1 - min of the neighbor alphas)`, lerp to line color | w 1 to 2 |
| Outer glow | `g = pow(saturate(2 * Blur(uv, R)), 1.5)`; `rgb = lerp(glowColor, c, a)`; `alpha = max(a, 0.8 * g)` | R 10 texels |
| Inner glow | `g = a * pow(saturate(2 * (1 - Blur(uv, R))), 2)`; `rgb += glowColor * 0.8 * g` | R 7 texels |
| Drop shadow | `s = 0.5 * SpriteAlpha(uv - offset * texel)`; `alpha = a + s * (1 - a)`; `rgb = c * a / max(alpha, 0.001)` | offset (4, -4) texels |

`flipX` mirrors the mesh, so the shadow flips too: negate offset.x from C#. Often simpler: a child SpriteRenderer with the same sprite, black at alpha 0.5, moved and one lower Order in Layer.

**Wide glow (over 12 texels)** shows the rings. Two ways that cost less than the 37 samples of `Blur`:

- **The sprite does not change its shape while it glows** (icons, items, cards, buildings): bake the glow once into a small texture and draw it behind the sprite, in any color, pulsing by alpha. One sample, no empty border needed, works with every sprite shader and in uGUI. 0.015 / 0.014 ms per full screen (GTX 1080 Ti) instead of 0.20 ms. Editor script: [glow baker](#baked-glow).
- **Animated sprite**: read coarse mips, which are already blurred. Needs Generate Mipmaps on the texture and Trilinear reading; in an atlas a neighbor closer than the glow radius glows too: keep the sprite out of it, or raise `SpriteAtlasPackingSettings.padding`. 0.097 / 0.096 ms with 9 samples; with 5 the glow gets blocky, with one it follows the texel grid.

```hlsl
// R = glow radius in texels, up to about 32. sampler_TrilinearClamp comes with Core.hlsl.
float WideBlur(float2 uv, float R)
{
    float lod = log2(R * 0.6), sum = 0;
    for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++)
    {
        float2 at = uv + float2(x, y) * R * 0.55 * texel, ok = step(_SpriteRect.xy, at) * step(at, _SpriteRect.xy + _SpriteRect.zw);
        sum += (2 - abs(x)) * (2 - abs(y)) * SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_TrilinearClamp, at, lod).a * ok.x * ok.y;
    }
    return sum / 16;      // used like Blur
}
```

A pulse: multiply the glow by `0.75 + 0.25 * sin(t * 3)`. Costs: [numbers](../../numbers/sprite-shaders.md).

In Sprite Lit the glow darkens with the lights: [emission routes](sprite-lighting.md). A fixed screen width needs `w * texelsPerPixel`, = `fwidth(uv) / texel`.

More: [atlas UV](../shader-techniques/atlas-uv.md), [sprite host](../shader-authoring/sprites-atlases.md), [start values](../shader-authoring/look-values.md).

## Baked glow

Editor script (folder `Editor`): select sprites, Assets > Bake Sprite Glow. It writes a small white picture beside the sprite, blurred and with the pivot in the same place: a second SpriteRenderer behind the first, tinted in the glow color. As an `Image`, which stretches a sprite into its own rect: pivot of both RectTransforms = `sprite.pivot / sprite.rect.size` of its own sprite, both at the same position, size of the glow = size of the icon x `glow.rect.size * 4 / icon.rect.size`.

```csharp
using System.IO;
using UnityEditor;
using UnityEngine;

/// Writes a soft white copy of the sprite's shape: a second sprite to draw behind the first, in any color, without a shader.
static class GlowBaker
{
    const int Down = 4;                                  // sprite texels per glow texel: a blur needs no more

    [MenuItem("Assets/Bake Sprite Glow")]
    static void BakeSelected()
    {
        foreach (string guid in Selection.assetGUIDs)
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GUIDToAssetPath(guid)))
                if (asset is Sprite sprite) Bake(sprite, 16);
    }

    // radius: how far the glow reaches, in texels of the sprite; the same look as R in the shader version
    public static string Bake(Sprite sprite, int radius)
    {
        string path = Path.Combine(Path.GetDirectoryName(AssetDatabase.GetAssetPath(sprite)), sprite.name + "_Glow.png");
        if (File.Exists(path) && !EditorUtility.DisplayDialog("Bake Sprite Glow", path + " exists already.", "Replace", "Keep")) return path;
        int r = Mathf.Max(1, Mathf.RoundToInt(0.55f * radius / Down - 0.5f)), border = 3 * r + 1;
        int w = Mathf.CeilToInt(sprite.rect.width / Down) + 2 * border, h = Mathf.CeilToInt(sprite.rect.height / Down) + 2 * border;
        var alpha = new float[w * h];
        var pixels = Read(sprite.texture);                // also from a compressed texture that is not readable
        for (int y = 0; y < (int)sprite.rect.height; y++)
            for (int x = 0; x < (int)sprite.rect.width; x++)
                alpha[(y / Down + border) * w + x / Down + border] += pixels[((int)sprite.rect.y + y) * sprite.texture.width + (int)sprite.rect.x + x].a / (255f * Down * Down);
        for (int pass = 0; pass < 3; pass++)              // three box blurs come close to a Gaussian
        {
            alpha = Box(alpha, w, h, 1, w, r);
            alpha = Box(alpha, w, h, w, 1, r);
        }
        var glow = new Color32[w * h];
        for (int i = 0; i < glow.Length; i++) glow[i] = new Color32(255, 255, 255, (byte)(255 * Mathf.Pow(Mathf.Clamp01(2 * alpha[i]), 1.5f)));
        var texture = new Texture2D(w, h, TextureFormat.RGBA32, false);
        texture.SetPixels32(glow);
        File.WriteAllBytes(path, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path);

        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = sprite.pixelsPerUnit / Down;
        importer.spritePivot = new Vector2((sprite.pivot.x / Down + border) / w, (sprite.pivot.y / Down + border) / h);
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.Custom;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
        return path;
    }

    static float[] Box(float[] source, int w, int h, int step, int other, int radius)
    {
        var result = new float[source.Length];
        int length = step == 1 ? w : h, lines = step == 1 ? h : w;
        for (int line = 0; line < lines; line++)
            for (int i = 0; i < length; i++)
            {
                float sum = 0;
                for (int k = Mathf.Max(0, i - radius); k <= Mathf.Min(length - 1, i + radius); k++) sum += source[line * other + k * step];
                result[line * other + i * step] = sum / (2 * radius + 1);
            }
        return result;
    }

    static Color32[] Read(Texture2D texture)
    {
        var target = RenderTexture.GetTemporary(texture.width, texture.height, 0, RenderTextureFormat.ARGB32);
        Graphics.Blit(texture, target);
        var before = RenderTexture.active;
        RenderTexture.active = target;
        var copy = new Texture2D(texture.width, texture.height, TextureFormat.RGBA32, false);
        copy.ReadPixels(new Rect(0, 0, texture.width, texture.height), 0, 0);
        RenderTexture.active = before;
        RenderTexture.ReleaseTemporary(target);
        var pixels = copy.GetPixels32();
        Object.DestroyImmediate(copy);
        return pixels;
    }
}
```
