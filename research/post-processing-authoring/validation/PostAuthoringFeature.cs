using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

/// <summary>Minimal single-final-Base-camera Volume-controlled grayscale example.</summary>
public sealed class PostAuthoringFeature : ScriptableRendererFeature
{
    /// <summary>Serialized shader reference retained by the build.</summary>
    [SerializeField, Tooltip("Original Post Authoring grayscale shader.")]
    private Shader shader;
    /// <summary>Material owned by this feature.</summary>
    private Material material;
    /// <summary>Reused pass, created idempotently.</summary>
    private GrayscalePass pass;

    /// <summary>Creates only missing owned state, including repeated Editor calls.</summary>
    public override void Create()
    {
        if (material != null && material.shader != shader) { CoreUtils.Destroy(material); material = null; }
        if (material == null && shader != null) material = CoreUtils.CreateEngineMaterial(shader);
        if (pass == null) pass = new GrayscalePass();
    }

    /// <summary>Gates the pass before enqueueing; bounded O(1), zero managed allocations per call.</summary>
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (material == null || pass == null || !renderingData.cameraData.postProcessEnabled) return;
        if (renderingData.cameraData.cameraType != CameraType.Game) return;
        // shortcut: single final Base camera only, extend stack ownership before using camera stacks.
        if (renderingData.cameraData.renderType != CameraRenderType.Base || !renderingData.cameraData.resolveFinalTarget) return;
        PostAuthoringVolume component = VolumeManager.instance.stack.GetComponent<PostAuthoringVolume>();
        if (component == null || !component.IsActive()) return;
        pass.Configure(material, component.Blend.value); renderer.EnqueuePass(pass);
    }

    /// <summary>Releases only this feature's owned material.</summary>
    protected override void Dispose(bool disposing) { CoreUtils.Destroy(material); material = null; pass = null; }

    /// <summary>Records one color-read/color-write pass per camera graph.</summary>
    private sealed class GrayscalePass : ScriptableRenderPass
    {
        /// <summary>Cached blend property identifier.</summary>
        private static readonly int BlendId = Shader.PropertyToID("_Blend");
        /// <summary>One block for the one scheduled pass; unchanged until that camera graph executes.</summary>
        private readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
        /// <summary>Current camera's material reference.</summary>
        private Material effectMaterial;
        /// <summary>Current camera's captured blend value.</summary>
        private float effectBlend;

        /// <summary>Requests a sampleable intermediate before the built-in post chain.</summary>
        public GrayscalePass()
        {
            renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
            requiresIntermediateTexture = true; ConfigureInput(ScriptableRenderPassInput.None);
        }

        /// <summary>Captures the effective camera Volume value before deferred execution.</summary>
        public void Configure(Material value, float blend) { effectMaterial = value; effectBlend = blend; }

        /// <summary>Uses distinct graph textures and hands the result to later camera post passes.</summary>
        public override void RecordRenderGraph(RenderGraph graph, ContextContainer frameData)
        {
            UniversalResourceData resources = frameData.Get<UniversalResourceData>();
            if (resources.isActiveTargetBackBuffer) return;
            TextureHandle source = resources.activeColorTexture;
            TextureDesc description = graph.GetTextureDesc(source);
            description.name = "Post Authoring Grayscale"; description.clearBuffer = false;
            description.depthBufferBits = DepthBits.None; description.msaaSamples = MSAASamples.None;
            TextureHandle destination = graph.CreateTexture(description);
            block.Clear(); block.SetFloat(BlendId, effectBlend);
            var parameters = new RenderGraphUtils.BlitMaterialParameters(source, destination, effectMaterial, 0, block, 0, 0);
            graph.AddBlitPass(parameters, "Post Authoring Grayscale"); resources.cameraColor = destination;
        }
    }
}
