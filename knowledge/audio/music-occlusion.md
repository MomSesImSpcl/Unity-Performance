# Music in step from code: layers, bar changes, stingers, beat clock; walls that muffle sounds

Part of [Play sounds from code](sounds-from-code.md). Open for adaptive music, a change of the music on the next bar, layers that fade in with the danger, a stinger on the beat, things that move to the beat (`AudioSettings.dspTime`, `PlayScheduled`, `SetScheduledEndTime`), or for sounds behind walls (occlusion, `AudioLowPassFilter`).

## Change the music on the next bar

Never start music that has to fit with `Play()`, a coroutine or `Time.time`: they are as exact as a frame. `PlayScheduled` is as exact as a sample. Copy [Music.cs](../../templates/Music.cs) and [MusicPart.cs](../../templates/MusicPart.cs). The core:

```csharp
// start: when the part began, on the clock of dspTime. Bars are counted from there, never added up frame by frame.
double at = start + Math.Ceiling((now + 0.2 - start) / barLength) * barLength;
for (int i = 0; i < layers; i++) playing[i].SetScheduledEndTime(at);
for (int i = 0; i < layers; i++) { next[i].clip = part.Layers[i]; next[i].PlayScheduled(at); }
```

- **`double` for every time.** A `float` loses single samples after a few minutes.
- **0.2 s of lead**, more for Streaming clips. A start time in the past is not made up for: the clip starts late and stays late.
- **Two sets of sources.** A source that still plays cannot wait for its next clip.
- **All layers start together, silent ones too**, and only their volume changes. A layer started later is off by up to a frame and never gets back in step. Same length, same sample rate, pitch 1.
- **Length of a clip**: `(double)clip.samples / clip.frequency`, not `clip.length`.
- **Clips for loops and joints**: PCM or Vorbis, cut to whole bars. No MP3 for loops, and ADPCM is heard in music. Codecs that work in blocks can leave a gap at the joint: then let the clips overlap and cut the first with `SetScheduledEndTime`.
- **A wish during a change** waits for the change. Otherwise the set that is about to start gets a new clip.
- **Stinger**: `PlayScheduled` on the next beat, with 0.1 s of lead.
- **Pause**: with `AudioListener.pause` the clock and the scheduled starts stand still together, nothing to do. With `source.Pause()` all times are wrong afterwards.
- **Another output device** (headset plugged in) can start the audio system anew ([when](audio-runtime-costs.md#mixer-thread)), and scheduled times are void. Start the current part again in `AudioSettings.OnAudioConfigurationChanged`.

## Move things to the beat: dspTime stands still between two buffers

`dspTime` moves in steps of one DSP buffer (21.3 ms with 1,024 samples at 48 kHz), so at 60 fps some frames see no step and others two. Let an own clock run with `Time.unscaledDeltaTime` and pull it gently to `dspTime`:

```csharp
if (!AudioListener.pause) _clock += Time.unscaledDeltaTime;   // in a pause dspTime stands still as well
double error = AudioSettings.dspTime - _clock;
_clock += Math.Abs(error) > 0.1 ? error : error * Math.Min(1, 5 * Time.unscaledDeltaTime);
double beat = (_clock - _start) / beatLength;
```

A rhythm game needs more: the sound comes later than `dspTime` says, by an amount that depends on the device and is largest with Bluetooth. Let the player set the offset.

## Walls that muffle a sound: occlusion

One ray from the listener to the sound, a low-pass filter, less volume:

```csharp
using UnityEngine;

/// <summary>Muffles a looping sound while something stands between it and the listener.</summary>
[RequireComponent(typeof(AudioSource), typeof(AudioLowPassFilter))]
public sealed class SoundOcclusion : MonoBehaviour
{
    private const float OpenHertz = 22000, BlockedHertz = 1500, BlockedVolume = 0.5f, CheckEvery = 0.15f, FadeTime = 0.15f;

    [SerializeField] private Transform _listener;
    [SerializeField] private LayerMask _walls;

    private AudioSource _source;
    private AudioLowPassFilter _filter;
    private float _volume, _amount, _target, _nextCheck;

    /// <summary>For spawned objects: set it after Instantiate.</summary>
    public Transform Listener { set => _listener = value; }

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
        _filter = GetComponent<AudioLowPassFilter>();
        _volume = _source.volume;
        _filter.enabled = false;
        _nextCheck = Time.time + Random.value * CheckEvery;       // not all in the same frame
    }

    private void Update()
    {
        if (Time.time >= _nextCheck)
        {
            _nextCheck = Time.time + CheckEvery;
            if (_listener != null && _source.isPlaying && (_listener.position - transform.position).sqrMagnitude < _source.maxDistance * _source.maxDistance)   // nobody hears the others
                _target = Physics.Linecast(_listener.position, transform.position, _walls, QueryTriggerInteraction.Ignore) ? 1 : 0;
        }
        if (_amount == _target) return;
        _amount = Mathf.MoveTowards(_amount, _target, Time.deltaTime / FadeTime);
        _filter.cutoffFrequency = OpenHertz * Mathf.Pow(BlockedHertz / OpenHertz, _amount);   // even steps for the ear
        _filter.enabled = _amount > 0;                            // the filter costs mixer time only while it does something
        _source.volume = _volume * Mathf.Lerp(1, BlockedVolume, _amount);
    }
}
```

- **Every 0.1 to 0.2 s, not every frame**, and spread: with random start times as above, or for more than about 30 sounds one manager that checks some of them per frame.
- **Only sounds that are heard**: stopped and out of range ones need no ray, as above.
- **One-shots**: one ray at the start and no filter of their own. Send the blocked ones into a mixer group "Blocked" with one low-pass for all.
- **Fade both, about 0.15 s.** The cutoff in even steps for the ear, that is multiplied, not added.
- **Do not block completely.** A doorway beside the ray would sound like a wall; three rays (middle, 1 m left and right) and their average help there.
- **Air dulls distant sounds**: `customCutoffCurve` on the filter does it without code. It cannot be combined with `cutoffFrequency` from code: setting one replaces the other.

Sources: https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AudioSource.PlayScheduled.html, https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AudioSource.SetScheduledEndTime.html, https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AudioLowPassFilter-customCutoffCurve.html
