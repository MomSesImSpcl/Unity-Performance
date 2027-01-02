using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine.Pool;
using Random = Unity.Mathematics.Random;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for the collection extensions and <see cref="SharedRandom"/>.
    /// </summary>
    internal sealed class CollectionExtensionsTests
    {
        #region Methods
        /// <summary>
        /// Picking unique random elements leaves the source unchanged and never repeats an element; v4 shuffled the caller's list.
        /// </summary>
        [Test]
        public void GetRandom_Unique_DoesNotChangeSourceOrRepeat()
        {
            var _source = Enumerable.Range(0, 10).ToList();
            var _picked = new int[10];
            var _random = new Random(7);

            _source.GetRandom(_picked, false, ref _random);

            CollectionAssert.AreEqual(Enumerable.Range(0, 10), _source);
            CollectionAssert.AreEquivalent(_source, _picked);
            Assert.Throws<InvalidOperationException>(() => _source.GetRandom(new int[11], false));
            Assert.Throws<InvalidOperationException>(() => new List<int>().GetRandom());
        }

        /// <summary>
        /// The same seed gives the same picks, for lists, spans and lazy sequences.
        /// </summary>
        [Test]
        public void GetRandom_SameSeed_SameResult()
        {
            var _array = new[] { 1, 2, 3, 4, 5 };
            var _first = new Random(3);
            var _second = new Random(3);

            Assert.AreEqual(_array.GetRandom(ref _first), _array.GetRandom(ref _second));
            Assert.AreEqual(new ReadOnlySpan<int>(_array).GetRandom(ref _first), new ReadOnlySpan<int>(_array).GetRandom(ref _second));
            Assert.AreEqual(_array.Where(static _Value => _Value > 1).GetRandom(ref _first), _array.Where(static _Value => _Value > 1).GetRandom(ref _second));
        }

        /// <summary>
        /// <see cref="IListExtensions.GetRandomAmount{T}(IList{T}, Span{T}, ref Random)"/> reaches the maximum; v4 never returned it.
        /// </summary>
        [Test]
        public void GetRandomAmount_ReachesMaximum()
        {
            var _source = new[] { 1, 2, 3 };
            var _destination = new int[3];
            var _random = new Random(11);
            var _sawMax = false;

            for (var _i = 0; _i < 200 && !_sawMax; _i++)
            {
                var _amount = _source.GetRandomAmount(_destination, ref _random);
                Assert.That(_amount, Is.InRange(1, 3));
                _sawMax = _amount == 3;
            }

            Assert.IsTrue(_sawMax);
            Assert.AreEqual(0, Array.Empty<int>().GetRandomAmount(_destination));
        }

        /// <summary>
        /// <see cref="IEnumerableExtensions.GetWeightedRandom{T,K}(IEnumerable{T}, Func{T,K}, IDictionary{K,uint}, Span{T}, bool, ref Random)"/> never picks a zero weight, and without duplicates picks each element once.
        /// </summary>
        [Test]
        public void GetWeightedRandom_RespectsWeights()
        {
            var _weights = new Dictionary<string, uint> { ["a"] = 1, ["b"] = 0, ["c"] = 5 };
            var _source = new[] { "a", "b", "c" };
            var _random = new Random(5);
            var _picked = new string[50];

            _source.GetWeightedRandom(static _Element => _Element, _weights, _picked, true, ref _random);
            CollectionAssert.DoesNotContain(_picked, "b");

            var _unique = new string[2];
            _source.GetWeightedRandom(static _Element => _Element, _weights, _unique, false, ref _random);
            CollectionAssert.AreEquivalent(new[] { "a", "c" }, _unique);
        }

        /// <summary>
        /// The Median overloads handle odd and even counts and don't change the input.
        /// </summary>
        [Test]
        public void Median_OddAndEven()
        {
            var _values = new[] { 5, 1, 3 };

            Assert.AreEqual(3d, _values.Median());
            CollectionAssert.AreEqual(new[] { 5, 1, 3 }, _values);
            Assert.AreEqual(2.5f, new[] { 4f, 1f, 2f, 3f }.Median());
            Assert.AreEqual(15d, new[] { 10L, 20L }.Median());
            Assert.AreEqual(float.MaxValue, new[] { float.MaxValue }.Median());
            Assert.AreEqual(float.PositiveInfinity, new[] { 1f, float.PositiveInfinity, float.PositiveInfinity }.Median(), "An infinite middle value is returned, not NaN.");
            Assert.AreEqual(double.NegativeInfinity, new[] { double.NegativeInfinity }.Median());
            Assert.Throws<InvalidOperationException>(() => Array.Empty<double>().Median());
        }

        /// <summary>
        /// The keyed sorts order by key in both directions, also on a range and on <see cref="List{T}"/>.
        /// </summary>
        [Test]
        public void SortByKey_OrdersByKey()
        {
            Assert.AreEqual(new[] { "a", "bb", "ccc" }, new[] { "ccc", "a", "bb" }.SortAscending(static _String => _String.Length));
            Assert.AreEqual(new[] { "ccc", "bb", "a" }, new[] { "a", "ccc", "bb" }.SortDescending(static _String => _String.Length));
            Assert.AreEqual(new[] { 9, 1, 2, 3 }, new[] { 9, 3, 2, 1 }.SortAscending(static _Value => _Value, 1, 3));
            CollectionAssert.AreEqual(new[] { "ccc", "bb", "a" }, new List<string> { "bb", "a", "ccc" }.SortDescending(static _String => _String.Length));
            CollectionAssert.AreEqual(new[] { "b", "a", null }, new List<string> { "a", null, "b" }.SortDescending());
        }

        /// <summary>
        /// TryGet returns false for negative indices instead of throwing, and true for a valid index holding <c>null</c>.
        /// </summary>
        [Test]
        public void TryGet_IndexBounds()
        {
            var _array = new string[] { null, "b" };

            Assert.IsFalse(_array.TryGet(-1, out _));
            Assert.IsFalse(_array.TryGet(2, out _));
            Assert.IsTrue(_array.TryGet(0, out var _element));
            Assert.IsNull(_element);
            Assert.IsFalse(new List<int> { 1 }.TryGet(-1, out _));
        }

        /// <summary>
        /// <see cref="IListExtensions.Move{T}(IList{T}, T, int)"/> leaves the list unchanged for a missing item; v4 inserted it.
        /// </summary>
        [Test]
        public void Move_MissingItem_ReturnsFalse()
        {
            var _list = new List<string> { "a", "b", "c" };

            Assert.IsFalse(_list.Move("x", 0));
            CollectionAssert.AreEqual(new[] { "a", "b", "c" }, _list);
            Assert.IsTrue(_list.Move("c", 0));
            CollectionAssert.AreEqual(new[] { "c", "a", "b" }, _list);
        }

        /// <summary>
        /// <see cref="IListExtensions.Move{T}(IList{T}, int, int)"/> leaves the list unchanged for a target outside it; up to 5.1.1 the element was lost.
        /// </summary>
        [TestCase(3)]
        [TestCase(-1)]
        public void Move_TargetOutside_KeepsElement(int _NewIndex)
        {
            var _list = new List<string> { "a", "b", "c" };

            Assert.Throws<ArgumentOutOfRangeException>(() => _list.Move(0, _NewIndex));
            CollectionAssert.AreEqual(new[] { "a", "b", "c" }, _list);
            _list.Move(0, 2);
            CollectionAssert.AreEqual(new[] { "b", "c", "a" }, _list);
        }

        /// <summary>
        /// The remaining list helpers.
        /// </summary>
        [Test]
        public void ListHelpers()
        {
            var _list = new List<int> { 1, 2, 3, 4 };

            Assert.AreEqual(1, _list.RemoveFirst());
            Assert.IsTrue(_list.RemoveFirst(static _Value => _Value > 2));
            CollectionAssert.AreEqual(new[] { 2, 4 }, _list);
            Assert.AreEqual(4, _list.Pop());
            Assert.IsTrue(_list.TryRemoveFirst(out var _first));
            Assert.AreEqual(2, _first);
            Assert.IsFalse(_list.TryRemoveFirst(out _));
            CollectionAssert.AreEqual(new[] { 30, 10, 30 }, new[] { 10, 20, 30 }.Where(static _ => true).ElementsAt(2, 0, 2));
            Assert.Throws<ArgumentOutOfRangeException>(() => new[] { 1 }.ElementsAt(-1));
        }

        /// <summary>
        /// The remaining collection helpers.
        /// </summary>
        [Test]
        public void CollectionHelpers()
        {
            var _dictionary = new Dictionary<int, int[]> { [1] = new[] { 1, 2 }, [2] = new[] { 3 } };
            Assert.AreEqual(3, _dictionary.TotalValueLength());

            var _flags = new Dictionary<int, bool> { [1] = false, [2] = false };
            _flags.SetAll(true);
            Assert.IsTrue(_flags.Values.All(static _Value => _Value));

            var _populated = new List<int>().Populate(3, static () => 7);
            CollectionAssert.AreEqual(new[] { 7, 7, 7 }, _populated);

            Span<int> _span = stackalloc int[] { 4, 5, 6 };
            Assert.AreEqual(1, _span.FindIndex(5, static (_Value, _Item) => _Value == _Item));
            Assert.IsTrue(_span.TryFirst(5, static (_Value, _Item) => _Value > _Item, out var _found));
            Assert.AreEqual(6, _found);
        }

        /// <summary>
        /// Pins how <see cref="ObjectPool{T}"/> counts objects that didn't come from <see cref="ObjectPool{T}.Get()"/>, as <c>ObjectPoolExtensions.PreloadAsync</c> releases them; that is why it is obsolete.
        /// </summary>
        [Test]
        public void ObjectPool_ReleaseOfForeignObjects_SkewsCounts()
        {
            var _destroyed = 0;
            var _pool = new ObjectPool<object>(static () => new object(), actionOnDestroy: _ => _destroyed++, maxSize: 2);

            _pool.Release(new object());
            _pool.Release(new object());
            _pool.Release(new object());

            Assert.AreEqual(2, _pool.CountInactive);
            Assert.AreEqual(1, _destroyed);
            Assert.AreEqual(-1, _pool.CountAll);
            Assert.AreEqual(-3, _pool.CountActive);
        }
        #endregion
    }
}
