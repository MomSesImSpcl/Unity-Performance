# Card tilt, perspective, hover and selection per host

A ready pointer-to-tilt component is in [templates](../shader-authoring/templates.md) (CardTilt).

**From pointer to tilt** (`local` = pointer on the card, -1 to 1)
```csharp
Vector2 target = hovered ? new Vector2(local.y, -local.x) * 12f : Vector2.zero;   // degrees about x and y
angles = Vector2.Lerp(angles, target, 1f - Mathf.Exp(-12f * Time.unscaledDeltaTime));
card.localRotation = Quaternion.Euler(angles.x, angles.y, 0f);
Vector2 slope = new Vector2(Mathf.Tan(angles.y * Mathf.Deg2Rad), -Mathf.Tan(angles.x * Mathf.Deg2Rad));
```
The pointed corner moves away; change both signs to lift it. Read `local` from an unrotated parent rect, else the card trembles at its edge. Without a pointer: slow drift, 3° × `sin(t * 0.7)` and `cos(t * 0.5)`. `slope` is the `s` of [foil](card-foil.md) and [layers](card-depth.md).

| Host | Tilt | View slope `s` | Value per card |
| --- | --- | --- | --- |
| Mesh | rotate the transform | View Direction node, Space Tangent (needs mesh tangents) | none needed, or a material instance |
| SpriteRenderer | rotate it; perspective only with a perspective camera | send `_Tilt` | material instance |
| uGUI, Screen Space - Camera or World Space | rotate the RectTransform, perspective camera | send `_Tilt`, or Normal and Tangent in Canvas > Additional Shader Channels | see below |
| uGUI, Screen Space - Overlay | a rotation only squeezes the card, no perspective: shader below | send `_Tilt` | see below |
| UI Toolkit | shader below in a UI graph, or a World Space panel | send `_Tilt` | `MaterialDefinition.SetVector("_Tilt", slope)`, assigned again to `style.unityMaterial` |

uGUI, value per card: a component with `IMaterialModifier` that returns its own material copy and calls `SetMaterialDirty()`; or, with one shared material, a `BaseMeshEffect` that writes `UIVertex.uv2` and `canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord2`, read by a UV node set to UV2. Not UV1: the Canvas target replaces it when a RectMask2D clips.

**Perspective inside a flat rect.** Rect 20 % larger than the card; `q` = position in the rect in card heights, `_Angles` in radians, eye distance 2 to 3 card heights.
```hlsl
float2 TiltPlane(float2 q, float2 a, float eye, out float2 s) {  // returns p on the tilted card
    float2 sn, cs; sincos(a, sn, cs);
    float3 U = float3(cs.y, 0, -sn.y), V = float3(sn.x * sn.y, cs.x, sn.x * cs.y), N = cross(U, V);
    float3 ray = float3(q, eye);
    float3 hit = ray * (eye * N.z / dot(N, ray)) - float3(0, 0, eye);
    float3 view = float3(0, 0, -eye) - hit;
    s = float2(dot(view, U), dot(view, V)) / -dot(view, N);
    return float2(dot(hit, U), dot(hit, V));
}
```
Use `p` for every shape, layer and texture (`uv = p / size + 0.5`) and cut the card with its rounded box: `alpha = SdfFill(SdRoundedBox(p, H, R))`. Text on its own object stays flat; draw it into the card texture first if it must tilt too.

**Hover and selection** (`h`, `sel` eased from 0 to 1 in 0.12 s, all cards share the graph)

| | Hover | Selected | Not playable |
| --- | --- | --- | --- |
| Transform | scale 1.06, up 0.08 heights, shadow lower and softer | up 0.04 | none |
| Frame | outer glow 0.4 | steady 2 to 3 px line outside the frame + glow `0.5 + 0.1 * sin(t * 3)` | saturation 0.3, brightness 0.6 |
| Surface | one sweep, foil strength × 1.3 | unchanged | no foil motion |

Line outside the frame: `SdfFill(abs(d - 0.012) - 0.004)` with the frame distance `d`. Draw the hovered card last (sibling order, Order in Layer). Glow and sweep: [card borders](card-borders.md). Same look for keyboard and gamepad focus.
