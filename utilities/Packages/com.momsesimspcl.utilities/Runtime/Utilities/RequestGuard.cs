using System;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// What <see cref="RequestGuard.Check"/> says about a request.
    /// </summary>
    public enum RequestVerdict : byte
    {
        /// <summary>
        /// New and within the limit: go on with the other checks.
        /// </summary>
        Accepted,
        /// <summary>
        /// Over the limit. The number is not used up, so the client may send it again later.
        /// </summary>
        TooMany,
        /// <summary>
        /// This number came through before. Do not carry it out again; send the current state if the player may have missed it.
        /// </summary>
        Repeated,
        /// <summary>
        /// <see cref="RequestGuard.WINDOW"/> or more numbers behind the newest, so nobody knows whether it came through before.
        /// </summary>
        Old
    }

    /// <summary>
    /// A limit of requests over time: so many per second, and a few at once after a network hiccup. <br/>
    /// <b>A mutable struct: keep it in a plain field or an array element. In a property, a readonly field or a <c>List&lt;T&gt;</c> the call changes a copy and limits nothing.</b>
    /// </summary>
    /// <remarks>
    /// Performance: no allocation; safe on hot paths. <br/>
    /// <i>Not for several threads at once.</i>
    /// </remarks>
    public struct RateLimit
    {
        #region Fields
        /// <summary>
        /// Requests that may come now.
        /// </summary>
        private float tokens;
        /// <summary>
        /// Time of the last request, in seconds.
        /// </summary>
        private double last;
        #endregion

        #region Constructors
        /// <summary>
        /// Starts with a full burst.
        /// </summary>
        /// <param name="_Now">Running time of the server in seconds, never the wall clock.</param>
        /// <param name="_Burst">How many requests may come at once.</param>
        public RateLimit(double _Now, float _Burst)
        {
            this.last = _Now;
            this.tokens = _Burst;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Counts a request.
        /// </summary>
        /// <param name="_Now">Running time of the server in seconds.</param>
        /// <param name="_PerSecond">Requests per second in the long run.</param>
        /// <param name="_Burst">How many may come at once; at least 1, or nothing ever passes.</param>
        /// <returns>True if the request is within the limit, false otherwise.</returns>
        public bool Allow(double _Now, float _PerSecond, float _Burst)
        {
            this.tokens = Math.Min(_Burst, this.tokens + (float)(_Now - this.last) * _PerSecond);
            this.last = _Now;

            if (this.tokens < 1f)
            {
                return false;
            }

            this.tokens -= 1f;
            return true;
        }
        #endregion
    }

    /// <summary>
    /// Server side: guards one kind of request of one player with a <see cref="RateLimit"/>, and lets each request number through only once. <br/>
    /// The client counts its requests of one kind, 1, 2, 3 and so on, and sends the number with each of them. A repeat after a timeout keeps its number. <br/>
    /// <b>A mutable struct: keep it in a plain field or an array element. In a property, a readonly field or a <c>List&lt;T&gt;</c> the call changes a copy and guards nothing.</b> <br/>
    /// <i>Lasting items and money need a request id in the database transaction instead: this memory ends with the connection.</i>
    /// </summary>
    /// <remarks>
    /// Performance: constant time, no allocation; safe on hot paths. <br/>
    /// <i>Not for several threads at once.</i>
    /// </remarks>
    /// <example>
    /// <code>
    /// RequestGuard buy = new RequestGuard(Time.unscaledTimeAsDouble, 5);   // per player and kind, new for each connection
    ///
    /// switch (player.buy.Check(number, Time.unscaledTimeAsDouble, 2, 5))
    /// {
    ///     case RequestVerdict.Accepted: TryBuy(player, item); break;       // all other checks still follow in there
    ///     case RequestVerdict.Repeated: SendShopState(player); break;      // the first answer may be lost
    /// }                                                                    // TooMany, Old: no answer
    /// </code>
    /// </example>
    public struct RequestGuard
    {
        #region Constants
        /// <summary>
        /// How far a request may arrive behind a newer one. Unreliable channels change the order, reliable ones do not.
        /// </summary>
        public const int WINDOW = 64;
        #endregion

        #region Fields
        /// <summary>
        /// The limit over time.
        /// </summary>
        private RateLimit limit;
        /// <summary>
        /// Bit n: the number <see cref="newest"/> - n came through.
        /// </summary>
        private ulong seen;
        /// <summary>
        /// The newest number that came through.
        /// </summary>
        private uint newest;
        #endregion

        #region Properties
        /// <summary>
        /// Refused requests so far. <br/>
        /// <i>Lag and double clicks cause some too: only many of them over time say something.</i>
        /// </summary>
        public int Refused { get; private set; }
        #endregion

        #region Constructors
        /// <summary>
        /// Starts for a new connection, whose first number is 1.
        /// </summary>
        /// <param name="_Now">Running time of the server in seconds, never the wall clock.</param>
        /// <param name="_Burst">How many requests may come at once.</param>
        public RequestGuard(double _Now, float _Burst)
        {
            this.limit = new RateLimit(_Now, _Burst);
            this.seen = ulong.MaxValue; // Everything up to number 0 counts as used.
            this.newest = 0;
            this.Refused = 0;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Checks a request before anything else is done with it.
        /// </summary>
        /// <param name="_Number">The number from the client. Any value is safe.</param>
        /// <param name="_Now">Running time of the server in seconds.</param>
        /// <param name="_PerSecond">Requests per second in the long run.</param>
        /// <param name="_Burst">How many may come at once; at least 1, or nothing ever passes.</param>
        /// <returns>Whether to go on, and if not, why.</returns>
        public RequestVerdict Check(uint _Number, double _Now, float _PerSecond, float _Burst)
        {
            // The limit comes first: an answer to a repeat costs the server something too.
            var _verdict = this.limit.Allow(_Now, _PerSecond, _Burst) ? this.Use(_Number) : RequestVerdict.TooMany;

            if (_verdict != RequestVerdict.Accepted && this.Refused < int.MaxValue)
            {
                this.Refused++;
            }

            return _verdict;
        }

        /// <summary>
        /// Marks a number as used.
        /// </summary>
        /// <param name="_Number">The number from the client.</param>
        /// <returns><see cref="RequestVerdict.Accepted"/> if it was free.</returns>
        private RequestVerdict Use(uint _Number)
        {
            var _ahead = unchecked((int)(_Number - this.newest)); // Also right after the numbers start again at 0.

            if (_ahead > 0)
            {
                this.seen = _ahead < WINDOW ? this.seen << _ahead | 1UL : 1UL;
                this.newest = _Number;
                return RequestVerdict.Accepted;
            }

            var _behind = unchecked(this.newest - _Number);

            if (_behind >= WINDOW)
            {
                return RequestVerdict.Old;
            }

            var _bit = 1UL << (int)_behind;

            if ((this.seen & _bit) != 0)
            {
                return RequestVerdict.Repeated;
            }

            this.seen |= _bit;
            return RequestVerdict.Accepted;
        }
        #endregion
    }
}
