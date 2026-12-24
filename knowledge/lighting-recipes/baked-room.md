# Room looks flat, walls gray, shadows blue: bake the light from the walls

Unity 6.7 / URP 17.7. In a real room walls, floor and ceiling throw the lamp light back. Without a bake one ambient color replaces that: the walls stay gray beside a fire, a shadow is a blue cut-out, metal is dull. For a room that does not change this is the biggest step after the lamps. How baking works: [set-up](../authoring/lighting-setup.md), [cost and memory](../lighting/lightmap-memory.md).

## Do it
1. Light the room with a recipe from [rooms](rooms.md) or [firelight](firelight-rooms.md).
2. Set walls, floor, ceiling and furniture to **Static**. Models need **Generate Lightmap UVs** (import settings). Save the scene.
3. After the last lamp add this line. It bakes the bounced light, light probes for people and movable things, and a reflection of the room:
```csharp
Debug.Log(light.Bounce(new Bounds(roomCenter, roomSize), strength: 2f));   // inside of the room in meters
```
4. Change the values below. A 10 x 8 m room took 30 to 80 s on a GTX 1080 Ti, the first bake longer.

The ambient color now comes in only through windows and doors. So the room gets darker and warmer: more exposure, and a dark room needs a lamp in the window.

| Recipe | strength | `Tone` | Also |
|---|---|---|---|
| Tavern | 2 | exposure 0.9 | |
| Living room | 2.5 | exposure 1, temperature -14, tint -8, saturation -10 | |
| Candles only | 4 | exposure 1.3, temperature -12, tint -10, contrast 6, saturation -12 | candles 2400K instead of 2000K |
| Room by day | 3 | exposure 1.2, temperature 4, contrast 0 | window lamps "#DCE8FF", brightness 2.5, angle 140 |
| Dark room, one lamp | 4 | exposure 1.2, temperature -8, contrast 4 | the line below |
| Shop | 1.5 | exposure 0.7, temperature -8, contrast 14, saturation 8 | below each ceiling panel a Spot 5000K, brightness 0.5, angle 160, shadow 0 |

Moonlight for the dark room, `windows` as in the room by day:
```csharp
foreach ((Vector3 window, Vector3 floor) in windows) light.Spot("Moon window", window, floor, "#7F9CFF", brightness: 0.8f, angle: 140, shadow: 0.8f);
```

## Still wrong?
- **Everything red or pink:** wood and brick color the light again and again. Tint -8 to -10 and less saturation, not only a cooler white balance.
- **Corner black:** strength up to 4, then a weak lamp there. Not more ambient light: it does not reach the corner.
- **Hard edge between two wall pieces:** make the wall one mesh. **Blotches:** more `indirectSampleCount` in `Bounce`.
- **Person too dark or too bright:** `roomSize` must contain the whole room, else the probes are missing.
- **A lamp flickers or goes out:** its bounced light stays on the walls. Fine for a flicker; for a switch bake without that lamp.

No gain: an evenly lit corridor (hospital, office). Not possible: levels built while the game runs. There take the ambient color from the lit walls (brown by a fire), not blue, or [real-time GI](../authoring/lighting-probes-gi.md).
