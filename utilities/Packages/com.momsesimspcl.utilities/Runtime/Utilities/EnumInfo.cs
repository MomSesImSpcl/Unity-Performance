using System;
using System.Collections.Generic;
using System.Reflection;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Cached information about the <see cref="Enum"/> <typeparamref name="E"/>, built once per type on first use. <br/>
    /// <i>Replaces <c>Type.GetEnumCount</c> and <c>Type.GetEnumValues&lt;T&gt;</c>, which allocated an array per call.</i>
    /// </summary>
    /// <typeparam name="E">The <see cref="Enum"/> type.</typeparam>
    public static class EnumInfo<E> where E : unmanaged, Enum
    {
        #region Fields
        /// <summary>
        /// Every value, in the order of <see cref="Enum.GetValues"/>.
        /// </summary>
        private static readonly E[] values = (E[])Enum.GetValues(typeof(E));

        /// <summary>
        /// The name of every defined value; a value with several names keeps one of them.
        /// </summary>
        internal static readonly Dictionary<E, string> Names = CreateNames();
        #endregion

        #region Properties
        /// <summary>
        /// The number of names <typeparamref name="E"/> declares, like <c>Enum.GetValues(typeof(E)).Length</c>.
        /// </summary>
        public static int Count => values.Length;

        /// <summary>
        /// Every value, in the order of <see cref="Enum.GetValues"/>, without a copy.
        /// </summary>
        public static ReadOnlySpan<E> Values => values;
        #endregion

        #region Methods
        /// <summary>
        /// Builds <see cref="Names"/>.
        /// </summary>
        /// <returns>The name of every defined value.</returns>
        private static Dictionary<E, string> CreateNames()
        {
            var _names = new Dictionary<E, string>();

            foreach (var _field in typeof(E).GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                _names.TryAdd((E)_field.GetValue(null), _field.Name);
            }

            return _names;
        }
        #endregion
    }
}
