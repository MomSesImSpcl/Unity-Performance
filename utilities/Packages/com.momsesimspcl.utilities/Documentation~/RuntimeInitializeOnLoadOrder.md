# Initialization order when Play Mode starts

Checked in Unity 6000.6.11f1, in the editor, with domain reload on, for one scene with one active MonoBehaviour. A player build was not checked.

| Order | Callback | Frame |
|---|---|---|
| 1 | `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` | 0 |
| 2 | `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]` | 0 |
| 3 | `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]` | 0 |
| 4 | `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]` | 0 |
| 5 | `Awake`, then `OnEnable`, of the scene's active objects | 0 |
| 6 | `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]` and `[RuntimeInitializeOnLoadMethod]` | 0 |
| 7 | `Start` | 1 |

Notes:

- `[RuntimeInitializeOnLoadMethod]` without an argument is `AfterSceneLoad`, the same step, not a later one. Within that step the methods ran class by class: both methods of one class, then both of the next, so a default method can run before an `AfterSceneLoad` method of another class.
- A static constructor is not a step of its own. It runs on the first access to its type: right before the first `[RuntimeInitializeOnLoadMethod]` of that type, or, for a type first used in `Start`, in `Start`.
- Unity's documentation says the execution order of `[RuntimeInitializeOnLoadMethod]` methods is not guaranteed. Don't depend on the order within one step.
