# Lighting and shadow measurements

Unity 6000.7.1f1, URP 17.7.0, D3D12, i7-5930K, GTX 1080 Ti, Windows 10, December 2026. **One desktop PC.** Nothing was measured on a phone, on XR, on another graphics API or on a newer GPU. The scenes and test code are not kept in the repository.

Timing: `FrameTimingManager` in a visible player window with VSync off, medians over a fixed camera path, each case in its own process, rounds in reversed order. All timed blocks waited until the CPU load of the PC was below 30 %.

## Single settings

Development player, CoreCLR, 3840×2160, two rounds. GPU time unless noted. CPU times scatter by up to 30 %.

| Setting | Result |
| --- | --- |
| 8 point lights with shadows | +0.5 ms GPU, about +2.7 ms frame, 742 shadow draws |
| 8 spot lights with shadows | +0.13 ms GPU, about +0.45 ms frame, 72 shadow draws |
| Soft shadows Low / Medium / High over hard | +0.09 / +0.16 / +0.22 ms |
| 1 → 4 cascades | +0.13 ms, casters 369 → 719 |
| Max Distance 200 / 80 / 30 m | 0.89 / 0.80 / 0.69 ms, casters 1,184 / 719 / 123 |
| Main shadow map 1024 → 8192 | +0.08 ms |
| Screen Space Shadows feature | 0.24 ms slower |
| Forward+, 64 lights | 0.87 ms at 8 m range, 4.1 ms at 30 m |
| Forward+, 225 lights at 8 m | 1.66 ms |
| No lights: Forward / Forward+ / Deferred / Deferred+ | 0.55 / 0.57 / 0.61 / 0.91 ms |
| 64 lights at 30 m: Forward+ / Deferred / Deferred+ | 4.1 / 10.0 / 3.2 ms |
| `Light.layerShadowCullDistances` 40 m on small props (forest) | casters 14,439 → 7,186, picture unchanged; the time saved was lost in the noise |
| Additional Lights **Disabled** in Forward+ | all additional lights gone |
| Additional Lights **Per Vertex** in Forward+ | lights stay, their shadows are gone |

## Whole scenes

Release players, 1920×1080, three rounds. The solutions were written by six agents, one per scene and side: "with" had this branch's pages before their correction, "without" had not. One try each, so this is a hint and no proof.

IL2CPP Master, frame time in ms:

| Scene | Before | With | Without |
| --- | --- | --- | --- |
| Hall: 40 point-light torches with shadows, moving people | 7.38 | 3.01 | 2.88 |
| Market: lamp shadows that did not fit the atlas | 3.80 | 3.60 | 3.06 |
| Forest: 13,700 objects in the sun's shadow | 5.19 | 4.38 | 4.00 |

- **Hall**: both sides drew the static shadows once and redrew only the people (267 and 533 lines of C# plus a shader). Two judges who did not know the origin saw no difference between the first picture and the original; the second was slightly blurrier at one of four moments.
- **Market**: both fixed the broken shadows and merged casters per cell of 8 and 16 m: all draws 1,287 → 546 and 260, casters 972 → 233 and 179.
- **Forest**: both built their own simpler casters and switched LOD Cross Fade on. GPU time rose from 2.9 to 4.2 and 3.7 ms. Which of the two costs the time was not isolated.

## Forest with settings only

CoreCLR Release player, three rounds, medians. Shadow draws: `Shadow Casters Count`.

| Case | Frame | GPU | Shadow draws |
| --- | --- | --- | --- |
| before | 6.06 ms | 2.92 ms | 14,771 |
| GPU Resident Drawer | 3.75 | 3.53 | 220 |
| and Small-Mesh Screen-Percentage 1 / 1.5 / 2 / 3 % for cascades 1 to 4 | 3.36 | 3.12 | 213 |
| solution "with" (248 lines) | 4.45 | 4.17 | 484 |
| solution "without" (216 lines) | 3.97 | 3.76 | 436 |

The settings did not change the picture at four compared moments (mean difference 0.00). A repeat on IL2CPP ran while other work disturbed the PC (the unchanged scene took 8.86 instead of 5.19 ms); it showed the same order.

## Not measured

Mobile, XR, tile-based GPUs, Metal, Vulkan, consoles; power and heat; 2D lights; reflection probe updates; APV streaming and scenario changes; lightmap memory in a player; bake times; alpha-tested and skinned casters. Memory figures in the pages that say "calculated" are arithmetic from source, not measurements. The first version of this research started its player hidden, so nothing was drawn and no GPU time came out: run timed players in a visible window.
