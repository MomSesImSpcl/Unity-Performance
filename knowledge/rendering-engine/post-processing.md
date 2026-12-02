## Post-processing

GPU overview: [GPU load](gpu-load.md).

- **Volumes**: evaluating each Volume (blending, override computation) costs CPU; keep their number low.
- **Effect choice**: use as few effects as possible. Bloom, Chromatic Aberration, Color Grading, Lens Distortion and Vignette are the less intensive ones; Film Grain and Panini Projection cost more. Disable Bloom High Quality Filtering.
- **[URP]** **SSAO**: Downsample halves resolution on both axes (75% fewer pixels); After Opaque can skip a prepass but loses Direct Lighting Strength; keep Radius, Falloff Distance, Blur Quality and Samples as low as looks right. With Source Depth, Normal Quality Low/Medium/High takes 1/5/9 depth samples per normal.
- **Motion Blur**: **[URP]** Camera Only mode (no motion vectors) is cheaper than Camera and Objects; lower Quality and Clamp (range 0–0.2, default 0.05). **[HDRP]** lower Sample Count, raise Minimum Velocity, lower Maximum Velocity.
- **STP** needs Shader Model 5.0. **[URP]** enable it in Quality > Upscaling Filter, then lower Render Scale (Unity's example: 0.25 renders 1/16 of the pixels and still looks sharp). **[HDRP]** works only with TAA; without hardware dynamic resolution, Render Scale must be fixed.
- **[HDRP]** **SSR**: a lower Minimum Smoothness and higher Max Ray Steps (Quality) both add cost.
