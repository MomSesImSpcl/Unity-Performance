#nullable enable
namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Wraps any value in Unity rich-text tags, for log messages and UI text. <br/>
    /// <i>Each call allocates the resulting <see cref="string"/>; for many tags in one message use the <see cref="StringBuilderExtensions"/> append methods.</i>
    /// </summary>
    public static class RichTextExtensions
    {
        #region Methods
        /// <summary>
        /// Wraps the value in <c>&lt;b&gt;</c> tags.
        /// </summary>
        /// <param name="_Value">The value to wrap; <c>null</c> is written as <c>"null"</c>.</param>
        /// <typeparam name="T">The type of <paramref name="_Value"/>.</typeparam>
        /// <returns><c>&lt;b&gt;</c><paramref name="_Value"/><c>&lt;/b&gt;</c>.</returns>
        public static string Bold<T>(this T? _Value)
        {
            return $"<b>{_Value.OrNull()}</b>";
        }

        /// <summary>
        /// Wraps the value in <c>&lt;color&gt;</c> tags.
        /// </summary>
        /// <param name="_Value">The value to wrap; <c>null</c> is written as <c>"null"</c>.</param>
        /// <param name="_Color">The color to use.</param>
        /// <typeparam name="T">The type of <paramref name="_Value"/>.</typeparam>
        /// <returns><c>&lt;color=name&gt;</c><paramref name="_Value"/><c>&lt;/color&gt;</c>.</returns>
        public static string Color<T>(this T? _Value, RichTextColor _Color)
        {
            return $"<color={_Color.TagName()}>{_Value.OrNull()}</color>";
        }

        /// <summary>
        /// Wraps the value in <c>&lt;i&gt;</c> tags.
        /// </summary>
        /// <param name="_Value">The value to wrap; <c>null</c> is written as <c>"null"</c>.</param>
        /// <typeparam name="T">The type of <paramref name="_Value"/>.</typeparam>
        /// <returns><c>&lt;i&gt;</c><paramref name="_Value"/><c>&lt;/i&gt;</c>.</returns>
        public static string Italic<T>(this T? _Value)
        {
            return $"<i>{_Value.OrNull()}</i>";
        }

        /// <summary>
        /// Returns <c>ToString()</c> of the value, or <c>"null"</c> when it is <c>null</c>. <br/>
        /// <i>A destroyed <see cref="UnityEngine.Object"/> also counts as <c>null</c>, like Unity's <c>==</c> operator.</i>
        /// </summary>
        /// <param name="_Value">The value to convert.</param>
        /// <typeparam name="T">The type of <paramref name="_Value"/>.</typeparam>
        /// <returns>The text of <paramref name="_Value"/>, or <c>"null"</c>.</returns>
        public static string OrNull<T>(this T? _Value)
        {
            return _Value switch
            {
                null => "null",
                UnityEngine.Object _object when _object == null => "null",
                _ => _Value.ToString() ?? "null"
            };
        }

        /// <summary>
        /// Wraps the value in <c>&lt;u&gt;</c> tags.
        /// </summary>
        /// <param name="_Value">The value to wrap; <c>null</c> is written as <c>"null"</c>.</param>
        /// <typeparam name="T">The type of <paramref name="_Value"/>.</typeparam>
        /// <returns><c>&lt;u&gt;</c><paramref name="_Value"/><c>&lt;/u&gt;</c>.</returns>
        public static string Underline<T>(this T? _Value)
        {
            return $"<u>{_Value.OrNull()}</u>";
        }
        #endregion
    }
}
