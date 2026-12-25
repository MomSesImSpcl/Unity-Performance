# Lamps and torches that never move: draw their shadows once (ready script)

Unity 6.7 / URP 17.7, Forward and Forward+. Open when many torches, lanterns or street lamps with shadows make the game slow although only a few characters move. URP draws every shadow map again in every frame and has no switch against it; this component draws the still objects once per lamp and then only the moving ones.

First the [settings](lighting-profiling.md): spot instead of point light, shorter range, Cast Shadows off on small props.

## Set up

1. Copy [CachedLampShadows.cs](../../templates/CachedLampShadows.cs) and [CachedLampShadows.shader](../../templates/CachedLampShadows.shader) into the project.
2. Put everything that moves on its own layers. Skinned meshes always count as moving.
3. Add **one** `CachedLampShadows` to the scene and choose those layers. It takes over all spot and point lights with shadows, and gives them back when disabled.
4. Leave Additional Lights > Cast Shadows and Soft Shadows on in the URP Asset, or a build has no shader for them. Set **Soft Quality** to the value of the asset.

| When | Call |
| --- | --- |
| A static object moved, appeared or went away (door, broken crate) | `Redraw(bounds)` with old and new bounds |
| A moving object was created | `AddMover(renderer)` |
| New lamps, a scene was loaded | `Refresh()` |
| A lamp moves, switches on or off, changes range, cone or intensity | nothing |

## Measured

Hall with 40 torches, 2,100 objects and 12 walking people, 1920×1080, frame time in ms, CoreCLR / IL2CPP ([conditions](../../research/lighting-shadow-performance/measurements.md)):

| | Median | Slowest 5 % from |
| --- | --- | --- |
| URP | 7.2 / 7.0 | 25 / 25 |
| This script | 3.9 / 3.9 | 5.2 / 5.0 |
| with Soft Quality Low instead of High | 3.0 / 2.8 | 4.7 / 3.6 |

The picture matches URP; a forgotten `Redraw` leaves the old shadow standing. With few lamps in view URP makes its maps larger, this script does not: its shadows are then a little softer.

## Limits

- **Room**: 4096 with 256 texels holds 42 point lights in view (6 maps each) and costs 64 MB. Without room the farthest lamps lose their shadow, with one warning.
- **Spikes**: `Refresh()` or the first look at 40 lamps cost one frame of 55 to 80 ms. Do it behind a loading screen.
- **Flames**: animate the intensity. One lamp that moves in every frame cost 0.5 to 1.2 ms.
- Static casters are a picture: wind, an Animator or a changed material on them stands still until `Redraw`.
- **Not in Deferred or Deferred+** (it warns): lamp shadows vanish or get hard edges, because URP sets its own shadow data again.
- LOD Groups cast the shadow of their first level. Shadow layers of a light are ignored.
- Not tested: Mixed and baked lights, VR, phones, consoles, graphics APIs other than D3D12.

To change it: [how a shadow cache works](custom-shadows.md).
