# Bridge a custom Volume to a Render Graph pass

Unity 6.7 / URP 17.7. Use the [original Volume, feature and shader example](../../research/post-processing-authoring/validation/README.md) with [fullscreen HLSL](fullscreen-hlsl.md). The example deliberately supports one **final Base Game camera**, before post; camera stacks/Scene View/HDR-output-after-post need separate ownership policy.

1. Define a serializable VolumeComponent implementing IPostProcessComponent and SupportedOnRenderPipeline for URP. A private SerializeField ClampedFloatParameter `_blend`-like field can be discovered by core 17.7 reflection; expose a read-only parameter property. Default **0**, and IsActive checks active plus visible strength.
2. ScriptableRendererFeature serializes a Shader reference, owns an engine Material and reuses a ScriptableRenderPass. Create is idempotent when called repeatedly; Dispose is null-safe and destroys only owned resources. Use Editor asset generation/SerializedObject to configure it without relying on Shader.Find.
3. AddRenderPasses filters camera policy/post toggle and reads the **effective current-camera Volume stack**. Return before EnqueuePass when absent/inactive. Capture values once; the GPU pass must not query a later camera's live stack.
4. Pass requests a sampleable intermediate, not ConfigureInput(Color) for a current-color read. In RecordRenderGraph get UniversalResourceData; use activeColorTexture, reject unsampleable backbuffer, create a compatible non-depth/single-sample destination, record declared source-read/destination-write blit and hand destination to cameraColor. [Existing pass contract](../post-processing/custom-postfx-render-graph.md).
5. Bind scalar parameters through the pass/property block and preserve their lifetime until execution. The sample schedules one pass per camera graph. For multiple different blits in one graph use distinct property blocks/pass-data snapshots; mutating one shared material between record calls changes both deferred draws. Do not hide texture dependencies inside an MPB.

Unity's **Create > Scripting > URP Post-process Volume Scripts** template is useful reference, but its source default intensity 1 and null-unsafe Dispose need review; neutral-by-default examples should use 0. The official page's condensed conditional/property snippet is malformed/misleading; retain explicit null/inactive early returns and supported binding, rather than copying it verbatim.

For multipass blur, use separate transient textures with explicit dependencies. For histories, own/import persistent resources per camera and reset them. [Temporal](temporal-history.md), [compute](compute.md). Base-only processing does not include subsequent Overlay UI; final stack composition must be designed, not inferred from a filter boolean.

Verify actual neutral/active/restore output, repeated Create, missing material, camera filtering, Player inclusion and [reported native scope](validation.md). Source compatibility is not production acceptance.

Sources: installed 17.7 templates/RenderGraphUtilsBlit; [6.7 Volume support](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/with-volume).
