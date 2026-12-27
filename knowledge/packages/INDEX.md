# Unity package catalog

Unity's built-in modules and registry packages, each with a docs link. Before writing a system or tool, open its group and use a package that covers it.

- The project's choices win: read its `.unity-handbook/package-overrides.md`, or in an older project `.unity-perf/package-overrides.md`, if it exists ([template](../../templates/package-overrides.md)). Never create, edit or migrate it unless the user asks; never invent a docs link.
- Check `Packages/manifest.json` first: use installed packages; suggest a missing one in one line with why; add it only after the user says yes.
- Installed package's docs (offline, exact version): `search_knowledge`, or grep `Library/PackageCache/<package>@*/Documentation~`. Nothing there (modules, Burst, URP): web link.
- Performance rules: each area's category. Deprecated or replaced: [replacements](replacements.md).

- [Core engine modules](modules-core.md): accessibility to NVIDIA: AI, animation, audio, localization
- [More engine modules](modules-more.md): particles to analytics: physics, sprites, terrain, UI
- [Web and XR modules](modules-web-xr.md): web requests, video, vehicles, wind, XR
- [2D](2d.md): animation, Aseprite/PSD import, pixel perfect, sprites, sprite shape, tilemaps
- [Rendering](rendering.md): URP, HDRP, SRP core, Shader Graph, VFX Graph, post-processing, denoising
- [Animation and cinematics](animation-cinematics.md): rigging, Cinemachine, Timeline, Recorder, Alembic, FBX
- [World and gameplay](world-gameplay.md): ProBuilder, Splines, terrain, navigation, input, uGUI, localization, behavior, AI
- [DOTS and performance](dots-performance.md): Entities, Collections, Mathematics, Unity Physics, Adaptive Performance
- [Profiling and testing](profiling-testing.md): Memory Profiler, Profile Analyzer, Project Auditor, test frameworks, logcat
- [Assets and delivery](assets-delivery.md): Addressables, build pipeline, CCD, Asset Manager, zip, EDM
- [Multiplayer](multiplayer.md): NGO, Unity Netcode, Transport, Multiplayer services, Vivox, dedicated server
- [Unity Gaming Services](services.md): authentication, Cloud Code, Cloud Save, economy, leaderboards, analytics, remote config
- [Monetization and mobile](monetization-mobile.md): Ads, LevelPlay, IAP, notifications
- [XR](xr.md): management, OpenXR, Meta, AR Foundation, ARCore, ARKit, visionOS, Interaction Toolkit, hands
- [Platforms and build](platforms-build.md): Microsoft GDK, Steamworks, Platform Toolkit, Linux toolchains, web stripping
- [Editor and workflow](editor-workflow.md): Rider, Visual Studio, coroutines, Version Control, tutorials, AI assistant
