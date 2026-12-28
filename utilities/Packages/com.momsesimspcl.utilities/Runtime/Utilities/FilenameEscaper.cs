using System;
using System.Text;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Escapes characters that aren't allowed in file names on Windows, macOS or Linux, reversibly. <br/>
    /// <i>Each such character, and the escape character <c>$</c> itself, becomes <c>$XX$</c> with its code in two hexadecimal digits, e.g. <c>?</c> becomes <c>$3F$</c>.</i> <br/>
    /// <b>Only characters are escaped: Windows' reserved names (<c>CON</c>, <c>NUL</c>, ...) and trailing dots or spaces are left as they are.</b>
    /// </summary>
    public static class FilenameEscaper
    {
        #region Constants
        /// <summary>
        /// Starts and ends an escaped character.
        /// </summary>
        private const char WRAPPER = '$';
        #endregion

        #region Methods
        /// <summary>
        /// Escapes the control characters <c>0x00</c> to <c>0x1F</c>, <c>&lt; &gt; : " / \ | ? *</c> and <c>$</c>. <br/>
        /// <i>The same set on every platform, so a name escaped on one is valid on all.</i>
        /// </summary>
        /// <param name="_Filename">The file name to escape, without a directory.</param>
        /// <returns>The escaped file name; the same instance if nothing needed escaping.</returns>
        /// <exception cref="ArgumentNullException">When <c>_Filename</c> is <c>null</c>.</exception>
        public static string Escape(string _Filename)
        {
            if (_Filename is null) throw new ArgumentNullException(nameof(_Filename));

            var _first = IndexOfEscaped(_Filename);

            if (_first == -1)
            {
                return _Filename;
            }

            var _builder = new StringBuilder(_Filename.Length + 8).Append(_Filename, 0, _first);

            for (var i = _first; i < _Filename.Length; i++)
            {
                var _character = _Filename[i];

                if (MustEscape(_character))
                {
                    _builder.Append(WRAPPER).Append(((int)_character).ToString("X2")).Append(WRAPPER);
                }
                else
                {
                    _builder.Append(_character);
                }
            }

            return _builder.ToString();
        }

        /// <summary>
        /// Restores the characters <see cref="Escape"/> escaped. <br/>
        /// <i><c>Unescape(Escape(name))</c> always returns <c>name</c>. A <c>$</c> that doesn't start a <c>$XX$</c> sequence is kept as it is.</i>
        /// </summary>
        /// <param name="_Filename">The escaped file name.</param>
        /// <returns>The original file name; the same instance if it contains no <c>$</c>.</returns>
        /// <exception cref="ArgumentNullException">When <c>_Filename</c> is <c>null</c>.</exception>
        public static string Unescape(string _Filename)
        {
            if (_Filename is null) throw new ArgumentNullException(nameof(_Filename));

            if (_Filename.IndexOf(WRAPPER) == -1)
            {
                return _Filename;
            }

            var _builder = new StringBuilder(_Filename.Length);

            for (var i = 0; i < _Filename.Length; i++)
            {
                if (_Filename[i] == WRAPPER && i + 3 < _Filename.Length && _Filename[i + 3] == WRAPPER && TryParseHex(_Filename[i + 1], out var _high) && TryParseHex(_Filename[i + 2], out var _low))
                {
                    _builder.Append((char)(_high << 4 | _low));
                    i += 3;
                }
                else
                {
                    _builder.Append(_Filename[i]);
                }
            }

            return _builder.ToString();
        }

        /// <summary>
        /// Checks if <c>_Character</c> is escaped by <see cref="Escape"/>.
        /// </summary>
        /// <param name="_Character">The character to check.</param>
        /// <returns>True if the character is escaped, false otherwise.</returns>
        private static bool MustEscape(char _Character)
        {
            return _Character < ' ' || _Character is '<' or '>' or ':' or '"' or '/' or '\\' or '|' or '?' or '*' or WRAPPER;
        }

        /// <summary>
        /// Returns the index of the first character <see cref="Escape"/> escapes.
        /// </summary>
        /// <param name="_Filename">The file name to search.</param>
        /// <returns>The index, or <c>-1</c> if no character needs escaping.</returns>
        private static int IndexOfEscaped(string _Filename)
        {
            for (var i = 0; i < _Filename.Length; i++)
            {
                if (MustEscape(_Filename[i]))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Parses one hexadecimal digit, either case.
        /// </summary>
        /// <param name="_Character">The digit.</param>
        /// <param name="_Value">The value of the digit, <c>0</c> to <c>15</c>.</param>
        /// <returns>True if <c>_Character</c> is a hexadecimal digit, false otherwise.</returns>
        private static bool TryParseHex(char _Character, out int _Value)
        {
            _Value = _Character switch
            {
                >= '0' and <= '9' => _Character - '0',
                >= 'A' and <= 'F' => _Character - 'A' + 10,
                >= 'a' and <= 'f' => _Character - 'a' + 10,
                _ => -1
            };

            return _Value != -1;
        }
        #endregion
    }
}
