# Shader creation: files, hosts, tools

Unity 6.7, URP first. Start with [the workflow](workflow.md) and open few topics: one [recipe](../shader-recipes/INDEX.md), its one or two [techniques](../shader-techniques/INDEX.md), one host. Speed: [GPU topics](../shaders/INDEX.md).

**Every request**
- [Workflow](workflow.md): start here, from request to result
- [Templates](templates.md): ready shaders and helper scripts to copy
- [Look values](look-values.md): brightness, pattern size, timing, metal colors
- [Render, look, fix](validation.md): make a picture; muddy, too white, flat, noisy

**Where it is drawn**
- [Canvas UI](ui-canvas.md): Image, button, bar, mask, fade
- [UI Toolkit](ui-toolkit.md): element material, USS filter, blurred panel
- [Sprites](sprites-atlases.md): 2D, tint, flip, atlas, 2D light
- [Particles, VFX Graph](particles-vfx.md): particle color, age, soft fade
- [Full screen](fullscreen.md): camera picture, Renderer Feature
- [Compute](compute.md): texture filled on the GPU, simulation
- [Pipelines](pipelines.md): URP, HDRP, Built-in, converting old shaders

**Writing it**
- [ShaderLab](shaderlab.md): file skeleton, properties, blend, stencil
- [URP HLSL](urp-hlsl.md): function names, textures, PBR call
- [Complete URP shader](unlit-template.md): missing shadow, depth, invisible object
- [Passes](passes.md): LightMode tags, prepass, motion vectors
- [Own lighting](custom-lighting.md): toon light, shadows, many lights
- [Coordinates](coordinates.md): pattern swims or stretches, directions
- [Shader Graph](shader-graph.md): settings, blocks, describing a graph
- [Sub Graphs, HLSL nodes](subgraphs-functions.md): Custom Function, own node
- [Several effects together](composition.md): layers, masks, protect the subject

**Material and script**
- [Material inputs](materials.md): metal, smoothness, URP/Lit from code
- [Drive from C#](runtime-control.md): play a dissolve, values per object
- [Material Inspector](shadergui.md): sliders, toggles, foldouts
- [Create assets by script](editor-assets.md): shader, graph, material files

**It is wrong**
- [Surface](troubleshoot-surface.md): magenta, black, white, seams, edges
- [Integration](troubleshoot-integration.md): build, UI, Forward+, phone, VR
