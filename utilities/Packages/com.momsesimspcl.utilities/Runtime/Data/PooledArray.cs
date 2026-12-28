using System;
using System.Buffers;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// An array rented from <see cref="ArrayPool{T}.Shared"/> with the length you asked for, returned to the pool on <see cref="Dispose"/>. <br/>
    /// <i>Use it in a <c>using</c> statement: <c>using var _buffer = PooledArray&lt;int&gt;.Rent(count);</c></i> <br/>
    /// <b>Dispose it exactly once and don't copy it: every copy shares the array, and returning it twice lets two later rents get the same array.</b>
    /// </summary>
    /// <typeparam name="T">The type of the items.</typeparam>
    public readonly struct PooledArray<T> : IDisposable
    {
        #region Fields
        /// <summary>
        /// Whether <see cref="Dispose"/> clears the array before returning it.
        /// </summary>
        private readonly bool clearOnReturn;
        #endregion

        #region Properties
        /// <summary>
        /// The rented array. <br/>
        /// <b>Usually longer than <see cref="Length"/>; the slots after <see cref="Length"/> hold leftovers from earlier rents. Prefer <see cref="AsSpan"/>.</b>
        /// </summary>
        public T[] Array { get; }
        /// <summary>
        /// The length that was asked for.
        /// </summary>
        public int Length { get; }
        /// <summary>
        /// True if <see cref="Length"/> is <c>0</c>, false otherwise.
        /// </summary>
        public bool IsEmpty => this.Length == 0;
        #endregion

        #region Indexer
        /// <summary>
        /// Gets a reference to the item at <c>_Index</c>.
        /// </summary>
        /// <param name="_Index">The index, in <c>[0, <see cref="Length"/>)</c>.</param>
        /// <exception cref="IndexOutOfRangeException">When <c>_Index</c> is outside <c>[0, <see cref="Length"/>)</c>.</exception>
        public ref T this[int _Index] => ref this.AsSpan()[_Index];
        #endregion

        #region Constructors
        /// <summary>
        /// Wraps a rented array.
        /// </summary>
        /// <param name="_Array">The array from <see cref="ArrayPool{T}.Shared"/>.</param>
        /// <param name="_Length">The length that was asked for.</param>
        /// <param name="_ClearOnReturn">Whether <see cref="Dispose"/> clears the array.</param>
        private PooledArray(T[] _Array, int _Length, bool _ClearOnReturn)
        {
            this.Array = _Array;
            this.Length = _Length;
            this.clearOnReturn = _ClearOnReturn;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Rents an array of at least <c>_Length</c> items from <see cref="ArrayPool{T}.Shared"/>.
        /// </summary>
        /// <param name="_Length">The number of items needed.</param>
        /// <param name="_ClearOnReturn">True to clear the array when it is returned, e.g. so it doesn't keep objects alive; false otherwise.</param>
        /// <returns>The <see cref="PooledArray{T}"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <c>_Length</c> is negative.</exception>
        public static PooledArray<T> Rent(int _Length, bool _ClearOnReturn = false)
        {
            if (_Length < 0) throw new ArgumentOutOfRangeException(nameof(_Length), _Length, "Must not be negative.");

            return new PooledArray<T>(ArrayPool<T>.Shared.Rent(_Length), _Length, _ClearOnReturn);
        }

        /// <summary>
        /// Returns the first <see cref="Length"/> items of <see cref="Array"/>.
        /// </summary>
        /// <returns>The items as a <see cref="Span{T}"/>; empty for <c>default</c>.</returns>
        public Span<T> AsSpan()
        {
            return this.Array is null ? Span<T>.Empty : this.Array.AsSpan(0, this.Length);
        }

        /// <summary>
        /// Returns <see cref="Array"/> to <see cref="ArrayPool{T}.Shared"/>. Does nothing for <c>default</c>.
        /// </summary>
        public void Dispose()
        {
            if (this.Array is not null)
            {
                ArrayPool<T>.Shared.Return(this.Array, this.clearOnReturn);
            }
        }

        /// <summary>
        /// Describes the array.
        /// </summary>
        /// <returns>E.g. <c>PooledArray&lt;Int32&gt; Length: 10, Capacity: 16</c>.</returns>
        public override string ToString()
        {
            return $"PooledArray<{typeof(T).Name}> Length: {this.Length}, Capacity: {this.Array?.Length ?? 0}";
        }
        #endregion
    }
}
