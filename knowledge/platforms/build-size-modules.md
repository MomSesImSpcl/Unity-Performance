## Build size: Build Analysis, engine modules, physics, Android LTO [mobile, Web]

Open when a Web, Android or iOS build is too large after the basics in [Android and iOS build size](mobile-build-size.md) and [Web](web.md). Managed code and linker files: [managed stripping](../coding/build-settings.md#managed-stripping-and-linker-files).

### Find what is large
- **Build Analysis** (Window > Analysis > Build Analysis) lists every build with total size and duration, time per build step and **Cache Reused** (share of content reused from the previous build); its Assets tab lists every asset by output size. Use it instead of reading `Editor.log`.

### Engine code
- **Strip Engine Code** (IL2CPP) leaves out engine code nothing references. An unused module then costs nothing even while its package is enabled: in an empty 6000.7.1f1 scene, the default Localization Runtime and Smart Strings modules left Windows IL2CPP and Web players byte-for-byte the same size, because UnityLinker drops module assemblies nothing references. A Windows Mono player ships every engine module DLL whatever the package list says.
- **Disable unused built-in packages** (Package Manager > Built-in > Disable): their API becomes a compile error, their components are ignored in Play mode and stripped from builds, and on engine-stripping targets (Web, iOS, Android) none of their code is built in.
- **Physics GameObject SDK: None** (Project Settings > Physics, then restart the Editor), only in projects with no 3D physics use at all, queries included: with Strip Engine Code on, this setting is what lets engine stripping remove the physics integration; every physics API and component stops working. An empty 6000.7.1f1 scene (IL2CPP, Managed Stripping High) built 22% smaller for Web (Wasm 13.3 to 9.9 MB, -26% gzipped too) and unchanged for Windows, which ships a prebuilt `UnityPlayer.dll`; Android and iOS not measured.
- **Android Link Time Optimization: Thin** (IL2CPP, non-development builds) links a precompiled ThinLTO engine library (`libunity.so`); Unity says it improves runtime performance and reduces memory use, and it does not change IL2CPP's own compilation. In 6.7 it works together with Strip Engine Code. Size, speed and memory effect not measured.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/building-and-publishing/build-analyze-builds/build-analysis-window-reference, https://docs.unity.com/en-us/engine/6000.7/manual/packages-list/managing-packages-window/upm-ui-disable, https://docs.unity.com/en-us/engine/6000.7/manual/physics-section/physics-remove-backend, https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/android/building-and-delivering/build-settings
