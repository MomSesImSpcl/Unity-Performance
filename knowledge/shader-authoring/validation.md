# Render, look, fix

Unity 6.7 / URP. Open before you call a shader finished. Code that compiles says nothing about the look. Never describe a look as checked without having opened a picture of it.

**1. Render.** Copy `ShaderPreview.cs` ([templates](templates.md)) into an `Editor` folder. It draws one material on a test shape and writes a sheet to `Logs/ShaderPreview/<name>.png` plus a `.txt` with the compile messages.

- Editor closed: `Unity -batchmode -projectPath <project> -executeMethod ShaderPreview.RenderFromCommandLine -material Assets/Foil.mat -shape Card -logFile <log>`. Never with `-nographics`. Exit code 1 = error, read the `.txt` and the log. Editor version: `ProjectSettings/ProjectVersion.txt`.
- Editor open: a second Unity cannot open the same project. Ask the user to select the material and choose **Assets > Render Shader Preview**, or call `ShaderPreview.Render(material)` through an Editor connection if you have one.
- One-shot effect: `-times 0,0.3,0.6,1 -property _Dissolve`. Tilt and foil: `-yaws 0,20,40`. Shapes: `Quad`, `Sphere`, `Cube`, `Card`, `UguiImage`, `Sprite`.
- Particle System prefab: [effect capture](../particle-authoring/render-check.md). Full-screen effect: Game view only.

**2. Look.** Rows: dark, middle, bright background. Columns: time, then angle. First write down what you see ("orange disc, black edge, nothing moves"), then compare with the request. Check in this order: subject recognizable at thumbnail size → light and dark areas → color → detail → difference between the times → edges on the bright row.

**3. Fix the worst fault**, one or two values at a time, and render again. Stop after two or three rounds; then report what is left.

| Look | First fix |
| --- | --- |
| muddy, gray | fewer layers; raise the contrast of the mask: `smoothstep(0.3, 0.7, n)`; saturated color in the shadows instead of black |
| too white | additive strength down by half; HDR color at most 1.5 on areas |
| subject lost | effect over the subject to 0.15 to 0.25, darker background |
| flat | second tone or rim, a light direction, smoothness varied by a mask |
| noisy, restless | remove the smallest pattern, or its strength to 0.1; larger scale |
| like plastic | smoothness varied, reflections present, Metallic 0 or 1 |
| repeating tiles | second layer with another scale and direction, for example × 1.7 |
| seam | whole number of repeats around; object position or triplanar |
| shimmering, stairs | `fwidth` at the edge, fade fine detail |
| dead, mechanical | uneven curve, second slower motion, pause between sweeps |
| halo or dark edge on one row only | premultiplied color, or `Alpha Is Transparency` |

Start values: [look values](look-values.md). Technically wrong (magenta, black, invisible): [surface faults](troubleshoot-surface.md).

**4. What the picture does not show.** Report it as open:
- Bloom and the project's lighting: the sheet has no bloom, one sun and one blue lamp.
- Mask, RectMask2D, CanvasGroup and sorting: in the real Canvas.
- Atlas neighbors, 2D lights, soft fade and refraction against real scenery.
- Shadows and depth: place the object beside a wall, Depth Priming Mode as in the project.
- Player build (stripped variants) and the target device.

**No way to render?** Say so. Ask the user for one screenshot in the Game view at normal distance, one on a bright background, and for moving effects one early and one late. Give the material values to set.

Sources: `ShaderPreview.cs`; Manual, Editor command-line arguments.
