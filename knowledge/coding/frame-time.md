# Frame time: deltaTime, hitches, pause and slow motion, fixed steps, float precision

`Time.deltaTime`, `Time.time`, `timeScale`, `Time.maximumDeltaTime` and clocks that run for hours. Physics stepping side: [Physics stepping and diagnosis](physics-settings.md#fixed-timestep-and-catch-up-steps).

## Hitches

- **Cause of spikes**: heavy computation, garbage collection or competing processes. Blocking disk loads on the main thread cause one-off hitches (the manual's example stalls just over 1 s).
- **`Time.maximumDeltaTime`** (default 0.3333 s, Time settings "Maximum allowed timestep") caps `deltaTime` and the time added to `Time.time`. After a hitch `Time.time` does not catch up: it advances as if the stall lasted the cap. Movement scaled by `deltaTime` is limited to what fits in the cap, which limits tunneling through walls. Physics objects then slow slightly after a hitch; the manual calls this usually unnoticeable and often an acceptable trade-off.
- **`Time.smoothDeltaTime`**: approximation of recent `deltaTime` with variation smoothed. It cannot predict spikes and stays above `deltaTime` for about eight frames after one. Use it to avoid fluctuating movement below the cap.
- **Test hitches**: Unity has a "Simulate hitches" page for checking how the game copes with time variation.

## Pause and slow motion

**Scaled vs unscaled**: `Time.time`/`deltaTime` follow `timeScale` (0 pauses; `Update` still runs). `unscaledTime`/`unscaledDeltaTime` ignore scale and caps: use them for work that keeps full speed during slow motion, such as UI interaction animation. Hit stops, slow motion and a pause menu in one game need [one owner of the time scale](shake-hitstop.md#hit-stop-slow-motion-and-pause-one-owner-of-timetimescale).

## Fixed steps

**Fixed update cadence**: when frame rate is above the fixed rate, a frame gets one fixed update or none (0.02 s at about 128 FPS: every 2-3 frames). Below it, a backlog of steps runs in the next frame (0.01 s at about 40 FPS: 2-3 steps per frame). Smaller Fixed Timestep means more precise physics at higher CPU load.

## Float precision

A `float` holds integers exactly only up to 2^24 (16,777,216), and its spacing grows with magnitude (time in `float` seconds moves in steps of about 0.24 ms after one hour, 7.8 ms after one day). Keep frame counters and ticks in `int` or `long` and long-running time in `double` (`Time.timeAsDouble`), not `float`. `Mathf.Epsilon` is the smallest subnormal float, not machine epsilon: never use it as a comparison tolerance. `Mathf.Approximately` uses a relative tolerance that fails near zero, so pick a tolerance for the value's scale.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/scripting/managing-time-and-frame-rate/time-handling-variations, https://docs.unity.com/en-us/engine/6000.7/manual/scripting/managing-time-and-frame-rate/fixed-updates
