using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for <see cref="QuaternionExtensions"/>, <see cref="Vector4Extensions"/> and <see cref="Float3Extensions.EulerDegreesToQuaternion"/>.
    /// </summary>
    internal sealed class QuaternionExtensionsTests
    {
        #region Constants
        /// <summary>
        /// Largest angle in degrees between two rotations that still counts as equal.
        /// </summary>
        private const float TOLERANCE_DEGREES = .01f;
        #endregion

        #region Methods
        /// <summary>
        /// Asserts that both rotations describe the same orientation, whatever their sign or Euler representation.
        /// </summary>
        /// <param name="_Expected">The expected rotation.</param>
        /// <param name="_Actual">The actual rotation.</param>
        private static void AssertSameRotation(Quaternion _Expected, Quaternion _Actual)
        {
            Assert.Less(Quaternion.Angle(_Expected, _Actual), TOLERANCE_DEGREES, $"Expected {_Expected.eulerAngles}, got {_Actual.eulerAngles}.");
        }

        /// <summary>
        /// <see cref="QuaternionExtensions.WithZ"/> sets Z; v4 set Y instead.
        /// </summary>
        [Test]
        public void WithZ_SetsZAngle()
        {
            AssertSameRotation(Quaternion.Euler(10f, 20f, 45f), Quaternion.Euler(10f, 20f, 30f).WithZ(45f));
        }

        /// <summary>
        /// <see cref="QuaternionExtensions.WithXY"/> builds the rotation in one step; v4 set the angles one after another and Unity's re-decomposition after X past <c>90</c> changed the result.
        /// </summary>
        [Test]
        public void WithXY_XPast90_MatchesEuler()
        {
            AssertSameRotation(Quaternion.Euler(100f, 0f, 30f), Quaternion.Euler(0f, 50f, 30f).WithXY(100f, 0f));
        }

        /// <summary>
        /// <see cref="QuaternionExtensions.Plus"/> on every <see cref="Axis"/> matches adding to the Euler angles.
        /// </summary>
        [TestCase(Axis.X, 25f, 20f, 30f)]
        [TestCase(Axis.Y, 10f, 35f, 30f)]
        [TestCase(Axis.Z, 10f, 20f, 45f)]
        [TestCase(Axis.XY, 25f, 35f, 30f)]
        [TestCase(Axis.XZ, 25f, 20f, 45f)]
        [TestCase(Axis.YZ, 10f, 35f, 45f)]
        [TestCase(Axis.XYZ, 25f, 35f, 45f)]
        public void Plus_MatchesEulerAddition(Axis _Axis, float _ExpectedX, float _ExpectedY, float _ExpectedZ)
        {
            var _actual = Quaternion.Euler(10f, 20f, 30f).Plus(_Axis, 15f);
            AssertSameRotation(Quaternion.Euler(_ExpectedX, _ExpectedY, _ExpectedZ), _actual);
        }

        /// <summary>
        /// <see cref="QuaternionExtensions.Minus"/> undoes <see cref="QuaternionExtensions.Plus"/> on the exact Y and Z paths.
        /// </summary>
        [Test]
        public void Minus_UndoesPlus()
        {
            var _source = Quaternion.Euler(10f, 20f, 30f);

            AssertSameRotation(_source, _source.Plus(Axis.Y, 40f).Minus(Axis.Y, 40f));
            AssertSameRotation(_source, _source.Plus(Axis.Z, 40f).Minus(Axis.Z, 40f));
        }

        /// <summary>
        /// <see cref="QuaternionExtensions.Set"/> keeps the angles it doesn't set.
        /// </summary>
        [Test]
        public void Set_KeepsOtherAngles()
        {
            AssertSameRotation(Quaternion.Euler(10f, 90f, 30f), Quaternion.Euler(10f, 20f, 30f).Set(Axis.Y, 90f));
        }

        /// <summary>
        /// <see cref="QuaternionExtensions.ToVector4"/> and <see cref="Vector4Extensions.ToQuaternion"/> round-trip the components.
        /// </summary>
        [Test]
        public void ToVector4_ToQuaternion_RoundTrips()
        {
            var _rotation = Quaternion.Euler(10f, 20f, 30f);
            Assert.AreEqual(_rotation, _rotation.ToVector4().ToQuaternion());
        }

        /// <summary>
        /// <see cref="Float3Extensions.EulerDegreesToQuaternion"/> matches <see cref="Quaternion.Euler(float, float, float)"/>.
        /// </summary>
        [Test]
        public void EulerDegreesToQuaternion_MatchesQuaternionEuler()
        {
            AssertSameRotation(Quaternion.Euler(10f, 20f, 30f), new float3(10f, 20f, 30f).EulerDegreesToQuaternion());
        }
        #endregion
    }
}
