using System;
using Random = Unity.Mathematics.Random;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Values <see cref="Random"/> has no method for: 64-bit integers, <see cref="decimal"/>s, <see cref="char"/>s and <see cref="string"/>s. <br/>
    /// <i>Call them on your own <see cref="Random"/> variable, or on <c>SharedRandom.Instance</c> on the main thread. Like <see cref="Random"/>, ranges include the minimum and exclude the maximum.</i>
    /// </summary>
    public static class RandomExtensions
    {
        #region Constants
        /// <summary>
        /// The number of UTF-16 surrogate code units, <c>0xD800</c> to <c>0xDFFF</c>.
        /// </summary>
        private const int SURROGATE_COUNT = 0xE000 - 0xD800;
        #endregion

        #region Fields
        /// <summary>
        /// <c>10^28</c>, one more than the largest 96-bit mantissa used by <see cref="NextDecimal(ref Random)"/>.
        /// </summary>
        private static readonly decimal decimalMantissaLimit = 10_000_000_000_000_000_000_000_000_000m;
        #endregion

        #region Methods
        /// <summary>
        /// Returns a uniformly distributed <see cref="ulong"/> over its full range, <c>0</c> to <see cref="ulong.MaxValue"/> inclusive.
        /// </summary>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <returns>A random <see cref="ulong"/>.</returns>
        public static ulong NextULong(this ref Random _Random)
        {
            return ((ulong)_Random.NextUInt() << 32) | _Random.NextUInt();
        }

        /// <summary>
        /// Returns a uniformly distributed <see cref="ulong"/> in <c>[_Min, _Max)</c>, without modulo bias.
        /// </summary>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <param name="_Min">The smallest possible value.</param>
        /// <param name="_Max">One more than the largest possible value.</param>
        /// <returns>A random <see cref="ulong"/>; <c>_Min</c> if <c>_Min</c> equals <c>_Max</c>.</returns>
        /// <exception cref="ArgumentException">When <c>_Min</c> is greater than <c>_Max</c>.</exception>
        public static ulong NextULong(this ref Random _Random, ulong _Min, ulong _Max)
        {
            if (_Min > _Max)
            {
                throw new ArgumentException($"The minimum ({_Min}) is greater than the maximum ({_Max}).", nameof(_Min));
            }

            return _Min + _Random.NextBelow(_Max - _Min);
        }

        /// <summary>
        /// Returns a uniformly distributed <see cref="long"/> over its full range, <see cref="long.MinValue"/> to <see cref="long.MaxValue"/> inclusive.
        /// </summary>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <returns>A random <see cref="long"/>.</returns>
        public static long NextLong(this ref Random _Random)
        {
            return unchecked((long)_Random.NextULong());
        }

        /// <summary>
        /// Returns a uniformly distributed <see cref="long"/> in <c>[_Min, _Max)</c>, without modulo bias.
        /// </summary>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <param name="_Min">The smallest possible value.</param>
        /// <param name="_Max">One more than the largest possible value.</param>
        /// <returns>A random <see cref="long"/>; <c>_Min</c> if <c>_Min</c> equals <c>_Max</c>.</returns>
        /// <exception cref="ArgumentException">When <c>_Min</c> is greater than <c>_Max</c>.</exception>
        public static long NextLong(this ref Random _Random, long _Min, long _Max)
        {
            if (_Min > _Max)
            {
                throw new ArgumentException($"The minimum ({_Min}) is greater than the maximum ({_Max}).", nameof(_Min));
            }

            return unchecked(_Min + (long)_Random.NextBelow((ulong)(_Max - _Min)));
        }

        /// <summary>
        /// Returns a uniformly distributed <see cref="decimal"/> in <c>[0, 1)</c>, one of <c>10^28</c> equally spaced values (28 decimal places).
        /// </summary>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <returns>A random <see cref="decimal"/> in <c>[0, 1)</c>.</returns>
        public static decimal NextDecimal(this ref Random _Random)
        {
            while (true)
            {
                // 94 random bits; about half of the values are below 10^28 and kept.
                var _low = unchecked((int)_Random.NextUInt());
                var _mid = unchecked((int)_Random.NextUInt());
                var _high = (int)(_Random.NextUInt() >> 2);
                var _mantissa = new decimal(_low, _mid, _high, false, 0);

                if (_mantissa < decimalMantissaLimit)
                {
                    return new decimal(_low, _mid, _high, false, 28);
                }
            }
        }

        /// <summary>
        /// Returns a uniformly distributed <see cref="decimal"/> in <c>[_Min, _Max)</c>, as <c>_Min + (_Max - _Min) · NextDecimal()</c>. <br/>
        /// <i>Rounding to <see cref="decimal"/> precision can, very rarely, return <c>_Max</c>.</i>
        /// </summary>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <param name="_Min">The smallest possible value.</param>
        /// <param name="_Max">The end of the range.</param>
        /// <returns>A random <see cref="decimal"/>; <c>_Min</c> if <c>_Min</c> equals <c>_Max</c>.</returns>
        /// <exception cref="ArgumentException">When <c>_Min</c> is greater than <c>_Max</c>.</exception>
        /// <exception cref="OverflowException">When <c>_Max - _Min</c> exceeds <see cref="decimal.MaxValue"/>.</exception>
        public static decimal NextDecimal(this ref Random _Random, decimal _Min, decimal _Max)
        {
            if (_Min > _Max)
            {
                throw new ArgumentException($"The minimum ({_Min}) is greater than the maximum ({_Max}).", nameof(_Min));
            }

            return _Min + (_Max - _Min) * _Random.NextDecimal();
        }

        /// <summary>
        /// Returns a uniformly distributed UTF-16 code unit that isn't a surrogate (<c>0xD800</c> to <c>0xDFFF</c>), so it is a complete character on its own. <br/>
        /// <i>Includes control characters and unassigned code points; pass an alphabet for readable text.</i>
        /// </summary>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <returns>A random <see cref="char"/> that isn't a surrogate.</returns>
        public static char NextChar(this ref Random _Random)
        {
            var _value = _Random.NextInt(0, char.MaxValue + 1 - SURROGATE_COUNT);
            return (char)(_value < 0xD800 ? _value : _value + SURROGATE_COUNT);
        }

        /// <summary>
        /// Returns a uniformly chosen <see cref="char"/> of <c>_Alphabet</c>.
        /// </summary>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <param name="_Alphabet">The characters to choose from, e.g. <c>"ABCDEF0123456789"</c>. <b>Characters outside the Basic Multilingual Plane (two UTF-16 units) would be split.</b></param>
        /// <returns>A random <see cref="char"/> of <c>_Alphabet</c>.</returns>
        /// <exception cref="ArgumentException">When <c>_Alphabet</c> is empty.</exception>
        public static char NextChar(this ref Random _Random, ReadOnlySpan<char> _Alphabet)
        {
            if (_Alphabet.IsEmpty)
            {
                throw new ArgumentException("The alphabet is empty.", nameof(_Alphabet));
            }

            return _Alphabet[_Random.NextInt(0, _Alphabet.Length)];
        }

        /// <summary>
        /// Returns a <see cref="string"/> of <see cref="NextChar(ref Random)"/> characters; a valid UTF-16 string without lone surrogates.
        /// </summary>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <param name="_Length">The number of characters.</param>
        /// <returns>A random <see cref="string"/> of <c>_Length</c> characters.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <c>_Length</c> is negative.</exception>
        public static string NextString(this ref Random _Random, int _Length)
        {
            if (_Length < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(_Length), _Length, "The length can't be negative.");
            }

            Span<char> _chars = _Length <= 256 ? stackalloc char[_Length] : new char[_Length];

            for (var i = 0; i < _chars.Length; i++)
            {
                _chars[i] = _Random.NextChar();
            }

            return new string(_chars);
        }

        /// <summary>
        /// Returns a <see cref="string"/> of characters chosen uniformly from <c>_Alphabet</c>.
        /// </summary>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <param name="_Length">The number of characters.</param>
        /// <param name="_Alphabet">The characters to choose from, e.g. <c>"ABCDEF0123456789"</c>.</param>
        /// <returns>A random <see cref="string"/> of <c>_Length</c> characters.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <c>_Length</c> is negative.</exception>
        /// <exception cref="ArgumentException">When <c>_Alphabet</c> is empty and <c>_Length</c> isn't <c>0</c>.</exception>
        public static string NextString(this ref Random _Random, int _Length, ReadOnlySpan<char> _Alphabet)
        {
            if (_Length < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(_Length), _Length, "The length can't be negative.");
            }

            Span<char> _chars = _Length <= 256 ? stackalloc char[_Length] : new char[_Length];

            for (var i = 0; i < _chars.Length; i++)
            {
                _chars[i] = _Random.NextChar(_Alphabet);
            }

            return new string(_chars);
        }

        /// <summary>
        /// Returns a uniformly distributed <see cref="ulong"/> in <c>[0, _Bound)</c> by rejection sampling, which removes the modulo bias.
        /// </summary>
        /// <param name="_Random">The <see cref="Random"/> to draw from; its state advances.</param>
        /// <param name="_Bound">The exclusive upper bound; <c>0</c> returns <c>0</c>.</param>
        /// <returns>A random <see cref="ulong"/> below <c>_Bound</c>.</returns>
        private static ulong NextBelow(this ref Random _Random, ulong _Bound)
        {
            if (_Bound == 0)
            {
                return 0;
            }

            // Values below 2^64 mod _Bound would make the low results more likely.
            var _threshold = unchecked(0UL - _Bound) % _Bound;
            ulong _value;

            do
            {
                _value = _Random.NextULong();
            }
            while (_value < _threshold);

            return _value % _Bound;
        }
        #endregion
    }
}
