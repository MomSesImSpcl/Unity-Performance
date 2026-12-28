using System;
using UnityEngine;

/// <summary>One looping part of a piece. All layers have the same length and sample rate, a whole number of bars.</summary>
[CreateAssetMenu(menuName = "Audio/Music Part")]
public sealed class MusicPart : ScriptableObject
{
    [SerializeField] private AudioClip[] _layers;
    [SerializeField, Min(1)] private double _beatsPerMinute = 120;
    [SerializeField, Min(1)] private int _beatsPerBar = 4;

    public ReadOnlySpan<AudioClip> Layers => _layers;
    public double BeatLength => 60 / _beatsPerMinute;
    public double BarLength => BeatLength * _beatsPerBar;
}
