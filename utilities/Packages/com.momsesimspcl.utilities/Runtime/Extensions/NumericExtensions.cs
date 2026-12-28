using System;
using System.Globalization;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for primitive numeric types.
    /// </summary>
    public static class NumericExtensions
    {
        #region Constants
        /// <summary>
        /// Custom numeric format that prints every significant fractional digit and nothing after it. <br/>
        /// <i>28 places cover <see cref="decimal"/>; <see cref="float"/> and <see cref="double"/> stop at their own precision.</i>
        /// </summary>
        private const string NO_TRAILING_ZEROS_FORMAT = "0.############################";
        #endregion

        #region Methods
        /// <summary>
        /// Formats this number without trailing zeros in the fractional part, and without a decimal separator when there is no fractional part. <br/>
        /// <i>Integer digits are kept: <c>100</c> prints as <c>"100"</c>, <c>1.50</c> as <c>"1.5"</c>.</i> <br/>
        /// <b>Allocates the returned <see cref="string"/>.</b>
        /// </summary>
        /// <param name="_Number">The number to format.</param>
        /// <param name="_FormatProvider">Supplies the decimal separator. <c>null</c> uses <see cref="CultureInfo.InvariantCulture"/>.</param>
        /// <typeparam name="T">A primitive numeric type, such as <see cref="float"/>, <see cref="double"/>, <see cref="decimal"/> or <see cref="int"/>.</typeparam>
        /// <returns><paramref name="_Number"/> as a <see cref="string"/> without trailing zeros.</returns>
        public static string TrimTrailingZero<T>(this T _Number, IFormatProvider _FormatProvider = null) where T : unmanaged, IFormattable
        {
            return _Number.ToString(NO_TRAILING_ZEROS_FORMAT, _FormatProvider ?? CultureInfo.InvariantCulture);
        }
        #endregion
    }
}
