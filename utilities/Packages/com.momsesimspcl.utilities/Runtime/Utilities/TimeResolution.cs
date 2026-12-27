namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// The unit <see cref="Benchmark"/> reports elapsed time in.
    /// </summary>
    public enum TimeResolution
    {
        /// <summary>
        /// The largest unit in which the value is at least <c>1</c>, down to <see cref="Nanoseconds"/>.
        /// </summary>
        Auto = 0,
        /// <summary>
        /// Seconds (s).
        /// </summary>
        Seconds,
        /// <summary>
        /// Milliseconds (1 s = 1,000 ms).
        /// </summary>
        Milliseconds,
        /// <summary>
        /// Microseconds (1 s = 1,000,000 µs).
        /// </summary>
        Microseconds,
        /// <summary>
        /// Nanoseconds (1 s = 1,000,000,000 ns).
        /// </summary>
        Nanoseconds,
        /// <summary>
        /// Raw <see cref="System.Diagnostics.Stopwatch"/> ticks; their length is <c>1 / Stopwatch.Frequency</c> seconds.
        /// </summary>
        Ticks
    }
}
