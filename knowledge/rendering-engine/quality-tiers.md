## 6. Quality tiers and adaptation (standard equipment for mobile)

- `QualitySettings.SetQualityLevel` plus a custom tier table: map devices (SystemInfo VRAM / chipset) to low/medium/high, controlling resolution (Render Scale), shadows, post-processing, effect density, and target frame rate.
- The **Adaptive Performance** package (Samsung GameSDK and others): read the device's thermal state and bottleneck hints at runtime, and proactively reduce quality to hold frame rate before throttling kicks in, avoiding a hard drop from thermal throttling.
- Use `FrameTimingManager` to sample real frame times in production and adjust the tier table dynamically via remote config — extending the optimization loop into live operation.

Platform-specific settings and budgets: [platforms](../platforms/INDEX.md).
