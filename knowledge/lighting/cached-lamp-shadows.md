# Lamps and torches that never move: draw their shadows once (ready script)

Unity 6.7 / URP 17.7, Forward and Forward+. Open when many torches, lanterns or street lamps with shadows make the game slow although only a few characters move. URP draws every shadow map again in every frame and has no switch against it; this component draws the still objects once per lamp and then only the moving ones.

First the [settings](lighting-profiling.md): spot instead of point light, shorter range, Cast Shadows off on small props.

**When it helps**: main or render thread take longer than the GPU, many lamps with shadows are in view, and few of the objects around them move. **GPU takes longer** (high resolution): little gain, the soft filter costs the same as before. Lower Soft Quality first. Not for lamps or crowds that all move: those are drawn in every frame anyway.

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

Hall with 40 torches, 2,100 objects and 12 walking people, medians in ms, CoreCLR; frames in IL2CPP within 10 % ([conditions](../../research/lighting-shadow-performance/measurements.md)):

| | Frame | Slowest 5 % from | Main thread | GPU |
| --- | --- | --- | --- | --- |
| 1920×1080, URP | 7.5 | 25 | 4.4 | 4.5 |
| this script | 3.6 | 4.6 | 1.8 | 3.3 |
| with Soft Quality Low instead of High | 2.6 | 3.7 | 1.8 | 2.2 |
| 3840×2160, URP | 12.4 | 25 | 4.3 | 10.7 |
| this script | 10.5 | 13.6 | 1.5 | 9.8 |
| with Low | 7.4 | 9.3 | 1.5 | 6.6 |

The picture matches URP; a forgotten `Redraw` leaves the old shadow standing. With few lamps in view URP makes its maps larger, this script does not: its shadows are then a little softer.

## Limits

- **Room**: 4096 with 256 texels holds 42 point lights in view (6 maps each) and costs 64 MB. Without room the farthest lamps lose their shadow, with one warning.
- **Spikes**: `Refresh()` or the first look at 40 lamps cost one frame of 55 to 80 ms. Do it behind a loading screen.
- **Flames**: animate the intensity. One lamp that moves in every frame cost 0.5 to 1.2 ms.
- Static casters are a picture: wind, an Animator or a changed material on them stands still until `Redraw`.
- **Not in Deferred or Deferred+** (it warns): lamp shadows vanish or get hard edges, because URP sets its own shadow data again.
- **Not on OpenGL ES** (older Android phones; it warns and leaves the lamps to URP): URP's shaders read these values in another way there.
- LOD Groups cast the shadow of their first level. Shadow layers of a light are ignored.
- Not tested: Mixed and baked lights, VR, phones, consoles, graphics APIs other than D3D12.

To change it: [how a shadow cache works](custom-shadows.md).
