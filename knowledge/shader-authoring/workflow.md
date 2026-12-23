# Design a shader from a visual request

Unity 6.7 / graphics packages 17.7. Open when creating a look, rather than diagnosing GPU cost. [Techniques](../shader-techniques/INDEX.md), [families](../shader-recipes/INDEX.md).

1. Establish the renderer, target device/API, geometry, viewing distance and art direction. Identify the visual cues: silhouette, surface detail, light response, transparency, motion and interaction. A gold surface needs reflected surroundings; emission alone will not illuminate nearby objects.
2. Decompose the look into layers. For a legendary card: artwork → depth/parallax → foil mask/rainbow → border sweep → dissolve → separate readable text. Give each layer a coordinate space, mask, blend operation and artistic controls. [Composition](composition.md).
3. Choose the [pipeline/target](pipelines.md). Use Lit for ordinary light response, Unlit for authored colors, Sprite targets for 2D lighting, Canvas/UI Toolkit targets for their respective UI systems, and Fullscreen for camera-wide image processing. Compute generates data; it still needs a rendering consumer.
4. Build a minimal material with debug outputs for UV, mask, normal and depth. Establish a correct silhouette and timing at gameplay size before adding detailed noise. Expose a small set of useful controls with units, ranges and neutral defaults.
5. Add techniques one at a time. Reuse a Sub Graph or an HLSL function for shared math, with explicit inputs/outputs. Keep texture import conventions and required passes beside the implementation.
6. Exercise extremes: zero effect, full effect, black/white masks, absent texture, grazing view, non-uniform scale, pause/replay and the actual UI/atlas/camera path. Import, compile, render and inspect; then check a Player and the intended device. [Validation](validation.md).

Graph and handwritten HLSL can share the same equations. Select either by the target's supported features, maintainability and artist workflow. Exact Graph asset serialization is version-specific; [Editor generation](editor-assets.md) uses supported asset workflows.

Document an approximation honestly: a view-driven foil is an artistic cue; a physically motivated thin-film model additionally needs wavelength/thickness/IOR assumptions. Keep suggested settings separate from measured or source-extracted values.

Engineering context: [existing GPU ladder](../shaders/gpu-optimization-ladder.md). Shader creation does not require opening the whole optimization library.

Sources: [Shader Graph 17.7](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/index.html), [Production Ready samples](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-Production-Ready.html).
