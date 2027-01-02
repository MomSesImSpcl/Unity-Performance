using System;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Describes a wobble around a value: a sine wave per axis mixed with Perlin noise. <br/>
    /// Used by the <c>Oscillate</c> extensions of <see cref="float"/>, <see cref="Vector2"/>, <see cref="Vector3"/> and <see cref="Unity.Mathematics.float3"/>. <br/>
    /// <i>A <c>default</c> instance has a speed and amplitude of <c>0</c> and never moves; start from <see cref="Default"/> instead.</i>
    /// </summary>
    [Serializable]
    public struct OscillationSettings
    {
        #region Inspector Fields
        [EditorTooltip("Multiplies the time; higher values oscillate faster.")]
        [SerializeField] private float speed;
        [EditorTooltip("Largest distance from the original value, per axis.")]
        [SerializeField] private Vector3 amplitude;
        [EditorTooltip("Sine frequency per axis, relative to the speed. Different values per axis avoid a straight-line wobble.")]
        [SerializeField] private Vector3 frequency;
        [EditorTooltip("How fast the Perlin noise changes, relative to the speed. Higher values look more random.")]
        [SerializeField] private float noiseScale;
        [EditorTooltip("Seconds over which the oscillation grows from nothing to its full amplitude. 0 starts at full amplitude.")]
        [SerializeField] private float fadeInDuration;
        [EditorTooltip("Mirrors the oscillation around the original value.")]
        [SerializeField] private bool invert;
        #endregion

        #region Properties
        /// <summary>
        /// Multiplies the time; higher values oscillate faster.
        /// </summary>
        public float Speed => this.speed;
        /// <summary>
        /// Largest distance from the original value, per axis.
        /// </summary>
        public Vector3 Amplitude => this.amplitude;
        /// <summary>
        /// Sine frequency per axis, relative to <see cref="Speed"/>.
        /// </summary>
        public Vector3 Frequency => this.frequency;
        /// <summary>
        /// How fast the Perlin noise changes, relative to <see cref="Speed"/>.
        /// </summary>
        public float NoiseScale => this.noiseScale;
        /// <summary>
        /// Seconds over which the oscillation grows from nothing to its full amplitude; <c>0</c> starts at full amplitude.
        /// </summary>
        public float FadeInDuration => this.fadeInDuration;
        /// <summary>
        /// True if the oscillation is mirrored around the original value, false otherwise.
        /// </summary>
        public bool Invert => this.invert;
        /// <summary>
        /// Speed <c>1</c>, amplitude <c>1</c> on every axis, frequencies <c>1.3</c>, <c>1.7</c> and <c>1.1</c>, noise scale <c>0.5</c>, no fade-in.
        /// </summary>
        public static OscillationSettings Default => new(1f, Vector3.one, new Vector3(1.3f, 1.7f, 1.1f));
        #endregion

        #region Constructors
        /// <summary>
        /// Creates new <see cref="OscillationSettings"/>.
        /// </summary>
        /// <param name="_Speed"><see cref="Speed"/>.</param>
        /// <param name="_Amplitude"><see cref="Amplitude"/>.</param>
        /// <param name="_Frequency"><see cref="Frequency"/>.</param>
        /// <param name="_NoiseScale"><see cref="NoiseScale"/>.</param>
        /// <param name="_FadeInDuration"><see cref="FadeInDuration"/>.</param>
        /// <param name="_Invert"><see cref="Invert"/>.</param>
        public OscillationSettings(float _Speed, Vector3 _Amplitude, Vector3 _Frequency, float _NoiseScale = .5f, float _FadeInDuration = 0f, bool _Invert = false)
        {
            this.speed = _Speed;
            this.amplitude = _Amplitude;
            this.frequency = _Frequency;
            this.noiseScale = _NoiseScale;
            this.fadeInDuration = _FadeInDuration;
            this.invert = _Invert;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Returns the offset from the original value at the given time. <br/>
        /// <i>Each axis stays within <c>±</c><see cref="Amplitude"/>; before the start (negative time) the offset is zero.</i>
        /// </summary>
        /// <param name="_Time">Seconds since the oscillation started, e.g. <see cref="Time.time"/> minus the start time.</param>
        /// <returns>The offset to add to the original value.</returns>
        public readonly Vector3 Evaluate(float _Time)
        {
            var _fade = this.fadeInDuration > 0f ? Mathf.Clamp01(_Time / this.fadeInDuration) : _Time >= 0f ? 1f : 0f;
            var _time = _Time * this.speed;
            var _noiseTime = _time * this.noiseScale;
            var _wave = new Vector3(Wave(_time * this.frequency.x, _noiseTime, 0f), Wave(_time * this.frequency.y, _noiseTime, 10f), Wave(_time * this.frequency.z, _noiseTime, 20f));

            return Vector3.Scale(_wave, this.amplitude) * (.5f * _fade * (this.invert ? -1f : 1f));
        }

        /// <summary>
        /// Sums a sine wave and Perlin noise mapped to <c>-1</c> to <c>1</c>.
        /// </summary>
        /// <param name="_SinePhase">The sine argument in radians.</param>
        /// <param name="_NoiseTime">The Perlin noise X coordinate.</param>
        /// <param name="_NoiseRow">The Perlin noise Y coordinate; a different row per axis keeps the axes independent.</param>
        /// <returns>A value from <c>-2</c> to <c>2</c>.</returns>
        private static float Wave(float _SinePhase, float _NoiseTime, float _NoiseRow)
        {
            return Mathf.Sin(_SinePhase) + Mathf.Clamp01(Mathf.PerlinNoise(_NoiseTime, _NoiseRow)) * 2f - 1f;
        }
        #endregion
    }
}
