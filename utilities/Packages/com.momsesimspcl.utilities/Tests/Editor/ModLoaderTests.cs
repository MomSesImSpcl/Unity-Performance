using System;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// Edit Mode tests of <see cref="ModLoader"/> with good, broken and hostile mods.
    /// </summary>
    internal sealed class ModLoaderTests
    {
        /// <summary>
        /// A new folder per test.
        /// </summary>
        private string root;

        /// <summary>
        /// The marker of the loader.
        /// </summary>
        private string Marker => Path.Combine(root, "loading.txt");

        /// <summary>
        /// Creates the folder.
        /// </summary>
        [SetUp]
        public void Create() => Directory.CreateDirectory(Path.Combine(root = Path.Combine(Path.GetTempPath(), "ModLoaderTests" + Guid.NewGuid().ToString("N")), "mods"));

        /// <summary>
        /// Removes the folder.
        /// </summary>
        [TearDown]
        public void Remove() => Directory.Delete(root, true);

        /// <summary>
        /// Writes a file of a mod.
        /// </summary>
        /// <param name="_Mod">The folder of the mod.</param>
        /// <param name="_Name">The file.</param>
        /// <param name="_Text">Its content.</param>
        private void Write(string _Mod, string _Name, string _Text)
        {
            string _path = Path.Combine(root, "mods", _Mod, _Name);
            Directory.CreateDirectory(Path.GetDirectoryName(_path));
            File.WriteAllText(_path, _Text, new UTF8Encoding(false));
        }

        /// <summary>
        /// Writes a mod whose folder has the name of its id.
        /// </summary>
        /// <param name="_Id">The id.</param>
        /// <param name="_Requires">Ids with lowest versions, such as <c>"stones 1.0"</c>.</param>
        private void Add(string _Id, params string[] _Requires) =>
            Write(_Id, Mod.MANIFEST_NAME, $"{{\"id\":\"{_Id}\",\"version\":\"1.2\",\"api\":3,\"requires\":[{string.Join(",", _Requires.Select(_r => $"{{\"id\":\"{_r.Split(' ')[0]}\",\"version\":\"{_r.Split(' ')[1]}\"}}"))}]}}");

        /// <summary>
        /// Opens all mods, as a game with mod API 3 that still takes 2.
        /// </summary>
        /// <param name="_Off">Ids that are switched off.</param>
        /// <returns>The loader.</returns>
        private ModLoader Open(params string[] _Off) => new ModLoader(Directory.GetDirectories(Path.Combine(root, "mods")).OrderBy(_d => _d, StringComparer.Ordinal), 3, 2, _Off, Marker);

        /// <summary>
        /// The order as one text.
        /// </summary>
        /// <param name="_Mods">The loader.</param>
        /// <returns>The ids.</returns>
        private static string Order(ModLoader _Mods) => string.Join(" ", _Mods.InOrder.Select(_m => _m.Id));

        /// <summary>
        /// The problem of a mod.
        /// </summary>
        /// <param name="_Mods">The loader.</param>
        /// <param name="_Folder">The name of its folder.</param>
        /// <returns>The text, or <c>"none"</c>.</returns>
        private static string Problem(ModLoader _Mods, string _Folder) => _Mods.All.First(_m => Path.GetFileName(_m.Folder) == _Folder).Problem ?? "none";

        /// <summary>
        /// A complete mod, with a byte order mark and capital letters in file names.
        /// </summary>
        [Test]
        public void GoodMod()
        {
            Write("Any Folder", Mod.MANIFEST_NAME, "\uFEFF{\"id\":\"ann.castles\",\"name\":\"Castles\\n\",\"version\":\"1.2.3\",\"api\":2,\"unknown\":[1]}");
            Write("Any Folder", "Levels/First.JSON", "text");
            Write("Any Folder", ".git/config", "not a file of the mod");
            Write("Any Folder", "levels/Thumbs.db", "not a file of the mod");
            ModLoader _mods = Open();
            Mod _mod = _mods.InOrder[0];
            Assert.AreEqual("ann.castles Castles 1.2.3", $"{_mod.Id} {_mod.Name} {_mod.Version}");
            Assert.AreEqual("levels/first.json mod.json", string.Join(" ", _mod.Files));
            string _seen = null;
            Assert.IsTrue(_mods.TryLoad(_mod, _m => _seen = _m.ReadText("levels\\FIRST.json", 4)));
            Assert.AreEqual("text", _seen);
            Assert.IsNull(_mod.Problem);
        }

        /// <summary>
        /// Descriptions that must be refused with a reason, without an exception.
        /// </summary>
        [TestCase("", "id needs")]
        [TestCase("no json", "")]
        [TestCase("[]", "")]
        [TestCase("{\"id\":\"ok.id\",\"version\":\"1.0\",\"api\":3", "")]
        [TestCase("{\"id\":\"../up\",\"version\":\"1.0\",\"api\":3}", "id needs")]
        [TestCase("{\"id\":\"Upper\",\"version\":\"1.0\",\"api\":3}", "id needs")]
        [TestCase("{\"id\":\"ab\",\"version\":\"1.0\",\"api\":3}", "id needs")]
        [TestCase("{\"id\":\"ok.id\",\"api\":3}", "version needs")]
        [TestCase("{\"id\":\"ok.id\",\"version\":\"1\",\"api\":3}", "version needs")]
        [TestCase("{\"id\":\"ok.id\",\"version\":\"1.0.0.0\",\"api\":3}", "version needs")]
        [TestCase("{\"id\":\"ok.id\",\"version\":\"99999999999.0\",\"api\":3}", "version needs")]
        [TestCase("{\"id\":\"ok.id\",\"version\":\"1.0\"}", "older version of the game")]
        [TestCase("{\"id\":\"ok.id\",\"version\":\"1.0\",\"api\":4}", "newer version of the game")]
        [TestCase("{\"id\":\"ok.id\",\"version\":\"1.0\",\"api\":3,\"requires\":[{}]}", "valid id")]
        [TestCase("{\"id\":\"ok.id\",\"version\":\"1.0\",\"api\":3,\"requires\":[{\"id\":\"two\",\"version\":\"1.0\"},{\"id\":\"two\",\"version\":\"1.0\"}]}", "valid id")]
        public void BadDescription(string _Json, string _Reason)
        {
            Write("bad", Mod.MANIFEST_NAME, _Json);
            Add("good");
            ModLoader _mods = Open();
            Assert.AreEqual("good", Order(_mods));
            string _problem = Problem(_mods, "bad");
            Assert.IsTrue(_problem != "none" && _problem.Contains(_Reason), _problem);
        }

        /// <summary>
        /// A missing and a huge description, and one nested so deeply that a careless reader would end the game.
        /// </summary>
        [Test]
        public void HostileDescription()
        {
            Directory.CreateDirectory(Path.Combine(root, "mods", "empty"));
            Write("huge", Mod.MANIFEST_NAME, new string(' ', 70_000));
            Write("nested", Mod.MANIFEST_NAME, "{\"requires\":" + new string('[', 60_000));
            Write("nested2", Mod.MANIFEST_NAME, "{\"x\":" + string.Concat(Enumerable.Repeat("{\"x\":", 10_000)) + "1" + new string('}', 10_001));
            Add("good");
            ModLoader _mods = Open();
            Assert.AreEqual("good", Order(_mods));
            Assert.IsTrue(Problem(_mods, "empty").Contains("missing"));
            Assert.IsTrue(Problem(_mods, "huge").Contains("larger"));
            Assert.IsTrue(Problem(_mods, "nested").Contains("nested"));
            Assert.IsTrue(Problem(_mods, "nested2").Contains("nested"));
        }

        /// <summary>
        /// What <see cref="JsonNesting"/> reads.
        /// </summary>
        [Serializable]
        private sealed class Sign
        {
            /// <summary>
            /// A text.
            /// </summary>
            public string text;
        }

        /// <summary>
        /// Brackets in texts do not count, and no text can hide brackets from the check.
        /// </summary>
        [Test]
        public void JsonNesting()
        {
            Add("good");
            string _many = new string('[', 100), _deep = "\"x\":" + _many + new string(']', 100);
            Write("good", "text.json", "{\"text\":\"" + _many + "\\\" " + _many + "\"}");
            Write("good", "wide.json", "{\"x\":[" + string.Concat(Enumerable.Repeat("[],{},", 1000)) + "[]],\"text\":\"end\"}");
            string[] _bad = { "{" + _deep + "}", "{\"a\":\"\\\"\"," + _deep + "}", "{\"a\":\"]]]]\\\\\"," + _deep + "}", "{\"]\":\"}\"," + _deep + "}" };
            for (int _i = 0; _i < _bad.Length; _i++) Write("good", $"bad{_i}.json", _bad[_i]);
            // JsonUtility must refuse what the check does not know, or quotation marks in there could hide brackets.
            string[] _noJson = { "{/*\"*/\"text\":\"a\"}", "{//\"\n\"text\":\"a\"}", "{'text':'\"'}", "{\"text\":\"a\"}}" };
            for (int _i = 0; _i < _noJson.Length; _i++) Write("good", $"nojson{_i}.json", _noJson[_i]);
            Mod _mod = Open().InOrder[0];
            Assert.AreEqual(_many + "\" " + _many, _mod.ReadJson<Sign>("text.json", 1000).text);
            Assert.AreEqual("end", _mod.ReadJson<Sign>("wide.json", 10_000).text);
            for (int _i = 0; _i < _bad.Length; _i++) Assert.Throws<InvalidDataException>(() => _mod.ReadJson<Sign>($"bad{_i}.json", 1000));
            for (int _i = 0; _i < _noJson.Length; _i++) Assert.Throws<ArgumentException>(() => _mod.ReadJson<Sign>($"nojson{_i}.json", 1000));
        }

        /// <summary>
        /// Names that lead out of the folder are never found, however they are written.
        /// </summary>
        [Test]
        public void PathsStayInside()
        {
            Add("good");
            Write("good", "a.txt", "inside");
            Write("other", "secret.txt", "outside");
            Mod _mod = Open().InOrder[0];
            string _outside = Path.Combine(root, "mods", "other", "secret.txt");
            foreach (string _name in new[] { "../other/secret.txt", "..\\other\\secret.txt", "a/../../other/secret.txt", _outside, "//" + _outside, "./a.txt", "a.txt/", "a.txt.", "a.txt ", "a.txt::$DATA", "con", "nul", "", null })
                Assert.IsNull(_mod.PathOf(_name), _name);
            Assert.IsNotNull(_mod.PathOf("A.TXT"));
            Assert.Throws<InvalidDataException>(() => _mod.ReadBytes("../other/secret.txt", 100));
            Assert.Throws<InvalidDataException>(() => _mod.ReadBytes("a.txt", 5));
            Assert.AreEqual(6, _mod.ReadBytes("a.txt", 6).Length);
        }

        /// <summary>
        /// Requirements first, otherwise by id, independent of the order of the folders.
        /// </summary>
        [Test]
        public void OrderByRequirements()
        {
            Add("aaa", "zzz 1.2.0", "mmm 1.0");
            Add("bbb");
            Add("mmm", "zzz 1.1");
            Add("zzz");
            Assert.AreEqual("bbb zzz mmm aaa", Order(Open()));
            Assert.AreEqual("bbb zzz mmm aaa", Order(new ModLoader(Directory.GetDirectories(Path.Combine(root, "mods")).OrderByDescending(_d => _d), 3, 2, Array.Empty<string>(), Marker)));
        }

        /// <summary>
        /// Missing, too old, switched off, in a circle: the rest still loads.
        /// </summary>
        [Test]
        public void UnmetRequirements()
        {
            Add("good");
            Add("missing", "nowhere 1.0");
            Add("after-missing", "missing 1.0");
            Add("tooold", "good 1.3");
            Add("isoff");
            Add("needs-off", "isoff 1.0");
            Add("circle1", "circle2 1.0");
            Add("circle2", "circle1 1.0");
            Add("self", "self 1.0");
            ModLoader _mods = Open("isoff");
            Assert.AreEqual("good", Order(_mods));
            Assert.IsTrue(Problem(_mods, "missing").Contains("not installed"));
            Assert.IsTrue(Problem(_mods, "after-missing").Contains("missing, which is off"));
            Assert.IsTrue(Problem(_mods, "tooold").Contains("installed is 1.2.0"));
            Assert.IsTrue(Problem(_mods, "needs-off").Contains("isoff, which is off"));
            Assert.AreEqual("switched off", Problem(_mods, "isoff"));
            foreach (string _id in new[] { "circle1", "circle2", "self" }) Assert.IsTrue(Problem(_mods, _id).Contains("itself"), _id);
        }

        /// <summary>
        /// Two folders with one id: the first counts.
        /// </summary>
        [Test]
        public void SameIdTwice()
        {
            Add("good");
            Write("second", Mod.MANIFEST_NAME, "{\"id\":\"good\",\"version\":\"9.0\",\"api\":3}");
            ModLoader _mods = Open();
            Assert.AreEqual("1.2.0", _mods.InOrder.Single().Version.ToString());
            Assert.IsTrue(Problem(_mods, "second").Contains("same id"));
        }

        /// <summary>
        /// A mod that fails while it is loaded takes only those with it that require it.
        /// </summary>
        [Test]
        public void FaultStaysWithTheMod()
        {
            Add("aaa");
            Add("bad");
            Add("ccc", "bad 1.0");
            Add("ddd", "ccc 1.0");
            Add("eee");
            ModLoader _mods = Open();
            string _loaded = "";
            foreach (Mod _mod in _mods.InOrder) _mods.TryLoad(_mod, _m => _loaded += _m.Id == "bad" ? throw new FormatException("line 7") : _m.Id + " ");
            Assert.AreEqual("aaa eee ", _loaded);
            Assert.AreEqual("line 7", Problem(_mods, "bad"));
            Assert.IsTrue(Problem(_mods, "ddd").Contains("ccc, which is off"));
        }

        /// <summary>
        /// After a crash no mod is loaded, until the game has started once.
        /// </summary>
        [Test]
        public void SafeStartAfterCrash()
        {
            Add("aaa");
            Add("bbb");
            ModLoader _mods = Open();
            Assert.IsFalse(_mods.IsSafeStart);
            foreach (Mod _mod in _mods.InOrder) _mods.TryLoad(_mod, _ => { }); // and here the game ends
            for (int _i = 0; _i < 2; _i++) // also when the safe start does not get through
            {
                _mods = Open();
                Assert.IsTrue(_mods.IsSafeStart);
                Assert.AreEqual("bbb", _mods.Suspect);
                Assert.AreEqual(0, _mods.InOrder.Count);
            }
            _mods.StartedWell();
            _mods = Open("bbb");
            Assert.IsFalse(_mods.IsSafeStart);
            Assert.AreEqual("aaa", Order(_mods));
            _mods.StartedWell(); // without a marker it does nothing
            File.WriteAllText(Marker, "<b>\n");
            Assert.IsNull(Open().Suspect);
        }

        /// <summary>
        /// The hash depends on names and bytes, not on the folder or on capital letters.
        /// </summary>
        [Test]
        public void HashOfContent()
        {
            string Hash(string _Folder, params string[] _Files)
            {
                Write(_Folder, Mod.MANIFEST_NAME, "{\"id\":\"good\",\"version\":\"1.0\",\"api\":3}");
                for (int _i = 0; _i < _Files.Length; _i += 2) Write(_Folder, _Files[_i], _Files[_i + 1]);
                string _hash = Open().All.First(_m => Path.GetFileName(_m.Folder) == _Folder).ComputeHash();
                return _hash;
            }

            string _first = Hash("one", "a.txt", "12", "b.txt", "3");
            Assert.AreEqual("94980d9e", _first.Substring(0, 8), "the same on every backend and system");
            Assert.AreEqual(_first, Hash("two", "B.txt", "3", "A.txt", "12"));
            Assert.IsTrue(_first != Hash("three", "a.txt", "1", "b.txt", "23"), "a byte moved to the next file");
            Assert.IsTrue(_first != Hash("four", "a.txt", "12", "c.txt", "3"), "another name");
        }
    }
}
