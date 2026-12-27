using System;
using System.Diagnostics;
using System.Globalization;
using Debug = UnityEngine.Debug;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Measures the time and the growth of the managed heap between <see cref="Start"/> and the moment you read it. <br/>
    /// <i><c>using (Benchmark.Start()) { ... }</c> logs both when the block ends; or keep the value and read <see cref="Elapsed"/> and <see cref="HeapGrowthBytes"/>.</i> <br/>
    /// <b>One measurement of one run: for repeatable numbers with warm-up and iterations use the Unity Performance Testing package's <c>Measure.Method</c>.</b>
    /// </summary>
    public readonly struct Benchmark : IDisposable
    {
        #region Fields
        /// <summary>
        /// The <see cref="Stopwatch.GetTimestamp"/> at <see cref="Start"/>; <c>0</c> for <c>default(Benchmark)</c>.
        /// </summary>
        private readonly long startTimestamp;
        /// <summary>
        /// The <see cref="GC.GetTotalMemory"/> at <see cref="Start"/>.
        /// </summary>
        private readonly long startHeapBytes;
        /// <summary>
        /// The unit <see cref="ToString"/> reports the time in.
        /// </summary>
        private readonly TimeResolution resolution;
        #endregion

        #region Properties
        /// <summary>
        /// True if this value was created by <see cref="Start"/>, false for <c>default(Benchmark)</c>.
        /// </summary>
        public bool IsStarted => this.startTimestamp != 0;

        /// <summary>
        /// The time since <see cref="Start"/>; <see cref="TimeSpan.Zero"/> if not <see cref="IsStarted"/>.
        /// </summary>
        public TimeSpan Elapsed => TimeSpan.FromSeconds(this.ElapsedSeconds);

        /// <summary>
        /// How much the managed heap grew since <see cref="Start"/>, in bytes, from <see cref="GC.GetTotalMemory"/>; <c>0</c> if not <see cref="IsStarted"/>. <br/>
        /// <i>Unity's Mono has no per-thread allocation counter (<see cref="GC.GetAllocatedBytesForCurrentThread"/> always returns <c>0</c>), so this is the best cheap estimate.</i> <br/>
        /// <b>Counts allocations of every thread, and drops, possibly below <c>0</c>, when a garbage collection runs in between.</b>
        /// </summary>
        public long HeapGrowthBytes => this.IsStarted ? GC.GetTotalMemory(false) - this.startHeapBytes : 0;

        /// <summary>
        /// The time since <see cref="Start"/> in seconds, at <see cref="Stopwatch"/> precision.
        /// </summary>
        private double ElapsedSeconds => this.IsStarted ? (double)(Stopwatch.GetTimestamp() - this.startTimestamp) / Stopwatch.Frequency : 0d;
        #endregion

        #region Constructors
        /// <summary>
        /// Starts a measurement.
        /// </summary>
        /// <param name="_Resolution">The unit <see cref="ToString"/> reports the time in.</param>
        private Benchmark(TimeResolution _Resolution)
        {
            this.resolution = _Resolution;
            this.startHeapBytes = GC.GetTotalMemory(false);
            this.startTimestamp = Stopwatch.GetTimestamp();
        }
        #endregion

        #region Methods
        /// <summary>
        /// Starts a measurement. No garbage collection is forced, so the frame isn't stalled.
        /// </summary>
        /// <param name="_Resolution">The unit <see cref="ToString"/> and <see cref="Dispose"/> report the time in.</param>
        /// <returns>The running <see cref="Benchmark"/>.</returns>
        public static Benchmark Start(TimeResolution _Resolution = TimeResolution.Auto)
        {
            return new Benchmark(_Resolution);
        }

        /// <summary>
        /// Logs <see cref="ToString"/> with <see cref="Debug.Log(object)"/>. <br/>
        /// <i>Does nothing if not <see cref="IsStarted"/>.</i>
        /// </summary>
        public void Dispose()
        {
            if (this.IsStarted)
            {
                Debug.Log(this.ToString());
            }
        }

        /// <summary>
        /// Formats the elapsed time and the heap growth, e.g. <c>Elapsed: 1.25 ms | Heap growth: 3.5 KB</c>. <br/>
        /// <i>The values are bold rich text.</i>
        /// </summary>
        /// <returns>The elapsed time and the heap growth.</returns>
        public override string ToString()
        {
            var _heapGrowth = this.HeapGrowthBytes;
            var _seconds = this.ElapsedSeconds;
            var (_time, _unit) = Convert(_seconds, this.resolution);

            return $"Elapsed: {Format(_time).Bold()} {_unit} | Heap growth: {FormatBytes(_heapGrowth)}";
        }

        /// <summary>
        /// Converts seconds to the given <see cref="TimeResolution"/>.
        /// </summary>
        /// <param name="_Seconds">The time in seconds.</param>
        /// <param name="_Resolution">The unit to convert to; <see cref="TimeResolution.Auto"/> picks one.</param>
        /// <returns>The converted time and the symbol of its unit.</returns>
        private static (double Value, string Unit) Convert(double _Seconds, TimeResolution _Resolution)
        {
            if (_Resolution == TimeResolution.Auto)
            {
                _Resolution = _Seconds switch
                {
                    >= 1d => TimeResolution.Seconds,
                    >= 1e-3d => TimeResolution.Milliseconds,
                    >= 1e-6d => TimeResolution.Microseconds,
                    _ => TimeResolution.Nanoseconds
                };
            }

            return _Resolution switch
            {
                TimeResolution.Seconds => (_Seconds, "s"),
                TimeResolution.Milliseconds => (_Seconds * 1e3d, "ms"),
                TimeResolution.Microseconds => (_Seconds * 1e6d, "µs"),
                TimeResolution.Nanoseconds => (_Seconds * 1e9d, "ns"),
                TimeResolution.Ticks => (_Seconds * Stopwatch.Frequency, "ticks"),
                _ => throw new ArgumentOutOfRangeException(nameof(_Resolution), _Resolution, null)
            };
        }

        /// <summary>
        /// Formats bytes in the largest binary unit in which the absolute value is at least <c>1</c>.
        /// </summary>
        /// <param name="_Bytes">The number of bytes.</param>
        /// <returns>The formatted size, e.g. <c>3.5 KB</c>, with the number in bold.</returns>
        private static string FormatBytes(long _Bytes)
        {
            const double _KB = 1024d;
            const double _MB = _KB * 1024d;
            const double _GB = _MB * 1024d;

            return System.Math.Abs(_Bytes) switch
            {
                >= (long)_GB => $"{Format(_Bytes / _GB).Bold()} GB",
                >= (long)_MB => $"{Format(_Bytes / _MB).Bold()} MB",
                >= (long)_KB => $"{Format(_Bytes / _KB).Bold()} KB",
                _ => $"{_Bytes.ToString(CultureInfo.InvariantCulture).Bold()} B"
            };
        }

        /// <summary>
        /// Formats a number with at most three decimals, invariant culture.
        /// </summary>
        /// <param name="_Value">The number to format.</param>
        /// <returns>The formatted number.</returns>
        private static string Format(double _Value)
        {
            return _Value.ToString("0.###", CultureInfo.InvariantCulture);
        }
        #endregion
    }
}
