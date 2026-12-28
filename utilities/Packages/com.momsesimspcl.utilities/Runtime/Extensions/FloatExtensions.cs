using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="float"/>.
    /// </summary>
    public static class FloatExtensions
    {
        #region Methods
        /// <summary>
        /// Oscillates around this <see cref="float"/>: adds <see cref="OscillationSettings.Evaluate"/> at <paramref name="_Time"/>, using its X axis. <br/>
        /// <i>Pass the time in; nothing is read from <see cref="Time"/>. Call it every frame on the original value, not on the previous result.</i>
        /// </summary>
        /// <param name="_Float">The original value to oscillate around.</param>
        /// <param name="_Time">Seconds since the oscillation started.</param>
        /// <param name="_Settings">Speed, amplitude, frequency, noise, fade-in and direction.</param>
        /// <returns><paramref name="_Float"/> plus the oscillation offset.</returns>
        public static float Oscillate(this float _Float, float _Time, in OscillationSettings _Settings)
        {
            return _Float + _Settings.Evaluate(_Time).x;
        }
        #endregion
    }
}
