# Sound effects: what sounds when, impact layers, variation, priority, ducking, music, pause

Open when something in play makes a sound, should make one, or when the mix gets loud, tiring or unclear. Import settings and cost: [audio](../audio/audio.md). Levels and what wins between picture, sound and vibration: [feedback plan](feedback-plan.md).

## What sounds and what stays silent

- **Sound**: every contact with a meaning in play, every accepted action of the player, every refusal, every danger. An action feels weak: try it with a fitting sound before you change its animation. Without a sound, two objects that meet look as if they pass through each other.
- **Different results sound different**: light and heavy, hit and miss, blocked, refused.
- **Silent or nearly silent**: automatic events many times a second, decoration, hover over long lists, a second sound for something that already has one, the swing beside its hit.
- **The sound belongs to the material on the screen.** In one test (16 people) a glass object with the sound of a struck vegetable was seen as another material [study]. Pick the clip from the surface of the hit, not from the weapon alone.
- **Restraint is a choice**: a quiet or dark game can leave music out and let steps and touch carry the scene [taste].

## Timing: the frame of contact

- Start the sound in the frame of the contact, not at the start of the animation. Early is worse than late: [when each part starts](feedback-plan.md#when-each-part-starts).
- **Cut the silence at the start of the clip.** Two more causes of late sound: a clip that loads at its first use ([load types](../audio/audio.md)) and a large [DSP buffer](../audio/audio-runtime-costs.md#mixer-thread).
- `PlayScheduled` is for music and joined loops, 100 to 200 ms ahead [engine]; an answer to input uses `Play` or `PlayOneShot`.
- Wireless headphones add a delay that the game cannot remove, so a timed reaction (parry, rhythm) never hangs on sound alone.

## Build an impact: pop, body, tail

| Layer | Says | Length [start] |
| --- | --- | --- |
| pop: hard, bright onset | when | 0.01 to 0.03 s |
| body: material and mass | what, how heavy | 0.05 to 0.2 s |
| tail: room, debris, ring | where, how big | 0.2 to 1 s |

- Routine sounds: pop and a short body. Significant events: all three. Layers that always play together are mixed into one clip.
- **Two or three strengths** (light, heavy, kill) with their own clips beat one clip at three volumes. Volume still helps: on video, tennis strokes with the racket sound 12 dB up were judged harder than the same strokes 12 dB down, and nobody noticed the change (23 tennis players, not a game) [study]. Low frequencies for weight are practice; no study in games was found.
- An event that must be heard in a fight (stun, broken shield) gets a pitch range that no other sound uses, instead of more volume. Rising steps (combo, charge) raise the pitch a little per step, with a ceiling.

## Variation: Audio Random Container

- Repeated sounds (step, hit, pickup, click) go into an **Audio Random Container**: 3 to 5 clips, mode Shuffle, volume ±1 dB, pitch ±50 to 100 cents, trigger Manual [start]. Shuffle plays every clip once per round; the last clip of a round can be the first of the next. Each source that plays the container keeps its own order, so with several sources in turn the same clip can follow itself [engine]. The pitch range hides it.
- **Set the pitch in the container.** `AudioSource.pitch` works on a container too and multiplies its pitch, up to 3 times in total (tried in 6000.7.1; the Scripting Reference says it is ignored) [engine]. So set it back to 1 on a source that plays containers after code has changed it. If code must drive the pitch (motor, combo), a plain clip is the documented way.
- **`PlayOneShot` takes only an `AudioClip`**; a container needs `AudioSource.Play`, which cuts the sound still running on that source [engine]. Quick repeats need several sources (code below).
- **Do not vary** sounds that carry an identity: danger, the tone of a hit marker, confirm and refuse in menus. They keep their pitch.

## Many sounds at once: cap, merge, priority

- **Cap per kind of sound**: 2 to 4 voices for hits, steps and pickups [start]; a new one takes the oldest voice. Equal sounds at one place within about 30 ms [start] become one.
- **No single low cap for everything**: it cuts loops that matter. In Factorio a cap of 15 ambient sounds dropped them; 50 fixed many cases and left more to mix.
- **`AudioSource.priority`**: 0 is the most important, 256 the least. Above Max Real Voices Unity mutes the least important first, at equal priority the quieter one; the Web has no such limit [engine]. Order: danger to the player, own action and interface, results on others, ambience.
- **Many enemies at once: rank by threat, not by loudness alone.** Who aims at the player or can reach them quickly is raised, who fights somebody else is lowered. Lower the rest before you raise the important sound.

```csharp
public sealed class SoundVoices : MonoBehaviour
{
    [SerializeField, EditorTooltip("Clip or Audio Random Container. Empty: silent.")]
    private AudioResource _sound;
    [SerializeField, EditorTooltip("One per voice, each on its own child object, Play On Awake off. Their number is the cap.")]
    private AudioSource[] _voices;
    [SerializeField, Min(0f), EditorTooltip("Seconds in which equal sounds at one place become one.")]
    private float _mergeSeconds = 0.03f;
    [SerializeField, Min(0f), EditorTooltip("Metres that count as one place.")]
    private float _mergeDistance = 3f;

    private double _lastStart = double.NegativeInfinity;
    private int _last;

    private void Awake()
    {
        foreach (AudioSource voice in _voices) voice.resource = _sound;
    }

    public void PlayAt(Vector3 position, float volume)
    {
        if (!isActiveAndEnabled || _sound == null || _voices.Length == 0) return; // silent, no warning per hit
        double now = Time.realtimeSinceStartupAsDouble; // the same clock in Update and in collision callbacks
        AudioSource voice = _voices[_last];
        if (now - _lastStart < _mergeSeconds
            && (position - voice.transform.position).sqrMagnitude < _mergeDistance * _mergeDistance)
        {
            voice.volume = Mathf.Max(voice.volume, volume); // the stronger one counts
            return;
        }
        _lastStart = now;
        _last = (_last + 1) % _voices.Length; // the voice that started longest ago
        voice = _voices[_last];
        voice.transform.position = position;
        voice.volume = volume;
        voice.Play(); // a container needs Play; PlayOneShot takes only clips
    }
}
```

Needs `using UnityEngine.Audio;`. Only for projects without an audio system of their own. Sounds that follow an object, can be stopped or faded, or give way by priority: [play sounds from code](../audio/sounds-from-code.md). One such object per kind of sound stands in the scene, not on the enemy: an enemy that goes back to the pool would cut off its own death sound. Pool or `PlayOneShot`: [main-thread costs](../audio/audio-main-thread.md).

## Ducking and music

- **Duck with the mixer**: a Send on the important group, a Duck Volume effect on the group that steps back [engine]. Speech, danger and major events duck music and ambience by 3 to 6 dB, down in 0.05 s, back in 0.3 to 0.5 s [start]. Routine hits do not, or the music pumps.
- **Speech**: one line at a time, by priority.
- **Music follows the state** (explore, danger, boss, win), not the single hit. Change at the next bar or cross-fade over 1 to 2 s, and wait a few seconds before you go back, or it flickers at the edge of a fight [start].
- A short gap in the sound before a major event makes it bigger without more volume [taste].

## Off screen, and without hearing

- Sounds of the world are 3D (`spatialBlend` 1), sounds of the interface and of the own hands 2D (0). Muffled behind a wall also reads as less urgent.
- A threat off screen that can hurt the player needs sound **and** a mark on the screen with kind and direction; where not knowing is the point (horror), at least as an option. Captions and separate volumes: [options](comfort-options.md).
- In a versus game ask who learns what from a sound. A shield that hums while it recharges gives away the hidden player.

## Pause and end

- `Time.timeScale = 0` does not stop audio: set `AudioListener.pause = true`, but not online, where the game goes on. Menu sounds and menu music need `ignoreListenerPause = true`, set in code, since it is not serialized [engine]. Mixer snapshots that fade in pause need `AudioMixer.updateMode` UnscaledTime [engine].
- Loops (motor, fire, charge) are stopped by their owner, in `OnDisable` at the latest.

## When the project has no clip

- Leave a serialized `AudioResource` field (takes clip and container), check it for null and stay silent. Name the missing sounds in your answer: "heavy hit on wood, 0.3 s".
- No generated beeps, no clip made for something else, no `Resources.Load` with a guessed path.
- The project has its own audio layer (audio manager, audio middleware): call it the way the other events are called, with no Audio Sources beside it.

Sources: Unity 6.7 documentation: Audio Random Container, AudioSource, AudioListener.pause, AudioMixer; Cañal-Bruland, Müller, Lach, Spence, Auditory contributions to visual anticipation in tennis, 2018, https://doi.org/10.1016/j.psychsport.2018.02.001; Fujisaki et al., on sound and look of a struck object, 2014, https://doi.org/10.1167/14.4.12 (abstract); Wube, Friday Facts 341, https://factorio.com/blog/post/fff-341; PC Gamer on the sound of Overwatch, https://pcgamer.com/how-overwatch-uses-sound-to-pinpoint-threats-you-cant-see.
