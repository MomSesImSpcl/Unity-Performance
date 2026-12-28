# Play sounds from code: sound effects, footsteps, shots, sound manager, volume sliders, pause

Read this before you write an audio manager, a `PlaySound` method, footsteps, shots, hits, UI clicks, volume sliders in the options, or a pause that also stops the sounds. It covers how many copies of a sound may play, random clip, volume and pitch, sounds that follow an object, `AudioMixer.SetFloat`, `AudioListener.pause` and fades.

## Which way to play a sound

| The sound | Use |
| --- | --- |
| no own place, pitch, stop or fade: menu click, pickup | `PlayOneShot` on one shared AudioSource |
| the same, with a random clip, volume and pitch | an Audio Random Container (Assets > Create > Audio) on that source. It knows no limit of copies and no pause between two starts of the same sound |
| in the world, frequent, from many objects: steps, shots, hits, voices | a cue asset and a player with a fixed pool, below |
| one object, always there: engine, fire, waterfall | an AudioSource on that object. Stop it out of range and start it again inside ([distance culling](audio-main-thread.md)) |
| music, layers, a sound that falls on the beat | [music in step](music-occlusion.md) |

Not `AudioSource.PlayClipAtPoint`: it creates and destroys an object with every call, and the sound cannot be stopped or follow anything.

## A sound cue asset and a player with a voice pool

Copy [SoundCue.cs](../../templates/SoundCue.cs) and [SoundPlayer.cs](../../templates/SoundPlayer.cs). The cue is an asset with clips, volume, spread, cooldown, number of voices, range and mixer group. The player is one component in the first scene, handed to its users like every [shared system](../coding/shared-access.md). The object with the AudioListener comes with the level, so it hands itself over in `OnEnable`: `sounds.Listener = transform`.

```csharp
[SerializeField] private SoundCue _step, _beam;

_sounds.Play(_step, foot.position);                                     // and forget it
SoundPlayer.Handle beam = _sounds.Play(_beam, muzzle.position, muzzle); // follows the muzzle
_sounds.Stop(beam);
```

The order of the checks. The cheap ones come first, and most requests in a fight end there:

1. **Cooldown per cue**, 0.05 s. Two copies of one clip in the same moment are only louder, not richer.
2. **Range**: a one-shot that is silent at the listener is not started.
3. **Voices per cue**, 4. Full: steal the oldest (shots, steps), steal the quietest if the new one is louder (hits all around), or drop the new one (voices, screams).
4. **Pool**: 28 of the 32 real voices of the project, the rest for music and sources of their own. Full: the voice with the lowest priority goes, among equals the quietest. If the new sound is less important or quieter than that, it stays silent.

What goes wrong in own versions:

- **Handle with a generation number**, not the AudioSource. The source plays something else a second later, and a late `Stop` cuts that sound off.
- **End time instead of `isPlaying`**: `isPlaying` is false for a paused source, also during `AudioListener.pause`, so a pool that asks it gives a paused voice away. Compute the end at the start: `now + 0.05 s + samples / frequency / pitch`. A lower pitch makes the sound longer.
- **Never parent a pooled source to the emitter**: it dies with it. Copy the position in `LateUpdate`. The emitter is gone: a one-shot ends where it was, a loop is stopped, or it hums on for ever. An emitter that is only switched off (pool) has to call `Stop` itself.
- **Doppler Level 0** on pooled sources. A voice that jumps to its next place counts as fast movement.
- **Rolloff that reaches 0** (Linear or Custom), or the range check does not match what is heard.
- **Random pitch in semitones**: `Mathf.Pow(2, semitones / 12)`, 1 up and down for steps and shots. Random volume in dB and only downwards, because `AudioSource.volume` ends at 1.
- **No clip twice in a row**: draw from `count - 1` and skip the last one.
- **What plays now does not belong in the cue asset.** It is shared, and in the Editor it keeps changes after Play mode.
- **Another output device** (headset plugged in) can start the audio system anew ([when](audio-runtime-costs.md#mixer-thread)). End times and cooldowns on the old clock then block voices: clear them in `AudioSettings.OnAudioConfigurationChanged`. Loops have to be started again.
- **A loop in the pool can be stolen and does not come back.** Short loops (beam, charging) only; the rest gets its own AudioSource.

[Costs against PlayClipAtPoint and one source per object](../../numbers/sounds-from-code.md).

## Stop, steal and fade a sound without a click

`Stop()` cuts the wave where it is, and that is heard as a click, most of all in low and steady sounds. Set `volume` to 0 and call `Stop()` 0.05 s later: the mixer turns the volume down over 97 samples instead of at once. The player above does this when it steals or stops, as long as another voice is free.

Fades that are meant to be heard:

- **Two different recordings** (rain to wind, one song to another): `sqrt(1 - t)` and `sqrt(t)`. With straight lines the middle is 3 dB too quiet.
- **Two versions of the same recording** (muffled and clear, layers of one song): straight lines. The square root would be 3 dB too loud in the middle.
- One sound in or out: straight in dB, `Mathf.Pow(10, dB / 20)` from -40 to 0. A straight line in volume seems to do nothing for a long time and then drops.

## Pause menu: AudioListener.pause, timeScale and menu sounds

`Time.timeScale = 0` stops no sound. `AudioListener.pause = true` pauses all sources, and `AudioSettings.dspTime` stands still, so scheduled sounds wait as well.

- Menu clicks and menu music: `source.ignoreListenerPause = true`. Only code can set it, it is not saved with the scene.
- End times and cooldowns: `dspTime` for the sounds of the game, `Time.unscaledTimeAsDouble` for those that go on. With `Time.time` or `dspTime` alone, the second menu click never comes.
- A snapshot transition (muffled music in the pause) runs on game time and never ends at `timeScale` 0: set `mixer.updateMode = AudioMixerUpdateMode.UnscaledTime`.
- Slow motion does not change the pitch. If it should, set it on the mixer group of the game sounds, not on every source, and divide the length in the computed end by the pitch of the group too: at 0.5 a sound lasts twice as long, and its voice would be given away in the middle.

## Volume sliders and AudioMixer.SetFloat

A slider from 0 to 1 becomes dB. 0 has no logarithm, so it needs a lower end:

```csharp
_mixer.SetFloat("MusicVolume", 20 * Mathf.Log10(Mathf.Max(slider, 0.0001f)));   // -80 to 0 dB
```

- Expose the parameter first: right-click the volume of the group in the Inspector > Expose to script. A wrong name throws nothing; `SetFloat` returns false.
- **Not in `Awake`, `OnEnable` or `AfterSceneLoad`**: the docs warn of unexpected results there. Load the settings in `Start`.
- **Snapshots lose the parameter** as soon as `SetFloat` has set it. Give the slider a group of its own above the group whose volume the snapshots move.
- Save the slider value, not the dB.

## Engine, wind and rolling sounds: volume and pitch from a game value

Do not write the value of the game into the source directly, it jumps. Smooth first, then a curve per property:

```csharp
_speed = Mathf.MoveTowards(_speed, _body.linearVelocity.magnitude, 20 * Time.deltaTime);
_source.volume = _volumeBySpeed.Evaluate(_speed);
_source.pitch = _pitchBySpeed.Evaluate(_speed);
```

`Evaluate` calls into the engine: for hundreds of sources bake the curve into an array. A pooled sound: `if (_sounds.TryGetSource(handle, out AudioSource source))`, every frame anew.

## AudioListener in a third-person game

On the camera, a fight behind the character sounds near and one in front of it far. Put the listener on an own object at the head of the character with the rotation of the camera: distances from the character, left and right as on the screen. First person and top-down with a fixed camera height: on the camera, or for top-down on the point the camera looks at.

## Open only if

- music in bars, layers, stingers, or walls that muffle sounds: [music and occlusion](music-occlusion.md)
- many sounds start in one frame, sources out of range, long streamed clips: [main-thread costs](audio-main-thread.md)
- import settings, mixer groups, load types: [audio](audio.md)

Sources: https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Audio.AudioMixer.SetFloat.html, https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AudioListener-pause.html, https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AudioSource-isPlaying.html
