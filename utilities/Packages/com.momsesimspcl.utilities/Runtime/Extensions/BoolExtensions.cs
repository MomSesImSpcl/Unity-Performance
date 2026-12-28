namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="bool"/>.
    /// </summary>
    public static class BoolExtensions
    {
        #region Methods
        /// <summary>
        /// Converts this <see cref="bool"/> to a <see cref="byte"/>.
        /// </summary>
        /// <param name="_Bool">The <see cref="bool"/> to convert.</param>
        /// <returns><c>1</c> if <paramref name="_Bool"/> is <c>true</c>, <c>0</c> otherwise.</returns>
        public static byte AsByte(this bool _Bool)
        {
            return (byte)(_Bool ? 1 : 0);
        }

        /// <summary>
        /// Converts this <see cref="bool"/> to an <see cref="int"/>.
        /// </summary>
        /// <param name="_Bool">The <see cref="bool"/> to convert.</param>
        /// <returns><c>1</c> if <paramref name="_Bool"/> is <c>true</c>, <c>0</c> otherwise.</returns>
        public static int AsInt(this bool _Bool)
        {
            return _Bool ? 1 : 0;
        }

        /// <summary>
        /// Converts this <see cref="bool"/> to a sign that can be multiplied with a value.
        /// </summary>
        /// <param name="_Bool">The <see cref="bool"/> to convert.</param>
        /// <returns><c>1</c> if <paramref name="_Bool"/> is <c>true</c>, <c>-1</c> otherwise.</returns>
        public static int ToSign(this bool _Bool)
        {
            return _Bool ? 1 : -1;
        }
        #endregion
    }
}
