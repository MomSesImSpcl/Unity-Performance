## Memory leak localization (Memory Profiler two-snapshot method)

1. Take snapshot A before entering the suspect scene; play for a while (or open and close the view repeatedly), return to the same state, and take snapshot B.
2. Use **Compare Snapshots** and sort by diff: is the growth in managed objects (a C# leak — commonly a static collection accumulating, or an event subscription never removed) or in native resources (Textures/Meshes never unloaded, AssetBundles never Unloaded)?
3. For managed leaks read **Path to Root** (who is holding on to it); for asset leaks check Addressables Release, `Resources.UnloadUnusedAssets`, and material instances (`renderer.material`).

A common **false leak**: the managed heap keeping its peak. Whether it returns memory depends on backend and platform: IL2CPP (every platform except Web; not Switch) and Mono on Android, Linux and macOS decommit heap blocks that stayed free for 6 collections, so resident memory can shrink; Mono on Windows (Editor included) and IL2CPP on Web never return it. Only whole free blocks are released (fragmentation limits it), the address space never shrinks, and `GC.Collect` does not force it (read from the runtime source, not measured on a device). Editor measurements show the Windows Mono behaviour, not the device's. Watch the gap and the trend between **Reserved vs Used**, not the absolute value.
