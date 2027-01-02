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
        #endregion
    }
}
