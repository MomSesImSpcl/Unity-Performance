using System.Collections.Generic;
using UnityEngine;

/// <summary>Plays cues on a fixed set of AudioSources: cooldown, range, voices per cue, stealing. O(voices) per start and per frame, at most 64.</summary>
public sealed class SoundPlayer : MonoBehaviour
{
    /// <summary>One started sound. The default value and a handle whose sound has ended do nothing.</summary>
    public readonly struct Handle
    {
        internal readonly int Voice, Generation;
        internal Handle(int voice, int generation) { Voice = voice; Generation = generation; }
    }

    private struct Voice
    {
        public SoundCue Cue;                      // null while it fades out: counts for no cue any more
        public Transform Follow;
        public Vector3 Position;
        public double End;
        public long Order;                        // of the starts: several can fall into one buffer and have the same time
        public float Volume;
        public int Priority, Generation;          // a new generation for every sound, so that old handles miss
        public bool PlaysInPause, Fading;
    }

    private sealed class CueState { public double NextStart; public int LastClip = -1; }

    private const double StartDelay = 0.05;       // the mixer begins one or two buffers after Play
    private const double FadeTime = 0.05;

    [SerializeField, Tooltip("The AudioListener. In another scene: leave empty, it sets Listener.")] private Transform _listener;
    [SerializeField, Range(4, 64), Tooltip("Real Voices of the project (32) minus what music and other sources need.")] private int _size = 28;

    private readonly Dictionary<SoundCue, CueState> _states = new();
    private AudioSource[] _sources;
    private Transform[] _places;
    private Voice[] _voices;
    private double _dspNow, _realNow;
    private long _started;
    private Vector3 _ear;

    /// <summary>For a listener that lives in another scene: it hands itself over in OnEnable.</summary>
    public Transform Listener { set => _listener = value; }

    private void Awake()
    {
        _sources = new AudioSource[_size];
        _places = new Transform[_size];
        _voices = new Voice[_size];
        for (int i = 0; i < _size; i++)
        {
            var source = new GameObject("Voice").AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.dopplerLevel = 0;              // a voice jumps to its next place: that is no speed
            source.rolloffMode = AudioRolloffMode.Linear;
            _sources[i] = source;
            _places[i] = source.transform;
            _places[i].SetParent(transform, false);
        }
    }

    private void OnEnable() => AudioSettings.OnAudioConfigurationChanged += Clear;

    private void OnDisable()
    {
        AudioSettings.OnAudioConfigurationChanged -= Clear;
        Clear(false);                             // sources that were switched off do not go on by themselves
    }

    // Another output device: Unity starts the audio system anew, and end times of the old clock would block voices and cues.
    private void Clear(bool deviceWasChanged)
    {
        _states.Clear();
        for (int i = 0; i < _size; i++)
        {
            _sources[i].Stop();
            _voices[i] = new Voice { Generation = _voices[i].Generation + 1 };
        }
    }

    /// <summary>Starts the cue. If it has to stay silent or is missing, the handle does nothing.</summary>
    public Handle Play(SoundCue cue, Vector3 position, Transform follow = null)
    {
        if (cue == null) return default;          // a sound that nobody has assigned must not stop the game
        ReadClocks();
        if (_listener != null) _ear = _listener.position;
        if (!_states.TryGetValue(cue, out CueState state)) _states.Add(cue, state = new CueState());
        if (Now(cue.PlaysInPause) < state.NextStart) return default;
        float loudness = Loudness(cue, cue.Volume, position);
        if (loudness <= 0 && !cue.Loop) return default;
        int next = NextClip(cue.Clips.Length, state.LastClip);
        AudioClip clip = cue.Clips.Length > 0 ? cue.Clips[next] : null;
        if (clip == null)                         // before FindVoice, which silences another sound to make room
        {
            state.NextStart = Now(cue.PlaysInPause) + cue.Cooldown;
            state.LastClip = next;
            Debug.LogWarning("Sound cue without a clip", cue);
            return default;
        }
        int voice = FindVoice(cue, loudness);
        if (voice < 0) return default;
        state.NextStart = Now(cue.PlaysInPause) + cue.Cooldown;
        state.LastClip = next;
        return Begin(voice, cue, clip, position, follow);
    }

    public bool IsPlaying(Handle handle) => TryGetSource(handle, out _);

    /// <summary>For the volume while the sound runs, for the pitch only of loops: the end of a one-shot is computed at its start. Do not keep the source: it plays something else later.</summary>
    public bool TryGetSource(Handle handle, out AudioSource source)
    {
        ReadClocks();
        ref Voice v = ref _voices[handle.Voice];
        bool plays = v.Generation == handle.Generation && !Ended(v);
        source = plays ? _sources[handle.Voice] : null;
        return plays;
    }

    public void Stop(Handle handle)
    {
        if (IsPlaying(handle)) FadeOut(handle.Voice);
    }

    /// <summary>A random clip that is not the last one again.</summary>
    public static int NextClip(int count, int last)
    {
        if (count < 2) return 0;
        if (last < 0) return Random.Range(0, count);
        int i = Random.Range(0, count - 1);
        return i < last ? i : i + 1;
    }

    private Handle Begin(int voice, SoundCue cue, AudioClip clip, Vector3 position, Transform follow)
    {
        double now = Now(cue.PlaysInPause);
        float pitch = Mathf.Pow(2, Random.Range(-cue.PitchSpread, cue.PitchSpread) / 12);

        AudioSource source = _sources[voice];
        source.Stop();
        source.clip = clip;
        source.volume = cue.Volume * Mathf.Pow(10, Random.Range(-cue.VolumeSpread, 0) / 20);
        source.pitch = pitch;
        source.loop = cue.Loop;
        source.priority = cue.Priority;
        source.spatialBlend = cue.Spatial ? 1 : 0;
        source.minDistance = cue.MinDistance;
        source.maxDistance = cue.MaxDistance;
        source.outputAudioMixerGroup = cue.Group;
        source.ignoreListenerPause = cue.PlaysInPause;
        _places[voice].position = position;
        source.Play();

        ref Voice v = ref _voices[voice];
        int generation = v.Generation + 1;
        v = new Voice
        {
            Cue = cue, Follow = follow, Position = position, Volume = cue.Volume, Priority = cue.Priority, PlaysInPause = cue.PlaysInPause,
            Generation = generation, Order = _started++,
            End = cue.Loop ? double.PositiveInfinity : now + StartDelay + (double)clip.samples / clip.frequency / pitch
        };
        return new Handle(voice, generation);
    }

    // The voice for the new sound, or -1. Makes room in the cue first, then in the pool.
    private int FindVoice(SoundCue cue, float loudness)
    {
        int free = -1, same = 0, oldest = -1, quietest = -1, weakest = -1;
        for (int i = 0; i < _voices.Length; i++)
        {
            ref Voice v = ref _voices[i];
            if (Ended(v)) { free = i; continue; }
            if (weakest < 0 || Weaker(v, _voices[weakest])) weakest = i;
            if (!ReferenceEquals(v.Cue, cue)) continue;
            same++;
            if (oldest < 0 || v.Order < _voices[oldest].Order) oldest = i;
            if (quietest < 0 || Loudness(v) < Loudness(_voices[quietest])) quietest = i;
        }

        int victim = -1;
        if (same >= cue.MaxVoices)
        {
            if (cue.WhenFull == SoundCue.FullRule.DropNew) return -1;
            if (cue.WhenFull == SoundCue.FullRule.StealQuietest && Loudness(_voices[quietest]) >= loudness) return -1;
            victim = cue.WhenFull == SoundCue.FullRule.StealOldest ? oldest : quietest;
        }
        else if (free < 0)
        {
            ref Voice w = ref _voices[weakest];
            if (w.Priority < cue.Priority || w.Priority == cue.Priority && Loudness(w) >= loudness) return -1;
            victim = weakest;
        }
        if (free < 0) return victim;              // cut hard: only when no voice is spare
        if (victim >= 0) FadeOut(victim);
        return free;
    }

    // Volume 0 now, Stop a little later: the mixer ramps the volume, but a Stop in the middle of a wave clicks.
    private void FadeOut(int voice)
    {
        _sources[voice].volume = 0;
        ref Voice v = ref _voices[voice];
        v.Cue = null;
        v.Follow = null;
        v.Volume = 0;
        v.Priority = int.MaxValue;
        v.Generation++;
        v.Fading = true;
        v.End = Now(v.PlaysInPause) + FadeTime;
    }

    // After the objects have moved.
    private void LateUpdate()
    {
        ReadClocks();
        for (int i = 0; i < _voices.Length; i++)
        {
            ref Voice v = ref _voices[i];
            if (Ended(v))
            {
                if (v.Fading) { _sources[i].Stop(); v.Fading = false; }
                continue;
            }
            if (ReferenceEquals(v.Follow, null)) continue;
            if (v.Follow != null) _places[i].position = v.Position = v.Follow.position;
            else if (v.Cue.Loop) FadeOut(i);      // the emitter is gone: nobody else would stop the loop
            else v.Follow = null;                 // a one-shot ends where it was
        }
    }

    // dspTime stands still while AudioListener.pause is on, like the sounds. Menu sounds go on and need the other clock.
    private void ReadClocks()
    {
        _dspNow = AudioSettings.dspTime;
        _realNow = Time.unscaledTimeAsDouble;
    }

    private double Now(bool playsInPause) => playsInPause ? _realNow : _dspNow;

    private bool Ended(in Voice v) => Now(v.PlaysInPause) >= v.End;

    private bool Weaker(in Voice a, in Voice b) => a.Priority != b.Priority ? a.Priority > b.Priority : Loudness(a) < Loudness(b);

    private float Loudness(in Voice v) => v.Fading ? 0 : Loudness(v.Cue, v.Volume, v.Position);

    // The Linear rolloff of the sources: full up to the minimum distance, 0 from the maximum distance on.
    private float Loudness(SoundCue cue, float volume, Vector3 position) =>
        cue.Spatial ? volume * Mathf.InverseLerp(cue.MaxDistance, cue.MinDistance, Vector3.Distance(position, _ear)) : volume;
}
