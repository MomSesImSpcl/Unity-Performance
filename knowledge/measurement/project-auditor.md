## Project Auditor (static analysis)

Package from Unity 6.1. Scans scripts, assets and settings without running the game; reports issues by severity (Major, Moderate, Info).

- **[DEFAULT] Use its Code view filtered by memory** to list every line that causes a managed allocation and the non-allocating API alternatives (e.g. `CompareTag`), as a complement to Profiler call stacks. Fix Major issues first, especially in per-frame paths such as `Update`.
- **Settings checks**: Player and Quality settings recommendations per target platform (build targets, resolution, texture compression and more).
- **Custom rules** for project-specific checks (texture settings, sizes, or more complex rules).
- **[DEFAULT] Run it in CI or the build** and fail the check when a change adds new issues (its API exposes the report); at least run it before milestones and releases.
- **Domain Reload view**: lists statics and script state you must reset yourself before disabling Domain Reload on entering Play mode. Needs **Use Roslyn Analyzers** enabled in Preferences. Fix all listed issues, then disable Domain Reload.
- **Shader variants**: after a build it parses `Editor.log` to list every shader, keyword and compiled variant, and parses `Player.log` after a run to show which variants the game actually used. Without it, search `Editor.log` for lines starting with `Compiled shader` (variant count per graphics API) and `Compressed shader` (size). Use the result to drive scriptable shader stripping (smaller builds, faster builds, less runtime memory).
