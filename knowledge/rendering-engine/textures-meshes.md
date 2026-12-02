## Textures and meshes (import settings, upload, streaming)

Overview and loading: [Assets and memory](assets-memory.md).

- **Compression formats**: **[mobile]** ASTC; fall back to PVRTC only for iOS A7 or older and ETC2 only for Android devices from before 2016 (16-bit textures if neither looks good enough). **[PC]**/**[console]** BC7 (high quality) or DXT1/BC1 (low/normal quality).
- **Power-of-two sizes**: texture compression formats need POT dimensions (PVRTC and ETC on mobile).
- **Read/Write Enabled off**: on, the texture lives in both CPU and GPU memory (double footprint). A texture generated at runtime drops its CPU copy with `Texture2D.Apply(updateMipmaps, makeNoLongerReadable: true)` once it is final.
- **Async upload buffer**: textures reach the GPU through a ring buffer sized by `QualitySettings.asyncUploadBufferSize` (MB). If uploads are slow or the main thread stalls loading several textures, set it to about the largest texture the scene loads; the ring buffer is never returned to the system once allocated, so don't oversize it.
- **Mipmap Streaming**: enable Texture Streaming in Quality settings and Streaming Mipmaps per texture (Advanced); only the mips the camera needs load, held within the memory budget you set. Costs a little CPU for potentially large GPU memory savings.
- **Mesh import**: disable Rig and BlendShapes when the mesh has no skeletal or blendshape animation, and Normals/Tangents when its material certainly never uses them. Runtime memory: see the Meshes line in [Assets and memory](assets-memory.md).
- **Enforce import settings in code**: an `AssetPostprocessor` (`OnPreprocessTexture`, `OnPreprocessModel`, `OnPreprocessAudio`) applies these rules on every import, so nobody reverts them by hand.
