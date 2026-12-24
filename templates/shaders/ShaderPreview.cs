// Renders a material or shader on a test shape at several times and angles, on dark, mid and bright background, into one
// contact sheet PNG plus a text file with the shader compile messages, so a shader can be judged without building a scene.
// Nothing to replace. Needs URP; put it in an Editor folder. Menu: Assets > Render Shader Preview. Command line:
//   Unity -batchmode -projectPath <project> -executeMethod ShaderPreview.RenderFromCommandLine -material Assets/Water.mat
//   optional: -shape Sphere -out C:/sheet.png -times 0,0.5,1 -yaws 0,35 -property _Dissolve   (never with -nographics)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>Renders a contact sheet of a material or shader and reports its compile messages.</summary>
public static class ShaderPreview
{
    /// <summary>Path of the menu item.</summary>
    private const string MenuPath = "Assets/Render Shader Preview";
    /// <summary>Folder of the sheets without an own output path, relative to the project.</summary>
    private const string DefaultFolder = "Logs/ShaderPreview";
    /// <summary>Width and height of one cell in pixels.</summary>
    private const int CellSize = 256;

    /// <summary>
    /// Backgrounds of the rows from top to bottom. <br/>
    /// <i>Halos, dark fringes and wrong alpha show on one of them, rarely on all.</i>
    /// </summary>
    private static readonly Color[] Backgrounds =
    {
        new Color(0.05f, 0.05f, 0.07f), new Color(0.45f, 0.45f, 0.45f), new Color(0.92f, 0.92f, 0.90f)
    };

    /// <summary>The object that the material is rendered on.</summary>
    public enum Shape
    {
        /// <summary>Chosen from the shader: uGUI, sprite, quad for shaders with a plane preview, otherwise a sphere.</summary>
        Auto,

        /// <summary>A square of 1 x 1 unit.</summary>
        Quad,

        /// <summary>A sphere with a diameter of 1 unit.</summary>
        Sphere,

        /// <summary>A cube of 1 unit, tilted so that its top is visible.</summary>
        Cube,

        /// <summary>A quad in the proportions of a playing card, 63 : 88, with a height of 1 unit.</summary>
        Card,

        /// <summary>A RawImage of 200 x 200 UI units on a world space Canvas.</summary>
        UguiImage,

        /// <summary>A SpriteRenderer with the texture of the material, or with a test sprite if there is none.</summary>
        Sprite
    }

    /// <summary>What to render and where to write it. Every value has a usable default.</summary>
    public sealed class Settings
    {
        /// <summary>The object that the material is rendered on.</summary>
        public Shape Shape { get; set; }

        /// <summary>Path of the PNG, absolute or relative to the project; empty for <c>Logs/ShaderPreview/(name).png</c>.</summary>
        public string OutputPath { get; set; }

        /// <summary>Values of <c>_Time.y</c> in seconds, one group of columns each.</summary>
        public float[] Times { get; set; } = { 0f, 0.7f, 1.4f };

        /// <summary>Turns of the object around its vertical axis in degrees, one column per time each.</summary>
        public float[] Yaws { get; set; } = { 0f, 35f };

        /// <summary>Name of a float property that gets the values of <see cref="Times"/> too, for example a progress.</summary>
        public string TimeProperty { get; set; }
    }

    /// <summary>
    /// Renders the contact sheet and writes a text file with the same name next to it. <br/>
    /// Leaves no object, asset or scene change behind; the given material is copied, not changed.
    /// </summary>
    /// <param name="materialOrShader">A material, or a shader that is rendered with its default values.</param>
    /// <param name="settings">What to render; <see langword="null"/> for the defaults.</param>
    /// <returns>True if the shader compiled without errors and the sheet was written, false otherwise.</returns>
    public static bool Render(Object materialOrShader, Settings settings = null)
    {
        settings ??= new Settings();
        var source = materialOrShader as Material;
        Shader shader = source != null ? source.shader : materialOrShader as Shader;
        string problem = FindProblem(shader, settings);
        if (problem != null)
        {
            Debug.LogError("ShaderPreview: " + problem);
            return false;
        }

        string imagePath = Path.GetFullPath(string.IsNullOrEmpty(settings.OutputPath)
            ? $"{DefaultFolder}/{Path.GetFileName(materialOrShader.name)}.png"
            : settings.OutputPath);
        Directory.CreateDirectory(Path.GetDirectoryName(imagePath));
        // Otherwise the sheet of an earlier run would look like the result of a shader that no longer compiles.
        File.Delete(imagePath);

        bool wasAsync = ShaderUtil.allowAsyncCompilation;
        Material material = source != null ? new Material(source) : new Material(shader);
        material.hideFlags = HideFlags.HideAndDontSave;
        try
        {
            // Asynchronous compilation would put cyan placeholders into the sheet.
            ShaderUtil.allowAsyncCompilation = false;
            Shape shape = settings.Shape == Shape.Auto ? GuessShape(material) : settings.Shape;
            if (Compile(material))
            {
                using var stage = new Stage();
                stage.Build(material, shape);
                File.WriteAllBytes(imagePath, stage.RenderSheet(settings));
            }

            return WriteReport(shader, shape, imagePath, settings);
        }
        finally
        {
            ShaderUtil.allowAsyncCompilation = wasAsync;
            Object.DestroyImmediate(material);
        }
    }

    /// <summary>Entry point for <c>-executeMethod</c>. In batch mode it ends the Editor with exit code 0 or 1.</summary>
    public static void RenderFromCommandLine()
    {
        var settings = new Settings
        {
            Shape = Enum.Parse<Shape>(FindArgument("-shape") ?? nameof(Shape.Auto), true),
            OutputPath = FindArgument("-out"),
            TimeProperty = FindArgument("-property")
        };
        settings.Times = ParseNumbers(FindArgument("-times")) ?? settings.Times;
        settings.Yaws = ParseNumbers(FindArgument("-yaws")) ?? settings.Yaws;

        string target = FindArgument("-material") ?? string.Empty;
        var asset = AssetDatabase.LoadAssetAtPath<Object>(target);
        bool succeeded = Render(asset != null ? asset : Shader.Find(target), settings);
        if (Application.isBatchMode)
        {
            EditorApplication.Exit(succeeded ? 0 : 1);
        }
    }

    /// <summary>Renders the selected material or shader with the default settings and shows the sheet in the file browser.</summary>
    [MenuItem(MenuPath)]
    private static void RenderSelection()
    {
        if (Render(Selection.activeObject))
        {
            EditorUtility.RevealInFinder($"{DefaultFolder}/{Path.GetFileName(Selection.activeObject.name)}.png");
        }
    }

    /// <summary>Enables the menu item for materials and shaders.</summary>
    /// <returns>True if a material or a shader is selected, false otherwise.</returns>
    [MenuItem(MenuPath, true)]
    private static bool CanRenderSelection() => Selection.activeObject is Material || Selection.activeObject is Shader;

    /// <summary>Checks everything that would make the sheet empty or misleading.</summary>
    /// <param name="shader">The shader to render.</param>
    /// <param name="settings">The settings to check.</param>
    /// <returns>The first problem as a sentence, or <see langword="null"/> if there is none.</returns>
    private static string FindProblem(Shader shader, Settings settings)
    {
        int columns = settings.Times.Length * settings.Yaws.Length;
        if (shader == null)
        {
            return "no material or shader. Give a project path such as Assets/Water.mat, or the name of a shader.";
        }

        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
        {
            return "no graphics device. Start Unity without -nographics.";
        }

        if (!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset))
        {
            return "the active render pipeline is not URP.";
        }

        if (columns == 0 || columns * CellSize > SystemInfo.maxTextureSize)
        {
            return $"times x yaws gives {columns} columns; allowed are 1 to {SystemInfo.maxTextureSize / CellSize}.";
        }

        if (!string.IsNullOrEmpty(settings.TimeProperty) && shader.FindPropertyIndex(settings.TimeProperty) < 0)
        {
            return $"shader '{shader.name}' has no property '{settings.TimeProperty}'.";
        }

        bool isPng = string.IsNullOrEmpty(settings.OutputPath) || settings.OutputPath.EndsWith(".png", StringComparison.OrdinalIgnoreCase);
        return isPng ? null : $"the output path '{settings.OutputPath}' does not end with .png.";
    }

    /// <summary>Chooses the shape that fits the contract of the shader.</summary>
    /// <param name="material">The material to render.</param>
    /// <returns>Any shape except <see cref="Shape.Auto"/>.</returns>
    private static Shape GuessShape(Material material)
    {
        if (material.HasProperty("_StencilComp"))
        {
            return Shape.UguiImage;
        }

        if (material.GetTag("CanUseSpriteAtlas", false) == "True")
        {
            return Shape.Sprite;
        }

        return material.GetTag("PreviewType", false) == "Plane" ? Shape.Quad : Shape.Sphere;
    }

    /// <summary>Compiles every pass with the keywords of the material, so that errors are known before rendering.</summary>
    /// <param name="material">The material whose passes are compiled.</param>
    /// <returns>True if the shader has no errors and can run here, false otherwise.</returns>
    private static bool Compile(Material material)
    {
        for (int pass = 0; pass < material.passCount; pass++)
        {
            ShaderUtil.CompilePass(material, pass, true);
        }

        return !ShaderUtil.ShaderHasError(material.shader) && material.shader.isSupported;
    }

    /// <summary>Writes the text file and logs every shader error.</summary>
    /// <param name="shader">The rendered shader.</param>
    /// <param name="shape">The shape that was used.</param>
    /// <param name="imagePath">Full path of the PNG; the text file gets the same name.</param>
    /// <param name="settings">The settings that were used.</param>
    /// <returns>True if the shader has no errors and the PNG exists, false otherwise.</returns>
    private static bool WriteReport(Shader shader, Shape shape, string imagePath, Settings settings)
    {
        // Rendering compiles further variants, for example with shadow keywords, so the messages are read after it.
        ShaderMessage[] messages = ShaderUtil.GetShaderMessages(shader);
        bool succeeded = File.Exists(imagePath) && !ShaderUtil.ShaderHasError(shader);
        IEnumerable<string> columns = settings.Times.SelectMany(time => settings.Yaws.Select(yaw =>
            FormattableString.Invariant($"time {time} yaw {yaw}")));

        var report = new StringBuilder();
        report.AppendLine($"shader: {shader.name}").AppendLine($"shape: {shape}");
        report.AppendLine($"sheet: {(File.Exists(imagePath) ? imagePath : "not rendered")}");
        report.AppendLine("rows from the top: dark, mid, bright background");
        report.AppendLine("columns from the left: " + string.Join(" | ", columns));
        report.AppendLine(messages.Length == 0 ? "messages: none" : "messages:");
        if (!shader.isSupported)
        {
            report.AppendLine("Error: no SubShader runs with this GPU and render pipeline (check the RenderPipeline tag).");
        }

        foreach (ShaderMessage message in messages)
        {
            string line = $"{message.severity}: {message.message} ({message.file}:{message.line}, {message.platform}) {message.messageDetails}";
            report.AppendLine(line);
            if (message.severity == ShaderCompilerMessageSeverity.Error)
            {
                Debug.LogError($"ShaderPreview: shader '{shader.name}' does not compile. {line}", shader);
            }
        }

        string reportPath = Path.ChangeExtension(imagePath, ".txt");
        File.WriteAllText(reportPath, report.ToString());
        if (succeeded)
        {
            Debug.Log($"ShaderPreview: {imagePath}");
        }
        else
        {
            Debug.LogError($"ShaderPreview: shader '{shader.name}' failed, see {reportPath}", shader);
        }

        return succeeded;
    }

    /// <summary>Reads the value that follows a command line argument.</summary>
    /// <param name="name">The argument with its leading dash.</param>
    /// <returns>The value, or <see langword="null"/> if the argument is missing.</returns>
    private static string FindArgument(string name)
    {
        string[] arguments = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(arguments, name);
        return index >= 0 && index + 1 < arguments.Length ? arguments[index + 1] : null;
    }

    /// <summary>Parses a comma-separated list with a dot as the decimal separator, whatever the system language is.</summary>
    /// <param name="list">The list, for example <c>0,0.5,1</c>, or <see langword="null"/>.</param>
    /// <returns>The numbers, or <see langword="null"/> without a list.</returns>
    private static float[] ParseNumbers(string list) =>
        list?.Split(',').Select(number => float.Parse(number, CultureInfo.InvariantCulture)).ToArray();

    /// <summary>A preview scene with camera, light and one object. It is separate from all open scenes.</summary>
    private sealed class Stage : IDisposable
    {
        /// <summary>Distance from the camera to the object in units.</summary>
        private const float CameraDistance = 3.2f;
        /// <summary>Side of the Canvas in UI units.</summary>
        private const float CanvasSize = 200f;
        /// <summary>Width of a playing card divided by its height.</summary>
        private const float CardAspect = 63f / 88f;
        /// <summary>Side of one cubemap face in pixels; gives the 7 mipmaps that URP uses for roughness.</summary>
        private const int EnvironmentSize = 64;
        /// <summary>Side of the test sprite in pixels.</summary>
        private const int TestSpriteSize = 64;

        /// <summary>Ambient light and reflection from above.</summary>
        private static readonly Color Sky = new Color(0.55f, 0.66f, 0.82f);
        /// <summary>Ambient light and reflection from below.</summary>
        private static readonly Color Ground = new Color(0.24f, 0.22f, 0.20f);

        /// <summary>The preview scene, closed in <see cref="Dispose"/>.</summary>
        private readonly Scene _scene;
        /// <summary>Everything that <see cref="Dispose"/> has to destroy.</summary>
        private readonly List<Object> _owned = new List<Object>();

        /// <summary>
        /// Set the shader time of a cell. <br/>
        /// <i>Several, because URP writes <c>_Time</c> at the start of a camera and again after the shadow maps.</i>
        /// </summary>
        private readonly TimePass[] _timePasses =
        {
            new TimePass(RenderPassEvent.BeforeRenderingShadows),
            new TimePass(RenderPassEvent.AfterRenderingShadows),
            new TimePass(RenderPassEvent.BeforeRenderingOpaques)
        };

        /// <summary>The camera that renders the cells.</summary>
        private Camera _camera;
        /// <summary>The object that shows the material.</summary>
        private Transform _subject;
        /// <summary>The material to render.</summary>
        private Material _material;
        /// <summary>Receives one rendered cell.</summary>
        private RenderTexture _cell;
        /// <summary>Tilt of <see cref="_subject"/> in degrees.</summary>
        private float _pitch;

        /// <summary>Opens the preview scene and directs <see cref="RenderSettings"/> to it.</summary>
        public Stage()
        {
            _scene = EditorSceneManager.NewPreviewScene();
            Unsupported.SetOverrideLightingSettings(_scene);
            RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
        }

        public void Dispose()
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
            Unsupported.RestoreOverrideLightingSettings();
            foreach (Object owned in _owned)
            {
                Object.DestroyImmediate(owned);
            }

            EditorSceneManager.ClosePreviewScene(_scene);
        }

        /// <summary>Creates everything that the sheet shows.</summary>
        /// <param name="material">The material to render. The stage changes its time property.</param>
        /// <param name="shape">The object to create, not <see cref="Shape.Auto"/>.</param>
        public void Build(Material material, Shape shape)
        {
            _material = material;
            // URP gives its color buffer the format of this texture: with ARGB32, light above 1 is lost before tone mapping.
            _cell = Own(new RenderTexture(CellSize, CellSize, 32, RenderTextureFormat.ARGBHalf)
            {
                antiAliasing = 4
            });
            _subject = CreateSubject(shape);
            _pitch = shape == Shape.Cube ? -20f : 0f;
            CreateLighting();
            // UI and sprites are usually drawn without tone mapping; it would shift their colors.
            CreateCamera(shape != Shape.UguiImage && shape != Shape.Sprite);
        }

        /// <summary>Renders all cells.</summary>
        /// <param name="settings">Times and angles to render.</param>
        /// <returns>The sheet as PNG data.</returns>
        public byte[] RenderSheet(Settings settings)
        {
            int rows = Backgrounds.Length;
            int columns = settings.Times.Length * settings.Yaws.Length;
            Texture2D sheet = Own(new Texture2D(columns * CellSize, rows * CellSize, TextureFormat.RGB24, false));
            int timeProperty = string.IsNullOrEmpty(settings.TimeProperty) ? 0 : Shader.PropertyToID(settings.TimeProperty);

            // Not copied: whatever URP and the Canvas create at the first use of a camera exists from the second request on.
            RenderCell();
            for (int cell = 0; cell < rows * columns; cell++)
            {
                int row = cell / columns;
                int column = cell % columns;
                float time = settings.Times[column / settings.Yaws.Length];
                if (timeProperty != 0)
                {
                    _material.SetFloat(timeProperty, time);
                }

                foreach (TimePass pass in _timePasses)
                {
                    pass.Seconds = time;
                }

                _subject.rotation = Quaternion.Euler(_pitch, settings.Yaws[column % settings.Yaws.Length], 0f);
                _camera.backgroundColor = Backgrounds[row];
                RenderCell();
                CopyCell(sheet, column * CellSize, (rows - 1 - row) * CellSize);
            }

            return sheet.EncodeToPNG();
        }

        /// <summary>Renders the current state into <see cref="_cell"/>.</summary>
        private void RenderCell()
        {
            Canvas.ForceUpdateCanvases();
            RenderPipeline.SubmitRenderRequest(_camera, new RenderPipeline.StandardRequest { destination = _cell });
        }

        /// <summary>Copies <see cref="_cell"/> into the sheet.</summary>
        /// <param name="sheet">The texture that receives the pixels.</param>
        /// <param name="x">Left edge of the target area in pixels.</param>
        /// <param name="y">Lower edge of the target area in pixels.</param>
        private void CopyCell(Texture2D sheet, int x, int y)
        {
            RenderTexture previous = RenderTexture.active;
            RenderTexture display = RenderTexture.GetTemporary(CellSize, CellSize, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(_cell, display);
            RenderTexture.active = display;
            sheet.ReadPixels(new Rect(0f, 0f, CellSize, CellSize), x, y, false);
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(display);
        }

        /// <summary>Adds <see cref="_timePasses"/> to the renderer of <see cref="_camera"/>.</summary>
        /// <param name="context">Not used.</param>
        /// <param name="camera">The camera that URP is about to render.</param>
        private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
        {
            if (camera != _camera)
            {
                return;
            }

            ScriptableRenderer renderer = camera.GetUniversalAdditionalCameraData().scriptableRenderer;
            foreach (TimePass pass in _timePasses)
            {
                renderer.EnqueuePass(pass);
            }
        }

        /// <summary>Creates the camera with depth and opaque texture.</summary>
        /// <param name="hasToneMapping">True to add neutral tone mapping, false to show colors unchanged.</param>
        private void CreateCamera(bool hasToneMapping)
        {
            _camera = CreateObject<Camera>("Camera");
            // Rendered on request only, never by the Game view.
            _camera.enabled = false;
            _camera.scene = _scene;
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.fieldOfView = 30f;
            _camera.nearClipPlane = 0.1f;
            _camera.farClipPlane = 20f;
            _camera.transform.position = new Vector3(0f, 0f, -CameraDistance);

            UniversalAdditionalCameraData cameraData = _camera.GetUniversalAdditionalCameraData();
            cameraData.requiresDepthOption = CameraOverrideOption.On;
            cameraData.requiresColorOption = CameraOverrideOption.On;
            cameraData.renderPostProcessing = hasToneMapping;

            VolumeProfile profile = Own(ScriptableObject.CreateInstance<VolumeProfile>());
            Own(profile.Add<Tonemapping>(true)).mode.value = TonemappingMode.Neutral;
            Volume volume = CreateObject<Volume>("Volume");
            volume.isGlobal = true;
            volume.priority = 1000f;
            volume.sharedProfile = profile;
        }

        /// <summary>Creates sun, fill light, ambient light and reflection, independent of the project and the open scene.</summary>
        private void CreateLighting()
        {
            Light sun = CreateObject<Light>("Sun");
            sun.type = LightType.Directional;
            sun.intensity = 1.3f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(40f, 30f, 0f);

            // Shows whether the shader handles additional lights.
            Light fill = CreateObject<Light>("Blue light");
            fill.type = LightType.Point;
            fill.color = new Color(0.4f, 0.6f, 1f);
            fill.intensity = 3f;
            fill.range = 6f;
            fill.transform.position = new Vector3(1.8f, -0.4f, -1.2f);

            var ambient = new SphericalHarmonicsL2();
            ambient.AddAmbientLight(Ground);
            ambient.AddDirectionalLight(Vector3.up, Sky - Ground, 1f);
            RenderSettings.sun = sun;
            RenderSettings.ambientMode = AmbientMode.Custom;
            RenderSettings.ambientProbe = ambient;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.customReflectionTexture = CreateEnvironment();
        }

        /// <summary>Creates a cubemap with sky, horizon and ground, so that metal has something to reflect.</summary>
        /// <returns>The cubemap with mipmaps for rough surfaces.</returns>
        private Cubemap CreateEnvironment()
        {
            Cubemap cubemap = Own(new Cubemap(EnvironmentSize, TextureFormat.RGBAHalf, true));
            var pixels = new Color[EnvironmentSize * EnvironmentSize];
            for (int face = 0; face < 6; face++)
            {
                for (int i = 0; i < pixels.Length; i++)
                {
                    float u = 2f * (i % EnvironmentSize + 0.5f) / EnvironmentSize - 1f;
                    float v = 1f - 2f * (i / EnvironmentSize + 0.5f) / EnvironmentSize;
                    float up = (CubemapFace)face switch
                    {
                        CubemapFace.PositiveY => 1f,
                        CubemapFace.NegativeY => -1f,
                        _ => v
                    };
                    float height = up / Mathf.Sqrt(1f + u * u + v * v);
                    pixels[i] = Color.Lerp(Ground, Sky, Mathf.SmoothStep(0f, 1f, 0.5f + 4f * height)) * (1f + Mathf.Max(0f, height));
                }

                cubemap.SetPixels(pixels, (CubemapFace)face);
            }

            cubemap.Apply(true);
            return cubemap;
        }

        /// <summary>Creates the object that shows the material.</summary>
        /// <param name="shape">The object to create, not <see cref="Shape.Auto"/>.</param>
        /// <returns>The transform that the sheet turns.</returns>
        private Transform CreateSubject(Shape shape)
        {
            switch (shape)
            {
                case Shape.Quad:
                    return CreateMesh("Quad.fbx", Vector3.one);
                case Shape.Card:
                    return CreateMesh("Quad.fbx", new Vector3(CardAspect, 1f, 1f));
                case Shape.Sphere:
                    return CreateMesh("New-Sphere.fbx", Vector3.one);
                case Shape.Cube:
                    return CreateMesh("Cube.fbx", Vector3.one);
                case Shape.UguiImage:
                    return CreateUguiImage();
                case Shape.Sprite:
                    return CreateSprite();
                default:
                    throw new ArgumentOutOfRangeException(nameof(shape), shape, "Unknown shape.");
            }
        }

        /// <summary>Creates an object with one of the meshes that ship with Unity.</summary>
        /// <param name="builtinMesh">Resource name of the mesh.</param>
        /// <param name="scale">Size of the object.</param>
        /// <returns>The transform that the sheet turns.</returns>
        private Transform CreateMesh(string builtinMesh, Vector3 scale)
        {
            MeshRenderer renderer = CreateObject<MeshRenderer>("Mesh");
            renderer.gameObject.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>(builtinMesh);
            renderer.sharedMaterial = _material;
            renderer.transform.localScale = scale;
            return renderer.transform;
        }

        /// <summary>Creates a world space Canvas that is an image itself.</summary>
        /// <returns>The transform that the sheet turns.</returns>
        private Transform CreateUguiImage()
        {
            Canvas canvas = CreateObject<Canvas>("Canvas");
            canvas.renderMode = RenderMode.WorldSpace;
            var rect = (RectTransform)canvas.transform;
            rect.sizeDelta = new Vector2(CanvasSize, CanvasSize);
            rect.localScale = Vector3.one / CanvasSize;

            RawImage image = canvas.gameObject.AddComponent<RawImage>();
            image.texture = FindMainTexture();
            image.material = _material;
            return rect;
        }

        /// <summary>Creates a sprite that is 1 unit large on its longer side.</summary>
        /// <returns>The transform that the sheet turns.</returns>
        private Transform CreateSprite()
        {
            Texture2D texture = FindMainTexture();
            if (texture == null)
            {
                texture = CreateTestTexture();
            }

            var area = new Rect(0f, 0f, texture.width, texture.height);
            float pixelsPerUnit = Mathf.Max(texture.width, texture.height);
            SpriteRenderer renderer = CreateObject<SpriteRenderer>("Sprite");
            renderer.sprite = Own(Sprite.Create(texture, area, new Vector2(0.5f, 0.5f), pixelsPerUnit, 0, SpriteMeshType.FullRect));
            renderer.sharedMaterial = _material;
            return renderer.transform;
        }

        /// <summary>Reads the texture that the user assigned to the material.</summary>
        /// <returns>The texture, or <see langword="null"/> if there is none.</returns>
        private Texture2D FindMainTexture() =>
            _material.HasTexture("_MainTex") ? _material.GetTexture("_MainTex") as Texture2D : null;

        /// <summary>Creates a two-colored disc with a transparent margin, so that outlines and edges have room.</summary>
        /// <returns>The texture, white on the left and orange on the right.</returns>
        private Texture2D CreateTestTexture()
        {
            Texture2D texture = Own(new Texture2D(TestSpriteSize, TestSpriteSize, TextureFormat.RGBA32, false));
            var center = new Vector2(0.5f, 0.5f) * (TestSpriteSize - 1);
            for (int i = 0; i < TestSpriteSize * TestSpriteSize; i++)
            {
                int x = i % TestSpriteSize;
                int y = i / TestSpriteSize;
                Color color = x < TestSpriteSize / 2 ? new Color(0.95f, 0.95f, 0.9f) : new Color(0.9f, 0.45f, 0.15f);
                color.a = Mathf.Clamp01(0.38f * TestSpriteSize - Vector2.Distance(center, new Vector2(x, y)));
                texture.SetPixel(x, y, color);
            }

            texture.Apply();
            return texture;
        }

        /// <summary>Creates an object in the preview scene.</summary>
        /// <param name="name">Name of the object.</param>
        /// <typeparam name="T">The component to add.</typeparam>
        /// <returns>The added component.</returns>
        private T CreateObject<T>(string name) where T : Component
        {
            // Hidden from the start, so that the open scene is not marked as changed.
            GameObject created = EditorUtility.CreateGameObjectWithHideFlags(name, HideFlags.HideAndDontSave, typeof(T));
            SceneManager.MoveGameObjectToScene(created, _scene);
            _owned.Add(created);
            return created.GetComponent<T>();
        }

        /// <summary>Registers an object that is not a <see cref="GameObject"/> for <see cref="Dispose"/>.</summary>
        /// <param name="created">The object to destroy later.</param>
        /// <typeparam name="T">Type of the object.</typeparam>
        /// <returns>The same object.</returns>
        private T Own<T>(T created) where T : Object
        {
            created.hideFlags = HideFlags.HideAndDontSave;
            _owned.Add(created);
            return created;
        }
    }

    /// <summary>Replaces the time that URP gives to all shaders.</summary>
    private sealed class TimePass : ScriptableRenderPass
    {
        /// <summary>Id of <c>_Time</c>.</summary>
        private static readonly int TimeId = Shader.PropertyToID("_Time");
        /// <summary>Id of <c>_SinTime</c>.</summary>
        private static readonly int SinTimeId = Shader.PropertyToID("_SinTime");
        /// <summary>Id of <c>_CosTime</c>.</summary>
        private static readonly int CosTimeId = Shader.PropertyToID("_CosTime");
        /// <summary>Id of <c>_TimeParameters</c>.</summary>
        private static readonly int TimeParametersId = Shader.PropertyToID("_TimeParameters");

        /// <summary>Creates the pass.</summary>
        /// <param name="passEvent">When URP runs the pass.</param>
        public TimePass(RenderPassEvent passEvent)
        {
            renderPassEvent = passEvent;
        }

        /// <summary>The value of <c>_Time.y</c>.</summary>
        public float Seconds { get; set; }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            using IUnsafeRenderGraphBuilder builder = renderGraph.AddUnsafePass("Set preview time", out PassData data);
            data.Seconds = Seconds;
            builder.AllowPassCulling(false);
            builder.AllowGlobalStateModification(true);
            builder.SetRenderFunc(static (PassData passData, UnsafeGraphContext context) =>
            {
                float t = passData.Seconds;
                context.cmd.SetGlobalVector(TimeId, new Vector4(t / 20f, t, t * 2f, t * 3f));
                context.cmd.SetGlobalVector(SinTimeId, new Vector4(Mathf.Sin(t / 8f), Mathf.Sin(t / 4f), Mathf.Sin(t / 2f), Mathf.Sin(t)));
                context.cmd.SetGlobalVector(CosTimeId, new Vector4(Mathf.Cos(t / 8f), Mathf.Cos(t / 4f), Mathf.Cos(t / 2f), Mathf.Cos(t)));
                context.cmd.SetGlobalVector(TimeParametersId, new Vector4(t, Mathf.Sin(t), Mathf.Cos(t), 0f));
            });
        }

        /// <summary>Carries the time from recording to execution.</summary>
        private sealed class PassData
        {
            /// <summary>The value of <c>_Time.y</c>.</summary>
            public float Seconds { get; set; }
        }
    }
}
