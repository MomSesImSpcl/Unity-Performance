using System;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Original representative effects derived from the particle recipe guidance.<br/>Setup allocates; no generated assets come from tutorial projects.</summary>
public static class ValidationEffects
{
    /// <summary>Stable recipe identifiers in contact-sheet order.</summary>
    public static readonly string[] Names = { "campfire", "smoke-exhaust", "explosion", "rain", "waterfall", "liquids", "snow-weather", "ambient", "ground-contact", "muzzle-impact", "sword-slash", "magic-projectile", "healing", "portal", "lightning", "beams", "shields", "disintegration", "cosmic", "confetti", "fireworks", "rewards", "card-reveal", "ui-collection", "pixel-2d" };

    /// <summary>Constructs one layered effect with project-owned masks and geometry.</summary>
    public static GameObject Build(string name)
    {
        var root = new GameObject(name);
        switch (name)
        {
            case "campfire":
                Layer(root, "flame", Color.yellow, 0.6f, 35, 0.65f, true, 1f);
                Layer(root, "smoke", Color.gray, 0.8f, 6, 2.2f, true, 0.5f).transform.localPosition = Vector3.up * 0.4f;
                Layer(root, "spark", new Color(1f, 0.5f, 0.05f), 0.035f, 4, 1.2f, true, 1.3f);
                Ring(root, "fuel", 0.25f, new Color(0.7f, 0.15f, 0.03f));
                break;
            case "smoke-exhaust":
                Layer(root, "flame", Color.cyan, 0.35f, 25, 0.2f, true, 3f).transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                Layer(root, "smoke", Color.gray, 0.45f, 12, 1.2f, true, 1.5f).transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                break;
            case "explosion":
                Layer(root, "star", Color.white, 1.2f, 1, 0.08f, false, 0f);
                Layer(root, "flame", new Color(1f, 0.35f, 0.03f), 0.6f, 8, 0.55f, false, 2f);
                Layer(root, "smoke", new Color(0.25f, 0.22f, 0.2f), 0.7f, 6, 2.2f, false, 0.8f, 0.12f);
                Layer(root, "spark", new Color(1f, 0.7f, 0.2f), 0.04f, 16, 0.65f, false, 5f);
                Debris(root, 6, new Color(0.4f, 0.3f, 0.2f));
                Ring(root, "shockwave", 0.8f, new Color(1f, 0.55f, 0.2f));
                break;
            case "rain":
                ParticleSystem rain = Layer(root, "streak", new Color(0.6f, 0.8f, 1f, 0.65f), 0.04f, 180, 0.7f, true, 0f);
                rain.transform.localPosition = Vector3.up * 2.5f;
                var rainShape = rain.shape; rainShape.shapeType = ParticleSystemShapeType.Box; rainShape.scale = new Vector3(4f, 0.1f, 2f);
                var rainVelocity = rain.velocityOverLifetime; rainVelocity.enabled = true; rainVelocity.space = ParticleSystemSimulationSpace.World; rainVelocity.y = -7f;
                ParticleSystem splash = Layer(root, "streak", Color.white, 0.025f, 12, 0.25f, true, 0.6f);
                var splashShape = splash.shape; splashShape.shapeType = ParticleSystemShapeType.Box; splashShape.scale = new Vector3(4f, 0.05f, 2f);
                break;
            case "waterfall":
                Sheet(root, "water-sheet", new Vector3(0f, 1f, 0.1f), new Vector3(1.6f, 3.4f, 1f), new Color(0.2f, 0.65f, 0.8f, 0.75f), "flow");
                Layer(root, "smoke", new Color(0.7f, 0.9f, 1f, 0.45f), 0.7f, 7, 1.1f, true, 0.5f).transform.localPosition = Vector3.down * 0.7f;
                Layer(root, "streak", Color.white, 0.04f, 24, 0.55f, true, 1.5f).transform.localPosition = Vector3.down * 0.6f;
                Ring(root, "foam", 0.8f, new Color(0.8f, 0.95f, 1f));
                break;
            case "liquids":
                Layer(root, "streak", new Color(0.25f, 0.65f, 1f), 0.05f, 22, 0.7f, false, 2.8f);
                Ring(root, "ripple", 0.8f, Color.cyan);
                break;
            case "snow-weather":
                ParticleSystem snow = Layer(root, "star", Color.white, 0.06f, 60, 3f, true, 0f);
                snow.transform.localPosition = Vector3.up * 2f;
                var snowShape = snow.shape; snowShape.shapeType = ParticleSystemShapeType.Box; snowShape.scale = new Vector3(4f, 0.6f, 2f);
                var snowVelocity = snow.velocityOverLifetime; snowVelocity.enabled = true; snowVelocity.space = ParticleSystemSimulationSpace.World; snowVelocity.y = -0.8f; snowVelocity.x = 0.3f;
                break;
            case "ambient":
                ParticleSystem dust = Layer(root, "disc", new Color(1f, 0.9f, 0.5f, 0.7f), 0.035f, 12, 4f, true, 0.06f);
                var dustShape = dust.shape; dustShape.shapeType = ParticleSystemShapeType.Box; dustShape.scale = new Vector3(4f, 3f, 2f);
                break;
            case "ground-contact":
                Layer(root, "smoke", new Color(0.65f, 0.5f, 0.3f), 0.4f, 10, 0.6f, false, 1.7f);
                Debris(root, 4, new Color(0.4f, 0.3f, 0.15f));
                break;
            case "muzzle-impact":
                Layer(root, "star", new Color(1f, 0.8f, 0.35f), 0.8f, 1, 0.08f, false, 0f);
                Layer(root, "spark", Color.yellow, 0.035f, 10, 0.35f, false, 4f);
                Layer(root, "smoke", Color.gray, 0.25f, 3, 0.7f, false, 0.4f, 0.05f);
                break;
            case "sword-slash":
                Arc(root, "slash", Color.cyan);
                Layer(root, "star", Color.white, 0.6f, 1, 0.1f, false, 0f);
                Layer(root, "spark", Color.cyan, 0.025f, 8, 0.3f, false, 2f);
                break;
            case "magic-projectile":
                Sphere(root, "core", 0.25f, new Color(1f, 0.65f, 0.1f));
                Layer(root, "flame", new Color(1f, 0.4f, 0.05f), 0.3f, 28, 0.3f, true, 1f).transform.rotation = Quaternion.Euler(0f, -90f, 0f);
                Line(root, "tail", new Color(1f, 0.25f, 0.03f), 0.15f);
                break;
            case "healing":
                Ring(root, "aura-ring", 0.7f, new Color(0.2f, 1f, 0.5f));
                Layer(root, "star", new Color(0.2f, 1f, 0.5f), 0.08f, 12, 1.1f, true, 0.8f);
                break;
            case "portal":
                Ring(root, "portal-rim", 1.1f, new Color(0.3f, 0.55f, 1f));
                Sheet(root, "portal-surface", Vector3.forward * 0.1f, Vector3.one * 1.8f, new Color(0.15f, 0.1f, 0.55f, 0.7f), "vortex");
                ParticleSystem orbit = Layer(root, "spark", Color.cyan, 0.04f, 45, 1.2f, true, 0f);
                var orbitShape = orbit.shape; orbitShape.shapeType = ParticleSystemShapeType.Circle; orbitShape.radius = 1f; orbitShape.radiusThickness = 0f;
                var orbital = orbit.velocityOverLifetime; orbital.enabled = true; orbital.orbitalZ = 1f; orbital.radial = -0.65f;
                break;
            case "lightning":
                Line(root, "bolt-halo", new Color(0.2f, 0.45f, 1f), 0.1f);
                Line(root, "bolt-core", Color.white, 0.025f);
                Layer(root, "star", Color.cyan, 0.12f, 14, 0.2f, true, 0.2f);
                break;
            case "beams":
                Line(root, "beam-halo", new Color(0.9f, 0.1f, 0.2f, 0.6f), 0.18f);
                Line(root, "beam-core", new Color(1f, 0.85f, 0.65f), 0.04f);
                Layer(root, "spark", Color.yellow, 0.04f, 15, 0.25f, true, 2f).transform.localPosition = Vector3.right * 1.5f;
                break;
            case "shields":
                Sphere(root, "shield", 1f, new Color(0.1f, 0.45f, 0.85f, 0.22f));
                Ring(root, "hit-ripple", 0.4f, Color.cyan).transform.localPosition = Vector3.back;
                Layer(root, "spark", Color.cyan, 0.04f, 8, 0.3f, false, 1.8f);
                break;
            case "disintegration":
                Sphere(root, "dissolving-body", 0.7f, new Color(0.15f, 0.4f, 0.7f));
                ParticleSystem fragments = Layer(root, "star", Color.cyan, 0.045f, 35, 1f, true, 1f);
                var fragmentsShape = fragments.shape; fragmentsShape.shapeType = ParticleSystemShapeType.Sphere; fragmentsShape.radius = 0.7f; fragmentsShape.radiusThickness = 0f;
                break;
            case "cosmic":
                Ring(root, "accretion-disc", 1.2f, new Color(0.9f, 0.35f, 0.2f));
                Sphere(root, "dark-center", 0.4f, new Color(0.005f, 0.005f, 0.01f));
                ParticleSystem stars = Layer(root, "star", new Color(0.6f, 0.7f, 1f), 0.025f, 90, 8f, true, 0f);
                var starsShape = stars.shape; starsShape.shapeType = ParticleSystemShapeType.Box; starsShape.scale = new Vector3(4.5f, 3.5f, 3f);
                break;
            case "confetti":
                ParticleSystem confetti = Layer(root, "disc", Color.white, 0.09f, 60, 2.2f, false, 3f);
                var colors = confetti.main; colors.startColor = new ParticleSystem.MinMaxGradient(Color.magenta, Color.yellow); colors.gravityModifier = 0.7f;
                var confettiRenderer = confetti.GetComponent<ParticleSystemRenderer>(); confettiRenderer.renderMode = ParticleSystemRenderMode.Mesh; confettiRenderer.mesh = Paper(); confettiRenderer.sharedMaterial = MaterialFor("solid", Color.white);
                var tumble = confetti.rotationOverLifetime; tumble.enabled = true; tumble.separateAxes = true; tumble.x = 3f; tumble.y = 4f; tumble.z = -3f;
                break;
            case "fireworks":
                ParticleSystem shell = Layer(root, "spark", Color.yellow, 0.07f, 1, 0.5f, false, 2f);
                ParticleSystem burst = Layer(root, "spark", Color.cyan, 0.035f, 42, 0.9f, false, 3f);
                burst.name = "death-starburst"; burst.transform.SetParent(shell.transform, false);
                var sub = shell.subEmitters; sub.enabled = true; sub.AddSubEmitter(burst, ParticleSystemSubEmitterType.Death, ParticleSystemSubEmitterProperties.InheritNothing);
                var trails = burst.trails; trails.enabled = true; trails.lifetime = 0.3f;
                burst.GetComponent<ParticleSystemRenderer>().trailMaterial = MaterialFor("disc", Color.cyan);
                break;
            case "rewards":
                Ring(root, "reward-ring", 0.8f, Color.yellow);
                Sheet(root, "loot-beam", Vector3.up * 0.7f, new Vector3(0.5f, 2.8f, 1f), new Color(1f, 0.7f, 0.15f, 0.5f), "flow");
                Layer(root, "star", Color.yellow, 0.1f, 12, 0.8f, false, 1.6f, 0.25f);
                break;
            case "card-reveal":
                Sheet(root, "card", Vector3.zero, new Vector3(1.2f, 1.7f, 1f), new Color(0.12f, 0.15f, 0.35f), "card");
                Ring(root, "border", 1f, new Color(0.7f, 0.2f, 1f)).transform.localScale = new Vector3(0.65f, 0.95f, 1f);
                Layer(root, "star", new Color(1f, 0.7f, 0.2f), 0.1f, 12, 0.7f, false, 1.4f, 0.25f);
                break;
            case "ui-collection":
                for (int i = 0; i < 10; i++) Sphere(root, "coin-" + i, 0.09f, new Color(1f, 0.7f, 0.12f));
                Ring(root, "counter", 0.2f, Color.yellow).transform.localPosition = new Vector3(1.6f, 1f, 0f);
                break;
            case "pixel-2d":
                ParticleSystem pixels = Layer(root, "pixel", new Color(0.8f, 0.65f, 0.4f), 0.5f, 4, 0.4f, false, 0.7f);
                var pixelSheet = pixels.textureSheetAnimation; pixelSheet.enabled = true; pixelSheet.numTilesX = 4; pixelSheet.numTilesY = 1; pixelSheet.frameOverTime = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0f, 1f, 1f));
                break;
        }
        root.AddComponent<ValidationActor>().Initialize();
        return root;
    }

    /// <summary>Builds a configured CPU emitter; allocations occur only during fixture setup.</summary>
    private static ParticleSystem Layer(GameObject root, string mask, Color tint, float size, int count, float life, bool loop, float speed, float delay = 0f)
    {
        var ps = new GameObject(mask).AddComponent<ParticleSystem>();
        ps.transform.SetParent(root.transform, false);
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.playOnAwake = false; main.loop = loop; main.duration = 0.8f; main.startDelay = delay;
        main.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.85f, life); main.startSize = new ParticleSystem.MinMaxCurve(size * 0.7f, size);
        main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.7f, speed); main.startColor = tint; main.maxParticles = 2048;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        ps.useAutoRandomSeed = false; ps.randomSeed = (uint)(41 + root.transform.childCount);
        var shape = ps.shape; shape.enabled = true; shape.shapeType = loop ? ParticleSystemShapeType.Cone : ParticleSystemShapeType.Hemisphere; shape.radius = loop ? 0.25f : 0.05f; shape.angle = 12f;
        ps.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
        var emission = ps.emission; emission.rateOverTime = loop ? count : 0f;
        if (!loop) emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });
        var color = ps.colorOverLifetime; color.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(mask == "flame" ? new Color(1f, 0.15f, 0.02f) : Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.08f), new GradientAlphaKey(0.75f, 0.6f), new GradientAlphaKey(0f, 1f) });
        color.color = gradient;
        var sizeModule = ps.sizeOverLifetime; sizeModule.enabled = true;
        sizeModule.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, mask == "smoke" ? 0.3f : 1f, 1f, mask == "smoke" ? 1f : 0.05f));
        if (mask == "smoke") { var noise = ps.noise; noise.enabled = true; noise.strength = 0.15f; noise.frequency = 0.5f; noise.octaveCount = 1; }
        if (mask == "spark" || mask == "streak") { var gravity = ps.main; gravity.gravityModifier = loop ? 0.1f : 0.6f; }
        ParticleSystemRenderer renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = MaterialFor(mask, Color.white);
        if (mask == "spark" || mask == "streak") { renderer.renderMode = ParticleSystemRenderMode.Stretch; renderer.lengthScale = 1f; renderer.velocityScale = 0.1f; }
        return ps;
    }

    /// <summary>Creates sparse gravity-driven mesh debris.</summary>
    private static void Debris(GameObject root, int count, Color tint)
    {
        ParticleSystem ps = Layer(root, "disc", tint, 0.12f, count, 1.3f, false, 2.8f);
        var main = ps.main; main.gravityModifier = 1f;
        var spin = ps.rotationOverLifetime; spin.enabled = true; spin.separateAxes = true; spin.x = 3f; spin.y = -2f;
        var renderer = ps.GetComponent<ParticleSystemRenderer>(); renderer.renderMode = ParticleSystemRenderMode.Mesh; renderer.mesh = Paper();
    }

    /// <summary>Creates one persistent sheet with explicit local transform and material.</summary>
    private static GameObject Sheet(GameObject root, string name, Vector3 position, Vector3 scale, Color tint, string mask)
    {
        var go = new GameObject(name); go.transform.SetParent(root.transform, false); go.transform.localPosition = position; go.transform.localScale = scale;
        go.AddComponent<MeshFilter>().sharedMesh = Paper(); go.AddComponent<MeshRenderer>().sharedMaterial = MaterialFor(mask, tint); return go;
    }

    /// <summary>Creates a low-vertex ring in the XY plane.</summary>
    private static GameObject Ring(GameObject root, string name, float radius, Color tint)
    {
        GameObject go = Sheet(root, name, Vector3.zero, Vector3.one, tint, "disc");
        go.GetComponent<MeshFilter>().sharedMesh = Ribbon(radius, 0.09f, Mathf.PI * 2f); return go;
    }

    /// <summary>Creates a tapered crescent for a designed slash silhouette.</summary>
    private static void Arc(GameObject root, string name, Color tint)
    {
        GameObject go = Sheet(root, name, Vector3.zero, Vector3.one, tint, "flow");
        go.GetComponent<MeshFilter>().sharedMesh = Ribbon(1f, 0.25f, Mathf.PI * 1.4f);
    }

    /// <summary>Creates a shared-silhouette sphere and removes the unused collider.</summary>
    private static GameObject Sphere(GameObject root, string name, float radius, Color tint)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere); go.name = name; go.transform.SetParent(root.transform, false); go.transform.localScale = Vector3.one * radius * 2f;
        UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>()); go.GetComponent<Renderer>().sharedMaterial = MaterialFor("solid", tint); return go;
    }

    /// <summary>Creates a bounded polyline renderer with cached geometry storage.</summary>
    private static void Line(GameObject root, string name, Color tint, float width)
    {
        var go = new GameObject(name); go.transform.SetParent(root.transform, false); var line = go.AddComponent<LineRenderer>();
        line.useWorldSpace = false; line.positionCount = 24; line.widthMultiplier = width; line.numCornerVertices = 2; line.sharedMaterial = MaterialFor("disc", tint);
        for (int i = 0; i < 24; i++) { float t = i / 23f; float y = name.StartsWith("bolt") ? Mathf.Sin(i * 2.7f) * 0.17f : name == "tail" ? Mathf.Sin(i * 0.35f) * 0.15f : 0f; line.SetPosition(i, new Vector3(Mathf.Lerp(-1.5f, 1.5f, t), y, 0f)); }
    }

    /// <summary>Creates original two-sided low-vertex paper geometry.</summary>
    private static Mesh Paper()
    {
        var mesh = new Mesh { name = "OriginalQuad" };
        mesh.vertices = new[] { new Vector3(-0.5f, -0.5f), new Vector3(0.5f, -0.5f), new Vector3(0.5f, 0.5f), new Vector3(-0.5f, 0.5f) };
        mesh.uv = new[] { Vector2.zero, Vector2.right, Vector2.one, Vector2.up };
        mesh.colors = new[] { Color.white, Color.white, Color.white, Color.white };
        mesh.triangles = new[] { 0, 2, 1, 0, 3, 2, 0, 1, 2, 0, 2, 3 }; mesh.RecalculateNormals(); mesh.RecalculateBounds(); return mesh;
    }

    /// <summary>Creates a ring or crescent with duplicated UV seam vertices.</summary>
    private static Mesh Ribbon(float radius, float width, float arc)
    {
        const int Segments = 48; var vertices = new Vector3[(Segments + 1) * 2]; var uv = new Vector2[vertices.Length]; var colors = new Color[vertices.Length]; var triangles = new int[Segments * 12];
        for (int i = 0; i <= Segments; i++) { float t = i / (float)Segments; float angle = t * arc; float w = arc < 6f ? width * Mathf.Sin(Mathf.PI * t) : width; for (int j = 0; j < 2; j++) { int k = i * 2 + j; float r = radius + (j == 0 ? -w : w); vertices[k] = new Vector3(Mathf.Cos(angle) * r, Mathf.Sin(angle) * r, 0f); uv[k] = new Vector2(t, j); colors[k] = Color.white; } }
        for (int i = 0; i < Segments; i++) { int k = i * 2; int q = i * 12; int[] face = { k, k + 2, k + 1, k + 1, k + 2, k + 3, k, k + 1, k + 2, k + 1, k + 3, k + 2 }; Array.Copy(face, 0, triangles, q, 12); }
        var mesh = new Mesh { name = "OriginalRibbon", vertices = vertices, uv = uv, colors = colors, triangles = triangles }; mesh.RecalculateNormals(); mesh.RecalculateBounds(); return mesh;
    }

    /// <summary>Creates a pipeline-specific unlit material consuming an original mask.</summary>
    public static Material MaterialFor(string mask, Color tint)
    {
        string shaderName = GraphicsSettings.currentRenderPipeline == null ? "Particles/Standard Unlit" : GraphicsSettings.currentRenderPipeline.GetType().Name.Contains("HD") ? "HDRP/Unlit" : "Universal Render Pipeline/Particles/Unlit";
        Shader shader = Shader.Find("Validation/Particle"); if (shader == null) shader = Shader.Find(shaderName); if (shader == null) throw new InvalidOperationException(shaderName);
        var material = new Material(shader); material.name = "Original-" + mask;
        Texture2D texture = Mask(mask);
        if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", texture);
        if (material.HasProperty("_MainTex")) material.SetTexture("_MainTex", texture);
        if (material.HasProperty("_UnlitColorMap")) material.SetTexture("_UnlitColorMap", texture);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", tint);
        if (material.HasProperty("_Color")) material.SetColor("_Color", tint);
        if (material.HasProperty("_UnlitColor")) material.SetColor("_UnlitColor", tint);
        if (material.HasProperty("_NoiseTex")) material.SetTexture("_NoiseTex", Mask("smoke"));
        if (material.HasProperty("_Rim")) material.SetFloat("_Rim", mask == "solid" && tint.a < 0.5f ? 1f : 0f);
        if (material.HasProperty("_Scroll")) material.SetFloat("_Scroll", mask == "flow" ? 0.2f : 0f);
        if (material.HasProperty("_Surface")) material.SetFloat("_Surface", 1f);
        if (material.HasProperty("_SurfaceType")) material.SetFloat("_SurfaceType", 1f);
        if (material.HasProperty("_Mode")) material.SetFloat("_Mode", 2f);
        material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha); material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha); material.SetInt("_ZWrite", 0);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); material.EnableKeyword("_ALPHABLEND_ON"); material.renderQueue = 3000;
        return material;
    }

    /// <summary>Generates original masks at setup; output is not tutorial art.</summary>
    private static Texture2D Mask(string kind)
    {
        int width = kind == "pixel" ? 64 : 128; int height = kind == "pixel" ? 16 : 128;
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false); texture.name = "Original-" + kind; var pixels = new Color[width * height];
        for (int y = 0; y < height; y++) for (int x = 0; x < width; x++)
        {
            float u = (x + 0.5f) / width; float v = (y + 0.5f) / height; float px = u * 2f - 1f; float py = v * 2f - 1f;
            float r = Mathf.Sqrt(px * px + py * py); float a = Mathf.Clamp01(1f - r);
            if (kind == "flame") { float taper = Mathf.Lerp(0.8f, 0.05f, v); float warp = (Mathf.PerlinNoise(v * 5f, 3f) - 0.5f) * 0.4f; a = Mathf.Clamp01(1f - Mathf.Abs(px + warp) / taper) * Mathf.Sin(Mathf.PI * v); }
            if (kind == "smoke") a = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((1f - r) * 2f)) * Mathf.Lerp(0.2f, 1f, Mathf.PerlinNoise(u * 5f + 2f, v * 5f));
            if (kind == "star") a = Mathf.Clamp01(1f - Mathf.Min(Mathf.Abs(px), Mathf.Abs(py)) * 14f) * Mathf.Clamp01(1f - r);
            if (kind == "spark" || kind == "streak") a = Mathf.Clamp01(1f - Mathf.Abs(px) * 5f) * Mathf.Sin(Mathf.PI * v);
            if (kind == "flow") a = Mathf.Clamp01(1f - Mathf.Abs(px)) * Mathf.Lerp(0.25f, 1f, Mathf.PerlinNoise(u * 9f, v * 4f));
            if (kind == "vortex") a = Mathf.Clamp01(1f - r) * (0.4f + 0.6f * Mathf.Sin(Mathf.Atan2(py, px) * 5f + r * 25f) * Mathf.Sin(Mathf.Atan2(py, px) * 5f + r * 25f));
            if (kind == "card") a = Mathf.Abs(px) < 0.95f && Mathf.Abs(py) < 0.95f ? 1f : 0f;
            if (kind == "solid") a = 1f;
            if (kind == "pixel") { float frame = x / 16; float lx = (x % 16 + 0.5f) / 8f - 1f; float rr = Mathf.Abs(lx) + Mathf.Abs(py); a = rr < 0.5f + frame * 0.2f && !(frame > 2f && y % 3 == 0) ? 1f : 0f; }
            pixels[y * width + x] = new Color(1f, 1f, 1f, a);
        }
        texture.SetPixels(pixels); texture.Apply(); texture.wrapMode = TextureWrapMode.Clamp; texture.filterMode = kind == "pixel" ? FilterMode.Point : FilterMode.Bilinear; return texture;
    }
}
