# Text outline, glow, shadow, gradient and motion

Most text looks are material settings or USS, not a new shader. A normal image shader on text shows boxes or blurred letters, because the glyph texture holds distances, not colors.

**TextMesh Pro (uGUI and 3D text).** Import TMP Essential Resources. Create a material preset (context menu of the font material in the Inspector) and assign it to all texts with that look.

| Look | Shader `TextMeshPro/Distance Field`: properties | Start | Keyword |
| --- | --- | --- | --- |
| Outline | `_OutlineWidth`, `_OutlineColor`, `_OutlineSoftness` | 0.2, softness 0; `_FaceDilate` 0.2 so the letters stay thick | `OUTLINE_ON` in the Mobile shader only |
| Glow | `_GlowColor`, `_GlowOffset`, `_GlowInner`, `_GlowOuter`, `_GlowPower` | offset 0, inner 0.1, outer 0.5, power 0.5 | `GLOW_ON` |
| Drop shadow | `_UnderlayColor`, `_UnderlayOffsetX`, `_UnderlayOffsetY`, `_UnderlayDilate`, `_UnderlaySoftness` | black at 0.6, X 0.6, Y -0.6, softness 0.3 | `UNDERLAY_ON` |
| Raised metal letters | `_Bevel`, `_LightAngle`, `_SpecularColor` | bevel 0.5 | `BEVEL_ON` |
| Moving texture | `_FaceTex`, `_FaceUVSpeedX` | speed 0.2 | |

Traps
- New font assets use `TextMeshPro/Mobile/Distance Field`: it has **no glow and no bevel**. Switch the preset to `TextMeshPro/Distance Field` first.
- `text.outlineWidth = 0.2f` sets the number only; with the Mobile shader nothing shows until `OUTLINE_ON` is enabled, so tick Outline in the preset.
- Effects end at the atlas padding: reach = padding / sampling point size of the letter height. Cut-off glow means too little padding: bake the font asset with padding of 10 to 15 % of the sampling size.
- From C#: `text.fontMaterial.SetFloat("_GlowOuter", v)` makes an instance for this text; call `text.UpdateMeshPadding()` after larger changes.
- The graphs TMP_SDF-URP Unlit and Lit are for text in the 3D scene and name things differently: `_OutlineColor1`, `_OutlineOffset1`, `_UnderlayOffset`, `_Softness`. Start there for dissolving or hologram text: multiply your mask into Alpha.

Gradient: Color Gradient on the text component; it runs over each letter. Over a whole line use `_FaceTex` with a gradient picture and Horizontal Mapping **Line**.

**UI Toolkit**: `-unity-text-outline: 2px rgb(20,20,40);`, shadow `text-shadow: 2px 3px 4px rgba(0,0,0,0.6);`, glow the same with offsets 0 and a bright color, for example `0 0 8px`. In a UI Shader Graph change only the SDF Text input of Render Type Branch, starting from the Default SDF Text node; use Element Layout UV for a gradient over the element.

**Letters in motion** move vertices, not UVs. Wave in TextMesh Pro, each frame:
```csharp
text.ForceMeshUpdate();                       // back to the rest position
var info = text.textInfo;
for (int i = 0; i < info.characterCount; i++) {
    var ch = info.characterInfo[i];
    if (!ch.isVisible) continue;
    var v = info.meshInfo[ch.materialReferenceIndex].vertices;
    float y = Mathf.Sin(Time.time * 4f + i * 0.5f) * 4f;
    for (int k = 0; k < 4; k++) v[ch.vertexIndex + k].y += y;
}
text.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
```
Shake: random offset up to 2 units, changed 20 times a second. Fade in letter by letter: write the alpha of `colors32` and pass `Colors32`. UI Toolkit: `TextElement.PostProcessTextVertices` (Manual: Create custom text animation).

Keep the outline darker than the face and long text free of effects. More: [TextMesh Pro](../coding/textmeshpro.md), [UI surfaces](ui-surfaces-text.md).
