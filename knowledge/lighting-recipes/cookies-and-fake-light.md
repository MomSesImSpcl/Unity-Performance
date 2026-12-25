# Light patterns (cookies) through leaves, blinds, windows, and cheap fake lights

Unity 6.7 / URP 17.7. A cookie is a picture in front of a light: white lets light through, black holds it back. It needs no real tree or window and costs far less than their shadows: [cost](../lighting/light-assignment.md). How to run the lines: [step by step](light-from-a-wish.md).

## Light spots under trees
```csharp
LightLook.Cookie(light.Sun(height: 52, direction: -150, "#FFF2D0", intensity: 5f), (x, y) => Mathf.SmoothStep(0.05f, 1f, Mathf.PerlinNoise(x * 9f, y * 9f) * 2.2f - 0.6f), meters: 6f);
```
Sun stronger than without pattern (5 instead of 3.5), because half of it is held back. `meters`: size of one repeat; spots of 0.3 to 1 m look real.

## Blinds, bars
```csharp
LightLook.Cookie(light.Spot("Blinds", face + new Vector3(-2.2f, 0.9f, -2.6f), face + new Vector3(0.3f, -0.2f, 0f), "#FFE0B8", brightness: 2.5f, angle: 50, edge: 0.95f), (x, y) => Mathf.Repeat(y * 12f, 1f) < 0.6f ? 1f : 0.03f);
```
`y * 12f` = twelve slats over the whole pattern. For a detective office: one Spot instead of the sun, ambient a tenth.

## Window on the wall, without a window
```csharp
LightLook.Cookie(light.Spot("Window", face + new Vector3(-3f, 1.5f, 0.5f), face + new Vector3(0.6f, 0.2f, 4.9f), "#8FB4FF", brightness: 1.5f, angle: 40, shadow: 0f, edge: 0.95f), (x, y) => Mathf.Max(Mathf.Abs(x - 0.5f), Mathf.Abs(y - 0.5f)) < 0.33f && Mathf.Min(Mathf.Abs(x - 0.5f), Mathf.Abs(y - 0.5f)) > 0.02f ? 1f : 0f);
```
The pattern of a Spot fills its cone: 40° at 5 m is 3.6 m wide. Edge 0.95, else the cone fades before the window ends.

## By hand
Texture Type **Cookie**, wrap mode Repeat for the sun, Clamp and a black border for a Spot. Assign it to Cookie on the Light; Cookie Size appears only for the sun. A Point light needs a cube map. Mask for one opening (sun only through the gate): put the sun object into the opening, the pattern is centered on it, `meters` 16, 1 inside the opening and 0 around it. No effect at all: Light Cookies is off in the URP asset. Colors turn gray: Cookie Atlas Format in the URP asset is a Grayscale one.
The pattern made by the code lives in the scene file; save it as a texture if several scenes use it.

Moving leaves or clouds: change `lightCookieOffset` of the light's Universal Additional Light Data a little per frame.

## Cheap fakes
| Instead of | Use |
| --- | --- |
| lamps far away | only glowing glass (emission) beyond about 30 m |
| shadow below a small or far character | round dark decal: [decals](../vfx/INDEX.md) |
| light that bounces back from a sunny floor | Point light without shadow just above it, brightness 0.2, color of the floor |
| beam in the dust | additive cone or [sun beams](../post-processing-recipes/screen-space-lighting.md); fog in URP is not lit |
| ten small lamps on a shelf | one wide Spot, and the glass glows |
