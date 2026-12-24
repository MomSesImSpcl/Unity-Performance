# Bend the picture: heat, water, waves, lenses

Unity 6.7 / URP 17.7. The effect reads the picture at a shifted place: `Source(uv + shift)`. It can only show what is already on the screen.

**Sign**: `uv - direction * amount` moves the picture **along** the direction. A shockwave that pushes outward subtracts. Wrong sign = the wave sucks inward.

| Wish | Shift | Start |
| --- | --- | --- |
| Heat haze | `(float2(Noise(uv * float2(40, 25) - float2(0, t * 3)), Noise(uv * float2(40, 25) + 7 - float2(0, t * 3))) - 0.5) * k` | k 0.004, only near the hot thing |
| Drunk, dream | `float2(sin(uv.y * 9 + t * 2), cos(uv.x * 7 + t * 1.6)) * k` | 0.004 slight, 0.015 strong |
| Underwater | as above, t × 0.5 | 0.003 |
| Ring | [shockwave](../post-processing-recipes/shockwave.md) | 0.035 |
| Bulging glass (CRT, scope) | `(uv - 0.5) * dot(p, p) * k`, p = `Centered(uv)` | 0.1 |
| Swirl, portal | turn p by `k * smoothstep(radius, 0, length(p))` radians | 2 |
| Glass blocks, rain | [lens drops](../post-processing-recipes/environment-lens-weather.md) | |
| Broken rows | [glitch](../post-processing-recipes/glitch.md) | |

1 pixel at 1080p is 0.0005 of the width: 0.001 cannot be seen, 0.004 is clear, 0.02 is a lot. X shifts in circles need `/ aspect`: divide x by `_ScreenSize.x / _ScreenSize.y`, or rings become eggs in wide pictures.

**Folding**: the picture tears when the shift changes faster than the place itself: push below ring width / 1.5; for a sine below `1 / frequency`.

**Borders**: shifts read outside and the last pixels stretch. Zoom in by the amount (`(uv - 0.5) * 0.97 + 0.5`), or fade the shift to 0 in the last 5 %.

**The hero smears into the background** when the shifted place lies in front: with Depth in the Inputs compare both depths, and use no shift if the sample is nearer than the pixel.

**Local instead of full screen**: heat over a fire, a portal, an invisible enemy: a transparent material that reads the Opaque Texture ([refraction](../authoring/shaders-water-refraction.md)) or a [particle with distortion](../particle-techniques/erosion-distortion.md). It moves with the object and leaves the rest sharp. The ready graph DistortTunnel in the URP Package Samples shows a full-screen version.

**World or screen?** A ring on the screen is a flat circle. A wave that runs over floor and walls compares world positions: [depth](depth-world.md).

**Center from the world**: `camera.WorldToViewportPoint(position)`; z below 0 means behind the camera: skip it.

Moving distortion makes people sick faster than any other effect: short, or below 0.005, and with a setting to switch it off: [comfort](accessibility.md).
