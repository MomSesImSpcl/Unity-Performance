# Comfort and accessibility options: shake, flashes, photosensitivity, motion blur, head bob, field of view, vibration, reduced motion, XR sickness

Open when a game gets shake, flashes, camera effects, vibration, holds or VR movement, or when you build its options menu.

## Which options this game needs

Only those for effects it has: a puzzle game without shake needs no shake slider. An effect you leave out needs no option. The guidelines ask for these switches; no study was found that tests one on a normal screen, so do not call them proven.

| The game has | Option | Default | What still tells the player when it is off |
| --- | --- | --- | --- |
| shake, camera kick, zoom punch | 0 to 100 % | 100 % | hit pose, sound, mark for the direction |
| flashes of the whole screen, lightning, white hit flash | 0 to 100 % | 100 %, inside the limits below | steady color or outline, sound |
| head bob, weapon sway, camera tilt | 0 to 100 % | small | step sounds |
| motion blur, color fringes, blurred edges | off or on, each | off in play [start]; in one racing game blur changed neither perceived speed nor times nor enjoyment (68 players) [study] | nothing is lost |
| camera the player steers | field of view; switch for changes by speed, dash, scope; invert each axis; [sensitivity](aim-selection.md#sensitivity-settings) | the designed view, 15 degrees each way [start] | speed lines at the border, sound |
| camera that turns or centers by itself | off | on | mark at the border |
| hit stop, slow motion | strength: [hit stop](hit-stop-time.md) | 100 % | hit pose, sound |
| vibration | off and strength: [haptics](haptics.md) | 100 % | it never carried anything alone |
| hold, repeated tapping, two buttons at once | toggle instead of hold, hold instead of tapping, or skip | hold | |
| texts and messages that disappear | stay until a press, or adjustable up to 10 times longer; not for race clocks | designed time | |
| sound | separate volumes for effects, speech, music; mono; captions | captions on if the phone asks for them | |

- 100 % is the calm, designed value, not the strongest one. Random settings of hit feedback were judged excessive 45 % of the time, and wishes differed by a factor of six [study].
- Options are open before play starts and in the pause menu, act at once with a preview, and are saved: [settings](../coding/save-data.md).
- Animations that come again and again (chest, level end, card shuffle) can be skipped with a press.
- Unity reads no wish for less motion, fewer flashes or no vibration from the system. `AccessibilitySettings` gives font size, bold text and captions, on Android and iOS only [engine]. Ask the player.

## Reduced motion: one switch, and every value still on its own

People react to different things, so one switch for all is not enough. Let it write the single values; effects read only the single values and know nothing of the switch.

```csharp
/// <summary>Lives in the settings the project already has. The options menu writes, effects read.</summary>
public sealed class ComfortSettings
{
    public float Shake { get; set; } = 1f;          // also kick and zoom punch
    public float Flashes { get; set; } = 1f;
    public float HeadBob { get; set; } = 1f;        // also sway and tilt
    public float Vibration { get; set; } = 1f;
    public bool MotionBlur { get; set; }
    public bool ScreenMotion { get; set; } = true;  // false: panels fade instead of sliding, no zoom by speed

    public void ReduceMotion()
    {
        Shake = HeadBob = 0f;
        MotionBlur = ScreenMotion = false;
    }
}
```

- Multiply at the one place that applies the effect (shake component, weight of the flash Volume, call to the motors), not in every caller, and read the value when you use it, not in `Awake`.
- No manager and no events for this: effects get the object the way the project hands over its volume settings.
- Flashes and vibration are not motion: keep them out of the switch.
- Less feedback, same information. Never remove a telegraph, a direction mark or a result together with the motion.
- Interface: replace slides, zooms and parallax with a fade or an instant change; color and opacity do not count as motion. Anything that moves by itself for more than 5 s beside text can be stopped.

## Flash limits (photosensitive epilepsy)

A flash is a pair of opposite changes: brighter and darker again, or the reverse (WCAG). The guidelines measure differently:

| Source | Too much | Area | Change that counts |
| --- | --- | --- | --- |
| Xbox Accessibility Guideline 118 | more than about 3 flashes per second | about 20 % of the screen or more | 10 % of white, if the darker state is below 80 %; weaker flashes can fail too when they last long |
| Game Accessibility Guidelines | more than 3 within a second, or any series longer than 5 s | 25 % of the screen or more | sudden large change of brightness or contrast, hard cuts, any change to or from red |
| WCAG 2.2, 2.3.1 (written for the web) | more than 3 in any one second | more than 25 % of any 10 degree field of view: only about 3 % of its reference screen of 1024 × 768 | 10 % of the largest relative luminance, if the darker state is below 0.80 |

- **Build to the strictest reading and the area does not matter: at most three flashes in any second, counted over everything on screen.** Ten hits with one flash each are ten flashes.
- **Saturated red has a lower threshold.** It counts if one of the two states has `R / (R + G + B)` of 0.8 or more, in linear values (`Color.linear`). A usual damage red such as #C03030 is above it, #B34D4D is below (calculated). Darken and lower the saturation first, then the area.
- **Stripes** with high contrast are a risk without any flash: more than 5 moving or 8 still ones, on 25 % (moving) or 40 % (still) of the screen; the Xbox guideline says about 20 %.
- These are limits against risk, not a medical guarantee. Call the option "Screen flashes", never "epilepsy safe". Removing the flash is better than a warning at the start.

One gate for all large flashes keeps the limit when many events come together:

```csharp
float _nextFlash;

// Starts at least 0.4 s apart: never more than three in any second. The rest of the feedback still plays.
bool TryFlash()
{
    if (Time.unscaledTime < _nextFlash) return false;
    _nextFlash = Time.unscaledTime + 0.4f;
    return true;
}
```

One flash = up once, down once. Flicker inside a flipbook, a light curve or a shader does not pass the gate: author it below three per second.

## A second sense for every important cue

Needed for what costs the player something when missed; not for decoration. Shape and position are both seen: together they are still one sense.

| Cue | Add |
| --- | --- |
| hit taken, red border | sound, short vibration, mark for the direction |
| shot or steps off screen | mark at the border with kind and direction |
| low health, low ammunition | number or icon with a changed shape, quiet repeated sound |
| moment to parry or dodge | pose and sound at the same moment |
| team, rarity, damage type by color | icon, pattern or text; let the player choose the colors. `VisionUtility.GetColorBlindSafePalette` proposes some |
| disabled button | lock icon or reason, not only gray |
| vibration | always with picture or sound |

- Too many channels hide the signal again. Let the player choose (captions for speech or for all sounds) and also thin out (calmer background, single volumes, no flashes).
- Blood and shock: a switch to a mild version (sparks instead of blood) keeps the hit readable.

## VR and XR comfort

- **Only the player moves the view.** No shake, kick, bob, tilt, zoom, forced turning, motion blur; no flicker at all, because the area limits above assume a normal screen. People who steered got sick less often than people who watched the same drive [study, driving game]; on a normal screen too, keep automatic turns, replays and cutscene cameras slower and rarer.
- **Turning in steps** is the default, smooth turning a choice. Steps of 22.5 degrees gave about 40 % lower sickness scores than smooth turning (28 people) [study]; the Game Accessibility Guidelines name 30 degrees.
- **Moving by stick**: a soft vignette that closes slowly while moving lowered sickness without loss of presence (30 people) [study]. Fixed speeds with an instant change, about 1.4 m/s walking and 2.8 m/s running; long acceleration is worse. Offer teleport.
- Constant frame rate before looks. In one study sickness fell clearly from 120 frames per second on [study]; use it where the headset can.
- Snap Turn, teleport and Tunneling Vignette in Unity: [XR interaction](../platforms/xr-interaction.md); frame budget: [XR](../platforms/xr.md). On tile-based headsets a full-screen effect such as a vignette has its own way: [URP on headsets](../platforms/xr-urp-untethered.md).

## Check

1. Everything at 0, sound off, picture in gray, one at a time: can you still play and say what happened?
2. Ten strong events in two seconds: count the flashes in the [frames](check-feel.md). Your eye finds gross faults only; before a release use a flash analyser such as the Harding test.
3. Move each slider during the effect: it follows at once and 0 is really nothing.
4. Dizziness only people can report: ask every tester directly, so that it is easy to admit.

Open only if: the options concern the look of the picture (glow, color, brightness, dark scenes): [visibility](../post-processing-authoring/accessibility.md).

Sources: Microsoft, Xbox Accessibility Guidelines 103, 107, 110, 116, 117, 118, https://docs.xbox.com/build/game-principles/accessibility/xag-deep-dives/xag-118-photosensitivity; Game Accessibility Guidelines, https://gameaccessibilityguidelines.com/full-list/; W3C, WCAG 2.2, 2.2.2, 2.3.1, 2.3.3, https://www.w3.org/WAI/WCAG22/Understanding/three-flashes-or-below-threshold.html; AbleGamers, Accessible Player Experiences, https://accessible.games/accessible-player-experiences/; Meta, locomotion comfort, https://developers.meta.com/horizon/design/locomotion-comfort-usability/; Nesky, 50 Camera Mistakes, GDC 2014, https://gdcvault.com/play/1020460/50-Camera; Dong, Yoshida, Stoffregen, 2011, https://doi.org/10.1037/a0024097 (abstract); Farmani, Teather, 2018, https://www.csit.carleton.ca/~rteather/pdfs/GI_2018_viewpoint_snapping.pdf; Fernandes, Feiner, 2016, https://doi.org/10.1109/3dui.2016.7460053 (abstract); Wang et al., 2023, https://doi.org/10.1109/tvcg.2023.3247057 (abstract); Sharan et al., 2013, https://people.csail.mit.edu/lavanya/PDF/sharanetal13_MIG.pdf; Seki, Ishikawa, 2026, https://doi.org/10.1145/3772363.3798911 (abstract); [AccessibilitySettings](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Accessibility.AccessibilitySettings.html), [VisionUtility](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Accessibility.VisionUtility.html).
