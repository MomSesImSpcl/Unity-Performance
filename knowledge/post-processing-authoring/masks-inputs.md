# Only a part of the picture: masks and inputs

Unity 6.7 / URP 17.7. Most good effects are an ordinary change times a good mask: `lerp(original, changed, mask * strength)`.

| Mask | Code in the [PostEffect template](renderer-volume.md) | Use |
| --- | --- | --- |
| Border | `smoothstep(0.35, 0.9, length(Centered(uv)))` | damage, frost, speed |
| One side | `smoothstep(-0.2, 0.8, dot(normalize(p), direction))` | where a hit came from |
| Ring | `1 - smoothstep(0, width, abs(length(p) - radius))` | shockwave, scanner |
| Horizontal band | `smoothstep(0.08, 0.42, abs(uv.y - 0.45))` | miniature blur, horizon |
| Dark, bright | `smoothstep(0.02, 0.2, Luminance(color))` | ink in shadows, glow |
| One color | `1 - smoothstep(0.1, 0.3, distance(LinearToSRGB(saturate(color)), wanted))` | color key; light changes the color, so test in the shade |
| Distance, height | `WorldPosition`, Inputs Depth: [depth](depth-world.md) | fog, time stop |
| Sky | `!WorldPosition(uv, position)` | keep the sky clean |
| Irregular edge | add `(Noise(uv * 9) - 0.5) * 0.3` to any of them | makes every mask look natural |

`smoothstep(a, b, x)` with a < b. Multiply masks for "and", `max` for "or".

**A certain object** cannot be found by color. Three ways:
1. **Draw it later**: put it on an own layer and show it with an Overlay camera without the effect. No code; it then shines through walls unless depth is kept (Clear Depth off).
2. **Render Objects** feature with a layer mask and an override material: silhouettes, second pass.
3. **Mask texture**: draw the object white into an own texture, read it in the effect. Needed for a thick outline or a glow around it: [outline and selection](../shader-recipes/outlines-selection.md).

**What an input really contains**

| Input | Contains | Missing |
| --- | --- | --- |
| Source, Blit Source | everything drawn up to this point | UI and Overlay cameras |
| Opaque Texture, Scene Color node | opaque things only | glass, particles, sprites; not in the 2D Renderer |
| Depth, Normal | opaque things | glass, particles, most sprites: they get the mask of what is behind them |
| Motion | movement since the last frame | in the 2D Renderer; objects without motion vectors |

**Look at the mask alone** first: `return mask.xxx;`. An effect that looks "too strong everywhere" usually has a mask that never reaches 0.

2D: no depth, so use positions on the screen, or [sorting layer texture](2d-orthographic.md). Stencil: [render state](../shaders/shaderlab-render-state.md).
