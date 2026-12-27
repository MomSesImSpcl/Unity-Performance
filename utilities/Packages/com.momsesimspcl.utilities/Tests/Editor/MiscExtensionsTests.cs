using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for <see cref="DateTimeExtensions"/>, <see cref="DirectoryInfoExtensions"/> and <see cref="PrettyPrintExtensions"/>.
    /// </summary>
    internal sealed class MiscExtensionsTests
    {
        #region Types
        /// <summary>
        /// Row for the formatters.
        /// </summary>
        private sealed class Row
        {
            public string Name;
            public int Health;
            public bool Alive;
            public float[] Scores;
        }
        #endregion

        #region Fields
        /// <summary>
        /// Rows for the formatters.
        /// </summary>
        private static readonly List<Row> rows = new()
        {
            new Row { Name = "a\"b", Health = 10, Alive = true, Scores = new[] { 1.5f } },
            new Row { Name = null, Health = 5, Alive = false, Scores = Array.Empty<float>() }
        };
        #endregion

        #region Methods
        /// <summary>
        /// <see cref="DateTimeExtensions.EstimateRemaining"/> averages over completed steps; v4 overestimated and was off by one.
        /// </summary>
        [Test]
        public void EstimateRemaining_AveragesCompletedSteps()
        {
            var _start = DateTime.UtcNow.AddSeconds(-10);

            Assert.AreEqual(20d, _start.EstimateRemaining(1, 3)!.Value.TotalSeconds, 0.5d);
            Assert.AreEqual(20d, _start.ToLocalTime().EstimateRemaining(1, 3)!.Value.TotalSeconds, 0.5d);
            Assert.IsNull(_start.EstimateRemaining(0, 3));
            Assert.AreEqual(TimeSpan.Zero, _start.EstimateRemaining(4, 3));
        }

        /// <summary>
        /// <see cref="DirectoryInfoExtensions.DeepCopy"/> copies into a folder inside the source without recursing, and leaves out excluded paths given with either separator.
        /// </summary>
        [Test]
        public void DeepCopy_TargetInsideSource_AndExcludes()
        {
            var _root = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N")));

            try
            {
                File.WriteAllText(Path.Combine(_root.FullName, "a.txt"), "a");
                Directory.CreateDirectory(Path.Combine(_root.FullName, "Sub"));
                File.WriteAllText(Path.Combine(_root.FullName, "Sub", "b.txt"), "b");
                File.WriteAllText(Path.Combine(_root.FullName, "Sub", "skip.txt"), "x");

                var _target = new DirectoryInfo(Path.Combine(_root.FullName, "Backup"));
                _root.DeepCopy(_target, "Sub/skip.txt");

                Assert.IsTrue(File.Exists(Path.Combine(_target.FullName, "a.txt")));
                Assert.IsTrue(File.Exists(Path.Combine(_target.FullName, "Sub", "b.txt")));
                Assert.IsFalse(File.Exists(Path.Combine(_target.FullName, "Sub", "skip.txt")));
                Assert.IsFalse(Directory.Exists(Path.Combine(_target.FullName, "Backup")));
                Assert.Throws<ArgumentException>(() => _root.DeepCopy(new DirectoryInfo(_root.FullName + Path.DirectorySeparatorChar)));
            }
            finally
            {
                _root.Delete(true);
            }
        }

        /// <summary>
        /// <see cref="PrettyPrintExtensions.PrettyJson{T}"/> writes valid, escaped JSON with typed values.
        /// </summary>
        [Test]
        public void PrettyJson_IsValidJson()
        {
            var _json = rows.PrettyJson(2, _Row => _Row.Name, _Row => _Row.Health, _Row => _Row.Alive, _Row => _Row.Scores);
            var _expected = "[\n" +
                            "  { \"Name\": \"a\\\"b\", \"Health\": 10, \"Alive\": true,  \"Scores\": [1.5] },\n" +
                            "  { \"Name\": null,   \"Health\": 5,  \"Alive\": false, \"Scores\": [] }\n" +
                            "]";

            Assert.AreEqual(_expected, _json);
            Assert.AreEqual("[]", new List<Row>().PrettyJson(0, _Row => _Row.Health));
        }

        /// <summary>
        /// <see cref="PrettyPrintExtensions"/>.PrintPretty aligns the columns, with and without names and title.
        /// </summary>
        [Test]
        public void PrintPretty_AlignsColumns()
        {
            Assert.AreEqual("[a\"b]  Health: 10 | Alive: True\n[null] Health: 5  | Alive: False\n", rows.PrintPretty(_Row => _Row.Name, _Row => _Row.Health, _Row => _Row.Alive));
            Assert.AreEqual("-10 | True\n-5  | False", rows.PrintPretty(false, false, null, _Row => _Row.Health, _Row => _Row.Alive));
            StringAssert.Contains(": 11\n", rows.PrintPretty(null, _Row => _Row.Health + 1));
        }
        #endregion
    }
}
