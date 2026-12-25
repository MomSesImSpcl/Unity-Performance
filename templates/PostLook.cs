using System;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Builds a look (grading, glow, lens effects, scene light) as a saved Volume Profile and renders it next to the scene without it.
/// URP 17.7. Put this file in an Editor folder. Running it again with the same path updates the profile.
/// </summary>
public sealed class PostLook
{
    /// <summary>The profile asset that holds the look.</summary>
    readonly VolumeProfile profile;

    /// <summary>Color that replaces the skybox, or null to leave the camera's background alone.</summary>
    Color? fill;

    /// <summary>Opens or creates the profile.</summary>
    /// <param name="assetPath">Path below Assets: builds keep only effects that a profile there uses.</param>
    public PostLook(string assetPath)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(assetPath));
        profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(assetPath);
        if (profile == null) profile = VolumeProfileFactory.CreateVolumeProfileAtPath(assetPath);
        foreach (VolumeComponent component in profile.components) component.SetAllOverridesTo(false);
    }

    /// <summary>Tonemapping, White Balance and Color Adjustments. Exposure in stops, the others from -100 to 100.</summary>
    public void Tone(TonemappingMode mode, float exposure, float temperature, float tint, float contrast, float saturation)
    {
        Get<Tonemapping>().mode.Override(mode);
        var balance = Get<WhiteBalance>();
        balance.temperature.Override(temperature);
        balance.tint.Override(tint);
        var color = Get<ColorAdjustments>();
        color.postExposure.Override(exposure);
        color.contrast.Override(contrast);
        color.saturation.Override(saturation);
    }

    /// <summary>Channel Mixer: each output channel as percent of the red, green and blue input. Neutral: 100 on its own channel.</summary>
    public void Mixer((float r, float g, float b) red, (float r, float g, float b) green, (float r, float g, float b) blue)
    {
        var mixer = Get<ChannelMixer>();
        mixer.redOutRedIn.Override(red.r);
        mixer.redOutGreenIn.Override(red.g);
        mixer.redOutBlueIn.Override(red.b);
        mixer.greenOutRedIn.Override(green.r);
        mixer.greenOutGreenIn.Override(green.g);
        mixer.greenOutBlueIn.Override(green.b);
        mixer.blueOutRedIn.Override(blue.r);
        mixer.blueOutGreenIn.Override(blue.g);
        mixer.blueOutBlueIn.Override(blue.b);
    }

    /// <summary>Split Toning. #808080 is neutral; the balance from -100 to 100 moves the border between both.</summary>
    public void Split(string shadows, string highlights, float balance = 0f)
    {
        var split = Get<SplitToning>();
        split.shadows.Override(Hex(shadows));
        split.highlights.Override(Hex(highlights));
        split.balance.Override(balance);
    }

    /// <summary>Shadows Midtones Highlights. #FFFFFF is neutral, the last value lifts or lowers the brightness.</summary>
    public void Regions((string color, float light) shadows, (string color, float light) midtones, (string color, float light) highlights)
    {
        var regions = Get<ShadowsMidtonesHighlights>();
        regions.shadows.Override(Wheel(shadows));
        regions.midtones.Override(Wheel(midtones));
        regions.highlights.Override(Wheel(highlights));
    }

    /// <summary>Color Curves, Hue vs Hue. Hues: 0 red, .08 orange, .17 yellow, .33 green, .5 cyan, .61 sky, .83 magenta; value .5 = unchanged.</summary>
    public void ShiftHues(params (float hue, float value)[] keys) => Get<ColorCurves>().hueVsHue.Override(Curve(keys));

    /// <summary>Color Curves, Hue vs Sat. Same hues; value 0 = gray, .5 = unchanged, 1 = double.</summary>
    public void SaturateHues(params (float hue, float value)[] keys) => Get<ColorCurves>().hueVsSat.Override(Curve(keys));

    /// <summary>Bloom. The tint gives the glow its color where the light itself burns out to white.</summary>
    public void Glow(float threshold, float intensity, float scatter, string tint)
    {
        var bloom = Get<Bloom>();
        bloom.threshold.Override(threshold);
        bloom.intensity.Override(intensity);
        bloom.scatter.Override(scatter);
        bloom.tint.Override(Hex(tint));
    }

    /// <summary>Vignette. A light above 1 brightens the corners instead of darkening them.</summary>
    public void Edges(float intensity, float smoothness, string color = "#000000", float light = 1f)
    {
        var vignette = Get<Vignette>();
        vignette.intensity.Override(intensity);
        vignette.smoothness.Override(smoothness);
        vignette.color.Override(Hex(color) * light);
    }

    /// <summary>Film Grain. A higher response removes the grain from bright areas.</summary>
    public void Grain(FilmGrainLookup type, float intensity, float response)
    {
        var grain = Get<FilmGrain>();
        grain.type.Override(type);
        grain.intensity.Override(intensity);
        grain.response.Override(response);
    }

    /// <summary>Chromatic Aberration.</summary>
    public void Fringes(float intensity) => Get<ChromaticAberration>().intensity.Override(intensity);

    /// <summary>Bokeh Depth of Field. More blur: lower aperture, longer focal length, nearer focus. Perspective cameras only.</summary>
    public void Focus(float distance, float focalLength, float aperture)
    {
        var focus = Get<DepthOfField>();
        focus.mode.Override(DepthOfFieldMode.Bokeh);
        focus.focusDistance.Override(distance);
        focus.focalLength.Override(focalLength);
        focus.aperture.Override(aperture);
    }

    /// <summary>
    /// Changes the light of the open scene: main light, flat ambient light, fog and the exposure of the skybox.
    /// Leave it out when the light must stay as it is; the grade alone then gives a weaker version of the look.
    /// </summary>
    /// <param name="density">Density of the Exponential Squared fog per meter; 0 turns the fog off.</param>
    /// <param name="sky">Factor on the skybox exposure; works on a copy of the material. 0 = <see cref="Apply"/> fills
    /// the camera's background with the fog color: for thick fog, water and storms. Scene fog does not touch a skybox, so far towers would
    /// stand in front of it like cutouts. Undo, or the camera's Background Type, brings the skybox back.</param>
    public void Scene(string sun, float intensity, string ambient, string fog, float density, float sky = 1f)
    {
        if (RenderSettings.sun != null)
        {
            Undo.RecordObject(RenderSettings.sun, "Look light");
            RenderSettings.sun.color = Hex(sun);
            RenderSettings.sun.intensity = intensity;
        }
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = Hex(ambient);
        RenderSettings.fog = density > 0f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = Hex(fog);
        RenderSettings.fogDensity = density;
        fill = sky == 0f ? Hex(fog) : null;
        if (sky == 0f || RenderSettings.skybox == null || !RenderSettings.skybox.HasFloat("_Exposure")) return;
        // The copy remembers the first exposure, or every further run would multiply the factor again.
        string first = RenderSettings.skybox.GetTag("LookSky", false, string.Empty);
        if (sky == 1f && first.Length == 0) return;
        float exposure = first.Length == 0 ? RenderSettings.skybox.GetFloat("_Exposure") : float.Parse(first, CultureInfo.InvariantCulture);
        var copy = new Material(RenderSettings.skybox);
        copy.SetOverrideTag("LookSky", exposure.ToString("R", CultureInfo.InvariantCulture));
        copy.SetFloat("_Exposure", exposure * sky);
        RenderSettings.skybox = copy;
    }

    /// <summary>
    /// Saves the profile and shows it through a global Volume on the Default layer. Turns on post-processing for the camera
    /// and High Dynamic Range grading in the active URP Asset, without which the grade works on clipped colors.
    /// </summary>
    /// <returns>The Volume that shows the look.</returns>
    public Volume Apply(Camera camera, float priority = 10f)
    {
        foreach (VolumeComponent component in profile.components) EditorUtility.SetDirty(component);
        EditorUtility.SetDirty(profile);

        UniversalRenderPipelineAsset pipeline = UniversalRenderPipeline.asset;
        pipeline.supportsHDR = true;
        pipeline.colorGradingMode = ColorGradingMode.HighDynamicRange;
        EditorUtility.SetDirty(pipeline);
        AssetDatabase.SaveAssets();

        UniversalAdditionalCameraData data = camera.GetUniversalAdditionalCameraData();
        data.renderPostProcessing = true;
        data.dithering = true;
        if (fill.HasValue)
        {
            Undo.RecordObject(camera, "Look sky");
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = fill.Value;
        }
        data.volumeLayerMask |= 1;

        GameObject owner = GameObject.Find("Look Volume");
        if (owner == null) owner = new GameObject("Look Volume", typeof(Volume));
        var volume = owner.GetComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = priority;
        volume.sharedProfile = profile;
        return volume;
    }

    /// <summary>Renders the camera without the look (left) and with it (right) into one PNG. Look at the picture before calling the look done.</summary>
    /// <param name="path">For example Logs/look.png. Not below Temp, which Unity deletes on exit.</param>
    /// <returns>Mean brightness and the share of nearly black and nearly white pixels, before and after.</returns>
    public static string Capture(Camera camera, Volume volume, string path, int width = 1280, int height = 720)
    {
        volume.enabled = false;
        Texture2D before = Shoot(camera, width, height);
        volume.enabled = true;
        return Compare(before, Shoot(camera, width, height), path);
    }

    /// <summary>Renders the camera into a new texture, as the player sees it.</summary>
    public static Texture2D Shoot(Camera camera, int width = 1280, int height = 720)
    {
        // URP gives its color buffer the format of the target: an 8-bit target would cut off everything above 1 before bloom.
        var target = new RenderTexture(width, height, 32, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear);
        var shown = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        var picture = new Texture2D(width, height, TextureFormat.RGB24, false);
        RenderTexture oldTarget = camera.targetTexture, oldActive = RenderTexture.active;
        var request = new RenderPipeline.StandardRequest { destination = target };
        // The first of the two frames settles the Volume stack.
        for (int i = 0; i < 2; i++) RenderPipeline.SubmitRenderRequest(camera, request);
        Graphics.Blit(target, shown);
        RenderTexture.active = shown;
        picture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        camera.targetTexture = oldTarget;
        RenderTexture.active = oldActive;
        UnityEngine.Object.DestroyImmediate(target);
        UnityEngine.Object.DestroyImmediate(shown);
        return picture;
    }

    /// <summary>Writes two pictures of the same size side by side into one PNG and destroys them.</summary>
    /// <returns>Mean brightness and the share of nearly black and nearly white pixels, before and after.</returns>
    public static string Compare(Texture2D before, Texture2D after, string path)
    {
        int width = before.width, height = before.height;
        var sheet = new Texture2D(width * 2, height, TextureFormat.RGB24, false);
        string report = path;
        for (int side = 0; side < 2; side++)
        {
            Color[] pixels = (side == 0 ? before : after).GetPixels();
            sheet.SetPixels(width * side, 0, width, height, pixels);
            float sum = 0f, black = 0f, white = 0f;
            foreach (Color pixel in pixels)
            {
                float light = pixel.grayscale;
                sum += light;
                if (light < 0.03f) black++;
                if (light > 0.98f) white++;
            }
            float percent = 100f / pixels.Length;
            report += $"\n{(side == 0 ? "without" : "with")}: brightness {sum * percent:F0} %, nearly black {black * percent:F1} %, nearly white {white * percent:F1} %";
        }
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
        File.WriteAllBytes(path, sheet.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(sheet);
        UnityEngine.Object.DestroyImmediate(before);
        UnityEngine.Object.DestroyImmediate(after);
        return report;
    }

    /// <summary>Finds an override in the profile or adds it as part of the asset.</summary>
    T Get<T>() where T : VolumeComponent =>
        profile.TryGet(out T component) ? component : VolumeProfileFactory.CreateVolumeComponent<T>(profile, false, false);

    /// <summary>Converts a trackball setting: color plus brightness offset.</summary>
    static Vector4 Wheel((string color, float light) value)
    {
        Color color = Hex(value.color);
        return new Vector4(color.r, color.g, color.b, value.light);
    }

    /// <summary>Builds a looping hue curve.</summary>
    static TextureCurve Curve((float hue, float value)[] keys) =>
        new TextureCurve(Array.ConvertAll(keys, key => new Keyframe(key.hue, key.value)), 0.5f, true, new Vector2(0f, 1f));

    /// <summary>Reads a color such as #FF8800.</summary>
    static Color Hex(string text) =>
        ColorUtility.TryParseHtmlString(text, out Color color) ? color : throw new ArgumentException("Not a color: " + text);
}
