using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for <see cref="OscillationSettings"/> and the <c>Oscillate</c> extensions.
    /// </summary>
    internal sealed class OscillationTests
    {
        #region Constants
        /// <summary>
        /// Allowed float error.
        /// </summary>
        private const float TOLERANCE = 1e-5f;
        #endregion

        #region Methods
        /// <summary>
        /// Every axis stays within its amplitude.
        /// </summary>
        [Test]
        public void Evaluate_StaysWithinAmplitude()
        {
            var _settings = new OscillationSettings(2f, new Vector3(1f, 3f, .5f), new Vector3(1.3f, 1.7f, 1.1f));

            for (var _time = 0f; _time < 30f; _time += .37f)
            {
                var _offset = _settings.Evaluate(_time);

                Assert.LessOrEqual(Mathf.Abs(_offset.x), 1f + TOLERANCE);
                Assert.LessOrEqual(Mathf.Abs(_offset.y), 3f + TOLERANCE);
                Assert.LessOrEqual(Mathf.Abs(_offset.z), .5f + TOLERANCE);
            }
        }

        /// <summary>
        /// <see cref="OscillationSettings.Invert"/> mirrors the offset.
        /// </summary>
        [Test]
        public void Invert_MirrorsOffset()
        {
            var _normal = OscillationSettings.Default;
            var _inverted = new OscillationSettings(_normal.Speed, _normal.Amplitude, _normal.Frequency, _normal.NoiseScale, _Invert: true);

            Assert.Less(Vector3.Distance(_normal.Evaluate(1.234f), -_inverted.Evaluate(1.234f)), TOLERANCE);
        }

        /// <summary>
        /// Halfway through the fade-in the offset is half of the full offset; at the start and before it the offset is zero.
        /// </summary>
        [Test]
        public void FadeIn_ScalesOffset()
        {
            var _full = OscillationSettings.Default;
            var _fading = new OscillationSettings(_full.Speed, _full.Amplitude, _full.Frequency, _full.NoiseScale, 4f);

            Assert.Less(Vector3.Distance(_full.Evaluate(2f) * .5f, _fading.Evaluate(2f)), TOLERANCE);
            Assert.AreEqual(Vector3.zero, _fading.Evaluate(0f));
            Assert.AreEqual(Vector3.zero, _full.Evaluate(-1f));
        }

        /// <summary>
        /// Without a fade-in the offset at time <c>0</c> is finite; v4 divided by a zero fade-in duration and returned NaN.
        /// </summary>
        [Test]
        public void NoFadeIn_IsFiniteAtStart()
        {
            var _offset = new float3(1f, 2f, 3f).Oscillate(0f, OscillationSettings.Default);

            Assert.IsTrue(math.all(math.isfinite(_offset)));
        }

        /// <summary>
        /// An inverted <see cref="float"/> oscillation stays around the original value; v4 negated the value itself.
        /// </summary>
        [Test]
        public void Float_Inverted_StaysAroundValue()
        {
            var _settings = new OscillationSettings(1f, Vector3.one, Vector3.one, _Invert: true);

            for (var _time = 0f; _time < 10f; _time += .5f)
            {
                Assert.AreEqual(10f, 10f.Oscillate(_time, _settings), 1f + TOLERANCE);
            }
        }

        /// <summary>
        /// <see cref="Vector3"/> oscillation moves Z too; v4 only moved X and Y.
        /// </summary>
        [Test]
        public void Vector3_OscillatesZ()
        {
            var _moved = false;

            for (var _time = .1f; _time < 10f && !_moved; _time += .5f)
            {
                _moved = Mathf.Abs(Vector3.zero.Oscillate(_time, OscillationSettings.Default).z) > TOLERANCE;
            }

            Assert.IsTrue(_moved);
        }

        /// <summary>
        /// The same time gives the same result, and <see cref="Vector2"/> uses the X and Y axes of <see cref="OscillationSettings.Evaluate"/>.
        /// </summary>
        [Test]
        public void Oscillate_IsDeterministicAndMatchesEvaluate()
        {
            var _settings = OscillationSettings.Default;
            var _offset = _settings.Evaluate(3.5f);

            Assert.AreEqual(Vector2.one.Oscillate(3.5f, _settings), Vector2.one.Oscillate(3.5f, _settings));
            Assert.AreEqual(Vector2.one + (Vector2)_offset, Vector2.one.Oscillate(3.5f, _settings));
            Assert.AreEqual(5f + _offset.x, 5f.Oscillate(3.5f, _settings));
        }
        #endregion
    }
}
