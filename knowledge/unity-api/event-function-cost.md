## Event function cost and Player loop

Manager pattern: [Update architecture](update-architecture.md).

- **Why many callbacks cost**: Unity keeps internal lists of objects to call. Enabling or disabling a MonoBehaviour adds or removes it. Each `Update`/`FixedUpdate`/`LateUpdate` crosses from native code into managed C#: small per call, large at hundreds or thousands of components.
- **Custom update manager pays off when**: hundreds or thousands of per-frame callbacks exist, especially when many return at once (`if (!rareCondition) return;`). Not a one-size-fits-all fix (alternatives: ECS, Player loop customizing); profile first to confirm it is the right one.
- **Subscribe only while work is needed** (`Register` in `OnEnable` or when the condition becomes true, `Unregister` in `OnDisable` or when it ends). This saves the native-to-managed call and the per-frame check.
- **Manager pitfall**: objects can unregister while the manager iterates its list (the manual's sample comments on iterating backwards but does not). The sample null-checks the manager instance in `OnDisable`.
- **Instantiate cost**: prefabs with many MonoBehaviours instantiate slower because `Awake` and `OnEnable` run on each.
- **Implement only callbacks you need**: an `OnGUI` method, even empty, on any object adds IMGUI processing to every frame.
- **Put physics code in `FixedUpdate`**; use `LateUpdate` only for work that must follow all `Update` calls and animation (camera follow, head look-at).
- **Awake/Start order**: all `Awake` calls finish before the first `Start`; order between objects is arbitrary.
- **Player loop customizing**: inserting a custom system is the lowest-risk change. `PlayerLoop.SetPlayerLoop` replaces the whole loop, so the passed loop must contain every system you keep. Start from `GetCurrentPlayerLoop` if the loop was already changed. Removing systems (for example Physics, AI, XR updates in a mobile game) is possible; replacing a system removes its default functionality. Install at startup with `[RuntimeInitializeOnLoadMethod]`; a system is identified by its `PlayerLoopSystem.type` (the sample uses an empty class).

Sources: https://docs.unity.com/en-us/engine/6000.6/manual/scripting/managing-update-order/events-per-frame-optimization, https://docs.unity.com/en-us/engine/6000.6/manual/scripting/managing-update-order/event-functions, https://docs.unity.com/en-us/engine/6000.6/manual/scripting/managing-update-order/player-loop-customizing
