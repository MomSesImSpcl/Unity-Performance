using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Lights the open scene from a few lines and renders it next to the way it was before: sun, ambient light, fog, sky and lamps.
/// URP 17.7; 2D scenes use Global2D and Lamp2D. Put this file and PostLook.cs in an Editor folder. Running it again replaces the lamps of the last run.
/// Colors are "#FF9A4A" or a temperature such as "2700K".
/// </summary>
/// <remarks>Undo brings the lamps and the sun back, but not ambient light, fog and sky: save the scene first.</remarks>
public sealed class LightLook
{
    /// <summary>A lamp reaches twice as far as the distance it is set for; there URP's soft range limit leaves this share of the light.</summary>
    const float RangeLoss = 0.879f;

    /// <summary>The camera of both pictures.</summary>
    readonly Camera camera;

    /// <summary>Parent of all lamps of this look.</summary>
    readonly Transform root;

    /// <summary>The scene before this run.</summary>
    readonly Texture2D before;

    /// <summary>Takes the first picture, then removes the lamps of the last run.</summary>
    /// <param name="name">Name of the parent object. Two looks with different names can exist side by side.</param>
    public LightLook(Camera camera, string name = "Light Look")
    {
        this.camera = camera;
        before = PostLook.Shoot(camera);
        GameObject old = GameObject.Find(name);
        if (old != null) Undo.DestroyObjectImmediate(old);
        root = new GameObject(name).transform;
        Undo.RegisterCreatedObjectUndo(root.gameObject, name);
    }

    /// <summary>All meshes and sprites with this name, for <see cref="Shine"/>. "Lamp" also finds Lamp (1) and Lamp_2, but not LampPole.</summary>
    public static Renderer[] Parts(string name) => Array.FindAll(UnityEngine.Object.FindObjectsByType<Renderer>(), part =>
        part.name.StartsWith(name, StringComparison.OrdinalIgnoreCase) && (part.name.Length == name.Length || !char.IsLetter(part.name[name.Length])));

    /// <summary>The middle of each of these <see cref="Parts"/>: the places for lamps.</summary>
    public static Vector3[] Places(string name) => Array.ConvertAll(Parts(name), part => part.bounds.center);

    /// <summary>Sun or moon: the Directional Light of the scene, created if there is none.</summary>
    /// <param name="height">Degrees above the horizon: 10 long shadows, 50 a new scene, 90 straight down.</param>
    /// <param name="direction">Where the light travels: 0 along +Z, 90 along +X. Light from the side shows form, from behind the camera it looks flat.</param>
    /// <param name="intensity">1 shows a white wall that faces the light as white. 0 turns the light off.</param>
    /// <param name="shadow">Darkness of the shadows, 0 to 1.</param>
    public Light Sun(float height, float direction, string color, float intensity, float shadow = 1f)
    {
        Light sun = RenderSettings.sun;
        if (sun == null)
            foreach (Light light in UnityEngine.Object.FindObjectsByType<Light>())
                if (light.type == LightType.Directional) sun = light;
        if (sun == null)
        {
            sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            Undo.RegisterCreatedObjectUndo(sun.gameObject, "Sun");
        }
        Undo.RecordObjects(new UnityEngine.Object[] { sun, sun.transform }, "Sun");
        RenderSettings.sun = sun;
        sun.enabled = intensity > 0f;
        sun.transform.rotation = Quaternion.Euler(height, direction, 0f);
        return Set(sun, color, intensity, shadow);
    }

    /// <summary>Light without direction, the color of the shadows: from above, from the side and from below.</summary>
    /// <param name="reflections">Strength of the sky in shiny surfaces. They keep showing the old sky, so lower it for evening and night.</param>
    public void Ambient(string sky, string horizon, string ground, float reflections = 1f)
    {
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = Hex(sky);
        RenderSettings.ambientEquatorColor = Hex(horizon);
        RenderSettings.ambientGroundColor = Hex(ground);
        RenderSettings.reflectionIntensity = reflections;
    }

    /// <summary>Fog that hides 63 % of a surface at 1 / density meters.</summary>
    /// <param name="density">Exponential Squared, per meter; 0 turns the fog off.</param>
    /// <param name="fill">Fills the background with the fog color. Fog does not touch a skybox, so in thick fog far objects would stand in front of it like cutouts.</param>
    public void Fog(string color, float density, bool fill = false)
    {
        RenderSettings.fog = density > 0f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = Hex(color);
        RenderSettings.fogDensity = density;
        Undo.RecordObject(camera, "Background");
        camera.clearFlags = fill ? CameraClearFlags.SolidColor : CameraClearFlags.Skybox;
        camera.backgroundColor = Hex(color);
    }

    /// <summary>Unity's procedural sky, which follows the height and color of the sun.</summary>
    /// <param name="exposure">Brightness: day 1.3, night 0.05 to 0.2.</param>
    /// <param name="air">Atmosphere Thickness: below 1 deep blue to black, above 1 pale, then orange near a low sun.</param>
    public void Sky(float exposure, float air, string tint, string ground)
    {
        var sky = new Material(Shader.Find("Skybox/Procedural")) { name = "Light Look Sky" };
        sky.SetFloat("_Exposure", exposure);
        sky.SetFloat("_AtmosphereThickness", air);
        sky.SetColor("_SkyTint", Hex(tint));
        sky.SetColor("_GroundColor", Hex(ground));
        RenderSettings.skybox = sky;
    }

    /// <summary>Point light, set by what it should do instead of by intensity: this much light on a surface this far away.</summary>
    /// <param name="brightness">1 = as bright as a sun of intensity 1.</param>
    /// <param name="at">Distance in meters from the lamp to the floor, wall or table it is meant for.</param>
    /// <param name="shadow">Darkness of the shadows; 0 casts none. A Point light needs six shadow maps, a <see cref="Spot"/> one.</param>
    public Light Lamp(string name, Vector3 position, string color, float brightness, float at, float shadow = 0f)
    {
        var light = new GameObject(name).AddComponent<Light>();
        light.type = LightType.Point;
        light.transform.SetParent(root, false);
        light.transform.position = position;
        light.range = at * 2f;
        return Set(light, color, brightness * at * at / RangeLoss, shadow);
    }

    /// <summary>Spot light with this much light at its target.</summary>
    /// <param name="angle">Full cone in degrees. The pool on the floor is 2 x distance x tan(angle / 2) wide.</param>
    /// <param name="edge">Share of the cone that is evenly bright: 0.4 soft pool, 0.95 hard theatre edge.</param>
    public Light Spot(string name, Vector3 position, Vector3 target, string color, float brightness, float angle, float shadow = 1f, float edge = 0.4f)
    {
        Vector3 aim = target - position;
        Light light = Lamp(name, position, color, brightness, aim.magnitude, shadow);
        light.type = LightType.Spot;
        light.spotAngle = angle;
        light.innerSpotAngle = angle * edge;
        light.transform.rotation = Quaternion.LookRotation(aim, Mathf.Abs(aim.normalized.y) > 0.99f ? Vector3.forward : Vector3.up);
        return light;
    }

    /// <summary>Glowing rectangle for a window or a ceiling panel: soft light without any cost in the game, but it exists only in the bake of <see cref="Bounce"/>.</summary>
    /// <param name="target">Point it faces.</param>
    /// <param name="intensity">Moonlit window 0.5, ceiling panel 34: the smaller the rectangle, the more.</param>
    /// <param name="size">Width and height in meters.</param>
    public Light Area(string name, Vector3 position, Vector3 target, string color, float intensity, Vector2 size)
    {
        Light light = Spot(name, position, target, color, 1f, 90f);
        light.type = LightType.Rectangle;
        light.intensity = intensity;
        light.areaSize = size;
        light.range = 30f;
        light.lightmapBakeType = LightmapBakeType.Baked;
        return light;
    }

    /// <summary>2D scenes: the light every sprite gets, 1 = the colors of the sprite. Without it every layer that no lamp reaches is black.</summary>
    /// <param name="layers">Sorting layers it lights; none = all. A second call with "Characters" gives these a brighter light than the room.</param>
    public Light2D Global2D(string color, float intensity, params string[] layers)
    {
        int[] own = layers.Length == 0 ? Array.ConvertAll(SortingLayer.layers, layer => layer.id) : Array.ConvertAll(layers, SortingLayer.NameToID);
        foreach (Light2D other in UnityEngine.Object.FindObjectsByType<Light2D>())
        {
            if (other.lightType != Light2D.LightType.Global) continue;
            Undo.RecordObject(other, "Layers");
            other.targetSortingLayers = Array.FindAll(other.targetSortingLayers, id => Array.IndexOf(own, id) < 0);
        }
        Light2D light = Set2D("Global Light 2D", Vector2.zero, Light2D.LightType.Global, color, intensity);
        light.targetSortingLayers = own;
        return light;
    }

    /// <summary>2D scenes: a round lamp. Walls and crates block it when they have a Shadow Caster 2D.</summary>
    /// <param name="intensity">Added to the global light: 1 to 1.5 for a torch.</param>
    /// <param name="radius">Units until the light ends.</param>
    /// <param name="shadow">Darkness of the shadows; 0 casts none.</param>
    /// <param name="falloff">0 is bright up to the edge, 1 fades early.</param>
    public Light2D Lamp2D(string name, Vector2 position, string color, float intensity, float radius, float shadow = 0.9f, float falloff = 0.6f)
    {
        Light2D light = Set2D(name, position, Light2D.LightType.Point, color, intensity);
        light.pointLightInnerRadius = 0f;
        light.pointLightOuterRadius = radius;
        light.falloffIntensity = falloff;
        light.shadowsEnabled = shadow > 0f;
        light.shadowIntensity = shadow;
        var normals = new SerializedObject(light);
        normals.FindProperty("m_NormalMapQuality").intValue = (int)Light2D.NormalMapQuality.Fast;
        normals.FindProperty("m_NormalMapDistance").floatValue = radius / 3f; // height of the lamp: too low, and it only grazes the floor
        normals.ApplyModifiedPropertiesWithoutUndo();
        return light;
    }

    /// <summary>Light through leaves, blinds or a window: a pattern in front of a light (a cookie). Not for Point lights.</summary>
    /// <param name="pattern">Share of the light that passes at x, y; both run from 0 to 1.</param>
    /// <param name="meters">Size of the pattern under the sun, where it repeats. A Spot light shows it once, as wide as its cone.</param>
    public static void Cookie(Light light, Func<float, float, float> pattern, float meters = 5f)
    {
        const int size = 256;
        var pixels = new Color[size * size];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white * Mathf.Clamp01(pattern((i % size + 0.5f) / size, (i / size + 0.5f) / size));
        var cookie = new Texture2D(size, size, TextureFormat.RGBA32, true, true)
        {
            name = light.name + " Cookie",
            wrapMode = light.type == LightType.Directional ? TextureWrapMode.Mirror : TextureWrapMode.Clamp,
        };
        cookie.SetPixels(pixels);
        cookie.Apply();
        light.cookie = cookie;
        light.GetUniversalAdditionalLightData().lightCookieSize = Vector2.one * meters;
    }

    /// <summary>Makes lamp glass, flames, windows and signs look lit. It lights nothing around them: that is the job of a lamp next to it.</summary>
    /// <param name="strength">Above the bloom threshold it glows. Above about 4 the color burns out to white.</param>
    public void Shine(string color, float strength, params Renderer[] parts)
    {
        foreach (Renderer part in parts)
        {
            Undo.RecordObject(part, "Shine");
            part.shadowCastingMode = ShadowCastingMode.Off; // else the glass blocks the lamp inside it
            var lit = new Material(part.sharedMaterial) { globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmission };
            lit.EnableKeyword("_EMISSION");
            lit.SetColor("_EmissionColor", Hex(color).linear * strength);
            part.sharedMaterial = lit;
        }
    }

    /// <summary>
    /// Bakes the light that floor and walls throw back, and a reflection of the room for metal and glass. Call it after the last lamp.
    /// Walls, floor and furniture must be Static and the scene saved; people and movable things get their light from probes.
    /// It sets every lamp of the scene except <see cref="Area"/> to Mixed and replaces the lighting settings and the existing bake of the scene. Undo does not bring them back.
    /// </summary>
    /// <param name="room">Inside of the room.</param>
    /// <param name="strength">1 = as in reality, up to 1.5 for a friendlier room. More looks flat: use brighter lamps instead.</param>
    /// <returns>The number of lightmaps, or what is missing.</returns>
    public string Bounce(Bounds room, float strength = 1.2f)
    {
        if (string.IsNullOrEmpty(EditorSceneManager.GetActiveScene().path)) return "Not baked: save the scene first";
        MeshRenderer[] still = Array.FindAll(UnityEngine.Object.FindObjectsByType<MeshRenderer>(), part =>
            GameObjectUtility.AnyStaticEditorFlagsSet(part.gameObject, StaticEditorFlags.ContributeGI) && part.TryGetComponent(out MeshFilter filter) && filter.sharedMesh != null);
        if (still.Length == 0) return "Not baked: set walls, floor and furniture to Static";
        foreach (MeshRenderer part in still)
            part.receiveGI = part.bounds.size.magnitude > 1f && part.GetComponent<MeshFilter>().sharedMesh.HasVertexAttribute(VertexAttribute.TexCoord1) ? ReceiveGI.Lightmaps : ReceiveGI.LightProbes;
        foreach (Light lamp in UnityEngine.Object.FindObjectsByType<Light>()) if (lamp.type != LightType.Rectangle) lamp.lightmapBakeType = LightmapBakeType.Mixed;

        var points = new List<Vector3>();
        for (float x = room.min.x + 0.3f; x < room.max.x; x += 1.2f)
            for (float z = room.min.z + 0.3f; z < room.max.z; z += 1.2f)
                for (float y = room.min.y + 0.2f; y < room.max.y; y += 0.8f) points.Add(new Vector3(x, y, z));
        Child("Light Probes").AddComponent<LightProbeGroup>().probePositions = points.ToArray();

        ReflectionProbe mirror = Child("Reflection").AddComponent<ReflectionProbe>();
        mirror.transform.position = room.center;
        mirror.size = room.size + Vector3.one * 0.4f;
        mirror.blendDistance = 0f; // the default fades into the sky over the last meter: a blue floor and blue shelves at night
        mirror.boxProjection = true;

        Lightmapping.lightingSettings = new LightingSettings
        {
            name = "Room", bakedGI = true, realtimeGI = false, mixedBakeMode = MixedLightingMode.IndirectOnly, directionalityMode = LightmapsMode.NonDirectional,
            lightmapper = LightingSettings.Lightmapper.UnityComputeGPU, lightmapResolution = 24f, lightmapMaxSize = 1024, indirectSampleCount = 256, maxBounces = 4, indirectScale = strength,
        };
        if (!Lightmapping.Bake()) return "The bake failed: see the console";
        bool boxes = UniversalRenderPipeline.asset != null && UniversalRenderPipeline.asset.reflectionProbeBoxProjection;
        return LightmapSettings.lightmaps.Length + " lightmaps" + (boxes ? "" : ". Reflections are shifted: switch on Box Projection in the URP Asset (Lighting > Reflection Probes)");
    }

    /// <summary>A new object of this look.</summary>
    GameObject Child(string name)
    {
        var child = new GameObject(name);
        child.transform.SetParent(root, false);
        return child;
    }

    /// <summary>Renders the scene and writes it (right) next to the picture from before this run (left). Look at the picture before calling the light done.</summary>
    /// <param name="path">For example Logs/light.png. Not below Temp, which Unity deletes on exit.</param>
    /// <returns>Brightness of both pictures and every project setting that hides a part of the light.</returns>
    public string Save(string path)
    {
        string report = PostLook.Compare(before, PostLook.Shoot(camera), path);
        UniversalRenderPipelineAsset pipeline = UniversalRenderPipeline.asset;
        bool shadows = Array.Exists(root.GetComponentsInChildren<Light>(), lamp => lamp.shadows != LightShadows.None);
        if (shadows && !pipeline.supportsAdditionalLightShadows) report += "\nLamps cast no shadows: turn on Lighting > Additional Lights > Cast Shadows in " + pipeline.name;
        bool flat = root.GetComponentInChildren<Light2D>() != null;
        if (flat && !(pipeline.rendererDataList[0] is Renderer2DData)) report += "\n2D lights do nothing: the first renderer of " + pipeline.name + " must be a 2D Renderer";
        if (!flat && !pipeline.supportsSoftShadows) report += "\nShadows have hard, stepped edges: turn on Shadows > Soft Shadows in " + pipeline.name;
        if (!pipeline.supportsHDR) report += "\nBright lamps are cut off and do not glow: turn on Quality > HDR in " + pipeline.name;
        if (!camera.GetUniversalAdditionalCameraData().renderPostProcessing) report += "\nNo tone mapping and no glow: turn on Rendering > Post Processing on the camera";
        return report;
    }

    /// <summary>Sets what sun and lamps have in common.</summary>
    static Light Set(Light light, string color, float intensity, float shadow)
    {
        bool kelvin = color.EndsWith("K", StringComparison.Ordinal);
        light.useColorTemperature = kelvin;
        if (kelvin) light.colorTemperature = float.Parse(color.Substring(0, color.Length - 1), CultureInfo.InvariantCulture);
        light.color = kelvin ? Color.white : Hex(color);
        light.intensity = intensity;
        light.shadows = shadow > 0f ? LightShadows.Soft : LightShadows.None;
        light.shadowStrength = shadow;
        light.cookie = null;
        return light;
    }

    /// <summary>Creates a 2D light. Its color is a linear value, so a picked color is converted.</summary>
    Light2D Set2D(string name, Vector2 position, Light2D.LightType type, string color, float intensity)
    {
        var light = new GameObject(name).AddComponent<Light2D>();
        light.transform.SetParent(root, false);
        light.transform.position = position;
        light.lightType = type;
        light.color = Hex(color).linear;
        light.intensity = intensity;
        return light;
    }

    /// <summary>Reads a color such as #FF8800.</summary>
    static Color Hex(string text) =>
        ColorUtility.TryParseHtmlString(text, out Color color) ? color : throw new ArgumentException("Not a color: " + text);
}
