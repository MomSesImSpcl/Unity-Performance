using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="Transform"/>.
    /// </summary>
    public static class TransformExtensions
    {
        #region Methods
        /// <summary>
        /// Returns the world position of <c>_Offset</c>, scaled like <c>_Transform</c> but rotated by <c>_EulerAngles</c> instead of by <see cref="Transform.rotation"/>. <br/>
        /// <i>For an offset that follows the rotation of <c>_Transform</c> use <see cref="Transform.TransformPoint(Vector3)"/>.</i> <br/>
        /// <b>Scales by <see cref="Transform.lossyScale"/>, which is only approximate under rotated, non-uniformly scaled parents.</b>
        /// </summary>
        /// <param name="_Transform">The <see cref="Transform"/> whose position and scale to use.</param>
        /// <param name="_Offset">The offset in the local units of <c>_Transform</c>.</param>
        /// <param name="_EulerAngles">The world rotation to apply to the offset, in degrees; <see cref="Vector3.zero"/> keeps the offset aligned with the world axes.</param>
        /// <returns>The world position.</returns>
        public static Vector3 OffsetPosition(this Transform _Transform, Vector3 _Offset, Vector3 _EulerAngles)
        {
            return _Transform.position + Quaternion.Euler(_EulerAngles) * Vector3.Scale(_Offset, _Transform.lossyScale);
        }

        /// <summary>
        /// Returns the <see cref="Transform.eulerAngles"/> in <c>[-180, 180]</c>, as the inspector shows them.
        /// </summary>
        /// <param name="_Transform">The <see cref="Transform"/> to get the <see cref="Transform.eulerAngles"/> of.</param>
        /// <returns>The signed <see cref="Transform.eulerAngles"/> in degrees.</returns>
        public static Vector3 SignedEulerAngles(this Transform _Transform)
        {
            return MathUtility.ToSignedAngles(_Transform.eulerAngles);
        }

        /// <summary>
        /// Returns the <see cref="Transform.localEulerAngles"/> in <c>[-180, 180]</c>, as the inspector shows them.
        /// </summary>
        /// <param name="_Transform">The <see cref="Transform"/> to get the <see cref="Transform.localEulerAngles"/> of.</param>
        /// <returns>The signed <see cref="Transform.localEulerAngles"/> in degrees.</returns>
        public static Vector3 SignedLocalEulerAngles(this Transform _Transform)
        {
            return MathUtility.ToSignedAngles(_Transform.localEulerAngles);
        }
        #endregion
    }
}
