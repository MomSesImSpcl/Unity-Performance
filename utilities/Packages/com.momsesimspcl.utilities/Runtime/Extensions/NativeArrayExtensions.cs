using System;
using Unity.Collections;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="NativeArray{T}"/>.
    /// </summary>
    public static class NativeArrayExtensions
    {
        #region Methods
        /// <summary>
        /// Fills every slot with a new value from <paramref name="_Factory"/>. <br/>
        /// <i>Managed code: the <see cref="Func{TResult}"/> can't run inside Burst-compiled jobs.</i>
        /// </summary>
        /// <param name="_NativeArray">The array to fill.</param>
        /// <param name="_Factory">Called once per slot.</param>
        /// <typeparam name="T">The element type.</typeparam>
        /// <returns><paramref name="_NativeArray"/>.</returns>
        public static NativeArray<T> Populate<T>(this NativeArray<T> _NativeArray, Func<T> _Factory) where T : struct
        {
            for (var _i = 0; _i < _NativeArray.Length; _i++)
            {
                _NativeArray[_i] = _Factory();
            }

            return _NativeArray;
        }
        #endregion
    }
}
