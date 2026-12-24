# Render, look, fix

Unity 6.7. Open when: an effect was built or changed from code, or you are about to call it finished. Code that compiles and particles that count correctly prove nothing about the look: in a test, a layer with a live particle was completely invisible and only a picture showed it.

**Loop**: build the prefab, capture it, look at the pictures yourself, fix the worst problem, capture again. Stop when the checklist passes. Never report an effect as visually checked without having looked at a render of it; if you cannot render, say so.

**Capture**: copy [EffectCapture.cs](../../templates/EffectCapture.cs) into an Editor folder of the project. It renders a Particle System prefab without Play mode and reports particles and changed pixels per layer.

```csharp
string report = EffectCapture.Capture("Assets/FX/Portal.prefab", "Logs/portal.png",
    new[] { 0.05f, 0.3f, 0.8f, 1.5f, 3f });
```

- Without an open Editor: `Unity -batchmode -projectPath <project> -executeMethod EffectCapture.Run -effect Assets/FX/Portal.prefab -scene Assets/Test.unity -out Logs/portal.png -times 0.05,0.3,0.8,1.5,3 -quit -logFile <log>`. Do not pass `-nographics`; write outside `Temp`, which Unity deletes on exit.
- Pick times from the design: contact, peak, middle, tail, and one after the end, which must be empty for a one-shot.
- Open a scene with the game's lighting and a MainCamera first. The capture copies that camera, so bloom and tonemapping show only if it has post-processing on.
- `portal.png` has the rows front on dark, front on bright, side on dark. `portal_layers.png` shows every layer alone, in the order of the report.
- If the scene's ground fills the view, the bright row changes little: capture once in an empty scene too.
- Not covered: VFX Graph, effects driven by their own scripts, and shaders that scroll with `_Time`. Capture those in Play mode.

**Checklist**, worst problems first:

| Look for | Usual cause |
| --- | --- |
| A layer marked INVISIBLE | Material opaque or wrong blend, vertex streams not matching the shader, alpha 0, wrong facing: [streams](vertex-streams.md), [material](urp-material-script.md) |
| Square or cut-off edges | Mask reaches the card's border, opaque material, clamped size: [axes and defaults](axes-units-defaults.md) |
| Flat white area | Too many additive layers or too much HDR; lower the brightness until the core keeps its color |
| Gone on the bright row | Additive only; add an alpha-blended colored core |
| Flat line in the side row | Layer in the wrong plane: [axes](axes-units-defaults.md) |
| Not recognizable at thumbnail size | Weak silhouette or no main shape: [composition](composition.md) |
| All frames look alike | No clear start, peak and end; check the timing against the plan |
| Dots or discs instead of flames or smoke | Mask has no shape: [textures](textures.md), [masks](../particle-techniques/procedural-masks.md) |

Name what you see in each picture before judging it ("three grey discs above an orange dot"), then compare that with the request. More symptoms: [visual troubleshooting](troubleshooting-visual.md).

Sources: [Simulate](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ParticleSystem.Simulate.html), [SubmitRenderRequest](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Rendering.RenderPipeline.SubmitRenderRequest.html).
