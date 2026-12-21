# Input System timing and processing cost

Setup and reading input: [Input System](input-system.md).

- **Update Mode** (Project Settings > Input System Package): Process Events in Dynamic Update (the default) handles queued events just before `Update`; Process Events in Fixed Update handles them before each `FixedUpdate` and adds latency (input in a partly elapsed step waits for a later frame). Read `WasPressedThisFrame()` and `WasReleasedThisFrame()` only in the loop that matches the mode, else presses are missed or repeat. Physics with minimum latency: Dynamic, latch discrete presses in `Update`, consume them in `FixedUpdate`.
- **Event merging** combines consecutive `FastMouse` and `Touchscreen` events without button or phase changes (last position kept, deltas summed), which the docs say greatly helps 8,000 Hz mice and touch. It drops intermediate touch positions (`Touch.history`): turn it off only for drawing or precise tracing, at a processing cost.
- **Direct control reads**: `InputControl<T>.value` returns `ref readonly` and skips the copy `ReadValue()` makes, but only when assigned to a `ref readonly` local (watch for defensive copies). The opt-in feature flags `USE_READ_VALUE_CACHING` and `USE_OPTIMIZED_CONTROLS` are not guaranteed wins: compare the `InputUpdate` and `InputActionCallback` markers on the target device with each on and off. The action workflow is fast enough for most projects.
- **Precompiled layouts** (generated C# device builders) avoid reflection and garbage when devices are created at runtime.

Source: Input System package documentation (6.7.0, bundled with the 6000.7 Editor): timing-select-mode, event-merging, optimize-controls, precompiled-layouts.
