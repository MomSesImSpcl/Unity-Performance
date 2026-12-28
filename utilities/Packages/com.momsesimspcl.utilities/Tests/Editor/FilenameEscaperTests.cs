using NUnit.Framework;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for <see cref="FilenameEscaper"/>.
    /// </summary>
    internal sealed class FilenameEscaperTests
    {
        #region Methods
        /// <summary>
        /// <see cref="FilenameEscaper.Escape"/> replaces <c>/</c> (invalid on every platform) with its hex code between two <c>$</c>.
        /// </summary>
        [Test]
        public void Escape_InvalidCharacter_IsHexEscaped()
        {
            Assert.AreEqual("a$2F$b", FilenameEscaper.Escape("a/b"));
        }

        /// <summary>
        /// <see cref="FilenameEscaper"/> round-trips any name, also names containing <c>$</c>; v4 turned <c>a$41$b</c> into <c>aAb</c> and threw on <c>$name$</c>.
        /// </summary>
        [Test]
        public void FilenameEscaper_RoundTrips()
        {
            Assert.AreEqual("a$3F$b$2A$$24$41$24$", FilenameEscaper.Escape("a?b*$41$"));
            Assert.AreEqual("$name$.txt", FilenameEscaper.Unescape("$name$.txt"));
            Assert.AreEqual("a?", FilenameEscaper.Unescape("a$3f$"));

            foreach (var _name in new[] { "plain.txt", "a$41$b", "<>:\"/\\|?*", "x\u0001y\u001F", "$", "$$$", "50$ off: a/b?", "ü日$7E$" })
            {
                var _escaped = FilenameEscaper.Escape(_name);

                Assert.AreEqual(-1, _escaped.IndexOfAny("<>:\"/\\|?*\u0000\u0001\u001F".ToCharArray()), _escaped);
                Assert.AreEqual(_name, FilenameEscaper.Unescape(_escaped), _escaped);
            }
        }
        #endregion
    }
}
