using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="List{T}"/>.
    /// </summary>
    public static class ListExtensions
    {
        #region Methods
        /// <summary>
        /// Sorts the list in place by a key, smallest first. <br/>
        /// <i>Each key is computed once; the list is sorted through a pooled copy. Not stable.</i>
        /// </summary>
        /// <param name="_List">The list to sort.</param>
        /// <param name="_Key">Returns the key to sort by.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <typeparam name="K">The key type.</typeparam>
        /// <returns><paramref name="_List"/>.</returns>
        public static List<T> SortAscending<T, K>(this List<T> _List, Func<T, K> _Key) where K : IComparable<K>
        {
            SortByKey(_List, _Key, Comparer<K>.Default);
            return _List;
        }

        /// <summary>
        /// Sorts the list in place, largest first, by <see cref="Comparer{T}.Default"/>; <c>null</c> sorts last.
        /// </summary>
        /// <param name="_List">The list to sort.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns><paramref name="_List"/>.</returns>
        public static List<T> SortDescending<T>(this List<T> _List)
        {
            _List.Sort(DescendingComparer<T>.Instance);
            return _List;
        }

        /// <summary>
        /// Sorts the list in place by a key, largest first. <br/>
        /// <i>Each key is computed once; the list is sorted through a pooled copy. Not stable.</i>
        /// </summary>
        /// <param name="_List">The list to sort.</param>
        /// <param name="_Key">Returns the key to sort by.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <typeparam name="K">The key type.</typeparam>
        /// <returns><paramref name="_List"/>.</returns>
        public static List<T> SortDescending<T, K>(this List<T> _List, Func<T, K> _Key) where K : IComparable<K>
        {
            SortByKey(_List, _Key, DescendingComparer<K>.Instance);
            return _List;
        }

        /// <summary>
        /// Copies the list into a pooled array, sorts it by key and copies it back.
        /// </summary>
        /// <param name="_List">The list to sort.</param>
        /// <param name="_Key">Returns the key to sort by.</param>
        /// <param name="_Comparer">Compares the keys.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <typeparam name="K">The key type.</typeparam>
        private static void SortByKey<T, K>(List<T> _List, Func<T, K> _Key, IComparer<K> _Comparer)
        {
            var _count = _List.Count;
            var _items = ArrayPool<T>.Shared.Rent(_count);
            _List.CopyTo(_items);
            ArrayExtensions.SortByKey(_items, 0, _count, _Key, _Comparer);

            for (var _i = 0; _i < _count; _i++)
            {
                _List[_i] = _items[_i];
            }

            ArrayPool<T>.Shared.Return(_items, RuntimeHelpers.IsReferenceOrContainsReferences<T>());
        }
        #endregion
    }
}
