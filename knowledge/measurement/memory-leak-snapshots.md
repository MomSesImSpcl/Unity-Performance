## Memory leak localization (Memory Profiler two-snapshot method)

1. Take snapshot A before entering the suspect scene; play for a while (or open and close the view repeatedly), return to the same state, and take snapshot B.
2. Use **Compare Snapshots** and sort by diff: is the growth in managed objects (a C# leak — commonly a static collection accumulating, or an event subscription never removed) or in native resources (Textures/Meshes never unloaded, AssetBundles never Unloaded)?
3. For managed leaks read **Path to Root** (who is holding on to it); for asset leaks check Addressables Release, `Resources.UnloadUnusedAssets`, and material instances (`renderer.material`).

A common **false leak**: the Mono/IL2CPP heap growing and never returning memory to the OS is normal behavior. Watch the gap and the trend between **Reserved vs Used**, not the absolute value.
