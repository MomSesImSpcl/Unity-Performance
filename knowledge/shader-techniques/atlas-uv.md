# Local effects on atlas sprites

Unity 6.7. Open when a sprite, icon or card needs a gradient, dissolve, outline, shine or distortion. The UV of a packed sprite covers only its part of the atlas, so an effect that uses it directly is cut, shifted or shows neighbors. Work in local 0 to 1 coordinates and convert back only for the texture sample.

```hlsl
// _SpriteRect = (minU, minV, sizeU, sizeV) of the current sprite; (0,0,1,1) for a texture of its own
float2 ToLocal(float2 uv)    { return (uv - _SpriteRect.xy) / _SpriteRect.zw; }
float2 ToAtlas(float2 local) { return _SpriteRect.xy + local * _SpriteRect.zw; }

float4 SampleSprite(float2 local)                          // transparent outside the sprite
{
    float2 texel = _MainTex_TexelSize.xy / _SpriteRect.zw; // one texture pixel in local units
    float2 inside = step(0.5 * texel, local) * step(local, 1 - 0.5 * texel);
    return SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, ToAtlas(local)) * inside.x * inside.y;
}
```

Use: `local = ToLocal(uv)` → offset or distort `local` → `SampleSprite(local)`; gradients, noise and shine read `local` too. For pixel-sized effects and round shapes use sprite pixels: `px = local * _SpriteRect.zw * _MainTex_TexelSize.zw`.

**Where the rect comes from**: a small C# component sets it whenever the sprite changes, also for animation frames. `UnityEngine.Sprites.DataUtility.GetOuterUV(sprite)` returns (minU, minV, **maxU, maxV**): subtract to get the size. Packing can differ between Edit Mode, Play Mode and Player, so read it at runtime. Ready component: [templates](../shader-authoring/templates.md). Per-instance data: [sprites](../shader-authoring/sprites-atlases.md).

**Graph**: Vector4 property with Reference `_SpriteRect` → Split → Subtract, Divide → local effect → Multiply, Add → Sample Texture 2D of the Texture2D property with Reference `_MainTex`.

**Conditions for the rectangle to be true**
- Sprite Atlas: Allow Rotation and Tight Packing off for these sprites. A rotated or interlocked sprite is not an upright rectangle.
- Sprite import: Mesh Type Full Rect. With Tight the mesh follows the silhouette and cuts off an outline, glow or displaced pixels.
- Room: a glow 8 px wide needs 8 px of transparent border in the texture, or a larger mesh. Nothing is drawn outside the mesh.

Flip X and Flip Y of the SpriteRenderer mirror the mesh, not the UV: local x = 0 stays the left side of the artwork. For a shine that always runs left to right use the world position.

**What goes wrong**
- Effect sits differently on each sprite: raw UV used instead of `local`.
- Colored lines at the sprite edge: neighbor or repeat sampling; keep `inside`.
- Right in the Editor, wrong in the Player: the rect was stored in the material instead of set at runtime.
- One animation frame flashes: the rect was not updated together with the sprite.
- Noise is finer on small sprites: scale it with `px`, not with `local`.

[Sprite outlines](../shader-recipes/sprite-outlines.md), [2D atlases](../2d/2d-renderer-asset-atlases.md).

Sources: [DataUtility.GetOuterUV](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Sprites.DataUtility.GetOuterUV.html), Unity 6.7 Manual, Sprite Atlas reference.
