# SRA-38: Fractals, SDF scenes, planets and interiors

Follow [conventions](conventions.md). Choose a surface/background Fullscreen target, proxy mesh, compute texture or real geometry. A mathematical picture does not acquire scene depth/shadows automatically. Inputs include declared domain/ray/camera basis, bounds, palette and finite iteration limits.

**Fractal controls:** `_Center` Vector2, `_Scale` >0, `_Iterations` positive bounded integer, `_JuliaC`, `_Palette` color ramp and `_Phase`. Artistic start: 64 iterations for an exploratory view; precision limits depend on zoom/API. Graph uses a bounded Custom Function, not a claim that arbitrary node repetition is practical.

**HLSL Mandelbrot/Julia:** map UV to complex plane; Mandelbrot z=0,c=p; Julia z=p,c=JuliaC. Iterate `z=float2(z.x*z.x-z.y*z.y,2*z.x*z.y)+c`, stop if dot(z,z)>4 or limit reached; map escape count/smoothed escape to ramp and assign bounded interior color. Mask log/log expressions to escaped finite values. Deep zoom requires more numerical precision/representation than ordinary float coordinates.

**SDF scene:** world/proxy ray → bounded [sphere trace](../shader-techniques/raymarching.md) of conservative distance → hit normal/material → output with deliberate depth/coverage. [Smooth unions/subtractions](../shader-techniques/sdf-composition.md) form objects; arbitrary warped noise is not guaranteed safe for ray steps. Volumes integrate density/extinction with step-length correction.

**Other constructions:** planets use spherical surface maps/height and atmosphere shells; galaxies/nebulae/stars use [cosmic](beams-cosmic.md) layers/volumes; procedural landscapes use [terrain material](terrain-weather.md) plus actual mesh/height generation; infinite grids intersect a world plane/reconstructed depth and antialias line fields with distance fade; [interior mapping/POM](../shader-techniques/parallax.md) creates local depth illusions. Procedural mesh deformation changes actual vertices with shared pass/bounds contracts.

Runtime owns camera/domain parameters, seeds and generated resources; zero scale/invalid ray/iteration caps need guards. Low: baked texture/cubemap or shallow bounded fractal; richer: correct depth-integrated trace, physical volume light or actual generated geometry. Animated backgrounds should have bounded time and an explicit pause/reset policy.

Verify finite outputs, zoom limits, near/far clipping, inside-camera cases, thin surfaces, coordinate translation and projection changes. Holes can mean an invalid distance bound; resolution-dependent opacity means missing ds normalization. [Existing numerics](../shaders/shader-numerics.md).

Sources: [Book of Shaders](https://thebookofshaders.com/), [Inigo Quilez articles](https://iquilezles.org/articles/), [existing raymarch guide](../authoring/shaders-raymarch-noise.md).
