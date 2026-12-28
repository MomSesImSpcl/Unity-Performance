using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="Enum"/> values.
    /// </summary>
    public static class EnumExtensions
    {
        #region Methods
        /// <summary>
        /// Converts the <see cref="CombinedBindingFlags"/> to <see cref="BindingFlags"/>, without boxing. <br/>
        /// <i>Every <see cref="CombinedBindingFlags"/> value is made of <see cref="BindingFlags"/> bits, so this is a plain cast.</i>
        /// </summary>
        /// <param name="_CombinedBindingFlags">The flags to convert.</param>
        /// <returns>The same flags as <see cref="BindingFlags"/>.</returns>
        public static BindingFlags AsBindingFlags(this CombinedBindingFlags _CombinedBindingFlags)
        {
            return (BindingFlags)_CombinedBindingFlags;
        }

        /// <summary>
        /// Returns the name of the <see cref="Enum"/> value, like <see cref="Enum.GetName"/>. <br/>
        /// <i>The names of <typeparamref name="E"/> are cached on the first call.</i>
        /// </summary>
        /// <param name="_EnumValue">The value to name.</param>
        /// <typeparam name="E">The <see cref="Enum"/> type.</typeparam>
        /// <returns>The name, or <c>null</c> for an undefined value or a combination of flags.</returns>
        public static string GetName<E>(this E _EnumValue) where E : unmanaged, Enum
        {
            return EnumInfo<E>.Names.TryGetValue(_EnumValue, out var _name) ? _name : null;
        }

        /// <summary>
        /// Reinterprets the <see cref="Enum"/> value as <see cref="sbyte"/>, without boxing.
        /// </summary>
        /// <param name="_EnumValue">The value to convert.</param>
        /// <typeparam name="E">An <see cref="Enum"/> whose underlying type has the size of <see cref="sbyte"/>.</typeparam>
        /// <returns>The numeric value of <paramref name="_EnumValue"/>.</returns>
        /// <exception cref="ArgumentException">When the underlying type of <typeparamref name="E"/> has another size.</exception>
        public static sbyte ToSByte<E>(this E _EnumValue) where E : unmanaged, Enum
        {
            CheckSize<E, sbyte>();
            return Unsafe.As<E, sbyte>(ref _EnumValue);
        }

        /// <summary>
        /// Reinterprets the <see cref="Enum"/> value as <see cref="byte"/>, without boxing.
        /// </summary>
        /// <param name="_EnumValue">The value to convert.</param>
        /// <typeparam name="E">An <see cref="Enum"/> whose underlying type has the size of <see cref="byte"/>.</typeparam>
        /// <returns>The numeric value of <paramref name="_EnumValue"/>.</returns>
        /// <exception cref="ArgumentException">When the underlying type of <typeparamref name="E"/> has another size.</exception>
        public static byte ToByte<E>(this E _EnumValue) where E : unmanaged, Enum
        {
            CheckSize<E, byte>();
            return Unsafe.As<E, byte>(ref _EnumValue);
        }

        /// <summary>
        /// Reinterprets the <see cref="Enum"/> value as <see cref="short"/>, without boxing.
        /// </summary>
        /// <param name="_EnumValue">The value to convert.</param>
        /// <typeparam name="E">An <see cref="Enum"/> whose underlying type has the size of <see cref="short"/>.</typeparam>
        /// <returns>The numeric value of <paramref name="_EnumValue"/>.</returns>
        /// <exception cref="ArgumentException">When the underlying type of <typeparamref name="E"/> has another size.</exception>
        public static short ToShort<E>(this E _EnumValue) where E : unmanaged, Enum
        {
            CheckSize<E, short>();
            return Unsafe.As<E, short>(ref _EnumValue);
        }

        /// <summary>
        /// Reinterprets the <see cref="Enum"/> value as <see cref="ushort"/>, without boxing.
        /// </summary>
        /// <param name="_EnumValue">The value to convert.</param>
        /// <typeparam name="E">An <see cref="Enum"/> whose underlying type has the size of <see cref="ushort"/>.</typeparam>
        /// <returns>The numeric value of <paramref name="_EnumValue"/>.</returns>
        /// <exception cref="ArgumentException">When the underlying type of <typeparamref name="E"/> has another size.</exception>
        public static ushort ToUShort<E>(this E _EnumValue) where E : unmanaged, Enum
        {
            CheckSize<E, ushort>();
            return Unsafe.As<E, ushort>(ref _EnumValue);
        }

        /// <summary>
        /// Reinterprets the <see cref="Enum"/> value as <see cref="int"/>, without boxing.
        /// </summary>
        /// <param name="_EnumValue">The value to convert.</param>
        /// <typeparam name="E">An <see cref="Enum"/> whose underlying type has the size of <see cref="int"/>.</typeparam>
        /// <returns>The numeric value of <paramref name="_EnumValue"/>.</returns>
        /// <exception cref="ArgumentException">When the underlying type of <typeparamref name="E"/> has another size.</exception>
        public static int ToInt<E>(this E _EnumValue) where E : unmanaged, Enum
        {
            CheckSize<E, int>();
            return Unsafe.As<E, int>(ref _EnumValue);
        }

        /// <summary>
        /// Reinterprets the <see cref="Enum"/> value as <see cref="uint"/>, without boxing.
        /// </summary>
        /// <param name="_EnumValue">The value to convert.</param>
        /// <typeparam name="E">An <see cref="Enum"/> whose underlying type has the size of <see cref="uint"/>.</typeparam>
        /// <returns>The numeric value of <paramref name="_EnumValue"/>.</returns>
        /// <exception cref="ArgumentException">When the underlying type of <typeparamref name="E"/> has another size.</exception>
        public static uint ToUInt<E>(this E _EnumValue) where E : unmanaged, Enum
        {
            CheckSize<E, uint>();
            return Unsafe.As<E, uint>(ref _EnumValue);
        }

        /// <summary>
        /// Reinterprets the <see cref="Enum"/> value as <see cref="long"/>, without boxing.
        /// </summary>
        /// <param name="_EnumValue">The value to convert.</param>
        /// <typeparam name="E">An <see cref="Enum"/> whose underlying type has the size of <see cref="long"/>.</typeparam>
        /// <returns>The numeric value of <paramref name="_EnumValue"/>.</returns>
        /// <exception cref="ArgumentException">When the underlying type of <typeparamref name="E"/> has another size.</exception>
        public static long ToLong<E>(this E _EnumValue) where E : unmanaged, Enum
        {
            CheckSize<E, long>();
            return Unsafe.As<E, long>(ref _EnumValue);
        }

        /// <summary>
        /// Reinterprets the <see cref="Enum"/> value as <see cref="ulong"/>, without boxing.
        /// </summary>
        /// <param name="_EnumValue">The value to convert.</param>
        /// <typeparam name="E">An <see cref="Enum"/> whose underlying type has the size of <see cref="ulong"/>.</typeparam>
        /// <returns>The numeric value of <paramref name="_EnumValue"/>.</returns>
        /// <exception cref="ArgumentException">When the underlying type of <typeparamref name="E"/> has another size.</exception>
        public static ulong ToULong<E>(this E _EnumValue) where E : unmanaged, Enum
        {
            CheckSize<E, ulong>();
            return Unsafe.As<E, ulong>(ref _EnumValue);
        }

        /// <summary>
        /// Throws when <typeparamref name="E"/> and <typeparamref name="T"/> have different sizes.
        /// </summary>
        /// <typeparam name="E">The <see cref="Enum"/> type.</typeparam>
        /// <typeparam name="T">The numeric type to convert to.</typeparam>
        /// <exception cref="ArgumentException">When the sizes differ.</exception>
        private static void CheckSize<E, T>() where E : unmanaged, Enum where T : unmanaged
        {
            if (Unsafe.SizeOf<E>() != Unsafe.SizeOf<T>())
            {
                throw new ArgumentException($"The Enum {typeof(E).Name.Bold()} uses {Enum.GetUnderlyingType(typeof(E)).Name.Bold()} as its underlying type and can't be converted into {typeof(T).Name.Bold()}.");
            }
        }
        #endregion
    }
}
