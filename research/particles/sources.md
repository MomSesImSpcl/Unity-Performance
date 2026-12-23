# Particle sources and extraction limits

Inspected on 2026-12-22/23. [Machine-readable inventory](source-inventory.json) keeps all 126 unique URLs from the brief plus 109 discovered/version-specific locators. Counts describe URL entries, including version comparisons and alternate transports, not 235 independent tutorials.

Status: **119 entries with relevant sections inspected**, 65 discovery catalogs, 18 partial pages, 6 access-blocked entries, 20 superseded/duplicate locators, 6 unavailable paths and 1 tree-only sample. Every original locator is triaged; catalogs remain discovery aids, not implementation evidence. A successful HTTP response alone is not extraction evidence. The 34 additional inspected entries include specific written lessons and scoped sample files, not complete sites/projects. This is a broad authoring expansion, not exhaustive recursive research.

## Official documentation

All 24 Shuriken module references (including Renderer), Force Fields and vertex streams were consulted for property behavior/interactions. Cached 6.7/6.6 property text matched for 23 original module URL pairs after normalizing the version heading; Inherit Velocity was resolved separately as `PartSysInheritVelocity.html` after two obsolete names returned 404. API compilation against both editor versions supports the documented setup subset; it does not prove all renderer/platform behavior is identical.

Unity C# reference tag **6000.7.1f1**, revision `ad217d703412b7fc341f2eba4d91c89ccfc923e2`: ParticleSystemModules bindings establish API declarations and overloads, not native simulation semantics. Reference-only license; no engine implementation is redistributed.

Graphics **6000.7/staging**, revision `6de268e9fa9bf600de3ffa992d780c231f32915e`: `Packages/com.unity.visualeffectgraph/package.json` identifies **17.7.0** and matching Shader Graph/Core dependencies. Package documentation consulted: requirements, getting started, samples, Main Camera, camera-buffer sample/load operators. URP support is a platform subset, linear-only, with compute/SSBO requirements and no OpenGL ES. Main Camera buffers require SRP integration; HDRP is officially documented.

Original text is rewritten as facts/guidance; Unity documentation and source licenses do not become MIT by being publicly accessible. Links in knowledge topics point to the relevant official pages; this inventory preserves retrieval/version context.

## Written artistic and implementation references

- VFX Apprentice timing and style-guide articles: block timing before detail, impulse/rhythm, shape/value hierarchy, controlled palette. Project-specific stylistic choices are guidance, not universal rules.
- Daniel Ilett rain (2020), portal (2020), bomb (2022): combined surface shader + secondary particles, inward motion, layered shader/graph explosions. Older node names/packages/counts are not promoted to 17.7 defaults. The rain article demonstrates a 3×3 ripple atlas; the portal's high particle counts/FPS are its hardware demonstration only.
- The Book of Shaders, Shapes: radial distance, masks and smooth thresholds translated into original Unity-compatible formulas. No GLSL tutorial block is copied.
- Real Time VFX waterfall and sword-slash discussions: written posts inspected (including Discourse JSON); limited technique discussion, not downloadable production presets. No configuration is invented from embedded videos.
- Unity Learn: followed public Markdown Creative Core lessons for exploration, environmental effects, bursts and VFX Graph. Read relevant written creation sections; old demonstrated performance/counts are not budgets. The older 2019.4/VFX 7.3.1 introduction is superseded for pipeline setup.
- Ronja: periodic lattice coordinates/positive modulo, octave periods, shader baking, screen projection and compute ownership. Catlike Coding value/Perlin noise: interpolation and continuity. Original guidance is rewritten; no tutorial implementation is copied.
- 80.lv Zelda/shapeshifting: smoothstep bands, UV-edge masks/erosion, particle-driven bulges and coordinated dissolve. Ship-damage news page lacks implementation detail. Legacy Shader Forge nodes are not modern API instructions.
- Glenn Murphy fire and Vionix rain: separate flame/smoke/glow, box rain/downward motion and collision-triggered splashes. Their demonstrated values depend on old scene scale/art; they are not new presets.
- SideFX Labs Flipbook Textures ROP: separate alpha, directional lighting, normal and motion passes; record baker/decoder contracts. Krita animation and Blender output docs supply optional image-sequence authoring routes.
- SimonSchreibt Divine Fire: normal-masked displacement, world projection and erosion; source Z-up must be translated to Unity coordinates. The texture talk and RiME locators supplied landing/embedded content only, not a fully inspected talk.
- Eight YouTube video locators: titles/metadata available, but all public caption responses were empty. No video frames/settings extracted. Medium, ArtStation and ShaderToy access was denied; no bypass attempted. Cyanilux guessed soft-particle URL remains 404. Catalogs and blocked sources supply no invented settings.

## Sample/source inspection

### ParticleFeatures_2018.3

Revision `5b597f3f9a536f50189e8045e0b85ec4abde6366`, project **2018.3.0b11**. Read `ParticleFeatures_2018.3_Project/Assets/EffectExamples/FireExplosionEffects/Prefabs/TorchEffect.prefab`, relevant material `.meta`/`.mat` files and `Textures/FlameRoundParticleSheet.tif.meta`.

Extracted facts, **not suggested new presets**: hierarchy names include Fire, FireEmbers and Light; three serialized ParticleSystem blocks have durations 2/5/3 s. Constant scalar lifetimes were 1.5 s and 3 s in two blocks; a third uses a two-curve mode, so its scalar alone is not its complete lifetime.

Renderer material GUID `d7f098ed9997e714193be5e86df013f4` resolves to FlameRoundYellowParticle; that material's texture GUID `408718fd5f763de42b12f849570ddf58` resolves to FlameRoundParticleSheet. Its importer records mipmaps on, sRGB on, Read/Write off and Alpha Is Transparency off. Ember material GUID `776677ab3818fb249adaca05f4e04545` resolves to EmbersParticle with a built-in texture reference. These old serialized values illustrate relationships, not modern recommended imports. No textures/prefabs were copied or opened in Unity. Repo-level license was not declared by metadata; asset `.meta` contains Store license markers, so no redistribution assumption is made.

### VisualEffectGraph-Samples

Revision `bcd800405c1b019654a0af3b4b8bd68fec590b4b`, project **6000.0.23f1**. Inspected `Assets/Samples/BonFire/VFX/BonFire.vfx`: distinct flame, smoke and ember labels support layered organization. Did not reconstruct every graph connection/texture or execute it. Unity Companion License; no sample assets redistributed.

### ParticleEffectForUGUI

Revision `d3d52f0ba9eff5e170cbea967154709965d1d61e`, version **4.15.1**. Inspected `Runtime/UIParticleRenderer.cs`: MaskableGraphic, ParticleSystemRenderer BakeMesh/BakeTrailsMesh and CanvasRenderer.SetMesh establish an explicit Canvas bridge. MIT license inspected. The disposable URP2D project references this pinned local package with bundled uGUI **2.7.0**; the plugin repository gains no package dependency or copied adapter implementation. [Player scope and pixels](followup-validation.md).

### BasicFire

Revision `c23cc5ba43a5f1c80228d1bd5246400423ce3038`: read scene/material text inside the unitypackage without importing its art. Scene names include `PS_Fire_glow`, `PS_Fire_alpha`, `PS_Fire_add`, `PS_Fire_sparks`; serialized systems have duration 5 and world simulation. These are provenance observations, not recommended 6.7 presets or visual verification. No redistribution license is assumed.

### Additional scoped sample studies

- [HDRP Shuriken library](https://github.com/Far-From-Here-studio/HDRP-ShurikenVFX-Library), revision `242e48fc7f21ed00fe0756be5148d26a8a33bff6`, MIT, project 6000.0.15f1: `TinyFlames.prefab` only, duration 10/local simulation, material GUID `2a24b896dbe48144ab8d4a90468ad00e`. No whole-library/runtime acceptance.
- [VFX Essentials](https://github.com/Kodrin/VFX-Essentials), revision `6d109665897bcba4bb803e10bd6f011d9114f902`, MIT, 2021.1.4f1: `GraphEventSample.cs`, `TextureBuffer.cs`, `ParticleBoids.cs`. Buffer-to-position-texture-to-graph data flow and disposal are useful; fixed dispatch assumptions require ceil division/index guards and current API review.
- [KvantSpray](https://github.com/keijiro/KvantSpray), revision `f103f8cbe0bde0337d098abbcb12ead576a7d823`: `BulkMesh.cs`/`Spray.cs` use repeated geometry and ping-pong state textures. This legacy architecture is a source study, not a recommendation over current VFX Graph.
- [ZeroDark 2D effects](https://github.com/ZeroDark-0/2D_Effects_Using_Particle_Systems), revision `06cc8466f8441f028c74ca81b34ab77e8135f33f`, project 6000.2.10f1: fetched actual public LFS prefab text (237602 bytes), not merely its pointer. Names `FX_slash_01`/`glow`, duration 1/world simulation; no art imported.
- [ParticleShowcase](https://github.com/Yrtna/ParticleShowcase_unity), revision `7d8a44cb4aedac8c6982d3eaa355d1745cae0ef1`, project 2020.1.4f1: tree/version only; EffectExamples overlap the earlier sample. No independent new settings counted.

## Verification classification

Recipe numbers: original suggestions with scale/camera/duration assumptions. Equations: explicitly derived. Source-extracted asset values: confined to the scoped notes above. Tutorial-demonstrated values: named/versioned. The original follow-up fixtures test representative mechanisms, not production art or every recipe feature; **visually verified production presets: zero**. See [follow-up validation](followup-validation.md), [coverage](coverage.md), [initial Editor probe](editor-probe.md) and [API checks](api-checks.json).
