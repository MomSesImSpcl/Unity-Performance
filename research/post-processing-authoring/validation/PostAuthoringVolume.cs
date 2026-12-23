using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Controls an original scene-linear grayscale demonstration, neutral by default.</summary>
[Serializable, VolumeComponentMenu("Post Authoring/Grayscale")]
[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
public sealed class PostAuthoringVolume : VolumeComponent, IPostProcessComponent
{
    /// <summary>Blend from original color to grayscale.</summary>
    [SerializeField, Tooltip("Blend from original color to grayscale.")]
    private ClampedFloatParameter blend = new ClampedFloatParameter(0f, 0f, 1f);

    /// <summary>Gets the blend parameter exposed to Volume interpolation.</summary>
    public ClampedFloatParameter Blend => blend;

    /// <summary>Determines whether the component contributes a visible effect.</summary>
    public bool IsActive() => active && blend.value > 0f;
}
