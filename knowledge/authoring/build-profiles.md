# Build Profiles

Open when: setting up build configurations (debug, test, release, demo), per-build scenes or defines, client vs dedicated server builds, or command-line/CI builds. Unity 6 replaces Build Settings with Build Profiles.

## Setup

- **File > Build Profiles**. Each installed platform has a platform profile; **Add Build Profile** creates a custom profile for a platform, saved as an asset (e.g. `Assets/Settings/Build Profiles/`). Commit these assets so the team and CI share them.
- Per custom profile:
  - **Override Global Scene List**: the profile's own scene list (index 0 is the entry scene).
  - **Scripting Defines**: added to the project's defines, never replacing them (e.g. `CHEATS`, `DEMO`).
  - **Customize player settings**: profile-specific Player Settings (e.g. a demo splash screen).
  - Platform options such as Development Build.
- **Switch Profile** makes one active; the Editor recompiles with its defines.

## Client vs dedicated server

- Client: a profile on the desktop/mobile platform with menus, UI and all gameplay scenes.
- Server: a profile on the **Dedicated Server** platform (Windows/Linux/macOS Server, installed as a module per OS). It builds headless and defines `UNITY_SERVER`.
- A Linux server built with Unity 6000.7.1f1 needs glibc 2.34 or newer (Debian 12, Ubuntu 22.04). On Debian 11 it stops at start with `GLIBC_2.34 not found`. Ask the hoster, or tell players who host.
- Override the server's scene list with server scenes only, and guard client-only code with `#if !UNITY_SERVER` (audio, UI, VFX, input) so it isn't compiled in.
- Server builds drop audio, lighting threads, render/UI/input/audio PlayerLoop callbacks and GPU-only texture/mesh data (Read/Write off); **Enable Dedicated Server Optimizations** also drops shaders and fonts. Addressables and subscenes keep GPU data. A normal player in `-batchmode -nographics` strips nothing.
- Topology and role selection: [Authority and topology](../networking/authority-topology.md), [network testing](../networking/testing-debugging.md).

## Building from code and CI

```csharp
static class Builds
{
    [MenuItem("Tools/Build/Server")]
    static void Server()
    {
        var profile = AssetDatabase.LoadAssetAtPath<BuildProfile>("Assets/Settings/Build Profiles/Linux-Server.asset");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerWithProfileOptions
        {
            buildProfile = profile,
            locationPathName = "Builds/Server/Server.x86_64",
            options = BuildOptions.None,
        });
        if (report.summary.result != BuildResult.Succeeded) throw new BuildFailedException("Server build failed");
    }
}
```

Command line, no script needed:

```text
Unity -batchmode -quit -projectPath . -activeBuildProfile "Assets/Settings/Build Profiles/Linux-Server.asset" -build Builds/Server/Server.x86_64
```

- `-activeBuildProfile` takes a path relative to the project root and applies the profile's defines before compiling, also for a following `-executeMethod`.
- Some platforms need the platform file extension in the `-build` path (`.exe`, `.apk`).

## Pitfalls

- A profile's defines apply only while it is active (and in its builds): switch profiles to check that both sides of each `#if` compile.
- Player Settings not customized in a profile come from the shared Player Settings; changing those affects every profile.
- Incremental builds reuse scene and shader callback output: after a change bump `GetVersion()` (`AssetPostprocessor.OnProcessScene`, 6.7) or `[BuildCallbackVersion]` (`IPreprocessShaders`); register assets a scene callback reads on `context`.
- No profile setting strips Editor code: it stays out of builds only via Editor-only asmdefs or `#if UNITY_EDITOR` ([Editor tooling](editor-tooling.md)).
