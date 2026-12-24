# Bloom and lens flares

Unity 6.7 / URP 17.7. Values per look and why lights look gray: [glow recipe](../post-processing-recipes/cinema-glow.md). Speed: [bloom cost](../post-processing/bloom.md).

**Bloom shows light that is already there.** No glow? In this order: HDR on in the URP Asset; something brighter than the threshold (emission 2 or more); Intensity above 0 and ticked; Post Processing on at the camera. Bloom does not light walls: add a real light.

| Control | Meaning | Start |
| --- | --- | --- |
| Threshold | from which brightness (as seen, sRGB) | 1; 0.3 for haze; without HDR below 0.9 |
| Intensity | strength, no upper limit although the manual says 1 | 0.4; 0.8 to 1 fantasy, neon |
| Scatter | how far | 0.7; 0.5 crisp, 0.85 fog |
| Tint | color of the glow, its brightness is ignored | color of the main light source |
| Clamp | cuts single extreme pixels that flicker | 65472; 20 to 50 against sparkling |
| High Quality Filtering | smoother, no blocky glow of small lights | on for PC and console |
| Filter | Gaussian; the others spread differently | keep Gaussian; tune Scatter again after a change |
| Lens Dirt | texture that appears in the glow | 1.5 to 4 with a dirt texture |

- Post Exposure and grading come later and do not change what glows.
- Flicker of tiny bright points in motion: Clamp down, High Quality Filtering on, or fewer specular sparkles.
- UI glows: draw it with an Overlay canvas or camera.
- One object only: emission for it above the threshold, everything else below. A mask or an extra pass is needed only if other things must stay equally bright without glow.

**Lens flares, two kinds**

| | Lens Flare (SRP) | Screen Space Lens Flare |
| --- | --- | --- |
| What | designed flare on one light: component plus data asset | made from everything bright in the picture |
| For | sun, headlight, magic orb | streaks and ghosts for many lights |
| Set-up | [steps](../authoring/post-processing-grading.md) | Volume override, Intensity above 0 |

- **Streaks Intensity is 0** at the start: raise it for anamorphic streaks.
- Its strength is multiplied by the Bloom intensity: with Bloom 0.3 a flare of 1 arrives as 0.3. With Bloom at 0 it still runs, and then also shows a glow nobody asked for.
- Both kinds can be switched off in the URP Asset (Post-processing > Lens flare check boxes): look there if nothing appears.
- A flare that shines through walls: Occlusion on in the component, with a radius of the lamp's size.

A flare says "camera". Good for racing, cutscenes and science fiction, odd in first person.

Sources: URP 17.7 `Bloom.shader`, `PostProcess.cs`, `ScreenSpaceLensFlare.cs`, `LensFlareScreenSpaceCommon.hlsl`.
