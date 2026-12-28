using System.Collections.Generic;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Compares in reverse order of <see cref="Comparer{T}.Default"/>; <c>null</c> sorts last. One cached instance per <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The type to compare.</typeparam>
    internal sealed class DescendingComparer<T> : IComparer<T>
    {
        #region Fields
        /// <summary>
        /// The shared instance.
        /// </summary>
        internal static readonly DescendingComparer<T> Instance = new();
        #endregion

        #region Methods
        /// <inheritdoc/>
        public int Compare(T _First, T _Second)
        {
            return Comparer<T>.Default.Compare(_Second, _First);
        }
        #endregion
    }
}
