# Lightmaps: too much memory, or baking takes too long

Unity 6.7. Apply when baked lighting increases GPU/storage memory, streaming hitches or sampling bandwidth. Retain the platform encoding table in [GI formats](gi-systems-lightmap-formats.md).

Budget the *allocated/imported* atlas dimensions and actual GPU format, not only lit surface area or source EXR size. For an uncompressed/block-compressed level, bytes ≈ width × height × bitsPerPixel/8 (round block dimensions up); a complete large square mip chain adds about 1/3. Include directional maps, Shadowmask, duplicates during scene swaps and retained CPU copies where present.

Arithmetic example: one 2048² BC6H map at 8 bpp is 4 MiB base, approximately 5.33 MiB with full mips. A second same-format directional map doubles that pair; a Shadowmask adds its own format/levels. This is a calculation, not a measured Unity allocation or promise that every platform uses BC6H. Inspect imported formats, mip residency and platform overrides; use actual compression blocks for small mips.

Reduce texel density/Scale In Lightmap where indirect variation is smooth; halving density reduces covered texels roughly fourfold, but atlas count changes only when packing frees an atlas. Split large UV charts judiciously, avoid excess padding and tiny low-value charts, and preserve enough mip-safe separation to avoid leaks. **Directional Mode is on by default**; Non-Directional halves the maps. Directional maps preserve normal-map response at extra sampling/storage; non-directional loses directional detail. Shadowmask's RGBA channels impose overlap constraints independently of texture memory.

Compression/encoding trades bandwidth and decode work against artifacts/dynamic range. Bicubic sampling can improve low-density reconstruction but adds sampling work; it does not restore missing lighting detail. Mipmaps reduce minification aliasing; verify lightmap streaming is enabled/supported/configured for the actual pipeline and bake/import path instead of assuming every map follows ordinary texture streaming settings.

Switching complete lightmap sets can temporarily require both in memory; crossfading also needs compatible UV/renderer mapping and extra sampling. Runtime geometry or changed UVs invalidate baked correspondence. Prefer staged loads and prewarmed residency before a visible transition.

Verify Memory Profiler/GPU capture residency and formats, cold/warm traversal, scene transitions, mips, seams, directional response and Shadowmask. Keep estimated bytes separate from measured resident/peak memory.

**Shorter bakes**: preview with a low Lightmap Resolution and few samples, raise only what still shows noise. Take thin and tiny objects out of GI (Contribute GI off) and lower their Scale In Lightmap. Keep the GI cache. The Compute Light Baker needs **Hardware Ray Tracing** on in the Lighting window; without it Unity calls it slower than Progressive GPU. Very large scenes: bake regions apart, but bounce light at the borders is then missing. Backends and setup: [bake backends](../authoring/lighting-bake-backends.md).

Sources: [Unity technical formats](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/direct-and-indirect-lighting/lightmap-data/lightmaps-technical-information).
