# Mesh data compression and the async upload pipeline

Existing rules: [Assets and memory](assets-memory.md), [Textures and meshes](textures-meshes.md). Defaults suit most projects; change them only for a specific problem and check the result.

## Vertex vs mesh compression
- **Vertex Compression** (Player > Other Settings > Optimization): project-wide, per channel, FP32 to FP16. Less memory, slightly smaller files, less GPU bandwidth; loses precision. About 1.45x when normals, tangents, color and three UV sets are compressed.
- **Mesh Compression** (Model Import > Meshes): per model, on disk only; decompressed at load, so runtime speed is unchanged. Use when build or AssetBundle size matters and longer loads and extra temporary memory are acceptable. Can cause artifacts: test each mesh.
- **Both in one project, never on one mesh.** A mesh uses Vertex Compression only if Read/Write is off, it is not skinned, the platform supports FP16, and Mesh Compression is Off. Otherwise all channels stay FP32.
- **Vertex Compression defaults**: on for Normal, Tangent, Tex Coord 0, 2, 3; off for Position and Tex Coord 1 (more visible change, little saving). Test for artifacts if you turn those on.
- **Mesh Compression ratios** (typical; Off, Low, Medium, High): vertices 1.0/1.6/2.0/3.2; normals 1.0/4.6/5.6/7.4; tangents 1.0/4.4/5.3/6.7; UVs 1.0/2.0/3.2/4.0; UNorm8 color 1.0/1.0/1.3/2.0. The level applies to the whole model. Quality loss per level is not documented.

## Async upload pipeline (textures and meshes)
- Unity uses **Async** for eligible assets automatically, **Sync** otherwise. Sync: header and data in one frame, mainly on the main thread; visible pauses possible. Async: header in one frame, then data streams from a `.resS` file over several frames on several threads through a ring buffer.
- **Which one runs**: async if the Profiler shows `AsyncUploadManager.ScheduleAsyncRead`, `AsyncReadManager.ReadFile`, `Async.DirectTextureLoadBegin` or activity on the `AsyncRead` thread. `Initialization.AsyncUploadTimeSlicedUpdate`, `AsyncUploadManager.AsyncResourceUpload` and `AsyncUploadManager.ScheduleAsyncCommands` alone do not prove async: Unity calls them to check for async work.
- **Async Upload Buffer** (Quality, 2 to 2047 MB): one ring buffer, auto-resized to the largest asset loading; repeated resizes are slow. Sizing: [Textures and meshes](textures-meshes.md).
- **Async Upload Time Slice** (`QualitySettings.asyncUploadTimeSlice`, ms per frame): larger gets data to the GPU sooner but spends more CPU in those frames; the time is free for other work when nothing is queued.

Sources: https://docs.unity.com/en-us/engine/6000.6/manual/materials-and-shaders/textures/texture-loading/loading-textureand-mesh-data-introduction/data, https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/compressing-mesh-data-optimization/types-of-mesh-data-compression, https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/compressing-mesh-data-optimization/configure-vertex-compression, https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/compressing-mesh-data-optimization/configure-mesh-compression, https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/loading-texture-mesh-data-asynchronously/configure-asynchronous-upload-pipeline, https://docs.unity.com/en-us/engine/6000.6/manual/analysis/graphics-performance-profiling/loading-texture-mesh-data-asynchronously/identify-mesh-upload-pipeline
