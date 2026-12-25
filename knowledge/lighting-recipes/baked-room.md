# Any room: daylight, lamps, and the light that comes back from walls and floor (bake)

Unity 6.7 / URP 17.7. For every room that does not change while the game runs. In a real room walls, floor and ceiling throw light back. Without a bake one ambient color replaces that: walls stay gray beside a fire, a shadow is a cut-out, metal is dull. How baking works: [set-up](../authoring/lighting-setup.md), [cost and memory](../lighting/lightmap-memory.md).

Shop and day room ready to use: [rooms](rooms.md). Fire: [tavern](firelight-rooms.md). One lamp at [night](one-lamp-at-night.md). Any other room, in this order:

1. **Prepare.** Walls, floor, ceiling, furniture **Static**; models with **Generate Lightmap UVs** (import settings). Switch on **Box Projection** in the URP Asset (Lighting > Reflection Probes). Save the scene.
2. **Outside.** Sun or moon through the window; ambient light and sky in the color of the hour. With a bake they enter only through openings, so they no longer make the room gray.
3. **Openings and panels.** An `Area` light in each window, door or gate, facing in, and below each glowing ceiling panel. It gives the soft light, costs nothing in the game and exists only in the bake.
4. **Lamps** with shadows, brightness from [this table](lamp-brightness.md), `.range` up to the far wall. One of them clearly the brightest.
5. **Bake** after the last light line: bounced light, light probes for people and movable things, a reflection of the room.
6. **Exposure** last: evenly lit shop 0.35, fire 0.75, daylight or one lamp 1.

```csharp
light.Area("Window", middle, pointInside, "#CFE0FF", intensity: 40f, new Vector2(1.2f, 1.2f)); // sunny day; other hours and sizes: lamp brightness
light.Area("Panel", belowPanel, floorBelow, "6400K", intensity: 34f, new Vector2(1.2f, 0.3f));
Debug.Log(light.Bounce(new Bounds(roomCenter, roomSize), strength: 1.2f)); // inside of the room in meters
```
A 10 x 8 m room took 40 to 75 s (GTX 1080 Ti), the first one longer.

**Already baked?** `Bounce` sets all lamps to Mixed and replaces the lighting settings and the bake, no Undo.

## Still wrong?
- **Too dark:** brighter lamps or openings, not more `strength`. With 2 to 4 the room gets flat, wood-colored and shows light leaks.
- **Everything orange or red:** wood and brick color the light again and again. White balance -20 to -26, less strength.
- **The niche around a fire burns out:** `light.Lamp("Fire", ...).bounceIntensity = 0.6f`.
- **Window pattern twice on the floor, or a bright strip above the window:** a Spot stands in the window beside the sun or moon. Take an `Area` there instead.
- **Floor, shelves or walls bluish at night:** they mirror the sky, not the room. The reflection probe must reach 0.2 m past the walls with Blend Distance 0 (`Bounce` does both), so give the real `roomSize`.
- **Person too dark or too bright:** `roomSize` must contain the whole room, else the probes are missing.
- **Mist outside, clear air inside:** after `light.Fog(...)` set `RenderSettings.fogMode = FogMode.Linear`, start 10 m (behind the longest view in the room), end 34 m.
- **Rows of light dots:** sun through the joints of a gate or wall. A [cookie](cookies-and-fake-light.md) on the sun, set after the bake, bright only in the opening.
- **A lamp flickers or goes out:** its bounced light stays on the walls. Fine for a flicker; for a switch bake without that lamp.

Not possible: levels built while the game runs. There take the ambient color from the lit walls (brown by a fire), not blue, or [real-time GI](../authoring/lighting-probes-gi.md).
