# Moving lights: flicker, lightning, alarm, explosion flash, searchlight, flashlight, fade, day and night

Unity 6.7 / URP 17.7. Two scripts, both for Play mode. They change only values of lights that exist; lamps stay Realtime (a baked lamp cannot move).

## Flicker, flash, pulse, beacon
[LightMotion.cs](../../templates/LightMotion.cs) on the Light. Its intensity in the Inspector stays the average.

| Effect | Flicker | Speed | Sway | Curve (0 to 1), Seconds, Loop | Turn |
| --- | --- | --- | --- | --- | --- |
| Torch, fire | 0.15 | 3 | 0.02 | flat | 0 |
| Candle | 0.08 | 2 | 0 | flat | 0 |
| Broken tube | 0.6 | 8 | 0 | flat; or 1, short gaps of 0, 4 s, loop | 0 |
| Alarm | 0 | - | 0 | 0.1, 1, 0.1; 1 s; loop | 0 |
| Beacon, police (Spot) | 0 | - | 0 | flat | 180 to 360 |
| Lightning | 0 | - | 0 | 0, 1 at 5 %, 0.3, 0.8 at 30 %, 0; 0.4 s; no loop | 0 |
| Explosion, muzzle flash | 0 | - | 0 | 0, 1 at 5 %, 0; 0.5 s, muzzle 0.06 s; no loop | 0 |

- No loop: dark until `Play()` is called, for example from the script that starts the particles.
- Every lamp starts at another point, so torches in a row do not flicker together.
- Shadows of a swaying flame move too. Shaking instead of alive: sway 0, or no shadow.
- Lamp glass (emission) does not follow the light. For a tube that goes dark visibly, switch its material in the same moment.

**At most three flashes in one second**, and an option "reduce flashing" that sets flicker to 0.05 and replaces flashes by a slow pulse. Large, bright, red flashes are the worst for people with epilepsy.

## Searchlight sweep, fade out, color change from code
```csharp
transform.localRotation = start * Quaternion.Euler(0f, 40f * Mathf.Sin(Time.time * 0.5f), 0f); // start: as in Awake
lamp.intensity = Mathf.MoveTowards(lamp.intensity, 0f, full / 2f * Time.deltaTime); // 2 s; full: as in Awake
lamp.color = Color.Lerp(calm, alarm, t);
```
In `Update`, without LightMotion on that lamp: it writes the intensity every frame.

## Lightning: values of the flash
```csharp
light.Sun(height: 50, direction: 130, "#DCE6FF", intensity: 4f);
```
Sun from another side than usual, for 0.1 to 0.4 s, on top of the [storm](weather.md). Put it on a second Directional Light without shadows, or change the sun and set it back. Thunder comes 1 s later for every 340 m.

## Explosion: values of the flash
```csharp
light.Lamp("Explosion", new Vector3(1f, 1.2f, 8f), "#FF9A40", brightness: 4f, at: 5f, shadow: 1f);
```

## Flashlight, torch in the hand, headlights: lights that move with the player
Make the Spot a child of hand or car, 0.3 m beside the camera, 50° wide, brightness 2.5 at 5 m; [values](dark-but-playable.md). Only this lamp needs shadows. Let it follow the view with a delay of about 0.1 s: it feels held, not glued. Two headlights: one Spot with a [pattern](cookies-and-fake-light.md) of two circles instead of two shadow lamps.

## Day and night
[DayNight.cs](../../templates/DayNight.cs) on an empty object: set the sun, the lamps and minutes per day. Needs a sky material with the shader Skybox/Procedural. Lamps in its list may also have LightMotion: a torch then flickers by night and is dark by day. One Directional Light is the sun by day and the moon by night; both change places at 6 and 18 o'clock, when they are off, so no shadow jumps.
- From another script: `dayNight.Hour = 21.5f;`, with Minutes 0 to stop the clock.
- Lightmaps keep the hour of the bake: use no baked sun with it.
- Reflections keep the old sky; the script only makes them weaker at night. Exact ones: a Realtime Reflection Probe, refreshed by script once per game hour.
- Exposure stays the same, so give the grade a middle value (+0.3).
