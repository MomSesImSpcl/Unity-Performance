#nullable enable
using System;
using Random = Unity.Mathematics.Random;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="Span{T}"/> and <see cref="ReadOnlySpan{T}"/>. <br/>
    /// <i>For plain equality, <c>MemoryExtensions.IndexOf</c> is faster than <see cref="FindIndex{T,U}(ReadOnlySpan{T}, U, Func{T,U,bool})"/>.</i>
    /// </summary>
    public static class SpanExtensions
    {
        #region Methods
        /// <summary>
        /// Returns the index of the first element that matches <paramref name="_Match"/>, passing <paramref name="_Item"/> along, so a static lambda needs no closure.
        /// </summary>
        /// <param name="_Span">The span to search.</param>
        /// <param name="_Item">Passed to <paramref name="_Match"/> with every element.</param>
        /// <param name="_Match">Returns true for the element to find.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <typeparam name="U">The type of <paramref name="_Item"/>.</typeparam>
        /// <returns>The index, or <c>-1</c> when nothing matches.</returns>
        public static int FindIndex<T, U>(this ReadOnlySpan<T> _Span, U _Item, Func<T, U, bool> _Match)
        {
            for (var _i = 0; _i < _Span.Length; _i++)
            {
                if (_Match(_Span[_i], _Item))
                {
                    return _i;
                }
            }

            return -1;
        }

        /// <inheritdoc cref="FindIndex{T,U}(ReadOnlySpan{T}, U, Func{T,U,bool})"/>
        public static int FindIndex<T, U>(this Span<T> _Span, U _Item, Func<T, U, bool> _Match)
        {
            return ((ReadOnlySpan<T>)_Span).FindIndex(_Item, _Match);
        }

        /// <summary>
        /// Returns a random element, using <see cref="SharedRandom"/>.
        /// </summary>
        /// <param name="_Span">The span to pick from.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>A random element.</returns>
        /// <exception cref="InvalidOperationException">When the span is empty.</exception>
        public static T GetRandom<T>(this ReadOnlySpan<T> _Span)
        {
            return _Span.GetRandom(ref SharedRandom.Instance);
        }

        /// <summary>
        /// Returns a random element.
        /// </summary>
        /// <param name="_Span">The span to pick from.</param>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns>A random element.</returns>
        /// <exception cref="InvalidOperationException">When the span is empty.</exception>
        public static T GetRandom<T>(this ReadOnlySpan<T> _Span, ref Random _Random)
        {
            IListExtensions.ThrowIfEmpty(_Span.Length);
            return _Span[_Random.NextInt(_Span.Length)];
        }

        /// <inheritdoc cref="GetRandom{T}(ReadOnlySpan{T})"/>
        public static T GetRandom<T>(this Span<T> _Span)
        {
            return ((ReadOnlySpan<T>)_Span).GetRandom(ref SharedRandom.Instance);
        }

        /// <inheritdoc cref="GetRandom{T}(ReadOnlySpan{T}, ref Random)"/>
        public static T GetRandom<T>(this Span<T> _Span, ref Random _Random)
        {
            return ((ReadOnlySpan<T>)_Span).GetRandom(ref _Random);
        }

        /// <summary>
        /// Gets the first element that matches <paramref name="_Match"/>, passing <paramref name="_Item"/> along, so a static lambda needs no closure.
        /// </summary>
        /// <param name="_Span">The span to search.</param>
        /// <param name="_Item">Passed to <paramref name="_Match"/> with every element.</param>
        /// <param name="_Match">Returns true for the element to find.</param>
        /// <param name="_Element">The first matching element, or <c>default</c>.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <typeparam name="U">The type of <paramref name="_Item"/>.</typeparam>
        /// <returns>True if an element matched, false otherwise.</returns>
        public static bool TryFirst<T, U>(this ReadOnlySpan<T> _Span, U _Item, Func<T, U, bool> _Match, out T? _Element)
        {
            var _index = _Span.FindIndex(_Item, _Match);
            _Element = _index >= 0 ? _Span[_index] : default;

            return _index >= 0;
        }

        /// <inheritdoc cref="TryFirst{T,U}(ReadOnlySpan{T}, U, Func{T,U,bool}, out T)"/>
        public static bool TryFirst<T, U>(this Span<T> _Span, U _Item, Func<T, U, bool> _Match, out T? _Element)
        {
            return ((ReadOnlySpan<T>)_Span).TryFirst(_Item, _Match, out _Element);
        }
        #endregion
    }
}
