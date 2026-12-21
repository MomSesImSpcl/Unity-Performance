# Unity package catalog

Every Unity built-in module and registry package, one line each with its docs. Before writing a new system or tool, open the matching group: if a package already covers the feature, use it.

- The project's own choices win: read `.unity-perf/package-overrides.md` in the project if it exists (template: [package overrides](../../templates/package-overrides.md)). Never create, edit or migrate that file unless the user asks; never invent a docs link for it.
- Check `Packages/manifest.json` first: use an installed package directly; suggest a missing one in one line with why; add it only after the user says yes.
- Performance rules live in each area's category, not here. Replacements the docs state: [replacements](replacements.md).

- [Core engine modules](modules-core.md): accessibility to NVIDIA: AI, animation, audio, localization
- [More engine modules](modules-more.md): particles to analytics: physics, sprites, terrain, UI
- [Web and XR modules](modules-web-xr.md): web requests, video, vehicles, wind, XR
- [2D](2d.md): 2D animation, Aseprite and PSD import, pixel perfect, sprites, sprite shape, tilemaps
- [Rendering](rendering.md): URP, HDRP, SRP core, Shader Graph, VFX Graph, post-processing, denoising
- [Animation and cinematics](animation-cinematics.md): Animation Rigging, Cinemachine, Timeline, Recorder, Alembic, FBX
- [World and gameplay](world-gameplay.md): ProBuilder, Splines, terrain, navigation, input, uGUI, localization, behavior, AI
- [DOTS and performance](dots-performance.md): Entities, Collections, Mathematics, Unity Physics, Adaptive Performance
- [Profiling and testing](profiling-testing.md): Memory Profiler, Profile Analyzer, Project Auditor, test frameworks, logcat
- [Assets and delivery](assets-delivery.md): Addressables, Scriptable Build Pipeline, CCD, Asset Manager, zip, EDM
- [Multiplayer](multiplayer.md): NGO, Unity Netcode, Transport, Multiplayer services, Vivox, dedicated server
- [Unity Gaming Services](services.md): authentication, Cloud Code, Cloud Save, economy, leaderboards, analytics, remote config
- [Monetization and mobile](monetization-mobile.md): Ads, LevelPlay, In-App Purchasing, mobile notifications
- [XR](xr.md): XR management, OpenXR, Meta, AR Foundation, ARCore, ARKit, visionOS, XR Interaction Toolkit, hands
- [Platforms and build](platforms-build.md): Microsoft GDK, Steamworks, Platform Toolkit, Linux toolchains, web stripping
- [Editor and workflow](editor-workflow.md): Rider, Visual Studio, editor coroutines, Unity Version Control, tutorials
