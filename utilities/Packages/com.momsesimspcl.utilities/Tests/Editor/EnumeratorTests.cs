using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for <see cref="IntEnumerator"/>, <see cref="LongEnumerator"/> and the <c>GetEnumerator</c> extensions of <see cref="int"/>, <see cref="long"/> and <see cref="Range"/>.
    /// </summary>
    internal sealed class EnumeratorTests
    {
        #region Methods
        /// <summary>
        /// Collects every value of an <see cref="IntEnumerator"/>.
        /// </summary>
        /// <param name="_Enumerator">The enumerator to drain.</param>
        /// <returns>The values in order.</returns>
        private static List<int> Drain(IntEnumerator _Enumerator)
        {
            var _values = new List<int>();

            foreach (var _value in _Enumerator)
            {
                _values.Add(_value);
            }

            return _values;
        }

        /// <summary>
        /// <c>foreach</c> over an <see cref="int"/> yields <c>0</c> to <c>n - 1</c>; v4 yielded <c>1</c> to <c>n</c>.
        /// </summary>
        [Test]
        public void Int_YieldsZeroToExclusiveEnd()
        {
            var _values = new List<int>();

            foreach (var _value in 5)
            {
                _values.Add(_value);
            }

            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3, 4 }, _values);
        }

        /// <summary>
        /// <c>foreach</c> over <c>0</c> or a negative value yields nothing.
        /// </summary>
        [TestCase(0)]
        [TestCase(-3)]
        public void Int_ZeroOrNegative_YieldsNothing(int _End)
        {
            CollectionAssert.IsEmpty(Drain(new IntEnumerator(0, _End)));
        }

        /// <summary>
        /// <c>foreach</c> over a <see cref="long"/> yields <see cref="long"/> values <c>0</c> to <c>n - 1</c>.
        /// </summary>
        [Test]
        public void Long_YieldsZeroToExclusiveEnd()
        {
            var _values = new List<long>();

            foreach (var _value in 3L)
            {
                _values.Add(_value);
            }

            CollectionAssert.AreEqual(new[] { 0L, 1L, 2L }, _values);
        }

        /// <summary>
        /// An end of <see cref="int.MaxValue"/> terminates instead of overflowing; v4 wrapped around at <see cref="long.MaxValue"/> and never stopped.
        /// </summary>
        [Test]
        public void MaxValueEnd_Terminates()
        {
            CollectionAssert.AreEqual(new[] { int.MaxValue - 2, int.MaxValue - 1 }, Drain(new IntEnumerator(int.MaxValue - 2, int.MaxValue)));
        }

        /// <summary>
        /// <c>foreach</c> over a <see cref="Range"/> starts at its start and excludes its end; v4 included the end.
        /// </summary>
        [Test]
        public void Range_YieldsStartToExclusiveEnd()
        {
            var _values = new List<int>();

            foreach (var _value in 2..5)
            {
                _values.Add(_value);
            }

            CollectionAssert.AreEqual(new[] { 2, 3, 4 }, _values);
        }

        /// <summary>
        /// <c>foreach</c> over a <see cref="Range"/> counted from the end throws; v4 ignored the <c>^</c>.
        /// </summary>
        [Test]
        public void Range_FromEnd_Throws()
        {
            Assert.Throws<ArgumentException>(() => (^3..).GetEnumerator());
            Assert.Throws<ArgumentException>(() => (2..).GetEnumerator());
        }

        /// <summary>
        /// <see cref="RangeExtensions.Iterate"/> resolves indices counted from the end against the length.
        /// </summary>
        [Test]
        public void Iterate_ResolvesFromEndIndices()
        {
            CollectionAssert.AreEqual(new[] { 7, 8, 9 }, Drain((^3..).Iterate(10)));
            CollectionAssert.AreEqual(new[] { 1, 2 }, Drain((1..^1).Iterate(4)));
            Assert.Throws<ArgumentOutOfRangeException>(() => (2..8).Iterate(5));
        }
        #endregion
    }
}
