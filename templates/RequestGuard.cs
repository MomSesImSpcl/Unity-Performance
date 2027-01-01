// Server side: limits how many requests a player can send and lets each request through once.
// The client counts its requests of one kind, 1, 2, 3 and so on, and sends the number with each of them. A repeat after a timeout keeps its number.
//
//   RequestGuard buy = new RequestGuard(Time.unscaledTimeAsDouble, burst: 5);        // per player and kind, new for each connection
//   switch (player.Buy.Check(number, Time.unscaledTimeAsDouble, perSecond: 2, burst: 5))
//   {
//       case RequestVerdict.Accepted: TryBuy(player, item); break;                   // all other checks still follow in there
//       case RequestVerdict.Repeated: SendShopState(player); break;                  // the first answer may be lost
//   }                                                                                // TooMany, Old: no answer
//
// Keep it in a plain field or an array element: in a property, a readonly field or a List<T> the call changes a copy and guards nothing.
// Not for several threads at once. Lasting items and money need a request id in the database transaction instead: this memory ends with the connection.
using System;

/// <summary>What <see cref="RequestGuard.Check"/> says about a request.</summary>
public enum RequestVerdict : byte
{
    /// <summary>New and within the limit: go on with the other checks.</summary>
    Accepted,
    /// <summary>Over the limit. The number is not used up, so the client may send it again later.</summary>
    TooMany,
    /// <summary>This number came through before. Do not carry it out again; send the current state if the player may have missed it.</summary>
    Repeated,
    /// <summary><see cref="RequestGuard.Window"/> or more numbers behind the newest, so nobody knows whether it came through before.</summary>
    Old
}

/// <summary>A limit of requests over time: so many per second, and a few at once after a network hiccup.</summary>
public struct RateLimit
{
    /// <summary>Requests that may come now.</summary>
    private float _tokens;

    /// <summary>Time of the last request, in seconds.</summary>
    private double _last;

    /// <summary>Starts with a full burst.</summary>
    /// <param name="now">Running time of the server in seconds, never the wall clock.</param>
    /// <param name="burst">How many requests may come at once.</param>
    public RateLimit(double now, float burst)
    {
        _last = now;
        _tokens = burst;
    }

    /// <summary>Counts a request.</summary>
    /// <param name="now">Running time of the server in seconds.</param>
    /// <param name="perSecond">Requests per second in the long run.</param>
    /// <param name="burst">How many may come at once; at least 1, or nothing ever passes.</param>
    /// <returns><c>true</c> if the request is within the limit.</returns>
    public bool Allow(double now, float perSecond, float burst)
    {
        _tokens = Math.Min(burst, _tokens + (float)(now - _last) * perSecond);
        _last = now;
        if (_tokens < 1f) return false;
        _tokens -= 1f;
        return true;
    }
}

/// <summary>Guards one kind of request of one player: a <see cref="RateLimit"/>, and each request number only once. O(1), no allocation.</summary>
public struct RequestGuard
{
    /// <summary>How far a request may arrive behind a newer one. Unreliable channels change the order, reliable ones do not.</summary>
    public const int Window = 64;

    /// <summary>The limit over time.</summary>
    private RateLimit _limit;

    /// <summary>Bit n: the number <c>_newest - n</c> came through.</summary>
    private ulong _seen;

    /// <summary>The newest number that came through.</summary>
    private uint _newest;

    /// <summary>Refused requests so far. <i>Lag and double clicks cause some too: only many of them over time say something.</i></summary>
    public int Refused { get; private set; }

    /// <summary>Starts for a new connection, whose first number is 1.</summary>
    /// <param name="now">Running time of the server in seconds, never the wall clock.</param>
    /// <param name="burst">How many requests may come at once.</param>
    public RequestGuard(double now, float burst)
    {
        _limit = new RateLimit(now, burst);
        _seen = ulong.MaxValue; // everything up to number 0 counts as used
        _newest = 0;
        Refused = 0;
    }

    /// <summary>Checks a request before anything else is done with it.</summary>
    /// <param name="number">The number from the client. Any value is safe.</param>
    /// <param name="now">Running time of the server in seconds.</param>
    /// <param name="perSecond">Requests per second in the long run.</param>
    /// <param name="burst">How many may come at once; at least 1.</param>
    /// <returns>Whether to go on, and if not, why.</returns>
    public RequestVerdict Check(uint number, double now, float perSecond, float burst)
    {
        // The limit comes first: an answer to a repeat costs the server something too.
        RequestVerdict verdict = _limit.Allow(now, perSecond, burst) ? Use(number) : RequestVerdict.TooMany;
        if (verdict != RequestVerdict.Accepted && Refused < int.MaxValue) Refused++;
        return verdict;
    }

    /// <summary>Marks a number as used.</summary>
    /// <param name="number">The number from the client.</param>
    /// <returns><see cref="RequestVerdict.Accepted"/> if it was free.</returns>
    private RequestVerdict Use(uint number)
    {
        int ahead = unchecked((int)(number - _newest)); // also right after the numbers start again at 0
        if (ahead > 0)
        {
            _seen = ahead < Window ? _seen << ahead | 1UL : 1UL;
            _newest = number;
            return RequestVerdict.Accepted;
        }
        uint behind = unchecked(_newest - number);
        if (behind >= Window) return RequestVerdict.Old;
        ulong bit = 1UL << (int)behind;
        if ((_seen & bit) != 0) return RequestVerdict.Repeated;
        _seen |= bit;
        return RequestVerdict.Accepted;
    }
}
