using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

/// <summary>
/// Renders a Particle System prefab at several points in time, so an effect can be judged by eye without Play mode.
/// Put this file in an Editor folder. Effects that need their own scripts or the VFX Graph must be captured in Play mode.
/// </summary>
public static class EffectCapture
{
    /// <summary>Width and height of one picture in the sheet, in pixels.</summary>
    const int Cell = 256;

    /// <summary>Half of the camera's vertical field of view, in degrees.</summary>
    const float HalfFov = 15f;

    /// <summary>Backdrop that shows glow and soft edges.</summary>
    static readonly Color Dark = new Color(0.04f, 0.045f, 0.06f);

    /// <summary>Backdrop on which additive layers wash out.</summary>
    static readonly Color Bright = new Color(0.75f, 0.78f, 0.8f);

    /// <summary>View from the front, slightly from above.</summary>
    static readonly Vector3 Front = new Vector3(0f, -0.2f, 1f).normalized;

    /// <summary>View from the side; shows layers that lie in the wrong plane.</summary>
    static readonly Vector3 Side = new Vector3(-1f, -0.2f, 0f).normalized;

    /// <summary>
    /// Batch mode entry: -executeMethod EffectCapture.Run -effect Assets/Fx.prefab [-scene Assets/A.unity]
    /// [-out Logs/effect.png] [-times 0.1,0.5,1] [-radius 2]. Do not pass -nographics.
    /// </summary>
    public static void Run()
    {
        string[] args = Environment.GetCommandLineArgs();
        string Arg(string name, string fallback)
        {
            int i = Array.IndexOf(args, name);
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : fallback;
        }
        float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        string scene = Arg("-scene", null);
        if (scene != null) EditorSceneManager.OpenScene(scene);
        float[] times = Arg("-times", "0.1,0.5,1,2,4").Split(',').Select(Number).ToArray();
        Debug.Log(Capture(Arg("-effect", null), Arg("-out", "Logs/effect.png"), times, Vector3.zero, Number(Arg("-radius", "0"))));
    }

    /// <summary>
    /// Writes two sheets, one column per time. The first has the rows front on dark, front on bright and side on dark.
    /// The second, with "_layers" added to its name, has one row per layer, in the order of the returned report.
    /// </summary>
    /// <param name="prefabPath">Asset path of the effect prefab.</param>
    /// <param name="outPath">Path of the first PNG.</param>
    /// <param name="times">Seconds after the start, one per column.</param>
    /// <param name="position">Where the effect stands in the open scene.</param>
    /// <param name="radius">Radius in meters to frame around the effect, or 0 to fit everything it draws.</param>
    /// <returns>Particles and changed pixels per layer and time. A layer with particles but no pixels is marked INVISIBLE.</returns>
    public static string Capture(string prefabPath, string outPath, float[] times, Vector3 position = default, float radius = 0f)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (!prefab) throw new FileNotFoundException("No prefab at " + prefabPath);

        bool asyncShaders = ShaderUtil.allowAsyncCompilation;
        GameObject effect = Object.Instantiate(prefab, position, prefab.transform.rotation);
        // The scene's own camera brings the project's post-processing with it.
        GameObject rig = Camera.main ? Object.Instantiate(Camera.main.gameObject) : new GameObject("Capture", typeof(Camera));
        effect.hideFlags = rig.hideFlags = HideFlags.DontSave;
        // URP gives its color buffer the format of this target: an 8-bit one would cut brightness above 1 before bloom and tone mapping.
        RenderTexture target = RenderTexture.GetTemporary(Cell, Cell, 24, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear);
        try
        {
            ShaderUtil.allowAsyncCompilation = false; // otherwise the first pictures show placeholder shaders
            ParticleSystem[] systems = effect.GetComponentsInChildren<ParticleSystem>();
            ParticleSystem[] roots = systems.Where(s => !s.transform.parent || !s.transform.parent.GetComponentInParent<ParticleSystem>()).ToArray();
            Renderer[] renderers = effect.GetComponentsInChildren<Renderer>().Where(r => r.enabled).ToArray();
            foreach (ParticleSystem root in roots) root.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            for (int i = 0; i < systems.Length; i++)
            {
                if (!systems[i].useAutoRandomSeed) continue;
                systems[i].useAutoRandomSeed = false; // the same particles in every picture
                systems[i].randomSeed = (uint)i + 1;
            }

            void Seek(float time)
            {
                foreach (ParticleSystem root in roots) root.Simulate(time, true, true, true);
                // Simulate fills sub-emitter children but leaves them undrawn and without bounds; writing the particles back repairs both.
                foreach (ParticleSystem child in systems.Except(roots))
                {
                    var particles = new ParticleSystem.Particle[child.particleCount];
                    child.GetParticles(particles);
                    child.SetParticles(particles);
                }
            }

            var bounds = new Bounds(position, Vector3.one * 0.1f);
            foreach (float time in times)
            {
                Seek(time);
                foreach (Renderer r in renderers)
                    if (!r.TryGetComponent(out ParticleSystem ps) || ps.particleCount > 0) bounds.Encapsulate(r.bounds);
            }
            float frame = radius > 0f ? radius : bounds.extents.magnitude;
            var camera = rig.GetComponent<Camera>();
            Vector3 center = radius > 0f ? position + Vector3.up * (radius * 0.5f) : bounds.center;

            Color32[] Shoot(Vector3 direction, Color backdrop)
            {
                float distance = frame / Mathf.Tan(HalfFov * Mathf.Deg2Rad);
                rig.transform.SetPositionAndRotation(center - direction * distance, Quaternion.LookRotation(direction));
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = backdrop;
                camera.orthographic = false;
                camera.fieldOfView = HalfFov * 2f;
                camera.nearClipPlane = distance * 0.05f;
                camera.farClipPlane = distance * 4f;
                return Render(camera, target);
            }

            void Show(bool visible)
            {
                foreach (Renderer r in renderers) r.enabled = visible;
            }

            // Renderer bounds are far larger than what is drawn, so zoom in on the pixels that change.
            for (int pass = 0; pass < 2 && radius <= 0f; pass++)
            {
                Vector2 min = Vector2.one * Cell, max = Vector2.zero;
                Show(false);
                Color32[] empty = Shoot(Front, Dark);
                Show(true);
                foreach (float time in times)
                {
                    Seek(time);
                    Color32[] picture = Shoot(Front, Dark);
                    for (int i = 0; i < picture.Length; i++)
                    {
                        if (!Differs(picture[i], empty[i])) continue;
                        var pixel = new Vector2(i % Cell, i / Cell);
                        min = Vector2.Min(min, pixel);
                        max = Vector2.Max(max, pixel + Vector2.one);
                    }
                }
                if (min.x > max.x) break; // nothing visible at any time
                Vector2 middle = (min + max) / Cell - Vector2.one;
                center += (rig.transform.right * middle.x + rig.transform.up * middle.y) * frame;
                frame *= Mathf.Max(max.x - min.x, max.y - min.y) / Cell * 1.1f;
            }

            var sheet = new Texture2D(Cell * times.Length, Cell * 3, TextureFormat.RGBA32, false);
            var layers = new Texture2D(Cell * times.Length, Cell * renderers.Length, TextureFormat.RGBA32, false);
            var report = new StringBuilder($"{prefabPath}: framed radius {frame:F2} m\n");
            for (int column = 0; column < times.Length; column++)
            {
                Seek(times[column]);
                Paste(sheet, Shoot(Front, Dark), column, 0);
                Paste(sheet, Shoot(Front, Bright), column, 1);
                Paste(sheet, Shoot(Side, Dark), column, 2);

                Show(false);
                Color32[] empty = Shoot(Front, Dark);
                for (int row = 0; row < renderers.Length; row++)
                {
                    renderers[row].enabled = true;
                    Color32[] alone = Shoot(Front, Dark);
                    renderers[row].enabled = false;
                    Paste(layers, alone, column, row);

                    int pixels = 0;
                    for (int i = 0; i < alone.Length; i++)
                        if (Differs(alone[i], empty[i])) pixels++;
                    int count = renderers[row].TryGetComponent(out ParticleSystem ps) ? ps.particleCount : 1;
                    report.AppendLine($"t={times[column]:F2} {renderers[row].name}: {count} particles, {pixels} pixels{(count > 0 && pixels == 0 ? " INVISIBLE" : "")}");
                }
                Show(true);
            }
            Save(sheet, outPath);
            Save(layers, Path.ChangeExtension(outPath, null) + "_layers.png");
            return report.ToString();
        }
        finally
        {
            ShaderUtil.allowAsyncCompilation = asyncShaders;
            RenderTexture.ReleaseTemporary(target);
            Object.DestroyImmediate(effect);
            Object.DestroyImmediate(rig);
        }
    }

    /// <summary>Renders one picture with the active render pipeline and reads it back.</summary>
    static Color32[] Render(Camera camera, RenderTexture target)
    {
        var request = new RenderPipeline.StandardRequest { destination = target };
        if (RenderPipeline.SupportsRenderRequest(camera, request)) RenderPipeline.SubmitRenderRequest(camera, request);
        else
        {
            camera.targetTexture = target;
            camera.Render();
            camera.targetTexture = null;
        }

        RenderTexture previous = RenderTexture.active;
        RenderTexture shown = RenderTexture.GetTemporary(Cell, Cell, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        Graphics.Blit(target, shown);
        RenderTexture.active = shown;
        var picture = new Texture2D(Cell, Cell, TextureFormat.RGBA32, false);
        picture.ReadPixels(new Rect(0, 0, Cell, Cell), 0, 0);
        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(shown);
        Color32[] pixels = picture.GetPixels32();
        Object.DestroyImmediate(picture);
        for (int i = 0; i < pixels.Length; i++) pixels[i].a = 255; // additive layers leave alpha behind
        return pixels;
    }

    /// <summary>Whether an eye could tell two pixels apart.</summary>
    static bool Differs(Color32 a, Color32 b) => Math.Abs(a.r - b.r) + Math.Abs(a.g - b.g) + Math.Abs(a.b - b.b) > 6;

    /// <summary>Copies one picture into a sheet; row 0 is at the top.</summary>
    static void Paste(Texture2D sheet, Color32[] pixels, int column, int row) =>
        sheet.SetPixels32(column * Cell, sheet.height - (row + 1) * Cell, Cell, Cell, pixels);

    /// <summary>Writes a sheet as PNG and frees it.</summary>
    static void Save(Texture2D sheet, string path)
    {
        string folder = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);
        File.WriteAllBytes(path, sheet.EncodeToPNG());
        Object.DestroyImmediate(sheet);
    }
}
