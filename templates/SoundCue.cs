using System;
using UnityEngine;
using UnityEngine.Audio;

/// <summary>Settings of one sound. What plays now is known only to the player: an asset is shared and keeps changes after Play mode.</summary>
[CreateAssetMenu(menuName = "Audio/Sound Cue")]
public sealed class SoundCue : ScriptableObject
{
    public enum FullRule { StealOldest, StealQuietest, DropNew }

    [SerializeField] private AudioClip[] _clips;
    public ReadOnlySpan<AudioClip> Clips => _clips;
    [field: SerializeField, Range(0, 1)] public float Volume { get; private set; } = 1;
    [field: SerializeField, Range(0, 6), Tooltip("Random, in dB, only downwards: AudioSource.volume ends at 1.")] public float VolumeSpread { get; private set; } = 2;
    [field: SerializeField, Range(0, 12), Tooltip("Random, in semitones up and down.")] public float PitchSpread { get; private set; } = 1;
    [field: SerializeField, Min(0), Tooltip("Seconds until the same cue may start again.")] public float Cooldown { get; private set; } = 0.05f;
    [field: SerializeField, Range(1, 16)] public int MaxVoices { get; private set; } = 4;
    [field: SerializeField, Tooltip("What happens at Max Voices.")] public FullRule WhenFull { get; private set; }
    [field: SerializeField, Range(0, 256), Tooltip("0 is the most important, as in AudioSource.")] public int Priority { get; private set; } = 128;
    [field: SerializeField, Tooltip("Heard from its place in the world. Off: menu, voice in the head.")] public bool Spatial { get; private set; } = true;
    [field: SerializeField, Min(0.1f)] public float MinDistance { get; private set; } = 2;
    [field: SerializeField, Min(0.2f)] public float MaxDistance { get; private set; } = 40;
    [field: SerializeField, Tooltip("Plays until it is stopped with its handle.")] public bool Loop { get; private set; }
    [field: SerializeField, Tooltip("Menu sounds: also heard while AudioListener.pause is on.")] public bool PlaysInPause { get; private set; }
    [field: SerializeField] public AudioMixerGroup Group { get; private set; }
}
