# Color tools: which one for which change

Unity 6.7 / URP 17.7. Volume overrides. Grading Mode High Dynamic Range first: [set-up](pipeline-setup.md). In code the names are `Channel Mixer` = `ChannelMixer` and so on; [PostLook.cs](../../templates/PostLook.cs) has one method per tool.

| Wish | Tool | Range, start |
| --- | --- | --- |
| Everything warmer, colder, greener | White Balance: Temperature, Tint (+ = magenta, - = green) | ±100; 15 to 25 warm, -10 to -15 cold. No Kelvin values |
| Shadows one color, light another | **Split Toning** | `#808080` is neutral; stay close, such as `#5F7488` and `#A08A64`. A brighter color also brightens |
| Same with control of the brightness | Shadows Midtones Highlights | white is neutral; the slider counts four times upward, once downward: +0.05 is a lot |
| Fine color casts of dark, middle, bright | Lift Gamma Gain | tiny moves; colors here do not change the brightness |
| Remove a color from the world; gold instead of green | **Channel Mixer** | 100 on its own channel is neutral; keep each row's sum near 100 |
| One color stays, others go gray | Color Curves > Hue vs Sat | 0.5 unchanged, 0 gray, 1 double |
| Turn green leaves into autumn | Color Curves > Hue vs Hue | 0.5 unchanged; 0.45 and 0.55 are already clear |
| Only dark parts lose color | Color Curves > Lum vs Sat | |
| Faded film: blacks never black | Shadows slider +0.03, or master curve starting at 0.05 | |
| Everything like behind colored glass | Color Adjustments > Color Filter | multiplies: red filter makes blue things black |
| Black and white with a tint | Channel Mixer, all three rows the same mix, then slightly different sums | not Saturation -100: it removes the tint too |
| A finished grade from Photoshop or Resolve | [Color Lookup](lut-authoring.md) | |

**What makes a grade look designed**
- One tool for the big move, one for the fine one. Five tools that each do a little cancel out.
- Contrast between hues beats more saturation: lower all others before you raise one.
- Protect skin and the hero's color: hue about 0.05 to 0.1 stays at 0.5 in the curves.

**Contrast** turns around sRGB 130. +15 pushes 16 down to 1: details in the dark are gone. For more punch without that: Highlights slider up a little, Shadows unchanged.

**Curves in code**
```csharp
curves.master.Override(new TextureCurve(new[] { new Keyframe(0, .05f, 1, 1), new Keyframe(1, 1, 1, 1) }, 0f, false, new Vector2(0, 1)));
```
Hue vs Hue and Hue vs Sat loop (`true`), Sat vs Sat and Lum vs Sat do not. Trackballs are `Vector4`: color as sRGB values, w = slider; neutral `(1, 1, 1, 0)`.

**Between two Volumes** curves, LUTs and tone mappers jump, everything else blends: [Volumes](volumes.md).

**Reading a wrong result**: hero gray = saturation curve hits the hue of the skin; colors break into patches = curve too steep; gray walls tinted = White Balance where Split Toning was meant.

Sources: URP 17.7 `LutBuilderHdr.shader`, `ColorCurves.cs`; core `ColorUtils.cs`.
