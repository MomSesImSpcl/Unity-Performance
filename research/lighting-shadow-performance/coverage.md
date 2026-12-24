# Exact brief coverage

224 explicit Phase 3–5/completion bullets mapped. Mapping shows where knowledge/procedures live, not native execution or proof of a performance win. The sources inventory catalogs all Phase-2 URLs; audit/findings cover Phase 1.

| ID / brief bullet | Section | Target |
| --- | --- | --- |
| L001: Choosing Forward, Forward+, Deferred or Deferred+ | 1. Lighting architecture | [topic](../../knowledge/lighting/rendering-path-selection.md) |
| L002: Light count versus light overlap | 1. Lighting architecture | [topic](../../knowledge/lighting/light-assignment.md) |
| L003: Per-object versus per-camera limits | 1. Lighting architecture | [topic](../../knowledge/lighting/light-assignment.md) |
| L004: Light assignment overhead | 1. Lighting architecture | [topic](../../knowledge/lighting/light-assignment.md) |
| L005: CPU light culling | 1. Lighting architecture | [topic](../../knowledge/lighting/light-assignment.md) |
| L006: GPU light evaluation | 1. Lighting architecture | [topic](../../knowledge/lighting/rendering-path-selection.md), [topic](../../knowledge/lighting/light-assignment.md), [topic](../../knowledge/lighting/many-light-algorithms.md) |
| L007: Light volume coverage | 1. Lighting architecture | [topic](../../knowledge/lighting/light-assignment.md) |
| L008: Rendering Layers | 1. Lighting architecture | [topic](../../knowledge/lighting/light-cookies-attenuation.md) |
| L009: Light cookies | 1. Lighting architecture | [topic](../../knowledge/lighting/light-cookies-attenuation.md) |
| L010: Light attenuation | 1. Lighting architecture | [topic](../../knowledge/lighting/light-cookies-attenuation.md) |
| L011: Per-vertex versus per-pixel lighting | 1. Lighting architecture | [topic](../../knowledge/lighting/rendering-path-selection.md) |
| L012: Static versus dynamic lighting | 1. Lighting architecture | [topic](../../knowledge/lighting/rendering-path-selection.md), [topic](../../knowledge/lighting/light-assignment.md), [topic](../../knowledge/lighting/many-light-algorithms.md) |
| L013: Mixed lighting modes | 1. Lighting architecture | [topic](../../knowledge/lighting/rendering-path-selection.md), [topic](../../knowledge/lighting/light-assignment.md), [topic](../../knowledge/lighting/many-light-algorithms.md) |
| L014: Multiple camera costs | 1. Lighting architecture | [topic](../../knowledge/lighting/light-assignment.md) |
| L015: Transparent object lighting | 1. Lighting architecture | [topic](../../knowledge/lighting/rendering-path-selection.md), [topic](../../knowledge/lighting/light-assignment.md), [topic](../../knowledge/lighting/many-light-algorithms.md) |
| L016: Particle lighting | 1. Lighting architecture | [topic](../../knowledge/lighting/rendering-path-selection.md), [topic](../../knowledge/lighting/light-assignment.md), [topic](../../knowledge/lighting/many-light-algorithms.md) |
| L017: Rendering path compatibility | 1. Lighting architecture | [topic](../../knowledge/lighting/rendering-path-selection.md) |
| L018: MSAA interactions | 1. Lighting architecture | [topic](../../knowledge/lighting/rendering-path-selection.md) |
| L019: Shadow map resolution | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-atlas.md) |
| L020: Atlas allocation | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-atlas.md), [topic](../../knowledge/lighting/shadow-cascades.md), [topic](../../knowledge/lighting/shadow-bias-precision.md), [topic](../../knowledge/lighting/shadow-casters.md), [topic](../../knowledge/lighting/shadow-caching.md) |
| L021: Atlas fragmentation | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-atlas.md), [topic](../../knowledge/lighting/shadow-cascades.md), [topic](../../knowledge/lighting/shadow-bias-precision.md), [topic](../../knowledge/lighting/shadow-casters.md), [topic](../../knowledge/lighting/shadow-caching.md) |
| L022: Cascaded shadow maps | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-cascades.md) |
| L023: Cascade split distribution | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-cascades.md) |
| L024: Cascade stabilization | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-cascades.md) |
| L025: Texel snapping | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-cascades.md) |
| L026: Shadow distance | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-cascades.md) |
| L027: Shadow fade | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-cascades.md) |
| L028: Shadow map precision | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-bias-precision.md) |
| L029: Constant and slope-scaled bias | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-bias-precision.md) |
| L030: Normal bias | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-bias-precision.md) |
| L031: Receiver-plane depth bias | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-bias-precision.md) |
| L032: Shadow pancaking | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-bias-precision.md) |
| L033: Shadow near-plane placement | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-bias-precision.md) |
| L034: Shadow caster culling | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-casters.md) |
| L035: Shadow-only geometry | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-atlas.md), [topic](../../knowledge/lighting/shadow-cascades.md), [topic](../../knowledge/lighting/shadow-bias-precision.md), [topic](../../knowledge/lighting/shadow-casters.md), [topic](../../knowledge/lighting/shadow-caching.md) |
| L036: Simplified shadow proxy meshes | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-casters.md) |
| L037: Shadow LOD | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-casters.md) |
| L038: Alpha-tested shadow casters | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-casters.md) |
| L039: Two-sided shadows | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-casters.md) |
| L040: Skinned mesh shadows | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-casters.md) |
| L041: Terrain shadows | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-casters.md) |
| L042: Point light cubemap shadows | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-atlas.md) |
| L043: Cached static shadows | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-caching.md) |
| L044: Dynamic shadow updates | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-caching.md) |
| L045: Partial shadow map updates | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-caching.md) |
| L046: Shadow update scheduling | 2. Shadow map optimization | [topic](../../knowledge/lighting/shadow-caching.md) |
| L047: Hardware comparison samplers | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-pcf.md) |
| L048: Percentage-Closer Filtering (PCF) | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-pcf.md) |
| L049: Optimized PCF kernels | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-pcf.md) |
| L050: Bilinear comparison sampling | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-pcf.md) |
| L051: Percentage-Closer Soft Shadows (PCSS) | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-pcss.md) |
| L052: Blocker searches | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-pcss.md) |
| L053: Penumbra estimation | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-pcss.md) |
| L054: Variance Shadow Maps (VSM) | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-moments.md) |
| L055: Exponential Shadow Maps (ESM) | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-moments.md) |
| L056: Exponential Variance Shadow Maps (EVSM) | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-moments.md) |
| L057: Moment Shadow Maps (MSM) | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-moments.md) |
| L058: Poisson disk sampling | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-pcf.md) |
| L059: Blue-noise sampling | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-pcf.md) |
| L060: Interleaved gradient noise | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-pcf.md) |
| L061: Temporal filtering | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-temporal-contact.md) |
| L062: Contact shadows | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-temporal-contact.md) |
| L063: Screen-space shadows | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-temporal-contact.md) |
| L064: Mathematical principle | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-pcf.md), [topic](../../knowledge/lighting/shadow-filtering-pcss.md), [topic](../../knowledge/lighting/shadow-filtering-moments.md), [topic](../../knowledge/lighting/shadow-temporal-contact.md) |
| L065: Sample count | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-pcf.md), [topic](../../knowledge/lighting/shadow-filtering-pcss.md), [topic](../../knowledge/lighting/shadow-filtering-moments.md), [topic](../../knowledge/lighting/shadow-temporal-contact.md) |
| L066: Bandwidth requirements | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/lighting-hardware.md) |
| L067: Precision requirements | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-bias-precision.md) |
| L068: Hardware requirements | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/lighting-hardware.md) |
| L069: Typical artifacts | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-pcf.md), [topic](../../knowledge/lighting/shadow-filtering-pcss.md), [topic](../../knowledge/lighting/shadow-filtering-moments.md), [topic](../../knowledge/lighting/shadow-temporal-contact.md) |
| L070: Appropriate use cases | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-pcf.md), [topic](../../knowledge/lighting/shadow-filtering-pcss.md), [topic](../../knowledge/lighting/shadow-filtering-moments.md), [topic](../../knowledge/lighting/shadow-temporal-contact.md) |
| L071: Lower-cost alternatives | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-pcf.md), [topic](../../knowledge/lighting/shadow-filtering-pcss.md), [topic](../../knowledge/lighting/shadow-filtering-moments.md), [topic](../../knowledge/lighting/shadow-temporal-contact.md) |
| L072: Implementation considerations | 3. Advanced shadow filtering | [topic](../../knowledge/lighting/shadow-filtering-pcf.md), [topic](../../knowledge/lighting/shadow-filtering-pcss.md), [topic](../../knowledge/lighting/shadow-filtering-moments.md), [topic](../../knowledge/lighting/shadow-temporal-contact.md) |
| L073: Light cookies | 4. Low-cost lighting alternatives | [topic](../../knowledge/lighting/light-cookies-attenuation.md) |
| L074: Emissive materials | 4. Low-cost lighting alternatives | [topic](../../knowledge/lighting/lighting-approximations.md), [topic](../../knowledge/lighting/approximation-cues.md) |
| L075: Baked emissive lighting | 4. Low-cost lighting alternatives | [topic](../../knowledge/lighting/lightmap-bake-cost.md) |
| L076: Blob shadows | 4. Low-cost lighting alternatives | [topic](../../knowledge/lighting/lighting-approximations.md), [topic](../../knowledge/lighting/approximation-cues.md) |
| L077: Projected shadows | 4. Low-cost lighting alternatives | [topic](../../knowledge/lighting/lighting-approximations.md), [topic](../../knowledge/lighting/approximation-cues.md) |
| L078: Vertex colors | 4. Low-cost lighting alternatives | [topic](../../knowledge/lighting/lighting-approximations.md), [topic](../../knowledge/lighting/approximation-cues.md) |
| L079: Vertex lighting | 4. Low-cost lighting alternatives | [topic](../../knowledge/lighting/lighting-approximations.md), [topic](../../knowledge/lighting/approximation-cues.md) |
| L080: Fake bounce lights | 4. Low-cost lighting alternatives | [topic](../../knowledge/lighting/lighting-approximations.md), [topic](../../knowledge/lighting/approximation-cues.md) |
| L081: Directional gradients | 4. Low-cost lighting alternatives | [topic](../../knowledge/lighting/lighting-approximations.md), [topic](../../knowledge/lighting/approximation-cues.md) |
| L082: MatCap lighting | 4. Low-cost lighting alternatives | [topic](../../knowledge/lighting/lighting-approximations.md), [topic](../../knowledge/lighting/approximation-cues.md) |
| L083: Rim lighting | 4. Low-cost lighting alternatives | [topic](../../knowledge/lighting/lighting-approximations.md), [topic](../../knowledge/lighting/approximation-cues.md) |
| L084: Precomputed lighting textures | 4. Low-cost lighting alternatives | [topic](../../knowledge/lighting/lighting-approximations.md), [topic](../../knowledge/lighting/approximation-cues.md) |
| L085: Light volumes | 4. Low-cost lighting alternatives | [topic](../../knowledge/lighting/lighting-approximations.md), [topic](../../knowledge/lighting/approximation-cues.md) |
| L086: Baked ambient occlusion | 4. Low-cost lighting alternatives | [topic](../../knowledge/lighting/lightmap-bake-cost.md) |
| L087: Decals | 4. Low-cost lighting alternatives | [topic](../../knowledge/lighting/lighting-approximations.md), [topic](../../knowledge/lighting/approximation-cues.md) |
| L088: Simplified reflection models | 4. Low-cost lighting alternatives | [topic](../../knowledge/lighting/reflection-performance.md) |
| L089: Camera-facing glow geometry | 4. Low-cost lighting alternatives | [topic](../../knowledge/lighting/lighting-approximations.md), [topic](../../knowledge/lighting/approximation-cues.md) |
| L090: Impostors | 4. Low-cost lighting alternatives | [topic](../../knowledge/lighting/lighting-approximations.md), [topic](../../knowledge/lighting/approximation-cues.md) |
| L091: Texel density | 5. Lightmapping and baking | [topic](../../knowledge/lighting/lightmap-memory.md) |
| L092: Lightmap allocation | 5. Lightmapping and baking | [topic](../../knowledge/lighting/lightmap-memory.md) |
| L093: UV chart packing | 5. Lightmapping and baking | [topic](../../knowledge/lighting/lightmap-memory.md) |
| L094: Padding | 5. Lightmapping and baking | [topic](../../knowledge/lighting/lightmap-memory.md) |
| L095: Lightmap atlas efficiency | 5. Lightmapping and baking | [topic](../../knowledge/lighting/lightmap-memory.md) |
| L096: Directional versus non-directional lightmaps | 5. Lightmapping and baking | [topic](../../knowledge/lighting/lightmap-memory.md) |
| L097: Lightmap compression | 5. Lightmapping and baking | [topic](../../knowledge/lighting/lightmap-memory.md) |
| L098: Lightmap encoding | 5. Lightmapping and baking | [topic](../../knowledge/lighting/lightmap-memory.md) |
| L099: Mipmaps and streaming | 5. Lightmapping and baking | [topic](../../knowledge/lighting/lightmap-memory.md), [topic](../../knowledge/lighting/lightmap-bake-cost.md) |
| L100: Bicubic sampling | 5. Lightmapping and baking | [topic](../../knowledge/lighting/lightmap-memory.md) |
| L101: Shadowmask memory | 5. Lightmapping and baking | [topic](../../knowledge/lighting/lightmap-memory.md) |
| L102: Lightmap switching | 5. Lightmapping and baking | [topic](../../knowledge/lighting/lightmap-memory.md) |
| L103: Bake sampling | 5. Lightmapping and baking | [topic](../../knowledge/lighting/lightmap-bake-cost.md) |
| L104: Denoising | 5. Lightmapping and baking | [topic](../../knowledge/lighting/lightmap-bake-cost.md) |
| L105: Light baking memory usage | 5. Lightmapping and baking | [topic](../../knowledge/lighting/lightmap-bake-cost.md) |
| L106: GI cache management | 5. Lightmapping and baking | [topic](../../knowledge/lighting/lightmap-bake-cost.md) |
| L107: Large scene baking | 5. Lightmapping and baking | [topic](../../knowledge/lighting/lightmap-bake-cost.md) |
| L108: Multi-scene baking | 5. Lightmapping and baking | [topic](../../knowledge/lighting/lightmap-bake-cost.md) |
| L109: Incremental authoring workflows | 5. Lightmapping and baking | [topic](../../knowledge/lighting/lightmap-memory.md), [topic](../../knowledge/lighting/lightmap-bake-cost.md) |
| L110: Light Probe Groups | 6. Global illumination | [topic](../../knowledge/lighting/probe-performance.md) |
| L111: Adaptive Probe Volumes | 6. Global illumination | [topic](../../knowledge/lighting/probe-performance.md) |
| L112: Probe placement | 6. Global illumination | [topic](../../knowledge/lighting/probe-performance.md) |
| L113: Probe density | 6. Global illumination | [topic](../../knowledge/lighting/probe-performance.md) |
| L114: Probe streaming | 6. Global illumination | [topic](../../knowledge/lighting/probe-performance.md) |
| L115: Probe blending | 6. Global illumination | [topic](../../knowledge/lighting/probe-performance.md) |
| L116: Spherical harmonic evaluation | 6. Global illumination | [topic](../../knowledge/lighting/gi-algorithms.md) |
| L117: Lighting scenarios | 6. Global illumination | [topic](../../knowledge/lighting/probe-performance.md) |
| L118: Surface Cache GI | 6. Global illumination | [topic](../../knowledge/lighting/probe-performance.md) |
| L119: Dynamic GI | 6. Global illumination | [topic](../../knowledge/lighting/probe-performance.md), [topic](../../knowledge/lighting/gi-algorithms.md), [topic](../../knowledge/lighting/reflection-performance.md) |
| L120: Runtime probe updates | 6. Global illumination | [topic](../../knowledge/lighting/probe-performance.md) |
| L121: Tetrahedralization | 6. Global illumination | [topic](../../knowledge/lighting/probe-performance.md) |
| L122: Probe invalidation | 6. Global illumination | [topic](../../knowledge/lighting/probe-performance.md) |
| L123: Light leaking | 6. Global illumination | [topic](../../knowledge/lighting/probe-performance.md) |
| L124: Reflection probe scheduling | 6. Global illumination | [topic](../../knowledge/lighting/reflection-performance.md) |
| L125: Hundreds of streetlights | 7. Many-light scenes | [topic](../../knowledge/lighting/many-light-scenes.md) |
| L126: Large indoor environments | 7. Many-light scenes | [topic](../../knowledge/lighting/many-light-scenes.md) |
| L127: Shops with many illuminated shelves | 7. Many-light scenes | [topic](../../knowledge/lighting/many-light-scenes.md) |
| L128: Nighttime cities | 7. Many-light scenes | [topic](../../knowledge/lighting/many-light-scenes.md) |
| L129: Large numbers of torches | 7. Many-light scenes | [topic](../../knowledge/lighting/many-light-scenes.md) |
| L130: Dynamic explosions | 7. Many-light scenes | [topic](../../knowledge/lighting/many-light-scenes.md) |
| L131: Particle-driven lights | 7. Many-light scenes | [topic](../../knowledge/lighting/many-light-scenes.md) |
| L132: Vehicle headlights | 7. Many-light scenes | [topic](../../knowledge/lighting/many-light-scenes.md) |
| L133: Multiplayer characters carrying lights | 7. Many-light scenes | [topic](../../knowledge/lighting/many-light-scenes.md) |
| L134: Procedurally generated environments | 7. Many-light scenes | [topic](../../knowledge/lighting/many-light-scenes.md) |
| L135: Spatial partitioning | 7. Many-light scenes | [topic](../../knowledge/lighting/many-lights.md), [topic](../../knowledge/lighting/many-light-scenes.md) |
| L136: Visibility-based activation | 7. Many-light scenes | [topic](../../knowledge/lighting/many-lights.md), [topic](../../knowledge/lighting/many-light-scenes.md) |
| L137: Light pooling | 7. Many-light scenes | [topic](../../knowledge/lighting/many-lights.md) |
| L138: Significance-based prioritization | 7. Many-light scenes | [topic](../../knowledge/lighting/many-lights.md) |
| L139: Shadow budgets | 7. Many-light scenes | [topic](../../knowledge/lighting/many-lights.md), [topic](../../knowledge/lighting/many-light-scenes.md) |
| L140: Dynamic quality tiers | 7. Many-light scenes | [topic](../../knowledge/lighting/many-lights.md) |
| L141: Hysteresis | 7. Many-light scenes | [topic](../../knowledge/lighting/many-lights.md) |
| L142: Staggered updates | 7. Many-light scenes | [topic](../../knowledge/lighting/many-lights.md) |
| L143: Distance-based light simplification | 7. Many-light scenes | [topic](../../knowledge/lighting/many-lights.md) |
| L144: Baked and realtime combinations | 7. Many-light scenes | [topic](../../knowledge/lighting/lightmap-bake-cost.md) |
| L145: Maximum active shadow-casting light budgets | 7. Many-light scenes | [topic](../../knowledge/lighting/many-lights.md) |
| L146: Light2D batching | 8. Unity 2D lighting and shadows | [topic](../../knowledge/lighting/lighting-2d-cost.md) |
| L147: Sorting layer interaction | 8. Unity 2D lighting and shadows | [topic](../../knowledge/lighting/lighting-2d-cost.md) |
| L148: Blend styles | 8. Unity 2D lighting and shadows | [topic](../../knowledge/lighting/lighting-2d-cost.md) |
| L149: Light texture resolution | 8. Unity 2D lighting and shadows | [topic](../../knowledge/lighting/lighting-2d-cost.md) |
| L150: Normal map cost | 8. Unity 2D lighting and shadows | [topic](../../knowledge/lighting/lighting-2d-cost.md) |
| L151: Shadow Caster 2D | 8. Unity 2D lighting and shadows | [topic](../../knowledge/lighting/shadow-casters.md) |
| L152: Composite Shadow Caster 2D | 8. Unity 2D lighting and shadows | [topic](../../knowledge/lighting/shadow-casters.md) |
| L153: Tilemap shadows | 8. Unity 2D lighting and shadows | [topic](../../knowledge/lighting/lighting-2d-cost.md) |
| L154: Dynamic shadow geometry | 8. Unity 2D lighting and shadows | [topic](../../knowledge/lighting/lighting-2d-cost.md) |
| L155: Custom light materials | 8. Unity 2D lighting and shadows | [topic](../../knowledge/lighting/lighting-2d-cost.md) |
| L156: Custom shadow materials | 8. Unity 2D lighting and shadows | [topic](../../knowledge/lighting/lighting-2d-cost.md) |
| L157: Sprite masks | 8. Unity 2D lighting and shadows | [topic](../../knowledge/lighting/lighting-2d-cost.md) |
| L158: Overlapping lights | 8. Unity 2D lighting and shadows | [topic](../../knowledge/lighting/light-assignment.md) |
| L159: Pixel-perfect rendering | 8. Unity 2D lighting and shadows | [topic](../../knowledge/lighting/lighting-2d-cost.md) |
| L160: Orthographic rendering | 8. Unity 2D lighting and shadows | [topic](../../knowledge/lighting/lighting-2d-cost.md) |
| L161: Fake 2D lighting alternatives | 8. Unity 2D lighting and shadows | [topic](../../knowledge/lighting/lighting-2d-cost.md) |
| L162: Shadow rendering dominating GPU time | 9. Profiling and diagnostics | [topic](../../knowledge/lighting/lighting-profiling.md) |
| L163: High shadow caster draw calls | 9. Profiling and diagnostics | [topic](../../knowledge/lighting/shadow-casters.md) |
| L164: Unexpected shadow atlas resolution reductions | 9. Profiling and diagnostics | [topic](../../knowledge/lighting/shadow-atlas.md) |
| L165: High CPU light culling cost | 9. Profiling and diagnostics | [topic](../../knowledge/lighting/light-assignment.md) |
| L166: Forward+ overhead | 9. Profiling and diagnostics | [topic](../../knowledge/lighting/rendering-path-selection.md) |
| L167: Excessive G-buffer bandwidth | 9. Profiling and diagnostics | [topic](../../knowledge/lighting/lighting-hardware.md) |
| L168: Expensive reflection updates | 9. Profiling and diagnostics | [topic](../../knowledge/lighting/reflection-performance.md) |
| L169: GI memory pressure | 9. Profiling and diagnostics | [topic](../../knowledge/lighting/lighting-profiling.md) |
| L170: APV streaming spikes | 9. Profiling and diagnostics | [topic](../../knowledge/lighting/probe-performance.md) |
| L171: Lightmap memory issues | 9. Profiling and diagnostics | [topic](../../knowledge/lighting/lightmap-memory.md) |
| L172: Mobile thermal throttling | 9. Profiling and diagnostics | [topic](../../knowledge/lighting/lighting-hardware.md) |
| L173: Lighting performance differences between Editor and Player | 9. Profiling and diagnostics | [topic](../../knowledge/lighting/lighting-profiling.md) |
| L174: Excessive 2D light batches | 9. Profiling and diagnostics | [topic](../../knowledge/lighting/lighting-2d-cost.md) |
| L175: Shadowed versus unshadowed lights | Phase 4: Evidence and benchmarking | [topic](benchmarks.md) |
| L176: Point versus spot shadows | Phase 4: Evidence and benchmarking | [topic](benchmarks.md) |
| L177: Different cascade counts | Phase 4: Evidence and benchmarking | [topic](benchmarks.md) |
| L178: Different shadow resolutions | Phase 4: Evidence and benchmarking | [topic](benchmarks.md) |
| L179: Different soft shadow quality levels | Phase 4: Evidence and benchmarking | [topic](benchmarks.md) |
| L180: Forward versus Forward+ versus Deferred | Phase 4: Evidence and benchmarking | [topic](benchmarks.md) |
| L181: Different light counts and overlap distributions | Phase 4: Evidence and benchmarking | [topic](benchmarks.md) |
| L182: Simple versus complex shadow casters | Phase 4: Evidence and benchmarking | [topic](benchmarks.md) |
| L183: Screen-space shadows enabled and disabled | Phase 4: Evidence and benchmarking | [topic](benchmarks.md) |
| L184: Reflection probe update strategies | Phase 4: Evidence and benchmarking | [topic](benchmarks.md) |
| L185: 2D light batching configurations | Phase 4: Evidence and benchmarking | [topic](benchmarks.md) |
| L186: Source-code verified | Phase 4: Evidence and benchmarking | [topic](benchmarks.md) |
| L187: Documentation verified | Phase 4: Evidence and benchmarking | [topic](benchmarks.md) |
| L188: Compile verified | Phase 4: Evidence and benchmarking | [topic](benchmarks.md) |
| L189: Visually verified | Phase 4: Evidence and benchmarking | [topic](benchmarks.md) |
| L190: Performance measured | Phase 4: Evidence and benchmarking | [topic](benchmarks.md) |
| L191: Theoretical or experimental | Phase 4: Evidence and benchmarking | [topic](benchmarks.md) |
| L192: rendering-path-selection.md | Phase 5: Integration | [topic](README.md) |
| L193: light-culling.md | Phase 5: Integration | [topic](README.md) |
| L194: many-lights.md | Phase 5: Integration | [topic](README.md) |
| L195: shadow-atlas.md | Phase 5: Integration | [topic](README.md) |
| L196: shadow-cascades.md | Phase 5: Integration | [topic](README.md) |
| L197: shadow-filtering.md | Phase 5: Integration | [topic](README.md) |
| L198: shadow-caching.md | Phase 5: Integration | [topic](README.md) |
| L199: shadow-proxies.md | Phase 5: Integration | [topic](README.md) |
| L200: lighting-approximations.md | Phase 5: Integration | [topic](README.md) |
| L201: lightmap-memory.md | Phase 5: Integration | [topic](README.md) |
| L202: probe-performance.md | Phase 5: Integration | [topic](README.md) |
| L203: reflection-performance.md | Phase 5: Integration | [topic](README.md) |
| L204: mobile-lighting.md | Phase 5: Integration | [topic](README.md) |
| L205: lighting-profiling.md | Phase 5: Integration | [topic](README.md) |
| L206: When to apply it | Phase 5: Integration | [topic](README.md) |
| L207: Why it works | Phase 5: Integration | [topic](README.md) |
| L208: Implementation | Phase 5: Integration | [topic](README.md) |
| L209: Compatibility | Phase 5: Integration | [topic](README.md) |
| L210: Trade-offs | Phase 5: Integration | [topic](README.md) |
| L211: Visual consequences | Phase 5: Integration | [topic](README.md) |
| L212: When to avoid it | Phase 5: Integration | [topic](README.md) |
| L213: Verification method | Phase 5: Integration | [topic](README.md) |
| L214: Sources | Phase 5: Integration | [topic](README.md) |
| L215: How can I render hundreds of lights efficiently? | Completion criteria | [topic](../../knowledge/lighting/lighting-profiling.md) |
| L216: Why does this point light have such expensive shadows? | Completion criteria | [topic](../../knowledge/lighting/lighting-profiling.md) |
| L217: How can I reduce shadow costs without obvious quality loss? | Completion criteria | [topic](../../knowledge/lighting/lighting-profiling.md) |
| L218: How should I stabilize distant directional shadows? | Completion criteria | [topic](../../knowledge/lighting/lighting-profiling.md) |
| L219: Can I replace this dynamic light with a cheaper technique? | Completion criteria | [topic](../../knowledge/lighting/lighting-profiling.md) |
| L220: How can I optimize lighting for a large indoor environment? | Completion criteria | [topic](../../knowledge/lighting/many-light-scenes.md) |
| L221: How can I implement contact-hardening shadows? | Completion criteria | [topic](../../knowledge/lighting/shadow-filtering-pcss.md) |
| L222: How can I optimize dynamic day/night lighting? | Completion criteria | [topic](../../knowledge/lighting/probe-performance.md) |
| L223: How can I reduce the cost of 2D lighting? | Completion criteria | [topic](../../knowledge/lighting/lighting-2d-cost.md) |
| L224: Which lighting architecture suits this hardware and scene? | Completion criteria | [topic](../../knowledge/lighting/lighting-hardware.md) |
