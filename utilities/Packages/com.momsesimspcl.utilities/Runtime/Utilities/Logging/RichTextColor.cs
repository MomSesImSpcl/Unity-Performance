namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// The named colors of Unity's rich text, for <c>&lt;color=name&gt;</c> tags. <br/>
    /// <i>The tags use the lowercase name, as Unity's documentation lists them. TextMesh Pro may support fewer names; a hex value such as <c>#FF0000</c> works everywhere.</i>
    /// </summary>
    public enum RichTextColor
    {
        /// <summary>
        /// Same as <see cref="Cyan"/>
        /// </summary>
        Aqua,
        Black,
        Blue,
        Brown,
        /// <summary>
        /// Same as <see cref="Aqua"/>.
        /// </summary>
        Cyan,
        Darkblue,
        /// <summary>
        /// Same as <see cref="Magenta"/>.
        /// </summary>
        Fuchsia,
        Green,
        Grey,
        Lightblue,
        Lime,
        /// <summary>
        /// Same as <see cref="Fuchsia"/>.
        /// </summary>
        Magenta,
        Maroon,
        Navy,
        Olive,
        Orange,
        Purple,
        Red,
        Silver,
        Teal,
        White,
        Yellow
    }

    /// <summary>
    /// Tag names of <see cref="RichTextColor"/>.
    /// </summary>
    internal static class RichTextColorNames
    {
        #region Fields
        /// <summary>
        /// The lowercase name of each <see cref="RichTextColor"/>, indexed by its value.
        /// </summary>
        private static readonly string[] names =
        {
            "aqua", "black", "blue", "brown", "cyan", "darkblue", "fuchsia", "green", "grey", "lightblue", "lime",
            "magenta", "maroon", "navy", "olive", "orange", "purple", "red", "silver", "teal", "white", "yellow"
        };
        #endregion

        #region Methods
        /// <summary>
        /// Returns the lowercase name of <c>_Color</c> for a <c>&lt;color=name&gt;</c> tag, without allocating.
        /// </summary>
        /// <param name="_Color">The <see cref="RichTextColor"/>.</param>
        /// <returns>The lowercase name.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">When <c>_Color</c> isn't a defined <see cref="RichTextColor"/>.</exception>
        internal static string TagName(this RichTextColor _Color)
        {
            return (uint)_Color < (uint)names.Length ? names[(int)_Color] : throw new System.ArgumentOutOfRangeException(nameof(_Color), _Color, null);
        }
        #endregion
    }
}
