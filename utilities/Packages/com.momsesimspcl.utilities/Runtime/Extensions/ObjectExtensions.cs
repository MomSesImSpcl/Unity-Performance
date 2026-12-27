#nullable enable
using System;
using System.Runtime.CompilerServices;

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
        /// <param name="_CombinedBindingFlags">The flags to find the field with.</param>
        /// <typeparam name="V">The <see cref="Type"/> of the field.</typeparam>
        /// <returns>The value of the field.</returns>
        /// <exception cref="InvalidOperationException">When there is no such field; the message lists every field there is.</exception>
        /// <exception cref="InvalidCastException">When the value isn't a <typeparamref name="V"/>.</exception>
        public static V? GetFieldValue<V>(this object _Instance, string _FieldName, CombinedBindingFlags _CombinedBindingFlags = CombinedBindingFlags.All)
        {
            return TypeExtensions.GetMemberValue<V>(_Instance.GetType(), _Instance, _FieldName, _CombinedBindingFlags.AsBindingFlags(), true);
        }

        /// <summary>
        /// Gets the value of a field through reflection, searched in <paramref name="_DeclaringType"/>. <br/>
        /// <i>Use it to read a private field of a base class.</i>
        /// </summary>
        /// <param name="_Instance">The object that holds the field.</param>
        /// <param name="_DeclaringType">The <see cref="Type"/> that declares the field, <paramref name="_Instance"/>'s own or a base class.</param>
        /// <param name="_FieldName">The name of the field.</param>
        /// <param name="_CombinedBindingFlags">The flags to find the field with.</param>
        /// <typeparam name="V">The <see cref="Type"/> of the field.</typeparam>
        /// <returns>The value of the field.</returns>
        /// <exception cref="InvalidOperationException">When there is no such field; the message lists every field there is.</exception>
        /// <exception cref="InvalidCastException">When the value isn't a <typeparamref name="V"/>.</exception>
        public static V? GetFieldValue<V>(this object _Instance, Type _DeclaringType, string _FieldName, CombinedBindingFlags _CombinedBindingFlags = CombinedBindingFlags.All)
        {
            return TypeExtensions.GetMemberValue<V>(_DeclaringType, _Instance, _FieldName, _CombinedBindingFlags.AsBindingFlags(), true);
        }

        /// <summary>
        /// Gets the value of a property through reflection, searched in the runtime <see cref="Type"/> of <paramref name="_Instance"/>. <br/>
        /// <i>Lookups are cached; the value of a struct property is boxed.</i>
        /// </summary>
        /// <param name="_Instance">The object that holds the property.</param>
        /// <param name="_PropertyName">The name of the property.</param>
        /// <param name="_CombinedBindingFlags">The flags to find the property with.</param>
        /// <typeparam name="V">The <see cref="Type"/> of the property.</typeparam>
        /// <returns>The value of the property.</returns>
        /// <exception cref="InvalidOperationException">When there is no such property; the message lists every property there is.</exception>
        /// <exception cref="InvalidCastException">When the value isn't a <typeparamref name="V"/>.</exception>
        public static V? GetPropertyValue<V>(this object _Instance, string _PropertyName, CombinedBindingFlags _CombinedBindingFlags = CombinedBindingFlags.All)
        {
            return TypeExtensions.GetMemberValue<V>(_Instance.GetType(), _Instance, _PropertyName, _CombinedBindingFlags.AsBindingFlags(), false);
        }

        /// <summary>
        /// Gets the value of a property through reflection, searched in <paramref name="_DeclaringType"/>.
        /// </summary>
        /// <param name="_Instance">The object that holds the property.</param>
        /// <param name="_DeclaringType">The <see cref="Type"/> that declares the property, <paramref name="_Instance"/>'s own or a base class.</param>
        /// <param name="_PropertyName">The name of the property.</param>
        /// <param name="_CombinedBindingFlags">The flags to find the property with.</param>
        /// <typeparam name="V">The <see cref="Type"/> of the property.</typeparam>
        /// <returns>The value of the property.</returns>
        /// <exception cref="InvalidOperationException">When there is no such property; the message lists every property there is.</exception>
        /// <exception cref="InvalidCastException">When the value isn't a <typeparamref name="V"/>.</exception>
        public static V? GetPropertyValue<V>(this object _Instance, Type _DeclaringType, string _PropertyName, CombinedBindingFlags _CombinedBindingFlags = CombinedBindingFlags.All)
        {
            return TypeExtensions.GetMemberValue<V>(_DeclaringType, _Instance, _PropertyName, _CombinedBindingFlags.AsBindingFlags(), false);
        }

        /// <summary>
        /// Reinterprets this reference as <typeparamref name="T"/> with <see cref="Unsafe.As{T}(object)"/>, without a type check. <br/>
        /// <b>Only use it when <paramref name="_Object"/> is known to be a <typeparamref name="T"/>; anything else corrupts memory.</b>
        /// </summary>
        /// <param name="_Object">The object to reinterpret.</param>
        /// <typeparam name="T">The reference type to treat <paramref name="_Object"/> as.</typeparam>
        /// <returns>The same reference, typed as <typeparamref name="T"/>.</returns>
        public static T UnsafeAs<T>(this object _Object) where T : class
        {
            return Unsafe.As<T>(_Object);
        }
        #endregion
    }
}
