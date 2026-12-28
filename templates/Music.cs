using System;
using UnityEngine;
using UnityEngine.Audio;

/// <summary>Plays layered loops in step and changes the part exactly on a bar.</summary>
public sealed class Music : MonoBehaviour
{
    private const double Lead = 0.2;              // seconds between the call and the sound, so that both sets are ready in time
    private const float LayerFade = 1;            // volume per second

    [SerializeField] private AudioMixerGroup _group;
    [SerializeField, Range(1, 8)] private int _layerCount = 4;

    private AudioSource[] _sources;               // two sets: one plays, the next one waits for its bar
    private AudioSource _stinger;
    private float[] _volumes, _targets;
    private MusicPart _part, _wanted;
    private int _set;
    private double _start, _clock;

    /// <summary>When the newest part begins, on the clock of AudioSettings.dspTime.</summary>
    public double StartTime => _start;

    /// <summary>Beats since the part began, smooth enough to move things with. Negative while it still waits for its bar.</summary>
    public double Beat => _part == null ? 0 : (_clock - _start) / _part.BeatLength;

    private void Awake()
    {
        _sources = new AudioSource[2 * _layerCount];
        for (int i = 0; i < _sources.Length; i++) _sources[i] = NewSource(loop: true);
        _stinger = NewSource(loop: false);
        _volumes = new float[_layerCount];
        _targets = new float[_layerCount];
        _volumes[0] = _targets[0] = 1;
    }

    private void OnEnable() => AudioSettings.OnAudioConfigurationChanged += Restart;

    private void OnDisable()
    {
        AudioSettings.OnAudioConfigurationChanged -= Restart;
        Restart(false);                           // sources that were switched off do not go on by themselves
    }

    // Another output device: Unity starts the audio system anew, and all scheduled times are void.
    private void Restart(bool deviceWasChanged)
    {
        MusicPart part = _wanted != null ? _wanted : _part;
        Stop();
        _wanted = part;
    }

    private AudioSource NewSource(bool loop)
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        source.priority = 0;                      // music is never the voice that is given up
        source.outputAudioMixerGroup = _group;
        return source;
    }

    /// <summary>On the next bar. While a change is already waiting, the last wish comes after it. The part that plays goes on.</summary>
    public void Play(MusicPart part) => _wanted = part == _part ? null : part;

    public void SetLayer(int layer, float volume) => _targets[layer] = volume;

    /// <summary>A short clip on the next beat.</summary>
    public void PlayStinger(AudioClip clip)
    {
        double now = AudioSettings.dspTime;
        _stinger.clip = clip;
        _stinger.PlayScheduled(_part == null ? now : NextLine(_start, _part.BeatLength, now + Lead / 2));
    }

    public void Stop()
    {
        foreach (AudioSource source in _sources) source.Stop();
        _part = _wanted = null;
        _start = 0;
    }

    /// <summary>The first bar or beat line that is not before a time.</summary>
    public static double NextLine(double start, double length, double earliest) => start + Math.Ceiling((earliest - start) / length) * length;

    private void Update()
    {
        double now = AudioSettings.dspTime;       // read once: it can move within a frame
        if (_wanted != null && now >= _start) Change(now);
        FadeLayers();

        // dspTime moves in steps of one buffer. Run with the frames and pull gently towards it.
        if (!AudioListener.pause) _clock += Time.unscaledDeltaTime;
        double error = now - _clock;
        _clock += Math.Abs(error) > 0.1 ? error : error * Math.Min(1, 5 * Time.unscaledDeltaTime);
    }

    private void Change(double now)
    {
        double at = _part == null ? now + Lead : NextLine(_start, _part.BarLength, now + Lead);
        for (int i = 0; i < _layerCount; i++)
        {
            AudioSource source = _sources[_set * _layerCount + i];
            if (_part != null && source.clip != null) source.SetScheduledEndTime(at);   // not isPlaying: it can be false in a pause
        }
        _set = 1 - _set;
        for (int i = 0; i < _layerCount; i++)
        {
            AudioSource source = _sources[_set * _layerCount + i];
            source.Stop();
            source.clip = i < _wanted.Layers.Length ? _wanted.Layers[i] : null;
            source.volume = _volumes[i];
            if (source.clip != null) source.PlayScheduled(at);   // one time for all layers: a layer that starts later never gets back in step
        }
        _part = _wanted;
        _wanted = null;
        _start = at;
    }

    private void FadeLayers()
    {
        for (int i = 0; i < _layerCount; i++)
        {
            if (_volumes[i] == _targets[i]) continue;
            _volumes[i] = Mathf.MoveTowards(_volumes[i], _targets[i], LayerFade * Time.unscaledDeltaTime);
            _sources[i].volume = _sources[_layerCount + i].volume = _volumes[i];
        }
    }
}
