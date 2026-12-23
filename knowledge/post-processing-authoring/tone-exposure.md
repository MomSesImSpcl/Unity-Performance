# Brightness, tone mapper, HDR

Unity 6.7 / URP 17.7. The tone mapper turns the wide range of scene light into what a screen can show. Choose it first: changing it later changes every look.

| Mode (override Tonemapping) | Result | Take it for |
| --- | --- | --- |
| None (default) | everything above 1 is cut off hard | UI-like 2D with colors that must stay exact |
| Neutral | soft shoulder, colors stay close to the material; white objects turn slightly gray (1.0 shows as 0.63) | stylized, cartoon, cozy, bright games |
| ACES | dark, contrast-rich, colors shift: bright red to orange, blue to violet | realistic, war, horror, dark fantasy; add exposure +0.2 to +0.4 |
| AgX | bright saturated light fades softly to white | neon, fire, many strong colored lights; add saturation +10 to +20 |

AgX has Contrast (1.193) and Mid Grey (0.18) of its own. Neutral and AgX keep middle gray, so changing between them hardly moves the mid-tones; ACES darkens them.

**Two brightness controls with opposite signs**

| Control | Direction | Changes bloom | Needs |
| --- | --- | --- | --- |
| Color Adjustments > **Post Exposure** | +1 = twice as **bright** | no | nothing |
| **Exposure** override, Fixed Exposure | +1 = half as bright (**darker**) | yes | Use Exposure in Project Settings > Graphics > URP > Lighting; off in the templates; Unlit colors do not change |

For a look use Post Exposure in steps of 0.2. URP has no automatic exposure.

**Order when the picture is too dark or too bright**
1. Sun and ambient light: does the scene have light at all?
2. Post Exposure.
3. Contrast last: it turns around a mid gray, so +15 also makes the dark half darker.

**Eye adaptation by hand** (from a dark cave into the sun): local Volume in the cave with Post Exposure +0.8, Blend Distance 5 m at the exit. Or from code: `exposure += (target - exposure) * (1 - Mathf.Exp(-Time.deltaTime / tau))`, tau 0.4 s toward brighter surroundings, 1.5 s toward darker ones. Reset at camera cuts.

**Values above 1**: lights, sky and emission. They exist only with HDR on in the URP Asset. Emission strength decides how a lamp looks: [glow](../post-processing-recipes/cinema-glow.md).

**HDR screens** (HDR display output): paper white and peak brightness belong to the Tonemapping override and the screen, not to the look. A PNG or an SDR monitor cannot show whether it is right. Own passes after post need extra care there: [output rules](../post-processing/custom-postfx-render-graph.md).

**Linear or sRGB?** Lighting and all shader math in URP are linear; the picture is converted to sRGB at the very end. Color textures: sRGB on. Masks, normals, LUTs: sRGB off. A picture that is washed out or too dark everywhere was converted twice or not at all; do not repair that with contrast.

Banding, formats, cost: [grading and tone mapping](../post-processing/color-grading-tonemapping.md).

Sources: URP 17.7 `ExposurePass.cs`, `UberPostProcessPass.cs`, `Tonemapping.cs`; core `Color.hlsl`.
