using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for <see cref="Vector2Extensions"/> and <see cref="Vector3Extensions"/>.
    /// </summary>
    internal sealed class VectorExtensionsTests
    {
        #region Constants
        /// <summary>
        /// Allowed float error for computed positions.
        /// </summary>
        private const float TOLERANCE = 1e-4f;
        #endregion

        #region Methods
        /// <summary>
        /// <see cref="Vector2Extensions.ComponentMax(IEnumerable{Vector2})"/> seeds from the first element; v4 seeded with <c>0</c> and returned <c>0</c> for all-negative input.
        /// </summary>
        [Test]
        public void ComponentMax_AllNegative_ReturnsLargestComponents()
        {
            var _vectors = new List<Vector2> { new(-3f, -9f), new(-5f, -1f) };

            Assert.AreEqual(new Vector2(-3f, -1f), _vectors.ComponentMax());
            Assert.AreEqual(new Vector2(-3f, -1f), new ReadOnlySpan<Vector2>(_vectors.ToArray()).ComponentMax());
        }

        /// <summary>
        /// <see cref="Vector3Extensions.ComponentMin(IEnumerable{Vector3})"/> seeds from the first element; v4 returned <c>0</c> for all-positive input.
        /// </summary>
        [Test]
        public void ComponentMin_AllPositive_ReturnsSmallestComponents()
        {
            var _vectors = new[] { new Vector3(3f, 9f, 2f), new Vector3(5f, 1f, 4f) };

            Assert.AreEqual(new Vector3(3f, 1f, 2f), ((IEnumerable<Vector3>)_vectors).ComponentMin());
            Assert.AreEqual(new Vector3(3f, 1f, 2f), new ReadOnlySpan<Vector3>(_vectors).ComponentMin());
        }

        /// <summary>
        /// The component min/max methods throw on empty input instead of returning zero.
        /// </summary>
        [Test]
        public void ComponentMax_Empty_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => new List<Vector2>().ComponentMax());
            Assert.Throws<InvalidOperationException>(() => ReadOnlySpan<Vector3>.Empty.ComponentMax());
        }

        /// <summary>
        /// <see cref="Vector3Extensions.Max"/> returns the largest component; v4 always returned <c>x</c>.
        /// </summary>
        [Test]
        public void Max_ReturnsLargestComponent()
        {
            Assert.AreEqual(9f, new Vector3(1f, 5f, 9f).Max());
            Assert.AreEqual(5f, new Vector3(1f, 5f, -9f).Max());
        }

        /// <summary>
        /// <see cref="Vector2Extensions.GetPointAround"/> keeps the radius; v4 dropped Z from a 3D offset and shrank it.
        /// </summary>
        [TestCase(0f, 2f, 0f)]
        [TestCase(90f, 0f, 2f)]
        [TestCase(225f, -1.4142135f, -1.4142135f)]
        public void GetPointAround_Vector2_KeepsRadius(float _AngleDegrees, float _ExpectedX, float _ExpectedY)
        {
            var _point = Vector2.one.GetPointAround(2f, _AngleDegrees);

            Assert.AreEqual(1f + _ExpectedX, _point.x, TOLERANCE);
            Assert.AreEqual(1f + _ExpectedY, _point.y, TOLERANCE);
        }

        /// <summary>
        /// <see cref="Vector3Extensions.GetPointAround"/> returns points at the radius, in the plane perpendicular to the normal.
        /// </summary>
        [Test]
        public void GetPointAround_Vector3_LiesOnCircle()
        {
            var _center = new Vector3(1f, 2f, 3f);
            var _normal = new Vector3(0f, 1f, 1f);

            for (var _angle = 0f; _angle < 360f; _angle += 45f)
            {
                var _offset = _center.GetPointAround(_normal, 2f, _angle) - _center;

                Assert.AreEqual(2f, _offset.magnitude, TOLERANCE);
                Assert.AreEqual(0f, Vector3.Dot(_offset, _normal), TOLERANCE);
            }
        }

        /// <summary>
        /// <see cref="Vector3Extensions.GetPointAround"/> rejects a zero normal.
        /// </summary>
        [Test]
        public void GetPointAround_ZeroNormal_Throws()
        {
            Assert.Throws<ArgumentException>(() => Vector3.zero.GetPointAround(Vector3.zero, 1f, 0f));
        }

        /// <summary>
        /// <see cref="Vector2Extensions.ScreenHeadingTo"/> points <c>0</c> to +X and turns positive towards -Y.
        /// </summary>
        [Test]
        public void ScreenHeadingTo_IsYDownHeading()
        {
            Assert.AreEqual(0f, Vector2.zero.ScreenHeadingTo(Vector2.right), TOLERANCE);
            Assert.AreEqual(90f, Vector2.zero.ScreenHeadingTo(Vector2.down), TOLERANCE);
            Assert.AreEqual(-90f, Vector3.zero.ScreenHeadingTo(Vector3.up), TOLERANCE);
        }

        /// <summary>
        /// <see cref="Vector3Extensions.Get3DLookAtRotation"/> stays finite when the direction is parallel to the up vector and the first fallback cross product is zero; v4 returned NaN.
        /// </summary>
        [Test]
        public void Get3DLookAtRotation_DirectionParallelToUp_IsFiniteAndFacesTarget()
        {
            var _rotation = Vector3.zero.Get3DLookAtRotation(Vector3.right, _Up: Vector3.right);

            Assert.IsFalse(float.IsNaN(_rotation.x) || float.IsNaN(_rotation.y) || float.IsNaN(_rotation.z) || float.IsNaN(_rotation.w));
            Assert.Less(Vector3.Distance(Vector3.right, _rotation * Vector3.forward), TOLERANCE);
        }

        /// <summary>
        /// Both look-at rotations return the default rotation, without a "Look rotation viewing vector is zero" log, when the points are closer than <see cref="Vector3.kEpsilon"/>.
        /// </summary>
        [Test]
        public void GetLookAtRotation_NearlySamePoints_ReturnsDefault()
        {
            var _default = Quaternion.Euler(0f, 45f, 0f);

            Assert.AreEqual(_default, Vector3.zero.Get3DLookAtRotation(new Vector3(0f, 0f, 1e-6f), _DefaultRotation: _default));
            Assert.AreEqual(_default, Vector2.zero.Get2DLookAtRotation(new Vector2(1e-20f, 0f), _DefaultRotation: _default));
            LogAssert.NoUnexpectedReceived();
        }

        /// <summary>
        /// <see cref="Vector3Extensions.Get3DLookAtRotation"/> points the given local axis at the target.
        /// </summary>
        [Test]
        public void Get3DLookAtRotation_LocalAxis_PointsAtTarget()
        {
            var _rotation = Vector3.zero.Get3DLookAtRotation(new Vector3(0f, 0f, -5f), Vector3.right);

            Assert.Less(Vector3.Distance(Vector3.back, _rotation * Vector3.right), TOLERANCE);
        }

        /// <summary>
        /// <see cref="Vector3Extensions.HasReachedTarget"/> measures progress along the movement line only.
        /// </summary>
        [Test]
        public void HasReachedTarget_ProjectsOntoMovementLine()
        {
            var _origin = Vector3.zero;
            var _target = new Vector3(10f, 0f, 0f);

            Assert.IsFalse(new Vector3(4f, 50f, 0f).HasReachedTarget(_origin, _target, .5f));
            Assert.IsTrue(new Vector3(5f, 50f, 0f).HasReachedTarget(_origin, _target, .5f));
            Assert.IsTrue(new Vector3(11f, 0f, 0f).HasReachedTarget(_origin, _target));
            Assert.IsTrue(Vector3.one.HasReachedTarget(_origin, _origin));
        }

        /// <summary>
        /// The Clamp overloads clamp each component between its own bounds.
        /// </summary>
        [Test]
        public void Clamp_ClampsEachComponent()
        {
            Assert.AreEqual(new Vector2(1f, 5f), new Vector2(-2f, 9f).Clamp(new Vector2(1f, 0f), new Vector2(3f, 5f)));
            Assert.AreEqual(new Vector2(0f, 1f), new Vector2(-2f, 9f).Clamp(0f, 1f));
            Assert.AreEqual(new Vector3(1f, 5f, 2f), new Vector3(-2f, 9f, 2f).Clamp(new Vector3(1f, 0f, 0f), new Vector3(3f, 5f, 4f)));
        }

        /// <summary>
        /// The <see cref="Axis"/> operations change only the named components.
        /// </summary>
        [Test]
        public void AxisOperations_ChangeOnlyNamedComponents()
        {
            var _vector3 = new Vector3(1f, 2f, 3f);

            Assert.AreEqual(new Vector3(1f, 12f, 13f), _vector3.Plus(Axis.YZ, 10f));
            Assert.AreEqual(new Vector3(-9f, 2f, -7f), _vector3.Minus(Axis.XZ, 10f));
            Assert.AreEqual(new Vector3(1f, 9f, 3f), _vector3.Set(Axis.Y, new Vector3(7f, 9f, 8f)));
            Assert.AreEqual(new Vector2(4f, 2f), new Vector2(2f, 2f).Operation(Operation.Multiply, Axis.X, 2f));
            Assert.Throws<ArgumentOutOfRangeException>(() => Vector2.one.Plus(Axis.Z, 1f));
        }

        /// <summary>
        /// <see cref="Vector2Extensions.AnyGreaterThan"/> and <see cref="Vector3Extensions.AnyLessThan"/> are true when any component compares true.
        /// </summary>
        [Test]
        public void AnyComparisons_TrueWhenAnyComponentMatches()
        {
            Assert.IsTrue(new Vector2(0f, 5f).AnyGreaterThan(new Vector2(1f, 1f)));
            Assert.IsFalse(new Vector2(0f, 1f).AnyGreaterThan(new Vector2(1f, 1f)));
            Assert.IsTrue(new Vector3(2f, 2f, 0f).AnyLessThan(Vector3.one));
        }
        #endregion
    }
}
