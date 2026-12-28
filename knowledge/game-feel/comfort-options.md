# Comfort and accessibility options: shake, flashes, photosensitivity, motion blur, head bob, field of view, vibration, reduced motion, XR sickness

Open when a game gets shake, flashes, camera effects, vibration, holds or VR movement, or when you build its options menu.

## Which options this game needs

Only those for effects it has: a puzzle game without shake needs no shake slider. A project without an options menu does not get one for a small effect: put the strength into one field and name the missing option in your answer. The guidelines ask for these switches; no study was found that tests one on a normal screen, so do not call them proven.

| The game has | Option | Default | What still tells the player when it is off |
| --- | --- | --- | --- |
| shake, camera kick, zoom punch | 0 to 100 % | 100 % | hit pose, sound, mark for the direction |
| flashes of the whole screen, lightning, white hit flash | 0 to 100 % | 100 %, inside the limits below | steady color or outline, sound |
| head bob, weapon sway, camera tilt | 0 to 100 % | small | step sounds |
| motion blur, color fringes, blurred edges | off or on, each | off in play [start] | nothing is lost |
| camera the player steers | field of view; switch for changes by speed, dash, scope; invert each axis; [sensitivity](aim-selection.md#sensitivity-settings) | the designed view, 15 degrees each way [start] | speed lines at the border, sound |
| camera that turns or centers by itself | off | on | mark at the border |
| hit stop, slow motion | strength: [hit stop](hit-stop-time.md) | 100 % | hit pose, sound |
| vibration | off and strength: [haptics](haptics.md) | 100 % | it never carried anything alone |
| hold, repeated tapping, two buttons at once | toggle instead of hold, hold instead of tapping, or skip | hold | |
| texts and messages that disappear | stay until a press, or adjustable up to 10 times longer; not for race clocks | designed time | |
| sound | separate volumes for effects, speech, music; mono; captions | captions on if the phone asks for them | |

- 100 % is the moderate, designed value, not the strongest one possible.
- Options can be reached before play starts and in the pause menu, act at once, and are saved: [settings](../coding/save-data.md).
- Animations that come again and again (chest, level end, card shuffle) can be skipped with a press.
- Unity reads no wish for less motion, fewer flashes or no vibration from the system. `AccessibilitySettings` gives font size, bold text and captions, on Android and iOS only [engine]. Ask the player.

## Reduced motion: one button, and every value still on its own

People react to different things, so one switch for all is not enough. The settings the project already has hold single values, only those the game uses: shake (also kick and zoom punch), flashes, head bob (also sway and tilt) and vibration from 0 to 1; motion blur and screen motion (off: panels fade instead of sliding, no zoom by speed) on or off. "Reduce motion" is a button that sets shake and head bob to 0 and both switches to off, not a state of its own. Effects read only the single values.

- Multiply at the one place that applies the effect (shake component, weight of the flash Volume, call to the motors), not in every caller, and read the value when you use it, not in `Awake`.
- Flashes and vibration are not motion: the button leaves them alone.
- Less feedback, same information. Never remove a telegraph, a direction mark or a result together with the motion.
- Interface: replace slides, zooms and parallax with a fade or an instant change; color and opacity do not count as motion. Anything that moves by itself for more than 5 s beside text can be stopped.

## Flash limits (photosensitive epilepsy)

A flash is a pair of opposite changes: brighter and darker again, or the reverse. The guidelines measure differently:

| Source | Too much | Area | Change that counts |
| --- | --- | --- | --- |
| Xbox Accessibility Guideline 118 | more than about 3 flashes per second; weaker flashing can fail too when it lasts long | about 20 % of the screen or more | 10 % of white, if the darker state is below 80 % |
| Game Accessibility Guidelines | more than 3 within a second, or any series longer than 5 s | 25 % of the screen or more | sudden change of brightness or contrast, hard cuts, any change to or from red |
| WCAG 2.2, 2.3.1 (written for the web, not for VR) | more than 3 in any one second | more than 25 % of any 10 degree field of view: about 3 % of its reference screen of 1024 × 768, about 1 % of a 27 inch monitor at 60 cm (calculated) | 10 % of the largest relative luminance, if the darker state is below 0.80 |

- **Simplest build that meets all three: at most three flashes in any second, counted over everything on the screen, and no flashing that goes on for more than 5 s.** Then no area has to be judged. Ten targets that flash one after the other within a second are ten flashes.
- **More only with small ones** (hit flash on small targets in a crowd, muzzle flash of automatic fire): everything that flashes at the same time covers less than about 1 % of the screen together. Otherwise a steady weak tint while the hits last.
- **Saturated red counts by its change of color alone**, also without a change of brightness, if one of the two states has `R / (R + G + B)` of 0.8 or more in linear values (`Color.linear`). A usual damage red such as #C03030 is above it, #B34D4D is below (calculated). Lower the saturation first, then the area.
- **Stripes** with high contrast are a risk without any flash: more than 5 moving or 8 still ones, on 25 % (moving) or 40 % (still) of the screen; the Xbox guideline says about 20 % for both.
- These are limits against risk, not a medical guarantee. Call the option "Screen flashes", never "epilepsy safe". Removing the flash is better than a warning at the start.

One gate for all flashes of the screen or of large objects keeps the limit when many events come together:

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

One flash = up once, down once. The gate does not end a long series: rapid fire, beams and alarms get steady light instead. Flicker inside a flipbook, a light curve or a shader does not pass the gate: author it at three per second or less.

## A second sense for every important cue

Needed for what costs the player something when missed; not for decoration. Shape and position are both seen: together they are still one sense.

| Cue | Add |
| --- | --- |
| hit taken, red border | sound, short vibration, mark for the direction |
| shot or steps off screen | mark at the border with kind and direction |
| low health, low ammunition | number or icon with a changed shape, quiet repeated sound |
| moment to parry or dodge | pose and sound at the same moment |
| team, rarity, damage type by color | icon, pattern or text; let the player choose the colors. `VisionUtility.GetColorBlindSafePalette` proposes some [engine] |
| disabled button | lock icon or reason, not only gray |

Too many channels hide the signal again: let the player choose captions for speech or for all sounds, and also thin out (calmer background, single volumes, no flashes, sparks instead of blood).

## VR and XR comfort

- **Only the player moves the view.** No shake, kick, bob, tilt, zoom, forced turning or motion blur; no flicker at all, because the area limits above assume a normal screen.
- **Turning in steps** is the default, smooth turning a choice. Steps of 22.5 degrees gave about 40 % lower sickness scores than smooth turning (28 people) [study]; the Game Accessibility Guidelines name 30 degrees.
- **Moving by stick**: a soft vignette that closes slowly while moving lowered sickness without loss of presence (30 people) [study, abstract]. Fixed speeds with an instant change, about 1.4 m/s walking and 2.8 m/s running; long acceleration is worse. Offer teleport.
- Snap Turn, teleport and Tunneling Vignette in Unity: [XR interaction](../platforms/xr-interaction.md); constant frame rate comes before looks: [XR](../platforms/xr.md). On tile-based headsets a full-screen effect such as a vignette has its own way: [URP on headsets](../platforms/xr-urp-untethered.md).

## Check

1. Everything at 0, sound off, picture in gray, one at a time: can you still play and say what happened?
2. Ten strong events in two seconds: count the flashes in the [frames](check-feel.md). This finds gross faults only; before a release a person runs a flash analyser such as the Harding test.
3. Move each slider during the effect: it follows at once and 0 is really nothing.

Open only if: the options concern the look of the picture (glow, color, brightness, dark scenes): [visibility](../post-processing-authoring/accessibility.md).

Sources: Microsoft, Xbox Accessibility Guidelines 103, 107, 110, 116, 117 and 118, https://docs.xbox.com/build/game-principles/accessibility/xag-deep-dives/xag-118-photosensitivity; Game Accessibility Guidelines, https://gameaccessibilityguidelines.com/full-list/; W3C, WCAG 2.2, criteria 2.2.2, 2.3.1 and 2.3.3, https://www.w3.org/WAI/WCAG22/Understanding/three-flashes-or-below-threshold.html; Meta, locomotion comfort, https://developers.meta.com/horizon/design/locomotion-comfort-usability/; Farmani, Teather, Viewpoint Snapping to Reduce Cybersickness, 2018, https://www.csit.carleton.ca/~rteather/pdfs/GI_2018_viewpoint_snapping.pdf; Fernandes, Feiner, field of view restriction in VR, 2016, https://doi.org/10.1109/3dui.2016.7460053 (abstract); Unity, [AccessibilitySettings](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Accessibility.AccessibilitySettings.html).
