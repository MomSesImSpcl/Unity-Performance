using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Runs a day over the scene: one Directional Light is the sun by day and the moon by night, and ambient light, fog, sky and lamps follow.
/// It swaps the two at 6 and 18 o'clock, when the light is off, so that no shadow jumps. Works in Play mode; the scene gets its own values back at the end.
/// </summary>
/// <remarks>Needs a material with the shader Skybox/Procedural in Lighting > Environment, else the sky keeps its brightness.</remarks>
public sealed class DayNight : MonoBehaviour
{
    [SerializeField, Range(0f, 24f), Tooltip("Time at the start.")]
    float hour = 8f;

    [SerializeField, Min(0f), Tooltip("Real minutes for 24 hours. 0 stops the clock; the game then sets Hour.")]
    float minutes = 20f;

    [SerializeField, Tooltip("The only Directional Light of the scene.")]
    Light sun;

    [SerializeField, Tooltip("Height of the sun at noon and of the moon at midnight, in degrees.")]
    Vector2 height = new(62f, 35f);

    [SerializeField, Tooltip("Where the sun rises, in degrees around the up axis. It travels from there to the other side.")]
    float east = -70f;

    [SerializeField, Tooltip("Lamps that go on in the dark. Their intensity in the Inspector is the one at night. They may also have LightMotion.")]
    Light[] lamps = { };

    [SerializeField, Tooltip("Material of the lamp glass, with the emission it has at night. Can stay empty.")]
    Material glass;

    [SerializeField, Tooltip("Color of sun and moon over 24 hours.")]
    Gradient color = Colors((0, 0x8FB0FF), (5.9f, 0x8FB0FF), (6.1f, 0xFF9A50), (8, 0xFFDCAE), (12, 0xFFF6E8), (16.5f, 0xFFD8A0), (17.9f, 0xFF9A50), (18.1f, 0x8FB0FF));

    [SerializeField, Tooltip("Intensity of sun and moon over 24 hours. Keep it 0 at 6 and 18.")]
    AnimationCurve intensity = Curve((0, 0.25f), (5.5f, 0.2f), (6, 0), (6.6f, 1.8f), (8, 2.6f), (12, 3), (16, 2.8f), (17.4f, 2.4f), (18, 0), (18.5f, 0.2f), (24, 0.25f));

    [SerializeField, Tooltip("Ambient light from above over 24 hours.")]
    Gradient sky = Colors((0, 0x26345A), (4.5f, 0x26345A), (6, 0x4A5C8C), (8, 0x8FA6C4), (12, 0xA2BADC), (16.5f, 0x7F90B4), (18, 0x4A5C8C), (20, 0x26345A));

    [SerializeField, Tooltip("Ambient light from the side over 24 hours.")]
    Gradient horizon = Colors((0, 0x202A48), (4.5f, 0x202A48), (6, 0x6A6480), (8, 0xA8B0B8), (12, 0xA0A8B2), (16.5f, 0xA08A86), (18, 0x6A6480), (20, 0x202A48));

    [SerializeField, Tooltip("Ambient light from below over 24 hours.")]
    Gradient ground = Colors((0, 0x12151F), (4.5f, 0x12151F), (6, 0x2C2A30), (8, 0x5C564E), (12, 0x7A746A), (16.5f, 0x4A4038), (18, 0x2C2A30), (20, 0x12151F));

    [SerializeField, Tooltip("Color of the fog over 24 hours, close to the color of the sky above the horizon.")]
    Gradient fog = Colors((0, 0x141C30), (4.5f, 0x141C30), (6, 0x8A7C90), (8, 0xC9D3DC), (12, 0xBFD0E0), (16.8f, 0xE0B48C), (18, 0x5C628A), (20, 0x141C30));

    [SerializeField, Tooltip("Exposure of the procedural sky over 24 hours.")]
    AnimationCurve exposure = Curve((0, 0.05f), (4.5f, 0.05f), (6, 0.5f), (8, 1.2f), (12, 1.7f), (17, 1.3f), (18, 0.5f), (20, 0.05f), (24, 0.05f));

    [SerializeField, Tooltip("Brightness of lamps and lamp glass over 24 hours, 1 = night.")]
    AnimationCurve lit = Curve((0, 1), (6, 1), (7, 0), (17.3f, 0), (18, 1), (24, 1));

    /// <summary>Copy of the sky, so that the material of the project keeps its values.</summary>
    Material skybox;

    /// <summary>The scene's own sky, put back at the end.</summary>
    Material oldSkybox;

    /// <summary>Intensity of each lamp at night.</summary>
    float[] nights;

    /// <summary>Emission of the lamp glass at night.</summary>
    Color glow;

    /// <summary>Time of day, 0 to 24. Setting it shows the new light at once.</summary>
    public float Hour
    {
        get => hour;
        set
        {
            hour = Mathf.Repeat(value, 24f);
            if (isActiveAndEnabled) Show();
        }
    }

    /// <summary>Remembers the values of the night and copies the sky.</summary>
    void OnEnable()
    {
        nights = System.Array.ConvertAll(lamps, lamp => lamp != null ? lamp.intensity : 0f);
        if (glass != null) glow = glass.GetColor(Emission);
        oldSkybox = RenderSettings.skybox;
        if (oldSkybox != null) RenderSettings.skybox = skybox = new Material(oldSkybox);
        RenderSettings.sun = sun;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        sun.useColorTemperature = false;
        Show();
    }

    /// <summary>Gives lamps, glass and sky their own values back.</summary>
    void OnDisable()
    {
        for (int i = 0; i < lamps.Length; i++)
            if (lamps[i] != null) lamps[i].intensity = nights[i];
        if (glass != null) glass.SetColor(Emission, glow);
        if (skybox == null) return;
        RenderSettings.skybox = oldSkybox;
        Destroy(skybox);
    }

    /// <summary>Moves the clock.</summary>
    void Update()
    {
        if (minutes > 0f) Hour += Time.deltaTime * 24f / (minutes * 60f);
    }

    /// <summary>Sets sun, ambient light, fog, sky and lamps to the current hour.</summary>
    void Show()
    {
        bool day = hour >= 6f && hour < 18f;
        float way = Mathf.Repeat(hour - 6f, 12f) / 12f;
        sun.transform.rotation = Quaternion.Euler(Mathf.Sin(way * Mathf.PI) * (day ? height.x : height.y), east + 180f * way, 0f);
        float now = hour / 24f;
        sun.color = color.Evaluate(now);
        sun.intensity = Mathf.Max(0f, intensity.Evaluate(hour));
        RenderSettings.ambientSkyColor = sky.Evaluate(now);
        RenderSettings.ambientEquatorColor = horizon.Evaluate(now);
        RenderSettings.ambientGroundColor = ground.Evaluate(now);
        RenderSettings.fogColor = fog.Evaluate(now);
        float bright = exposure.Evaluate(hour);
        RenderSettings.reflectionIntensity = Mathf.Clamp01(bright);
        if (skybox != null) skybox.SetFloat(Exposure, bright);
        float on = Mathf.Clamp01(lit.Evaluate(hour));
        for (int i = 0; i < lamps.Length; i++)
            if (lamps[i] != null) lamps[i].intensity = nights[i] * on; // a street lamp can be destroyed in the game
        if (glass != null) glass.SetColor(Emission, glow * on);
    }

    /// <summary>Shader property of the lamp glass.</summary>
    static readonly int Emission = Shader.PropertyToID("_EmissionColor");

    /// <summary>Shader property of the sky.</summary>
    static readonly int Exposure = Shader.PropertyToID("_Exposure");

    /// <summary>Gradient over 24 hours from colors written as 0xRRGGBB, at most eight.</summary>
    static Gradient Colors(params (float hour, int rgb)[] keys)
    {
        var gradient = new Gradient();
        gradient.SetKeys(System.Array.ConvertAll(keys, key => new GradientColorKey(new Color32((byte)(key.rgb >> 16), (byte)(key.rgb >> 8), (byte)key.rgb, 255), key.hour / 24f)),
            new[] { new GradientAlphaKey(1f, 0f) });
        return gradient;
    }

    /// <summary>Curve with straight lines between the hours, so that it never swings above or below its keys.</summary>
    static AnimationCurve Curve(params (float hour, float value)[] keys)
    {
        var curve = new AnimationCurve();
        foreach ((float hour, float value) in keys) curve.AddKey(new Keyframe(hour, value, 0f, 0f, 0f, 0f) { weightedMode = WeightedMode.Both });
        return curve;
    }
}
