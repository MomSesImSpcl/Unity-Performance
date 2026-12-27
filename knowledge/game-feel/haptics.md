# Haptics: gamepad rumble, phone vibration, XR controllers

Open when a controller or phone vibrates in play, or should. Levels and what wins between picture, sound and vibration: [feedback plan](feedback-plan.md). This page holds the rules and start values, not the motor code.

## When vibration helps

- **Contact and force that the player causes or receives**: hit, landing, catch, shot, door that locks, limit reached. Most of the time it underlines what is seen and heard.
- **A little is enough.** In a phone game (38 players) short vibration at events raised enjoyment from 4.92 to 5.64, with stronger vibration it was 5.47 (few visual effects; with many the picture was similar) [study]. For gamepads no controlled study was found, so strength and length there are values to tune.
- **Leave it out** for steps, automatic events, text, long menus, and wherever the same event comes several times a second. Few triggers keep each one readable: rumble for automatic fire works while shooting is almost the only thing that rumbles.
- **Not while the player aims by gyroscope, films or speaks**: strong vibration disturbs these sensors.
- A long buzz as the answer to a touch is worse than none.
- **Calm game**: only ticks and one soft pulse for the few important moments, or nothing.

## Strength, length and meaning

- **Strength follows importance and falls with frequency.** A tick in a list is hardly felt, a heavy hit is clear.
- **One pattern, one meaning**, in the whole game. Success and failure never share a pattern.
- **Match the picture and the sound**: a hard short sound gets a hard short pulse, a dull heavy one a longer pulse on the low motor.
- **Short for events, long only for states** (motor, beam, surface under the wheels), and then weak and tied to the value that causes it. Leave pauses.
- An action with phases (throw, flight, catch) gets a different pulse per phase, not one long rumble.

Start values for a gamepad, motor strength from 0 to 1 [start]:

| Event | Low motor | High motor | Length |
| --- | --- | --- | --- |
| menu tick | 0 | 0.4 | 0.04 s |
| light hit | 0.2 | 0.5 | 0.08 s |
| heavy hit | 0.8 | 0.6 | 0.16 s |
| explosion | 1 | 0.7 | 0.35 s |

Scale both motors by the strength of the event, by its distance and by the player's setting.

## Time: together with picture and sound, never early

- Start it in the frame of the contact, from the same event as sound and particles. After touching an object in VR, vibration up to 50 ms late was not reliably noticed, vibration before the contact was tolerated for only about 15 ms (19 people) [study].
- Vibration out of step with the picture was no better than none (26 people, phone) [study]. So no timer of its own, and no vibration for a predicted hit: [multiplayer](multiplayer.md).
- Hit stop: the pulse starts with the freeze and runs on real time.

## Several at once

- **The strongest wins per motor**, never the sum. A weaker request does not cut a stronger one that still runs; when the strong one ends, a running state (motor, beam) comes back.
- Danger and hits before surfaces, surfaces before menus.
- Ten equal events in a second: the first one full, the rest smaller or silent.

## Low and high motor, gamepads in Unity

- **The motors are not alike**: left is strong and low (mass, explosion, landing), right is weak and high (tick, blade, small calibre). The same number feels different on each side, and neither can imitate the other. Left and right are not directions: do not use them for "hit from the left".
- `Gamepad.SetMotorSpeeds(low, high)` has no length: **the motors run until something sets them to 0** [engine].
- Support depends on pad and system: not every pad rumbles on every system, on the Web PlayStation pads do not, old Android versions may offer only on and off. The Input System 6.7 has no API for adaptive triggers or the fine actuators of DualSense [engine]. Check for a gamepad before each call and expect it to be gone in the next frame.
- Send it only to the player who is meant (split screen), and only while the pad is the device in use: a pad on the table that buzzes during mouse play is a fault.

## Every way out stops the motors

Set both motors to 0, or call `InputSystem.ResetHaptics()`, at each of these:

- end of the pulse, on an unscaled clock, so that pause and slow motion do not stretch it
- pause and cutscene (`InputSystem.PauseHaptics()`, later `ResumeHaptics()`); `Time.timeScale = 0` is not documented to stop rumble [engine]
- the object that plays it is disabled, destroyed or goes back to the pool; death; scene change
- the window loses the focus or the app goes to the background: do it yourself, the package does not [engine]
- the pad is removed, the player changes to another device, the option is switched off in the middle of a pulse
- end of Play Mode and `OnApplicationQuit`

## Phones

- `Handheld.Vibrate()` has no strength and no length [engine]: too coarse for taps and hits. Finer feedback needs a native plug-in; ask before you add one, and leave vibration out until then.
- With a plug-in: use the system's own patterns (selection, light and heavy impact, success, warning, error) in their documented meaning. A key click is 10 to 20 ms [start]. On Android check `hasAmplitudeControl`: without it every strength plays at full power. Custom vibration may not follow the system's touch feedback setting, so read that setting.

## XR controllers

- Short, sparse, on the hand that touches. Frequent touches subtle, rare critical ones stronger.
- Set amplitude and length, leave the frequency at 0 (device default): some controllers have only one frequency.
- XR Interaction Toolkit: `HapticImpulsePlayer` with its amplitude multiplier as the player's setting [engine].

## Never the only carrier, always an option

- Everything vibration says is also seen or heard. Mouse, many adaptive controllers and everyone who switches it off get nothing.
- Options: off, and a strength from 0 to 100 %; if the game has ambient rumble and informative rumble, one for each. The console's own setting does not replace it. For some players vibration hurts: [options](comfort-options.md).

Check: play with the option off, then with a pad that has no motors. Is anything unclear? Then pause, die and change the scene in the middle of an explosion: is the pad still?

Sources: Singhal, Schneider, Juicy Haptic Design, 2021, http://hdl.handle.net/10012/16894; Di Luca, Mahnan, 2019, https://doi.org/10.1109/whc.2019.8816173 (abstract); Unity Input System 6.7 documentation and source, Gamepad haptics; Unity 6.7 Handheld.Vibrate; XR Interaction Toolkit 3.7 documentation; Microsoft, https://learn.microsoft.com/en-us/windows/uwp/gaming/gamepad-and-vibration; Android, https://developer.android.com/develop/ui/views/haptics/haptics-principles and https://developer.android.com/develop/ui/views/haptics/haptics-apis; Apple, https://developer.apple.com/design/human-interface-guidelines/playing-haptics; Meta, https://developers.meta.com/horizon/design/haptics-best-practices/ and https://developers.meta.com/horizon/documentation/unity/unity-haptics-design-guidelines/; Xbox Accessibility Guidelines 103 and 110; https://gameaccessibilityguidelines.com/full-list/; Napoli, Recalling the Leviathan Axe, 2018, https://gamedeveloper.com/design/recalling-the-leviathan-axe; Swink, Game Feel, chapters 9 and 19.
