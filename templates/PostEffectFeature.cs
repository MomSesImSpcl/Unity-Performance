using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Runs PostEffect.shader on the picture of every Base camera, driven by <see cref="PostEffectVolume"/>. URP 17.7.
/// Set up: add this feature to the renderer the camera uses, assign the shader, switch on Post Processing on the camera,
/// add the override "Post-processing Custom > Post Effect" to a Volume and raise Strength.
/// Cameras stacked on top (UI) are drawn later and stay untouched.
/// </summary>
public sealed class PostEffectFeature : ScriptableRendererFeature
{
    /// <summary>Serialized, so that builds include the shader.</summary>
    [SerializeField, Tooltip("PostEffect.shader or a copy of it.")]
    Shader shader;

    /// <summary>Before post: scene colors, bloom and tone mapping follow. After post: final picture, for palettes, lines and wipes.</summary>
    [SerializeField, Tooltip("Before Rendering Post Processing for effects that belong to the scene, After for effects on the final picture.")]
    RenderPassEvent injectionPoint = RenderPassEvent.BeforeRenderingPostProcessing;

    /// <summary>Depth, Normal or Motion only when the shader reads them.</summary>
    [SerializeField, Tooltip("Depth, Normal or Motion only when the shader reads them.")]
    ScriptableRenderPassInput inputs = ScriptableRenderPassInput.None;

    /// <summary>Material made from the shader; owned by this feature.</summary>
    Material material;

    /// <summary>The one pass that is used every frame.</summary>
    EffectPass pass;

    /// <inheritdoc/>
    public override void Create()
    {
        if (material != null && material.shader != shader)
        {
            CoreUtils.Destroy(material);
            material = null; // in Play mode the object lives until the end of the frame and would count as the material below
        }
        if (material == null && shader != null) material = CoreUtils.CreateEngineMaterial(shader);
        pass ??= new EffectPass();
        pass.renderPassEvent = injectionPoint;
        pass.ConfigureInput(inputs);
    }

    /// <inheritdoc/>
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        CameraData camera = renderingData.cameraData;
        if (material == null || !camera.postProcessEnabled || camera.renderType != CameraRenderType.Base) return;
        if (camera.cameraType != CameraType.Game && camera.cameraType != CameraType.SceneView) return;
        var volume = VolumeManager.instance.stack.GetComponent<PostEffectVolume>();
        if (volume == null || !volume.IsActive()) return;
        pass.Set(material, volume.strength.value);
        renderer.EnqueuePass(pass);
    }

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        CoreUtils.Destroy(material);
        material = null;
    }

    /// <summary>Copies the camera color and draws the effect back into it.</summary>
    sealed class EffectPass : ScriptableRenderPass
    {
        static readonly int StrengthId = Shader.PropertyToID("_Strength");
        readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
        Material material;

        /// <summary>Asks URP for a camera color that can be read.</summary>
        public EffectPass() => requiresIntermediateTexture = true;

        /// <summary>Takes the values of the current camera before the graph runs.</summary>
        public void Set(Material effect, float strength)
        {
            material = effect;
            block.SetFloat(StrengthId, strength);
        }

        /// <inheritdoc/>
        public override void RecordRenderGraph(RenderGraph graph, ContextContainer frameData)
        {
            var resources = frameData.Get<UniversalResourceData>();
            if (resources.isActiveTargetBackBuffer) return;
            TextureHandle color = resources.activeColorTexture;
            TextureDesc description = graph.GetTextureDesc(color);
            description.name = "_PostEffectSource";
            description.clearBuffer = false;
            description.msaaSamples = MSAASamples.None;
            TextureHandle source = graph.CreateTexture(description);
            graph.AddBlitPass(color, source, Vector2.one, Vector2.zero, passName: "Post Effect Copy");
            // Draws into the camera color itself: replacing resources.cameraColor would lose the picture under stacked cameras.
            // The triangle matches Vert in Blit.hlsl; the default quad would shade half of the screen twice.
            graph.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(source, color, material, 0, block,
                RenderGraphUtils.FullScreenGeometryType.ProceduralTriangle), "Post Effect");
        }
    }
}
