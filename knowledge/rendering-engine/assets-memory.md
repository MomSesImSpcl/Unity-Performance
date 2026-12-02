## 4. Assets and memory (loading / build size / residency)

- **Textures**: standardize on ASTC for mobile (a good quality/size balance, works on both iOS and Android); start large UI images at ASTC 6x6; mipmaps on (3D) and off (pure UI); cut Max Size to the actual display size — **90% of memory killers are uncompressed or oversized textures.**
- **Meshes**: enable Mesh Compression; disable Read/Write (leaving it on doubles the memory); tier bone and vertex counts by device (LOD Group, working with the culling systems in [DrawCalls and batching](drawcalls-batching.md)).
- **Audio**: long BGM uses Streaming + Vorbis; short SFX use Decompress on Load / ADPCM; don't let a 4 MB wav stay resident as PCM.
- **Loading system (the frontier standard practice)**: **Addressables** replaces Resources entirely — async loading (`LoadAssetAsync` + await), reference-counted unloading (`Release`), remote hot updates, and grouped pre-warming by label. A `Resources/` directory goes into the build wholesale and gets indexed at startup; migrate legacy projects off it gradually.
- **Unloading discipline**: call `Resources.UnloadUnusedAssets()` on scene change (it hitches — put it behind a loading screen); with Addressables, whoever Loads Releases; instances produced by `renderer.material` / `meshFilter.mesh` must be Destroyed manually (or use `sharedXxx` / MaterialPropertyBlock from the start).
- **Build size**: Managed Stripping High + texture compression + audio compression + a Build Report (Editor.log / Build Report Inspector), then cut item by item sorted by size.
