## Static state with Domain Reload off

Basics (RuntimeInitializeOnLoadMethod, toggles): [Lifecycle and correctness](write-lifecycle.md).

- **What persists** (Unity 6.6 manual: domain reload is off by default on Play): non-serialized fields (MonoBehaviours, ScriptableObjects, plain C# types), static variables, and static event subscribers all keep their values between Play sessions. `[ExecuteAlways]`/`[ExecuteInEditMode]` scripts get no extra `OnDisable`/`OnEnable`.
- **Manual reset**: `[OnEnteringPlayMode]` / `[OnExitingPlayMode]` on static methods (manual example: a `static partial class`). Resetting on exit is often most efficient; reset on entry instead if code also runs in Edit mode and can change statics there.
- **Automatic reset**: `[AutoStaticsCleanup]` resets a static field on entering Play mode; `[NoAutoStaticsCleanup]` opts out. The containing type must be `partial` (else UAL0012). The analyzer is off by default: enable with `build_property.UnityEnableAutoStaticsCleanupAnalysis = true` in a `.globalconfig` next to the `.asmdef` (UAL warnings).
- **Which attribute**: events, delegates, lists of user objects, Unity object references get `[AutoStaticsCleanup]`. ID counters (uniqueness must persist) and cached immutable `GUIStyle`/`GUIContent` get `[NoAutoStaticsCleanup]`.
- **Initializer traps**: a non-readonly field's inline initializer re-runs each Play transition (fresh instance). A `readonly` collection is not replaced; `Clear()` is called on it. Static constructors do not re-run: move setup into an `[OnEnteringPlayMode]` method. Explicit static constructor plus `[AutoStaticsCleanup]` members triggers UAL0014.
- **Dispose**: if the field type has an accessible parameterless `Dispose`, it is called on the old value before a non-readonly field is reset; structs are disposed even when default, so make `Dispose` safe on a default instance.
- **Edit-mode scripts**: domain reload off skips `OnDisable`, scene reload off skips `OnDestroy`, so neither suits resetting state there.

Sources: https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/code-reload-serialization/code-reload/code-reloading-editor/domain-reloading, https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/scripting-backends/mono
