using System.IO;
using System.Runtime.CompilerServices;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Where a call came from: source file, member and line, filled in by the compiler. <br/>
    /// <i>Capturing allocates nothing; the text is built only when <see cref="ToString()"/> is called.</i>
    /// </summary>
    public readonly struct CallerInfo
    {
        #region Properties
        /// <summary>
        /// The absolute path of the calling source file, as it was on the machine that compiled it.
        /// </summary>
        public string FilePath { get; }

        /// <summary>
        /// The name of the calling method, property or event.
        /// </summary>
        public string MemberName { get; }

        /// <summary>
        /// The line of the call in <see cref="FilePath"/>.
        /// </summary>
        public int LineNumber { get; }
        #endregion

        #region Constructors
        /// <summary>
        /// Creates a <see cref="CallerInfo"/> from its parts.
        /// </summary>
        /// <param name="_FilePath"><see cref="FilePath"/>.</param>
        /// <param name="_MemberName"><see cref="MemberName"/>.</param>
        /// <param name="_LineNumber"><see cref="LineNumber"/>.</param>
        public CallerInfo(string _FilePath, string _MemberName, int _LineNumber)
        {
            this.FilePath = _FilePath;
            this.MemberName = _MemberName;
            this.LineNumber = _LineNumber;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Captures the caller of this method. <b>Leave every argument out</b>: the compiler fills them in.
        /// </summary>
        /// <param name="_FilePath">Filled in by the compiler.</param>
        /// <param name="_MemberName">Filled in by the compiler.</param>
        /// <param name="_LineNumber">Filled in by the compiler.</param>
        /// <returns>The caller's <see cref="CallerInfo"/>.</returns>
        public static CallerInfo Capture([CallerFilePath] string _FilePath = "", [CallerMemberName] string _MemberName = "", [CallerLineNumber] int _LineNumber = 0)
        {
            return new CallerInfo(_FilePath, _MemberName, _LineNumber);
        }

        /// <summary>
        /// Formats the caller as <c>File.cs:42 Member</c>; in the editor as a link the Console opens at that line.
        /// </summary>
        /// <returns>The formatted caller.</returns>
        public override string ToString()
        {
#if UNITY_EDITOR
            return this.ToString(true);
#else
            return this.ToString(false);
#endif
        }

        /// <summary>
        /// Formats the caller as <c>File.cs:42 Member</c>. <br/>
        /// <i>Names the file, not the class: the compiler doesn't pass the type, and a file can hold several, partial or nested ones.</i>
        /// </summary>
        /// <param name="_Hyperlink">True to wrap the text in an <c>&lt;a href&gt;</c> tag the Unity Console opens at <see cref="LineNumber"/>.</param>
        /// <returns>The formatted caller.</returns>
        public string ToString(bool _Hyperlink)
        {
            var _text = $"{Path.GetFileName(this.FilePath)}:{this.LineNumber} {this.MemberName}";
            return _Hyperlink ? this.FilePath.ToHyperlink(_text, this.LineNumber) : _text;
        }
        #endregion
    }
}
