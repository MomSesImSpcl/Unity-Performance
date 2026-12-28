using System;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="Range"/>.
    /// </summary>
    public static class RangeExtensions
    {
        #region Methods
        /// <summary>
        /// Lets <c>foreach</c> iterate over this <see cref="Range"/>: <c>foreach (var i in 2..5)</c> yields <c>2</c>, <c>3</c> and <c>4</c>. <br/>
        /// <b>Throws for indices counted from the end (<c>^</c>), including an open end (<c>2..</c>), because they need a length; use <see cref="Iterate"/> for those.</b>
        /// </summary>
        /// <param name="_Range">The <see cref="Range"/> to iterate over; the end is exclusive.</param>
        /// <returns>An <see cref="IntEnumerator"/> over the values of <paramref name="_Range"/>.</returns>
        /// <exception cref="ArgumentException">When the start or end of <paramref name="_Range"/> is counted from the end.</exception>
        public static IntEnumerator GetEnumerator(this Range _Range)
        {
            if (_Range.Start.IsFromEnd || _Range.End.IsFromEnd)
            {
                throw new ArgumentException($"{_Range} counts from the end and needs a length; use {nameof(Iterate)}(length) instead.", nameof(_Range));
            }

            return new IntEnumerator(_Range.Start.Value, _Range.End.Value);
        }

        /// <summary>
        /// Iterates over this <see cref="Range"/> within a sequence of the given length, resolving indices counted from the end: <br/>
        /// <c>foreach (var i in (^3..).Iterate(10))</c> yields <c>7</c>, <c>8</c> and <c>9</c>.
        /// </summary>
        /// <param name="_Range">The <see cref="Range"/> to iterate over; the end is exclusive.</param>
        /// <param name="_Length">The length of the sequence the <see cref="Range"/> applies to.</param>
        /// <returns>An <see cref="IntEnumerator"/> over the resolved values of <paramref name="_Range"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Range"/> falls outside <c>0</c> to <paramref name="_Length"/>.</exception>
        public static IntEnumerator Iterate(this Range _Range, int _Length)
        {
            var (_offset, _count) = _Range.GetOffsetAndLength(_Length);
            return new IntEnumerator(_offset, _offset + _count);
        }
        #endregion
    }
}
