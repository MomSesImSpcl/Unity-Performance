# Haptics: gamepad rumble, phone vibration, XR controllers

Open when a controller or phone vibrates in play, or should. Levels and what wins between picture, sound and vibration: [feedback plan](feedback-plan.md). This page holds the rules and start values, not the motor code. Code that mixes several pulses, stops the motors and plays taps on phones: [rumble and phone taps](../coding/haptics.md).

## When vibration helps

- **Contact and force that the player causes or receives**: hit, landing, catch, shot, door that locks, limit reached. It underlines what is seen and heard.
- **A little is enough.** In a phone game (38 players) short vibration at events raised enjoyment, stronger vibration did not raise it further [study]. For gamepads no controlled study was found: every value there is one to tune.
- **Leave it out** for steps, automatic events, text, long menus, and wherever the same event comes several times a second. Few triggers keep each one readable: rumble for automatic fire works while shooting is almost the only thing that rumbles.
- **Nothing strong while the player aims by gyroscope, films or speaks**: it can disturb these sensors.
- A long buzz as the answer to a touch is worse than none.
- **Calm game**: only ticks and one soft pulse for the few important moments, or nothing.

## Strength, length and meaning

- **Strength follows importance and falls with frequency.**
- **One pattern, one meaning**, in the whole game. Success and failure never share a pattern.
- **Match the picture and the sound**: a hard short sound gets a hard short pulse, a dull heavy one a longer pulse on the low motor.
- **Short for events, long only for states** (motor, beam, surface under the wheels), and then weak and tied to the value that causes it. Leave pauses.
- An action with phases (throw, flight, catch) gets a different pulse per phase, not one long rumble.

### Start values for a gamepad, and what the recipes mean

Motor strength from 0 to 1 [start]:

| Event | Low motor | High motor | Length |
| --- | --- | --- | --- |
| "tick" (menu, pickup) | 0 | 0.4 | 0.04 s |
| light hit | 0.1 | 0.3 | 0.06 s |
| "short pulse" | 0.2 | 0.5 | 0.1 s |
| heavy hit | 0.8 | 0.6 | 0.16 s |
| explosion, close by, strong form | 1 | 0.7 | 0.35 s |

- The [recipes](../game-feel-recipes/INDEX.md) give one number and a length ("0.3 for 0.06 s"): the strength of the leading motor. Light or sharp events (shot, blade, parry, click) lead with the high motor and give the low one less than half of it. Heavy or dull ones (landing, heavy hit, explosion) lead with the low motor and give the high one about three quarters.
- Scale both motors by the strength of the event, by its distance and by the player's setting.

## Time: together with picture and sound, never early

- Start it in the frame of the contact, from the same event as sound and particles. After touching an object in VR, vibration up to 50 ms late was not reliably noticed, vibration before the contact was tolerated for only about 15 ms (19 people) [study].
- Out of step with the picture it was no better than none (26 people, phone) [study]. So no timer of its own, and none for a hit that the server has not confirmed: [multiplayer](multiplayer.md).
- Hit stop: the pulse starts at the contact and runs on in real time through the freeze.

## Several at once

- **The strongest wins per motor**, never the sum. A weaker request does not cut a stronger one that still runs; when the strong one ends, a running state (motor, beam) comes back.
- Danger and hits before surfaces, surfaces before menus.
- Ten equal events in a second: the first one full, the rest smaller or silent.

## Low and high motor, gamepads in Unity

- **The motors are not alike**: left is strong and low (mass, explosion, landing), right is weak and high (tick, blade, small calibre). Neither can imitate the other. Left and right are not directions: do not use them for "hit from the left".
- `Gamepad.SetMotorSpeeds(low, high)` has no length: **the motors run until something sets them to 0** (Android alone stops them after about 10 s) [engine].
- Support depends on pad and system: not every pad rumbles on every system, on the Web PlayStation pads do not, old Android versions may offer only on and off. The Input System 6.7 has no API for adaptive triggers or the fine actuators of DualSense [engine]. Check for a gamepad before each call; it can be gone in the next frame.
- Send it only to the player who is meant (split screen), and only while the pad is the device in use: a pad on the table that buzzes during mouse play is a fault.

## Every way out stops the motors

Set both motors to 0, or call `InputSystem.ResetHaptics()`, at each of these:

- end of the pulse, on an unscaled clock, so that pause and slow motion do not stretch it
- pause and cutscene (`InputSystem.PauseHaptics()`, later `ResumeHaptics()`); `Time.timeScale = 0` is not documented to stop rumble, and a `SetMotorSpeeds` during the pause starts the motors again [engine]
- the object that plays it is disabled, destroyed or goes back to the pool; death; scene change
- the window loses the focus or the app goes to the background: do it yourself, the package does not [engine]
- the pad is removed, the player changes to another device, the option is switched off in the middle of a pulse
- end of Play Mode and `OnApplicationQuit`

## Phones

- `Handheld.Vibrate()` has no strength and no length [engine]: too coarse for taps and hits. Finer feedback needs a native plug-in; ask before you add one, and leave vibration out until then. Three short taps with a few lines of own native code: [phone taps](../coding/haptics.md#phone-haptics-taps-through-vibrationeffect-and-uiimpactfeedbackgenerator).
- With a plug-in: use the system's own patterns (selection, light and heavy impact, success, warning, error) in their documented meaning. A key click is 10 to 20 ms [start]. On Android check `hasAmplitudeControl`: without it every strength plays at full power. Custom vibration may not follow the system's touch feedback setting, so read that setting.

## XR controllers

- Short, sparse, on the hand that touches.
- Set amplitude and length, leave the frequency at 0 (device default): some controllers have only one frequency.
- XR Interaction Toolkit: `HapticImpulsePlayer` with its amplitude multiplier as the player's setting [engine].

## Never the only carrier, always an option

- Everything vibration says is also seen or heard. Mouse, many adaptive controllers and everyone who switches it off get nothing.
- Options: off, and a strength from 0 to 100 %; if the game has ambient rumble and informative rumble, one for each. The console's own setting does not replace it. For some players vibration hurts: [options](comfort-options.md).

Check: play with the option off: is anything unclear? Then pause, die and change the scene in the middle of an explosion: is the pad still? Try short weak pulses on two different pads.

Sources: Singhal, Schneider, Juicy Haptic Design, 2021, http://hdl.handle.net/10012/16894; Di Luca, Mahnan, on visual and haptic timing in VR, 2019, https://doi.org/10.1109/whc.2019.8816173 (abstract); Unity Input System 6.7, Gamepad haptics (manual and source), https://docs.unity3d.com/Packages/com.unity.inputsystem@6.7/manual/index.html; Microsoft, Gamepad and vibration, https://learn.microsoft.com/en-us/windows/uwp/gaming/gamepad-and-vibration; Android, Haptics design principles, https://developer.android.com/develop/ui/views/haptics/haptics-principles.
