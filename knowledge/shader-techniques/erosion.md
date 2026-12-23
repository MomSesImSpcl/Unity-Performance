# Dissolve, erosion and reveal

Unity 6.7. Open for dissolve, burn away, materialize, wipe, disintegrate. A stable field n (0 to 1) is compared with a moving threshold: low n disappears first.

```hlsl
// n 0..1, coverage = original alpha, _Dissolve 0 = intact, 1 = gone
float t = lerp(-_CharWidth, 1.001, _Dissolve);        // starts one band below the field
float d = n - t;
clip(min(coverage - _Cutoff, d));                     // two tests, see below
float charBand = 1 - smoothstep(0, _CharWidth, d);    // wide and dark
float hotBand  = 1 - smoothstep(0, _EdgeWidth, d);    // narrow and bright
albedo = lerp(albedo, _CharColor.rgb, charBand);
float3 emission = _EdgeColor.rgb * hotBand;
```

Start values: `_CharWidth` 0.12, `_EdgeWidth` 0.04, char (0.03, 0.02, 0.02), hot edge HDR (6, 2, 0.3), duration 0.6 to 1.2 s, noise with 5 to 8 blobs across the object.

**Two endpoint faults this avoids** (both seen in renders)
- Glowing specks on the intact object: with the plain `d = n - _Dissolve` every place with n below the band width already glows at 0. The lerp starts the threshold one band width lower.
- The whole rectangle of a sprite, leaf or card appears at 0: with alpha × noise against threshold 0, `clip(0)` keeps the pixel. Test coverage on its own.

**Direction**: `n = saturate(0.7 * gradient + 0.3 * noise)`. Gradient = local height burns from the bottom up, `1 - height` from the top, `length(p - center) / radius` from a point. More noise share makes a more ragged front.

**Graph** (Surface Type Opaque, Alpha Clipping on)
1. Field → Remap to 0..1 → Saturate. Simple Noise needs In Min Max (0.15, 0.75): it never exceeds 0.875, so without the Remap the last fifth of the slider does nothing.
2. Lerp(-CharWidth, 1.001, Dissolve) = t. Subtract: field - t = d.
3. Minimum(coverage - 0.5, d) → Alpha; Alpha Clip Threshold 0.
4. Smoothstep(0, width, d) → One Minus → × HDR color → Emission.

**Transparent surfaces, sprites, UI**: the noise must not go into the opacity, or the intact object looks blotchy. Alpha = `coverage * smoothstep(0, softness, d)` with softness at most `_CharWidth`; the bands stay as above. Sprite and unlit targets without an Emission block: add the edge to Base Color and keep the alpha there.

**Same cut everywhere**: DepthOnly, DepthNormals, ShadowCaster and motion passes need the same `clip` line, otherwise the shadow stays whole. Graphs do this by themselves. [Passes](../shader-authoring/passes.md), [templates](../shader-authoring/templates.md).

**Looks**: burn = noise, orange edge, embers. Digital = `floor(uv * 40)` hashed as field, cyan edge. Freeze or corruption = no clip, use `saturate(-d / _CharWidth)` as mask to blend in the second material. Materialize = run `_Dissolve` from 1 to 0. Particles that carry the pieces away are a separate system emitting along the front.

**What goes wrong**
- Pattern flickers: the seed changes per frame. Seed once per object.
- Pattern slides over a moving object: world-space field. Use object space or UV.
- Edge glow missing: Emission below the bloom threshold, or Bloom off in the Volume.
- Edge width varies: width is in field units; steep noise gives thin edges.
- Card inside an atlas dissolves differently per sprite: [atlas UV](atlas-uv.md).

[Masks](masks.md), [transparency](transparency.md), [burning recipe](../shader-recipes/dissolve-burning.md).

Sources: URP 17.7 `ShaderVariablesFunctions.hlsl` (`AlphaClip`), Shader Graph 17.7 `SimpleNoiseNode.cs`; [Unity shader recipes](../authoring/shaders-recipes.md).
