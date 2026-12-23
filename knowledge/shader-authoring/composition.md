# Combine several effects into one look

Unity 6.7. Open when a request has more than one effect: worn painted metal, freezing character, legendary card. Numbers for brightness and pattern size: [look values](look-values.md).

**Plan first, in three lines**: what is the subject, what is the one eye-catcher, what stays quiet. Two or three layers are enough for most looks. Leave a layer out when the picture is as good without it.

**Order in the shader**
1. coordinates and movement
2. base surface: color, normal, smoothness
3. masks: where does each layer apply
4. layers over the base, from large and calm to small and bright
5. light
6. glow, then visibility (alpha, clip)

**How to put a layer on top**

| Layer | Operation |
| --- | --- |
| covers the base (paint, rust, snow, ice) | `lerp(base, layer, mask)` for color, smoothness **and** metallic with the same mask |
| shines on top (foil, sweep, rim) | `base + layer * mask * strength` |
| darkens (dirt, vignette, cavity) | `base * lerp(1, layer, mask)` |
| second normal map | Normal Blend node or `BlendNormalRNM`, never a lerp of the RGB values |
| glow | add at the end, after the light |

Additive layers over a light base turn white. Hold back: `color = base + layer * (1 - base) * strength` keeps the artwork visible.

**Protect the subject.** One mask for face, artwork center or text (1 = protect) multiplies the strength of every effect: `strength *= lerp(1, 0.2, protect)`. Foil at full strength over the subject makes it unreadable. Without a painted mask use a soft ellipse or the darkness of the artwork.

**Examples**

| Request | Layers |
| --- | --- |
| worn painted metal | metal (Metallic 1, smoothness 0.5) → paint over it with an edge and noise mask (Metallic 0, smoothness 0.7) → fine scratches only in smoothness |
| freezing character | character → ice mask from top or feet, border broken by noise → ice color and normal → narrow bright rim at the border. `_Freeze` 0 to 1 |
| holographic card | artwork → foil in the frame and at 0.15 to 0.25 over the figure → running light on the border → text as its own object on top |
| magic shield | faint pattern → strong rim → contact line where it touches the scene → ripple on hit |
| selected unit | unchanged unit → outline or ground ring, slow pulse |

**Share values**: one noise sample can drive the dissolve edge, its glow and small distortions, then the parts belong together. One phase value drives all timed parts; offset the second by 0.1 to 0.2 s.

**One material or several?** One, when all layers lie on the same mesh and side. A second object for text, for a glow larger than the mesh, and for what must sort between other things.

**Build it in steps**: render after each layer, not only at the end. If the result is muddy, switch layers off one by one and keep those that are missed: [render, look, fix](validation.md).

Masks: [layer masks](../shader-techniques/masks.md). Normals: [normal blending](../shader-techniques/normals.md). Draw order: [transparency](../shader-techniques/transparency.md).

Sources: Shader Graph sample Production Ready Shaders (Lit, Weather); Core `CommonMaterial.hlsl`.
