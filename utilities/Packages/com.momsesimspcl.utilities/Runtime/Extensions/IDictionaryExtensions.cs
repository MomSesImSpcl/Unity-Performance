using System.Collections.Generic;
using UnityEngine.Pool;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="IDictionary{TKey,TValue}"/>.
    /// </summary>
    // ReSharper disable once InconsistentNaming
    public static class IDictionaryExtensions
    {
        #region Methods
        /// <summary>
        /// Sets every entry to <paramref name="_Value"/>. <br/>
        /// <i>The keys are copied into a pooled list first, because changing values while enumerating throws on some runtimes.</i>
        /// </summary>
        /// <param name="_Dictionary">The dictionary to change.</param>
        /// <param name="_Value">The value for every key.</param>
        /// <typeparam name="K">The key type.</typeparam>
        /// <typeparam name="V">The value type.</typeparam>
        public static void SetAll<K, V>(this IDictionary<K, V> _Dictionary, V _Value)
        {
            using (ListPool<K>.Get(out var _keys))
            {
                _keys.AddRange(_Dictionary.Keys);

                foreach (var _key in _keys)
                {
                    _Dictionary[_key] = _Value;
                }
            }
        }

        /// <summary>
        /// Returns the summed length of all value arrays. <br/>
        /// <i>Not the number of entries: that is <see cref="ICollection{T}.Count"/>.</i>
        /// </summary>
        /// <param name="_Dictionary">The dictionary to count.</param>
        /// <typeparam name="K">The key type.</typeparam>
        /// <typeparam name="V">The element type of the value arrays.</typeparam>
        /// <returns>The total number of array elements.</returns>
        public static int TotalValueLength<K, V>(this IDictionary<K, V[]> _Dictionary)
        {
            var _total = 0;

            foreach (var _values in _Dictionary.Values)
            {
                _total += _values.Length;
            }

            return _total;
        }
        #endregion
    }
}
