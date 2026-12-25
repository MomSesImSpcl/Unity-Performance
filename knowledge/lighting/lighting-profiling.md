# Light and realtime shadow cost is too high: what to change first

Unity 6.7 / URP 17.7. Open when the game lags or the frame rate (fps) drops because of lights or shadows: a night scene with lamps, torches, lanterns or spotlights, the sun, or a phone or VR headset that gets hot.

1. Measure a Player ([how](../measurement/capture-procedure.md)): main thread, render thread, GPU, **Shadow Casters Count** (Profiler > Rendering). CPU above GPU: fewer casters and draws. GPU above CPU: smaller light ranges, cheaper filtering, another path.
2. Change **one setting**, measure again, compare the picture from the same camera.
3. Write code only when the settings are used up. In a forest with 13,700 casters the two settings of the first row took 3.4 ms a frame; two hand-written solutions with their own LODs took 4.0 and 4.5 ms.

| You see | Change | Measured | Risk for the picture |
| --- | --- | --- | --- |
| Thousands of casters, CPU-bound | GPU Resident Drawer and small-mesh culling per cascade: [casters](shadow-casters.md) | frame 6.1 → 3.4 ms, GPU 2.9 → 3.1 | small far shadows go |
| Shadows of point lights | Spot light (1 map, not 6), shorter Range, Cast Shadows off on small props | 8 lights: 742 → 72 shadow draws, added frame time 2.7 → 0.45 ms | a cone instead of a sphere |
| Many lamps, GPU-bound | Range before count; Rendering Debugger > Lighting Complexity shows overlap | GPU frame with 64 lights: 30 m 4.1 ms, 8 m 0.9; 225 lights at 8 m 1.7; none 0.6 | smaller pools of light |
| Many wide lights | Deferred+ or Forward+, not Deferred: [path](rendering-path-selection.md) | GPU frame with 64 lights: 3.2, 4.1 and 10.0 ms | none seen |
| Sun shadows | Max Distance, then cascades: [settings](urp-shadows.md) | 200 / 80 / 30 m: 1,184 / 719 / 123 casters; 4 → 1 cascades −0.13 ms | far shadows end, near ones get coarser |
| Soft shadows, GPU-bound | Quality High → Low per light: [filtering](shadow-filtering-pcf.md) | extra cost 0.22 → 0.09 ms | harder, stepped edge |
| Lamps that never move | Draw static casters once, redraw only what moves: [ready script](cached-lamp-shadows.md) | 40 torches: 7.2 → 3.9 ms, with Low filter 3.0 | slightly softer with few lamps in view |
| Lamp shadows blocky, blurry, detached or changing while walking; "Reduced additional punctual light shadows resolution" | [Atlas](shadow-atlas.md) | | |

Little effect in the test: shadow map 8192 → 1024 (−0.08 ms). Slower: the Screen Space Shadows feature (+0.24 ms), it still draws the shadow map.

Test: 6000.7.1f1, D3D12, GTX 1080 Ti, i7-5930K; single settings at 3840×2160, whole scenes at 1920×1080. Not measured on phones. Use the direction, not the numbers ([conditions](../../research/lighting-shadow-performance/measurements.md)).

**Other symptoms**: [CPU light setup](light-assignment.md), [reflection spikes](reflection-performance.md), [probe and APV spikes](probe-performance.md), [lightmap memory](lightmap-memory.md), [2D lights](../2d/2d-lights-profiling.md), [own shadows and contact shadows](custom-shadows.md).

**Markers**:  `MainLightShadow`, `AdditionalLightsShadow` and `Inl_Forward+ Setup` (`Complete`, `Upload`). For markers at near-release speed build with the Instrumented managed variant.

**Mobile and VR**: few additional lights, short ranges, shadows only from the sun ([rules](urp-shadows.md)). Tile-based GPUs pay for extra depth, screen-space and G-buffer passes: [tile-based GPUs](../shaders/gpu-tile-based.md). Measure after the device is warm, with Android GPU Inspector, Arm tools or Xcode.
