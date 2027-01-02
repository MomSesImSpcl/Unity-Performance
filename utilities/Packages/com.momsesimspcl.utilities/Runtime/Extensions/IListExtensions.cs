#nullable enable
using System;
using System.Buffers;
using System.Collections.Generic;
using Random = Unity.Mathematics.Random;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="IList{T}"/>, which also cover arrays and <see cref="List{T}"/>. <br/>
    /// <i>Methods that add, remove or move elements need a list that can change its size, so they throw on arrays.</i> <br/>
    /// <i>The random helpers without a <see cref="Random"/> parameter use <see cref="SharedRandom"/> and are main-thread only.</i>
    /// </summary>
    // ReSharper disable once InconsistentNaming
    public static class IListExtensions
    {
        #region Methods
        /// <summary>
        /// Returns a random element, using <see cref="SharedRandom"/>.
        /// </summary>
        /// <param name="_IList">The list to pick from.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>A random element of <paramref name="_IList"/>.</returns>
        /// <exception cref="InvalidOperationException">When <paramref name="_IList"/> is empty.</exception>
        public static T GetRandom<T>(this IList<T> _IList)
        {
            return _IList.GetRandom(ref SharedRandom.Instance);
        }

        /// <summary>
        /// Returns a random element.
        /// </summary>
        /// <param name="_IList">The list to pick from.</param>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>A random element of <paramref name="_IList"/>.</returns>
        /// <exception cref="InvalidOperationException">When <paramref name="_IList"/> is empty.</exception>
        public static T GetRandom<T>(this IList<T> _IList, ref Random _Random)
        {
            ThrowIfEmpty(_IList.Count);
            return _IList[_Random.NextInt(_IList.Count)];
        }

        /// <summary>
        /// Fills <paramref name="_Destination"/> with random elements, using <see cref="SharedRandom"/>. <br/>
        /// <i>The list itself is not changed.</i>
        /// </summary>
        /// <param name="_IList">The list to pick from.</param>
        /// <param name="_Destination">Receives one random element per slot.</param>
        /// <param name="_AllowDuplicates">True to allow the same element more than once, false to pick each element at most once.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <exception cref="InvalidOperationException">When <paramref name="_IList"/> is empty, or has fewer elements than <paramref name="_Destination"/> and <paramref name="_AllowDuplicates"/> is false.</exception>
        public static void GetRandom<T>(this IList<T> _IList, Span<T> _Destination, bool _AllowDuplicates)
        {
            _IList.GetRandom(_Destination, _AllowDuplicates, ref SharedRandom.Instance);
        }

        /// <summary>
        /// Fills <paramref name="_Destination"/> with random elements. <br/>
        /// <i>The list itself is not changed. Without duplicates this is a partial Fisher-Yates shuffle over a pooled index array: O(list count) time, no allocation.</i>
        /// </summary>
        /// <param name="_IList">The list to pick from.</param>
        /// <param name="_Destination">Receives one random element per slot.</param>
        /// <param name="_AllowDuplicates">True to allow the same element more than once, false to pick each element at most once.</param>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <exception cref="InvalidOperationException">When <paramref name="_IList"/> is empty, or has fewer elements than <paramref name="_Destination"/> and <paramref name="_AllowDuplicates"/> is false.</exception>
        public static void GetRandom<T>(this IList<T> _IList, Span<T> _Destination, bool _AllowDuplicates, ref Random _Random)
        {
            if (_Destination.IsEmpty)
            {
                return;
            }

            ThrowIfEmpty(_IList.Count);

            if (_AllowDuplicates)
            {
                for (var _i = 0; _i < _Destination.Length; _i++)
                {
                    _Destination[_i] = _IList[_Random.NextInt(_IList.Count)];
                }

                return;
            }

            if (_IList.Count < _Destination.Length)
            {
                throw new InvalidOperationException($"The list has {_IList.Count} elements, {_Destination.Length} unique ones were requested.");
            }

            PickUnique(_IList, _Destination, ref _Random);
        }

        /// <summary>
        /// Picks between <c>1</c> and <paramref name="_Destination"/>.Length unique random elements (never more than the list has), using <see cref="SharedRandom"/>.
        /// </summary>
        /// <param name="_IList">The list to pick from.</param>
        /// <param name="_Destination">Receives the picked elements at its start; its length is the most to pick.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>How many elements were picked; <c>0</c> when the list or <paramref name="_Destination"/> is empty.</returns>
        public static int GetRandomAmount<T>(this IList<T> _IList, Span<T> _Destination)
        {
            return _IList.GetRandomAmount(_Destination, ref SharedRandom.Instance);
        }

        /// <summary>
        /// Picks between <c>1</c> and <paramref name="_Destination"/>.Length unique random elements (never more than the list has); both ends are included.
        /// </summary>
        /// <param name="_IList">The list to pick from.</param>
        /// <param name="_Destination">Receives the picked elements at its start; its length is the most to pick.</param>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>How many elements were picked; <c>0</c> when the list or <paramref name="_Destination"/> is empty.</returns>
        public static int GetRandomAmount<T>(this IList<T> _IList, Span<T> _Destination, ref Random _Random)
        {
            var _max = System.Math.Min(_IList.Count, _Destination.Length);

            if (_max == 0)
            {
                return 0;
            }

            var _amount = _Random.NextInt(1, _max + 1);
            PickUnique(_IList, _Destination[.._amount], ref _Random);

            return _amount;
        }

        /// <summary>
        /// Moves the element at <paramref name="_OldIndex"/> to <paramref name="_NewIndex"/>. <br/>
        /// <i><paramref name="_NewIndex"/> is the position after the element was removed. O(n) for <see cref="List{T}"/>.</i>
        /// </summary>
        /// <param name="_IList">The list to change.</param>
        /// <param name="_OldIndex">The current index of the element.</param>
        /// <param name="_NewIndex">The index the element ends up at.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <exception cref="ArgumentOutOfRangeException">When an index is outside the list; the list is unchanged then.</exception>
        public static void Move<T>(this IList<T> _IList, int _OldIndex, int _NewIndex)
        {
            if ((uint)_NewIndex >= (uint)_IList.Count) throw new ArgumentOutOfRangeException(nameof(_NewIndex), _NewIndex, $"Must be in [0, {_IList.Count}).");

            var _item = _IList[_OldIndex];
            _IList.RemoveAt(_OldIndex);
            _IList.Insert(_NewIndex, _item);
        }

        /// <summary>
        /// Moves the first occurrence of <paramref name="_Item"/> to <paramref name="_NewIndex"/>. <br/>
        /// <i><paramref name="_NewIndex"/> is the position after the element was removed. O(n) for <see cref="List{T}"/>.</i>
        /// </summary>
        /// <param name="_IList">The list to change.</param>
        /// <param name="_Item">The element to move.</param>
        /// <param name="_NewIndex">The index the element ends up at.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>True if the element was found and moved, false otherwise (the list is unchanged).</returns>
        public static bool Move<T>(this IList<T> _IList, T _Item, int _NewIndex)
        {
            var _index = _IList.IndexOf(_Item);

            if (_index == -1)
            {
                return false;
            }

            _IList.Move(_index, _NewIndex);
            return true;
        }

        /// <summary>
        /// Removes and returns the last element. O(1) for <see cref="List{T}"/>.
        /// </summary>
        /// <param name="_IList">The list to change.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>The removed element.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_IList"/> is empty.</exception>
        public static T Pop<T>(this IList<T> _IList)
        {
            var _lastIndex = _IList.Count - 1;
            var _element = _IList[_lastIndex];
            _IList.RemoveAt(_lastIndex);

            return _element;
        }

        /// <summary>
        /// Removes and returns the first element. <br/>
        /// <b>O(n) for <see cref="List{T}"/>: every other element shifts. Use a <see cref="Queue{T}"/> for queue behaviour.</b>
        /// </summary>
        /// <param name="_IList">The list to change.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>The removed element.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_IList"/> is empty.</exception>
        public static T RemoveFirst<T>(this IList<T> _IList)
        {
            var _element = _IList[0];
            _IList.RemoveAt(0);

            return _element;
        }

        /// <summary>
        /// Removes the first element that matches <paramref name="_Match"/>.
        /// </summary>
        /// <param name="_IList">The list to change.</param>
        /// <param name="_Match">Returns true for the element to remove.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>True if an element was removed, false otherwise.</returns>
        public static bool RemoveFirst<T>(this IList<T> _IList, Predicate<T> _Match)
        {
            for (var _i = 0; _i < _IList.Count; _i++)
            {
                if (_Match(_IList[_i]))
                {
                    _IList.RemoveAt(_i);
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Shuffles the list in place with Fisher-Yates, using <see cref="SharedRandom"/>.
        /// </summary>
        /// <param name="_IList">The list to shuffle.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns><paramref name="_IList"/>.</returns>
        public static IList<T> Shuffle<T>(this IList<T> _IList)
        {
            return _IList.Shuffle(ref SharedRandom.Instance);
        }

        /// <summary>
        /// Shuffles the list in place with Fisher-Yates.
        /// </summary>
        /// <param name="_IList">The list to shuffle.</param>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns><paramref name="_IList"/>.</returns>
        public static IList<T> Shuffle<T>(this IList<T> _IList, ref Random _Random)
        {
            for (var _i = _IList.Count - 1; _i > 0; _i--)
            {
                var _j = _Random.NextInt(_i + 1);
                (_IList[_i], _IList[_j]) = (_IList[_j], _IList[_i]);
            }

            return _IList;
        }

        /// <summary>
        /// Removes the element at <paramref name="_Index"/> in O(1) by moving the last element into its place. <br/>
        /// <i>Changes the order of the list.</i>
        /// </summary>
        /// <param name="_IList">The list to change.</param>
        /// <param name="_Index">The index of the element to remove.</param>
        /// <typeparam name="T">The element type.</typeparam>
        public static void SwapAndPop<T>(this IList<T> _IList, int _Index)
        {
            var _lastIndex = _IList.Count - 1;
            _IList[_Index] = _IList[_lastIndex];
            _IList.RemoveAt(_lastIndex);
        }

        /// <summary>
        /// Gets the element at <paramref name="_Index"/> when the index is inside the list.
        /// </summary>
        /// <param name="_IList">The list to read.</param>
        /// <param name="_Index">The index to read; negative indices are outside.</param>
        /// <param name="_Element">The element, or <c>default</c> when the index is outside.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>True if <paramref name="_Index"/> is inside the list (even when the element is <c>null</c>), false otherwise.</returns>
        public static bool TryGet<T>(this IList<T> _IList, int _Index, out T? _Element)
        {
            if ((uint)_Index < (uint)_IList.Count)
            {
                _Element = _IList[_Index];
                return true;
            }

            _Element = default;
            return false;
        }

        /// <summary>
        /// Removes and returns the first element, if there is one. <br/>
        /// <b>O(n) for <see cref="List{T}"/>: every other element shifts.</b>
        /// </summary>
        /// <param name="_IList">The list to change.</param>
        /// <param name="_Element">The removed element, or <c>default</c> when the list is empty.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>True if an element was removed, false otherwise.</returns>
        public static bool TryRemoveFirst<T>(this IList<T> _IList, out T? _Element)
        {
            if (_IList.Count > 0)
            {
                _Element = _IList.RemoveFirst();
                return true;
            }

            _Element = default;
            return false;
        }

        /// <summary>
        /// Fills <paramref name="_Destination"/> with unique elements by a partial Fisher-Yates shuffle over a pooled index array.
        /// </summary>
        /// <param name="_IList">The list to pick from; must have at least <paramref name="_Destination"/>.Length elements.</param>
        /// <param name="_Destination">Receives the picked elements.</param>
        /// <param name="_Random">The <see cref="Random"/> to draw from.</param>
        /// <typeparam name="T">The element type.</typeparam>
        private static void PickUnique<T>(IList<T> _IList, Span<T> _Destination, ref Random _Random)
        {
            var _count = _IList.Count;
            var _indices = ArrayPool<int>.Shared.Rent(_count);

            for (var _i = 0; _i < _count; _i++)
            {
                _indices[_i] = _i;
            }

            for (var _i = 0; _i < _Destination.Length; _i++)
            {
                var _j = _Random.NextInt(_i, _count);
                (_indices[_i], _indices[_j]) = (_indices[_j], _indices[_i]);
                _Destination[_i] = _IList[_indices[_i]];
            }

            ArrayPool<int>.Shared.Return(_indices);
        }

        /// <summary>
        /// Throws when there is nothing to pick from.
        /// </summary>
        /// <param name="_Count">The number of elements.</param>
        /// <exception cref="InvalidOperationException">When <paramref name="_Count"/> is <c>0</c>.</exception>
        internal static void ThrowIfEmpty(int _Count)
        {
            if (_Count == 0)
            {
                throw new InvalidOperationException("The collection is empty.");
            }
        }
        #endregion
    }
}
