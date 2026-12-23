# Repetition, curves and procedural patterns

Unity 6.7. Use UV, aspect-correct local coordinates or a declared world plane. Pattern units must be explicit; [mapping](mapping.md) chooses the anchor.

**Scalar toolkit.** Inverse lerp is `(x-a)/(b-a)` for distinct endpoints; clamp if extrapolation is unwanted. `step(t,x)` selects x>=t; `smoothstep(a,b,x)` needs a<b. Ease a clamped t with `t*t*(3-2*t)`; pulse with `0.5+0.5*sin(phase)`; ping-pong with `1-abs(2*frac(phase)-1)`. Quantize into n levels, n>=2, with `floor(saturate(x)*(n-1)+0.5)/(n-1)`. Power shapes nonnegative values; guard zero with negative exponents.

| Pattern | Construction |
| --- | --- |
| Stripes | `q=frac(dot(p,direction)*frequency+phase)`; threshold q by duty cycle |
| Grid | Distance to nearest cell edge from `abs(frac(p)-0.5)`; combine two line masks with max |
| Checker | Parity of `floor(p.x)+floor(p.y)`; handle negative indices consistently |
| Dots | `length(frac(p)-0.5)-radius` then distance coverage |
| Spiral | Threshold a periodic combination of angle and radius; the center and angular seam need a fade |
| Arc/pie | Intersect a circle/ring with a wrapped angular interval; define zero angle and direction |
| Polygon/star | Use repeated angular sectors and radial boundaries; an artistic radial mask is not necessarily a metric SDF |
| Curve stroke | Evaluate a quadratic/cubic Bezier at bounded segments, take the minimum segment distance; approximation quality depends on curvature |

**Graph:** Position or UV → Multiply frequency → Fraction for cells; Floor the unwrapped coordinate for cell IDs. Split components, construct a mask using the table, then Lerp two colors. For a stripe use Dot Product → Add phase → Fraction → Step; animate phase from a bounded clock. For shape edges use [distance coverage](sdf-shapes.md).

**HLSL antialiasing:** for a continuous boundary f use `w=max(fwidth(f),epsilon)` and a smooth transition around zero. Compute derivatives before discontinuous Fraction/Floor where possible: smoothing a wrapped value alone leaves seam artifacts. Tiny periodic detail needs filtering/mips or a fade to its average, not just a narrower threshold. Derivatives belong in fragments.

Hash cell IDs for stable random colors/rotation, not a new random value each frame. Maintain local origins at large world coordinates. [Noise](noise.md), [existing numerics](../shaders/shader-numerics.md), [sampling](../shaders/texture-sampling.md).

Check slow motion, rotation, minification, negative coordinates and a stationary pattern across camera movement. Useful for terrain grids, textile weave, runes, UI indicators and retro screens.

Sources: [Book of Shaders patterns](https://thebookofshaders.com/09/), [shaping functions](https://thebookofshaders.com/05/).
