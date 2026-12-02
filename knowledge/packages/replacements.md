## Replacements the package docs state

Use the right-hand side for new work unless the project overrides it (`.unity-perf/package-overrides.md`). Performance detail lives in the linked topics.

| Instead of | Use | Docs say |
| --- | --- | --- |
| Input Manager | `com.unity.inputsystem` | "For new projects, use the Input System"; the Input Manager stays for backward compatibility ([upgrade](../authoring/input-system.md)) |
| `WWW` class | `UnityWebRequest` (`com.unity.modules.unitywebrequest`) | `WWW` is legacy; use UnityWebRequest for new code |
| Building AssetBundles with the Scriptable Build Pipeline directly | `com.unity.addressables` | SBP page: for new projects, use Addressables for builds ([assets and memory](../rendering-engine/assets-memory.md)) |
| `com.unity.xr.oculus` | `com.unity.xr.meta-openxr` | Oculus XR is deprecated from Unity 6.5; OpenXR: Meta is the recommended path for Quest |
| Implicit XR camera tracking (legacy input helpers) | Tracked Pose Driver | With the XR plug-in framework Unity no longer tracks the camera implicitly |
| Standalone `com.unity.2d.pixel-perfect` in URP | URP's 2D Pixel Perfect Camera | The standalone package is not compatible with Scriptable Render Pipelines |
| `com.unity.multiplayer.playmode` features | The engine's Multiplayer Play Mode | Since 2.0 most features moved into the engine; new ones are added there |
| `com.unity.adaptiveperformance` docs | The Unity Manual's Adaptive Performance pages | The package now holds only samples and visual scripting nodes |

`com.unity.netcode` (Netcode for Entities) ships with the Editor as a core package from Unity 6.5. `com.unity.transport`: use 2.x where the Editor supports it.

Sources: the doc link of each package in this catalog's group files.
