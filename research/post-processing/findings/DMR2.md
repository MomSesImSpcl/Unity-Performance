# DMR2: depth of field, motion blur and SSR from the original talks

Follow-up to DMR: what the original production talks add on cost, layout and figures. Only what DMR and FLT
lack is recorded; bloom from Jimenez 2014 is in FLT-F09 to F12 and is not repeated.

## Sources reviewed
- Jorge Jimenez, "Next Generation Post Processing in Call of Duty: Advanced Warfare", SIGGRAPH 2014 Advances course, deck v18: https://www.iryoku.com/downloads/Next-Generation-Post-Processing-in-Call-of-Duty-Advanced-Warfare-v18.pptx (retrieved 2026-12-22; slide and note XML text of all 171 slides and 129 notes, extracted earlier in this session by the FLT agent with HTTP range reads into a scratchpad folder; that extracted text was reread, nothing new downloaded, nothing executed; revision v18; licence not stated, © Activision / the author; status done for motion blur, DoF, sampling and the performance slide)
- Guillaume Abadie, "A Life of a Bokeh", SIGGRAPH 2018 Advances course (Unreal Engine 4.20 DoF): https://advances.realtimerendering.com/s2018/2018-08-13-SIGGRAPH-A-Life-of-a-Bokeh.pptx (retrieved 2026-12-22; 150 MB PPTX, only slide and note XML read with HTTP range requests into a new scratchpad folder `clones/abadie2018`, nothing executed; revision as hosted; licence not stated, © Epic Games, images © Lucasfilm; status done, 166 slides incl. bonus and profiler dumps)
- Tomasz Stachowiak and Yasin Uludag, "Stochastic Screen-Space Reflections", SIGGRAPH 2015 Advances course (Frostbite): https://advances.realtimerendering.com/s2015/Stochastic%20Screen-Space%20Reflections.pptx (retrieved 2026-12-22; 58 MB PPTX, slide and note XML read with HTTP range requests into `clones/stachowiak2015`, nothing executed; revision as hosted; licence not stated, © Electronic Arts; status done)
- Tiago Sousa, "CryENGINE 3 Graphics Gems", SIGGRAPH 2013 Advances course: https://advances.realtimerendering.com/s2013/Sousa_Graphics_Gems_CryENGINE3.pptx (retrieved 2026-12-22; 32 MB PPTX, slide and note XML read with HTTP range requests into `clones/sousa2013`, nothing executed; revision as hosted; licence not stated, © Crytek; status done for DoF and motion blur, MSAA and SMAA 1TX parts skimmed only)
- Unity HDRP 17.7 depth of field (non physically based path), motion blur and post quality defaults: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/PostProcessing/Shaders/DepthOfFieldTileMax.compute`, `DepthOfFieldGather.compute`, `DepthOfFieldKernel.compute`, `Runtime/PostProcessing/Components/DepthOfField.cs`, `Runtime/RenderPipeline/HDRenderPipeline.PostProcess.cs`, `Runtime/RenderPipeline/GlobalPostProcessingQualitySettings.cs` (retrieved 2026-12-22; revision 17.7.0; licence Unity Companion License; status done)
- Unity HDRP 17.7 SSR PBR accumulation: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/Lighting/ScreenSpaceLighting/ScreenSpaceReflections.compute`, `ScreenSpaceReflection.cs` (retrieved 2026-12-22; revision 17.7.0; licence Unity Companion License; status done for sampling, reuse and mip selection)
- Unity URP 17.7 SSR roughness and contact hardening: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/ShaderLibrary/ScreenSpaceReflectionCommon.hlsl`, `ShaderLibrary/ComputeScreenSpaceReflection.hlsl`, `Runtime/RendererFeatures/ScreenSpaceReflectionRendererFeature/ScreenSpaceReflectionVolumeSettings.cs`, `ScreenSpaceReflectionPass.cs` (retrieved 2026-12-22; revision 17.7.0 sha1 247aa70; licence Unity Companion License; status done)

All deck figures below are the authors' own profiler numbers; no driver versions are given in any deck. Deck text
was read as untrusted data; slide numbers are those of the hosted files.

## Findings

### DMR2-F01: CoD:AW motion blur: 20x20 tiles, separable tile max, velocity and depth packed in one R11G11B10 texture; 0.52 ms on Xbox One
- Topics: motion-blur, formats, downsampling
- Claim: Jimenez builds on McGuire 2012/2013 and Sousa 2013: Tile Max over 20x20-pixel tiles, a 3x3 Tile Neighborhood max, then a full-resolution variable-width blur along the tile velocity. Tile max runs separably (a horizontal pass that collapses 20 columns, then a vertical pass that collapses 20 rows). Velocity and depth are packed together into R11G11B10, cutting fetches per blur sample from three (color, velocity, depth) to two; tile coordinates are dithered against tiling artifacts and read with point sampling. Cost: 0.52 ms on Xbox One in a "Running" shot (resolution not stated on the slide).
- Mechanism: per-sample cost is fetch-bound, so packing two inputs into one 32-bit texel removes a third of the fetches; the separable reduction keeps each tile pass short.
- Conditions: helps wherever the blur loop dominates; R11G11B10 has no sign bit, so a signed velocity needs a bias or a magnitude-only encoding (Sousa stores |V| in R8G8, F15). Point-sampled tile reads prevent velocity bleeding across tile borders.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: HDRP Motion Blur has tiles (DMR-F10) but uses separate motion-vector and depth textures; URP Motion Blur has no tiles (URS-F13). Packing is a custom implementation.
- Verify: RenderDoc fetch count per invocation of the blur pass before and after packing.
- Evidence: E2 (deck slides 41-43, 86, 137; console timing without resolution).
- Sources: Jimenez 2014 v18 slides 41-43, 86, 137.
- Overlaps: DMR-F09 (McGuire tiles, k = max blur radius) agrees; DMR-F10 HDRP tile size 32 differs from 20 by design, no contradiction.

### DMR2-F02: Motion blur min/max tiles split pixels into early-exit, plain color average and full scatter-as-gather
- Topics: motion-blur, filtering
- Claim: tiling both the maximum and the minimum velocity lets each tile pick one of three paths: early exit where velocity is tiny, a plain color average along the vector where max minus min is small (no depth or velocity tests), and the full depth-aware scatter-as-gather elsewhere; the full filter converges to the color average when max equals min. Jimenez's filter also uses two weight cases instead of McGuire's three and accumulates foreground and background into one float4 sum, which saves VGPRs because only one blur direction is modelled.
- Mechanism: uniform-motion tiles (camera pans) skip the per-sample depth compare and velocity compare ALU; fewer live registers raise occupancy on GCN-class GPUs.
- Conditions: pays in camera-driven motion and static views; scenes full of crossing object motion stay on the slow path. One blur direction per pixel cannot model foreground and background moving differently.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: HDRP Motion Blur implements the same three-way split (early-out, fast path, slow path; DMR-F10). URP: custom implementation needed.
- Verify: tile class debug view (the deck shows blue/green/red tiles); GPU time pan vs mixed motion.
- Evidence: E2 (deck slides 66, 73-75 notes, 85).
- Sources: Jimenez 2014 v18 slides 66, 85 and notes 73-74.
- Overlaps: DMR-F10 agrees and confirms HDRP ships it.

### DMR2-F03: Smoother motion blur gradients at no extra taps: two-weight depth compare, renormalized background and mirrored sample pairs
- Topics: motion-blur, filtering
- Claim: Jimenez's sample weight is the dot product of a soft depth compare returning (background, foreground) weights that sum to one and a soft spread compare of offset against the centre and sample blur lengths; the centre tap is treated as background and fills the remaining weight (out = sum.rgb + (1 - sum.w) * centre). Samples are taken in mirrored left/right pairs, and swapping pair weights blurs the known background on the outer side as much as the reconstructed one on the inner side.
- Mechanism: the pair structure already exists in a bidirectional gather, so the mirror costs a few selects, no fetches; the renormalization removes the step between inner and outer blur.
- Conditions: pure quality change; it hides the sharp-to-blurred background seam on detailed backgrounds. With non-uniform (jittered) sample offsets the spread compare must allow offsets below one sample, else foreground bleeds.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: custom implementation needed (neither URP nor HDRP motion blur mirrors weights; HDRP uses McGuire-style classification per DMR-F10).
- Verify: image diff against a reference accumulation render of a pan past a detailed background.
- Evidence: E2 (deck slides 48-75, 81-82, images only, no timing).
- Sources: Jimenez 2014 v18 slides 48-75, 81-82.
- Overlaps: none in DMR; adds quality context to DMR-F09.

### DMR2-F04: Noise choice for undersampled gathers: random for heavy undersampling, 2x2 checkerboard dither as a finisher, interleaved gradient noise for stability
- Topics: temporal, filtering, motion-blur, dof
- Claim: Jimenez found random per-pixel offsets best when heavily undersampling (DoF), a simple 2x2 checkerboard dither best for filling small gaps (motion blur), and interleaved gradient noise (IGN) a middle ground that stays temporally coherent for constant motion. With temporal supersampling the IGN can be offset per frame for an effective 2x sample count. For a smooth, low-detail look and about 8 samples a fixed uniform kernel can beat noise (banding preferred to noise).
- Mechanism: noise trades banding for high-frequency error that TAA or a median removes; IGN's interleaved gradients rotate kernels smoothly under motion instead of flickering.
- Conditions: noise without a temporal resolve or post-filter only adds grain (FLT-F29); IGN-rotated kernels need TAA or a high frame rate to read as more samples.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: built in where used: URP Camera Motion Blur offsets taps by `InterleavedGradientNoise` (CameraMotionBlur.shader line 117); core `Random.hlsl` line 93 defines it. Choice for custom effects is the author's.
- Verify: still-frame and moving-frame captures with TAA on and off; temporal flicker metric.
- Evidence: E2 (deck slides 77-83, 122-136); E4 for the URP call site.
- Sources: Jimenez 2014 v18 slides 77-83, 122-136; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/Shaders/PostProcessing/CameraMotionBlur.shader:117`; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.core/ShaderLibrary/Random.hlsl:93`.
- Overlaps: FLT-F29 (stochastic kernels need temporal accumulation) agrees; URS-F13 agrees on IGN offsets.

### DMR2-F05: CoD:AW bokeh DoF: one half-resolution 49-tap pass handles near and far as two layers per tile; 1.27 ms on Xbox One
- Topics: dof, filtering, formats
- Claim: instead of separate near and far fields, every pixel's samples are split into foreground and background relative to the tile's closest depth (smooth ramp, about 100 inches), each layer is accumulated, and the foreground alpha (normalized by sample count and the tile-max CoC sample alpha) blends them. Passes: Tile Max (closest depth and max CoC) and 3x3 Tile Neighborhood; one fused prepare pass (downsample, prefilter, presort); a 49-tap circular main filter at half resolution; a 3x3 median; an upsample. The presort pass writes CoC and the two layer weights to R11G11B10 so the main loop does less ALU and holds fewer VGPRs. Cost: 1.27 ms on Xbox One in a "Portrait" shot (resolution not stated).
- Mechanism: per-sample alpha 1/(pi CoC^2) keeps energy like a scatter; precomputing it per pixel turns 49 per-sample evaluations into 49 fetches.
- Conditions: separable hexagon/octagon filters were rejected because they cannot do scatter-as-gather; the far field grows centred, the near field grows outward (alpha x2), which fattens shapes for large CoC.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: URP Bokeh DoF gathers 43 taps at half resolution with near/far weights but no tiles, presort or median (URS-F12, URR-F20); custom implementation needed for the layered approach.
- Verify: GPU time of main pass vs a variant that computes CoC weights per sample; RenderDoc register count.
- Evidence: E2 (deck slides 88-105, 137).
- Sources: Jimenez 2014 v18 slides 88-105, 137, notes 79-93.
- Overlaps: DMR-F03 (FidelityFX: separate near and far passes) differs in layout, not in principle; no contradiction.

### DMR2-F06: Fight DoF undersampling before and after the gather: 9-tap bilateral prefilter, Karis weighting, 3x3 median at half resolution
- Topics: dof, filtering
- Claim: Jimenez prefilters color with a circular 9-tap bilateral filter whose radius follows the centre CoC and roughly matches the main kernel's sample spacing (blur allowed only within the same layer), applies a Karis-style luma weight there against fireflies (with a strength tweak trading stability for bokeh contrast), and post-filters the half-resolution result with a 3x3 median (min3/max3/med3 friendly). A median beats a max filter because it does not grow highlights. Abadie keeps the median and offers a 3x3 max as the cheaper option for limited hardware (Sousa's choice).
- Mechanism: the prefilter widens each of the 49 samples' footprints without breaking depth/CoC meaning; the median removes isolated undersampling spikes in one cheap pass.
- Conditions: color can be prefiltered but depth and CoC cannot (a second blur pass loses their meaning). Measured post-filter cost (Abadie, PS4 Pro, 960x540): Median3x3 0.11 ms per layer, Max3x3 with tile early-out 0.04 (foreground) to 0.10 ms (background).
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: URP Bokeh has a 4-tap tent post-blur, no median (URS-F12); custom implementation needed.
- Verify: image diff of bokeh highlights; per-pass GPU time.
- Evidence: E2 (Jimenez slides 107-112; Abadie slides 46, 135, 143).
- Sources: Jimenez 2014 v18 slides 107-112; Abadie 2018 slides 46, 135, 143.
- Overlaps: FLT-F12 (Karis average on first downsample) agrees; FLT-F26 bilateral notes agree.

### DMR2-F07: DoF tap fetches: bilinear bleeds across CoC edges; CoC premultiply needs RGBA16; point sampling with random offsets avoids both
- Topics: dof, formats, filtering
- Claim: bilinear color fetches in a DoF gather bleed sharp background into blurred foreground and back. The usual fix, CoC premultiply, fails for in-between cases, needs RGBA16 targets (more memory, less precision per value) and breaks color-only fast loops. CoD:AW samples color and presort data with point sampling plus a per-pixel randomized kernel offset scaled by CoC, and uses bilinear only on fast (color-only) tiles; a variant taking the minimum weight over a Gather4 footprint cost about 0.3 ms on Xbox One because it triples presort fetches. HDRP's physically based DoF makes the same trade (point sampling at Half or Full, bilinear at Quarter).
- Mechanism: point fetches never mix two layers in one texel; the random offset hides the resulting blockiness as noise for the median and TAA to remove.
- Conditions: at quarter resolution point sampling looks blocky, so bilinear is accepted there (Unity's own source comment).
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: built in for HDRP physically based DoF (`FORCE_POINT_SAMPLING` unless Quarter); URP Bokeh prefilter uses Gather/bilinear into RGBA16F (URR-F20).
- Verify: zoomed captures at focus transitions; GPU time with each sampler.
- Evidence: E2 (Jimenez slides 113-116); E4 (HDRP keyword).
- Sources: Jimenez 2014 v18 slides 113-116; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/HDRenderPipeline.PostProcess.cs:2904-2913`.
- Overlaps: URR-F20 (Bokeh prefilter always RGBA16F) consistent with the premultiply cost noted here.

### DMR2-F08: DoF tile classes and ring counts: color-only loop, color-plus-data loop, early exit, and 1 to 3 rings by CoC
- Topics: dof, filtering
- Claim: Jimenez reuses the motion-blur tiling: per tile, early exit (in focus), a color-only loop (uniform CoC, bilinear allowed) or the full color-plus-data loop; and the number of kernel rings follows the tile CoC (1, 2 or 3 rings, after Valient 2013). Half resolution work is fused: one pass picks the furthest depth of each 2x2 block (less half-res haloing), prefilters and presorts; the main pass writes color to R11G11B10 and alpha to R8, both median-filtered; the upsample runs a small 9-tap full-resolution filter, temporally dithered down to 5 taps, and blends it with the half-res result by factors from full-res CoC and tile-max CoC.
- Mechanism: ring count scales taps with the needed radius (rings x points per ring); the color-only loop skips the presort fetch per sample.
- Conditions: ring reduction pays when most of the screen has small CoC; the full-res 9-tap pass keeps slightly defocused edges sharp, which half resolution alone cannot.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: HDRP physically based DoF has slow/fast tiles and adaptive sampling (DMR-F11); HDRP non-PB DoF has tile lists (DMR2-F18); URP Bokeh has none (custom).
- Verify: tile class debug output; GPU time vs focus distance.
- Evidence: E2 (deck slides 117-119; no per-pass timings).
- Sources: Jimenez 2014 v18 slides 117-119.
- Overlaps: DMR-F02 and DMR-F11 agree on tile classification.

### DMR2-F09: Unreal 4.20 DoF layout: before TAA, half-res setup and its own TAA, 8x8 CoC tiles of half-res pixels, separate fgd and bgd gathers
- Topics: dof, temporal, compute
- Claim: Abadie's DoF runs before the main TAA (scene color and depth still match 1:1, and TAA serves as the final DoF post-filter). Passes: full-res CoC and CoC-bilateral downsample to half res; a half-res TAA pass only to stabilize color (bilateral, history rejection by CoC); CoC flatten to 8x8 tiles of half-res pixels (1/16 of full dimensions) storing min and max CoC for foreground and background, one compute pass with 8x8 groups using wave min/max intrinsics; CoC dilate in one or more scatter-as-gather passes over tiles; a mip reduce; separate foreground, hole-fill and background gathers with post-filters; full-res recombine. Tile passes are cheap: flatten 0.06 ms and four dilates 0.07 ms on PS4 Pro at 1080p.
- Mechanism: 8x8 tiles of half-res pixels keep the dilate affordable even though it must test every neighbour tile against the max kernel radius.
- Conditions: running before TAA means full-res inputs are still jittered and flickering (F13); a DoF that runs after TAA sees stable input but blurs TAA's output.
- Applies to: all pipelines; desktop and console; compute with wave intrinsics (fallback without).
- Unity 6.7: URP runs DoF before TAA and the temporal upscaler (URR-F01); HDRP DoF has its own CoC tiles and a TAA pass in physically based mode (DMR-F11). The Unreal layout as a whole is custom.
- Verify: GPU capture: tile pass times should stay near 0.1 ms; gathers dominate.
- Evidence: E2 (deck slides 14-29, 135, notes 28-50).
- Sources: Abadie 2018 slides 14-29, 135.
- Overlaps: URR-F01 order agrees with Abadie's "DoF before TAA".

### DMR2-F10: Gather DoF measured: old UE4 12.09 ms vs new 1.59 ms on a GTX 1080 at 1080p; PS4 Pro 1080p ladder from 5.50 to 1.59 ms
- Topics: dof, measurement
- Claim: on one shot, Abadie reports the previous circle DoF at 12.09 ms on a GTX 1080 at 1080p (9.14 ms of it in a full-res recombine, 2.76 ms in apply) and the new DoF at 1.59 ms with every feature on. On PS4 Pro at 1080p the same shot costs 5.50 ms with all features; 4.29 ms without slight out-of-focus and the separate hole-fill pass (-1.31); 4.17 without bokeh shape simulation (-0.12); 4.06 without scatter occlusion (-0.11); 2.67 with 3 rings instead of 4, no density changes, low quality R11G11B10 gathers and max 3x3 post-filter (-1.39); 2.34 without hybrid scattering (-0.33); 1.86 with the CoC range clamped from [-15;15] to [-6;6] (units as in the profiler label); 1.59 with 2-ring fast tiles. At 4K: GTX 1080 5.87 ms, Titan V 3.38 ms (all features); a hard close-up 7.47 ms on GTX 1080 at 4K (3.78 ms in the background gather).
- Mechanism: the half-res background gather (2.01 ms of 4.17 on PS4 Pro) and the full-res recombine (0.47 to 1.05 ms) dominate; tile, reduce and LUT passes are under 0.2 ms each.
- Conditions: single scene per platform, author's profiler, API and driver not stated; the ladder shows which features cost, not universal ratios.
- Applies to: Unreal Engine 4.20 implementation; PS4 Pro, GTX 1080, Titan V.
- Unity 6.7: not comparable directly; use as budget guidance for HDRP DoF quality levels and custom URP DoF.
- Verify: same ladder on target hardware with Unity markers per pass.
- Evidence: E2 (profiler dumps in deck slides 134-158, 160-161).
- Sources: Abadie 2018 slides 8, 134-158, 160-161, notes 266-306.
- Overlaps: rendering-engine/post-processing.md (DoF is among the costliest effects) agrees; no existing figure contradicted.

### DMR2-F11: Clamping the max DoF radius saves time mainly by turning tiles into fast tiles; fast gathers can use 2 rings and R11G11B10
- Topics: dof, bandwidth
- Claim: Abadie explains the 2.34 to 1.86 ms step: a smaller CoC limit makes more background tiles hold nearly uniform CoC, so they take the fast gather (plain RGB sum, bilinear sampler allowed, CoC error tolerance 5%) instead of the ALU-heavy scatter-as-gather; the kernel radius itself matters less. Fast tiles can gather with 2 rings (further -0.27 ms). A permutation that reads R11G11B10 color with CoC in a separate texture "can up to half" the gather cost on bandwidth-limited hardware when most tiles are fast.
- Mechanism: classification removes per-sample intersection math; a 4-byte color format halves fetch bytes against RGBA16F.
- Conditions: a radius clamp changes the look (less background blur); fast-tile ratio depends on scene depth variety, so the saving is scene dependent.
- Applies to: all pipelines; bandwidth-limited GPUs gain most from the format change.
- Unity 6.7: HDRP physically based DoF exposes the CoC limit and adaptive sampling (DMR-F11, UDC-F29); URP Bokeh's radius is fixed at about 14 source pixels (URR-F20).
- Verify: count of fast vs slow tiles (debug view) against GPU time while sweeping the max radius.
- Evidence: E2 (deck slides 31, 144-149, notes 292-296).
- Sources: Abadie 2018 slides 31, 144-149.
- Overlaps: DMR-F02 and F11 (tile classification) agree; adds the cause of the saving.

### DMR2-F12: Descending ring bucketing: gather the largest ring first into two buckets for plausible occlusion at a low register cost
- Topics: dof, filtering
- Claim: because background CoC grows monotonically with depth, samples on the outer rings can only belong to far geometry; Abadie gathers ring by ring from the largest, keeps a "current" and a "previous" bucket (color, CoC, weight), sorts each sample into one by comparing its CoC to a bordering radius, and after each ring merges current into previous with premultiplied blending whose opacity comes from the fraction of hits and the average CoC difference. Where sampling density must change (small CoC near a large one), the kernel is shrunk mid-gather and only the previous bucket weight is rescaled, so no per-sample weights are needed. Abadie calls the result ALU bound with a low VGPR footprint.
- Mechanism: an approximate front-to-back order without sorting; two buckets keep register pressure low so occupancy stays high.
- Conditions: density changes fix sparse sampling of nearby small-CoC detail but add cost (disabling them with 3 rings saved 1.39 ms with other cuts, F10); without them close details alias.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: custom implementation needed (no Unity DoF uses ring bucketing).
- Verify: occlusion test scene (far bokeh behind near defocused object); register count in RGP or PIX.
- Evidence: E2 (deck slides 32-41, 56-66).
- Sources: Abadie 2018 slides 32-41, 56-66.
- Overlaps: DMR-F03 (FidelityFX far-field outside-in ring gather, cites Abadie) agrees.

### DMR2-F13: A CoC-aware mip "reduce" pass lets the gather pick a mip by kernel size: fewer artifacts at 4K and better cache hits
- Topics: dof, downsampling, bandwidth, compute
- Claim: Abadie builds a small mip chain of the half-res color (rarely more than 4 levels) with CoC-bilateral weights and HDR (Karis-style) weighting; the gather selects the mip from its kernel spacing. This removes undersampling that appears when resolution or blur radius grows without adding samples, and improves memory coherency for large radii. The reduce is one 8x8 compute pass; lane swizzles instead of LDS saved up to 30% of it on GCN. Measured 0.13 ms (2 mips, 960x540) on PS4 Pro and 0.26 ms (3 mips) on GTX 1080 at 4K.
- Mechanism: sampling a coarser mip turns a sparse wide gather into a dense narrow one, so cache lines are reused.
- Conditions: higher mips blur bokeh edges; scattered highlights must be removed from the chain first (F14).
- Applies to: all pipelines; compute-capable GPUs.
- Unity 6.7: HDRP non-PB DoF also reads a CoC-chosen mip of the far layer, capped at mip 4, 3 or 2 for Full, Half, Quarter (DMR2-F18); URP Bokeh does not.
- Verify: GPU cache hit rate (Nsight, RGP) of the gather with and without mips at large CoC.
- Evidence: E2 (deck slides 49-53, 135, 156).
- Sources: Abadie 2018 slides 49-53, 135, 156; notes 96-106.
- Overlaps: DMR-F04 (FidelityFX inner rings from coarser MIPs) agrees; FLT-F25 agrees.

### DMR2-F14: Hybrid DoF: scatter only bright isolated pixels as sprites by indirect draw; gather everything else
- Topics: dof, bandwidth
- Claim: following Kawase 2015, Abadie's reduce pass compares each half-res pixel to its neighbours in a quarter-res buffer (4 samples), moves color that stands out by a threshold into an indirect scatter list (energy kept: gather gets color x (1 - f), scatter gets color x f), and draws one sprite per 2x2 group with an indirect draw, RectList topology where the API exposes it. Scattered bokeh are occluded by a variance test on the gathered CoC mean and variance (a VSM-style buffer written by the gather). Constant cost of the feature: about 0.08 ms (reduce and quarter-res downsample); scatter draws 0.08 to 0.25 ms per layer on PS4 Pro at 1080p; occlusion test 0.11 ms; bokeh shape on scatter only 0.12 ms.
- Mechanism: scatter cost follows the number of highlights, not screen area; the gather keeps the bulk cheap.
- Conditions: many highlights (night city, foliage glints) make sprite count and overdraw spike; indirect args keep the CPU out of the loop.
- Applies to: all pipelines; GPUs with indirect draw; RectList is console-only per the deck.
- Unity 6.7: neither URP nor HDRP scatters bokeh sprites (HDRP indirect dispatch is for gather tiles, DMR2-F18); custom implementation needed (`Graphics.RenderPrimitivesIndirect` or `CommandBuffer.DrawProceduralIndirect`).
- Verify: count of scattered sprites per frame (readback of the indirect args in a debug build) vs GPU time.
- Evidence: E2 (deck slides 69-90, 136-145).
- Sources: Abadie 2018 slides 69-90, 136-145.
- Overlaps: none in DMR (DMR-F03 covers gather only).

### DMR2-F15: CryENGINE DoF: separable flexible kernel, 49 + 9 taps at half resolution, 0.52 ms vs 1.31 ms for a 144-tap reference on an HD 7970 at 1080p
- Topics: dof, filtering, formats
- Claim: Sousa's DoF runs at half resolution with R11G11B10F scene color and R8G8 CoC: pass one gathers an NxN (7x7 = 49) kernel shaped as a disc or n-gon by concentric mapping, pass two a 3x3 (9-tap) "flood fill" of the same shape, 441 effective taps, 0.426 + 0.094 = 0.52 ms; a 144-tap single pass cost 1.31 ms (AMD 7970, 1080p). Near and far fields share one pass using tile min/max CoC (R8G8) with dynamic branching; the tile downscale is folded into the bloom downscale. Far field is premultiplied by CoC and upscaled with a 4-tap bilateral plus bicubic; near field upscaled freely with a non-linear blend.
- Mechanism: the second small pass convolves the first, so taps multiply rather than add; folding the downscale into bloom saves a full-screen read.
- Conditions: separable passes lose per-sample CoC meaning, so this cannot do scatter-as-gather (Jimenez rejected it for that reason, F05); linear blending of the fields looks like a frequency mix.
- Applies to: all pipelines; all GPUs; all APIs.
- Unity 6.7: HDRP non-PB DoF uses a single NxN parametric kernel per field; its kernel shader also contains a `KParametricFloodfillKernel` that no 17.7 C# code dispatches (DMR2-F18). URP: custom.
- Verify: GPU time per pass; compare against one pass with N^2 taps.
- Evidence: E2 (deck slides 33-44, 54; timings with GPU and resolution, driver not stated).
- Sources: Sousa 2013 slides 33, 38-39, 41-44, 54.
- Overlaps: FLT-F01 (separable trade-off) agrees.

### DMR2-F16: CryENGINE motion blur: separable 2 x 6 taps (36 effective) in 0.472 ms on an HD 7970 at 1080p; velocity magnitude and 8-bit depth packed in R8G8
- Topics: motion-blur, formats
- Claim: Sousa vectorizes McGuire's per-sample weights into a few multiply-adds, runs the reconstruction filter in two passes of 6 taps each (0.236 ms each, 36 effective taps), reads R11G11B10F scene color and an R8G8 texture holding |V| and 8-bit depth, writes object velocity into the G-buffer only for moving objects (R8G8, gamma-2 encoded, composited with camera velocity). He notes fat formats sample bilinear at half rate on GCN while point sampling is full rate but aliases, and orders DoF before motion blur because motion blur relies on geometry data and adds less error last.
- Mechanism: packed small formats halve fetch bytes; two short passes give 36 effective taps for 12 fetches.
- Conditions: 8-bit depth and gamma-2 velocity lose precision (the deck calls it insufficient but rarely noticeable); separable motion blur assumes the blur direction holds over both passes.
- Applies to: all pipelines; GCN-era rate note applies to AMD GCN, other GPUs differ.
- Unity 6.7: URP orders DoF before motion blur (URR-F01); URP motion blur is single-pass, 4 to 8 point taps (URS-F13); HDRP 4/8/12 samples by quality (GlobalPostProcessingQualitySettings.cs lines 98-100). Packing is custom.
- Verify: fetch bytes per pixel in RenderDoc; GPU time per pass.
- Evidence: E2 (deck slides 14, 50-54; timings with GPU and resolution).
- Sources: Sousa 2013 slides 14, 49-54; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/GlobalPostProcessingQualitySettings.cs:98-100`.
- Overlaps: DMR-F09 agrees; URR-F01 order agrees with Sousa's DoF-then-MB.

### DMR2-F17: Stochastic SSR: tile classification with 1/8-resolution tracer rays, then indirect dispatch of Hi-Z rays for smooth and linear marches for rough pixels
- Topics: screen-space, compute
- Claim: Frostbite's SSR first shoots tracer rays at 1/8 resolution per tile, estimates whether anything is hit and the perceptual variance, and allocates a ray count per tile between user min and max, skipping tiles with no hits. An indirect compute pass then classifies pixels: smooth ones (the slide uses Disney roughness below 20% as the HQ threshold) get the exact hierarchical min-Z traversal; rough ones get a cheap linear march that may skip thin objects, since their result is heavily filtered anyway. All passes are compute and can run async.
- Mechanism: ray budget follows estimated noise; exact intersection only where blur cannot hide error.
- Conditions: helps scenes with mixed roughness and much non-reflective area; tracer rays can miss small reflective features, so a tile may be skipped wrongly.
- Applies to: all pipelines; compute-capable GPUs.
- Unity 6.7: HDRP SSR is stencil-gated, one ray per pixel, Hi-Z for all (DMR-F27); URP SSR chooses Hi-Z or Linear per preset, not per pixel (DMR-F07). Custom implementation needed.
- Verify: per-pass GPU time and dispatched group count (indirect args) on a mostly matte scene.
- Evidence: E2 (deck slides 33-42, notes 42-60).
- Sources: Stachowiak 2015 slides 33-42.
- Overlaps: DMR-F06 (FidelityFX SSSR, which derives from this talk) agrees.

### DMR2-F18: HDRP 17.7 non-physical DoF: 8x8 tile lists drive indirect gathers; NxN kernel whose N grows with resolution; High quality defaults to Full resolution
- Topics: dof, compute, unity-compat
- Claim: HDRP's manual-range DoF reduces near and far CoC per 8x8 tile in groupshared memory and appends tiles with CoC > 0 to near and far lists, counting them into indirect dispatch arguments; the gather then runs only over listed tiles (USE_TILES, off in single-pass XR). The gather loops over N x N taps of a GPU-built parametric bokeh kernel; N = ceil(sample count x (viewport height / 1080) x (2 / resolution divisor)), minimum 3. Far gathers read a CoC-chosen mip (max 4, 3, 2 for Full, Half, Quarter). New-asset quality defaults: near N 3/5/8, far N 4/7/14, resolution Quarter/Half/Full for Low/Medium/High. Theory from that formula: High at 1080p Full gives far N = 28, i.e. 784 taps per far-tile pixel; High at 1080p Full gives near N = 16 (256 taps); Medium at 1080p Half gives 25 near / 49 far taps per half-res pixel; Medium at 4K Half doubles N (100 / 196 taps).
- Mechanism: indirect dispatch removes in-focus tiles from the gather; N scales with resolution so the bokeh keeps its look, which makes cost grow faster than pixel count.
- Conditions: the Full default at High is costly for games (the enum's doc comment says Full is for beauty shots or film); lowering far sample count or resolution cuts taps quadratically.
- Applies to: HDRP; desktop, console (shader `only_renderers` excludes GLES and WebGPU); compute.
- Unity 6.7: built in (HDRP Depth of Field, Manual or Use Physical Camera without Physically Based; Quality, Near/Far Sample Count, Resolution).
- Verify: HDRP profiler markers for DoF gather; RenderDoc indirect args for tile counts; GPU time at Medium vs High.
- Evidence: E4 (source); tap counts are theory derived from the source formula.
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/PostProcessing/Shaders/DepthOfFieldTileMax.compute:21-31`, `:34-90`; `.../DepthOfFieldGather.compute:10-12`, `:45`, `:66-90`, `:109`, `:119`; `.../DepthOfFieldKernel.compute:6-9`; `.../Runtime/RenderPipeline/HDRenderPipeline.PostProcess.cs:2773-2785`, `:2949-2962`, `:3027-3031`, `:3304-3319`, `:3382-3383`; `.../Runtime/RenderPipeline/GlobalPostProcessingQualitySettings.cs:65-83`; `.../Runtime/PostProcessing/Components/DepthOfField.cs:34-50`, `:317-331`.
- Overlaps: DMR-F11 says HDRP DoF resolution is "Quarter or Half"; the 17.7 enum also has Full (= 1) and new assets default High to Full: correct DMR-F11.

### DMR2-F19: Ray reuse: resolve each pixel from its neighbours' hits weighted by local BRDF/PDF and normalized; 4 resolve samples cost half of 4 rays
- Topics: screen-space, filtering, temporal
- Claim: Stachowiak traces few rays (as low as one per half-res pixel), stores only hit points and PDFs, and resolves at full resolution by reusing 4 neighbouring hits, each weighted by the local pixel's BRDF over the ray's original PDF; dividing by the sum of weights (with the pre-integrated FG term applied after the temporal filter) removes the speckles naive reuse produces. Sparse half-res tracing plus full-res resolve keeps per-pixel normals and roughness. PS4, Frostbite testbed, 1600x900, all pixels reflective, bias 0.7: 4 resolve samples x 1 ray = 2.19 ms; 4 x 2 rays = 3.34 ms; 1 resolve x 4 rays = 4.41 ms. With 4 resolve samples the resolve is the largest pass (0.81 and 1.46 ms); with 4 rays and 1 resolve, ray allocation (1.06 ms) and Hi-Z tracing (0.91 ms) grow instead.
- Mechanism: neighbouring pixels usually share visibility, so one ray serves several BRDFs; normalization makes the weights integrate to one.
- Conditions: reuse assumes similar visibility; at depth or normal discontinuities it blurs across features. The listed per-pass times sum to 0.1 to 0.4 ms less than the stated totals (2.08 / 3.25 / 3.98 ms); totals are kept as published.
- Applies to: all pipelines; compute-capable GPUs.
- Unity 6.7: HDRP SSR PBR accumulation reuses a 5-tap cross of neighbour hits normalized by weight, but weights each by the neighbour's own value/PDF rather than the centre BRDF (DMR2-F21); URP has no stochastic SSR.
- Verify: SSR-only captures with 1 vs 4 resolve samples; GPU time per pass.
- Evidence: E2 (deck slides 45-66, 75, 87).
- Sources: Stachowiak 2015 slides 45-66, 75, 87, notes 66-108.
- Overlaps: DMR-F06 (SSSR per-quad ray budget) agrees; DMR-F21 (temporal accumulation) agrees.

### DMR2-F20: SSR bias knob: truncated GGX sampling plus pre-blurred color mips; one parameter that also speeds tracing and the resolve
- Topics: screen-space, filtering, bandwidth
- Claim: Frostbite shifts importance samples toward the mirror direction (truncated distribution, renormalized by the resolve) and compensates with filtered importance sampling: a cone-footprint estimate from roughness, hit distance and elongation picks a mip of a pre-blurred color pyramid. One bias value (0.7 shipped in the testbed) drives both; raising it makes rays more coherent and fetches smaller mips. The 2x2 multi-pixel resolve shares rays and fetches only the min and max mip of the four pixels and interpolates ("mip anchor"), 2 color fetches instead of 4, at four times the accumulator VGPRs (two or three waves were enough). At grazing angles the cone is shrunk to avoid over-blur.
- Mechanism: coherent rays diverge less; smaller mips cut bandwidth; shared ray data is fetched once per quad.
- Conditions: too much bias leaks and loses specular elongation; 2x2 reuse produces 2x2 noise that TAA reads as detail, so target pixels are spread and jittered.
- Applies to: all pipelines; compute-capable GPUs.
- Unity 6.7: HDRP PBR mode has a bias factor (`biasFactor`, default 0.5) on VNDF sampling (DMR2-F21); URP picks a blur mip from roughness (DMR2-F22).
- Verify: GPU time and image diff at bias 0, 0.5, 0.7.
- Evidence: E2 (deck slides 68-74, 84-88; no per-bias timing).
- Sources: Stachowiak 2015 slides 68-74, 84-88, notes 112-124.
- Overlaps: FLT-F25 (blend pyramid levels by per-pixel radius) agrees.

### DMR2-F21: HDRP 17.7 SSR PBR accumulation already uses VNDF sampling, a sample bias and a normalized 5-tap neighbour reuse, but reads hit color at mip 0
- Topics: screen-space, temporal, unity-compat
- Claim: in PBR accumulation mode HDRP importance-samples the GGX distribution of visible normals (the improvement Stachowiak listed as future work) with blue-noise sequences, biases the sample toward the mirror direction by `_SsrPBRBias` (Volume `biasFactor`, default 0.5), and in the accumulation pass sums the hits of the centre and 4 edge neighbours (diagonals skipped), each weighted by that neighbour's value/PDF ratio and divided by the weight sum, before temporal accumulation. Hit color is fetched at mip 0 in that path. The approximate mode instead picks a color-pyramid mip from roughness alone, without hit distance.
- Mechanism: reuse and bias cut noise per ray; mip-0 fetches keep detail but leave noise to accumulation; roughness-only mips cannot sharpen near contacts.
- Conditions: PBR mode costs history and accumulation passes and ghosts on fast motion (speed rejection kernels exist); approximate mode is cheaper but over-blurs contacts.
- Applies to: HDRP; desktop, console; compute.
- Unity 6.7: built in (HDRP Screen Space Reflection, Algorithm PBR Accumulation or Approximation).
- Verify: HDRP SSR debug views; GPU time of tracing, reprojection and accumulation markers per mode.
- Evidence: E4 (source).
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/Lighting/ScreenSpaceLighting/ScreenSpaceReflections.compute:115-125`, `:134-160`, `:176-192`, `:269-276`, `:278-298`, `:612`, `:642-676`; `.../ScreenSpaceReflection.cs:136-143`.
- Overlaps: DMR-F27 (approximate or accumulated PBR mode) agrees and gains detail.

### DMR2-F22: URP 6.7 SSR blurs rough reflections by mip, not by stochastic rays; optional contact hardening reads a blurred ray-distance chain
- Topics: screen-space, filtering, unity-compat
- Claim: URP converts perceptual roughness to a cone angle, then to a blur radius and a mip of the reflection color pyramid (box or Gaussian roughness filter), scaled so the screen-space blur in pixels holds across resolutions. Contact hardening (`contactHardeningScale`, default 0, off; needs a roughness filter) samples a mip chain of ray distance and validity to shrink the radius near contacts, in up to two refinement steps. This is the image-space "blur the sharp reflection" family that Stachowiak contrasts with stochastic tracing: one ray per pixel, no reuse, normals on rough surfaces are smeared by the blur.
- Mechanism: one ray per pixel and a mip fetch are cheap; contact hardening adds a ray-distance texture, its mips and two extra fetches per pixel.
- Conditions: good for mostly smooth or uniform-roughness scenes; detailed normal maps on rough surfaces lose definition. Enable contact hardening only where reflections meet their reflectors visibly.
- Applies to: URP; all URP-capable GPUs (Hi-Z needs compute).
- Unity 6.7: built in (Screen Space Reflection Volume: Roughness Filter, Roughness Scale, Contact Hardening Scale, Contact Distance Bias).
- Verify: Frame Debugger for the extra ray-distance target; GPU time with contact hardening 0 vs > 0.
- Evidence: E4 (source); comparison with Frostbite is E2 context.
- Sources: `<Unity install>/BuiltInPackages/com.unity.render-pipelines.universal/ShaderLibrary/ScreenSpaceReflectionCommon.hlsl:71-90`, `:102-127`, `:134-149`; `.../Runtime/RendererFeatures/ScreenSpaceReflectionRendererFeature/ScreenSpaceReflectionVolumeSettings.cs:50-59`, `:186-199`, `:248`; `.../ScreenSpaceReflectionPass.cs:180`, `:270`, `:653`.
- Overlaps: DMR-F07 (Box Blur and Gaussian roughness filters) agrees; contact hardening is new.

### DMR2-F23: Run a stabilizing TAA inside DoF and keep reduce and history at fixed resolution under dynamic resolution
- Topics: dof, temporal, upscaling
- Claim: in UE 4.19+ dynamic resolution changes every 8 frames (Fortnite at 60 Hz on console) and TAAU hides it, but DoF runs before TAAU at the changing resolution; its own half-res TAA history then loses detail on each change, which the blur amplifies. Abadie's fix temporally upsamples DoF's TAA and runs the reduce at a fixed resolution (both fixed cost) while every other DoF pass follows the dynamic resolution, so a heavy DoF frame drops resolution to fit budget.
- Mechanism: history resampling is the loss; fixing its resolution removes it while keeping dynamic cost elsewhere.
- Conditions: needed only with dynamic resolution plus a temporal DoF stage; costs a fixed slice of the budget.
- Applies to: all pipelines with dynamic resolution and temporal upscaling.
- Unity 6.7: URP DoF runs at render resolution before the temporal upscaler (URR-F01) and has no internal TAA; HDRP physically based DoF has its own TAA pass (DMR-F11) and an option for dynamic resolution with the upsampler after post (HDRenderPipeline.PostProcess.cs line 2922). Behaviour under resolution changes is unverified.
- Verify: toggle dynamic resolution in HDRP with Physically Based DoF and watch for detail pops on change frames.
- Evidence: E2 (deck slide 150, note 300).
- Sources: Abadie 2018 slide 150; `<Unity install>/BuiltInPackages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/HDRenderPipeline.PostProcess.cs:2922`.
- Overlaps: TMP-F17 (upscalers at the start of post) consistent.

## Rejected
- "Separable bokeh DoF is always cheaper": Sousa's separable filter is cheap (F15), but Jimenez rejected separable hexagon/octagon kernels because they cannot do per-sample scatter-as-gather; the saving holds only for a single-layer, premultiplied blur.
- Xbox One figures from Jimenez 2014 (motion blur 0.52 ms, DoF 1.27 ms) as per-resolution budgets: the slide states no resolution and no scene detail beyond "Running" and "Portrait"; kept only as orders of magnitude.
- Summing Stachowiak's per-pass PS4 SSR times to a total: the listed passes do not add up to the stated totals (F19); the deck may omit a pass. Totals kept as published.

## Open questions
- HDRP non-PB DoF at High (Full resolution, far N = 28 at 1080p by the source formula): what does it cost on a mid-range GPU? PRB probe candidate; also whether shipped HDRP templates override the Full default.
- Why does HDRP 17.7 keep `KParametricFloodfillKernel` (Sousa-style second pass) without dispatching it? Dead code or a removed option.
- HDRP SSR PBR reuse weights neighbours by their own value/PDF, not by the centre BRDF as in Stachowiak: is the resulting normal smearing visible on high-frequency normal maps? Needs an image comparison.
- Kawase 2015 "Making your bokeh fascinating" (hybrid scatter origin) and Guertin/McGuire 2014 (the "McGuire2013" filter both decks build on) were not read; their figures may refine F14 and F02.

## Discovered sources
- Masaki Kawase, "Making your bokeh fascinating", SIGGRAPH 2015 course: https://www.siliconstudio.co.jp/rd/presentations/files/siggraph2015/06_MakingYourBokehFascinating_S2015_Kawase_EN.pdf (URL from Abadie's reference slide, truncated in the extracted text; filename unverified)
- Masaki Kawase, "Recipes for Optical Effect System Design" and "Lenses", SIGGRAPH 2015: https://www.siliconstudio.co.jp/rd/presentations/files/siggraph2015/09_RecipesOpticalEffectSystemDesign_S2015_Kawase_EN.pdf , https://www.siliconstudio.co.jp/rd/presentations/files/siggraph2015/04_Lenses_S2015_Kawase_EN.pdf (cited by Abadie)
- Michal Valient, "Killzone Shadow Fall Demo Postmortem" (2013) and "Reflections and Volumetrics of Killzone Shadow Fall" (SIGGRAPH 2014): ring reduction by CoC and image-space glossy SSR, cited by Jimenez and Stachowiak
- Lee et al., "Real-Time Depth-of-Field Rendering Using Point Splatting on Per-Pixel Layers" (2008): basis of Jimenez's layer alpha
- Kraus and Strengert, "Pyramid Filters Based on Bilinear Interpolation" (2007): already listed by FLT
