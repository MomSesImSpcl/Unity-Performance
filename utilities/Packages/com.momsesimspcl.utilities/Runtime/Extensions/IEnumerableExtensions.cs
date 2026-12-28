#nullable enable
using System;
using System.Buffers;
using System.Collections.Generic;
using UnityEngine.Pool;
using Random = Unity.Mathematics.Random;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="IEnumerable{T}"/>. <br/>
    /// <i>An <see cref="IEnumerable{T}"/> receiver boxes the enumerator of a struct-enumerable collection (one allocation per call). The random helpers without a <see cref="Random"/> parameter use <see cref="SharedRandom"/> and are main-thread only.</i>
    /// </summary>
    // ReSharper disable once InconsistentNaming
    public static class IEnumerableExtensions
    {
        #region Methods
        /// <summary>
        /// Returns the elements at the given positions, in the order of <paramref name="_Indices"/>; an index may appear more than once.
        /// </summary>
        /// <param name="_IEnumerable">The sequence to read.</param>
        /// <param name="_Indices">The zero-based positions to return.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>One element per index.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When an index is negative or past the end.</exception>
        public static T[] ElementsAt<T>(this IEnumerable<T> _IEnumerable, params int[] _Indices)
        {
            if (_IEnumerable is IList<T> _list)
            {
                return ElementsAt(_list, _Indices);
            }

            using (ListPool<T>.Get(out var _buffer))
            {
                _buffer.AddRange(_IEnumerable);
                return ElementsAt(_buffer, _Indices);
            }
        }

        /// <summary>
        /// Returns the elements of <paramref name="_IList"/> at the given positions.
        /// </summary>
        /// <param name="_IList">The list to read.</param>
        /// <param name="_Indices">The zero-based positions to return.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>One element per index.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When an index is negative or past the end.</exception>
        private static T[] ElementsAt<T>(IList<T> _IList, int[] _Indices)
        {
            var _elements = new T[_Indices.Length];

            for (var _i = 0; _i < _Indices.Length; _i++)
            {
                if ((uint)_Indices[_i] >= (uint)_IList.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(_Indices), _Indices[_i], $"The sequence has {_IList.Count} elements.");
                }

                _elements[_i] = _IList[_Indices[_i]];
            }

            return _elements;
        }

        /// <summary>
        /// Lazily returns every element that isn't equal to <paramref name="_Match"/>, by <see cref="EqualityComparer{T}.Default"/>.
        /// </summary>
        /// <param name="_IEnumerable">The sequence to filter.</param>
        /// <param name="_Match">The value to leave out.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>The elements not equal to <paramref name="_Match"/>.</returns>
        public static IEnumerable<T> Exclude<T>(this IEnumerable<T> _IEnumerable, T _Match)
        {
            foreach (var _element in _IEnumerable)
            {
                if (!EqualityComparer<T>.Default.Equals(_element, _Match))
                {
                    yield return _element;
                }
            }
        }

        /// <summary>
        /// Returns the position of the first element that matches <paramref name="_Match"/>. <br/>
        /// <i><see cref="List{T}.FindIndex(Predicate{T})"/> and <see cref="Array.FindIndex{T}(T[], Predicate{T})"/> avoid the enumerator.</i>
        /// </summary>
        /// <param name="_IEnumerable">The sequence to search.</param>
        /// <param name="_Match">Returns true for the element to find.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>The zero-based position, or <c>-1</c> when nothing matches.</returns>
        public static int FindIndex<T>(this IEnumerable<T> _IEnumerable, Predicate<T> _Match)
        {
            var _index = 0;

            foreach (var _element in _IEnumerable)
            {
                if (_Match(_element))
                {
                    return _index;
                }

                _index++;
            }

            return -1;
        }

        /// <summary>
        /// Returns the position of the first element that matches <paramref name="_Match"/>, passing <paramref name="_Item"/> along, so a static lambda needs no closure.
        /// </summary>
        /// <param name="_IEnumerable">The sequence to search.</param>
        /// <param name="_Item">Passed to <paramref name="_Match"/> with every element.</param>
        /// <param name="_Match">Returns true for the element to find.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <typeparam name="U">The type of <paramref name="_Item"/>.</typeparam>
        /// <returns>The zero-based position, or <c>-1</c> when nothing matches.</returns>
        public static int FindIndex<T, U>(this IEnumerable<T> _IEnumerable, U _Item, Func<T, U, bool> _Match)
        {
            var _index = 0;

            foreach (var _element in _IEnumerable)
            {
                if (_Match(_element, _Item))
                {
                    return _index;
                }

                _index++;
            }

            return -1;
        }

        /// <summary>
        /// Returns the first element that matches <paramref name="_Match"/>, or <paramref name="_DefaultValue"/>.
        /// </summary>
        /// <param name="_IEnumerable">The sequence to search.</param>
        /// <param name="_Match">Returns true for the element to find.</param>
        /// <param name="_DefaultValue">Returned when nothing matches.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>The first matching element, or <paramref name="_DefaultValue"/>.</returns>
        public static T? FirstOrDefault<T>(this IEnumerable<T> _IEnumerable, Predicate<T> _Match, T? _DefaultValue)
        {
            foreach (var _element in _IEnumerable)
            {
                if (_Match(_element))
                {
                    return _element;
                }
            }

            return _DefaultValue;
        }

        /// <summary>
        /// Calls <paramref name="_Action"/> for every element. <br/>
        /// <i>For a <see cref="List{T}"/>, its own <see cref="List{T}.ForEach"/> is used instead.</i>
        /// </summary>
        /// <param name="_IEnumerable">The sequence to walk.</param>
        /// <param name="_Action">Called with every element.</param>
        /// <typeparam name="T">The element type.</typeparam>
        public static void ForEach<T>(this IEnumerable<T> _IEnumerable, Action<T> _Action)
        {
            foreach (var _element in _IEnumerable)
            {
                _Action(_element);
            }
        }

        /// <summary>
        /// Calls <paramref name="_Action"/> for every element with its zero-based position.
        /// </summary>
        /// <param name="_IEnumerable">The sequence to walk.</param>
        /// <param name="_Action">Called with every element and its position.</param>
        /// <typeparam name="T">The element type.</typeparam>
        public static void ForEachWithIndex<T>(this IEnumerable<T> _IEnumerable, Action<T, int> _Action)
        {
            var _index = 0;

            foreach (var _element in _IEnumerable)
            {
                _Action(_element, _index++);
            }
        }

        /// <summary>
        /// Returns a random element, using <see cref="SharedRandom"/>.
        /// </summary>
        /// <param name="_IEnumerable">The sequence to pick from.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>A random element.</returns>
        /// <exception cref="InvalidOperationException">When the sequence is empty.</exception>
        public static T GetRandom<T>(this IEnumerable<T> _IEnumerable)
        {
            return _IEnumerable.GetRandom(ref SharedRandom.Instance);
        }

        /// <summary>
        /// Returns a random element. <br/>
        /// <i>An <see cref="IList{T}"/> is indexed directly; any other sequence is walked once with reservoir sampling (no copy).</i>
        /// </summary>
        /// <param name="_IEnumerable">The sequence to pick from.</param>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>A random element.</returns>
        /// <exception cref="InvalidOperationException">When the sequence is empty.</exception>
        public static T GetRandom<T>(this IEnumerable<T> _IEnumerable, ref Random _Random)
        {
            if (_IEnumerable is IList<T> _list)
            {
                return _list.GetRandom(ref _Random);
            }

            var _count = 0;
            var _picked = default(T);

            foreach (var _element in _IEnumerable)
            {
                if (_Random.NextInt(++_count) == 0)
                {
                    _picked = _element;
                }
            }

            IListExtensions.ThrowIfEmpty(_count);
            return _picked!;
        }

        /// <summary>
        /// Fills <paramref name="_Destination"/> with random elements, using <see cref="SharedRandom"/>. See <see cref="IListExtensions.GetRandom{T}(IList{T}, Span{T}, bool, ref Random)"/>.
        /// </summary>
        /// <param name="_IEnumerable">The sequence to pick from.</param>
        /// <param name="_Destination">Receives one random element per slot.</param>
        /// <param name="_AllowDuplicates">True to allow the same element more than once, false to pick each element at most once.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <exception cref="InvalidOperationException">When the sequence is empty, or has fewer elements than <paramref name="_Destination"/> and <paramref name="_AllowDuplicates"/> is false.</exception>
        public static void GetRandom<T>(this IEnumerable<T> _IEnumerable, Span<T> _Destination, bool _AllowDuplicates)
        {
            _IEnumerable.GetRandom(_Destination, _AllowDuplicates, ref SharedRandom.Instance);
        }

        /// <summary>
        /// Fills <paramref name="_Destination"/> with random elements. See <see cref="IListExtensions.GetRandom{T}(IList{T}, Span{T}, bool, ref Random)"/>. <br/>
        /// <i>A sequence that isn't an <see cref="IList{T}"/> is copied into a pooled list first.</i>
        /// </summary>
        /// <param name="_IEnumerable">The sequence to pick from.</param>
        /// <param name="_Destination">Receives one random element per slot.</param>
        /// <param name="_AllowDuplicates">True to allow the same element more than once, false to pick each element at most once.</param>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <exception cref="InvalidOperationException">When the sequence is empty, or has fewer elements than <paramref name="_Destination"/> and <paramref name="_AllowDuplicates"/> is false.</exception>
        public static void GetRandom<T>(this IEnumerable<T> _IEnumerable, Span<T> _Destination, bool _AllowDuplicates, ref Random _Random)
        {
            if (_IEnumerable is IList<T> _list)
            {
                _list.GetRandom(_Destination, _AllowDuplicates, ref _Random);
                return;
            }

            using (ListPool<T>.Get(out var _buffer))
            {
                _buffer.AddRange(_IEnumerable);
                _buffer.GetRandom(_Destination, _AllowDuplicates, ref _Random);
            }
        }

        /// <summary>
        /// Picks between <c>1</c> and <paramref name="_Destination"/>.Length unique random elements, using <see cref="SharedRandom"/>. See <see cref="IListExtensions.GetRandomAmount{T}(IList{T}, Span{T}, ref Random)"/>.
        /// </summary>
        /// <param name="_IEnumerable">The sequence to pick from.</param>
        /// <param name="_Destination">Receives the picked elements at its start; its length is the most to pick.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>How many elements were picked; <c>0</c> when the sequence or <paramref name="_Destination"/> is empty.</returns>
        public static int GetRandomAmount<T>(this IEnumerable<T> _IEnumerable, Span<T> _Destination)
        {
            return _IEnumerable.GetRandomAmount(_Destination, ref SharedRandom.Instance);
        }

        /// <summary>
        /// Picks between <c>1</c> and <paramref name="_Destination"/>.Length unique random elements. See <see cref="IListExtensions.GetRandomAmount{T}(IList{T}, Span{T}, ref Random)"/>. <br/>
        /// <i>A sequence that isn't an <see cref="IList{T}"/> is copied into a pooled list first.</i>
        /// </summary>
        /// <param name="_IEnumerable">The sequence to pick from.</param>
        /// <param name="_Destination">Receives the picked elements at its start; its length is the most to pick.</param>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>How many elements were picked; <c>0</c> when the sequence or <paramref name="_Destination"/> is empty.</returns>
        public static int GetRandomAmount<T>(this IEnumerable<T> _IEnumerable, Span<T> _Destination, ref Random _Random)
        {
            if (_IEnumerable is IList<T> _list)
            {
                return _list.GetRandomAmount(_Destination, ref _Random);
            }

            using (ListPool<T>.Get(out var _buffer))
            {
                _buffer.AddRange(_IEnumerable);
                return _buffer.GetRandomAmount(_Destination, ref _Random);
            }
        }

        /// <summary>
        /// Fills <paramref name="_Destination"/> with random elements, each picked with a probability proportional to its weight, using <see cref="SharedRandom"/>.
        /// </summary>
        /// <param name="_IEnumerable">The sequence to pick from.</param>
        /// <param name="_Key">Returns the key under which an element's weight is stored.</param>
        /// <param name="_Weights">The weight per key; elements whose key is missing or has weight <c>0</c> are never picked.</param>
        /// <param name="_Destination">Receives one random element per slot.</param>
        /// <param name="_AllowDuplicates">True to allow the same element more than once, false to pick each element at most once.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <typeparam name="K">The key type.</typeparam>
        /// <exception cref="InvalidOperationException">When no element has a positive weight, or too few do and <paramref name="_AllowDuplicates"/> is false.</exception>
        public static void GetWeightedRandom<T, K>(this IEnumerable<T> _IEnumerable, Func<T, K> _Key, IDictionary<K, uint> _Weights, Span<T> _Destination, bool _AllowDuplicates)
        {
            _IEnumerable.GetWeightedRandom(_Key, _Weights, _Destination, _AllowDuplicates, ref SharedRandom.Instance);
        }

        /// <summary>
        /// Fills <paramref name="_Destination"/> with random elements, each picked with a probability proportional to its weight. <br/>
        /// <i>Copies the weighted elements into pooled lists; with duplicates each pick is a binary search, without duplicates a linear scan.</i>
        /// </summary>
        /// <param name="_IEnumerable">The sequence to pick from.</param>
        /// <param name="_Key">Returns the key under which an element's weight is stored.</param>
        /// <param name="_Weights">The weight per key; elements whose key is missing or has weight <c>0</c> are never picked.</param>
        /// <param name="_Destination">Receives one random element per slot.</param>
        /// <param name="_AllowDuplicates">True to allow the same element more than once, false to pick each element at most once.</param>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <typeparam name="K">The key type.</typeparam>
        /// <exception cref="InvalidOperationException">When no element has a positive weight, or too few do and <paramref name="_AllowDuplicates"/> is false.</exception>
        public static void GetWeightedRandom<T, K>(this IEnumerable<T> _IEnumerable, Func<T, K> _Key, IDictionary<K, uint> _Weights, Span<T> _Destination, bool _AllowDuplicates, ref Random _Random)
        {
            using var _elementsHandle = ListPool<T>.Get(out var _elements);
            using var _weightsHandle = ListPool<ulong>.Get(out var _cumulativeWeights);
            var _total = 0UL;

            foreach (var _element in _IEnumerable)
            {
                if (_Weights.TryGetValue(_Key(_element), out var _weight) && _weight > 0)
                {
                    _elements.Add(_element);
                    _total += _weight;
                    _cumulativeWeights.Add(_total);
                }
            }

            if (_elements.Count == 0)
            {
                throw new InvalidOperationException("No element has a positive weight.");
            }

            if (!_AllowDuplicates && _elements.Count < _Destination.Length)
            {
                throw new InvalidOperationException($"{_elements.Count} elements have a positive weight, {_Destination.Length} unique ones were requested.");
            }

            for (var _i = 0; _i < _Destination.Length; _i++)
            {
                var _index = FirstGreaterThan(_cumulativeWeights, NextBelow(_total, ref _Random));
                _Destination[_i] = _elements[_index];

                if (!_AllowDuplicates)
                {
                    var _weight = _cumulativeWeights[_index] - (_index > 0 ? _cumulativeWeights[_index - 1] : 0UL);
                    _elements.RemoveAt(_index);
                    _cumulativeWeights.RemoveAt(_index);
                    _total -= _weight;

                    for (var _j = _index; _j < _cumulativeWeights.Count; _j++)
                    {
                        _cumulativeWeights[_j] -= _weight;
                    }
                }
            }
        }

        /// <summary>
        /// Returns a random value from <c>0</c> to <paramref name="_Max"/> <c>- 1</c>.
        /// </summary>
        /// <param name="_Max">The exclusive upper bound; greater than <c>0</c>.</param>
        /// <param name="_Random">The <see cref="Random"/> to draw from.</param>
        /// <returns>The random value.</returns>
        private static ulong NextBelow(ulong _Max, ref Random _Random)
        {
            var _value = (ulong)(_Random.NextDouble() * _Max);
            return _value < _Max ? _value : _Max - 1;
        }

        /// <summary>
        /// Binary search for the first cumulative weight greater than <paramref name="_Value"/>, so a value equal to a boundary belongs to the next element.
        /// </summary>
        /// <param name="_CumulativeWeights">Ascending running totals.</param>
        /// <param name="_Value">A value below the last total.</param>
        /// <returns>The index of the element that owns <paramref name="_Value"/>.</returns>
        private static int FirstGreaterThan(List<ulong> _CumulativeWeights, ulong _Value)
        {
            var _low = 0;
            var _high = _CumulativeWeights.Count - 1;

            while (_low < _high)
            {
                var _middle = (_low + _high) / 2;

                if (_CumulativeWeights[_middle] > _Value)
                {
                    _high = _middle;
                }
                else
                {
                    _low = _middle + 1;
                }
            }

            return _low;
        }

        /// <summary>
        /// Returns the median: the middle value, or the average of the two middle values for an even count. <br/>
        /// <i>Sorts a pooled copy; the sequence is not changed.</i>
        /// </summary>
        /// <param name="_Values">The values.</param>
        /// <returns>The median.</returns>
        /// <exception cref="InvalidOperationException">When the sequence is empty.</exception>
        public static double Median(this IEnumerable<int> _Values)
        {
            return Median(_Values, static (_Left, _Right) => _Left + ((double)_Right - _Left) / 2d);
        }

        /// <summary>
        /// Returns the median: the middle value, or the average of the two middle values for an even count. <br/>
        /// <i>Sorts a pooled copy; the sequence is not changed.</i>
        /// </summary>
        /// <param name="_Values">The values.</param>
        /// <returns>The median.</returns>
        /// <exception cref="InvalidOperationException">When the sequence is empty.</exception>
        public static double Median(this IEnumerable<long> _Values)
        {
            return Median(_Values, static (_Left, _Right) => _Left + ((double)_Right - _Left) / 2d);
        }

        /// <summary>
        /// Returns the median: the middle value, or the average of the two middle values for an even count. <br/>
        /// <i>Sorts a pooled copy; the sequence is not changed. <see cref="float.NaN"/> sorts before every other value.</i>
        /// </summary>
        /// <param name="_Values">The values.</param>
        /// <returns>The median.</returns>
        /// <exception cref="InvalidOperationException">When the sequence is empty.</exception>
        public static float Median(this IEnumerable<float> _Values)
        {
            return Median(_Values, static (_Left, _Right) => _Left == _Right ? _Left : _Left + (_Right - _Left) / 2f);
        }

        /// <summary>
        /// Returns the median: the middle value, or the average of the two middle values for an even count. <br/>
        /// <i>Sorts a pooled copy; the sequence is not changed. <see cref="double.NaN"/> sorts before every other value.</i>
        /// </summary>
        /// <param name="_Values">The values.</param>
        /// <returns>The median.</returns>
        /// <exception cref="InvalidOperationException">When the sequence is empty.</exception>
        public static double Median(this IEnumerable<double> _Values)
        {
            return Median(_Values, static (_Left, _Right) => _Left == _Right ? _Left : _Left + (_Right - _Left) / 2d);
        }

        /// <summary>
        /// Sorts a pooled copy of <paramref name="_Values"/> and returns its middle value.
        /// </summary>
        /// <param name="_Values">The values.</param>
        /// <param name="_Average">Averages the two middle values for an even count.</param>
        /// <typeparam name="T">The value type.</typeparam>
        /// <typeparam name="R">The result type.</typeparam>
        /// <returns>The median.</returns>
        /// <exception cref="InvalidOperationException">When the sequence is empty.</exception>
        private static R Median<T, R>(IEnumerable<T> _Values, Func<T, T, R> _Average) where T : unmanaged, IComparable<T> where R : unmanaged
        {
            using (ListPool<T>.Get(out var _buffer))
            {
                _buffer.AddRange(_Values);
                IListExtensions.ThrowIfEmpty(_buffer.Count);
                _buffer.Sort();

                var _middle = _buffer.Count / 2;
                return _buffer.Count % 2 == 0 ? _Average(_buffer[_middle - 1], _buffer[_middle]) : _Average(_buffer[_middle], _buffer[_middle]);
            }
        }
        #endregion
    }
}
