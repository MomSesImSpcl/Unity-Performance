# Lighting and shadow performance: research

Working material behind [knowledge/lighting](../../knowledge/lighting/INDEX.md) for Unity 6000.7.1f1, URP and Core RP 17.7.0. Skills and hooks never load this folder.

- [measurements.md](measurements.md): what was measured, on which PC, and how.
- [findings.md](findings.md): facts read in the installed URP source, with file and line.
- [repositories.md](repositories.md): outside code that was studied, pinned to a commit.
- [custom-renderers.md](custom-renderers.md): notes for people who write their own renderer; general knowledge, not tested in Unity.
- [coverage.md](coverage.md): which page answers which question, and what no page answers.

## Sources: read and not read

The brief named 82 sources. **26 were read, always only the parts that matter here. 56 were not read.**

**Read**

- Unity 6.7 manual: shadow optimization, shadow resolution, Screen Space Shadows, light limits, rendering path comparison, Forward and Forward+, Surface Cache GI (introduction, tuning, custom shaders), APV options and runtime lighting changes, reflection probe performance and advanced features, Compute Light Baker, 2D Light Batching Debugger, 2D profiler module, 2D light and shadow materials.
- Shadow maps: Microsoft on cascades and on shadow depth maps; two articles of The Danger Zone (MJP); GPU Gems on antialiasing and on summed-area variance shadow maps; the PCSS integration paper; the clustered shading preprint.
- Beyond the brief: parallel-split shadow maps (GPU Gems 3), moment shadow mapping (page and supplement; the main PDF could not be extracted), sample distribution shadow maps (abstract), Filament's document, the ReSTIR abstract.

**Not read**

| Area | Not read |
| --- | --- |
| Unity manual | shadow troubleshooting, general shadow performance, cascade performance, URP Asset and global settings reference, general URP optimization, Rendering Debugger, Render Graph optimization, Surface Cache troubleshooting, APV usage, 2D light properties. The review later used some of them offline to check single facts |
| This repository | three links to it and to two of its branches (the branches were looked at locally) |
| Unity source on GitHub | all 11 links; the installed package was read instead. No HDRP file was read |
| Shadows | omnidirectional shadow maps, perspective shadow maps, AMD ShadowFX, terrain shadow optimization, three Catlike Coding tutorials, the start page of MJP's shadow project (selected files were read) |
| Many lights | a publication page of Chalmers, LearnOpenGL deferred shading, and the start pages of WickedEngine, Filament and RTXDI (selected files were read: [repositories](repositories.md)) |
| GI and reflections | PBR Book, FidelityFX SDK, CACAO, SSSR, Real-Time Rendering, the Advances courses, and the start pages of RTXGI and XeGTAO (selected files were read) |
| **Mobile and hardware** | **all nine**: Arm (2), Android GPU Inspector, Apple Metal (2), GPUOpen, Nsight, RenderDoc, PIX |

So nothing in these pages about phones, tile-based GPUs, XR, bandwidth or power is backed by a vendor source or by a measurement. Irregular Z-buffers, ray-traced shadows, voxel GI, MatCap, rim light and impostors have no source either; those lines are general knowledge.
