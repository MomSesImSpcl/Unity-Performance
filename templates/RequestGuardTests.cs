using System;
using System.Collections.Generic;
using NUnit.Framework;

/// <summary>Edit Mode tests of <see cref="RequestGuard"/>.</summary>
public sealed class RequestGuardTests
{
    /// <summary>A limit that never refuses, for the tests of the numbers.</summary>
    private const float NoLimit = 1e9f;

    /// <summary>Asks without a limit.</summary>
    /// <param name="guard">The guard.</param>
    /// <param name="number">The number of the request.</param>
    /// <returns>The verdict.</returns>
    private static RequestVerdict Ask(ref RequestGuard guard, uint number) => guard.Check(number, 0, NoLimit, NoLimit);

    /// <summary>A double click, a repeat and a late request.</summary>
    [Test]
    public void EachNumberOnce()
    {
        var guard = new RequestGuard(0, NoLimit);
        Assert.AreEqual(RequestVerdict.Repeated, Ask(ref guard, 0), "numbers start at 1");
        Assert.AreEqual(RequestVerdict.Accepted, Ask(ref guard, 1));
        Assert.AreEqual(RequestVerdict.Repeated, Ask(ref guard, 1));
        Assert.AreEqual(RequestVerdict.Accepted, Ask(ref guard, 3), "3 before 2");
        Assert.AreEqual(RequestVerdict.Accepted, Ask(ref guard, 2));
        Assert.AreEqual(RequestVerdict.Repeated, Ask(ref guard, 2));
        Assert.AreEqual(RequestVerdict.Accepted, Ask(ref guard, 100));
        Assert.AreEqual(RequestVerdict.Accepted, Ask(ref guard, 100 - RequestGuard.Window + 1), "the last one inside the window");
        Assert.AreEqual(RequestVerdict.Old, Ask(ref guard, 100 - RequestGuard.Window));
        Assert.AreEqual(4, guard.Refused, "0, 1, 2 and the old one");
    }

    /// <summary>A number from before the start is not free.</summary>
    [TestCase(uint.MaxValue, RequestVerdict.Repeated)]
    [TestCase(uint.MaxValue - 100, RequestVerdict.Old)]
    [TestCase(1u << 31, RequestVerdict.Old)]
    [TestCase((1u << 31) - 1, RequestVerdict.Accepted)]
    public void FirstNumber(uint number, RequestVerdict expected)
    {
        var guard = new RequestGuard(0, NoLimit);
        Assert.AreEqual(expected, Ask(ref guard, number));
    }

    /// <summary>A flood passes only as far as the limit allows, and a refused number may come again.</summary>
    [Test]
    public void Flood()
    {
        var guard = new RequestGuard(0, 5);
        int accepted = 0;
        for (uint i = 1; i <= 100_000; i++) if (guard.Check(i, i * 0.0001, 2, 5) == RequestVerdict.Accepted) accepted++; // 10 seconds
        Assert.That(accepted, Is.InRange(24, 25), "5 at once and 2 per second");
        Assert.AreEqual(RequestVerdict.TooMany, guard.Check(200_000, 10, 2, 5));
        Assert.AreEqual(RequestVerdict.Accepted, guard.Check(200_000, 11, 2, 5));
    }

    /// <summary>Repeats use up the limit too, or a client could order answers for free.</summary>
    [Test]
    public void RepeatsCount()
    {
        var guard = new RequestGuard(0, 3);
        guard.Check(1, 0, 1, 3);
        Assert.AreEqual(RequestVerdict.Repeated, guard.Check(1, 0, 1, 3));
        Assert.AreEqual(RequestVerdict.Repeated, guard.Check(1, 0, 1, 3));
        Assert.AreEqual(RequestVerdict.TooMany, guard.Check(1, 0, 1, 3));
    }

    /// <summary>Hostile numbers in any order never pass twice while the guard can know them, compared with a full memory of all numbers.</summary>
    [Test]
    public void HostileNumbers([Values(0u, uint.MaxValue - 500)] uint start)
    {
        var random = new Random(1);
        for (int round = 0; round < 200; round++)
        {
            var guard = new RequestGuard(0, NoLimit);
            for (uint at = 0; at != start; at += Math.Min(int.MaxValue, start - at)) Ask(ref guard, at + Math.Min(int.MaxValue, start - at));
            var used = new HashSet<long>();
            long newest = 0; // counted from start, without wrap-around
            for (int i = 0; i < 2_000; i++)
            {
                long n = Math.Max(1, newest + random.Next(-80, random.Next(20) == 0 ? 200 : 4));
                RequestVerdict expected = n > newest ? RequestVerdict.Accepted : newest - n >= RequestGuard.Window ? RequestVerdict.Old : used.Contains(n) ? RequestVerdict.Repeated : RequestVerdict.Accepted;
                Assert.AreEqual(expected, Ask(ref guard, unchecked((uint)(start + n))), $"number {n}, newest {newest}");
                if (expected == RequestVerdict.Accepted) used.Add(n);
                newest = Math.Max(newest, n);
            }
        }
    }
}
