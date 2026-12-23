# Start here: from the request to a finished shader

Unity 6.7 / URP. Open first for every request that creates or restyles a shader. For cost and frame rate: [GPU topics](../shaders/INDEX.md).

**Open few topics**: one recipe, the one or two techniques it links, one host topic, [look values](look-values.md). About five files. In a test, opening 24 to 35 topics did not give better pictures; spend the effort on rendering and correcting.

**1. What is it drawn on?**

| Host | Topic | Copy |
| --- | --- | --- |
| 3D object | [recipe](../shader-recipes/INDEX.md) is enough | `UrpLit`, `UrpUnlit` or `UrpToon` |
| Sprite, Tilemap | [sprites](sprites-atlases.md) | `UrpSprite` |
| Image or RawImage on a Canvas | [Canvas](ui-canvas.md) | `UguiEffect` |
| UI Toolkit element | [UI Toolkit](ui-toolkit.md) | graph only |
| Particle, trail | [particles](particles-vfx.md) | `UrpParticle` |
| Whole screen | [full screen](fullscreen.md) | `UrpFullscreen` |
| Texture computed over time | [compute](compute.md) | snippet there |

Not stated? Look at the scene, the prefab or the existing shaders. Pipeline unclear: [pipelines](pipelines.md).

**2. Does Unity already have it?** Volume overrides (bloom, grading, vignette), URP/Lit with textures, URP Particles/Unlit, Decal Projector, TextMeshPro outline and glow, USS `box-shadow` and `backdrop-filter`. Then set that up instead of writing a shader.

**3. Graph or code?** The user names one, or the project has only one kind: take that. Otherwise code, because you can write, compile and check it completely. A graph when artists will change it: copy a graph template and put the math into one [HLSL node](subgraphs-functions.md). [Graph](shader-graph.md), [ShaderLab](shaderlab.md).

**4. Plan the look in three lines**: subject, one eye-catcher, what stays quiet. Then choose one or two recipes. Several effects together: [composition](composition.md).

**5. Build.** Copy the [template](templates.md), replace its effect function, keep its passes and properties. Give every property a label with unit and a default that already looks good. Two or three layers first.

**6. Render, look, fix**: [how](validation.md). Two or three rounds; compiling says nothing about the look.

**7. Connect it**: material asset, component or script that sets size, progress or tilt: [runtime control](runtime-control.md).

**8. Report**: files, where to put them, project settings that must be on (Depth Texture, Opaque Texture, HDR, Renderer Feature), the three properties to play with first, and what nobody has looked at yet.

**Common mistakes**
- Effect at full strength over the subject or the text. Over the subject 0.15 to 0.25, over text 0.
- Own shader without DepthOnly and DepthNormals pass: invisible when Depth Priming is on. The templates have them.
- UI colors above 1: they do not fade.
- `_Time` inside a one-shot effect: use a 0 to 1 property that a script drives.
- Pattern in raw UV on a sprite from an atlas or on a stretched panel.
- A physical simulation for a stylized request, or five noise layers where one drawn shape is enough.

Wrong result: [surface](troubleshoot-surface.md), [integration](troubleshoot-integration.md).

Sources: render comparisons of shaders in Unity 6000.7.1f1 with URP; Shader Graph and URP 17.7 packages.
