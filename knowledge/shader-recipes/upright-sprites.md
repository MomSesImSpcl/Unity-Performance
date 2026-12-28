# Upright sprites in a 3D scene: flat characters and trees with real shadows (2.5D, paper look, billboards)

Unity 6.7 / URP 17.7, Universal Renderer. Read this for 2D characters or trees that stand as cards in a 3D world and have to cast and receive shadows: the shadow gets thin or vanishes when the light comes from the side, the card is dark or striped by its own shadow, the shadow is mirrored. A game with the 2D Renderer uses its own [shadows and lights](../2d/2d-animation-lights.md).

## Why the shadow of a card vanishes, and the fix

A card seen by the light from the side is a line. The width of its shadow is the cosine of the angle between the light and the front of the card: at 60 degrees half, at 90 degrees nothing.

The fix lies in the **shadow pass only**: turn the card around its middle line until it faces the light. The picture on the screen does not change, the outline in the shadow map is always the full one. Every light renders its own shadow map, so every light sees the card from the front.

Copy [UprightSprite.shader](../../templates/shaders/UprightSprite.shader) and [UprightSprite.cs](../../templates/UprightSprite.cs). What decides:

```hlsl
// ShadowCaster pass. _LightDirection and _LightPosition are set by URP; both point to the light.
float3 LitRightWS(float3 toLight)
{
    float level = length(toLight.xz);
    if (level < 1e-3) return CardRightWS();                // light straight from above
    float3 right = float3(toLight.z, 0, -toLight.x) / level;
    return dot(right, CardRightWS()) < 0 ? -right : right; // otherwise the outline is mirrored
}
// lamps: normalize(_LightPosition - root), from the root of the object. From each corner the card would twist.
float3 positionWS = Place(input.positionOS, LitRightWS(toLight));   // root + right * x + up * y
```

- **Pivot at the feet.** The card turns around its middle line, so feet and shadow stay together.
- **Bounds as deep as wide.** The turned card leaves the flat box of the quad, and the shadow would disappear at the edge of the picture.
- **Mesh Renderer with a quad, not a SpriteRenderer.** Sprites that are batched arrive in world space, and the shader no longer knows where each one stands. The same with Batching Static on own quads.
- **Render both sides** (`Cull Off`): the turned card shows the light its front or its back.
- **Alpha clip, no blending**: shadow maps and depth know only yes and no. Soft edges: [transparency](../shader-techniques/transparency.md).

## A card that receives shadows without darkening itself

The turned card stands in the shadow map right where the visible card is. Read at the pixel, half of the picture lies in its own shadow, with a hard edge down the middle. So read the shadow on the middle line, at the height of the pixel, a small step towards the light:

```hlsl
float3 at = float3(root.x, positionWS.y, root.z) + levelDirectionToLight * _ShadowStep;   // 0.3 m
```

- The shade of a wall now covers the character from the feet to the right height, as a whole over the width. That is what the eye expects from a figure with a body.
- Step too small: stripes from its own shadow. Step too large: a character close to the edge of a shade gets light too early. 0.3 m fits a figure 1.5 m wide.
- For the same reason no `_MAIN_LIGHT_SHADOWS_SCREEN` keyword: that texture holds the shadow of the visible pixel. With the renderer feature Screen Space Shadows on, the card then gets no shadow of the sun at all: URP switches the other keywords off while it draws opaque objects. Leave the feature off for this renderer.

## Light on a flat card

- **No N·L.** A card has one normal, so the whole figure would go black as soon as the light stands behind it. Light color times distance and shadow is enough; the painted shading does the rest.
- **Ambient light with the normal up**: the same for all cards, whatever they face.
- With a normal map the normals need the depth of a body, or use [sprite lighting](sprite-lighting.md) ideas: a rim from the side of the light.

## Picture of the sheet without an own material or mesh

`renderer.SetShaderUserValue(picture)` sends one number per renderer, the shader reads `unity_RendererUserValue` and picks the cell of the sheet ([flipbooks](../shader-techniques/flipbooks.md)). All characters keep one mesh, one material and the SRP Batcher. Not a `MaterialPropertyBlock`, not `renderer.material`, not new UVs in a mesh per character. Set it again in `Awake`: it is not saved. [Costs](../../numbers/upright-sprites.md).

## Cards that turn with the camera

Return a global vector in `CardRightWS`, set once per frame from the camera: `Shader.SetGlobalVector(id, camera.right)` with y = 0 and length 1. Multiply it by the sign of the width, or all mirrored characters turn round: `return _CameraRightWS * GetOddNegativeScale();`. All passes and the mirror test then use the same direction. Turning 500 Transforms does the same with more work.

## Limits

- **Light from high above**: a figure has depth and a card has none, so at noon hardly any shadow is left at the feet. Add a blob shadow under them ([decals](../authoring/shaders-decals-materials.md)).
- **A moving sun that passes the side of the card** mirrors the outline in that moment. With a symmetric figure nobody sees it; otherwise fade the shadow around it or keep the sun in front.
- **Wall close behind the character**: the turned card can reach into the wall, and a part of its shadow is missing.
- **Shadow distance and resolution**: thin arms need texels. [Shadow problems](../lighting-recipes/shadow-problems.md).
- The GPU Resident Drawer does not take the shader as it is: it needs the DOTS instancing variants.

## The same in Shader Graph

Unlit graph, Alpha Clipping, Render Face Both, Cast Shadows on. A Custom Function node in the vertex stage changes the position under `#if SHADERPASS == SHADERPASS_SHADOWCASTER`. `_LightDirection` is not yet declared where the graph functions stand; take the direction to the light from the view matrix of the shadow pass: `UNITY_MATRIX_V[2].xyz` for a directional light. For lamps rebuild the position of the light: `-mul(transpose((float3x3)UNITY_MATRIX_V), UNITY_MATRIX_V._m03_m13_m23)`. Go back to object space with a Transform node. Received shadows need a second Custom Function and the shadow keywords in the Blackboard; from there on the shader file is less work.

Sources: URP 17.7 `ShadowCasterPass.hlsl`, `Shadows.hlsl`, `RealtimeLights.hlsl`; https://docs.unity3d.com/6000.7/Documentation/ScriptReference/MeshRenderer.SetShaderUserValue.html
