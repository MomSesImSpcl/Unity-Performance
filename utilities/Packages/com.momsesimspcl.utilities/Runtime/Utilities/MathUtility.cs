using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Math helpers that have no built-in equivalent in <see cref="Mathf"/>, <see cref="Vector3"/> or <c>Unity.Mathematics</c>.
    /// </summary>
    public static class MathUtility
    {
        #region Methods
        /// <summary>
        /// Checks if two <see cref="Vector3"/>s are within a distance of each other.
        /// </summary>
        /// <param name="_A">The first <see cref="Vector3"/>.</param>
        /// <param name="_B">The second <see cref="Vector3"/>.</param>
        /// <param name="_Tolerance">The largest distance at which the <see cref="Vector3"/>s still count as equal, exclusive.</param>
        /// <returns>True if the distance between <c>_A</c> and <c>_B</c> is less than <c>_Tolerance</c>, false otherwise.</returns>
        public static bool Approximately(Vector3 _A, Vector3 _B, float _Tolerance)
        {
            return (_A - _B).sqrMagnitude < _Tolerance * _Tolerance;
        }

        /// <summary>
        /// Checks if two <see cref="double"/>s are equal within a relative tolerance of <c>1e-12</c>. <br/>
        /// <i>The <see cref="double"/> counterpart of <see cref="Mathf.Approximately"/>.</i>
        /// </summary>
        /// <param name="_A">The first <see cref="double"/>.</param>
        /// <param name="_B">The second <see cref="double"/>.</param>
        /// <returns>True if <c>_A</c> and <c>_B</c> are approximately equal, false otherwise.</returns>
        public static bool Approximately(double _A, double _B)
        {
            return System.Math.Abs(_B - _A) < System.Math.Max(1e-12d * System.Math.Max(System.Math.Abs(_A), System.Math.Abs(_B)), double.Epsilon * 8d);
        }

        /// <summary>
        /// Converts a volume in decibels to a linear gain: <c>10^(dB / 20)</c>. <br/>
        /// <i><c>0</c> dB gives <c>1</c>, <c>-6</c> dB about <c>0.5</c>.</i>
        /// </summary>
        /// <param name="_Decibel">The volume in decibels.</param>
        /// <returns>The linear gain, always greater than <c>0</c>.</returns>
        public static float DecibelToLinear(float _Decibel)
        {
            return Mathf.Pow(10f, _Decibel / 20f);
        }

        /// <summary>
        /// Converts a linear gain to a volume in decibels: <c>20 · log10(gain)</c>. <br/>
        /// <i>Gains below <c>1e-7</c>, including <c>0</c> and negative values, are treated as <c>1e-7</c>, so the result is never below <c>-140</c> dB.</i>
        /// </summary>
        /// <param name="_Linear">The linear gain.</param>
        /// <returns>The volume in decibels, at least <c>-140</c>.</returns>
        public static float LinearToDecibel(float _Linear)
        {
            return 20f * Mathf.Log10(Mathf.Max(_Linear, 1e-7f));
        }

        /// <summary>
        /// Calculates the greatest common divisor of two <see cref="int"/>s with the Euclidean algorithm.
        /// </summary>
        /// <param name="_A">The first <see cref="int"/>.</param>
        /// <param name="_B">The second <see cref="int"/>.</param>
        /// <returns>The greatest common divisor, never negative; <c>0</c> if both values are <c>0</c>.</returns>
        /// <exception cref="System.OverflowException">When the result would be <c>2^31</c>: one value is <see cref="int.MinValue"/> and the other is <c>0</c> or <see cref="int.MinValue"/>.</exception>
        public static int GreatestCommonDivisor(int _A, int _B)
        {
            while (_B != 0)
            {
                (_A, _B) = (_B, _A % _B);
            }

            return System.Math.Abs(_A);
        }

        /// <summary>
        /// Finds the point on the line segment from <c>_LineStart</c> to <c>_LineEnd</c> that is closest to <c>_Point</c>. <br/>
        /// <i>For an infinite line use <c>_LineStart + Vector3.Project(_Point - _LineStart, _LineEnd - _LineStart)</c>.</i>
        /// </summary>
        /// <param name="_LineStart">The start of the segment.</param>
        /// <param name="_LineEnd">The end of the segment.</param>
        /// <param name="_Point">The point to find the closest point on the segment to.</param>
        /// <returns>The closest point on the segment; <c>_LineStart</c> if the segment has no length.</returns>
        public static Vector3 NearestPointClamped(Vector3 _LineStart, Vector3 _LineEnd, Vector3 _Point)
        {
            var _segment = _LineEnd - _LineStart;
            var _sqrLength = _segment.sqrMagnitude;

            if (_sqrLength < Vector3.kEpsilon * Vector3.kEpsilon)
            {
                return _LineStart;
            }

            return _LineStart + Mathf.Clamp01(Vector3.Dot(_Point - _LineStart, _segment) / _sqrLength) * _segment;
        }

        /// <summary>
        /// Converts each component of <c>_Angles</c> to a signed angle in degrees, in the range <c>[-180, 180]</c>. <br/>
        /// <i>Useful for <see cref="Transform.eulerAngles"/>, which Unity returns in <c>[0, 360)</c>. For one angle use <c>Mathf.DeltaAngle(0f, angle)</c>.</i>
        /// </summary>
        /// <param name="_Angles">The angles in degrees, in any range.</param>
        /// <returns>The signed angles.</returns>
        public static Vector3 ToSignedAngles(Vector3 _Angles)
        {
            return new Vector3(Mathf.DeltaAngle(0f, _Angles.x), Mathf.DeltaAngle(0f, _Angles.y), Mathf.DeltaAngle(0f, _Angles.z));
        }

        /// <summary>
        /// Moves <c>_Value</c> into the range <c>[_Min, _Max]</c> along a smoothstep curve: values near either end are eased in, values outside are clamped.
        /// </summary>
        /// <param name="_Value">The value to clamp.</param>
        /// <param name="_Min">The lower end of the range.</param>
        /// <param name="_Max">The upper end of the range.</param>
        /// <returns>A value in <c>[_Min, _Max]</c>; <c>_Min</c> if <c>_Min</c> equals <c>_Max</c>.</returns>
        public static float SmoothClamp(float _Value, float _Min, float _Max)
        {
            return Mathf.SmoothStep(_Min, _Max, Mathf.InverseLerp(_Min, _Max, _Value));
        }

        /// <summary>
        /// Moves <c>_Current</c> towards <c>_Target</c> by the same fraction per second at any frame rate. <br/>
        /// <i>Call it every frame with <see cref="Time.deltaTime"/>; after one second, <c>_Smoothing</c> of the distance is left.</i>
        /// </summary>
        /// <param name="_Current">The current value.</param>
        /// <param name="_Target">The value to move towards.</param>
        /// <param name="_Smoothing">The fraction of the distance left after one second, in <c>[0, 1]</c>; <c>0</c> jumps to the target, <c>1</c> never moves.</param>
        /// <param name="_DeltaTimeSeconds">The time since the last call, in seconds.</param>
        /// <param name="_SnapDistance">Results closer to <c>_Target</c> than this are returned as <c>_Target</c>.</param>
        /// <returns>The new value.</returns>
        public static float Damp(float _Current, float _Target, float _Smoothing, float _DeltaTimeSeconds, float _SnapDistance = .01f)
        {
            var _value = Mathf.Lerp(_Current, _Target, 1f - Mathf.Pow(_Smoothing, _DeltaTimeSeconds));
            return Mathf.Abs(_value - _Target) < _SnapDistance ? _Target : _value;
        }

        /// <summary>
        /// <inheritdoc cref="Damp(float, float, float, float, float)" path="/summary/node()"/> <br/>
        /// <i>Never snaps: the result only gets close to <c>_Target</c>; compare against a tolerance where an exact stop matters.</i>
        /// </summary>
        /// <inheritdoc cref="Damp(float, float, float, float, float)" path="/param"/>
        /// <returns>The new value.</returns>
        public static Vector2 Damp(Vector2 _Current, Vector2 _Target, float _Smoothing, float _DeltaTimeSeconds)
        {
            return Vector2.Lerp(_Current, _Target, 1f - Mathf.Pow(_Smoothing, _DeltaTimeSeconds));
        }

        /// <summary>
        /// <inheritdoc cref="Damp(float, float, float, float, float)" path="/summary/node()"/> <br/>
        /// <i>Never snaps: the result only gets close to <c>_Target</c>; compare against a tolerance where an exact stop matters.</i>
        /// </summary>
        /// <inheritdoc cref="Damp(float, float, float, float, float)" path="/param"/>
        /// <returns>The new value.</returns>
        public static Vector3 Damp(Vector3 _Current, Vector3 _Target, float _Smoothing, float _DeltaTimeSeconds)
        {
            return Vector3.Lerp(_Current, _Target, 1f - Mathf.Pow(_Smoothing, _DeltaTimeSeconds));
        }

        /// <summary>
        /// <inheritdoc cref="Damp(float, float, float, float, float)" path="/summary/node()"/> <br/>
        /// <i>Never snaps: the result only gets close to <c>_Target</c>; compare against a tolerance where an exact stop matters.</i>
        /// </summary>
        /// <inheritdoc cref="Damp(float, float, float, float, float)" path="/param"/>
        /// <returns>The new value.</returns>
        public static Vector4 Damp(Vector4 _Current, Vector4 _Target, float _Smoothing, float _DeltaTimeSeconds)
        {
            return Vector4.Lerp(_Current, _Target, 1f - Mathf.Pow(_Smoothing, _DeltaTimeSeconds));
        }

        /// <summary>
        /// <inheritdoc cref="Damp(float, float, float, float, float)" path="/summary/node()"/> <br/>
        /// <i>Never snaps: the result only gets close to <c>_Target</c>; compare against a tolerance where an exact stop matters.</i>
        /// </summary>
        /// <inheritdoc cref="Damp(float, float, float, float, float)" path="/param"/>
        /// <returns>The new value.</returns>
        public static Quaternion Damp(Quaternion _Current, Quaternion _Target, float _Smoothing, float _DeltaTimeSeconds)
        {
            return Quaternion.Slerp(_Current, _Target, 1f - Mathf.Pow(_Smoothing, _DeltaTimeSeconds));
        }

        /// <summary>
        /// <inheritdoc cref="Damp(float, float, float, float, float)" path="/summary/node()"/> <br/>
        /// <i>Never snaps: the result only gets close to <c>_Target</c>; compare against a tolerance where an exact stop matters.</i>
        /// </summary>
        /// <inheritdoc cref="Damp(float, float, float, float, float)" path="/param"/>
        /// <returns>The new value.</returns>
        public static Color Damp(Color _Current, Color _Target, float _Smoothing, float _DeltaTimeSeconds)
        {
            return Color.Lerp(_Current, _Target, 1f - Mathf.Pow(_Smoothing, _DeltaTimeSeconds));
        }
        #endregion
    }
}
