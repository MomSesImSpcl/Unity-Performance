# Soft shadows: quality, cost and filtering (PCF)

Unity 6.7 / URP 17.7. Open when soft shadows cost too much or edges look hard and jagged. PCF averages binary depth comparisons, not depths: `visibility = Σ w_i * compare(receiverDepth, storedDepth_i)`, weights summing to one. Filtering depth first gives a different, incorrect edge.

Hardware comparison samplers perform depth comparison and supported filtering in the texture unit. A bilinear comparison instruction can combine four neighboring comparisons; an instruction count is not a count of physical texels or memory transactions. Check format/filter support on the target API. GatherCmp and SampleCmp are not interchangeable without arranging weights/offsets correctly.

Installed URP kernels: hard = one comparison instruction; Low soft = 4; Medium = 9 weighted comparisons representing a 5×5 tent; High = 16 representing a 7×7 tent. Runtime-quality paths use branches and equivalent 3×3/4×4 fetch grids. These counts describe the selected helper, not total per-pixel cost: cascade selection, multiple lights, quality keywords, attenuation, register pressure and cache behavior remain. **First change the quality**: `UniversalAdditionalLightData.softShadowQuality` per light (script), or the URP Asset (Inspector only). Measured on the full screen: Low +0.09 ms, Medium +0.16, High +0.22 over hard shadows ([conditions](../../research/lighting-shadow-performance/measurements.md)). Phones do not get a lower level by themselves; standalone XR uses the asset's level only.

In a custom fixed filter, exploit bilinear weighted pairs rather than brute-force every tap. Keep UVs/weights and depth references precise enough; clamp filter support inside an atlas slot with padding, not the whole atlas. Recompute bias for kernel width. Larger filters hide aliasing but blur small shadows and cost bandwidth. Uniform fixed kernels are predictable; Poisson/rotated-disc sampling trades structured banding for noise and less coherent access. Blue-noise or interleaved-gradient sequences redistribute error; they don't remove the need for samples or valid temporal reconstruction.

**Screen Space Shadows** (Renderer Feature) is no cheaper shadow: it still draws the sun's shadow map, then resolves it into a full-size texture for opaque receivers; transparent ones read the map as before. In the desktop test it cost 0.24 ms more than it saved; on tile-based GPUs its pass cannot merge with others. It pays only where many layers of opaque surfaces read soft shadows.

Sharp at the feet and soft further away, contact shadows, blurred maps: [own shadows](custom-shadows.md).

Verify GPU receiver-pass cost with caster maps fixed; inspect generated target shader/capture and variant selection. Test atlas edges, thin shadows, grazing receivers and moving noise. [Evidence](../../research/lighting-shadow-performance/findings.md).

Sources: installed Shadows.hlsl / ShadowSamplingTent.hlsl; [GPU Gems PCF](https://developer.nvidia.com/gpugems/gpugems/part-ii-lighting-and-shadows/chapter-11-shadow-map-antialiasing).
