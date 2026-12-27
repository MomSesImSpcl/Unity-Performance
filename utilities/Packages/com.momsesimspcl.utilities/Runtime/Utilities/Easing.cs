using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Easing curves that map a progress <c>t</c> in <c>[0, 1]</c> to an eased progress. <br/>
    /// <i>Combine them with any unclamped lerp, e.g. <c>Vector3.LerpUnclamped(_From, _To, Easing.ElasticOut(t))</c>.</i> <br/>
    /// <b><c>t</c> isn't clamped; values outside <c>[0, 1]</c> extend the curve.</b>
    /// </summary>
    public static class Easing
    {
        #region Methods
        /// <summary>
        /// Starts slowly and ends at full speed, along a quarter cosine wave: <c>1 - cos(t · π / 2)</c>.
        /// </summary>
        /// <param name="_T">The progress, <c>0</c> at the start and <c>1</c> at the end.</param>
        /// <returns>The eased progress, <c>0</c> at <c>t = 0</c> and <c>1</c> at <c>t = 1</c>.</returns>
        public static float SineIn(float _T)
        {
            return 1f - Mathf.Cos(_T * Mathf.PI * .5f);
        }

        /// <summary>
        /// Starts at full speed and ends slowly, along a quarter sine wave: <c>sin(t · π / 2)</c>.
        /// </summary>
        /// <param name="_T">The progress, <c>0</c> at the start and <c>1</c> at the end.</param>
        /// <returns>The eased progress, <c>0</c> at <c>t = 0</c> and <c>1</c> at <c>t = 1</c>.</returns>
        public static float SineOut(float _T)
        {
            return Mathf.Sin(_T * Mathf.PI * .5f);
        }

        /// <summary>
        /// Goes from <c>0</c> to <c>1</c> and back along one full cosine wave: <c>(1 - cos(2π · t)) / 2</c>. <br/>
        /// <i>Repeats every <c>1</c>, so it can be fed with a time value directly for a smooth back-and-forth.</i>
        /// </summary>
        /// <param name="_T">The progress; <c>1</c> is one full cycle.</param>
        /// <returns><c>0</c> at <c>t = 0</c> and <c>t = 1</c>, <c>1</c> at <c>t = 0.5</c>.</returns>
        public static float SineWave(float _T)
        {
            return .5f - .5f * Mathf.Cos(_T * 2f * Mathf.PI);
        }

        /// <summary>
        /// Overshoots the end and swings around it with shrinking amplitude: <c>1 - cos(3π · t) · (1 - t)³</c>. <br/>
        /// <i>Peaks at about <c>1.3</c> at <c>t = 1/3</c>.</i>
        /// </summary>
        /// <param name="_T">The progress, <c>0</c> at the start and <c>1</c> at the end.</param>
        /// <returns>The eased progress, <c>0</c> at <c>t = 0</c> and <c>1</c> at <c>t = 1</c>.</returns>
        public static float ElasticOut(float _T)
        {
            var _remaining = 1f - _T;
            return 1f - Mathf.Cos(3f * Mathf.PI * _T) * _remaining * _remaining * _remaining;
        }

        /// <summary>
        /// Reaches the end and bounces off it with shrinking height, like a dropped ball: <c>1 - |cos(2.5π · t)| · (1 - t)²</c>. <br/>
        /// <i>Touches <c>1</c> at <c>t = 0.2</c>, <c>0.6</c> and <c>1</c>, and drops back to <c>0.64</c> and <c>0.96</c> in between.</i>
        /// </summary>
        /// <param name="_T">The progress, <c>0</c> at the start and <c>1</c> at the end.</param>
        /// <returns>The eased progress, <c>0</c> at <c>t = 0</c> and <c>1</c> at <c>t = 1</c>.</returns>
        public static float BounceOut(float _T)
        {
            var _remaining = 1f - _T;
            return 1f - Mathf.Abs(Mathf.Cos(2.5f * Mathf.PI * _T)) * _remaining * _remaining;
        }
        #endregion
    }
}
