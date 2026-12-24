using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Strength of the custom full-screen effect; blends between Volumes like the built-in effects.</summary>
[Serializable, VolumeComponentMenu("Post-processing Custom/Post Effect")]
[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
public sealed class PostEffectVolume : VolumeComponent, IPostProcessComponent
{
    /// <summary>0 = off and free, 1 = full effect.</summary>
    [Tooltip("0 = off, 1 = full effect.")]
    public ClampedFloatParameter strength = new ClampedFloatParameter(0f, 0f, 1f);

    /// <summary>Tells the renderer feature whether a pass is needed at all.</summary>
    public bool IsActive() => active && strength.value > 0f;
}
