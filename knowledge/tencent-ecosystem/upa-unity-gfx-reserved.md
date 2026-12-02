### 1.2 Unity Reserved (asset memory) — a per-asset-type checklist

| Asset | Official optimization | Notes |
|------|-----------|------|
| Meshes / FBX | **Disable Read/Write Enable and memory halves outright** (when the CPU doesn't need to read or write it) | The same applies to textures |
| Textures | Resolution **no larger than 2048×2048**; **disable mipmaps** on UI textures; split under-filled atlases into smaller ones (e.g. 1024×512) | |
| Texture formats | At the time: ETC on Android, PVRTC on iOS. **The low-end trap: ETC2 falls back to RGBA32 (4× memory) on GPUs that don't support it** → use ETC1 + separate alpha | Modern equivalent: standardize on ASTC ([assets and memory](../rendering-engine/assets-memory.md)). But the "format fallback costs 4×" check remains valid — verify the actual format on device |
| Animation | Reduce frame counts; enable **Optimize GameObject**; load clips on demand rather than keeping them all resident | |
| **Asset duplication rate** | The official formula: **duplicate asset size ÷ total asset size**; when over budget, **prioritize textures that are both large and duplicated many times** | The root cause is usually redundant packing across multiple AssetBundles — solve it by partitioning the dependency chains |

### 1.3 GFX Driver Reserved (graphics driver) — when it's high, look at textures and shaders

High driver-side memory means a texture volume/format problem plus shader variant bloat (for variant stripping see [GPU load](../rendering-engine/gpu-load.md)).

**A classic case (from the Unite talk)**: keeping every texture resident and never releasing it, for the sake of load times → 80+ MB of textures and a 500 MB peak; on a low-end device (Mi 4) the average frame rate was 10 FPS. The fix: careful, on-demand loading plus timely release — "sacrificing memory for load times" must be backstopped by a per-tier memory budget ([field remediation loop](field-remediation-loop.md), OOM).
