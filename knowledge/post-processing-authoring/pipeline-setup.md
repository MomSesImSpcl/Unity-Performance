# Select and enable the correct post-processing path

Unity 6.7. Verify Graphics/Quality pipeline assets, installed package versions, camera's active renderer and intended output. A matching shader name is not pipeline integration.

| Pipeline | Setup / boundaries |
| --- | --- |
| URP Universal Renderer | Enable camera Post Processing and renderer post support; add Volume on a layer in the camera Volume Mask; assign profile and tick changed properties. Built-ins use URP overrides |
| URP 2D Renderer | Same Volume concepts, different renderer/data availability. Verify features in the actual 2D path; [orthographic guidance](2d-orthographic.md) |
| HDRP | HDRP Volumes, Frame Settings and matching override/custom-post-process types; custom component registration and injection list are HDRP-specific |
| Built-In | Supported Post Processing Stack v2/package or OnRenderImage image-effect path; do not copy that callback/GrabPass host into URP |
| Custom SRP | Own camera color/depth/normal/motion/history and output transforms; Catlike techniques are a design reference, not a drop-in URP feature |

URP setup: global Volume for the base look; override properties explicitly; local volumes for environmental proximity; dedicated feedback Volume for gameplay. Project default and active-quality URP profile form the baseline below scene volumes. [Volume blending](volumes.md).

**Color pipeline:** Linear project working space for lighting; HDR render targets hold values above 1; HDR output is a separate display/presentation capability. Choose grading mode/tonemapper before tuning palettes. A custom pre-post pass works on scene/HDR data; after-post data depends on SDR/HDR output configuration. [Color science](color-science.md), [tone/exposure](tone-exposure.md).

**Custom route:** Fullscreen Shader Graph + Full Screen Pass for a small image effect; Volume-controlled ScriptableRendererFeature for per-camera activation/state; Render Graph for explicit resource dependencies/multipass. [Graph](fullscreen-graph.md), [renderer/Volume](renderer-volume.md). Preserve source alpha if the destination needs it.

Request only inputs actually sampled. Fetch Color Buffer binds current active color to `_BlitTexture`; Requirements Color produces **opaque-only** texture, a different image. Depth/normal/motion have separate availability/cost/transparent limitations. [Inputs](masks-inputs.md).

Check one visible override (e.g. grayscale saturation) before adding custom code. If nothing changes inspect camera toggle, renderer, layer mask, trigger, profile, overrideState and priority. A Scene View preview does not establish Player inclusion or camera-stack ownership. [Troubleshooting](troubleshoot-setup.md), [existing platform limits](../post-processing/postfx-platforms.md).

Sources: [6.7 setup](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/add-post-processing), [Full Screen Pass](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass).
