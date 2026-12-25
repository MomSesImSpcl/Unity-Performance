# Lighting and shadow measurements

Unity 6000.7.1f1, URP 17.7.0, D3D12, i7-5930K, GTX 1080 Ti, Windows 10, December 2026. **One desktop PC.** Nothing was measured on a phone, on XR, on another graphics API or on a newer GPU. The scenes and test code are not kept in the repository.

Timing: `FrameTimingManager` in a visible player window with VSync off, medians over a fixed camera path, each case in its own process, rounds in reversed order. When a frame waits for the CPU, the timer often returns GPU time 0 (Hall with URP's shadows: 54 to 81 of 239 frames). GPU times here leave those samples out; the figures of 2.23.0 counted them. All timed blocks waited until the CPU load of the PC was below 30 %.

## Single settings

Development player, CoreCLR, 1920×1080, two rounds. GPU time unless noted. CPU times scatter by up to 30 %.

| Setting | Result |
| --- | --- |
| 8 point lights with shadows | +0.8 ms GPU, +2.1 to 2.7 ms frame, 742 shadow draws |
| 8 spot lights with shadows | +0.1 ms GPU, +0.3 to 0.45 ms frame, 72 shadow draws |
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
- **Forest**: both built their own simpler casters and switched LOD Cross Fade on. GPU time rose from 3.1 to 4.2 and 3.8 ms. Which of the two costs the time was not isolated.

## Whole scenes, repeated with the corrected pages

Three new agents, one per scene, had only the task, the corrected pages, the Unity documentation and the source of URP. Same scenes and rules, one try each. **The pages contain results from these three scenes**, so this shows that agents apply the pages, not that the advice carries over to other games. All solutions, old and new, ran again side by side: Release players, 1920×1080, three rounds, medians. Frame time in ms, CoreCLR / IL2CPP Master:

| Scene | Before | Corrected pages | First version of the pages | Without pages |
| --- | --- | --- | --- | --- |
| Hall | 7.2 / 6.9 | 3.4 / 3.3 | 3.1 / 3.0 | 2.8 / 2.8 |
| Market | 3.1 / 3.2 | 2.9 / 3.1 | 3.1 / 3.2 | 3.1 / 3.0 |
| Forest | 5.5 / 6.4 | 2.3 / 2.4 | 4.5 / 4.5 | 4.2 / 3.8 |

Two new judges ranked the pictures without knowing their origin:

- **Hall**: "corrected" first for one judge, level with the original and "first version" for the other; "without" last for both. The faster solution "without" filters more softly, and URP uses 512 instead of 256 texels per shadow map near the end of the path, which "corrected" copies and pays for on the GPU (3.3 against 2.8 ms).
- **Market**: "corrected" and "first version" share the first place, then "without", a plain 8192 atlas, and the original with its broken shadows last. The three solutions and the original take the same time within the scatter of the rounds (up to 1.1 ms): the gain is the picture.
- **Forest**: no difference that a player would notice. "Corrected" switched the GPU Resident Drawer and small-mesh culling on first (3.1 ms with these two settings alone in the same rounds), then added Mesh LODs made at start-up (2.3 ms).

## Cached lamp shadows, the script in `templates/`

`CachedLampShadows.cs` against URP's own shadows in the Hall: 40 torches with High soft shadows, atlas 4096. Release players, three rounds, ms. 3840×2160 is Render Scale 2 in a window of 1920×1080.

Frame times come from a stopwatch in the player; a player without Frame Timing Stats gave the same (URP: median 7.1, mean 10.5, slowest 5 % from 25.5). GPU: median over the frames in which both cases have a value.

CoreCLR / IL2CPP:

| Case | Frame, median | Frame, mean | Slowest 5 % from | Main thread | GPU |
| --- | --- | --- | --- | --- | --- |
| 1920×1080, URP | 7.5 / 7.3 | 10.7 / 11.2 | 25.4 / 26.1 | 4.4 / 4.5 | 4.5 / 5.4 |
| script | 3.6 / 3.8 | 3.4 / 3.4 | 4.6 / 4.9 | 1.8 / 1.5 | 3.3 / 3.5 |
| script, Soft Quality Low | 2.6 / 2.6 | 2.6 / 2.4 | 3.7 / 3.3 | 1.8 / 1.3 | 2.2 / 2.3 |
| 3840×2160, URP | 12.4 / 13.5 | 13.3 / 13.7 | 25.4 / 26.4 | 4.3 / 4.3 | 10.7 / 11.8 |
| script | 10.5 / 11.0 | 9.6 / 10.2 | 13.6 / 14.5 | 1.5 / 1.6 | 9.8 / 10.5 |
| script, Soft Quality Low | 7.4 / 7.5 | 6.7 / 6.9 | 9.3 / 9.8 | 1.5 / 1.5 | 6.6 / 6.9 |

With URP's shadows short and long frames alternate (about 6 and 25 ms) while many lamps are in view. GPU time can include waiting for the CPU, so URP's value may read high.

One lamp that moves in every frame costs the script 0.5 to 1.2 ms. A frame with `Refresh()` and 40 lamps in view took 73 to 82 ms (CoreCLR) and 53 to 57 ms (IL2CPP). About 2.0 ms of the GPU time at 1920×1080 are the soft filter of the lamps, 0.4 the moving people (development player, single switches).

Pictures, script against URP, share of pixels that differ by more than 8 of 255 (CoreCLR; the first two rows in IL2CPP too, with the same result):

| Case | Differs |
| --- | --- |
| Hall, three moments with many lamps in view | up to 0.002 % |
| Hall, few lamps in view: URP uses 512 texels, the script 256 | 0.54 % |
| A lamp moved ten frames earlier (the move itself changes 14 %) | 0.000 % |
| A pillar moved ten frames earlier, with `Redraw` | 0.000 % |
| the same without `Redraw` | 5.9 % |
| Every third lamp switched on 35 frames earlier, few lamps in view | 0.54 %, as without the switch |
| Component disabled, then enabled again | 0 %, then as before |
| Spot lights; hard shadows; with a sun | 0.000 % |
| Static batching, against the script without it | 0.000 % |
| Atlas 2048, room for 10 of 40 lamps | the others lose their shadows, one warning |

GPU Resident Drawer, Forward, a second camera, a camera stack and alpha-clipped casters: 0.002 % or less with many lamps in view (CoreCLR). In a development player: Deferred+ up to 0.9 % (hard edges); Deferred without any lamp shadow.

## Forest with settings only

CoreCLR Release player, three rounds, medians. Shadow draws: `Shadow Casters Count`.

| Case | Frame | GPU | Shadow draws |
| --- | --- | --- | --- |
| before | 5.38 ms | 3.12 ms | 14,771 |
| GPU Resident Drawer | 3.73 | 3.52 | 220 |
| and Small-Mesh Screen-Percentage 1 / 1.5 / 2 / 3 % for cascades 1 to 4 | 3.34 | 3.13 | 213 |
| solution "with" (248 lines) | 4.48 | 4.24 | 484 |
| solution "without" (216 lines) | 4.02 | 3.82 | 436 |

The settings did not change the picture at four compared moments (mean difference 0.00). A repeat on IL2CPP ran while other work disturbed the PC (the unchanged scene took 8.86 instead of 5.19 ms); it showed the same order.

## Not measured

Mobile, XR, tile-based GPUs, Metal, Vulkan, consoles; power and heat; 2D lights; reflection probe updates; APV streaming and scenario changes; lightmap memory in a player; bake times; alpha-tested and skinned casters. Memory figures in the pages that say "calculated" are arithmetic from source, not measurements. The first version of this research started its player hidden, so nothing was drawn and no GPU time came out: run timed players in a visible window.
