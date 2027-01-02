using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Shadows of spot and point lights that stand still: static casters are drawn once per lamp, in every frame only the
/// moving casters on top. Unity 6.7, URP 17.7, Forward and Forward+, realtime lights.
/// Set up: put CachedLampShadows.shader beside this file, add ONE component to the scene, choose the layers of everything
/// that moves, leave Additional Lights > Cast Shadows on in the URP Asset. It takes over all spot and point lights with
/// shadows and gives them back when it is disabled.
/// Not seen by itself: static objects that change (<see cref="Redraw"/>), new movers (<see cref="AddMover"/>), new lamps or
/// scenes (<see cref="Refresh"/>). A lamp that moves or changes range or cone is redrawn by itself, but costs its static
/// casters again: animate the intensity of a flame, not its range.
/// </summary>
public sealed class CachedLampShadows : MonoBehaviour
{
    [SerializeField, Tooltip("CachedLampShadows.shader. Serialized, so that builds include it.")]
    Shader shader;

    [SerializeField, Tooltip("Layers of everything that moves. Skinned meshes always count as moving.")]
    LayerMask movingLayers;

    [SerializeField, Tooltip("Edge of one shadow map in texels: 128, 256, 512 or 1024. A spot light uses one, a point light six.")]
    int tileSize = 256;

    [SerializeField, Tooltip("Edge of the atlas. 4096 with 256 texels has room for 42 point lights in view and costs 64 MB.")]
    int atlasSize = 4096;

    [SerializeField, Tooltip("For lights whose Soft Shadows Quality is Use Pipeline Settings.")]
    SoftShadowQuality softQuality = SoftShadowQuality.Medium;

    static readonly int AtlasId = Shader.PropertyToID("_AdditionalLightsShadowmapTexture");
    static readonly int ConstantsId = Shader.PropertyToID("AdditionalLightShadows");
    static readonly int AtlasSizeId = Shader.PropertyToID("_AdditionalShadowmapSize");
    static readonly int Offset0Id = Shader.PropertyToID("_AdditionalShadowOffset0");
    static readonly int Offset1Id = Shader.PropertyToID("_AdditionalShadowOffset1");
    static readonly int FadeId = Shader.PropertyToID("_AdditionalShadowFadeParams");
    static readonly int BiasId = Shader.PropertyToID("_ShadowBias");
    static readonly int LightPositionId = Shader.PropertyToID("_LightPosition");

    /// <summary>Shadow parameters of a light without shadow.</summary>
    static readonly Vector4 NoShadow = new(0, 0, 0, -1);

    /// <summary>Order of CubeMapFaceID in the shader library.</summary>
    static readonly Vector3[] FaceDirections = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };

    /// <summary>One submesh of a renderer that casts a shadow.</summary>
    struct Caster { public Renderer Renderer; public Material Material; public int Submesh, Pass; public Bounds Bounds; }

    /// <summary>One shadow map: a spot light has one, a point light six.</summary>
    sealed class Face
    {
        public int Tile = -1;
        public Rect Viewport;
        public Matrix4x4 View, ToAtlas;
        public readonly Plane[] Planes = new Plane[6];
    }

    sealed class Lamp
    {
        public Light Light;
        public LightShadows Shadows;
        public Face[] Faces;
        public Matrix4x4 Pose, Projection;
        public Vector3 Position;
        public float Range, Angle, SlopeBias;
        public Vector4 Bias;
        public int Quality;
        public bool Redraw = true;
    }

    readonly Dictionary<Light, Lamp> lamps = new();
    readonly List<Caster> still = new(), moving = new(), inRange = new();
    readonly List<(float distance, int index, Lamp lamp)> visible = new();
    readonly List<Material> materials = new();
    GlobalKeyword punctualKeyword, shadowKeyword, softKeyword;
    Face[] tileOwner;
    int[] tileFrame;
    Vector4[] constants;
    GraphicsBuffer constantBuffer;
    Material material;
    RenderTexture staticAtlas, liveAtlas;
    RTHandle liveHandle;
    ShadowPass drawPass, bindPass;
    /// <summary>The live atlas holds more or less than the static casters.</summary>
    bool liveDirty;
    bool warned, anyShadow;

    void Reset() => shader = Shader.Find("Hidden/CachedLampShadows");

    void OnEnable()
    {
        if (shader == null) { Debug.LogError("CachedLampShadows: assign CachedLampShadows.shader.", this); return; }
        if (SystemInfo.copyTextureSupport == CopyTextureSupport.None) { Debug.LogError("CachedLampShadows: this graphics API cannot copy textures.", this); return; }
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES3 && Application.platform != RuntimePlatform.WebGLPlayer)
        {
            // URP's shaders have no constant buffer for lamp shadows there (GLES3.hlsl, LIGHT_SHADOWS_NO_CBUFFER), so the values would never arrive.
            Debug.LogWarning("CachedLampShadows: not possible on OpenGL ES, the lamps keep the shadows of URP.", this);
            return;
        }
        if (tileSize < 1 || atlasSize < tileSize) { Debug.LogError("CachedLampShadows: Atlas Size must be at least Tile Size, and both above 0.", this); return; }
        if (!UniversalRenderPipeline.asset.supportsAdditionalLightShadows)
            Debug.LogWarning("CachedLampShadows: Additional Lights > Cast Shadows is off in the URP Asset, a build has no shader for these shadows.", this);
        foreach (var data in UniversalRenderPipeline.asset.rendererDataList)
            if (data is UniversalRendererData { renderingMode: RenderingMode.Deferred or RenderingMode.DeferredPlus } deferred)
                Debug.LogWarning($"CachedLampShadows: {data.name} uses {deferred.renderingMode}. Only Forward and Forward+ show these shadows correctly.", this);
        material = CoreUtils.CreateEngineMaterial(shader);
        punctualKeyword = GlobalKeyword.Create(ShaderKeywordStrings.CastingPunctualLightShadow);
        shadowKeyword = GlobalKeyword.Create(ShaderKeywordStrings.AdditionalLightShadows);
        softKeyword = GlobalKeyword.Create(ShaderKeywordStrings.SoftShadows);
        int tiles = atlasSize / tileSize * (atlasSize / tileSize), lights = UniversalRenderPipeline.maxVisibleAdditionalLights;
        tileOwner = new Face[tiles];
        tileFrame = new int[tiles];
        constants = new Vector4[lights * 5]; // cbuffer AdditionalLightShadows: a matrix per shadow map, then a vector per light
        constantBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Constant, constants.Length, 16);
        staticAtlas = CreateAtlas("Cached lamp shadows, static", ShadowSamplingMode.None);
        liveAtlas = CreateAtlas("Cached lamp shadows", ShadowSamplingMode.CompareDepths);
        liveHandle = RTHandles.Alloc(liveAtlas);
        // Drawing changes the camera matrices, URP sets them after BeforeRendering. Binding must follow URP's own shadow passes.
        drawPass = new ShadowPass { Owner = this, Draws = true, renderPassEvent = RenderPassEvent.BeforeRendering };
        bindPass = new ShadowPass { Owner = this, renderPassEvent = RenderPassEvent.AfterRenderingShadows };
        Refresh();
        RenderPipelineManager.beginCameraRendering += Enqueue;
    }

    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= Enqueue;
        foreach (var lamp in lamps.Values)
            if (lamp.Light != null) lamp.Light.shadows = lamp.Shadows;
        lamps.Clear();
        Shader.SetGlobalConstantBuffer(ConstantsId, (ComputeBuffer)null, 0, 0);
        constantBuffer?.Dispose();
        liveHandle?.Release();
        CoreUtils.Destroy(staticAtlas);
        CoreUtils.Destroy(liveAtlas);
        CoreUtils.Destroy(material);
        material = null;
    }

    RenderTexture CreateAtlas(string label, ShadowSamplingMode sampling)
    {
        var atlas = new RenderTexture(new RenderTextureDescriptor(atlasSize, atlasSize, GraphicsFormat.None, GraphicsFormatUtility.GetDepthStencilFormat(16, 0)) { shadowSamplingMode = sampling }) { name = label };
        atlas.Create();
        return atlas;
    }

    /// <summary>Searches lamps and casters again and redraws everything. For new lamps, a loaded scene, many changes at once.</summary>
    public void Refresh()
    {
        if (material == null) return; // switched off or not possible here: URP keeps the lamps
        still.Clear();
        moving.Clear();
        foreach (var gone in new List<Light>(lamps.Keys)) if (gone == null) lamps.Remove(gone);
        var lowerLods = new HashSet<Renderer>();
        foreach (var group in FindObjectsByType<LODGroup>(FindObjectsInactive.Exclude))
        {
            var lods = group.GetLODs();
            for (int i = 1; i < lods.Length; i++) lowerLods.UnionWith(lods[i].renderers);
            if (lods.Length > 0) lowerLods.ExceptWith(lods[0].renderers);
        }
        foreach (var r in FindObjectsByType<Renderer>(FindObjectsInactive.Exclude))
            if (!lowerLods.Contains(r)) AddCaster(r is SkinnedMeshRenderer || (movingLayers & 1 << r.gameObject.layer) != 0 ? moving : still, r);

        foreach (var light in FindObjectsByType<Light>(FindObjectsInactive.Include))
        {
            if (light.shadows == LightShadows.None || light.type is not (LightType.Point or LightType.Spot)) continue;
            var faces = new Face[light.type == LightType.Point ? 6 : 1];
            for (int i = 0; i < faces.Length; i++) faces[i] = new Face();
            lamps[light] = new Lamp { Light = light, Shadows = light.shadows, Faces = faces };
            light.shadows = LightShadows.None; // URP neither culls nor draws for this light any more
        }
        foreach (var lamp in lamps.Values) lamp.Redraw = true;
    }

    /// <summary>Redraws the lamps that reach this area. Call it after a static object moved, appeared or went away, with its old and new bounds.</summary>
    public void Redraw(Bounds area)
    {
        foreach (var lamp in lamps.Values)
            if (lamp.Light != null && area.SqrDistance(lamp.Light.transform.position) < lamp.Light.range * lamp.Light.range) lamp.Redraw = true;
    }

    /// <summary>Adds a moving object that was created after the last <see cref="Refresh"/>. Destroyed ones leave by themselves.</summary>
    public void AddMover(Renderer mover) => AddCaster(moving, mover);

    void AddCaster(List<Caster> list, Renderer r)
    {
        if (r.shadowCastingMode == ShadowCastingMode.Off) return;
        r.GetSharedMaterials(materials);
        for (int i = 0; i < materials.Count; i++)
        {
            int pass = materials[i] == null ? -1 : materials[i].FindPass("ShadowCaster");
            if (pass >= 0) list.Add(new Caster { Renderer = r, Material = materials[i], Submesh = i, Pass = pass });
        }
    }

    void Enqueue(ScriptableRenderContext context, Camera camera)
    {
        var renderer = camera.TryGetComponent(out UniversalAdditionalCameraData data) ? data.scriptableRenderer : UniversalRenderPipeline.asset.scriptableRenderer;
        renderer.EnqueuePass(drawPass);
        renderer.EnqueuePass(bindPass);
    }

    sealed class ShadowPass : ScriptableRenderPass
    {
        public CachedLampShadows Owner;
        public bool Draws;

        sealed class PassData { public CachedLampShadows Owner; public NativeArray<VisibleLight> Lights; public int MainLight; public Vector3 Eye; public float Distance; public Vector4 Fade; }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            var camera = frameData.Get<UniversalCameraData>();
            var lights = frameData.Get<UniversalLightData>();
            using var builder = renderGraph.AddUnsafePass<PassData>(Draws ? "Draw cached lamp shadows" : "Bind cached lamp shadows", out var data);
            data.Owner = Owner;
            data.Lights = lights.visibleLights;
            data.MainLight = lights.mainLightIndex;
            data.Eye = camera.worldSpaceCameraPos;
            data.Distance = camera.maxShadowDistance; // 0 when the camera renders no shadows
            // ShadowUtils.GetScaleAndBiasForLinearDistanceFade
            float end = Mathf.Max(data.Distance * data.Distance, .01f), keep = 1 - Mathf.Max(UniversalRenderPipeline.asset.cascadeBorder, .001f), start = end * keep * keep;
            data.Fade = new Vector4(1 / (end - start), -start / (end - start));

            var atlas = renderGraph.ImportTexture(Owner.liveHandle);
            builder.UseTexture(atlas, Draws ? AccessFlags.Write : AccessFlags.Read);
            builder.AllowPassCulling(false);
            builder.AllowGlobalStateModification(true);
            if (Draws)
            {
                builder.SetRenderFunc(static (PassData d, UnsafeGraphContext c) => d.Owner.Draw(CommandBufferHelpers.GetNativeCommandBuffer(c.cmd), d.Lights, d.MainLight, d.Eye, d.Distance));
                return;
            }
            frameData.Get<UniversalResourceData>().additionalShadowsTexture = atlas;
            builder.SetGlobalTextureAfterPass(atlas, AtlasId);
            builder.SetRenderFunc(static (PassData d, UnsafeGraphContext c) => d.Owner.Bind(CommandBufferHelpers.GetNativeCommandBuffer(c.cmd), d.Fade));
        }
    }

    void Draw(CommandBuffer cmd, NativeArray<VisibleLight> lights, int mainLight, Vector3 eye, float shadowDistance)
    {
        int maxLights = constants.Length / 5, slice = 0, served = 0;
        Array.Fill(constants, NoShadow, maxLights * 4, maxLights);
        visible.Clear();
        // The shader counts all visible lights except the main light.
        for (int i = 0, index = 0; i < lights.Length && index < maxLights; i++)
        {
            if (i == mainLight) continue;
            var light = lights[i].light;
            if (light != null && lamps.TryGetValue(light, out var lamp))
            {
                float distance = Vector3.Distance(light.transform.position, eye);
                if (shadowDistance > 0 && distance - light.range < shadowDistance) visible.Add((distance, index, lamp));
            }
            index++;
        }
        visible.Sort(static (a, b) => a.distance.CompareTo(b.distance)); // the nearest lamps get their place first

        for (int i = moving.Count - 1; i >= 0; i--)
        {
            var c = moving[i];
            if (c.Renderer == null) { moving[i] = moving[^1]; moving.RemoveAt(moving.Count - 1); continue; }
            c.Bounds = c.Renderer.bounds;
            moving[i] = c;
        }

        cmd.SetKeyword(punctualKeyword, true);
        for (int i = 0; i < visible.Count; i++, served++)
        {
            var lamp = visible[i].lamp;
            if (slice + lamp.Faces.Length > maxLights || !FindTiles(lamp))
            {
                if (!warned) Debug.LogWarning($"CachedLampShadows: room for the shadows of the nearest {i} lamps in view, the other {visible.Count - i} have none. Use a larger atlas, smaller tiles or fewer lamps with shadows.", this);
                warned = true;
                break;
            }
            var light = lamp.Light;
            if (lamp.Redraw || lamp.Range != light.range || lamp.Angle != light.spotAngle || lamp.Pose != light.transform.localToWorldMatrix) DrawStatic(cmd, lamp);
            constants[maxLights * 4 + visible[i].index] = new Vector4(light.shadowStrength, lamp.Quality, lamp.Faces.Length == 6 ? 1 : 0, slice);
            foreach (var face in lamp.Faces)
            {
                for (int c = 0; c < 4; c++) constants[slice * 4 + c] = face.ToAtlas.GetColumn(c);
                slice++;
            }
        }

        // D3D12 copies depth only as a whole texture. One copy still costs less than redrawing the used tiles.
        if (liveDirty) cmd.CopyTexture(staticAtlas, liveAtlas);
        liveDirty = false;
        cmd.SetRenderTarget(liveAtlas, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store);
        for (int i = 0; i < served; i++)
            foreach (var face in visible[i].lamp.Faces) DrawMoving(cmd, visible[i].lamp, face);
        cmd.SetGlobalDepthBias(0, 0);
        cmd.SetKeyword(punctualKeyword, false);
        cmd.SetBufferData(constantBuffer, constants);
        anyShadow = slice > 0;
    }

    /// <summary>What URP's AdditionalLightsShadowCasterPass sets for the lit shaders.</summary>
    void Bind(CommandBuffer cmd, Vector4 fade)
    {
        float texel = 1f / atlasSize, half = .5f * texel;
        cmd.SetGlobalConstantBuffer(constantBuffer, ConstantsId, 0, constants.Length * 16);
        cmd.SetGlobalVector(AtlasSizeId, new Vector4(texel, texel, atlasSize, atlasSize));
        cmd.SetGlobalVector(Offset0Id, new Vector4(-half, -half, half, -half));
        cmd.SetGlobalVector(Offset1Id, new Vector4(-half, half, half, half));
        cmd.SetGlobalVector(FadeId, fade);
        if (!anyShadow) return;
        cmd.SetKeyword(shadowKeyword, true);
        cmd.SetKeyword(softKeyword, true); // hard lamps have quality 0
    }

    /// <summary>Keeps the tiles of the lamp, or takes the ones that were not used for the longest time.</summary>
    bool FindTiles(Lamp lamp)
    {
        foreach (var face in lamp.Faces)
        {
            if (face.Tile < 0)
            {
                int oldest = 0;
                for (int t = 1; t < tileFrame.Length; t++) if (tileFrame[t] < tileFrame[oldest]) oldest = t;
                if (tileOwner[oldest] != null && tileFrame[oldest] == Time.renderedFrameCount) return false;
                if (tileOwner[oldest] != null) tileOwner[oldest].Tile = -1;
                tileOwner[oldest] = face;
                face.Tile = oldest;
                lamp.Redraw = true;
            }
            tileFrame[face.Tile] = Time.renderedFrameCount;
        }
        return true;
    }

    void DrawStatic(CommandBuffer cmd, Lamp lamp)
    {
        Measure(lamp);
        inRange.Clear();
        foreach (var s in still)
        {
            var c = s;
            if (!CanCast(c.Renderer)) continue;
            c.Bounds = c.Renderer.bounds;
            if (InRange(lamp, c.Bounds)) inRange.Add(c);
        }
        cmd.SetRenderTarget(staticAtlas, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store);
        foreach (var face in lamp.Faces)
        {
            cmd.SetViewport(face.Viewport);
            cmd.DrawProcedural(Matrix4x4.identity, material, 0, MeshTopology.Triangles, 3);
            BeginCasters(cmd, lamp, face);
            foreach (var c in inRange)
                if (GeometryUtility.TestPlanesAABB(face.Planes, c.Bounds)) cmd.DrawRenderer(c.Renderer, c.Material, c.Submesh, c.Pass);
        }
        liveDirty = true;
    }

    void DrawMoving(CommandBuffer cmd, Lamp lamp, Face face)
    {
        bool began = false;
        foreach (var c in moving)
        {
            if (!InRange(lamp, c.Bounds) || !GeometryUtility.TestPlanesAABB(face.Planes, c.Bounds) || !CanCast(c.Renderer)) continue;
            if (!began) BeginCasters(cmd, lamp, face);
            cmd.DrawRenderer(c.Renderer, c.Material, c.Submesh, c.Pass);
            began = liveDirty = true;
        }
    }

    static bool InRange(Lamp lamp, Bounds bounds) => bounds.SqrDistance(lamp.Position) < lamp.Range * lamp.Range;

    static bool CanCast(Renderer r) => r != null && r.enabled && r.gameObject.activeInHierarchy;

    static void BeginCasters(CommandBuffer cmd, Lamp lamp, Face face)
    {
        cmd.SetViewport(face.Viewport);
        cmd.SetViewProjectionMatrices(face.View, lamp.Projection);
        cmd.SetGlobalDepthBias(1, lamp.SlopeBias);
        cmd.SetGlobalVector(BiasId, lamp.Bias);
        cmd.SetGlobalVector(LightPositionId, lamp.Position);
    }

    /// <summary>Matrices and bias as in ShadowUtils, so that the shadows look like URP's own.</summary>
    void Measure(Lamp lamp)
    {
        var light = lamp.Light;
        var asset = UniversalRenderPipeline.asset;
        var data = light.GetUniversalAdditionalLightData();
        bool point = lamp.Faces.Length == 6, soft = lamp.Shadows == LightShadows.Soft;
        lamp.Redraw = false;
        lamp.Pose = light.transform.localToWorldMatrix;
        lamp.Position = light.transform.position;
        lamp.Range = light.range;
        lamp.Angle = light.spotAngle;
        lamp.Quality = !soft ? 0 : Mathf.Max(1, (int)(data.softShadowQuality == SoftShadowQuality.UsePipelineSettings ? softQuality : data.softShadowQuality));

        // Guard band against gaps between cube faces, within 3 % of URP's table for 128 to 1024 texels.
        float angle = point ? 90 + (soft ? 735f : 520f) / tileSize : light.spotAngle;
        float texel = Mathf.Tan(angle * .5f * Mathf.Deg2Rad) * light.range / tileSize, kernel = soft ? lamp.Quality + .5f : 1;
        float depthBias = data.usePipelineSettings ? asset.shadowDepthBias : light.shadowBias;
        float normalBias = point ? 0 : data.usePipelineSettings ? asset.shadowNormalBias : light.shadowNormalBias;
        bool slopeScale = GraphicsSettings.TryGetRenderPipelineSettings<URPShadowBiasSettings>(out var settings) && settings.depthBiasMode == ShadowDepthBiasMode.SlopeScale;
        lamp.Bias = new Vector4((slopeScale ? -.05f : -depthBias) * texel * kernel, -normalBias * texel * kernel, (float)light.type, 0);
        lamp.SlopeBias = slopeScale ? Mathf.Lerp(2.5f, 5 * kernel, depthBias) : 2.5f;

        lamp.Projection = Matrix4x4.Perspective(angle, 1, light.shadowNearPlane, light.range);
        var clip = lamp.Projection;
        if (SystemInfo.usesReversedZBuffer) clip.SetRow(2, -clip.GetRow(2));
        var clipToUv = Matrix4x4.TRS(Vector3.one * .5f, Quaternion.identity, Vector3.one * .5f);
        int row = atlasSize / tileSize;
        float size = tileSize / (float)atlasSize;
        for (int i = 0; i < lamp.Faces.Length; i++)
        {
            var face = lamp.Faces[i];
            var rotation = point ? Quaternion.LookRotation(FaceDirections[i], FaceDirections[i].y == 0 ? Vector3.up : Vector3.forward) : light.transform.rotation;
            int x = face.Tile % row, y = face.Tile / row;
            face.View = Matrix4x4.Scale(new Vector3(1, 1, -1)) * Matrix4x4.TRS(lamp.Position, rotation, Vector3.one).inverse;
            face.Viewport = new Rect(x * tileSize, y * tileSize, tileSize, tileSize);
            face.ToAtlas = Matrix4x4.TRS(new Vector3(x * size, y * size), Quaternion.identity, new Vector3(size, size, 1)) * clipToUv * clip * face.View;
            GeometryUtility.CalculateFrustumPlanes(lamp.Projection * face.View, face.Planes);
        }
    }
}
