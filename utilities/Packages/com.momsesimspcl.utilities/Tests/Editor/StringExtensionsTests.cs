using System;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for <see cref="StringExtensions"/>, <see cref="StringBuilderExtensions"/>, <see cref="RichTextExtensions"/> and <see cref="EnumExtensions"/>.
    /// </summary>
    internal sealed class StringExtensionsTests
    {
        #region Enums
        /// <summary>
        /// <see cref="byte"/>-backed <see cref="Enum"/> for the size check of <see cref="EnumExtensions.ToInt{E}"/>.
        /// </summary>
        private enum ByteEnum : byte { A = 3 }
        #endregion

        #region Methods
        /// <summary>
        /// <see cref="StringExtensions.ExtractBetween"/> keeps alternations in each pattern and spans line breaks; v4 merged the patterns and stopped at line breaks.
        /// </summary>
        [Test]
        public void ExtractBetween_AlternationAndLineBreaks()
        {
            Assert.AreEqual("x", "b[x]".ExtractBetween(@"a\[|b\[", @"\]"));
            Assert.AreEqual("1\n2", "<1\n2>".ExtractBetween("<", ">"));
            Assert.AreEqual("y", "<x><y>".ExtractBetween("<", ">", 2));
            Assert.AreEqual("y", "<x><y>".ExtractBetween("<", ">", _RightToLeft: true));
            Assert.IsNull("<x>".ExtractBetween("<", ">", 2));
            Assert.Throws<ArgumentOutOfRangeException>(() => "<x>".ExtractBetween("<", ">", 0));
        }

        /// <summary>
        /// <see cref="StringExtensions.ExtractAfter"/> and <see cref="StringExtensions.ExtractBefore"/> count matches from either end and cut to the length.
        /// </summary>
        [Test]
        public void ExtractAfterAndBefore_CountAndLength()
        {
            Assert.AreEqual("b-c", "a-b-c".ExtractAfter("-"));
            Assert.AreEqual("c", "a-b-c".ExtractAfter("-", _RightToLeft: true));
            Assert.AreEqual("b", "a-b-c".ExtractAfter("-", _Length: 1));
            Assert.AreEqual("a-b", "a-b-c".ExtractBefore("-", 2));
            Assert.AreEqual("b", "a-b-c".ExtractBefore("-", _RightToLeft: true, _Length: 1));
            Assert.IsNull("abc".ExtractAfter("-"));
        }

        /// <summary>
        /// <see cref="StringExtensions.NthIndexOfLast"/> returns <c>-1</c> after a match at index <c>0</c>; v4 threw.
        /// </summary>
        [Test]
        public void NthIndexOfLast_AfterMatchAtStart_ReturnsMinusOne()
        {
            Assert.AreEqual(-1, "ab".NthIndexOfLast("a", 2));
            Assert.AreEqual(0, "aXa".NthIndexOfLast("a", 2));
            Assert.AreEqual(2, "aaa".NthIndexOfLast("a"));
        }

        /// <summary>
        /// <see cref="StringExtensions.RemoveWhitespaces"/> removes tabs, line breaks and non-breaking spaces; v4 removed only <c>' '</c>.
        /// </summary>
        [Test]
        public void RemoveWhitespaces_RemovesAllWhitespace()
        {
            Assert.AreEqual("abc", " a\tb\n\u00A0c ".RemoveWhitespaces());
            const string _noWhitespace = "abc";
            Assert.AreSame(_noWhitespace, _noWhitespace.RemoveWhitespaces());
        }

        /// <summary>
        /// The character filters keep the right characters.
        /// </summary>
        [Test]
        public void CharacterFilters_KeepTheRightCharacters()
        {
            Assert.AreEqual("12", "a1٣b2".RemoveNonDigits());
            Assert.AreEqual("äb 1", "ä-b 1!".RemoveSpecialCharacters());
            Assert.AreEqual("äb1", "ä-b 1!".RemoveSpecialCharacters(true));
            Assert.AreEqual("abc", "a-b_c.".RemoveCharacters("-_."));
            Assert.AreEqual("ac", "abcb".RemoveCharacters('b'));
            Assert.AreEqual("ac", "a--b--c".RemoveStrings(new[] { "--", "b" }));
        }

        /// <summary>
        /// The Replace methods change the right occurrence and reject an empty value.
        /// </summary>
        [Test]
        public void Replace_ChangesRightOccurrence()
        {
            Assert.AreEqual("X-a-a", "a-a-a".ReplaceFirst("a", "X"));
            Assert.AreEqual("a-a-X", "a-a-a".ReplaceLast("A", "X", StringComparison.OrdinalIgnoreCase));
            Assert.AreEqual("a-XY-a", "a-a-a".ReplaceNth("a", "XY", 2));
            Assert.AreEqual("abc", "abc".ReplaceNth("a", "X", 2));
            Assert.Throws<ArgumentException>(() => "abc".ReplaceFirst(string.Empty, "X"));
        }

        /// <summary>
        /// <see cref="StringExtensions.CamelCaseSpacing"/> keeps acronyms together.
        /// </summary>
        [Test]
        public void CamelCaseSpacing_KeepsAcronyms()
        {
            Assert.AreEqual("max HTTP Retries2 Go", "maxHTTPRetries2Go".CamelCaseSpacing());
            Assert.AreEqual("Player Health", "PlayerHealth".CamelCaseSpacing());
        }

        /// <summary>
        /// <see cref="StringExtensions.RemoveRichText"/> removes TextMesh Pro tags too and keeps unknown tags.
        /// </summary>
        [Test]
        public void RemoveRichText_RemovesKnownTags()
        {
            Assert.AreEqual("a b c d e", "<b>a</b> <color=#FF0000>b</color> <size=50%>c</size> <s>d</s> <#FFF>e".RemoveRichText());
            Assert.AreEqual("x<br>y", "x<br>y".RemoveRichText());
        }

        /// <summary>
        /// The remaining string helpers.
        /// </summary>
        [Test]
        public void MiscHelpers()
        {
            Assert.AreEqual("ab", new[] { "abc", "abd", "ab" }.CommonPrefix());
            Assert.AreEqual(string.Empty, Array.Empty<string>().CommonPrefix());
            Assert.AreEqual("Hello World", "hELLO wORLD".ToTitleCaseInvariant());
            Assert.AreEqual(" x", "   x".TrimStartMax(2));
            Assert.AreEqual(2, "\t x".LeadingWhitespacesCount());
            Assert.AreEqual("<a href=\"p\" line=\"3\">c</a>", "p".ToHyperlink("c", 3));
        }

#pragma warning disable CS0618 // Obsolete, but it has to work until it is removed.
        /// <summary>
        /// <see cref="StringExtensions.ToRelativePath"/> converts a path inside the project, with either separator.
        /// </summary>
        [Test]
        public void ToRelativePath_ProjectPath()
        {
            var _windowsPath = Application.dataPath.Replace('/', '\\') + @"\Scripts\A.cs";
            Assert.AreEqual("Assets/Scripts/A.cs", _windowsPath.ToRelativePath());
            Assert.AreEqual("Assets/A/B.cs", @"C:\Project\Assets\A\B.cs".ToRelativePath("Assets"));
            Assert.Throws<ArgumentException>(() => "C:/x".ToRelativePath("Assets"));
        }

        /// <summary>
        /// <see cref="StringExtensions.ToRelativePath"/> works off the main thread: <see cref="Application.dataPath"/> doesn't throw there in the editor.
        /// </summary>
        [Test]
        public void ToRelativePath_WorkerThread_Works()
        {
            var _path = Task.Run(() => (Application.dataPath + "/A.cs").ToRelativePath()).Result;
            Assert.AreEqual("Assets/A.cs", _path);
        }
#pragma warning restore CS0618

        /// <summary>
        /// <see cref="RichTextExtensions"/> handles strings, structs, <c>null</c> and destroyed <see cref="UnityEngine.Object"/>s.
        /// </summary>
        [Test]
        public void RichText_WrapsAnyValue()
        {
            string _null = null;
            var _destroyed = new GameObject("x");
            UnityEngine.Object.DestroyImmediate(_destroyed);

            Assert.AreEqual("<b>a</b>", "a".Bold());
            Assert.AreEqual("<i>5</i>", 5.Italic());
            Assert.AreEqual("<u>null</u>", _null.Underline());
            Assert.AreEqual("<color=red>x</color>", "x".Color(RichTextColor.Red));
            Assert.AreEqual("null", _destroyed.OrNull());
        }

        /// <summary>
        /// The <see cref="StringBuilderExtensions"/> append and insert the tags.
        /// </summary>
        [Test]
        public void StringBuilder_AppendsAndWraps()
        {
            var _builder = new StringBuilder("a").AppendBold("b").AppendColor("c", RichTextColor.Blue);
            Assert.AreEqual("a<b>b</b><color=blue>c</color>", _builder.ToString());
            Assert.AreEqual("x<color=red>y</color>", new StringBuilder("xy").Color(RichTextColor.Red, 1).GetAndClear());
        }

        /// <summary>
        /// <see cref="EnumExtensions.GetName{E}"/> matches <see cref="Enum.GetName"/>; the numeric conversions throw on a size mismatch in every build, not only in the editor.
        /// </summary>
        [Test]
        public void Enum_GetNameAndSizeCheck()
        {
            Assert.AreEqual(Enum.GetName(typeof(RichTextColor), RichTextColor.Teal), RichTextColor.Teal.GetName());
            Assert.IsNull(((RichTextColor)999).GetName());
            Assert.AreEqual(3, ByteEnum.A.ToByte());
            Assert.Throws<ArgumentException>(() => ByteEnum.A.ToInt());
        }

        /// <summary>
        /// <see cref="StringExtensions.EscapeRichText"/> puts a zero-width space after each <c>&lt;</c>.
        /// </summary>
        [Test]
        public void EscapeRichText_InsertsZeroWidthSpace()
        {
            Assert.AreEqual("<\u200Bb>x<\u200B/b> 1 <\u200B 2", "<b>x</b> 1 < 2".EscapeRichText());
        }

        /// <summary>
        /// Unity UI's legacy <see cref="TextGenerator"/> shows the escaped tags as text; the unescaped tag is parsed.
        /// </summary>
        [Test]
        public void EscapeRichText_LegacyTextShowsTags()
        {
            var _settings = new TextGenerationSettings
            {
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"),
                fontSize = 14,
                richText = true,
                scaleFactor = 1,
                color = Color.white,
                generationExtents = new Vector2(1000, 100),
                horizontalOverflow = HorizontalWrapMode.Overflow,
                verticalOverflow = VerticalWrapMode.Overflow
            };
            var _generator = new TextGenerator();
            var _plainWidth = _generator.GetPreferredWidth("x", _settings);

            Assert.Less(_generator.GetPreferredWidth("<b>x</b>", _settings), _plainWidth * 2);
            Assert.Greater(_generator.GetPreferredWidth("<b>x</b>".EscapeRichText(), _settings), _plainWidth * 4);
        }

        /// <summary>
        /// <see cref="StringExtensions.RemoveRubyText"/> keeps the base text, with attributes, any case, omitted end tags, <c>rp</c> and <c>rtc</c>.
        /// </summary>
        [Test]
        public void RemoveRubyText_KeepsBaseText()
        {
            Assert.AreEqual("漢字", "<ruby>漢<rt>kan</rt>字<rt>ji</rt></ruby>".RemoveRubyText());
            Assert.AreEqual("漢字", "<RUBY class=\"r\">漢<RT lang=en>kan</RT>字<rt>ji</ruby>".RemoveRubyText());
            Assert.AreEqual("a漢b", "a<ruby>漢<rp>(</rp><rt>kan<rp>)</rp></ruby>b".RemoveRubyText());
            Assert.AreEqual("漢", "<ruby><rb>漢</rb><rtc><rt>kan</rt>x</rtc></ruby>".RemoveRubyText());
            Assert.AreEqual("<rtl>x</rtl> <b>y</b>", "<rtl>x</rtl> <b>y</b>".RemoveRubyText());
        }

        /// <summary>
        /// Every <see cref="RichTextColor"/> tag is parsed by Unity UI's legacy <see cref="TextGenerator"/>: the tagged text is as wide as the plain text.
        /// </summary>
        [Test]
        public void RichTextColor_LegacyTextParsesEveryName()
        {
            var _settings = new TextGenerationSettings
            {
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"),
                fontSize = 14,
                richText = true,
                scaleFactor = 1,
                color = Color.white,
                generationExtents = new Vector2(1000, 100),
                horizontalOverflow = HorizontalWrapMode.Overflow,
                verticalOverflow = VerticalWrapMode.Overflow
            };
            var _generator = new TextGenerator();
            var _plainWidth = _generator.GetPreferredWidth("x", _settings);

            foreach (var _color in EnumInfo<RichTextColor>.Values)
            {
                Assert.AreEqual($"<color={_color.ToString().ToLowerInvariant()}>x</color>", "x".Color(_color));
                Assert.AreEqual(_plainWidth, _generator.GetPreferredWidth("x".Color(_color), _settings), 0.01f, _color.ToString());
            }
        }
        #endregion
    }
}
