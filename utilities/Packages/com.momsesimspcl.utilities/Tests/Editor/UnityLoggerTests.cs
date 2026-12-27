#if !UNITY_WEBGL
using System;
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for <see cref="UnityLogger"/>.
    /// </summary>
    internal sealed class UnityLoggerTests
    {
        #region Fields
        /// <summary>
        /// The log file of the current test.
        /// </summary>
        private string path = string.Empty;
        #endregion

        #region Methods
        /// <summary>
        /// Picks a new temporary file.
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            this.path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".txt");
        }

        /// <summary>
        /// Stops the logger and deletes the file.
        /// </summary>
        [TearDown]
        public void TearDown()
        {
            UnityLogger.Stop();

            if (!string.IsNullOrEmpty(this.path))
            {
                File.Delete(this.path);
            }
        }

        /// <summary>
        /// <see cref="UnityLogger.Start(string, LogType[])"/> replaces the old content and skips excluded types; v4 left the tail of a longer previous log.
        /// </summary>
        [Test]
        public void Start_TruncatesAndFilters()
        {
            File.WriteAllText(this.path, new string('x', 10_000));

            UnityLogger.Start(this.path, LogType.Warning);
            Debug.Log("kept message");
            Debug.LogWarning("excluded message");
            UnityLogger.Stop();

            var _text = File.ReadAllText(this.path);
            StringAssert.StartsWith("Log" + Environment.NewLine + "kept message", _text);
            StringAssert.DoesNotContain("excluded message", _text);
            StringAssert.DoesNotContain("xxx", _text);
            Assert.IsFalse(UnityLogger.IsRunning);
        }

        /// <summary>
        /// Starting twice writes each message once; v4 subscribed again on every start.
        /// </summary>
        [Test]
        public void Start_Twice_WritesOnce()
        {
            UnityLogger.Start(this.path);
            UnityLogger.Start(this.path);
            Debug.Log("once");
            UnityLogger.Stop();

            var _text = File.ReadAllText(this.path);
            Assert.AreEqual(_text.IndexOf("once", StringComparison.Ordinal), _text.LastIndexOf("once", StringComparison.Ordinal));
        }

        /// <summary>
        /// A run started in Play Mode stops when Play Mode exits, through <see cref="Application.quitting"/>.
        /// </summary>
        [UnityTest]
        public IEnumerator PlayModeExit_Stops()
        {
            yield return new EnterPlayMode();

            // Entering and exiting Play Mode reload the domain and reset this instance's fields, so use a fixed name.
            this.path = Path.Combine(Path.GetTempPath(), "MomSesImSpcl.UnityLoggerTests.txt");
            UnityLogger.Start(this.path);
            Assert.IsTrue(UnityLogger.IsRunning);

            yield return new ExitPlayMode();

            Assert.IsFalse(UnityLogger.IsRunning);
            File.Delete(Path.Combine(Path.GetTempPath(), "MomSesImSpcl.UnityLoggerTests.txt"));
        }
        #endregion
    }
}
#endif
