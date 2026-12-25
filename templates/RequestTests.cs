// Tests for code that handles requests from players and data from outside (Edit Mode, NUnit).
// Keep the class Hostile, replace Wallet and the message by your own types.
// Reader is the struct from knowledge/coding/outside-data.md.
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

/// <summary>Produces the input nobody writes by hand: damaged messages and simultaneous requests.</summary>
public static class Hostile
{
    /// <summary>Calls <paramref name="read"/> with cut, changed, longer and random versions of a valid message.</summary>
    /// <param name="valid">A message the reader accepts.</param>
    /// <param name="read">Reads the bytes and says whether it accepted them. Must not throw; assert in it that accepted
    /// values are within their limits. Cut and longer messages must be refused.</param>
    public static void Messages(byte[] valid, Func<byte[], bool> read, int randomCount = 100_000, int seed = 1)
    {
        Assert.IsTrue(Try(valid, read), "the valid message is accepted");
        for (int n = 0; n < valid.Length; n++) Assert.IsFalse(Try(valid.AsSpan(0, n).ToArray(), read), $"cut to {n} bytes");
        foreach (byte value in new byte[] { 0, 1, 127, 128, 255 })
            for (int i = 0; i < valid.Length; i++)
            {
                byte[] changed = (byte[])valid.Clone();
                changed[i] = value;
                Try(changed, read);
            }
        byte[] longer = new byte[valid.Length + 1];
        valid.CopyTo(longer, 0);
        Assert.IsFalse(Try(longer, read), "one byte too many");
        var random = new Random(seed);
        for (int i = 0; i < randomCount; i++)
        {
            byte[] noise = new byte[random.Next(valid.Length * 2 + 1)];
            random.NextBytes(noise);
            Try(noise, read);
        }
    }

    static bool Try(byte[] data, Func<byte[], bool> read)
    {
        try { return read(data); }
        catch (Exception e) { throw new Exception("Input " + BitConverter.ToString(data), e); }
    }

    /// <summary>Runs the same request on many threads at the same moment and returns how often it succeeded.
    /// Only for code that several threads or servers call; a game server's main loop does not need it.</summary>
    public static int Race(Func<bool> request, int callers = 16)
    {
        int succeeded = 0;
        using var start = new Barrier(callers);
        var threads = new Task[callers];
        for (int i = 0; i < callers; i++)
            threads[i] = Task.Factory.StartNew(() =>
            {
                start.SignalAndWait();
                if (request()) Interlocked.Increment(ref succeeded);
            }, TaskCreationOptions.LongRunning);
        Task.WaitAll(threads);
        return succeeded;
    }
}

public class RequestTests
{
    /// <summary>Stands for your own class that owns the state.</summary>
    class Wallet
    {
        static readonly object gate = new object(); // one for all: a payment changes two wallets
        readonly Dictionary<Guid, (Wallet to, long amount)> done = new Dictionary<Guid, (Wallet, long)>();
        public long Gold { get; private set; }
        public Wallet(long gold) { Gold = gold; }

        public bool TryPay(Wallet to, long amount, Guid request)
        {
            lock (gate)
            {
                // A repeat gets the first answer; the same id for something else is refused.
                if (done.TryGetValue(request, out var first)) return first.to == to && first.amount == amount;
                if (to == this || amount <= 0 || amount > Gold) return false; // not stored: a repeat is a new try
                Gold -= amount;
                to.Gold += amount;
                done.Add(request, (to, amount));
                return true;
            }
        }
    }

    [Test]
    public void SameRequestTwice_PaysOnce()
    {
        Wallet a = new Wallet(100), b = new Wallet(0);
        Guid id = Guid.NewGuid();
        Assert.IsTrue(a.TryPay(b, 60, id));
        Assert.IsTrue(a.TryPay(b, 60, id), "the repeated request gets the first answer");
        Assert.IsFalse(a.TryPay(b, 1000, id), "the same id for another amount");
        Assert.AreEqual(40, a.Gold);
    }

    [Test]
    public void SimultaneousRequests_NeverOverspend()
    {
        Wallet a = new Wallet(100), b = new Wallet(0);
        Assert.AreEqual(1, Hostile.Race(() => a.TryPay(b, 60, Guid.NewGuid())));
        Assert.AreEqual(100, a.Gold + b.Gold);
    }

    [Test]
    public void AnyOrderOfRequests_CreatesAndLosesNothing()
    {
        var random = new Random(1);
        var wallets = new[] { new Wallet(1000), new Wallet(1000), new Wallet(1000) };
        long[] amounts = { 0, 1, 7, 500, -1, long.MinValue, long.MaxValue };
        for (int i = 0; i < 100_000; i++)
        {
            wallets[random.Next(3)].TryPay(wallets[random.Next(3)], amounts[random.Next(amounts.Length)], Guid.NewGuid());
            long sum = 0;
            foreach (Wallet w in wallets) { Assert.GreaterOrEqual(w.Gold, 0); sum += w.Gold; }
            Assert.AreEqual(3000, sum);
        }
    }

    [Test]
    public void DamagedMessages_AreRefusedWithoutException()
    {
        // Two items: count, then id and amount each.
        byte[] valid = { 2, 0, 0, 0, 5, 0, 0, 0, 1, 0, 0, 0, 9, 0, 0, 0, 3, 0, 0, 0 };
        var items = new (int id, int amount)[8];
        Hostile.Messages(valid, data => ReadItems(data, items));
    }

    static bool ReadItems(byte[] data, (int id, int amount)[] items)
    {
        var r = new Reader(data);
        int count = r.Count(items.Length, elementSize: 8);
        for (int i = 0; i < count; i++) items[i] = (r.Int(0, 99), r.Int(1, 999));
        if (!r.Complete) return false;
        for (int i = 0; i < count; i++)
            Assert.IsTrue(items[i].id is >= 0 and <= 99 && items[i].amount is >= 1 and <= 999);
        return true;
    }
}
