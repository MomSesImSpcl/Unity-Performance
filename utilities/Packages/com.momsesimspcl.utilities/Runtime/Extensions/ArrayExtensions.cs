#nullable enable
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for arrays. <br/>
    /// <i>Arrays also get the <see cref="IListExtensions"/> and <see cref="IEnumerableExtensions"/> methods.</i>
    /// </summary>
    public static class ArrayExtensions
    {
        #region Methods
        /// <summary>
        /// Fills every slot with a new value from <paramref name="_Factory"/>.
        /// </summary>
        /// <param name="_Array">The array to fill.</param>
        /// <param name="_Factory">Called once per slot.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns><paramref name="_Array"/>.</returns>
        public static T[] Populate<T>(this T[] _Array, Func<T> _Factory)
        {
            for (var _i = 0; _i < _Array.Length; _i++)
            {
                _Array[_i] = _Factory();
            }

            return _Array;
        }

        /// <summary>
        /// Sorts the array in place by a key, smallest first. <br/>
        /// <i>Each key is computed once into a pooled array, then <see cref="Array.Sort{TKey,TValue}(TKey[], TValue[], int, int, IComparer{TKey})"/> sorts both. Not stable.</i>
        /// </summary>
        /// <param name="_Array">The array to sort.</param>
        /// <param name="_Key">Returns the key to sort by.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <typeparam name="K">The key type.</typeparam>
        /// <returns><paramref name="_Array"/>.</returns>
        public static T[] SortAscending<T, K>(this T[] _Array, Func<T, K> _Key) where K : IComparable<K>
        {
            return _Array.SortAscending(_Key, 0, _Array.Length);
        }

        /// <summary>
        /// Sorts a range of the array in place by a key, smallest first. <br/>
        /// <i>Each key is computed once into a pooled array. Not stable.</i>
        /// </summary>
        /// <param name="_Array">The array to sort.</param>
        /// <param name="_Key">Returns the key to sort by.</param>
        /// <param name="_StartIndex">The first index of the range.</param>
        /// <param name="_Length">The number of elements in the range.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <typeparam name="K">The key type.</typeparam>
        /// <returns><paramref name="_Array"/>.</returns>
        public static T[] SortAscending<T, K>(this T[] _Array, Func<T, K> _Key, int _StartIndex, int _Length) where K : IComparable<K>
        {
            SortByKey(_Array, _StartIndex, _Length, _Key, Comparer<K>.Default);
            return _Array;
        }

        /// <summary>
        /// Sorts the array in place, largest first, by <see cref="Comparer{T}.Default"/>; <c>null</c> sorts last.
        /// </summary>
        /// <param name="_Array">The array to sort.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns><paramref name="_Array"/>.</returns>
        public static T[] SortDescending<T>(this T[] _Array)
        {
            Array.Sort(_Array, DescendingComparer<T>.Instance);
            return _Array;
        }

        /// <summary>
        /// Sorts a range of the array in place, largest first, by <see cref="Comparer{T}.Default"/>; <c>null</c> sorts last.
        /// </summary>
        /// <param name="_Array">The array to sort.</param>
        /// <param name="_StartIndex">The first index of the range.</param>
        /// <param name="_Length">The number of elements in the range.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns><paramref name="_Array"/>.</returns>
        public static T[] SortDescending<T>(this T[] _Array, int _StartIndex, int _Length)
        {
            Array.Sort(_Array, _StartIndex, _Length, DescendingComparer<T>.Instance);
            return _Array;
        }

        /// <summary>
        /// Sorts the array in place by a key, largest first. <br/>
        /// <i>Each key is computed once into a pooled array. Not stable.</i>
        /// </summary>
        /// <param name="_Array">The array to sort.</param>
        /// <param name="_Key">Returns the key to sort by.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <typeparam name="K">The key type.</typeparam>
        /// <returns><paramref name="_Array"/>.</returns>
        public static T[] SortDescending<T, K>(this T[] _Array, Func<T, K> _Key) where K : IComparable<K>
        {
            return _Array.SortDescending(_Key, 0, _Array.Length);
        }

        /// <summary>
        /// Sorts a range of the array in place by a key, largest first. <br/>
        /// <i>Each key is computed once into a pooled array. Not stable.</i>
        /// </summary>
        /// <param name="_Array">The array to sort.</param>
        /// <param name="_Key">Returns the key to sort by.</param>
        /// <param name="_StartIndex">The first index of the range.</param>
        /// <param name="_Length">The number of elements in the range.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <typeparam name="K">The key type.</typeparam>
        /// <returns><paramref name="_Array"/>.</returns>
        public static T[] SortDescending<T, K>(this T[] _Array, Func<T, K> _Key, int _StartIndex, int _Length) where K : IComparable<K>
        {
            SortByKey(_Array, _StartIndex, _Length, _Key, DescendingComparer<K>.Instance);
            return _Array;
        }

        /// <summary>
        /// Gets the element at <paramref name="_Index"/> when the index is inside the array.
        /// </summary>
        /// <param name="_Array">The array to read.</param>
        /// <param name="_Index">The index to read; negative indices are outside.</param>
        /// <param name="_Element">The element, or <c>default</c> when the index is outside.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>True if <paramref name="_Index"/> is inside the array (even when the element is <c>null</c>), false otherwise.</returns>
        public static bool TryGet<T>(this T[] _Array, int _Index, out T? _Element)
        {
            if ((uint)_Index < (uint)_Array.Length)
            {
                _Element = _Array[_Index];
                return true;
            }

            _Element = default;
            return false;
        }

        /// <summary>
        /// Sorts a range of <paramref name="_Array"/> by keys computed once into a pooled array.
        /// </summary>
        /// <param name="_Array">The array to sort.</param>
        /// <param name="_StartIndex">The first index of the range.</param>
        /// <param name="_Length">The number of elements in the range.</param>
        /// <param name="_Key">Returns the key to sort by.</param>
        /// <param name="_Comparer">Compares the keys.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <typeparam name="K">The key type.</typeparam>
        internal static void SortByKey<T, K>(T[] _Array, int _StartIndex, int _Length, Func<T, K> _Key, IComparer<K> _Comparer)
        {
            var _end = _StartIndex + _Length;
            var _keys = ArrayPool<K>.Shared.Rent(_end);

            for (var _i = _StartIndex; _i < _end; _i++)
            {
                _keys[_i] = _Key(_Array[_i]);
            }

            Array.Sort(_keys, _Array, _StartIndex, _Length, _Comparer);
            ArrayPool<K>.Shared.Return(_keys, RuntimeHelpers.IsReferenceOrContainsReferences<K>());
        }
        #endregion
    }
}
