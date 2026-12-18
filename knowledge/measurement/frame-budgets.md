## Frame budget reference (by target device)

| Platform / target | Frame budget | Suggested for logic | For rendering |
|----------|--------|-------------|---------|
| Mobile 30 FPS | 33.3 ms | ~11 ms | ~11 ms (leave thermal headroom; plan against a real budget of ~22 ms total: 21.66 ms) |
| 40 FPS mode | 25 ms | | |
| Mobile 60 FPS | 16.6 ms | ~5 ms | ~5 ms (real budget 10.83 ms; hard to hold; costs more battery and heat than 30 FPS, by an amount that depends on device, content and thermal state) |
| PC/console 60 FPS | 16.6 ms | ~8 ms | ~8 ms |
| XR 72 FPS **[XR]** | 13.88 ms | | |
| XR 90 FPS (most common VR target) **[XR]** | 11.11 ms | | |
| XR / high refresh 120 FPS **[XR]** | 8.33 ms | | |
| PC high refresh 144 FPS **[PC]** | 6.94 ms | | |

On mobile, watch for **thermal throttling**: smooth at the start and dropping frames ten minutes in is usually heat-induced downclocking, not code suddenly getting slower. Use the Adaptive Performance package (Samsung GameSDK and others) to read thermal state and scale quality dynamically, or plan the stable budget with ~35% of each frame left idle: budget = (1000 / fps) × 0.65, i.e. 21.66 ms at 30 FPS and 10.83 ms at 60 FPS **[mobile]**.

- **[HARD RULE] Budget and report in frame time (ms), not FPS**: FPS hides cost (900→450 FPS and 60→56.25 FPS are both +1.11 ms) and averages hide stutter (59 frames in 0.75 s plus one 0.25 s frame "averages" 60 FPS).
- **[HARD RULE] Any single frame over budget during gameplay is a hitch.** Only non-interactive sequences (menus, loading, cutscenes) may exceed it.
- **VSync is enforced on mobile, XR and web** **[mobile]** **[XR]** **[web]**: assume it is on even if Quality settings say Don't Sync. A frame that misses the vblank is held and the previous one shown again, so fps drops in steps of the refresh rate. `QualitySettings.vSyncCount` = 1 syncs every vblank (60 Hz → 60 FPS), 2 every second vblank (halves the frame rate); Safari caps web at 60 FPS **[web]**.
- **Frequency scaling hides thermal results** **[mobile]**: a chip that clocks down after an optimization runs cooler, which is a win even when frame time looks unchanged. Watch chip frequency, idle states and temperature with Perfetto / FTrace; on Arm GPUs use the System Metrics Mali package (Profiler module + Recorder API, also usable in CI) or Arm Performance Studio's Streamline counters (memory bandwidth).
- **[DEFAULT] Profile in short bursts** **[mobile]**: a hot device reports worse numbers than players will see; let it cool 10–15 minutes between sessions.
- **[DEFAULT] Test min-spec and max-spec devices** per tier you support **[mobile]**; on console, profile old and new hardware revisions **[console]**.

## Acceptance definition

Every optimization commit must be able to answer:
- The **frame time before and after** the optimized point (same scene, same recording method)
- The **GC Alloc/frame** comparison before and after (target 0 B on hot paths)
- If rendering is involved: the **SetPass Calls / Batches** comparison before and after (Game view Stats, or the Profiler's Rendering module)
