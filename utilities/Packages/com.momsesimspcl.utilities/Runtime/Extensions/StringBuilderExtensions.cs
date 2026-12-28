using System.Text;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="StringBuilder"/>.
    /// </summary>
    public static class StringBuilderExtensions
    {
        #region Methods
        /// <summary>
        /// Appends the text wrapped in <c>&lt;b&gt;</c> tags.
        /// </summary>
        /// <param name="_StringBuilder">The <see cref="StringBuilder"/> to append to.</param>
        /// <param name="_Text">The text to wrap.</param>
        /// <returns><paramref name="_StringBuilder"/>.</returns>
        public static StringBuilder AppendBold(this StringBuilder _StringBuilder, string _Text)
        {
            return _StringBuilder.Append("<b>").Append(_Text).Append("</b>");
        }

        /// <summary>
        /// Appends the text wrapped in <c>&lt;color&gt;</c> tags.
        /// </summary>
        /// <param name="_StringBuilder">The <see cref="StringBuilder"/> to append to.</param>
        /// <param name="_Text">The text to wrap.</param>
        /// <param name="_Color">The color to use.</param>
        /// <returns><paramref name="_StringBuilder"/>.</returns>
        public static StringBuilder AppendColor(this StringBuilder _StringBuilder, string _Text, RichTextColor _Color)
        {
            return _StringBuilder.Append("<color=").Append(_Color.TagName()).Append('>').Append(_Text).Append("</color>");
        }

        /// <summary>
        /// Appends the text wrapped in <c>&lt;i&gt;</c> tags.
        /// </summary>
        /// <param name="_StringBuilder">The <see cref="StringBuilder"/> to append to.</param>
        /// <param name="_Text">The text to wrap.</param>
        /// <returns><paramref name="_StringBuilder"/>.</returns>
        public static StringBuilder AppendItalic(this StringBuilder _StringBuilder, string _Text)
        {
            return _StringBuilder.Append("<i>").Append(_Text).Append("</i>");
        }

        /// <summary>
        /// Appends the text wrapped in <c>&lt;u&gt;</c> tags.
        /// </summary>
        /// <param name="_StringBuilder">The <see cref="StringBuilder"/> to append to.</param>
        /// <param name="_Text">The text to wrap.</param>
        /// <returns><paramref name="_StringBuilder"/>.</returns>
        public static StringBuilder AppendUnderline(this StringBuilder _StringBuilder, string _Text)
        {
            return _StringBuilder.Append("<u>").Append(_Text).Append("</u>");
        }

        /// <summary>
        /// Wraps everything from <paramref name="_Index"/> to the end in <c>&lt;b&gt;</c> tags. <br/>
        /// <i>The opening tag is inserted, which shifts everything after <paramref name="_Index"/>; prefer <see cref="AppendBold"/> while building.</i>
        /// </summary>
        /// <param name="_StringBuilder">The <see cref="StringBuilder"/> to change.</param>
        /// <param name="_Index">Where the bold text starts.</param>
        /// <returns><paramref name="_StringBuilder"/>.</returns>
        public static StringBuilder Bold(this StringBuilder _StringBuilder, int _Index = 0)
        {
            return _StringBuilder.Insert(_Index, "<b>").Append("</b>");
        }

        /// <summary>
        /// Wraps everything from <paramref name="_Index"/> to the end in <c>&lt;color&gt;</c> tags. <br/>
        /// <i>The opening tag is inserted, which shifts everything after <paramref name="_Index"/>; prefer <see cref="AppendColor"/> while building.</i>
        /// </summary>
        /// <param name="_StringBuilder">The <see cref="StringBuilder"/> to change.</param>
        /// <param name="_Color">The color to use.</param>
        /// <param name="_Index">Where the colored text starts.</param>
        /// <returns><paramref name="_StringBuilder"/>.</returns>
        public static StringBuilder Color(this StringBuilder _StringBuilder, RichTextColor _Color, int _Index = 0)
        {
            return _StringBuilder.Insert(_Index, $"<color={_Color.TagName()}>").Append("</color>");
        }

        /// <summary>
        /// Returns the content and clears the <see cref="StringBuilder"/>, so it can be reused.
        /// </summary>
        /// <param name="_StringBuilder">The <see cref="StringBuilder"/> to read and clear.</param>
        /// <returns>The content before clearing.</returns>
        public static string GetAndClear(this StringBuilder _StringBuilder)
        {
            var _string = _StringBuilder.ToString();
            _StringBuilder.Clear();
            return _string;
        }

        /// <summary>
        /// Wraps everything from <paramref name="_Index"/> to the end in <c>&lt;i&gt;</c> tags. <br/>
        /// <i>The opening tag is inserted, which shifts everything after <paramref name="_Index"/>; prefer <see cref="AppendItalic"/> while building.</i>
        /// </summary>
        /// <param name="_StringBuilder">The <see cref="StringBuilder"/> to change.</param>
        /// <param name="_Index">Where the italic text starts.</param>
        /// <returns><paramref name="_StringBuilder"/>.</returns>
        public static StringBuilder Italic(this StringBuilder _StringBuilder, int _Index = 0)
        {
            return _StringBuilder.Insert(_Index, "<i>").Append("</i>");
        }

        /// <summary>
        /// Wraps everything from <paramref name="_Index"/> to the end in <c>&lt;u&gt;</c> tags. <br/>
        /// <i>The opening tag is inserted, which shifts everything after <paramref name="_Index"/>; prefer <see cref="AppendUnderline"/> while building.</i>
        /// </summary>
        /// <param name="_StringBuilder">The <see cref="StringBuilder"/> to change.</param>
        /// <param name="_Index">Where the underlined text starts.</param>
        /// <returns><paramref name="_StringBuilder"/>.</returns>
        public static StringBuilder Underline(this StringBuilder _StringBuilder, int _Index = 0)
        {
            return _StringBuilder.Insert(_Index, "<u>").Append("</u>");
        }
        #endregion
    }
}
