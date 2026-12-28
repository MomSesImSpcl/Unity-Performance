using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Smoothed frames per second. <br/>
    /// <i>Call <see cref="Update"/> once per frame, then read <see cref="Fps"/> or <see cref="RoundedFps"/> as often as needed; reading doesn't change the average.</i> <br/>
    /// <b>A mutable struct: store it in a field and call <see cref="Update"/> on the field, not on a copy.</b>
    /// </summary>
    public struct FPSCounter
    {
        #region Fields
        /// <summary>
        /// The exponential moving average of the frame time, in seconds; <c>0</c> before the first <see cref="Update"/>.
        /// </summary>
        private float averageDeltaTime;
        #endregion

        #region Properties
        /// <summary>
        /// The smoothed frames per second; <c>0</c> before the first <see cref="Update"/>.
        /// </summary>
        public readonly float Fps => this.averageDeltaTime > 0f ? 1f / this.averageDeltaTime : 0f;

        /// <summary>
        /// <see cref="Fps"/>, rounded to the nearest whole number.
        /// </summary>
        public readonly int RoundedFps => Mathf.RoundToInt(this.Fps);
        #endregion

        #region Methods
        /// <summary>
        /// Adds one frame to the average. <br/>
        /// <i>The first frame sets the average directly. Later frames are weighted by their duration, so the smoothing is the same at any frame rate.</i>
        /// </summary>
        /// <param name="_UnscaledDeltaTime">The duration of the frame, usually <see cref="Time.unscaledDeltaTime"/>. Values of <c>0</c> or less are ignored.</param>
        /// <param name="_SmoothingSeconds">The time constant of the average, in seconds: a change in frame time is about two-thirds reflected after this long.</param>
        public void Update(float _UnscaledDeltaTime, float _SmoothingSeconds = .5f)
        {
            if (_UnscaledDeltaTime <= 0f)
            {
                return;
            }

            if (this.averageDeltaTime <= 0f || _SmoothingSeconds <= 0f)
            {
                this.averageDeltaTime = _UnscaledDeltaTime;
                return;
            }

            var _weight = 1f - Mathf.Exp(-_UnscaledDeltaTime / _SmoothingSeconds);
            this.averageDeltaTime += (_UnscaledDeltaTime - this.averageDeltaTime) * _weight;
        }

        /// <summary>
        /// Returns <see cref="RoundedFps"/> as a <see cref="string"/>. <br/>
        /// <i>Allocates; for a per-frame label, update the text only when <see cref="RoundedFps"/> changes.</i>
        /// </summary>
        /// <returns><see cref="RoundedFps"/> as a <see cref="string"/>.</returns>
        public readonly override string ToString()
        {
            return this.RoundedFps.ToString();
        }
        #endregion
    }
}
