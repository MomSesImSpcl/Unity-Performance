# Light problems: too dark, black, too bright, washed out or flat

Unity 6.7 / URP 17.7. Open when a room or level looks wrong and you do not know which setting does it. Shadows: [shadow problems](shadow-problems.md). 2D: [2D light](2d-light-setup.md). Too slow, not wrong: [what to change first](../lighting/lighting-profiling.md).

First look at one light at a time: turn all others off, take a picture, turn the next one on. Rendering Debugger > Lighting > Lighting Debug Mode shows the light without the materials.

## The room stays black or too dark, although it has a lamp
Light falls with the square of the distance: a new Point light (intensity 1) leaves 11 % at 3 m and 3.5 % at 5 m. Intensity = wanted brightness × distance²: [table](lamp-brightness.md). Shadow sides still black: raise the ambient light, not the lamp.

## Everything is black
No light and no ambient, or a camera that draws nothing. Check Environment Lighting (Window > Rendering > Lighting > Environment), the Culling Mask of light and camera, the Rendering Layers of light and mesh, and whether a baked lamp was never baked.

## Too bright, overexposed or washed out
- White areas without detail: too much light. Halve the lamp nearest to them. Exposure only if everything is too bright.
- Gray and milky, no real black: fog too dense for an interior, ambient too high, or Bloom with a threshold below 0.9.
- Colors cut off hard: no tone mapping. Camera > Post Processing on, Volume with Tonemapping Neutral.
- URP has no automatic exposure; brightness never adapts by itself.

## The scene looks flat, dull, without depth
Same light from all sides. Turn the main light so that it comes from the side (30 to 60° from the camera direction), lower the ambient light until the shadow side has about a quarter of the light, give shadows another color than light (blue outside, gray-brown in a room: [bake it](baked-room.md)), and make one place clearly brighter than the rest.

## A lamp or sign glows but does not light the wall
Emission and Bloom only change the lamp itself. Put a Point or Spot light in front of it, or bake it: material Emission > Global Illumination **Baked**, then Generate Lighting.

## Some lights are missing or pop on and off, only a few lamps work on one object
Forward has a limit of additional lights per object: 4, at most 8. So a floor made of one piece loses the fifth. Use Forward+: [which path](../lighting/rendering-path-selection.md).

## A person or moving object is much darker than the room
It cannot use the lightmap. It needs probes: [light probes and APV](../authoring/lighting-probes-gi.md).

## Metal is black
Metal shows only what it reflects. Add a Reflection Probe, bake it, and give it something bright to see: [metals](../shader-recipes/metals.md).

## Materials look like plastic
All surfaces have the same smoothness. Not a light problem first: [materials](../shader-authoring/materials.md). A single hard white light makes it worse; use a warm key and a weak cool rim.

## Pink objects
The shader is missing or not made for URP, no light setting helps: Window > Rendering > Render Pipeline Converter.

## The light or the reflections did not change after a new sky
Both keep the old sky: click Generate Lighting. In a running game `DynamicGI.UpdateEnvironment()` renews the ambient light (mode Gradient does not need it); reflections need a Realtime Reflection Probe.

## Darker or different in the build than in the Editor
The build uses another quality level with its own URP asset. Compare Additional Lights, shadows and HDR in both assets.
