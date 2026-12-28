using Unity.Mathematics;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="float3"/>.
    /// </summary>
    public static class Float3Extensions
    {
        #region Methods
        /// <summary>
        /// Returns the average of the three components.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to average.</param>
        /// <returns>The average of <c>x</c>, <c>y</c> and <c>z</c>.</returns>
        public static float Average(this float3 _Float3)
        {
            return math.csum(_Float3) / 3f;
        }

        /// <summary>
        /// Converts Euler angles in degrees to a <see cref="quaternion"/>, applied in Unity's order: Z, then X, then Y. <br/>
        /// <i>Same as <see cref="Quaternion.Euler(Vector3)"/>; use <see cref="quaternion.Euler(float3, math.RotationOrder)"/> with radians for another order.</i>
        /// </summary>
        /// <param name="_EulerDegrees">The X, Y and Z angles in degrees.</param>
        /// <returns>The rotation described by <paramref name="_EulerDegrees"/>.</returns>
        public static quaternion EulerDegreesToQuaternion(this float3 _EulerDegrees)
        {
            return quaternion.Euler(math.radians(_EulerDegrees));
        }

        /// <summary>
        /// Oscillates around this <see cref="float3"/>: adds <see cref="OscillationSettings.Evaluate"/> at <paramref name="_Time"/> on all three axes. <br/>
        /// <i>Pass the time in; nothing is read from <see cref="Time"/>. Call it every frame on the original value, not on the previous result.</i>
        /// </summary>
        /// <param name="_Float3">The original value to oscillate around.</param>
        /// <param name="_Time">Seconds since the oscillation started.</param>
        /// <param name="_Settings">Speed, amplitude, frequency, noise, fade-in and direction.</param>
        /// <returns><paramref name="_Float3"/> plus the oscillation offset.</returns>
        public static float3 Oscillate(this float3 _Float3, float _Time, in OscillationSettings _Settings)
        {
            return _Float3 + (float3)_Settings.Evaluate(_Time);
        }

        /// <summary>
        /// Returns this <see cref="float3"/> with a different <see cref="float3.x"/>.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to copy.</param>
        /// <param name="_X">The new <see cref="float3.x"/>.</param>
        /// <returns>A copy of <paramref name="_Float3"/> with <see cref="float3.x"/> set to <paramref name="_X"/>.</returns>
        public static float3 WithX(this float3 _Float3, float _X)
        {
            _Float3.x = _X;
            return _Float3;
        }

        /// <summary>
        /// Returns this <see cref="float3"/> with a different <see cref="float3.y"/>.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to copy.</param>
        /// <param name="_Y">The new <see cref="float3.y"/>.</param>
        /// <returns>A copy of <paramref name="_Float3"/> with <see cref="float3.y"/> set to <paramref name="_Y"/>.</returns>
        public static float3 WithY(this float3 _Float3, float _Y)
        {
            _Float3.y = _Y;
            return _Float3;
        }

        /// <summary>
        /// Returns this <see cref="float3"/> with a different <see cref="float3.z"/>.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to copy.</param>
        /// <param name="_Z">The new <see cref="float3.z"/>.</param>
        /// <returns>A copy of <paramref name="_Float3"/> with <see cref="float3.z"/> set to <paramref name="_Z"/>.</returns>
        public static float3 WithZ(this float3 _Float3, float _Z)
        {
            _Float3.z = _Z;
            return _Float3;
        }

        /// <summary>
        /// Returns this <see cref="float3"/> with a different <see cref="float3.x"/> and <see cref="float3.y"/>.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to copy.</param>
        /// <param name="_X">The new <see cref="float3.x"/>.</param>
        /// <param name="_Y">The new <see cref="float3.y"/>.</param>
        /// <returns>A copy of <paramref name="_Float3"/> with the new <c>x</c> and <c>y</c>.</returns>
        public static float3 WithXY(this float3 _Float3, float _X, float _Y)
        {
            _Float3.x = _X;
            _Float3.y = _Y;
            return _Float3;
        }

        /// <summary>
        /// Returns this <see cref="float3"/> with <see cref="float3.x"/> and <see cref="float3.y"/> set to the same value.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to copy.</param>
        /// <param name="_Value">The new <c>x</c> and <c>y</c>.</param>
        /// <returns>A copy of <paramref name="_Float3"/> with <c>x</c> and <c>y</c> set to <paramref name="_Value"/>.</returns>
        public static float3 WithXY(this float3 _Float3, float _Value)
        {
            return _Float3.WithXY(_Value, _Value);
        }

        /// <summary>
        /// Returns this <see cref="float3"/> with a different <see cref="float3.x"/> and <see cref="float3.z"/>.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to copy.</param>
        /// <param name="_X">The new <see cref="float3.x"/>.</param>
        /// <param name="_Z">The new <see cref="float3.z"/>.</param>
        /// <returns>A copy of <paramref name="_Float3"/> with the new <c>x</c> and <c>z</c>.</returns>
        public static float3 WithXZ(this float3 _Float3, float _X, float _Z)
        {
            _Float3.x = _X;
            _Float3.z = _Z;
            return _Float3;
        }

        /// <summary>
        /// Returns this <see cref="float3"/> with <see cref="float3.x"/> and <see cref="float3.z"/> set to the same value.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to copy.</param>
        /// <param name="_Value">The new <c>x</c> and <c>z</c>.</param>
        /// <returns>A copy of <paramref name="_Float3"/> with <c>x</c> and <c>z</c> set to <paramref name="_Value"/>.</returns>
        public static float3 WithXZ(this float3 _Float3, float _Value)
        {
            return _Float3.WithXZ(_Value, _Value);
        }

        /// <summary>
        /// Returns this <see cref="float3"/> with a different <see cref="float3.y"/> and <see cref="float3.z"/>.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to copy.</param>
        /// <param name="_Y">The new <see cref="float3.y"/>.</param>
        /// <param name="_Z">The new <see cref="float3.z"/>.</param>
        /// <returns>A copy of <paramref name="_Float3"/> with the new <c>y</c> and <c>z</c>.</returns>
        public static float3 WithYZ(this float3 _Float3, float _Y, float _Z)
        {
            _Float3.y = _Y;
            _Float3.z = _Z;
            return _Float3;
        }

        /// <summary>
        /// Returns this <see cref="float3"/> with <see cref="float3.y"/> and <see cref="float3.z"/> set to the same value.
        /// </summary>
        /// <param name="_Float3">The <see cref="float3"/> to copy.</param>
        /// <param name="_Value">The new <c>y</c> and <c>z</c>.</param>
        /// <returns>A copy of <paramref name="_Float3"/> with <c>y</c> and <c>z</c> set to <paramref name="_Value"/>.</returns>
        public static float3 WithYZ(this float3 _Float3, float _Value)
        {
            return _Float3.WithYZ(_Value, _Value);
        }
        #endregion
    }
}
