# UI glass, animated backgrounds, wipes and filters

Text looks: [text effects](text-effects.md). Buttons and frames: [UI controls](ui-controls.md), which also says who applies tint and fade: Canvas does both itself, UI Toolkit only opacity.

**Glass panel: two shipped routes**

| | UI Toolkit | uGUI |
| --- | --- | --- |
| Start | USS `backdrop-filter: blur(10px);` or C# `style.backdropFilter` | sample UGUI Shaders: Sub Graph **Scene Color Blurred**, example **Blurred Hexagon** |
| Shows | everything drawn before the element: UI behind it, and on overlay panels the camera image | only opaque objects of the camera: no transparent objects, no UI, nothing in the 2D Renderer |
| Needs | URP, a screen-space panel, a see-through background color | Opaque Texture on in the URP asset |
| Limits | no USS transitions on it; inactive in world space | Blurriness 0.03 to 0.06; more needs more Cycles |

uGUI over sprites or other UI: blur the finished frame once into a texture and show it in a Raw Image: [blur backgrounds](../post-processing/blur-backgrounds-ui.md).

Blur alone looks like fog. From back to front: blur 8 to 16 px → tint white at 0.10 to 0.15 (dark UI: black at 0.35) → gradient, top 0.08 brighter → 1 px inner line, white 0.4 at the top left to 0.05 at the bottom right → soft shadow below, black 0.25. USS: `background-color: rgba(255,255,255,0.12); border-width: 1px; border-color: rgba(255,255,255,0.35);`. Text stays above, unblurred.

**UI Toolkit: two graph types**
- **UI Shader Graph** draws the element itself. URP only. Children inherit `-unity-material`: give them `-unity-material: none`, else a container's frame repeats on every child. Without a Render Type Branch node the element's own text is drawn wrong.
- **Filter Shader Graph** processes an element with its children as a picture (twirl, tint, glow), for `filter` and `backdrop-filter`. Experimental, URP only; first turn on Project Settings > UI Toolkit > Advanced > **Enable Filter Shader Graph**. Nodes: Filter Input (UV Space Local), Normalize Filter UV, Filter Texel Size.

**Animated backgrounds.** Samples in both UI sample sets: Animated Clouds, Lava Lamp, Tech Grid, Warped Gradient, 80s Sunset, Halftone. Own version:
```hlsl
float2 p = (uv - 0.5) * float2(_RectSize.x / _RectSize.y, 1);        // no stretching on wide panels
float a = Noise(p * 1.6 + float2(0.03, -0.02) * t);
float b = Noise(p * 2.4 + a * 0.8 + float2(-0.02, 0.04) * t);
float3 c = lerp(_Deep, _Mid, smoothstep(0.25, 0.75, b)) + _Accent * 0.15 * smoothstep(0.55, 0.9, a);
c *= 1 + (Bayer(pixel) - 0.5) * 0.02;                         // hides the bands of an 8-bit gradient
```
Keep brightness differences under 0.15 behind text. `Noise`: [noise](../shader-techniques/noise.md); `Bayer`: [sprite color](sprite-color.md).

**Transitions** (top-most full-screen Image or element, `_T` 0 to 1 in 0.4 to 0.6 s)
```hlsl
float  e   = 0.5 * (abs(dir.x) + abs(dir.y)), w = 0.08;      // dir = unit vector
float  cut = lerp(-e - w, e + w, _T);
float  wipe = smoothstep(cut - w, cut + w, dot(uv - 0.5, dir)); // 1 at _T 0, 0 at _T 1, in every corner
float  iris = smoothstep(r - w, r, length(p));               // r from 0 to half diagonal + w
```
Without the extra `w` a rest of the edge stays visible at both ends. Blinds: Sub Graph Window Blinds. Dissolve: [code](sprite-surface.md). Block input while the cover is up.

More: [uGUI](../shader-authoring/ui-canvas.md), [UI Toolkit](../shader-authoring/ui-toolkit.md), [templates](../shader-authoring/templates.md).
