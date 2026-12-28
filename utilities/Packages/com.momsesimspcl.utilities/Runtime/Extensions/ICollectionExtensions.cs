using System;
using System.Collections.Generic;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="ICollection{T}"/>.
    /// </summary>
    // ReSharper disable once InconsistentNaming
    public static class ICollectionExtensions
    {
        #region Methods
        /// <summary>
        /// Adds <paramref name="_Count"/> new elements from <paramref name="_Factory"/>.
        /// </summary>
        /// <param name="_ICollection">The collection to add to.</param>
        /// <param name="_Count">How many elements to add.</param>
        /// <param name="_Factory">Called once per element.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns><paramref name="_ICollection"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Count"/> is negative.</exception>
        public static ICollection<T> Populate<T>(this ICollection<T> _ICollection, int _Count, Func<T> _Factory)
        {
            if (_Count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(_Count), _Count, "The count must not be negative.");
            }

            for (var _i = 0; _i < _Count; _i++)
            {
                _ICollection.Add(_Factory());
            }

            return _ICollection;
        }
        #endregion
    }
}
