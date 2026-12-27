using NUnit.Framework;
using Unity.PerformanceTesting;
using Random = Unity.Mathematics.Random;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// Performance tests with the Unity Performance Testing package, which replaces v4's <c>Benchmark.Run</c>. <br/>
    /// <i>This assembly compiles only when <c>com.unity.test-framework.performance</c> is installed. Results are in the Test Runner and the Performance Test Report window.</i>
    /// </summary>
    [Category("Performance")]
    internal sealed class PerformanceTests
    {
        #region Methods
        /// <summary>
        /// Times <see cref="RandomExtensions.NextULong(ref Random, ulong, ulong)"/> and checks it allocates nothing.
        /// </summary>
        [Test, Performance]
        public void RandomExtensions_NextULong()
        {
            var _random = new Random(1);

            Measure.Method(() => _random.NextULong(0, 1_000_000))
                .WarmupCount(5)
                .MeasurementCount(20)
                .IterationsPerMeasurement(10_000)
                .GC()
                .Run();
        }

        /// <summary>
        /// Times <see cref="FilenameEscaper.Escape"/> on a name that needs escaping.
        /// </summary>
        [Test, Performance]
        public void FilenameEscaper_Escape()
        {
            Measure.Method(() => FilenameEscaper.Escape("Save 1: \"Forest\" / Day 3?.json"))
                .WarmupCount(5)
                .MeasurementCount(20)
                .IterationsPerMeasurement(1_000)
                .GC()
                .Run();
        }
        #endregion
    }
}
