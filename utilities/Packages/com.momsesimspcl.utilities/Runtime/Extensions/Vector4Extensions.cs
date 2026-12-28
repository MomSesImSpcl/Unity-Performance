using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="Vector4"/>.
    /// </summary>
    public static class Vector4Extensions
    {
        #region Methods
        /// <summary>
        /// Creates a <see cref="Quaternion"/> with the components of this <see cref="Vector4"/>. <br/>
        /// <b>The result is not normalized; call <see cref="Quaternion.Normalize(Quaternion)"/> if the components don't already form a unit quaternion.</b>
        /// </summary>
        /// <param name="_Vector4">The <see cref="Vector4"/> to copy the components from.</param>
        /// <returns>A <see cref="Quaternion"/> with the <c>x</c>, <c>y</c>, <c>z</c> and <c>w</c> of <paramref name="_Vector4"/>.</returns>
        public static Quaternion ToQuaternion(this Vector4 _Vector4)
        {
            return new Quaternion(_Vector4.x, _Vector4.y, _Vector4.z, _Vector4.w);
        }
        #endregion
    }
}
