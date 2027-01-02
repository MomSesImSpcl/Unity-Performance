#nullable enable
using System;
using System.Collections.Concurrent;
using System.Reflection;
using Unity.Collections.LowLevel.Unsafe;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for any type: field pointers and reflection setters.
    /// </summary>
    public static class GenericExtensions
    {
        #region Fields
        /// <summary>
        /// The offset of every field asked for so far, from <see cref="UnsafeUtility.GetFieldOffset"/>.
        /// </summary>
        private static readonly ConcurrentDictionary<FieldInfo, int> fieldOffsets = new();
        #endregion

        #region Methods
        /// <summary>
        /// Returns a pointer to a field of this struct, from <see cref="UnsafeUtility.AddressOf{T}"/> and the cached field offset. <br/>
        /// <i>Works under IL2CPP; no Reflection.Emit.</i> <br/>
        /// <b>The pointer is only valid while the struct stays where it is: a local or memory you pinned. A struct inside a class or an array can be moved by the GC, so pin its owner (<c>fixed</c>) for as long as you use the pointer.</b>
        /// </summary>
        /// <param name="_Instance">The struct that holds the field.</param>
        /// <param name="_FieldName">The name of an instance field of <typeparamref name="T"/>, public or not.</param>
        /// <typeparam name="T">The struct type.</typeparam>
        /// <returns>The address of the field.</returns>
        /// <exception cref="ArgumentException">When <typeparamref name="T"/> has no such instance field.</exception>
        public static unsafe void* GetPointer<T>(this ref T _Instance, string _FieldName) where T : struct
        {
            return (byte*)UnsafeUtility.AddressOf(ref _Instance) + GetFieldOffset(typeof(T), FindField(typeof(T), _FieldName));
        }

        /// <summary>
        /// Returns a pointer to a field of this struct, from <see cref="UnsafeUtility.AddressOf{T}"/> and the cached field offset. <br/>
        /// <i>Works under IL2CPP; no Reflection.Emit.</i> <br/>
        /// <b>The pointer is only valid while the struct stays where it is: a local or memory you pinned. A struct inside a class or an array can be moved by the GC, so pin its owner (<c>fixed</c>) for as long as you use the pointer.</b>
        /// </summary>
        /// <param name="_Instance">The struct that holds the field.</param>
        /// <param name="_FieldInfo">An instance field declared in <typeparamref name="T"/>.</param>
        /// <typeparam name="T">The struct type.</typeparam>
        /// <returns>The address of the field.</returns>
        /// <exception cref="ArgumentException">When <paramref name="_FieldInfo"/> is static or not a field of <typeparamref name="T"/>.</exception>
        public static unsafe void* GetPointer<T>(this ref T _Instance, FieldInfo _FieldInfo) where T : struct
        {
            return (byte*)UnsafeUtility.AddressOf(ref _Instance) + GetFieldOffset(typeof(T), _FieldInfo);
        }

        /// <summary>
        /// Sets the value of a field of this object through reflection, searched in its runtime <see cref="Type"/>. <br/>
        /// <i>Lookups are cached.</i>
        /// </summary>
        /// <param name="_Instance">The object that holds the field.</param>
        /// <param name="_FieldName">The name of the field.</param>
        /// <param name="_Value">The value to set.</param>
        /// <param name="_BindingFlags">The flags to find the field with.</param>
        /// <typeparam name="T">The class type.</typeparam>
        /// <typeparam name="V">The <see cref="Type"/> of the field.</typeparam>
        /// <returns>True if the field was found and set, false otherwise.</returns>
        public static bool SetFieldValue<T,V>(this T _Instance, string _FieldName, V _Value, BindingFlags _BindingFlags = TypeExtensions.ALL_MEMBERS) where T : class
        {
            return TypeExtensions.SetMemberValue(_Instance.GetType(), _Instance, _FieldName, _Value, _BindingFlags, true);
        }

        /// <summary>
        /// Sets the value of a field of this struct through reflection. <br/>
        /// <i>The struct is boxed, set and copied back, so the caller's variable changes.</i>
        /// </summary>
        /// <param name="_Instance">The struct that holds the field.</param>
        /// <param name="_FieldName">The name of the field.</param>
        /// <param name="_Value">The value to set.</param>
        /// <param name="_BindingFlags">The flags to find the field with.</param>
        /// <typeparam name="T">The struct type.</typeparam>
        /// <typeparam name="V">The <see cref="Type"/> of the field.</typeparam>
        /// <returns>True if the field was found and set, false otherwise.</returns>
        public static bool SetFieldValue<T,V>(this ref T _Instance, string _FieldName, V _Value, BindingFlags _BindingFlags = TypeExtensions.ALL_MEMBERS) where T : struct
        {
            object _boxed = _Instance;
            var _set = TypeExtensions.SetMemberValue(typeof(T), _boxed, _FieldName, _Value, _BindingFlags, true);
            _Instance = (T)_boxed;
            return _set;
        }

        /// <summary>
        /// Sets the value of a property of this object through reflection, searched in its runtime <see cref="Type"/>. <br/>
        /// <i>A read-only auto-property is set through its backing field. Lookups are cached.</i>
        /// </summary>
        /// <param name="_Instance">The object that holds the property.</param>
        /// <param name="_PropertyName">The name of the property.</param>
        /// <param name="_Value">The value to set.</param>
        /// <param name="_BindingFlags">The flags to find the property with.</param>
        /// <typeparam name="T">The class type.</typeparam>
        /// <typeparam name="V">The <see cref="Type"/> of the property.</typeparam>
        /// <returns>True if the property was found and set, false otherwise.</returns>
        /// <exception cref="InvalidOperationException">When the property has no setter and no backing field.</exception>
        public static bool SetPropertyValue<T,V>(this T _Instance, string _PropertyName, V _Value, BindingFlags _BindingFlags = TypeExtensions.ALL_MEMBERS) where T : class
        {
            return TypeExtensions.SetMemberValue(_Instance.GetType(), _Instance, _PropertyName, _Value, _BindingFlags, false);
        }

        /// <summary>
        /// Sets the value of a property of this struct through reflection. <br/>
        /// <i>A read-only auto-property is set through its backing field. The struct is boxed, set and copied back, so the caller's variable changes.</i>
        /// </summary>
        /// <param name="_Instance">The struct that holds the property.</param>
        /// <param name="_PropertyName">The name of the property.</param>
        /// <param name="_Value">The value to set.</param>
        /// <param name="_BindingFlags">The flags to find the property with.</param>
        /// <typeparam name="T">The struct type.</typeparam>
        /// <typeparam name="V">The <see cref="Type"/> of the property.</typeparam>
        /// <returns>True if the property was found and set, false otherwise.</returns>
        /// <exception cref="InvalidOperationException">When the property has no setter and no backing field.</exception>
        public static bool SetPropertyValue<T,V>(this ref T _Instance, string _PropertyName, V _Value, BindingFlags _BindingFlags = TypeExtensions.ALL_MEMBERS) where T : struct
        {
            object _boxed = _Instance;
            var _set = TypeExtensions.SetMemberValue(typeof(T), _boxed, _PropertyName, _Value, _BindingFlags, false);
            _Instance = (T)_boxed;
            return _set;
        }

        /// <summary>
        /// Finds an instance field, public or not, through the shared member cache.
        /// </summary>
        /// <param name="_Type">The <see cref="Type"/> to search.</param>
        /// <param name="_FieldName">The name of the field.</param>
        /// <returns>The field.</returns>
        /// <exception cref="ArgumentException">When <paramref name="_Type"/> has no such instance field.</exception>
        private static FieldInfo FindField(Type _Type, string _FieldName)
        {
            const BindingFlags INSTANCE = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

            return TypeExtensions.FindMember(_Type, _FieldName, INSTANCE, true) as FieldInfo
                ?? throw new ArgumentException($"[{_Type.Name.Bold()}] has no instance field [{_FieldName.Bold()}].", nameof(_FieldName));
        }

        /// <summary>
        /// Returns the cached offset of <paramref name="_FieldInfo"/>, after checking that it is an instance field of <paramref name="_Type"/>.
        /// </summary>
        /// <param name="_Type">The <see cref="Type"/> of the object that holds the field.</param>
        /// <param name="_FieldInfo">The field.</param>
        /// <returns>The offset in bytes, from <see cref="UnsafeUtility.GetFieldOffset"/>.</returns>
        /// <exception cref="ArgumentException">When <paramref name="_FieldInfo"/> is static or not a field of <paramref name="_Type"/>.</exception>
        private static int GetFieldOffset(Type _Type, FieldInfo _FieldInfo)
        {
            if (_FieldInfo.IsStatic || _FieldInfo.DeclaringType is not { } _declaringType || !_declaringType.IsAssignableFrom(_Type))
            {
                throw new ArgumentException($"[{_FieldInfo.Name.Bold()}] is not an instance field of [{_Type.Name.Bold()}].", nameof(_FieldInfo));
            }

            return fieldOffsets.GetOrAdd(_FieldInfo, static _Field => UnsafeUtility.GetFieldOffset(_Field));
        }
        #endregion
    }
}
