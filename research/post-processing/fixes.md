# Fix candidates for existing topics

Lines in existing knowledge that findings contradict or leave unconditioned. Applied by the coordinator (hash
locks in evals/content-preservation.json updated only for lines deliberately changed).

| File | Line (claim) | Finding | Fix | State |
| :--- | :----------- | :------ | :-- | :---- |
| rendering-engine/post-processing.md | Kawase "uses the least memory and is fastest at low resolution" | URR (Kawase about 25% less memory, writes about 2.3x the pixels of Gaussian at default iterations), URS-F09 | condition it: memory saving small, cost grows with iterations at constant resolution | applied |
| rendering-engine/post-processing.md | "Film Grain and Panini Projection cost more" | URS (Film Grain is 1 tap inside UberPost) | keep as Unity's statement or correct after PP1 measures it | applied (PRB-F08) |
| rendering-engine/render-graph-principles.md | "Reuse URP's Copy Color" | URR (Copy Color is always the opaque texture from AfterRenderingSkybox) | add: only when opaque-only color is wanted | applied |
| rendering-engine/urp-settings-checklist.md | "Fast sRGB/Linear conversion: On" | CLR-F15 (crushes darks up to about 5 codes with Dithering or a user LUT) | add condition | applied |
| rendering-engine/urp-settings-checklist.md | "Grading Mode: Low Dynamic Range" | CLR-F03, F04, F10 (ACES/AgX run per pixel in LDR; coarse darks; HDR output forces HDR grading) | add condition | applied |
| authoring/post-processing-grading.md | "Volumes blend LUTs only if sizes match" | CLR-F05 (LUT textures never blend; a size mismatch switches the LUT off) | correct | applied |
| rendering-engine/urp-ao-ssr.md | "Low turns on Downsample" | DMR-F12 (17.7 source: Medium, the default, downsamples too) | correct to Low and Medium | applied |
| rendering-engine/post-processing.md | "Downscale Quarter ... cut more" | FLT-F (Quarter with HQ off takes 1 tap: 12 of 16 texels skipped, small highlights flicker) | add the flicker condition | applied |
| rendering-engine/post-processing.md | Kawase "fastest at low resolution" | FLT (Arm: Dual 2.8 ms vs Kawase 4.5 ms at 1080p, Mali-T760 MP8) | condition it | applied |
| rendering-engine/startup-scene-transitions.md L20 | `ShaderVariantCollection.WarmUp` advice | CPU (6.7 manual advises against it on Vulkan, D3D12, Metal; use GraphicsStateCollection) | condition per API | applied after #103 |
| rendering-engine/post-processing.md L5 | default volumes evaluated "at scene load" | CPU-F (pipeline creation or explicit Set / `OnVolumeProfileChanged`) | reword | applied |
| measurement/profiling-tools.md | post-processing runs once for a stack | PRF (each camera with Post Processing ticked runs its own LUT, Bloom and Uber) | correct after PR #103 merges (it edits this file) | nothing to fix: the claim is not in the file after #103 |
| platforms/web-graphics.md L12 | Strip Unused Post Processing Variants, no condition | CPU-F23 (drops effects enabled only at runtime) | add condition after PR #103 merges (it edits this file) | applied after #103 |
| rendering-engine/post-processing.md | "Disable Bloom High Quality Filtering" | URS-F08, FLT (HQ adds 13-tap prefilter and bicubic upsample; without it Quarter flickers) | condition it, after PP1 | applied (PRB-F08) |
| rendering-engine/urp-ao-ssr.md | SSR preset "Fast" | DMR-F07 (17.7 source: Fastest; Best Quality at full resolution missing) | enum and Inspector name stay Fast (only the source comment says Fastest); Best Quality added | applied |
| authoring/shaders-urp-features.md | "Full-screen effect, no code" steps | UDC-F01 (Fetch Color Buffer on by default adds a copy pass and an intermediate) | add the condition | applied |
