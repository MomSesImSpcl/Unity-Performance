# Light a scene step by step: from a wish, a mood or a reference picture to values

Unity 6.7 / URP 17.7. Start here for "make it look like ..." and for a scene that has no light yet. Not in Unity right now? The values also work by hand in the Inspector.

## 1. Pick the nearest recipe
Outside: [hours of the day](outdoor-hours.md), [weather](weather.md), [forest](forest-light.md), [city and neon](night-city-and-neon.md). Inside: [any room](baked-room.md), [day, shop, office](rooms.md), [evening at home](one-lamp-at-night.md), [fire and candles](firelight-rooms.md), [castle, church, cave](castle-church-dungeon.md), [dark but playable](dark-but-playable.md). [Characters, items](character-and-item.md), [boss](boss-arena.md). [2D](2d-light-moods.md). Color moods such as horror or fantasy: [looks](../post-processing-recipes/INDEX.md).

## 2. Run it
Save the scene. Copy [LightLook.cs](../../templates/LightLook.cs) and [PostLook.cs](../../templates/PostLook.cs) into an `Editor` folder, and next to them:
```csharp
using UnityEditor;
using UnityEngine;
using static UnityEngine.Rendering.Universal.TonemappingMode;

static class MyLight
{
    [MenuItem("Tools/My Light")]
    static void Run()
    {
        var light = new LightLook(Camera.main); // takes the "before" picture
        var look = new PostLook("Assets/Looks/My light.asset");
        Vector3[] lamps = LightLook.Places("Lantern");      // objects with this name, also Lantern (1)
        Renderer[] lampGlass = LightLook.Parts("Lantern");
        // lines of the recipe
        look.Apply(Camera.main);
        Debug.Log(light.Save("Logs/light.png")); // left before, right after
    }
}
```
`brightness` and `at` mean: this much light on a surface this many meters away, so the values fit rooms of any size. [How bright](lamp-brightness.md).

## 3. Look at the picture, change one thing, run again
Rooms: the order in [any room](baked-room.md). Everything else:
1. **Ambient light** only: shapes in the dark parts just visible.
2. **One main light** from the side. Its shadow shows form.
3. **Lamps** where the player should look or go; one place clearly the brightest.
4. **Shadows** for one to three lamps.
5. **Colors and glow** last.

| Wish | Change |
| --- | --- |
| Cozy, warm | lamps 2200 to 2700 K, dark gray-brown ambient, blue only from the window, brightest at the table or fire; [bake the room](baked-room.md) |
| Cold, sterile | even light, 5000 K or more, nearly no shadows |
| Mysterious | one lamp, moon through a window: [one lamp at night](one-lamp-at-night.md) |
| Dramatic | light from the side or behind, shadows full, few lamps |
| Friendly, for children | bright ambient, soft shadows, strength 0.6 |
| More depth | background brighter or bluer than the figure |
| Not so dark | exposure +0.3, then ambient; lamps last |

## From a picture or screenshot
Read from it, in this order: where do the shadows point (direction), how long are they (height, [table](shadow-problems.md)), are their edges sharp (sun) or soft (sky), what color are light and shadow, how dark is the darkest place that still shows something, where is the brightest place. Set these six, then compare both pictures side by side at small size. Ask if the picture shows a mood or an exact place.

## Done means
You have seen the picture. The player, enemies and the way out are visible in it. `Save` reports no setting that hides light. Too slow afterwards: [light cost](../lighting/lighting-profiling.md). Not possible to render here? Then say so.
