# Choose and combine noise fields

Unity 6.7. Noise is a field with a dimension, seed, amplitude convention and coordinate domain. Import stored noise as linear data; a blue-noise texture is a sampling/error distribution, not interchangeable with smooth surface noise.

| Field | Construction and appearance |
| --- | --- |
| Value | Hash integer lattice corners; interpolate their scalar values with a smooth curve |
| Gradient / Perlin | Dot corner gradient vectors with local displacement, then interpolate; implementations differ in range |
| Simplex | Gradient noise on simplex cells; do not assume the same normalization or period as Perlin |
| Voronoi / Worley | Distances to seeded feature points; F1 cells, F2-F1 borders; search enough neighbor cells for the chosen jitter |
| fBm | Sum scaled octaves; divide by accumulated amplitude when a normalized sum is required |
| Turbulence / ridges | Sum absolute signed noise, or powers of `1-abs(n)`; remap the source range first |
| Domain warp | Evaluate `n(p+strength*warp(p))`; frequency and warp amplitude are separate controls |
| Curl | Curl of a differentiable vector potential, or in 2D `(dPsi/dy,-dPsi/dx)`; use analytic/finite differences, not random direction claims |

**Graph:** Simple Noise, Gradient Noise or Voronoi at a documented UV scale → optional Remap → color ramp/mask. fBm: independent noise nodes at increasing frequencies and decreasing amplitudes → weighted Add → Divide amplitude sum. A Sub Graph makes the octave contract explicit. Node algorithms/ranges must match a Custom Function if both paths should agree; similarly named noise is not proof of equivalence.

**HLSL composition:** `sum += amplitude*Noise(p*frequency)` in a bounded octave loop; update frequency/lacunarity and amplitude/gain. Select a tested, appropriately licensed base function or stored texture. For animated noise use a genuine 3D/4D field or blend/advect fields deliberately; adding time to both 2D axes merely translates it. Periodic wrapping requires a periodic algorithm or a seamless texture, not Fraction before nonperiodic noise.

**Normals:** finite differences of height h use a declared texel/world step, e.g. slopes from `h(p+dx)-h(p-dx)`; construct the normal in the same basis as the receiving surface. For continuous fields analytical derivatives avoid an arbitrary finite step. [Normals](normals.md).

Artistic starts: 3 octaves, gain 0.5, lacunarity 2 are examples, not measured universal settings. Fade unresolved octaves, keep time/positions bounded and test compression/seams. Baked textures, a single procedural octave and animated 3D noise are different quality/asset choices. [Existing arithmetic/precision rules](../shaders/shader-numerics.md).

Sources: [Book of Shaders noise](https://thebookofshaders.com/11/), [fBm](https://thebookofshaders.com/13/), [NoiseShader](https://github.com/keijiro/NoiseShader) (check component license before reuse).
