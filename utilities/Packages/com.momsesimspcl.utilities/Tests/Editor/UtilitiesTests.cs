using NUnit.Framework;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for the helpers in <c>Runtime/Utilities</c>.
    /// </summary>
    internal sealed class UtilitiesTests
    {
        #region Methods
        /// <summary>
        /// <see cref="MathUtility.DecibelToLinear"/> returns <c>10^(dB / 20)</c>; v4 multiplied it by the decibels again.
        /// </summary>
        [Test]
        public void Decibel_RoundTrips()
        {
            Assert.AreEqual(1f, MathUtility.DecibelToLinear(0f), 1e-6f);
            Assert.AreEqual(.501f, MathUtility.DecibelToLinear(-6f), 1e-3f);
            Assert.AreEqual(-6f, MathUtility.LinearToDecibel(MathUtility.DecibelToLinear(-6f)), 1e-4f);
            Assert.AreEqual(-140f, MathUtility.LinearToDecibel(0f), 1e-4f);
            Assert.AreEqual(-140f, MathUtility.LinearToDecibel(-1f), 1e-4f);
        }

        /// <summary>
        /// <see cref="MathUtility.GreatestCommonDivisor"/> is never negative.
        /// </summary>
        [Test]
        public void GreatestCommonDivisor_NotNegative()
        {
            Assert.AreEqual(6, MathUtility.GreatestCommonDivisor(12, 18));
            Assert.AreEqual(6, MathUtility.GreatestCommonDivisor(-12, 18));
            Assert.AreEqual(5, MathUtility.GreatestCommonDivisor(0, -5));
            Assert.AreEqual(0, MathUtility.GreatestCommonDivisor(0, 0));
        }

        /// <summary>
        /// <see cref="MathUtility.NearestPointClamped"/> clamps to the segment and handles a zero-length segment; v4 returned NaN for it.
        /// </summary>
        [Test]
        public void NearestPointClamped_ClampsAndHandlesZeroLength()
        {
            Assert.AreEqual(new Vector3(2f, 0f, 0f), MathUtility.NearestPointClamped(Vector3.zero, new Vector3(4f, 0f, 0f), new Vector3(2f, 3f, 0f)));
            Assert.AreEqual(new Vector3(4f, 0f, 0f), MathUtility.NearestPointClamped(Vector3.zero, new Vector3(4f, 0f, 0f), new Vector3(9f, 1f, 0f)));
            Assert.AreEqual(Vector3.one, MathUtility.NearestPointClamped(Vector3.one, Vector3.one, Vector3.zero));
        }

        /// <summary>
        /// <see cref="MathUtility.ToSignedAngles"/> wraps every input into <c>[-180, 180]</c>; v4 left values below <c>-180</c>.
        /// </summary>
        [Test]
        public void ToSignedAngles_Wraps()
        {
            Assert.AreEqual(new Vector3(90f, -90f, 180f), MathUtility.ToSignedAngles(new Vector3(-270f, 270f, 180f)));
        }

        /// <summary>
        /// <see cref="MathUtility.SmoothClamp"/> returns a value in the range; v4 returned the normalized value and NaN for an empty range.
        /// </summary>
        [Test]
        public void SmoothClamp_ReturnsValueInRange()
        {
            Assert.AreEqual(5f, MathUtility.SmoothClamp(5f, 0f, 10f), 1e-5f);
            Assert.AreEqual(10f, MathUtility.SmoothClamp(20f, 0f, 10f));
            Assert.AreEqual(3f, MathUtility.SmoothClamp(1f, 3f, 3f));
        }

        /// <summary>
        /// <see cref="MathUtility.Damp(float, float, float, float, float)"/> moves the same distance in one step of a second as in two of half a second.
        /// </summary>
        [Test]
        public void Damp_FrameRateIndependent()
        {
            var _oneStep = MathUtility.Damp(0f, 100f, .25f, 1f, 0f);
            var _twoSteps = MathUtility.Damp(MathUtility.Damp(0f, 100f, .25f, .5f, 0f), 100f, .25f, .5f, 0f);

            Assert.AreEqual(75f, _oneStep, 1e-3f);
            Assert.AreEqual(_oneStep, _twoSteps, 1e-3f);
            Assert.AreEqual(100f, MathUtility.Damp(99.995f, 100f, .5f, .01f));
        }

        /// <summary>
        /// Every <see cref="Easing"/> curve starts at <c>0</c> and ends at <c>1</c>, except <see cref="Easing.SineWave"/>, which returns to <c>0</c>.
        /// </summary>
        [Test]
        public void Easing_Endpoints()
        {
            foreach (var _curve in new System.Func<float, float>[] { Easing.SineIn, Easing.SineOut, Easing.ElasticOut, Easing.BounceOut })
            {
                Assert.AreEqual(0f, _curve(0f), 1e-6f);
                Assert.AreEqual(1f, _curve(1f), 1e-6f);
            }

            Assert.AreEqual(0f, Easing.SineWave(0f), 1e-6f);
            Assert.AreEqual(1f, Easing.SineWave(.5f), 1e-6f);
            Assert.AreEqual(0f, Easing.SineWave(1f), 1e-6f);
            Assert.Greater(Easing.ElasticOut(1f / 3f), 1.29f);
            Assert.AreEqual(1f, Easing.BounceOut(.6f), 1e-5f);
            Assert.AreEqual(.64f, Easing.BounceOut(.4f), 1e-5f);
        }

        /// <summary>
        /// <see cref="FPSCounter"/> starts at the first frame's rate, isn't changed by reads, ignores empty frames, and follows the time constant.
        /// </summary>
        [Test]
        public void FPSCounter_ReadsDontMutate()
        {
            var _counter = new FPSCounter();
            Assert.AreEqual(0f, _counter.Fps);

            _counter.Update(1f / 50f);
            Assert.AreEqual(50f, _counter.Fps, 1e-3f);
            Assert.AreEqual(50, _counter.RoundedFps);
            Assert.AreEqual(50f, _counter.Fps, 1e-3f);

            _counter.Update(0f);
            Assert.AreEqual(50f, _counter.Fps, 1e-3f);

            // One second at 100 fps leaves exp(-1 / 0.5) of the old frame time in the average.
            for (var i = 0; i < 100; i++)
            {
                _counter.Update(1f / 100f);
            }

            Assert.AreEqual(1f / (.01f + .01f * Mathf.Exp(-2f)), _counter.Fps, .5f);
        }

        /// <summary>
        /// <see cref="DebugDraw.Circle"/> rejects fewer than 3 segments and a zero normal.
        /// </summary>
        [Test]
        public void DebugDraw_Circle_ValidatesArguments()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => DebugDraw.Circle(Vector3.zero, Vector3.up, 1f, Color.red, 0f, 2));
            Assert.Throws<System.ArgumentException>(() => DebugDraw.Circle(Vector3.zero, Vector3.zero, 1f, Color.red, 0f));
            Assert.DoesNotThrow(() => DebugDraw.Sphere(Vector3.zero, 1f, Color.red, 0f));
        }

        /// <summary>
        /// <see cref="PlatformDetector"/> returns <see cref="PlatformDetector.Platform.Editor"/> in the editor; v4 returned the active build target's platform.
        /// </summary>
        [Test]
        public void PlatformDetector_Editor()
        {
            Assert.AreEqual(PlatformDetector.Platform.Editor, PlatformDetector.GetCurrentPlatform());
            Assert.AreEqual(PlatformDetector.DeviceFamily.Desktop, PlatformDetector.GetCurrentDeviceFamily());
        }

        /// <summary>
        /// <see cref="Benchmark"/> exposes the elapsed time and the heap growth; <c>default(Benchmark)</c> reports nothing instead of the time since timestamp 0.
        /// </summary>
        [Test]
        public void Benchmark_ElapsedAndAllocated()
        {
            byte[] _bytes;
            System.TimeSpan _elapsed;
            long _heapGrowthBytes;
            string _text;
            bool _hasCollected;
            var _attempts = 0;

            // A garbage collection in between shrinks the heap growth, even below 0 (as documented), so measure again until none ran.
            // Read everything before the check: the asserts below allocate and can start a collection themselves.
            do
            {
                var _collections = System.GC.CollectionCount(0);
                var _benchmark = Benchmark.Start(TimeResolution.Milliseconds);
                _bytes = new byte[1_000_000];
                System.Threading.Thread.Sleep(20);
                _elapsed = _benchmark.Elapsed;
                _heapGrowthBytes = _benchmark.HeapGrowthBytes;
                _text = _benchmark.ToString();
                _hasCollected = System.GC.CollectionCount(0) != _collections;
            }
            while (_hasCollected && ++_attempts < 10);

            Assert.IsFalse(_hasCollected, "A garbage collection ran during every attempt.");
            Assert.GreaterOrEqual(_elapsed.TotalMilliseconds, 15d);
            Assert.GreaterOrEqual(_heapGrowthBytes, _bytes.Length);
            StringAssert.IsMatch(@"^Elapsed: <b>\d+(\.\d+)?</b> ms \| Heap growth: <b>\d+(\.\d+)?</b> KB$", _text);
            Assert.AreEqual(System.TimeSpan.Zero, default(Benchmark).Elapsed);
            Assert.AreEqual(0L, default(Benchmark).HeapGrowthBytes);
            Assert.IsFalse(default(Benchmark).IsStarted);
        }

        /// <summary>
        /// <see cref="Editor.EditorConsole.Clear"/> finds Unity's internal <c>UnityEditor.LogEntries.Clear</c> in this Unity version.
        /// </summary>
        [Test]
        public void EditorConsole_Clear_Resolves()
        {
            Assert.DoesNotThrow(Editor.EditorConsole.Clear);
        }

        /// <summary>
        /// <see cref="CallerInfo.Capture"/> records this method and line; the text names the file, not a guessed class.
        /// </summary>
        [Test]
        public void CallerInfo_CapturesCaller()
        {
            var _info = CallerInfo.Capture(); var _line = LineHere();

            Assert.AreEqual(nameof(CallerInfo_CapturesCaller), _info.MemberName);
            Assert.AreEqual(_line, _info.LineNumber);
            Assert.AreEqual($"UtilitiesTests.cs:{_line} {nameof(CallerInfo_CapturesCaller)}", _info.ToString(false));
            StringAssert.StartsWith($"<a href=\"{_info.FilePath}\" line=\"{_line}\">", _info.ToString(true));
        }

        /// <summary>
        /// Returns the line it is called from.
        /// </summary>
        /// <param name="_Line">Filled in by the compiler.</param>
        /// <returns>The caller's line.</returns>
        private static int LineHere([System.Runtime.CompilerServices.CallerLineNumber] int _Line = 0) => _Line;
        #endregion
    }
}
