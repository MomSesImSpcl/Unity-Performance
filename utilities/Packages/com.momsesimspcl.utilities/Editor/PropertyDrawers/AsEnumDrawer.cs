using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Editor
{
    /// <summary>
    /// Draws an integer field marked with <see cref="AsEnumAttribute"/> as a popup of the enum's values, or as a flags field for a <see cref="FlagsAttribute"/> enum. <br/>
    /// <i>Also draws a struct field that converts to and from an integer type through <c>implicit</c> or <c>explicit</c> operators, such as Anti-Cheat Toolkit's <c>ObscuredInt</c>.</i> <br/>
    /// <i>Draws a warning and the default field when the field is neither, the type isn't an enum, or it is a <see cref="FlagsAttribute"/> enum backed by <see cref="long"/> or <see cref="ulong"/>.</i>
    /// </summary>
    [CustomPropertyDrawer(typeof(AsEnumAttribute))]
    public sealed class AsEnumDrawer : PropertyDrawer
    {
        #region Fields
        /// <summary>
        /// The integer types a struct can convert to, in the order they are looked for.
        /// </summary>
        private static readonly Type[] integerTypes = { typeof(int), typeof(long), typeof(uint), typeof(ulong), typeof(short), typeof(ushort), typeof(byte), typeof(sbyte) };
        /// <summary>
        /// The integer conversion of each struct type looked up so far, <c>null</c> for types without one.
        /// </summary>
        private static readonly Dictionary<Type, IntegerConversion> conversions = new();
        #endregion

        #region Methods
        /// <summary>
        /// Draws the enum field, or the warning and the default field.
        /// </summary>
        /// <param name="_Position">The rectangle to draw in.</param>
        /// <param name="_Property">The integer or convertible struct field.</param>
        /// <param name="_Label">The label.</param>
        public override void OnGUI(Rect _Position, SerializedProperty _Property, GUIContent _Label)
        {
            var _enumType = ((AsEnumAttribute)base.attribute).EnumType;

            if (GetError(_Property, _enumType) is { } _error)
            {
                var _helpBox = new Rect(_Position.x, _Position.y, _Position.width, EditorGUIUtility.singleLineHeight * 2f);
                EditorGUI.HelpBox(_helpBox, _error, MessageType.Warning);
                _Position.yMin = _helpBox.yMax + EditorGUIUtility.standardVerticalSpacing;
                EditorGUI.PropertyField(_Position, _Property, _Label);
                return;
            }

            _Label = EditorGUI.BeginProperty(_Position, _Label, _Property);
            EditorGUI.showMixedValue = _Property.hasMultipleDifferentValues;
            EditorGUI.BeginChangeCheck();

            var _value = GetValue(_Property, _enumType);
            _value = _enumType.IsDefined(typeof(FlagsAttribute), false) ? EditorGUI.EnumFlagsField(_Position, _Label, _value) : EditorGUI.EnumPopup(_Position, _Label, _value);

            if (EditorGUI.EndChangeCheck())
            {
                SetValue(_Property, _value);
            }

            EditorGUI.showMixedValue = false;
            EditorGUI.EndProperty();
        }

        /// <summary>
        /// Returns one line, or three with the warning.
        /// </summary>
        /// <param name="_Property">The integer field.</param>
        /// <param name="_Label">The label.</param>
        /// <returns>The height in pixels.</returns>
        public override float GetPropertyHeight(SerializedProperty _Property, GUIContent _Label)
        {
            var _height = EditorGUI.GetPropertyHeight(_Property, _Label);
            return GetError(_Property, ((AsEnumAttribute)base.attribute).EnumType) is null ? _height : _height + EditorGUIUtility.singleLineHeight * 2f + EditorGUIUtility.standardVerticalSpacing;
        }

        /// <summary>
        /// Checks if the field can be drawn as <c>_EnumType</c>.
        /// </summary>
        /// <param name="_Property">The field.</param>
        /// <param name="_EnumType">The type from <see cref="AsEnumAttribute"/>.</param>
        /// <returns>The warning text, or <c>null</c> if the field can be drawn.</returns>
        internal static string GetError(SerializedProperty _Property, Type _EnumType)
        {
            if (_EnumType is not { IsEnum: true })
            {
                return $"[AsEnum] needs an enum type, not {_EnumType?.Name ?? "null"}.";
            }

            // EditorGUI.EnumFlagsField throws NotSupportedException for long and ulong enums.
            if (_EnumType.IsDefined(typeof(FlagsAttribute), false) && Type.GetTypeCode(Enum.GetUnderlyingType(_EnumType)) is TypeCode.Int64 or TypeCode.UInt64)
            {
                return $"[AsEnum] can't show {_EnumType.Name} as flags: Unity's flags field supports enums up to 32 bits, not {Enum.GetUnderlyingType(_EnumType).Name}.";
            }

            if (_Property.propertyType == SerializedPropertyType.Integer || GetConversion(_Property) is not null)
            {
                return null;
            }

            return $"[AsEnum] needs an integer field or a struct that converts to and from one, not {_Property.type}.";
        }

        /// <summary>
        /// Reads the field as a value of <c>_EnumType</c>.
        /// </summary>
        /// <param name="_Property">The integer or convertible struct field.</param>
        /// <param name="_EnumType">The enum type.</param>
        /// <returns>The enum value.</returns>
        internal static Enum GetValue(SerializedProperty _Property, Type _EnumType)
        {
            if (GetConversion(_Property) is { } _conversion)
            {
                var _integer = _conversion.ToInteger.Invoke(null, new[] { _Property.boxedValue });
                return IsUnsigned(_conversion.IntegerType) ? (Enum)Enum.ToObject(_EnumType, Convert.ToUInt64(_integer)) : (Enum)Enum.ToObject(_EnumType, Convert.ToInt64(_integer));
            }

            return _Property.numericType == SerializedPropertyNumericType.UInt64 ? (Enum)Enum.ToObject(_EnumType, _Property.ulongValue) : (Enum)Enum.ToObject(_EnumType, _Property.longValue);
        }

        /// <summary>
        /// Writes <c>_Value</c> into the field, on every selected object. <br/>
        /// <b>The enum's values must fit the field's type.</b>
        /// </summary>
        /// <param name="_Property">The integer or convertible struct field.</param>
        /// <param name="_Value">The enum value.</param>
        internal static void SetValue(SerializedProperty _Property, Enum _Value)
        {
            var _bits = IsUnsigned(Enum.GetUnderlyingType(_Value.GetType())) ? Convert.ToUInt64(_Value) : unchecked((ulong)Convert.ToInt64(_Value));

            if (GetConversion(_Property) is { } _conversion)
            {
                _Property.boxedValue = _conversion.FromInteger.Invoke(null, new[] { ToInteger(_bits, _conversion.IntegerType) });
            }
            else if (_Property.numericType == SerializedPropertyNumericType.UInt64)
            {
                _Property.ulongValue = _bits;
            }
            else
            {
                _Property.longValue = unchecked((long)_bits);
            }
        }

        /// <summary>
        /// Finds the operators that convert the type of a struct field to and from an integer type.
        /// </summary>
        /// <param name="_Property">The field.</param>
        /// <returns>The conversion, or <c>null</c> if the field isn't a struct or has no such pair of operators.</returns>
        private static IntegerConversion GetConversion(SerializedProperty _Property)
        {
            if (_Property.propertyType != SerializedPropertyType.Generic || _Property.boxedValue is not { } _boxedValue || !_boxedValue.GetType().IsValueType)
            {
                return null;
            }

            var _type = _boxedValue.GetType();

            if (conversions.TryGetValue(_type, out var _conversion))
            {
                return _conversion;
            }

            var _operators = _type.GetMethods(BindingFlags.Public | BindingFlags.Static);

            foreach (var _integerType in integerTypes)
            {
                if (FindOperator(_operators, _type, _integerType) is { } _toInteger && FindOperator(_operators, _integerType, _type) is { } _fromInteger)
                {
                    _conversion = new IntegerConversion(_integerType, _toInteger, _fromInteger);
                    break;
                }
            }

            conversions[_type] = _conversion;
            return _conversion;
        }

        /// <summary>
        /// Finds an <c>implicit</c> or <c>explicit</c> operator from <c>_From</c> to <c>_To</c>.
        /// </summary>
        /// <param name="_Operators">The public static methods of the struct.</param>
        /// <param name="_From">The parameter type.</param>
        /// <param name="_To">The return type.</param>
        /// <returns>The operator, or <c>null</c>.</returns>
        private static MethodInfo FindOperator(MethodInfo[] _Operators, Type _From, Type _To)
        {
            return Array.Find(_Operators, _Method => _Method.Name is "op_Implicit" or "op_Explicit" && _Method.ReturnType == _To && _Method.GetParameters() is { Length: 1 } _parameters && _parameters[0].ParameterType == _From);
        }

        /// <summary>
        /// Checks if <c>_IntegerType</c> is an unsigned integer type.
        /// </summary>
        /// <param name="_IntegerType">The integer type.</param>
        /// <returns><c>true</c> for <see cref="byte"/>, <see cref="ushort"/>, <see cref="uint"/> and <see cref="ulong"/>.</returns>
        private static bool IsUnsigned(Type _IntegerType)
        {
            return Type.GetTypeCode(_IntegerType) is TypeCode.Byte or TypeCode.UInt16 or TypeCode.UInt32 or TypeCode.UInt64;
        }

        /// <summary>
        /// Truncates the bits of an enum value to <c>_IntegerType</c>, the way the integer field path stores them.
        /// </summary>
        /// <param name="_Bits">The enum value's bits.</param>
        /// <param name="_IntegerType">The integer type to convert to.</param>
        /// <returns>The boxed integer.</returns>
        private static object ToInteger(ulong _Bits, Type _IntegerType)
        {
            return Type.GetTypeCode(_IntegerType) switch
            {
                TypeCode.SByte => unchecked((sbyte)_Bits),
                TypeCode.Byte => unchecked((byte)_Bits),
                TypeCode.Int16 => unchecked((short)_Bits),
                TypeCode.UInt16 => unchecked((ushort)_Bits),
                TypeCode.Int32 => unchecked((int)_Bits),
                TypeCode.UInt32 => unchecked((uint)_Bits),
                TypeCode.Int64 => unchecked((long)_Bits),
                _ => _Bits
            };
        }
        #endregion

        #region Types
        /// <summary>
        /// The operators that convert a struct type to and from <see cref="IntegerType"/>.
        /// </summary>
        private sealed class IntegerConversion
        {
            /// <summary>
            /// The integer type the struct converts to and from.
            /// </summary>
            internal Type IntegerType { get; }
            /// <summary>
            /// The operator from the struct to <see cref="IntegerType"/>.
            /// </summary>
            internal MethodInfo ToInteger { get; }
            /// <summary>
            /// The operator from <see cref="IntegerType"/> to the struct.
            /// </summary>
            internal MethodInfo FromInteger { get; }

            /// <summary>
            /// Creates an <see cref="IntegerConversion"/>.
            /// </summary>
            /// <param name="_IntegerType"><see cref="IntegerType"/>.</param>
            /// <param name="_ToInteger"><see cref="ToInteger"/>.</param>
            /// <param name="_FromInteger"><see cref="FromInteger"/>.</param>
            internal IntegerConversion(Type _IntegerType, MethodInfo _ToInteger, MethodInfo _FromInteger)
            {
                this.IntegerType = _IntegerType;
                this.ToInteger = _ToInteger;
                this.FromInteger = _FromInteger;
            }
        }
        #endregion
    }
}
