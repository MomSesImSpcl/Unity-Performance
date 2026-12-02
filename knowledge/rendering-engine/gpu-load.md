## 2. GPU load (when GPU-bound)

- **Resolution is the biggest lever**: rendering at native resolution on mobile is often waste. The frontier option is **STP (Spatial-Temporal Post-processing, Unity 6)**: spatio-temporal upscaling that reconstructs a high-resolution image from a low-resolution one using history frames plus motion vectors (the FSR2/DLSS idea, cross-platform). In URP/HDRP, drop Render Scale to 0.5–0.77 and upscale with STP: 30–50% GPU savings at close to native quality. On older pipelines without STP, use FSR1 or dynamic resolution (Dynamic Resolution + Frame Timing Manager adjusting automatically by GPU pressure).
- **Overdraw**: stacked transparency (effects, full-screen UI images) is the number-one GPU killer on mobile. Check with RenderDoc or the editor's Overdraw view; control particle area and layer count; for UI see [UI rendering cost (GPU)](../ui/ui-gpu-cost.md).
- **Shaders**: on mobile, avoid per-pixel recomputation (do it per vertex or via a LUT where possible). Handle variant explosion with a Shader Variant Collection plus stripping (many variants → large memory + slow loading + a first-use compilation hitch; pair with warm-up). Prefer `shader_feature` over `multi_compile`.
- **Lighting**: at most one realtime main light, bake the rest. In Unity 6 use **Adaptive Probe Volumes (APV)** instead of hand-placed Light Probes (automatic placement, streamed on demand). Cut shadow distance and cascades to what's needed; be wary of realtime point-light shadows on mobile.
- **Post-processing**: evaluate Bloom / DoF / SSAO item by item on mobile; Bloom's cost varies per platform (High Quality Filtering is the expensive part, without it Bloom counts among the cheaper effects), so measure on each target. Per-effect settings: [Post-processing](post-processing.md).

More GPU rules:

- **Anti-aliasing cost** has no fixed ranking: whether TAA or SMAA is cheaper depends on GPU architecture, quality settings and motion-vector overhead, so measure on each target. FXAA is the least resource-intensive but slightly blurs; TAA needs motion vectors and may ghost; MSAA works on Forward paths only (not Deferred).
- **Strip platforms and variants**: turn off Auto Graphics API and remove graphics APIs, Target Architectures and Quality levels you don't ship; remove unused shaders from Graphics > Always Included Shaders. Measure variant counts from the Editor.log "Compiled shader" lines (or Project Auditor), then strip with a scriptable shader stripper.
- **Shader Graph**: remove unused nodes, use half precision and fewer channels (Vector2 over Vector3) where it holds, blend results instead of branching, bake constant tweaks into textures.
- **[console]** Avoid tessellation shaders; generate or modify vertices in a compute shader instead of a geometry shader (geometry/vertex work runs in both the depth pre-pass and the shadow pass).
- **[console]** Use Async Compute to run compute work (e.g. SSAO) beside depth-only shadow-map rendering, when wavefronts sit idle.
- **Channel-packed textures**: sample one ORM texture (occlusion, roughness, metallic) instead of three maps.
- **Variable Rate Shading** (Unity 6.1 API; Windows DirectX 12 with a VRS-capable GPU, Android Vulkan with fragment shading rate, PS5, Xbox Series X|S): shade less noticeable screen areas (e.g. motion-blurred road) at a lower rate.
