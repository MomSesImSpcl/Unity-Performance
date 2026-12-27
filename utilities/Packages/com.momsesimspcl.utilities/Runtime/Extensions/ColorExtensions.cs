using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="Color"/>.
    /// </summary>
    public static class ColorExtensions
    {
        #region Methods
        /// <summary>
        /// Returns this <see cref="Color"/> with a different alpha.
        /// </summary>
        /// <param name="_Color">The <see cref="Color"/> to copy.</param>
        /// <param name="_Alpha">The new <see cref="Color.a"/>, usually <c>0</c> to <c>1</c>.</param>
        /// <returns>A copy of <paramref name="_Color"/> with <see cref="Color.a"/> set to <paramref name="_Alpha"/>.</returns>
        public static Color WithAlpha(this Color _Color, float _Alpha)
        {
            _Color.a = _Alpha;
            return _Color;
        }
        #endregion
    }
}
