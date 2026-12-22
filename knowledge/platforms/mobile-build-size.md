## Android and iOS: build size and delivery [mobile]

Open when an Android or iOS build exceeds a store or download limit. Also open [mobile](mobile.md) and [build size modules](build-size-modules.md).

### Android
- **Split APKs by target architecture** (APK output only; mainly Google Play): one APK per CPU architecture instead of one with all of them. Google Play requires AAB for new apps, which splits per device automatically.
- **Split Application Binary** (Publishing Settings): APK output gets a main APK plus OBB expansion file; AAB gets a base module plus Play Asset Delivery asset packs. The device installs a lighter app, then downloads assets.
- **Compression Method**: smaller app, but loading can be slower when decompression takes longer.
- **Minify (ProGuard)**, Release and/or Debug: smaller app and, per the manual, better performance. It can strip needed code, so test every minified build; list keep rules in `Assets/Plugins/Android/proguard.txt` via Custom Proguard File.

### iOS
- Create the final build with **Product > Archive** in Xcode (release configuration, debug symbols stripped). Keep a margin under the 200 MB over-the-air limit (users can override it since iOS 13).
- Player settings: **Strip Engine Code** on, script call optimization **Fast but no exceptions** (per the Manual it disables exception handling for speed, at the expense of limited compatibility), API Compatibility Level **.NET Standard** (not a size lever by itself: the same code built the same size at .NET Framework on Windows x64 Mono and IL2CPP; at .NET Framework a `csc.rsp` reference to a Framework-only assembly such as `Mono.Simd` or Dataflow builds and runs on a Mono player but fails the IL2CPP build in UnityLinker with `IL1005`, while at .NET Standard the same reference already fails compilation with `CS0006`, 6000.6.11f1); remove unneeded dependencies. **Managed Stripping Level** shrinks only the managed part: High against Minimal cut a small Windows x64 player by 0.72% on Mono (`Managed/` -7.1%) and 2.8% on IL2CPP Release (`GameAssembly.dll` -16.1%, `global-metadata.dat` -19.9%), every other file unchanged.
- Generic containers with value types add generated code per type. Only when the build is size-bound: avoid them, or set IL2CPP Code Generation to **Optimize for code size and build time** (one shared body for all value types), which makes generic code slower (a hand loop over `List<int>` ran 3-5x slower on Windows x64); keep hot loops non-generic over arrays or spans.
- Stripping can remove classes the app needs: run the stripped build on the simulator and read the Xcode console. Linker files (`link.xml`; 6.7 adds `link.substitutions.xml` and `link.attributes.xml`): [managed stripping](../compiler-runtime/managed-stripping.md).
- Manual figures: an empty project is about 20 MB in the App Store without size work and under 12 MB with code stripping (zipped, with DRM).
- **App thinning**: on-demand resources (ODR) and **app slicing** (AssetBundle variants, lowercase names, chosen by device, memory, graphics (Metal) or display color space; needs Use On Demand Resources and a Variant map). Build slice bundles uncompressed.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/android/building-and-delivering/optimize-distribution-size, https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/iphone/ios-developing/performance/player-size-optimization, https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/iphone/ios-building-and-delivering/app-thinning/ios-app-slicing
