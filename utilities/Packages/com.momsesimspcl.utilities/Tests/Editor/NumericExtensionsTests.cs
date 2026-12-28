using System.Globalization;
using NUnit.Framework;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for <see cref="BoolExtensions"/>, <see cref="IntExtensions"/>, <see cref="NumericExtensions"/>, <see cref="RectExtensions"/> and <see cref="ColorExtensions"/>.
    /// </summary>
    internal sealed class NumericExtensionsTests
    {
        #region Enums
        /// <summary>
        /// <see cref="byte"/>-backed <see cref="System.Enum"/> for <see cref="IntExtensions.AsEnum{T}"/>.
        /// </summary>
        private enum ByteEnum : byte { A = 1, B = 200 }

        /// <summary>
        /// <see cref="long"/>-backed <see cref="System.Enum"/> for <see cref="IntExtensions.AsEnum{T}"/>.
        /// </summary>
        private enum LongEnum : long { Negative = -5, Positive = 7 }
        #endregion

        #region Methods
        /// <summary>
        /// <see cref="BoolExtensions.ToSign"/> maps <c>true</c> to <c>1</c> and <c>false</c> to <c>-1</c>.
        /// </summary>
        [Test]
        public void ToSign_MapsTrueToOneAndFalseToMinusOne()
        {
            Assert.AreEqual(1, true.ToSign());
            Assert.AreEqual(-1, false.ToSign());
        }

        /// <summary>
        /// <see cref="IntExtensions.AsEnum{T}"/> keeps the value for 1-byte and 8-byte enums; v4 read garbage high bits for <see cref="long"/> enums.
        /// </summary>
        [Test]
        public void AsEnum_NonIntUnderlyingTypes_KeepValue()
        {
            Assert.AreEqual(ByteEnum.B, 200.AsEnum<ByteEnum>());
            Assert.AreEqual(LongEnum.Negative, (-5).AsEnum<LongEnum>());
            Assert.AreEqual(LongEnum.Positive, 7.AsEnum<LongEnum>());
        }

        /// <summary>
        /// <see cref="NumericExtensions.TrimTrailingZero{T}"/> keeps integer digits and removes only fractional trailing zeros; v4 turned <c>100</c> into <c>"1"</c>.
        /// </summary>
        [TestCase(100f, "100")]
        [TestCase(1.5f, "1.5")]
        [TestCase(0.1f, "0.1")]
        [TestCase(-2.25f, "-2.25")]
        [TestCase(0f, "0")]
        public void TrimTrailingZero_Float_KeepsSignificantDigits(float _Number, string _Expected)
        {
            Assert.AreEqual(_Expected, _Number.TrimTrailingZero());
        }

        /// <summary>
        /// <see cref="NumericExtensions.TrimTrailingZero{T}"/> works for <see cref="decimal"/> and <see cref="int"/>.
        /// </summary>
        [Test]
        public void TrimTrailingZero_DecimalAndInt_KeepsSignificantDigits()
        {
            Assert.AreEqual("1.25", 1.2500m.TrimTrailingZero());
            Assert.AreEqual("1000", 1000.TrimTrailingZero());
        }

        /// <summary>
        /// <see cref="NumericExtensions.TrimTrailingZero{T}"/> uses the culture's decimal separator and never leaves it dangling; v4 printed <c>"5,"</c> in de-DE.
        /// </summary>
        [Test]
        public void TrimTrailingZero_Culture_UsesCultureSeparator()
        {
            var _german = CultureInfo.GetCultureInfo("de-DE");

            Assert.AreEqual("1,5", 1.5f.TrimTrailingZero(_german));
            Assert.AreEqual("5", 5f.TrimTrailingZero(_german));
        }

        /// <summary>
        /// <see cref="RectExtensions.Extents"/> is half the size.
        /// </summary>
        [Test]
        public void Extents_IsHalfTheSize()
        {
            Assert.AreEqual(new Vector2(2f, 3f), new Rect(10f, 10f, 4f, 6f).Extents());
        }

        /// <summary>
        /// <see cref="ColorExtensions.WithAlpha"/> changes only the alpha.
        /// </summary>
        [Test]
        public void WithAlpha_ChangesOnlyAlpha()
        {
            Assert.AreEqual(new Color(.1f, .2f, .3f, .5f), new Color(.1f, .2f, .3f, 1f).WithAlpha(.5f));
        }
        #endregion
    }
}
