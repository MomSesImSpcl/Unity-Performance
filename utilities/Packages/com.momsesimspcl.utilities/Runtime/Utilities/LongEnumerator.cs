namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Enumerates the <see cref="long"/> values from a start value up to, but not including, an end value. <br/>
    /// <i>Returned by the <c>GetEnumerator</c> extensions, so <c>foreach (var i in 5)</c> yields <c>0</c> to <c>4</c>.</i>
    /// </summary>
    public struct LongEnumerator
    {
        #region Fields
        /// <summary>
        /// The value <see cref="MoveNext"/> returns next.
        /// </summary>
        private long next;
        /// <summary>
        /// The exclusive end of the sequence.
        /// </summary>
        private readonly long end;
        #endregion

        #region Properties
        /// <summary>
        /// The current value of the sequence.
        /// </summary>
        public long Current { get; private set; }
        #endregion

        #region Constructors
        /// <summary>
        /// Creates an enumerator over <paramref name="_Start"/> to <paramref name="_End"/> <c>- 1</c>. <br/>
        /// <i>Yields nothing when <paramref name="_End"/> is less than or equal to <paramref name="_Start"/>.</i>
        /// </summary>
        /// <param name="_Start">The first value, inclusive.</param>
        /// <param name="_End">The end value, exclusive.</param>
        public LongEnumerator(long _Start, long _End)
        {
            this.next = _Start;
            this.end = _End;
            this.Current = default;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Returns this enumerator, so it can be used directly in a <c>foreach</c>.
        /// </summary>
        /// <returns>This enumerator.</returns>
        public LongEnumerator GetEnumerator()
        {
            return this;
        }

        /// <summary>
        /// Advances to the next value. <br/>
        /// <i>Never overflows: the end value itself is never reached.</i>
        /// </summary>
        /// <returns>True if <see cref="Current"/> holds a new value, false otherwise.</returns>
        public bool MoveNext()
        {
            if (this.next >= this.end)
            {
                return false;
            }

            this.Current = this.next++;
            return true;
        }
        #endregion
    }
}
