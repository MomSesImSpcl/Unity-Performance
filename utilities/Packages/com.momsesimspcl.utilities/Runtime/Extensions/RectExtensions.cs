using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="Rect"/>.
    /// </summary>
    public static class RectExtensions
    {
        #region Methods
        /// <summary>
        /// Returns half the size of this <see cref="Rect"/>, like <see cref="Bounds.extents"/>.
        /// </summary>
        /// <param name="_Rect">The <see cref="Rect"/> to get the extents of.</param>
        /// <returns>Half of <see cref="Rect.size"/>.</returns>
        public static Vector2 Extents(this Rect _Rect)
        {
            return _Rect.size * .5f;
        }
        #endregion
    }
}
