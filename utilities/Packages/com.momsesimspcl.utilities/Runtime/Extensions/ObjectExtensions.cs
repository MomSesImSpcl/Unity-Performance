#nullable enable
using System;
using System.Reflection;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="object"/>.
    /// </summary>
    public static class ObjectExtensions
    {
        #region Methods
        /// <summary>
        /// Gets the value of a field through reflection, searched in the runtime <see cref="Type"/> of <paramref name="_Instance"/>. <br/>
        /// <i>Lookups are cached; the value of a struct field is boxed.</i>
        /// </summary>
        /// <param name="_Instance">The object that holds the field.</param>
        /// <param name="_FieldName">The name of the field.</param>
        /// <param name="_BindingFlags">The flags to find the field with.</param>
        /// <typeparam name="V">The <see cref="Type"/> of the field.</typeparam>
        /// <returns>The value of the field.</returns>
        /// <exception cref="InvalidOperationException">When there is no such field; the message lists every field there is.</exception>
        /// <exception cref="InvalidCastException">When the value isn't a <typeparamref name="V"/>.</exception>
        public static V? GetFieldValue<V>(this object _Instance, string _FieldName, BindingFlags _BindingFlags = TypeExtensions.ALL_MEMBERS)
        {
            return TypeExtensions.GetMemberValue<V>(_Instance.GetType(), _Instance, _FieldName, _BindingFlags, true);
        }

        /// <summary>
        /// Gets the value of a property through reflection, searched in the runtime <see cref="Type"/> of <paramref name="_Instance"/>. <br/>
        /// <i>Lookups are cached; the value of a struct property is boxed.</i>
        /// </summary>
        /// <param name="_Instance">The object that holds the property.</param>
        /// <param name="_PropertyName">The name of the property.</param>
        /// <param name="_BindingFlags">The flags to find the property with.</param>
        /// <typeparam name="V">The <see cref="Type"/> of the property.</typeparam>
        /// <returns>The value of the property.</returns>
        /// <exception cref="InvalidOperationException">When there is no such property; the message lists every property there is.</exception>
        /// <exception cref="InvalidCastException">When the value isn't a <typeparamref name="V"/>.</exception>
        public static V? GetPropertyValue<V>(this object _Instance, string _PropertyName, BindingFlags _BindingFlags = TypeExtensions.ALL_MEMBERS)
        {
            return TypeExtensions.GetMemberValue<V>(_Instance.GetType(), _Instance, _PropertyName, _BindingFlags, false);
        }
        #endregion
    }
}
