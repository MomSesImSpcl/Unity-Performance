# Many lights: how many realtime lights, and hundreds of lamps in a city or dungeon

Unity 6.7 / URP 17.7. Open for "how many realtime lights or shadow-casting lights can I have" on a phone or PC, when adding point lights kills the fps, and for a level with 50 or 300 lamps, torches or headlights. First try shorter ranges and shadows only where they show: [what to change first](lighting-profiling.md). Limits per camera: [light cost](light-assignment.md).

**There is no safe number for every device.** On the test PC (GTX 1080 Ti, 1920×1080) the whole GPU frame took 1.7 ms with 225 lights of 8 m range without shadows, and 0.6 ms with none. Shadows cost more than light: give them their own, much smaller budget, and count a point light as 6 shadow maps, a spot as 1.

| Scene | Keep realtime | Replace |
| --- | --- | --- |
| Street, night city | the nearest lamps, moving headlights | far lamps: emissive bulb and a baked or painted pool of light |
| Shop, large interior | short ranges per aisle or room | static lamps baked; objects lit by probes |
| Torches in a dungeon | the near ones, shadows on one to three | flicker by intensity; far ones only flame and baked glow |
| Explosions, muzzle flashes | one short light without shadows per group | emissive particles for the rest |
| Headlights, flashlight | spots with a cookie; reserve shadow space for them | |
| Players carrying lights | own and near players | others: emissive lamp, a small light without shadow |

**Pool with priorities**, when lamps still exceed the budget:

```csharp
// Lamps: positions of all authored lamps; _pool: a fixed number of Light components.
for (var i = 0; i < _lamps.Length; i++)
    _order[i] = (_lamps[i].position - eye).sqrMagnitude * (_active[i] ? 0.8f : 1f); // bonus: no flicker at the border
Array.Sort(_order, _index);                      // reset _index to 0..n-1 before; below 1,000 lamps, 4 times a second
```

- Give the first lamps of `_index` a light of the pool. Fade intensity over 0.2–0.5 s when a lamp changes hands, then disable the light. Move a lamp's light only while it is dark.
- Judge by the **lit area**, not by the lamp: a lamp behind the camera can light the wall in view. Rooms and doors help as groups.
- Reserve places for lights that matter for play (own flashlight, a warning lamp).
- Do not switch shadows on and off in turns to save time: URP keeps no old shadow map, the shadow is gone. For lamps that stand still: [draw them once](cached-lamp-shadows.md).

Day and night: bake or blend the indirect light ([probes](probe-performance.md)), keep one realtime sun. Mixed lights still cost realtime light and shadows.

Check a walk through the fullest place: no pop at the border, shadows stay on the important lamps, worst frame and not only the average.

Sources: [Unity optimization](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/shadows-in-urp/shadows-optimization); [measurements](../../research/lighting-shadow-performance/measurements.md). The budget split and fade times are starting points, not measured.
