## URP assets, quality levels and mobile choices

Setting-by-setting costs: [URP settings checklist](urp-settings-checklist.md), [URP settings](urp-settings.md). Tiers at runtime: [Quality tiers](quality-tiers.md).

- **Two assets**: the URP Asset holds quality, lighting, shadow and post-processing settings; the Renderer Data asset (Universal or 2D) holds renderer logic and features. The Renderer List in the URP Asset links them; the first entry is the default for all cameras, including the Scene view. A camera can pick another renderer from the list, also by script.
- **One URP Asset per quality level**: assign each in Project Settings > Quality. If a Quality Level has no Render Pipeline Asset, Unity uses the one set in the Graphics panel. This is a common confusion: the asset you edit may not be the one the Game view uses.
- **Switching at runtime or per scene**: set both `GraphicsSettings.defaultRenderPipeline` and `QualitySettings.renderPipeline` (Unity's sample script does this in `OnEnable`).
- **2D Renderer**: some 3D-rendering options in the URP Asset do not affect the final result.
- **Convert quality levels**: Render Pipeline Converter > Rendering Settings creates URP Assets that match the Built-In quality levels as closely as possible, for testing quality levels. The read-only material converter can take significant time.
- **[mobile]** Additional light shadows are very expensive; point lights with cookies can suggest shadows (Unity's Garden sample does this). Settings: [URP shadows](../lighting/urp-shadows.md).
- **[mobile]** Reduce rendered pixels: render scale 96 / `Screen.dpi` and other mobile settings are in [URP settings](urp-settings.md).
- **Camera Stack and Volumes** can be changed from code (`GetUniversalAdditionalCameraData().cameraStack`, `volume.profile.TryGet<T>`); a stack adds a camera, so see [Cameras, lights and shadows](../lighting/cameras-lights-shadows.md) for its cost.

Sources: https://unity.com/resources/introduction-to-urp-advanced-creators-unity-6 (p17-20, p23, p29-30, p105-106, p131, p134, p185-187)
