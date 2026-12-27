using System;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="Quaternion"/>. <br/>
    /// <i>Methods that change single Euler angles read <see cref="Quaternion.eulerAngles"/> once and build one <see cref="Quaternion.Euler(float, float, float)"/>.
    /// The angles that are not set come from Unity's decomposition, which can differ from the angles the rotation was built with
    /// (<c>-10</c> reads as <c>350</c>, and an X angle past <c>90</c> is re-expressed with Y and Z turned by <c>180</c>); the resulting rotation is the same.</i>
    /// </summary>
    public static class QuaternionExtensions
    {
        #region Methods
        /// <summary>
        /// Rotates this <see cref="Quaternion"/> by adding <paramref name="_Degrees"/> to the Euler angles on <paramref name="_Axis"/>. <br/>
        /// <i><see cref="Axis.Y"/> and <see cref="Axis.Z"/> are exact rotations and don't go through <see cref="Quaternion.eulerAngles"/>.</i>
        /// </summary>
        /// <param name="_Quaternion">The <see cref="Quaternion"/> to rotate.</param>
        /// <param name="_Axis">The Euler angles to add <paramref name="_Degrees"/> to.</param>
        /// <param name="_Degrees">The angle in degrees to add to each axis in <paramref name="_Axis"/>.</param>
        /// <returns>The rotated <see cref="Quaternion"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Axis"/> is not a defined <see cref="Axis"/> value.</exception>
        public static Quaternion Plus(this Quaternion _Quaternion, Axis _Axis, float _Degrees)
        {
            // Unity applies Euler angles Z first, then X, then Y (q = qY * qX * qZ), so the outermost Y and innermost Z can be added without decomposing.
            switch (_Axis)
            {
                case Axis.Y:
                    return Quaternion.AngleAxis(_Degrees, Vector3.up) * _Quaternion;
                case Axis.Z:
                    return _Quaternion * Quaternion.AngleAxis(_Degrees, Vector3.forward);
            }

            var _euler = _Quaternion.eulerAngles;

            return _Axis switch
            {
                Axis.X => Quaternion.Euler(_euler.x + _Degrees, _euler.y, _euler.z),
                Axis.XY => Quaternion.Euler(_euler.x + _Degrees, _euler.y + _Degrees, _euler.z),
                Axis.XZ => Quaternion.Euler(_euler.x + _Degrees, _euler.y, _euler.z + _Degrees),
                Axis.YZ => Quaternion.Euler(_euler.x, _euler.y + _Degrees, _euler.z + _Degrees),
                Axis.XYZ => Quaternion.Euler(_euler.x + _Degrees, _euler.y + _Degrees, _euler.z + _Degrees),
                _ => throw InvalidAxis(_Axis)
            };
        }

        /// <summary>
        /// Rotates this <see cref="Quaternion"/> by subtracting <paramref name="_Degrees"/> from the Euler angles on <paramref name="_Axis"/>. <br/>
        /// <i>Same as <see cref="Plus"/> with <c>-<paramref name="_Degrees"/></c>.</i>
        /// </summary>
        /// <param name="_Quaternion">The <see cref="Quaternion"/> to rotate.</param>
        /// <param name="_Axis">The Euler angles to subtract <paramref name="_Degrees"/> from.</param>
        /// <param name="_Degrees">The angle in degrees to subtract from each axis in <paramref name="_Axis"/>.</param>
        /// <returns>The rotated <see cref="Quaternion"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Axis"/> is not a defined <see cref="Axis"/> value.</exception>
        public static Quaternion Minus(this Quaternion _Quaternion, Axis _Axis, float _Degrees)
        {
            return _Quaternion.Plus(_Axis, -_Degrees);
        }

        /// <summary>
        /// Sets the Euler angles on <paramref name="_Axis"/> to <paramref name="_Degrees"/> and keeps the others.
        /// </summary>
        /// <param name="_Quaternion">The <see cref="Quaternion"/> to take the other Euler angles from.</param>
        /// <param name="_Axis">The Euler angles to set.</param>
        /// <param name="_Degrees">The angle in degrees to set on each axis in <paramref name="_Axis"/>.</param>
        /// <returns>A <see cref="Quaternion"/> with the given Euler angles.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Axis"/> is not a defined <see cref="Axis"/> value.</exception>
        public static Quaternion Set(this Quaternion _Quaternion, Axis _Axis, float _Degrees)
        {
            if (_Axis == Axis.XYZ)
            {
                return Quaternion.Euler(_Degrees, _Degrees, _Degrees);
            }

            var _euler = _Quaternion.eulerAngles;

            return _Axis switch
            {
                Axis.X => Quaternion.Euler(_Degrees, _euler.y, _euler.z),
                Axis.Y => Quaternion.Euler(_euler.x, _Degrees, _euler.z),
                Axis.Z => Quaternion.Euler(_euler.x, _euler.y, _Degrees),
                Axis.XY => Quaternion.Euler(_Degrees, _Degrees, _euler.z),
                Axis.XZ => Quaternion.Euler(_Degrees, _euler.y, _Degrees),
                Axis.YZ => Quaternion.Euler(_euler.x, _Degrees, _Degrees),
                _ => throw InvalidAxis(_Axis)
            };
        }

        /// <summary>
        /// Creates the exception for an <see cref="Axis"/> value that is not defined.
        /// </summary>
        /// <param name="_Axis">The undefined <see cref="Axis"/> value.</param>
        /// <returns>A new <see cref="ArgumentOutOfRangeException"/> for <paramref name="_Axis"/>.</returns>
        private static ArgumentOutOfRangeException InvalidAxis(Axis _Axis)
        {
            return new ArgumentOutOfRangeException(nameof(_Axis), _Axis, $"[{_Axis}] is not a defined {nameof(Axis)} value.");
        }

        /// <summary>
        /// Copies the components of this <see cref="Quaternion"/> into a <see cref="Vector4"/>.
        /// </summary>
        /// <param name="_Quaternion">The <see cref="Quaternion"/> to copy.</param>
        /// <returns>A <see cref="Vector4"/> with the <c>x</c>, <c>y</c>, <c>z</c> and <c>w</c> of <paramref name="_Quaternion"/>.</returns>
        public static Vector4 ToVector4(this Quaternion _Quaternion)
        {
            return new Vector4(_Quaternion.x, _Quaternion.y, _Quaternion.z, _Quaternion.w);
        }

        /// <summary>
        /// Sets the X Euler angle and keeps the others.
        /// </summary>
        /// <param name="_Quaternion">The <see cref="Quaternion"/> to take the other Euler angles from.</param>
        /// <param name="_X">The X angle in degrees.</param>
        /// <returns>A <see cref="Quaternion"/> with the given X angle.</returns>
        public static Quaternion WithX(this Quaternion _Quaternion, float _X)
        {
            var _euler = _Quaternion.eulerAngles;
            return Quaternion.Euler(_X, _euler.y, _euler.z);
        }

        /// <summary>
        /// Sets the Y Euler angle and keeps the others.
        /// </summary>
        /// <param name="_Quaternion">The <see cref="Quaternion"/> to take the other Euler angles from.</param>
        /// <param name="_Y">The Y angle in degrees.</param>
        /// <returns>A <see cref="Quaternion"/> with the given Y angle.</returns>
        public static Quaternion WithY(this Quaternion _Quaternion, float _Y)
        {
            var _euler = _Quaternion.eulerAngles;
            return Quaternion.Euler(_euler.x, _Y, _euler.z);
        }

        /// <summary>
        /// Sets the Z Euler angle and keeps the others.
        /// </summary>
        /// <param name="_Quaternion">The <see cref="Quaternion"/> to take the other Euler angles from.</param>
        /// <param name="_Z">The Z angle in degrees.</param>
        /// <returns>A <see cref="Quaternion"/> with the given Z angle.</returns>
        public static Quaternion WithZ(this Quaternion _Quaternion, float _Z)
        {
            var _euler = _Quaternion.eulerAngles;
            return Quaternion.Euler(_euler.x, _euler.y, _Z);
        }

        /// <summary>
        /// Sets the X and Y Euler angles and keeps Z.
        /// </summary>
        /// <param name="_Quaternion">The <see cref="Quaternion"/> to take the Z angle from.</param>
        /// <param name="_X">The X angle in degrees.</param>
        /// <param name="_Y">The Y angle in degrees.</param>
        /// <returns>A <see cref="Quaternion"/> with the given X and Y angles.</returns>
        public static Quaternion WithXY(this Quaternion _Quaternion, float _X, float _Y)
        {
            return Quaternion.Euler(_X, _Y, _Quaternion.eulerAngles.z);
        }

        /// <summary>
        /// Sets the X and Z Euler angles and keeps Y.
        /// </summary>
        /// <param name="_Quaternion">The <see cref="Quaternion"/> to take the Y angle from.</param>
        /// <param name="_X">The X angle in degrees.</param>
        /// <param name="_Z">The Z angle in degrees.</param>
        /// <returns>A <see cref="Quaternion"/> with the given X and Z angles.</returns>
        public static Quaternion WithXZ(this Quaternion _Quaternion, float _X, float _Z)
        {
            return Quaternion.Euler(_X, _Quaternion.eulerAngles.y, _Z);
        }

        /// <summary>
        /// Sets the Y and Z Euler angles and keeps X.
        /// </summary>
        /// <param name="_Quaternion">The <see cref="Quaternion"/> to take the X angle from.</param>
        /// <param name="_Y">The Y angle in degrees.</param>
        /// <param name="_Z">The Z angle in degrees.</param>
        /// <returns>A <see cref="Quaternion"/> with the given Y and Z angles.</returns>
        public static Quaternion WithYZ(this Quaternion _Quaternion, float _Y, float _Z)
        {
            return Quaternion.Euler(_Quaternion.eulerAngles.x, _Y, _Z);
        }
        #endregion
    }
}
