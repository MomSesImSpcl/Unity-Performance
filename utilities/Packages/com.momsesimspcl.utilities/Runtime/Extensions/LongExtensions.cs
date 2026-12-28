namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="long"/>.
    /// </summary>
    public static class LongExtensions
    {
        #region Methods
        /// <summary>
        /// Lets <c>foreach</c> iterate over this <see cref="long"/>: <c>foreach (var i in 5L)</c> yields <c>0</c> to <c>4</c>. <br/>
        /// <i>Yields nothing for <c>0</c> or a negative value.</i>
        /// </summary>
        /// <param name="_End">The end value, exclusive.</param>
        /// <returns>A <see cref="LongEnumerator"/> over <c>0</c> to <paramref name="_End"/> <c>- 1</c>.</returns>
        public static LongEnumerator GetEnumerator(this long _End)
        {
            return new LongEnumerator(0, _End);
        }
        #endregion
    }
}
