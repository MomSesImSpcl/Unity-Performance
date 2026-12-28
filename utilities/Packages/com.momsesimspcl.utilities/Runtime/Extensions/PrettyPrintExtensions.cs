#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq.Expressions;
using System.Text;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Debug formatters that print a list of objects as aligned columns, as text or as JSON.
    /// </summary>
    public static class PrettyPrintExtensions
    {
        #region Methods
        /// <summary>
        /// Formats the list as a JSON array with one object per element, its columns aligned. <br/>
        /// <i>Each entry becomes a key, named after the member it selects (<c>_x => _x.Health</c> gives <c>"Health"</c>), otherwise after the expression.</i> <br/>
        /// <i>Numbers and booleans are written as JSON numbers and booleans, collections as arrays, everything else as an escaped string.</i>
        /// </summary>
        /// <param name="_IList">The elements to format.</param>
        /// <param name="_Indentations">The number of spaces before each element.</param>
        /// <param name="_Entries">Select the values to write for each element.</param>
        /// <typeparam name="T">The <see cref="Type"/> of the elements.</typeparam>
        /// <returns>The JSON text.</returns>
        public static string PrettyJson<T>(this IList<T> _IList, int _Indentations, params Expression<Func<T, object?>>[] _Entries)
        {
            var _getters = Compile(_Entries);
            var _cells = new string[_IList.Count, _Entries.Length];
            var _widths = new int[_Entries.Length];
            var _builder = new StringBuilder();

            for (var _column = 0; _column < _Entries.Length; _column++)
            {
                _builder.Clear();
                AppendJsonString(_builder, Name(_Entries[_column])).Append(": ");
                var _key = _builder.ToString();

                for (var _row = 0; _row < _IList.Count; _row++)
                {
                    _builder.Clear().Append(_key);
                    AppendJsonValue(_builder, _getters[_column](_IList[_row]));

                    if (_column != _Entries.Length - 1)
                    {
                        _builder.Append(',');
                    }

                    _cells[_row, _column] = _builder.ToString();
                    _widths[_column] = System.Math.Max(_widths[_column], _cells[_row, _column].Length);
                }
            }

            _builder.Clear().Append('[');

            for (var _row = 0; _row < _IList.Count; _row++)
            {
                _builder.Append('\n').Append(' ', _Indentations).Append("{ ");

                for (var _column = 0; _column < _Entries.Length; _column++)
                {
                    var _isLast = _column == _Entries.Length - 1;
                    _builder.Append(_isLast ? _cells[_row, _column] : _cells[_row, _column].PadRight(_widths[_column] + 1));
                }

                _builder.Append(" }");

                if (_row != _IList.Count - 1)
                {
                    _builder.Append(',');
                }
            }

            return _builder.Append(_IList.Count == 0 ? "]" : "\n]").ToString();
        }

        /// <summary>
        /// Formats the list as aligned text, one line per element, each entry as <c>Name: value</c> and the columns separated by <c>|</c>.
        /// </summary>
        /// <param name="_IList">The elements to format.</param>
        /// <param name="_Title">Optional; selects a value written as <c>[value]</c> at the start of each line.</param>
        /// <param name="_Entries">Select the values to write for each element.</param>
        /// <typeparam name="T">The <see cref="Type"/> of the elements.</typeparam>
        /// <returns>The formatted text, ending with a line break.</returns>
        public static string PrintPretty<T>(this IList<T> _IList, Expression<Func<T, object?>>? _Title = null, params Expression<Func<T, object?>>[] _Entries)
        {
            return _IList.PrintPretty(true, true, _Title, _Entries);
        }

        /// <summary>
        /// Formats the list as aligned text, one line per element, with the columns separated by <c>|</c>.
        /// </summary>
        /// <param name="_IList">The elements to format.</param>
        /// <param name="_PrintName">True to write each entry as <c>Name: value</c>, false to write only the value.</param>
        /// <param name="_Title">Optional; selects a value written as <c>[value]</c> at the start of each line.</param>
        /// <param name="_Entries">Select the values to write for each element.</param>
        /// <typeparam name="T">The <see cref="Type"/> of the elements.</typeparam>
        /// <returns>The formatted text, ending with a line break.</returns>
        public static string PrintPretty<T>(this IList<T> _IList, bool _PrintName, Expression<Func<T, object?>>? _Title = null, params Expression<Func<T, object?>>[] _Entries)
        {
            return _IList.PrintPretty(_PrintName, true, _Title, _Entries);
        }

        /// <summary>
        /// Formats the list as aligned text, one line per element, with the columns separated by <c>|</c>. <br/>
        /// <i>Each entry is named after the member it selects (<c>_x => _x.Health</c> gives <c>Health</c>), otherwise after the expression.</i> <br/>
        /// <i>Without names and title, each line starts with <c>-</c>.</i>
        /// </summary>
        /// <param name="_IList">The elements to format.</param>
        /// <param name="_PrintName">True to write each entry as <c>Name: value</c>, false to write only the value.</param>
        /// <param name="_AddNewLineAtEnd">True to end the text with a line break.</param>
        /// <param name="_Title">Optional; selects a value written as <c>[value]</c> at the start of each line.</param>
        /// <param name="_Entries">Select the values to write for each element.</param>
        /// <typeparam name="T">The <see cref="Type"/> of the elements.</typeparam>
        /// <returns>The formatted text.</returns>
        public static string PrintPretty<T>(this IList<T> _IList, bool _PrintName = true, bool _AddNewLineAtEnd = true, Expression<Func<T, object?>>? _Title = null, params Expression<Func<T, object?>>[] _Entries)
        {
            var _offset = _Title == null ? 0 : 1;
            var _columns = _Entries.Length + _offset;
            var _getters = new Func<T, object?>[_columns];
            var _prefixes = new string[_columns];

            if (_Title != null)
            {
                _getters[0] = _Title.Compile();
            }

            for (var _entry = 0; _entry < _Entries.Length; _entry++)
            {
                var _column = _entry + _offset;
                _getters[_column] = _Entries[_entry].Compile();
                _prefixes[_column] = _PrintName ? $"{Name(_Entries[_entry])}: " : string.Empty;
            }

            if (_Title == null && !_PrintName && _columns > 0)
            {
                _prefixes[0] = "-";
            }

            var _cells = new string[_IList.Count, _columns];
            var _widths = new int[_columns];
            var _builder = new StringBuilder();

            for (var _row = 0; _row < _IList.Count; _row++)
            {
                for (var _column = 0; _column < _columns; _column++)
                {
                    _builder.Clear();
                    var _isTitle = _column < _offset;

                    if (_isTitle)
                    {
                        _builder.Append('[');
                    }
                    else
                    {
                        _builder.Append(_prefixes[_column]);
                    }

                    AppendText(_builder, _getters[_column](_IList[_row]));

                    if (_isTitle)
                    {
                        _builder.Append("] ");
                    }

                    _cells[_row, _column] = _builder.ToString();
                    _widths[_column] = System.Math.Max(_widths[_column], _cells[_row, _column].Length);
                }
            }

            _builder.Clear();

            for (var _row = 0; _row < _IList.Count; _row++)
            {
                if (_row != 0)
                {
                    _builder.Append('\n');
                }

                for (var _column = 0; _column < _columns; _column++)
                {
                    if (_column == _columns - 1)
                    {
                        _builder.Append(_cells[_row, _column]);
                        break;
                    }

                    _builder.Append(_cells[_row, _column].PadRight(_widths[_column]));

                    if (_column >= _offset)
                    {
                        _builder.Append(" | ");
                    }
                }
            }

            if (_AddNewLineAtEnd && _IList.Count != 0)
            {
                _builder.Append('\n');
            }

            return _builder.ToString();
        }

        /// <summary>
        /// Compiles every entry once.
        /// </summary>
        /// <param name="_Entries">The entries to compile.</param>
        /// <typeparam name="T">The <see cref="Type"/> of the elements.</typeparam>
        /// <returns>The compiled entries, in the same order.</returns>
        private static Func<T, object?>[] Compile<T>(Expression<Func<T, object?>>[] _Entries)
        {
            var _getters = new Func<T, object?>[_Entries.Length];

            for (var _i = 0; _i < _Entries.Length; _i++)
            {
                _getters[_i] = _Entries[_i].Compile();
            }

            return _getters;
        }

        /// <summary>
        /// Returns the name of the member that <paramref name="_Entry"/> selects, or the text of its body when it selects none.
        /// </summary>
        /// <param name="_Entry">The entry to name.</param>
        /// <typeparam name="T">The <see cref="Type"/> of the elements.</typeparam>
        /// <returns>The name.</returns>
        private static string Name<T>(Expression<Func<T, object?>> _Entry)
        {
            return _Entry.Body.GetMemberName() ?? _Entry.Body.ToString();
        }

        /// <summary>
        /// Appends <paramref name="_Value"/> as text; a collection as its elements joined by <c>", "</c>.
        /// </summary>
        /// <param name="_Builder">The <see cref="StringBuilder"/> to append to.</param>
        /// <param name="_Value">The value to append.</param>
        private static void AppendText(StringBuilder _Builder, object? _Value)
        {
            if (_Value is IEnumerable _enumerable and not string)
            {
                var _first = true;

                foreach (var _element in _enumerable)
                {
                    if (!_first)
                    {
                        _Builder.Append(", ");
                    }

                    _Builder.Append(_element?.ToString() ?? "null");
                    _first = false;
                }

                return;
            }

            _Builder.Append(_Value?.ToString() ?? "null");
        }

        /// <summary>
        /// Appends <paramref name="_Value"/> as a JSON value.
        /// </summary>
        /// <param name="_Builder">The <see cref="StringBuilder"/> to append to.</param>
        /// <param name="_Value">The value to append.</param>
        /// <returns><paramref name="_Builder"/>.</returns>
        private static StringBuilder AppendJsonValue(StringBuilder _Builder, object? _Value)
        {
            switch (_Value)
            {
                case null:
                    return _Builder.Append("null");
                case bool _bool:
                    return _Builder.Append(_bool ? "true" : "false");
                case float _float when !float.IsFinite(_float):
                    return AppendJsonString(_Builder, _float.ToString(CultureInfo.InvariantCulture));
                case double _double when !double.IsFinite(_double):
                    return AppendJsonString(_Builder, ((IFormattable)_Value).ToString(null, CultureInfo.InvariantCulture));
                case sbyte or byte or short or ushort or int or uint or long or ulong or float or double or decimal:
                    return _Builder.Append(((IFormattable)_Value).ToString(null, CultureInfo.InvariantCulture));
                case string _string:
                    return AppendJsonString(_Builder, _string);
                case IEnumerable _enumerable:
                    _Builder.Append('[');
                    var _first = true;

                    foreach (var _element in _enumerable)
                    {
                        _Builder.Append(_first ? string.Empty : ", ");
                        AppendJsonValue(_Builder, _element);
                        _first = false;
                    }

                    return _Builder.Append(']');
                default:
                    return AppendJsonString(_Builder, _Value.ToString());
            }
        }

        /// <summary>
        /// Appends <paramref name="_Text"/> as a quoted JSON string, escaping quotes, backslashes and control characters.
        /// </summary>
        /// <param name="_Builder">The <see cref="StringBuilder"/> to append to.</param>
        /// <param name="_Text">The text to append.</param>
        /// <returns><paramref name="_Builder"/>.</returns>
        private static StringBuilder AppendJsonString(StringBuilder _Builder, string? _Text)
        {
            if (_Text == null)
            {
                return _Builder.Append("null");
            }

            _Builder.Append('"');

            foreach (var _char in _Text)
            {
                switch (_char)
                {
                    case '"': _Builder.Append("\\\""); break;
                    case '\\': _Builder.Append("\\\\"); break;
                    case '\n': _Builder.Append("\\n"); break;
                    case '\r': _Builder.Append("\\r"); break;
                    case '\t': _Builder.Append("\\t"); break;
                    case < ' ': _Builder.Append("\\u").Append(((int)_char).ToString("x4")); break;
                    default: _Builder.Append(_char); break;
                }
            }

            return _Builder.Append('"');
        }
        #endregion
    }
}
