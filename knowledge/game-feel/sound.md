# Sound effects: what sounds when, impact layers, variation, priority, ducking, music, pause

Open when something in play makes a sound, should make one, or when the mix gets loud, tiring or unclear. Import settings and cost: [audio](../audio/audio.md). Levels and what wins between picture, sound and vibration: [feedback plan](feedback-plan.md).

## What sounds and what stays silent

- **Sound**: every contact with a meaning in play, every accepted action of the player, every refusal, every danger. Test an action with a placeholder sound before you change its animation: two objects that cross on the screen look as if they pass through each other without a sound and as if they bounce with one.
- **Different results sound different**: light and heavy, hit and miss, blocked, refused. One beep for all of them says only that something happened.
- **Silent or nearly silent**: automatic events many times a second, decoration without a decision, hover over long lists, a second sound for something that already has one, the swing of a weapon beside its hit.
- **The sound belongs to the material on the screen.** In one test (16 people) a glass object with the sound of a struck vegetable was seen as another material [study]. Pick the clip from the surface of the hit, not from the weapon alone.
- **Restraint is a choice**: a quiet or dark game can leave music out and let steps and touch carry the scene [taste].

## Timing: the frame of contact

- Start the sound in the frame of the contact, not at the start of the animation. Early sound is noticed much sooner than late sound: [when each part starts](feedback-plan.md#when-each-part-starts).
- **Cut the silence at the start of the clip**, or every hit is late by that amount. Two more causes of late sound: a clip that loads at its first use ([load types](../audio/audio.md)) and a large [DSP buffer](../audio/audio-runtime-costs.md#mixer-thread).
- One owner starts it: code, collision or animation event, never two of them.
- `PlayScheduled` is for music and joined loops, 100 to 200 ms ahead [engine]. For an answer to input use `Play` or `PlayOneShot`.
- Wireless headphones add a delay that the game cannot remove, so a timed reaction (parry, rhythm) never hangs on sound alone.

## Build an impact: pop, body, tail

| Layer | Says | Length [start] |
| --- | --- | --- |
| pop: hard, bright onset | when | 0.01 to 0.03 s |
| body: material and mass | what, how heavy | 0.05 to 0.2 s |
| tail: room, debris, ring | where, how big | 0.2 to 1 s |

- Routine sounds: pop and a short body. Significant events: all three. If the layers always play together, mix them into one clip.
- **Two or three strengths** (light, heavy, kill) with their own clips beat one clip at three volumes. Volume still helps: on video, tennis strokes with the racket sound 12 dB up were judged as much harder than the same strokes 12 dB down, and nobody noticed the change (23 players, no game) [study].
- Low frequencies for weight are practice; no study of it in games was found.
- An event that must be heard in a fight (stun, broken shield) gets a pitch range that no other sound uses, instead of more volume. Rising steps (combo, charge) raise the pitch a little per step, with a ceiling.

## Variation: Audio Random Container

- Repeated sounds (step, hit, pickup, click) go into an **Audio Random Container**: 3 to 5 clips, mode Shuffle (no repeat until all played), volume ±1 dB, pitch ±50 to 100 cents, trigger Manual [start]. No study shows how many variants are enough.
- **Set the pitch in the container.** By the Scripting Reference `AudioSource.pitch` is ignored when the source plays a container [engine] (one Manual page says that both add up). If code must drive the pitch (motor, combo), use a plain clip.
- **`PlayOneShot` takes only an `AudioClip`**; a container needs `AudioSource.Play`, and `Play` restarts the source, so the running sound is cut. Quick repeats need several sources (code below) [engine].
- **Do not vary** sounds that carry an identity: danger, the tone of a hit marker, confirm and refuse in menus. They keep their pitch.

## Many sounds at once: cap, merge, priority

- **Cap per kind of sound**: 2 to 4 voices for hits, steps and pickups [start]; a new one takes the oldest voice. Equal sounds within about 30 ms [start] become one.
- **Do not solve it with one low cap for everything**: it cuts loops that matter. In Factorio a cap of 15 ambient sounds dropped them, 50 mostly did not.
- **`AudioSource.priority`**: 0 is the most important, 256 the least. Above Max Real Voices Unity mutes the least important first, at equal priority the quieter one [engine]. Order: danger to the player, own action and interface, results on others, ambience.
- **Rank by threat, not by loudness alone.** An enemy who aims at the player or can reach them quickly is raised, one who fights somebody else is lowered. Lower the rest before you raise the important sound.

```csharp
public sealed class SoundVoices : MonoBehaviour
{
    [SerializeField, Tooltip("Clip or Audio Random Container. Empty: silent.")]
    private AudioResource _sound;
    [SerializeField, Tooltip("One Audio Source per voice. Their number is the cap.")]
    private AudioSource[] _voices;
    [SerializeField, Min(0f), Tooltip("Seconds in which equal sounds become one.")]
    private float _mergeSeconds = 0.03f;

    private double _lastStart = double.NegativeInfinity;
    private int _last;

    private void Awake()
    {
        foreach (AudioSource voice in _voices) voice.resource = _sound;
    }

    public void PlayAt(Vector3 position, float volume)
    {
        if (_sound == null || _voices.Length == 0) return; // no sound assigned yet: silent, no warning per hit
        double now = Time.unscaledTimeAsDouble;
        if (now - _lastStart < _mergeSeconds)
        {
            _voices[_last].volume = Mathf.Max(_voices[_last].volume, volume); // the stronger one counts
            return;
        }
        _lastStart = now;
        _last = (_last + 1) % _voices.Length; // the voice that started longest ago
        AudioSource next = _voices[_last];
        next.transform.position = position;
        next.volume = volume;
        next.Play(); // a container needs Play; PlayOneShot takes only clips
    }
}
```

Needs `using UnityEngine.Audio;`. Only for projects without an audio system of their own. Pool or `PlayOneShot`: [main-thread costs](../audio/audio-main-thread.md).

## Ducking and music

- **Duck with the mixer**: a Send on the important group, a Duck Volume effect on the group that steps back [engine]. Speech, danger and major events duck music and ambience by 3 to 6 dB, down in 0.05 s, back in 0.3 to 0.5 s [start].
- Routine hits do not duck anything: the music would pump.
- **Speech**: one line at a time, by priority; two at once are not understood.
- **Music follows the state** (explore, danger, boss, win), not the single hit. Change at the next bar or cross-fade over 1 to 2 s, and wait a few seconds before you go back, or it flickers at the edge of a fight [start].
- A short gap in the sound before a major event makes it bigger without more volume [taste].

## Off screen, and without hearing

- Sounds of the world are 3D (`spatialBlend` 1), sounds of the interface and of the own hands 2D (0) [engine]. Muffle what is behind a wall; it also reads as less urgent.
- A threat off screen needs sound **and** a mark on the screen that shows kind and direction. Speech and important sounds get captions; effects, speech and music get separate volumes: [options](comfort-options.md).
- In a versus game ask who learns what from a sound. A shield that hums while it recharges gives away the hidden player.

## Pause and end

- `Time.timeScale = 0` does not stop audio: set `AudioListener.pause = true`. Menu sounds and menu music need `ignoreListenerPause = true`, set in code, since it is not serialized [engine]. Mixer snapshots that fade in pause need `AudioMixer.updateMode` UnscaledTime [engine].
- Loops (motor, fire, charge) are stopped by their owner, in `OnDisable` at the latest.

## When the project has no clip

- Leave a serialized `AudioResource` field (takes clip and container), check it for null and stay silent. Name the missing sounds in your answer in a few words each: "heavy hit on wood, 0.3 s".
- No generated beeps, no random clip from another purpose, no `Resources.Load` with a guessed path.
- The project has its own audio layer (audio manager, FMOD, Wwise): call it the way the other events are called, with no Audio Sources beside it. Do not add middleware for a sound.

Sources: Unity 6.7 documentation: Audio Random Container, AudioSource, AudioListener.pause, AudioMixer; Cañal-Bruland, Müller, Lach, Spence, 2018, https://doi.org/10.1016/j.psychsport.2018.02.001; Fujisaki et al., 2014, https://doi.org/10.1167/14.4.12 (abstract); Kao et al., 2024, https://doi.org/10.1145/3613904.3642656; Lin, Duan, Wen, Cai, 2022, https://arxiv.org/abs/2208.06155; Jonasson, Purho, Juice It or Lose It, 2012, https://www.gdcvault.com/play/1016487/juice-it-or-lose; PC Gamer on the sound of Overwatch, https://pcgamer.com/how-overwatch-uses-sound-to-pinpoint-threats-you-cant-see; Wube, https://factorio.com/blog/post/fff-341 and https://factorio.com/blog/post/fff-396; 343 Industries, https://www.halowaypoint.com/news/season-1-outcomes-report; Inverse on the sounds of Destiny 2, https://www.inverse.com/gaming/destiny-2-sounds-lorentz-driver-stasis; Xbox Accessibility Guideline 103; https://gameaccessibilityguidelines.com/full-list/; Swink, Game Feel, chapters 9, 12 and 15; Norman, The Design of Everyday Things, chapters 1, 4 and 5.
