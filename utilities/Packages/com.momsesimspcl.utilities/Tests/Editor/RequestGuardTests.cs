using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// Edit Mode tests of <see cref="RequestGuard"/>.
    /// </summary>
    internal sealed class RequestGuardTests
    {
        /// <summary>
        /// A limit that never refuses, for the tests of the numbers.
        /// </summary>
        private const float NO_LIMIT = 1e9f;

        /// <summary>
        /// Asks without a limit.
        /// </summary>
        /// <param name="_Guard">The guard.</param>
        /// <param name="_Number">The number of the request.</param>
        /// <returns>The verdict.</returns>
        private static RequestVerdict Ask(ref RequestGuard _Guard, uint _Number) => _Guard.Check(_Number, 0, NO_LIMIT, NO_LIMIT);

        /// <summary>
        /// A double click, a repeat and a late request.
        /// </summary>
        [Test]
        public void EachNumberOnce()
        {
            var _guard = new RequestGuard(0, NO_LIMIT);
            Assert.AreEqual(RequestVerdict.Repeated, Ask(ref _guard, 0), "numbers start at 1");
            Assert.AreEqual(RequestVerdict.Accepted, Ask(ref _guard, 1));
            Assert.AreEqual(RequestVerdict.Repeated, Ask(ref _guard, 1));
            Assert.AreEqual(RequestVerdict.Accepted, Ask(ref _guard, 3), "3 before 2");
            Assert.AreEqual(RequestVerdict.Accepted, Ask(ref _guard, 2));
            Assert.AreEqual(RequestVerdict.Repeated, Ask(ref _guard, 2));
            Assert.AreEqual(RequestVerdict.Accepted, Ask(ref _guard, 100));
            Assert.AreEqual(RequestVerdict.Accepted, Ask(ref _guard, 100 - RequestGuard.WINDOW + 1), "the last one inside the window");
            Assert.AreEqual(RequestVerdict.Old, Ask(ref _guard, 100 - RequestGuard.WINDOW));
            Assert.AreEqual(4, _guard.Refused, "0, 1, 2 and the old one");
        }

        /// <summary>
        /// A number from before the start is not free.
        /// </summary>
        [TestCase(uint.MaxValue, RequestVerdict.Repeated)]
        [TestCase(uint.MaxValue - 100, RequestVerdict.Old)]
        [TestCase(1u << 31, RequestVerdict.Old)]
        [TestCase((1u << 31) - 1, RequestVerdict.Accepted)]
        public void FirstNumber(uint _Number, RequestVerdict _Expected)
        {
            var _guard = new RequestGuard(0, NO_LIMIT);
            Assert.AreEqual(_Expected, Ask(ref _guard, _Number));
        }

        /// <summary>
        /// A flood passes only as far as the limit allows, and a refused number may come again.
        /// </summary>
        [Test]
        public void Flood()
        {
            var _guard = new RequestGuard(0, 5);
            int _accepted = 0;
            for (uint _i = 1; _i <= 100_000; _i++) if (_guard.Check(_i, _i * 0.0001, 2, 5) == RequestVerdict.Accepted) _accepted++; // 10 seconds
            Assert.That(_accepted, Is.InRange(24, 25), "5 at once and 2 per second");
            Assert.AreEqual(RequestVerdict.TooMany, _guard.Check(200_000, 10, 2, 5));
            Assert.AreEqual(RequestVerdict.Accepted, _guard.Check(200_000, 11, 2, 5));
        }

        /// <summary>
        /// Repeats use up the limit too, or a client could order answers for free.
        /// </summary>
        [Test]
        public void RepeatsCount()
        {
            var _guard = new RequestGuard(0, 3);
            _guard.Check(1, 0, 1, 3);
            Assert.AreEqual(RequestVerdict.Repeated, _guard.Check(1, 0, 1, 3));
            Assert.AreEqual(RequestVerdict.Repeated, _guard.Check(1, 0, 1, 3));
            Assert.AreEqual(RequestVerdict.TooMany, _guard.Check(1, 0, 1, 3));
        }

        /// <summary>
        /// Hostile numbers in any order never pass twice while the guard can know them, compared with a full memory of all numbers.
        /// </summary>
        [Test]
        public void HostileNumbers([Values(0u, uint.MaxValue - 500)] uint _Start)
        {
            var _random = new Random(1);
            for (int _round = 0; _round < 200; _round++)
            {
                var _guard = new RequestGuard(0, NO_LIMIT);
                for (uint _at = 0; _at != _Start; _at += Math.Min(int.MaxValue, _Start - _at)) Ask(ref _guard, _at + Math.Min(int.MaxValue, _Start - _at));
                var _used = new HashSet<long>();
                long _newest = 0; // counted from start, without wrap-around
                for (int _i = 0; _i < 2_000; _i++)
                {
                    long _n = Math.Max(1, _newest + _random.Next(-80, _random.Next(20) == 0 ? 200 : 4));
                    RequestVerdict _expected = _n > _newest ? RequestVerdict.Accepted : _newest - _n >= RequestGuard.WINDOW ? RequestVerdict.Old : _used.Contains(_n) ? RequestVerdict.Repeated : RequestVerdict.Accepted;
                    Assert.AreEqual(_expected, Ask(ref _guard, unchecked((uint)(_Start + _n))), $"number {_n}, newest {_newest}");
                    if (_expected == RequestVerdict.Accepted) _used.Add(_n);
                    _newest = Math.Max(_newest, _n);
                }
            }
        }
    }
}
