#nullable enable
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="string"/>. <br/>
    /// <i>The rich-text wrappers (<c>Bold</c>, <c>Color</c>, ...) are in <see cref="RichTextExtensions"/>.</i>
    /// </summary>
    public static class StringExtensions
    {
        #region Fields
        /// <summary>
        /// Finds word boundaries in camel or Pascal case: before an upper-case letter that follows a lower-case letter or digit, and before the last letter of an upper-case run that starts a new word.
        /// </summary>
        private static readonly Regex camelCaseBoundary = new(@"(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])");
        /// <summary>
        /// Matches the opening and closing tags removed by <see cref="RemoveRichText"/>.
        /// </summary>
        private static readonly Regex richTextTag = new(@"</?(?:b|i|u|s|sub|sup|mark|size|color|alpha|font|material|quad|sprite|style|link|a|noparse|align|cspace|indent|line-height|line-indent|lowercase|uppercase|smallcaps|mspace|margin|nobr|pos|rotate|voffset|width|gradient)(?:[\s=][^>]*)?/?>|<#[0-9a-fA-F]{3,8}>", RegexOptions.IgnoreCase);
        /// <summary>
        /// Matches the HTML ruby markup removed by <see cref="RemoveRubyText"/>, in this order: <br/>
        /// <c>rtc</c> elements with their content, up to <c>&lt;/rtc&gt;</c> or <c>&lt;/ruby&gt;</c>; <br/>
        /// <c>rt</c> and <c>rp</c> elements with their content, up to their end tag or, where HTML lets it be left out, the next <c>rt</c>, <c>rp</c> or <c>rtc</c>, <c>&lt;/rtc&gt;</c> or <c>&lt;/ruby&gt;</c>; <br/>
        /// any other <c>ruby</c>, <c>rb</c>, <c>rtc</c>, <c>rt</c> or <c>rp</c> tag, without its content.
        /// </summary>
        private static readonly Regex rubyMarkup = new(@"<rtc\b[^>]*>.*?(?:</rtc\s*>|(?=</ruby\s*>)|\z)|<(rt|rp)\b[^>]*>.*?(?:</\1\s*>|(?=<(?:rtc|rt|rp)\b|</(?:rtc|ruby)\s*>)|\z)|</?(?:ruby|rb|rtc|rt|rp)\b[^>]*>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
        #endregion

        #region Methods
        /// <summary>
        /// Inserts a space between the words of a camel- or Pascal-case identifier: <c>"maxHTTPRetries2Go"</c> becomes <c>"max HTTP Retries2 Go"</c>. <br/>
        /// <i>An upper-case run counts as one word (an acronym); digits stay with the word before them.</i>
        /// </summary>
        /// <param name="_String">The identifier to split.</param>
        /// <returns><paramref name="_String"/> with a space at every word boundary.</returns>
        public static string CamelCaseSpacing(this string _String)
        {
            return camelCaseBoundary.Replace(_String, " ");
        }

        /// <summary>
        /// Returns the longest prefix that every <see cref="string"/> starts with, compared ordinally.
        /// </summary>
        /// <param name="_Strings">The strings to compare.</param>
        /// <returns>The common prefix; <see cref="string.Empty"/> for an empty sequence.</returns>
        public static string CommonPrefix(this IEnumerable<string> _Strings)
        {
            string? _first = null;
            var _length = 0;

            foreach (var _string in _Strings)
            {
                if (_first is null)
                {
                    _first = _string;
                    _length = _string.Length;
                    continue;
                }

                _length = System.Math.Min(_length, _string.Length);

                for (var _i = 0; _i < _length; _i++)
                {
                    if (_string[_i] != _first[_i])
                    {
                        _length = _i;
                        break;
                    }
                }
            }

            return _first?[.._length] ?? string.Empty;
        }

        /// <summary>
        /// Escapes every rich-text tag by inserting a zero-width space (<c>U+200B</c>) after each <c>&lt;</c>, so Unity UI and TextMesh Pro show the tags as text. <br/>
        /// <b>The result differs from the input by invisible characters: copied text contains them, and comparing it with the original fails.</b>
        /// </summary>
        /// <param name="_String">The text whose tags to escape.</param>
        /// <returns><paramref name="_String"/> with a zero-width space after each <c>&lt;</c>.</returns>
        public static string EscapeRichText(this string _String)
        {
            return _String.Replace("<", "<\u200B");
        }

        /// <summary>
        /// Returns the text after the <paramref name="_Occurrence"/>th match of a regular expression. <br/>
        /// <i><paramref name="_Pattern"/> is a regular expression, not literal text (use <see cref="Regex.Escape"/> for literals); a new <see cref="Regex"/> is built per call.</i>
        /// </summary>
        /// <param name="_String">The text to search.</param>
        /// <param name="_Pattern">The regular expression to find.</param>
        /// <param name="_Occurrence">Which match to use, starting at <c>1</c>; matches don't overlap.</param>
        /// <param name="_RightToLeft">True to count matches from the end, false to count from the start.</param>
        /// <param name="_Length">The most characters to return; <c>0</c> returns everything after the match.</param>
        /// <returns>The text after the match, or <c>null</c> when there are fewer than <paramref name="_Occurrence"/> matches.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Occurrence"/> is <c>0</c>.</exception>
        public static string? ExtractAfter(this string _String, string _Pattern, uint _Occurrence = 1, bool _RightToLeft = false, int _Length = 0)
        {
            if (FindMatch(_String, _Pattern, _Occurrence, _RightToLeft) is not { } _match)
            {
                return null;
            }

            var _start = _match.Index + _match.Length;
            var _end = _Length > 0 ? System.Math.Min(_start + _Length, _String.Length) : _String.Length;

            return _String[_start.._end];
        }

        /// <summary>
        /// Returns the text before the <paramref name="_Occurrence"/>th match of a regular expression. <br/>
        /// <i><paramref name="_Pattern"/> is a regular expression, not literal text (use <see cref="Regex.Escape"/> for literals); a new <see cref="Regex"/> is built per call.</i>
        /// </summary>
        /// <param name="_String">The text to search.</param>
        /// <param name="_Pattern">The regular expression to find.</param>
        /// <param name="_Occurrence">Which match to use, starting at <c>1</c>; matches don't overlap.</param>
        /// <param name="_RightToLeft">True to count matches from the end, false to count from the start.</param>
        /// <param name="_Length">The most characters to return, ending at the match; <c>0</c> returns everything before the match.</param>
        /// <returns>The text before the match, or <c>null</c> when there are fewer than <paramref name="_Occurrence"/> matches.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Occurrence"/> is <c>0</c>.</exception>
        public static string? ExtractBefore(this string _String, string _Pattern, uint _Occurrence = 1, bool _RightToLeft = false, int _Length = 0)
        {
            if (FindMatch(_String, _Pattern, _Occurrence, _RightToLeft) is not { } _match)
            {
                return null;
            }

            var _start = _Length > 0 ? System.Math.Max(_match.Index - _Length, 0) : 0;

            return _String[_start.._match.Index];
        }

        /// <summary>
        /// Returns the shortest text between a match of <paramref name="_StartPattern"/> and the following match of <paramref name="_EndPattern"/>, across line breaks. <br/>
        /// <i>Both patterns are regular expressions, not literal text (use <see cref="Regex.Escape"/> for literals); a new <see cref="Regex"/> is built per call.</i>
        /// </summary>
        /// <param name="_String">The text to search.</param>
        /// <param name="_StartPattern">The regular expression before the text.</param>
        /// <param name="_EndPattern">The regular expression after the text.</param>
        /// <param name="_Occurrence">Which start/end pair to use, starting at <c>1</c>; pairs don't overlap.</param>
        /// <param name="_RightToLeft">True to count pairs from the end, false to count from the start.</param>
        /// <returns>The text between the patterns, or <c>null</c> when there are fewer than <paramref name="_Occurrence"/> pairs.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Occurrence"/> is <c>0</c>.</exception>
        public static string? ExtractBetween(this string _String, string _StartPattern, string _EndPattern, uint _Occurrence = 1, bool _RightToLeft = false)
        {
            return FindMatch(_String, $"(?:{_StartPattern})(?<content>.*?)(?:{_EndPattern})", _Occurrence, _RightToLeft, RegexOptions.Singleline)?.Groups["content"].Value;
        }

        /// <summary>
        /// Finds the <paramref name="_Occurrence"/>th non-overlapping match of a regular expression.
        /// </summary>
        /// <param name="_String">The text to search.</param>
        /// <param name="_Pattern">The regular expression to find.</param>
        /// <param name="_Occurrence">Which match to return, starting at <c>1</c>.</param>
        /// <param name="_RightToLeft">True to count matches from the end, false to count from the start.</param>
        /// <param name="_Options">Additional <see cref="RegexOptions"/>.</param>
        /// <returns>The match, or <c>null</c> when there are fewer than <paramref name="_Occurrence"/> matches.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Occurrence"/> is <c>0</c>.</exception>
        private static Match? FindMatch(string _String, string _Pattern, uint _Occurrence, bool _RightToLeft, RegexOptions _Options = RegexOptions.None)
        {
            if (_Occurrence == 0)
            {
                throw new ArgumentOutOfRangeException(nameof(_Occurrence), _Occurrence, "The first occurrence is 1.");
            }

            var _match = Regex.Match(_String, _Pattern, _RightToLeft ? _Options | RegexOptions.RightToLeft : _Options);

            for (var _i = 1u; _i < _Occurrence && _match.Success; _i++)
            {
                _match = _match.NextMatch();
            }

            return _match.Success ? _match : null;
        }

        /// <summary>
        /// Counts the whitespace characters at the start of the <see cref="string"/>, as <see cref="char.IsWhiteSpace(char)"/> defines them.
        /// </summary>
        /// <param name="_String">The <see cref="string"/> to check.</param>
        /// <returns>The number of leading whitespace characters.</returns>
        public static int LeadingWhitespacesCount(this string _String)
        {
            var _count = 0;

            while (_count < _String.Length && char.IsWhiteSpace(_String[_count]))
            {
                _count++;
            }

            return _count;
        }

        /// <summary>
        /// Returns the index of the <paramref name="_Occurrence"/>th match of <paramref name="_Value"/>, counted from the start. <br/>
        /// <i>Matches don't overlap; an empty <paramref name="_Value"/> returns <c>0</c>.</i>
        /// </summary>
        /// <param name="_String">The <see cref="string"/> to search.</param>
        /// <param name="_Value">The text to find.</param>
        /// <param name="_Occurrence">Which match to return, starting at <c>1</c>.</param>
        /// <param name="_StringComparison">How to compare.</param>
        /// <returns>The index of the match, or <c>-1</c> when there are fewer than <paramref name="_Occurrence"/> matches.</returns>
        public static int NthIndexOf(this string _String, string _Value, int _Occurrence = 1, StringComparison _StringComparison = StringComparison.Ordinal)
        {
            var _index = -1;
            var _startIndex = 0;

            for (var _i = 0; _i < _Occurrence; _i++)
            {
                _index = _String.IndexOf(_Value, _startIndex, _StringComparison);

                if (_index == -1)
                {
                    return -1;
                }

                _startIndex = _index + _Value.Length;
            }

            return _index;
        }

        /// <summary>
        /// Returns the index of the <paramref name="_Occurrence"/>th match of <paramref name="_Value"/>, counted from the end. <br/>
        /// <i>Matches don't overlap.</i>
        /// </summary>
        /// <param name="_String">The <see cref="string"/> to search.</param>
        /// <param name="_Value">The text to find.</param>
        /// <param name="_Occurrence">Which match to return, starting at <c>1</c>.</param>
        /// <param name="_StringComparison">How to compare.</param>
        /// <returns>The index of the match, or <c>-1</c> when there are fewer than <paramref name="_Occurrence"/> matches.</returns>
        public static int NthIndexOfLast(this string _String, string _Value, int _Occurrence = 1, StringComparison _StringComparison = StringComparison.Ordinal)
        {
            var _index = -1;
            var _end = _String.Length;

            for (var _i = 0; _i < _Occurrence; _i++)
            {
                if (_end == 0)
                {
                    return -1;
                }

                _index = _String.LastIndexOf(_Value, _end - 1, _end, _StringComparison);

                if (_index == -1)
                {
                    return -1;
                }

                _end = _index;
            }

            return _index;
        }

        /// <summary>
        /// Removes every occurrence of a character.
        /// </summary>
        /// <param name="_String">The <see cref="string"/> to change.</param>
        /// <param name="_Character">The character to remove.</param>
        /// <returns><paramref name="_String"/> without <paramref name="_Character"/>; the same instance when it doesn't contain it.</returns>
        public static string RemoveCharacters(this string _String, char _Character)
        {
            return _String.IndexOf(_Character) < 0 ? _String : _String.Replace(_Character.ToString(), string.Empty);
        }

        /// <summary>
        /// Removes every occurrence of each of the given characters, compared ordinally, in one pass. <br/>
        /// <i>Accepts a <see cref="string"/> or a <see cref="char"/> array: <c>text.RemoveCharacters("-_.")</c>.</i>
        /// </summary>
        /// <param name="_String">The <see cref="string"/> to change.</param>
        /// <param name="_Characters">The characters to remove.</param>
        /// <returns><paramref name="_String"/> without the characters; the same instance when it contains none of them.</returns>
        public static string RemoveCharacters(this string _String, ReadOnlySpan<char> _Characters)
        {
            var _first = _String.AsSpan().IndexOfAny(_Characters);

            if (_first < 0)
            {
                return _String;
            }

            var _buffer = ArrayPool<char>.Shared.Rent(_String.Length);
            _String.CopyTo(0, _buffer, 0, _first);
            var _count = _first;

            for (var _i = _first + 1; _i < _String.Length; _i++)
            {
                if (_Characters.IndexOf(_String[_i]) < 0)
                {
                    _buffer[_count++] = _String[_i];
                }
            }

            var _result = new string(_buffer, 0, _count);
            ArrayPool<char>.Shared.Return(_buffer);

            return _result;
        }

        /// <summary>
        /// Removes the last occurrence of a character.
        /// </summary>
        /// <param name="_String">The <see cref="string"/> to change.</param>
        /// <param name="_Character">The character to remove.</param>
        /// <returns><paramref name="_String"/> without its last <paramref name="_Character"/>; the same instance when it doesn't contain it.</returns>
        public static string RemoveLast(this string _String, char _Character)
        {
            var _index = _String.LastIndexOf(_Character);
            return _index == -1 ? _String : _String.Remove(_index, 1);
        }

        /// <summary>
        /// Removes the last occurrence of a <see cref="string"/>.
        /// </summary>
        /// <param name="_String">The <see cref="string"/> to change.</param>
        /// <param name="_Value">The text to remove.</param>
        /// <param name="_StringComparison">How to compare.</param>
        /// <returns><paramref name="_String"/> without its last <paramref name="_Value"/>; the same instance when it doesn't contain it.</returns>
        public static string RemoveLast(this string _String, string _Value, StringComparison _StringComparison = StringComparison.Ordinal)
        {
            var _index = _String.LastIndexOf(_Value, _StringComparison);
            return _index == -1 ? _String : _String.Remove(_index, _Value.Length);
        }

        /// <summary>
        /// Keeps only the ASCII digits <c>0</c> to <c>9</c>. <br/>
        /// <i>Other Unicode digits (e.g. Arabic-Indic) are removed too.</i>
        /// </summary>
        /// <param name="_String">The <see cref="string"/> to change.</param>
        /// <returns>The digits of <paramref name="_String"/> in order.</returns>
        public static string RemoveNonDigits(this string _String)
        {
            return Keep(_String, default(AsciiDigit));
        }

        /// <summary>
        /// Removes the rich-text tags of Unity UI, TextMesh Pro and the Console: <c>b</c>, <c>i</c>, <c>u</c>, <c>s</c>, <c>sub</c>, <c>sup</c>, <c>mark</c>, <c>size</c>, <c>color</c>, <c>alpha</c>, <c>font</c>, <c>material</c>, <c>quad</c>, <c>sprite</c>, <c>style</c>, <c>link</c>, <c>a</c>, <c>noparse</c>, <c>align</c>, <c>cspace</c>, <c>indent</c>, <c>line-height</c>, <c>line-indent</c>, <c>lowercase</c>, <c>uppercase</c>, <c>smallcaps</c>, <c>mspace</c>, <c>margin</c>, <c>nobr</c>, <c>pos</c>, <c>rotate</c>, <c>voffset</c>, <c>width</c>, <c>gradient</c> and <c>&lt;#RRGGBB&gt;</c> colors. <br/>
        /// <i>Tag names are case-insensitive; the text inside the tags stays.</i>
        /// </summary>
        /// <param name="_String">The <see cref="string"/> to change.</param>
        /// <returns><paramref name="_String"/> without the tags.</returns>
        public static string RemoveRichText(this string _String)
        {
            return richTextTag.Replace(_String, string.Empty);
        }

        /// <summary>
        /// Removes HTML ruby markup and keeps the base text: <c>"&lt;ruby&gt;漢&lt;rt&gt;kan&lt;/rt&gt;&lt;/ruby&gt;"</c> becomes <c>"漢"</c>. <br/>
        /// <i>Removes the <c>ruby</c> and <c>rb</c> tags, and the <c>rt</c>, <c>rp</c> and <c>rtc</c> elements with their content. Tags may have attributes and any letter case; end tags HTML lets you leave out may be missing.</i>
        /// </summary>
        /// <param name="_String">The <see cref="string"/> to change.</param>
        /// <returns><paramref name="_String"/> with only the base text of each ruby element.</returns>
        public static string RemoveRubyText(this string _String)
        {
            return rubyMarkup.Replace(_String, string.Empty);
        }

        /// <summary>
        /// Keeps only letters and digits, as <see cref="char.IsLetterOrDigit(char)"/> defines them (including non-ASCII letters like <c>ä</c> or <c>日</c>), and optionally whitespace.
        /// </summary>
        /// <param name="_String">The <see cref="string"/> to change.</param>
        /// <param name="_RemoveWhitespaces">True to remove whitespace too, false to keep it.</param>
        /// <returns><paramref name="_String"/> without the other characters.</returns>
        public static string RemoveSpecialCharacters(this string _String, bool _RemoveWhitespaces = false)
        {
            return _RemoveWhitespaces ? Keep(_String, default(LetterOrDigit)) : Keep(_String, default(LetterDigitOrWhitespace));
        }

        /// <summary>
        /// Removes every occurrence of each of the given strings, one after another.
        /// </summary>
        /// <param name="_String">The <see cref="string"/> to change.</param>
        /// <param name="_Values">The texts to remove, in this order.</param>
        /// <param name="_StringComparison">How to compare.</param>
        /// <returns><paramref name="_String"/> without the texts.</returns>
        public static string RemoveStrings(this string _String, IEnumerable<string> _Values, StringComparison _StringComparison = StringComparison.Ordinal)
        {
            foreach (var _value in _Values)
            {
                _String = _String.Replace(_value, string.Empty, _StringComparison);
            }

            return _String;
        }

        /// <summary>
        /// Removes every whitespace character, as <see cref="char.IsWhiteSpace(char)"/> defines them (spaces, tabs, line breaks, non-breaking spaces, ...).
        /// </summary>
        /// <param name="_String">The <see cref="string"/> to change.</param>
        /// <returns><paramref name="_String"/> without whitespace.</returns>
        public static string RemoveWhitespaces(this string _String)
        {
            return Keep(_String, default(NotWhitespace));
        }

        /// <summary>
        /// Replaces the first occurrence of <paramref name="_OldValue"/>.
        /// </summary>
        /// <param name="_String">The <see cref="string"/> to change.</param>
        /// <param name="_OldValue">The text to replace; must not be empty.</param>
        /// <param name="_NewValue">The replacement.</param>
        /// <param name="_StringComparison">How to compare.</param>
        /// <returns>The changed <see cref="string"/>; the same instance when <paramref name="_OldValue"/> isn't found.</returns>
        /// <exception cref="ArgumentException">When <paramref name="_OldValue"/> is empty.</exception>
        public static string ReplaceFirst(this string _String, string _OldValue, string _NewValue, StringComparison _StringComparison = StringComparison.Ordinal)
        {
            ThrowIfEmpty(_OldValue);
            return Splice(_String, _String.IndexOf(_OldValue, _StringComparison), _OldValue.Length, _NewValue);
        }

        /// <summary>
        /// Replaces the last occurrence of <paramref name="_OldValue"/>.
        /// </summary>
        /// <param name="_String">The <see cref="string"/> to change.</param>
        /// <param name="_OldValue">The text to replace; must not be empty.</param>
        /// <param name="_NewValue">The replacement.</param>
        /// <param name="_StringComparison">How to compare.</param>
        /// <returns>The changed <see cref="string"/>; the same instance when <paramref name="_OldValue"/> isn't found.</returns>
        /// <exception cref="ArgumentException">When <paramref name="_OldValue"/> is empty.</exception>
        public static string ReplaceLast(this string _String, string _OldValue, string _NewValue, StringComparison _StringComparison = StringComparison.Ordinal)
        {
            ThrowIfEmpty(_OldValue);
            return Splice(_String, _String.LastIndexOf(_OldValue, _StringComparison), _OldValue.Length, _NewValue);
        }

        /// <summary>
        /// Replaces the <paramref name="_Occurrence"/>th occurrence of <paramref name="_OldValue"/>, counted from the start; occurrences don't overlap.
        /// </summary>
        /// <param name="_String">The <see cref="string"/> to change.</param>
        /// <param name="_OldValue">The text to replace; must not be empty.</param>
        /// <param name="_NewValue">The replacement.</param>
        /// <param name="_Occurrence">Which occurrence to replace, starting at <c>1</c>.</param>
        /// <param name="_StringComparison">How to compare.</param>
        /// <returns>The changed <see cref="string"/>; the same instance when there are fewer than <paramref name="_Occurrence"/> occurrences.</returns>
        /// <exception cref="ArgumentException">When <paramref name="_OldValue"/> is empty.</exception>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Occurrence"/> is less than <c>1</c>.</exception>
        public static string ReplaceNth(this string _String, string _OldValue, string _NewValue, int _Occurrence, StringComparison _StringComparison = StringComparison.Ordinal)
        {
            ThrowIfEmpty(_OldValue);

            if (_Occurrence < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(_Occurrence), _Occurrence, "The first occurrence is 1.");
            }

            return Splice(_String, _String.NthIndexOf(_OldValue, _Occurrence, _StringComparison), _OldValue.Length, _NewValue);
        }

        /// <summary>
        /// Replaces <paramref name="_Length"/> characters at <paramref name="_Index"/> with <paramref name="_Insert"/>, in one allocation.
        /// </summary>
        /// <param name="_String">The <see cref="string"/> to change.</param>
        /// <param name="_Index">Where to replace; <c>-1</c> returns <paramref name="_String"/> unchanged.</param>
        /// <param name="_Length">How many characters to replace.</param>
        /// <param name="_Insert">The replacement.</param>
        /// <returns>The changed <see cref="string"/>.</returns>
        private static string Splice(string _String, int _Index, int _Length, string _Insert)
        {
            if (_Index < 0)
            {
                return _String;
            }

            return string.Create(_String.Length - _Length + _Insert.Length, (_String, _Index, _Length, _Insert), static (_Span, _State) =>
            {
                var (_string, _index, _length, _insert) = _State;
                _string.AsSpan(0, _index).CopyTo(_Span);
                _insert.AsSpan().CopyTo(_Span[_index..]);
                _string.AsSpan(_index + _length).CopyTo(_Span[(_index + _insert.Length)..]);
            });
        }

        /// <summary>
        /// Throws when the text to replace is empty.
        /// </summary>
        /// <param name="_OldValue">The text to replace.</param>
        /// <exception cref="ArgumentException">When <paramref name="_OldValue"/> is empty.</exception>
        private static void ThrowIfEmpty(string _OldValue)
        {
            if (_OldValue.Length == 0)
            {
                throw new ArgumentException("The text to replace must not be empty.", nameof(_OldValue));
            }
        }

        /// <summary>
        /// Builds a Unity Console hyperlink: <c>&lt;a href="path" line="12"&gt;content&lt;/a&gt;</c>. <br/>
        /// <i>Clicking it in the Console opens the file at the line; other text components show the tag as written.</i>
        /// </summary>
        /// <param name="_Path">The file path or URL to link to.</param>
        /// <param name="_Content">The visible text; <c>null</c> shows <paramref name="_Path"/>.</param>
        /// <param name="_Line">The line to open, or <c>null</c> for none.</param>
        /// <returns>The hyperlink tag.</returns>
        public static string ToHyperlink(this string _Path, string? _Content = null, int? _Line = null)
        {
            var _line = _Line is { } _value ? $" line=\"{_value}\"" : string.Empty;
            return $"<a href=\"{_Path}\"{_line}>{_Content ?? _Path}</a>";
        }

        /// <summary>
        /// Converts an absolute path into a path relative to the project: <c>C:/Project/Assets/A.cs</c> becomes <c>Assets/A.cs</c>. <br/>
        /// With <paramref name="_Folder"/>, returns the part from the first occurrence of that folder onwards instead. <br/>
        /// <i>Backslashes are converted to forward slashes. Reads <see cref="Application.dataPath"/>.</i>
        /// </summary>
        /// <param name="_AbsolutePath">The absolute path to convert.</param>
        /// <param name="_Folder">The folder to start the relative path at, or <c>null</c> for the project folder.</param>
        /// <returns>The relative path with forward slashes; for a path outside the project, the whole path with forward slashes.</returns>
        /// <exception cref="ArgumentException">When <paramref name="_Folder"/> is not part of <paramref name="_AbsolutePath"/>.</exception>
        [Obsolete("Finds the folder by its text only, so a folder whose name contains it gives a wrong path. Use Path.GetRelativePath.")]
        public static string ToRelativePath(this string _AbsolutePath, string? _Folder = null)
        {
            var _path = _AbsolutePath.Replace('\\', '/');

            if (!string.IsNullOrEmpty(_Folder))
            {
                var _index = _path.IndexOf(_Folder!.Replace('\\', '/'), StringComparison.Ordinal);
                return _index >= 0 ? _path[_index..] : throw new ArgumentException($"{_Folder} is not part of {_AbsolutePath}.", nameof(_Folder));
            }

            var _dataPath = Application.dataPath;
            return _path.Replace(_dataPath, Path.GetFileName(_dataPath));
        }

        /// <summary>
        /// Converts the text to title case with the invariant culture: <c>"hELLO wORLD"</c> becomes <c>"Hello World"</c>. <br/>
        /// <i>The text is lower-cased first, so acronyms lose their capitals: <c>"NASA"</c> becomes <c>"Nasa"</c>.</i>
        /// </summary>
        /// <param name="_String">The text to convert.</param>
        /// <returns><paramref name="_String"/> in title case.</returns>
        public static string ToTitleCaseInvariant(this string _String)
        {
            return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(_String.ToLowerInvariant());
        }

        /// <summary>
        /// Removes up to <paramref name="_MaxAmount"/> leading occurrences of <paramref name="_Character"/>.
        /// </summary>
        /// <param name="_String">The <see cref="string"/> to trim.</param>
        /// <param name="_MaxAmount">The most characters to remove.</param>
        /// <param name="_Character">The character to remove.</param>
        /// <returns>The trimmed <see cref="string"/>; the same instance when nothing was removed.</returns>
        public static string TrimStartMax(this string _String, int _MaxAmount, char _Character = ' ')
        {
            var _max = System.Math.Min(_MaxAmount, _String.Length);
            var _count = 0;

            while (_count < _max && _String[_count] == _Character)
            {
                _count++;
            }

            return _count > 0 ? _String[_count..] : _String;
        }

        /// <summary>
        /// Returns the characters the filter keeps, in one pass and one allocation.
        /// </summary>
        /// <param name="_String">The <see cref="string"/> to filter.</param>
        /// <param name="_Filter">Decides which characters to keep.</param>
        /// <typeparam name="F">The filter type; a struct, so the calls are not virtual.</typeparam>
        /// <returns>The kept characters; the same instance when all are kept.</returns>
        private static string Keep<F>(string _String, F _Filter) where F : struct, ICharFilter
        {
            var _buffer = ArrayPool<char>.Shared.Rent(_String.Length);
            var _count = 0;

            foreach (var _character in _String)
            {
                if (_Filter.Keep(_character))
                {
                    _buffer[_count++] = _character;
                }
            }

            var _result = _count == _String.Length ? _String : new string(_buffer, 0, _count);
            ArrayPool<char>.Shared.Return(_buffer);

            return _result;
        }
        #endregion

        #region Types
        /// <summary>
        /// Decides which characters <see cref="Keep{F}"/> keeps.
        /// </summary>
        private interface ICharFilter
        {
            /// <summary>
            /// Decides whether to keep a character.
            /// </summary>
            /// <param name="_Character">The character to check.</param>
            /// <returns>True if the character is kept, false otherwise.</returns>
            bool Keep(char _Character);
        }

        /// <summary>
        /// Keeps the ASCII digits.
        /// </summary>
        private readonly struct AsciiDigit : ICharFilter
        {
            /// <inheritdoc/>
            public bool Keep(char _Character) => _Character is >= '0' and <= '9';
        }

        /// <summary>
        /// Keeps letters and digits.
        /// </summary>
        private readonly struct LetterOrDigit : ICharFilter
        {
            /// <inheritdoc/>
            public bool Keep(char _Character) => char.IsLetterOrDigit(_Character);
        }

        /// <summary>
        /// Keeps letters, digits and whitespace.
        /// </summary>
        private readonly struct LetterDigitOrWhitespace : ICharFilter
        {
            /// <inheritdoc/>
            public bool Keep(char _Character) => char.IsLetterOrDigit(_Character) || char.IsWhiteSpace(_Character);
        }

        /// <summary>
        /// Keeps everything but whitespace.
        /// </summary>
        private readonly struct NotWhitespace : ICharFilter
        {
            /// <inheritdoc/>
            public bool Keep(char _Character) => !char.IsWhiteSpace(_Character);
        }
        #endregion
    }
}
