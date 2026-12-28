---
name: unity-authoring
description: Unity content and editor-workflow how-to. Use when the task is to create or set up content or editor tooling rather than gameplay code — animations and the Animator, Timeline, Cinemachine, Shader Graph and shaders, materials, decals, lighting, lightmaps and probes, post-processing and color grading, particles and VFX Graph (fire, explosions, weather, healing auras, portals, lightning, card reveals and UI coin effects), 2D sprites, tilemaps and 2D lights, XR setup, level design and blockout, ProBuilder, Splines, Terrain, NavMesh for NPCs, Input System and game feel, custom inspectors and editor windows, Presets, AssetPostprocessor, prefab variants and Build Profiles. Also use when the user asks for one of the on-demand guides (Git setup for Unity, project settings review, choosing netcode, script templates).
---

# unity-authoring

Practical how-to for content and editor work. Read [the authoring index](../../knowledge/authoring/INDEX.md) and open only the topic for the area the task touches; never load the whole folder. Each topic links the performance rules that apply to that area (animation, rendering-engine, ui, unity-api): follow those too, they are binding.

## Choose the task

- **Anything the player does, sees, hears or feels** (also when the request does not mention feedback): decide its feedback with [game feel](../../knowledge/game-feel/INDEX.md) before you build it, besides the page of the area below. Adding nothing can be right.
- **Creating or changing content in one area** (an animation, a shader, the lighting, an effect, a level blockout, NPC navigation, input actions, an editor tool): open that area's authoring topic and its linked performance topics, then do the work. When the work includes C#, the [core write rules](../../rules/unity-csharp-core.md) apply as for any code.
- **Lighting a scene** (time of day, weather, rooms, 2D, wrong shadows): take a [lighting recipe](../../knowledge/lighting-recipes/INDEX.md).
- **Creating a look or a screen effect** (mood, color grading, glow, blur, damage, transitions): take a [recipe](../../knowledge/post-processing-recipes/INDEX.md), or go [from a wish to values](../../knowledge/post-processing-authoring/look-from-a-wish.md); own shaders: [post-processing creation](../../knowledge/post-processing-authoring/INDEX.md). Light and looks: render, look, correct, then done.
- **Creating a shader/material effect:** use the [shader creation index](../../knowledge/shader-authoring/INDEX.md), then one [recipe family](../../knowledge/shader-recipes/INDEX.md) and only its required techniques. Establish renderer/host, spaces, assets, passes and property units; reconstruct Graph connections or HLSL from the shared template. Label artistic starts and compile/visual/device evidence separately. Generalize across genres/art styles; use existing shader/GPU topics for performance.
- **A guide the user asked for** (set up Git for this Unity project, review the project settings, choose netcode, add script templates): read [the guides index](../../knowledge/guides/INDEX.md), open only that guide, inspect the project, list what is missing with its trade-off, and change things only after the user agrees to anything hard to undo. Guides are never opened unless the user asks for one.

Choices that belong to the project owner (art direction, target platforms, netcode, which packages to add) are presented as options with trade-offs, not decided by the agent. Suggest packages that would help; add one only after the user says yes.

Particles and VFX: open only the pages the effect needs: the matching [recipe](../../knowledge/particle-recipes/INDEX.md), [techniques](../../knowledge/particle-techniques/INDEX.md) without a recipe, and [authoring](../../knowledge/particle-authoring/INDEX.md) for modules, materials or troubleshooting. Recipe values are starting points; the linked performance rules remain binding. Render and look before calling it done ([render check](../../knowledge/particle-authoring/render-check.md)). Match the project's pipeline, locked packages, art style and target devices.

Related skills: code-standards covers C# conventions and design; unity-performance covers bottlenecks and optimization; csharp-zero-gc covers allocation-free plans. Load a sibling only when that distinct workflow is needed.
