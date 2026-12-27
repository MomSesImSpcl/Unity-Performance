using System;
using System.Linq;
using NUnit.Framework;
using Random = Unity.Mathematics.Random;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for <see cref="RandomExtensions"/>.
    /// </summary>
    internal sealed class RandomExtensionsTests
    {
        #region Methods
        /// <summary>
        /// The 64-bit methods use the whole range, keep to <c>[min, max)</c>, return the minimum for an empty range and reject a reversed one; v4 threw <see cref="DivideByZeroException"/> for an empty range.
        /// </summary>
        [Test]
        public void Long_RangesAndFullRange()
        {
            var _random = new Random(1);
            var _highBitSeen = false;
            var _negativeSeen = false;

            for (var i = 0; i < 1000; i++)
            {
                _highBitSeen |= _random.NextULong() > long.MaxValue;
                _negativeSeen |= _random.NextLong() < 0;

                var _value = _random.NextLong(-3, 3);
                Assert.That(_value, Is.InRange(-3L, 2L));
                Assert.That(_random.NextULong(ulong.MaxValue - 2, ulong.MaxValue), Is.InRange(ulong.MaxValue - 2, ulong.MaxValue - 1));
            }

            Assert.IsTrue(_highBitSeen);
            Assert.IsTrue(_negativeSeen);
            Assert.AreEqual(5L, _random.NextLong(5, 5));
            Assert.That(_random.NextLong(long.MinValue, long.MaxValue), Is.InRange(long.MinValue, long.MaxValue - 1));
            Assert.Throws<ArgumentException>(() => { var _r = new Random(1); _r.NextULong(2, 1); });
        }

        /// <summary>
        /// <see cref="RandomExtensions.NextLong(ref Random, long, long)"/> hits every value of a small range about equally often.
        /// </summary>
        [Test]
        public void Long_Uniform()
        {
            var _random = new Random(7);
            var _counts = new int[6];

            for (var i = 0; i < 60_000; i++)
            {
                _counts[_random.NextLong(10, 16) - 10]++;
            }

            foreach (var _count in _counts)
            {
                Assert.That(_count, Is.InRange(9_400, 10_600));
            }
        }

        /// <summary>
        /// <see cref="RandomExtensions.NextDecimal(ref Random)"/> stays in <c>[0, 1)</c> with 28 decimal places and spreads over the range.
        /// </summary>
        [Test]
        public void Decimal_UnitRange()
        {
            var _random = new Random(3);
            var _values = Enumerable.Range(0, 1000).Select(_ => _random.NextDecimal()).ToArray();

            Assert.That(_values, Has.All.InRange(0m, 0.9999999999999999999999999999m));
            Assert.Less(_values.Min(), .01m);
            Assert.Greater(_values.Max(), .99m);
            Assert.That(_values.Average(), Is.InRange(.45m, .55m));
            Assert.That(_random.NextDecimal(-2m, 2m), Is.InRange(-2m, 2m));
            Assert.Throws<OverflowException>(() => { var _r = new Random(4); _r.NextDecimal(decimal.MinValue, decimal.MaxValue); });
        }

        /// <summary>
        /// The <see cref="char"/> and <see cref="string"/> methods never produce a surrogate and use only the alphabet; v4 could return lone surrogates.
        /// </summary>
        [Test]
        public void CharAndString_NoSurrogatesAndAlphabet()
        {
            var _random = new Random(5);
            var _text = _random.NextString(100_000);

            Assert.AreEqual(100_000, _text.Length);
            Assert.IsFalse(_text.Any(char.IsSurrogate));
            Assert.IsTrue(_text.Any(_char => _char > '\uDFFF'));
            Assert.AreEqual(8, _random.NextString(8).Length);
            Assert.That(_random.NextString(300, "ab"), Does.Match("^[ab]{300}$"));
            StringAssert.Contains(_random.NextChar("xyz").ToString(), "xyz");
            Assert.AreEqual(string.Empty, _random.NextString(0, ReadOnlySpan<char>.Empty));
            Assert.Throws<ArgumentException>(() => { var _r = new Random(1); _r.NextChar(string.Empty); });
            Assert.Throws<ArgumentOutOfRangeException>(() => { var _r = new Random(1); _r.NextString(-1); });
        }

        /// <summary>
        /// The extensions advance <see cref="SharedRandom.Instance"/> through its reference.
        /// </summary>
        [Test]
        public void SharedRandom_Advances()
        {
            SharedRandom.Reseed(9);
            var _first = SharedRandom.Instance.NextULong();
            var _second = SharedRandom.Instance.NextULong();
            SharedRandom.Reseed(9);

            Assert.AreNotEqual(_first, _second);
            Assert.AreEqual(_first, SharedRandom.Instance.NextULong());
        }
        #endregion
    }
}
