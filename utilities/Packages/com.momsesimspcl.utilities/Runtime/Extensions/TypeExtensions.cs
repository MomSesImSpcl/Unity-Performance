#nullable enable
using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Reflection;
using System.Text;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="Type"/>, and the shared, cached member access behind every reflection helper of this package. <br/>
    /// <b>Members found only by name can be stripped from IL2CPP builds; keep them with <c>[Preserve]</c> or a <c>link.xml</c>.</b>
    /// </summary>
    public static class TypeExtensions
    {
        #region Constants
        /// <summary>
        /// Default of the reflection helpers: every instance and static member, public or not. <br/>
        /// <i>Of the static members of base classes only the public and protected ones: <see cref="BindingFlags.FlattenHierarchy"/> never includes private ones.</i>
        /// </summary>
        internal const BindingFlags ALL_MEMBERS = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy;
        #endregion

        #region Fields
        /// <summary>
        /// Every field or property looked up so far, <c>null</c> when it doesn't exist. <br/>
        /// <i>Thread safe, so the helpers work off the main thread.</i>
        /// </summary>
        private static readonly ConcurrentDictionary<(Type Type, string Name, BindingFlags Flags, bool IsField), MemberInfo?> members = new();
        #endregion

        #region Methods
        /// <summary>
        /// Gets the value of a static field through reflection.
        /// </summary>
        /// <param name="_Type">The <see cref="Type"/> that declares the field.</param>
        /// <param name="_FieldName">The name of the field.</param>
        /// <param name="_BindingFlags">The flags to find the field with.</param>
        /// <typeparam name="V">The <see cref="Type"/> of the field.</typeparam>
        /// <returns>The value of the field.</returns>
        /// <exception cref="InvalidOperationException">When <paramref name="_Type"/> has no such field; the message lists every field it has.</exception>
        /// <exception cref="InvalidCastException">When the value isn't a <typeparamref name="V"/>.</exception>
        public static V? GetFieldValue<V>(this Type _Type, string _FieldName, BindingFlags _BindingFlags = ALL_MEMBERS)
        {
            return GetMemberValue<V>(_Type, null, _FieldName, _BindingFlags, true);
        }

        /// <summary>
        /// Gets the value of a field through reflection, as declared in <paramref name="_Type"/>. <br/>
        /// <i>Use it to read a private field of a base class of <paramref name="_Instance"/>.</i>
        /// </summary>
        /// <param name="_Type">The <see cref="Type"/> that declares the field.</param>
        /// <param name="_Instance">The object that holds the field, or <c>null</c> for a static field.</param>
        /// <param name="_FieldName">The name of the field.</param>
        /// <param name="_BindingFlags">The flags to find the field with.</param>
        /// <typeparam name="V">The <see cref="Type"/> of the field.</typeparam>
        /// <returns>The value of the field.</returns>
        /// <exception cref="InvalidOperationException">When <paramref name="_Type"/> has no such field; the message lists every field it has.</exception>
        /// <exception cref="InvalidCastException">When the value isn't a <typeparamref name="V"/>.</exception>
        public static V? GetFieldValue<V>(this Type _Type, object? _Instance, string _FieldName, BindingFlags _BindingFlags = ALL_MEMBERS)
        {
            return GetMemberValue<V>(_Type, _Instance, _FieldName, _BindingFlags, true);
        }

        /// <summary>
        /// Gets the value of a static property through reflection.
        /// </summary>
        /// <param name="_Type">The <see cref="Type"/> that declares the property.</param>
        /// <param name="_PropertyName">The name of the property.</param>
        /// <param name="_BindingFlags">The flags to find the property with.</param>
        /// <typeparam name="V">The <see cref="Type"/> of the property.</typeparam>
        /// <returns>The value of the property.</returns>
        /// <exception cref="InvalidOperationException">When <paramref name="_Type"/> has no such property; the message lists every property it has.</exception>
        /// <exception cref="InvalidCastException">When the value isn't a <typeparamref name="V"/>.</exception>
        public static V? GetPropertyValue<V>(this Type _Type, string _PropertyName, BindingFlags _BindingFlags = ALL_MEMBERS)
        {
            return GetMemberValue<V>(_Type, null, _PropertyName, _BindingFlags, false);
        }

        /// <summary>
        /// Gets the value of a property through reflection, as declared in <paramref name="_Type"/>.
        /// </summary>
        /// <param name="_Type">The <see cref="Type"/> that declares the property.</param>
        /// <param name="_Instance">The object that holds the property, or <c>null</c> for a static property.</param>
        /// <param name="_PropertyName">The name of the property.</param>
        /// <param name="_BindingFlags">The flags to find the property with.</param>
        /// <typeparam name="V">The <see cref="Type"/> of the property.</typeparam>
        /// <returns>The value of the property.</returns>
        /// <exception cref="InvalidOperationException">When <paramref name="_Type"/> has no such property; the message lists every property it has.</exception>
        /// <exception cref="InvalidCastException">When the value isn't a <typeparamref name="V"/>.</exception>
        public static V? GetPropertyValue<V>(this Type _Type, object? _Instance, string _PropertyName, BindingFlags _BindingFlags = ALL_MEMBERS)
        {
            return GetMemberValue<V>(_Type, _Instance, _PropertyName, _BindingFlags, false);
        }

        /// <summary>
        /// Checks if this <see cref="Type"/> implements <paramref name="_InterfaceType"/>.
        /// </summary>
        /// <param name="_Type">The <see cref="Type"/> to check.</param>
        /// <param name="_InterfaceType">
        /// The interface, closed (<c>IList&lt;int&gt;</c>) or open (<c>IList&lt;&gt;</c>). <br/>
        /// <i>An interface counts as implementing itself.</i>
        /// </param>
        /// <param name="_TypeArguments">
        /// For an open <paramref name="_InterfaceType"/>: the type arguments it must be implemented with. <br/>
        /// <i>Leave empty to accept any type arguments.</i>
        /// </param>
        /// <returns>True if this <see cref="Type"/> implements <paramref name="_InterfaceType"/>, false otherwise.</returns>
        /// <exception cref="ArgumentException">When <paramref name="_InterfaceType"/> isn't an interface, or <paramref name="_TypeArguments"/> are given for a closed one.</exception>
        public static bool ImplementsInterface(this Type _Type, Type _InterfaceType, params Type[] _TypeArguments)
        {
            if (!_InterfaceType.IsInterface)
            {
                throw new ArgumentException($"[{_InterfaceType.Name.Bold()}] is not an interface.", nameof(_InterfaceType));
            }

            if (!_InterfaceType.IsGenericTypeDefinition)
            {
                if (_TypeArguments.Length != 0)
                {
                    throw new ArgumentException($"Type arguments only apply to an open generic interface, not to [{_InterfaceType.Name.Bold()}].", nameof(_TypeArguments));
                }

                return _Type == _InterfaceType || Array.IndexOf(_Type.GetInterfaces(), _InterfaceType) >= 0;
            }

            if (Matches(_Type, _InterfaceType, _TypeArguments))
            {
                return true;
            }

            foreach (var _interface in _Type.GetInterfaces())
            {
                if (Matches(_interface, _InterfaceType, _TypeArguments))
                {
                    return true;
                }
            }

            return false;

            static bool Matches(Type _Candidate, Type _Definition, Type[] _Arguments)
            {
                if (!_Candidate.IsGenericType || _Candidate.GetGenericTypeDefinition() != _Definition)
                {
                    return false;
                }

                if (_Arguments.Length == 0)
                {
                    return true;
                }

                return _Candidate.GetGenericArguments().SequenceEqual(_Arguments);
            }
        }

        /// <summary>
        /// Sets the value of a static field through reflection.
        /// </summary>
        /// <param name="_Type">The <see cref="Type"/> that declares the field.</param>
        /// <param name="_FieldName">The name of the field.</param>
        /// <param name="_Value">The value to set.</param>
        /// <param name="_BindingFlags">The flags to find the field with.</param>
        /// <typeparam name="V">The <see cref="Type"/> of the field.</typeparam>
        /// <returns>True if the field was found and set, false if <paramref name="_Type"/> has no such field.</returns>
        public static bool SetFieldValue<V>(this Type _Type, string _FieldName, V _Value, BindingFlags _BindingFlags = ALL_MEMBERS)
        {
            return SetMemberValue(_Type, null, _FieldName, _Value, _BindingFlags, true);
        }

        /// <summary>
        /// Sets the value of a static property through reflection. <br/>
        /// <i>A read-only auto-property is set through its backing field.</i>
        /// </summary>
        /// <param name="_Type">The <see cref="Type"/> that declares the property.</param>
        /// <param name="_PropertyName">The name of the property.</param>
        /// <param name="_Value">The value to set.</param>
        /// <param name="_BindingFlags">The flags to find the property with.</param>
        /// <typeparam name="V">The <see cref="Type"/> of the property.</typeparam>
        /// <returns>True if the property was found and set, false if <paramref name="_Type"/> has no such property.</returns>
        /// <exception cref="InvalidOperationException">When the property has no setter and no backing field.</exception>
        public static bool SetPropertyValue<V>(this Type _Type, string _PropertyName, V _Value, BindingFlags _BindingFlags = ALL_MEMBERS)
        {
            return SetMemberValue(_Type, null, _PropertyName, _Value, _BindingFlags, false);
        }

        /// <summary>
        /// Finds a field or property, cached per <see cref="Type"/>, name and flags.
        /// </summary>
        /// <param name="_Type">The <see cref="Type"/> to search.</param>
        /// <param name="_Name">The name of the member.</param>
        /// <param name="_BindingFlags">The flags to search with.</param>
        /// <param name="_IsField">True for a field, false for a property.</param>
        /// <returns>The member, or <c>null</c> when <paramref name="_Type"/> has none.</returns>
        internal static MemberInfo? FindMember(Type _Type, string _Name, BindingFlags _BindingFlags, bool _IsField)
        {
            return members.GetOrAdd((_Type, _Name, _BindingFlags, _IsField), static _Key => _Key.IsField
                ? _Key.Type.GetField(_Key.Name, _Key.Flags)
                : _Key.Type.GetProperty(_Key.Name, _Key.Flags));
        }

        /// <summary>
        /// Reads a field or property of <paramref name="_Instance"/>.
        /// </summary>
        /// <param name="_Type">The <see cref="Type"/> to search the member in.</param>
        /// <param name="_Instance">The object that holds the member, or <c>null</c> for a static member.</param>
        /// <param name="_Name">The name of the member.</param>
        /// <param name="_BindingFlags">The flags to search with.</param>
        /// <param name="_IsField">True for a field, false for a property.</param>
        /// <typeparam name="V">The <see cref="Type"/> of the member.</typeparam>
        /// <returns>The value of the member; <c>null</c> stays <c>null</c>.</returns>
        /// <exception cref="InvalidOperationException">When <paramref name="_Type"/> has no such member.</exception>
        /// <exception cref="InvalidCastException">When the value isn't a <typeparamref name="V"/>.</exception>
        internal static V? GetMemberValue<V>(Type _Type, object? _Instance, string _Name, BindingFlags _BindingFlags, bool _IsField)
        {
            var _value = FindMember(_Type, _Name, _BindingFlags, _IsField) switch
            {
                FieldInfo _field => _field.GetValue(_Instance),
                PropertyInfo _property => _property.GetValue(_Instance),
                _ => throw new InvalidOperationException(MissingMemberMessage(_Type, _Name, _IsField))
            };

            return _value switch
            {
                V _typed => _typed,
                null when default(V) is null => default,
                _ => throw new InvalidCastException($"[{_Name.Bold()}] holds a [{(_value?.GetType().Name ?? "null").Bold()}], not a [{typeof(V).Name.Bold()}].")
            };
        }

        /// <summary>
        /// Writes a field or property of <paramref name="_Instance"/>. <br/>
        /// <i>A read-only auto-property is written through its backing field.</i>
        /// </summary>
        /// <param name="_Type">The <see cref="Type"/> to search the member in.</param>
        /// <param name="_Instance">The object that holds the member, boxed for a struct, or <c>null</c> for a static member.</param>
        /// <param name="_Name">The name of the member.</param>
        /// <param name="_Value">The value to set.</param>
        /// <param name="_BindingFlags">The flags to search with.</param>
        /// <param name="_IsField">True for a field, false for a property.</param>
        /// <typeparam name="V">The <see cref="Type"/> of the member.</typeparam>
        /// <returns>True if the member was found and set, false otherwise.</returns>
        /// <exception cref="InvalidOperationException">When a property has no setter and no backing field.</exception>
        internal static bool SetMemberValue<V>(Type _Type, object? _Instance, string _Name, V _Value, BindingFlags _BindingFlags, bool _IsField)
        {
            switch (FindMember(_Type, _Name, _BindingFlags, _IsField))
            {
                case FieldInfo _field:
                    _field.SetValue(_Instance, _Value);
                    return true;
                case PropertyInfo { CanWrite: true } _property:
                    _property.SetValue(_Instance, _Value);
                    return true;
                case PropertyInfo _property:
                    var _scope = _property.GetMethod!.IsStatic ? BindingFlags.Static : BindingFlags.Instance;

                    if (FindMember(_property.DeclaringType!, $"<{_Name}>k__BackingField", BindingFlags.NonPublic | _scope, true) is not FieldInfo _backingField)
                    {
                        throw new InvalidOperationException($"The property [{_Name.Bold()}] has no setter and no backing field.");
                    }

                    _backingField.SetValue(_Instance, _Value);
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Builds the message for a missing member, listing every member of that kind in <paramref name="_Type"/>.
        /// </summary>
        /// <param name="_Type">The searched <see cref="Type"/>.</param>
        /// <param name="_Name">The name that wasn't found.</param>
        /// <param name="_IsField">True for fields, false for properties.</param>
        /// <returns>The message.</returns>
        private static string MissingMemberMessage(Type _Type, string _Name, bool _IsField)
        {
            const BindingFlags ALL = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
            var _kind = _IsField ? "field" : "property";
            var _message = new StringBuilder($"Could not find the {_kind} [{_Name.Bold()}] in [{_Type.Name.Bold()}]. Its {_kind} names:");
            MemberInfo[] _members = _IsField ? _Type.GetFields(ALL) : _Type.GetProperties(ALL);

            foreach (var _member in _members)
            {
                _message.AppendLine().Append("- ").AppendItalic(_member.Name);
            }

            return _message.ToString();
        }
        #endregion
    }
}
