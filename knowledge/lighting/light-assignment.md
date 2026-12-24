# Light assignment, limits and overlap

Unity 6.7 / URP 17.7. Apply when CPU light setup or GPU light loops grow. [Path selection](rendering-path-selection.md) separates their costs.

URP Forward+ uses CPU jobs in ForwardLights: light/probe depth ranges, Z bins, tile ranges and tile-mask expansion. Perspective depth uses logarithmic bins; orthographic uses linear bins. It completes and uploads lists before shading. It is not a GPU depth-buffer light-list builder. Inspect `Inl_Forward+ Setup`, `Inl_Forward+ Complete`, `Inl_Forward+ Upload` and `Inl_Setup Light Constants` (a `ProfilerRecorder` needs the `Inl_`); a completion wait can include unfinished jobs and contention, not just the wait instruction.

Bound light ranges/cones to useful surfaces, remove invisible lights through a conservative world/room query, and cap expensive shadow lights independently. A smaller radius reduces spatial overlap and often shadow-caster coverage; it also changes falloff, specular and fog cues. Rendering Layers can reject evaluation on receivers, but aren't a replacement for conservative visibility/culling. GameObject layers/culling masks and Rendering Layers have different roles.

The Forward per-object cap is distinct from camera limits. Installed `maxVisibleAdditionalLights` selects 16 on low-end GLES, 32 on mobile/OpenGL Core/GLES/WebGPU, 256 on other desktop/console configurations. In clustered paths the main light counts inside that limit. To change it, embed the package `com.unity.render-pipelines.universal-config`. Do not promise unlimited camera lights because a path removes the per-object limit. Inspect actual compiled configuration before raising caps; buffers, variants, uploads and worst-case lists grow.

For multiple cameras, account for visibility/list setup and shadows for each actual view; portal, minimap, reflection and XR views can multiply work. Keep main-thread selection data cached; update dirty movers or bounded cells instead of scanning the whole world per light. Do not use camera occlusion of a light's source as proof its illumination is invisible.

Verify equal visible count with Lighting Complexity and a GPU capture; sweep count *and* range/overlap. Record CPU jobs, upload and GPU lighting separately. More lights with disjoint coverage cost less than fewer wide ones: 225 lights of 8 m took 1.7 ms, 64 of 30 m took 4.1 ms ([conditions](../../research/lighting-shadow-performance/measurements.md)). Every pixel also shades each extra **directional** light. [Scheduling](many-lights.md), [own light loop and keywords](../shader-authoring/custom-lighting.md).

Sources: installed ForwardLights.cs, UniversalRenderPipeline.cs; [findings](../../research/lighting-shadow-performance/findings.md), [limits](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/light-limits-in-urp).
