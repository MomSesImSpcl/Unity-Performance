# Choose a particle or VFX implementation

Open when: designing an effect. Target Unity 6.7. Inspect the project's pipeline, locked package versions, renderer, graphics APIs, art style, camera distance and simultaneous effects first. Use existing assets and packages before introducing another system.

| Need | Starting choice and limitation |
| --- | --- |
| Gameplay-readable particles, physics, modest effects, broad targets | Built-in Particle System; CPU simulation, pipeline-specific materials |
| Layered fire, impacts, weather | Several synchronized Particle Systems; separate layers by lifetime, blend and motion |
| Dense GPU fields, morphs, strips | VFX Graph 17.7; compute-capable URP/HDRP configuration, verify target support; no Built-in RP |
| Beam between endpoints | Line Renderer or ribbon mesh plus endpoint particles; update endpoints independently |
| Weapon sweep | Trail Renderer or sampled ribbon; particles for impact accents |
| Waterfall, shield, slash, shockwave | Mesh + shader, particles for spray/debris; a particle cloud need not represent a continuous surface |
| Pixel animation | Sprite/flipbook; explicit animation cadence, sorting and pixel density |
| Ground marks | Pipeline-compatible decals or surface mesh; avoid overlapping transparent cards |
| UI collection | Pooled UI Images for a few exact trajectories; for dense decoration a ParticleSystem on a Screen Space - Camera canvas; an adapter where particles need masks or sort between elements ([measured](../coding/ugui-effects.md#particles-between-ui-elements)) |
| Full-view warp | Full-screen shader; requires pipeline integration, avoid geometry-sized particle substitutes |
| Custom compute | Only when existing systems cannot supply required data/motion; own buffers, dispatch, bounds and platform fallback |

Shuriken uses no VFX Graph package. Shader Graph and VFX Graph versions must match the installed render-pipeline family (17.7 for the inspected 6000.7 staging source); use the project's lockfile as authority. Compute support alone does not establish support for every VFX output or mobile graphics API.

Make a grey silhouette and timing blockout; verify it at gameplay distance before expensive assets. [Composition](composition.md), [quality](quality.md), [existing system costs](../vfx/particles-vfx.md).

Sources: [Unity system comparison](https://docs.unity3d.com/6000.7/Documentation/Manual/ChoosingYourParticleSystem.html), [VFX Graph 17.7](https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.7/manual/index.html).
