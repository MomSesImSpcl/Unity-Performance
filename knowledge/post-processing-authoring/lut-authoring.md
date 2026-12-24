# Color grade from an image editor (LUT)

Unity 6.7 / URP 17.7. Take a LUT when a colorist works in Photoshop, Affinity, Krita or Resolve. Otherwise the [built-in tools](builtin-color-tools.md) are easier to change and blend between places.

**Steps**
1. Set tone mapper and exposure first; they stay as they are. All other grading overrides **off**: they would be applied a second time (in Low Dynamic Range grading they even run after the LUT).
2. Take a screenshot of two or three typical places (Play mode, `ScreenCapture`), including gray, skin, the darkest corner.
3. Make the neutral strip (below) with the size of URP Asset > Post-processing > LUT Size, normally 32: a picture of **1024 × 32**.
4. Grade the screenshot with global color layers only: curves, levels, hue and saturation, selective color, gradient map. No blur, no masks, no vignette, no grain.
5. Copy the layers onto the neutral strip, save as PNG, same size, no color profile conversion.
6. Import: **sRGB off**, Compression None, Generate Mipmaps off, Wrap Clamp, Filter Bilinear.
7. Volume > **Color Lookup**: Lookup Texture, Contribution 1. Start around 0.7 if it looks heavy.

**Neutral strip** (Editor script):
```csharp
int n = 32;
var strip = new Texture2D(n * n, n, TextureFormat.RGB24, false, true);
for (int b = 0; b < n; b++) for (int g = 0; g < n; g++) for (int r = 0; r < n; r++)
    strip.SetPixel(r + b * n, g, new Color(r, g, b) / (n - 1));
System.IO.File.WriteAllBytes("Assets/Looks/Neutral.png", strip.EncodeToPNG());
AssetDatabase.Refresh();
```

**Check**: the neutral strip at Contribution 1 must change nothing.

| You see | Cause |
| --- | --- |
| No effect at all | size does not match LUT Size, or sRGB is on: URP then ignores it silently |
| Neutral strip changes the picture | compression, mipmaps, sRGB or a resized file |
| Colors turned around, green and dark swapped | strip upside down: green must rise from bottom to top |
| Bands in skies | curves too steep; grade softer, camera Dithering on |
| Bright lamps all look the same | the LUT gets the picture after tone mapping, 0 to 1; more range there is not possible |

**Changing between places**: LUT textures jump. Fade Contribution to 0, change, fade up; or use built-in tools for the places and one LUT for the whole game.

`.cube` files from Resolve: convert to a strip, or read them with a small importer; URP does not take them. HDRP has its own LUT format.

How URP bakes its own LUT, precision, cost: [grading](../post-processing/color-grading-tonemapping.md).
