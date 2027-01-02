using System;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;

/// <summary>Edit Mode tests of <see cref="ModLoader"/> with good, broken and hostile mods.</summary>
public sealed class ModLoaderTests
{
    /// <summary>A new folder per test.</summary>
    private string _root;

    /// <summary>The marker of the loader.</summary>
    private string Marker => Path.Combine(_root, "loading.txt");

    /// <summary>Creates the folder.</summary>
    [SetUp]
    public void Create() => Directory.CreateDirectory(Path.Combine(_root = Path.Combine(Path.GetTempPath(), "ModLoaderTests" + Guid.NewGuid().ToString("N")), "mods"));

    /// <summary>Removes the folder.</summary>
    [TearDown]
    public void Remove() => Directory.Delete(_root, true);

    /// <summary>Writes a file of a mod.</summary>
    /// <param name="mod">The folder of the mod.</param>
    /// <param name="name">The file.</param>
    /// <param name="text">Its content.</param>
    private void Write(string mod, string name, string text)
    {
        string path = Path.Combine(_root, "mods", mod, name);
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllText(path, text, new UTF8Encoding(false));
    }

    /// <summary>Writes a mod whose folder has the name of its id.</summary>
    /// <param name="id">The id.</param>
    /// <param name="requires">Ids with lowest versions, such as <c>"stones 1.0"</c>.</param>
    private void Add(string id, params string[] requires) =>
        Write(id, Mod.ManifestName, $"{{\"id\":\"{id}\",\"version\":\"1.2\",\"api\":3,\"requires\":[{string.Join(",", requires.Select(r => $"{{\"id\":\"{r.Split(' ')[0]}\",\"version\":\"{r.Split(' ')[1]}\"}}"))}]}}");

    /// <summary>Opens all mods, as a game with mod API 3 that still takes 2.</summary>
    /// <param name="off">Ids that are switched off.</param>
    /// <returns>The loader.</returns>
    private ModLoader Open(params string[] off) => new ModLoader(Directory.GetDirectories(Path.Combine(_root, "mods")).OrderBy(d => d, StringComparer.Ordinal), 3, 2, off, Marker);

    /// <summary>The order as one text.</summary>
    /// <param name="mods">The loader.</param>
    /// <returns>The ids.</returns>
    private static string Order(ModLoader mods) => string.Join(" ", mods.InOrder.Select(m => m.Id));

    /// <summary>The problem of a mod.</summary>
    /// <param name="mods">The loader.</param>
    /// <param name="folder">The name of its folder.</param>
    /// <returns>The text, or <c>"none"</c>.</returns>
    private static string Problem(ModLoader mods, string folder) => mods.All.First(m => Path.GetFileName(m.Folder) == folder).Problem ?? "none";

    /// <summary>A complete mod, with a byte order mark and capital letters in file names.</summary>
    [Test]
    public void GoodMod()
    {
        Write("Any Folder", Mod.ManifestName, "\uFEFF{\"id\":\"ann.castles\",\"name\":\"Castles\\n\",\"version\":\"1.2.3\",\"api\":2,\"unknown\":[1]}");
        Write("Any Folder", "Levels/First.JSON", "text");
        Write("Any Folder", ".git/config", "not a file of the mod");
        Write("Any Folder", "levels/Thumbs.db", "not a file of the mod");
        ModLoader mods = Open();
        Mod mod = mods.InOrder[0];
        Assert.AreEqual("ann.castles Castles 1.2.3", $"{mod.Id} {mod.Name} {mod.Version}");
        Assert.AreEqual("levels/first.json mod.json", string.Join(" ", mod.Files));
        string seen = null;
        Assert.IsTrue(mods.TryLoad(mod, m => seen = m.ReadText("levels\\FIRST.json", 4)));
        Assert.AreEqual("text", seen);
        Assert.IsNull(mod.Problem);
    }

    /// <summary>Descriptions that must be refused with a reason, without an exception.</summary>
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
    public void BadDescription(string json, string reason)
    {
        Write("bad", Mod.ManifestName, json);
        Add("good");
        ModLoader mods = Open();
        Assert.AreEqual("good", Order(mods));
        string problem = Problem(mods, "bad");
        Assert.IsTrue(problem != "none" && problem.Contains(reason), problem);
    }

    /// <summary>A missing and a huge description, and one nested so deeply that a careless reader would end the game.</summary>
    [Test]
    public void HostileDescription()
    {
        Directory.CreateDirectory(Path.Combine(_root, "mods", "empty"));
        Write("huge", Mod.ManifestName, new string(' ', 70_000));
        Write("nested", Mod.ManifestName, "{\"requires\":" + new string('[', 60_000));
        Write("nested2", Mod.ManifestName, "{\"x\":" + string.Concat(Enumerable.Repeat("{\"x\":", 10_000)) + "1" + new string('}', 10_001));
        Add("good");
        ModLoader mods = Open();
        Assert.AreEqual("good", Order(mods));
        Assert.IsTrue(Problem(mods, "empty").Contains("missing"));
        Assert.IsTrue(Problem(mods, "huge").Contains("larger"));
        Assert.IsTrue(Problem(mods, "nested").Contains("nested"));
        Assert.IsTrue(Problem(mods, "nested2").Contains("nested"));
    }

    /// <summary>What <see cref="JsonNesting"/> reads.</summary>
    [Serializable]
    private sealed class Sign
    {
        /// <summary>A text.</summary>
        public string text;
    }

    /// <summary>Brackets in texts do not count, and no text can hide brackets from the check.</summary>
    [Test]
    public void JsonNesting()
    {
        Add("good");
        string many = new string('[', 100), deep = "\"x\":" + many + new string(']', 100);
        Write("good", "text.json", "{\"text\":\"" + many + "\\\" " + many + "\"}");
        Write("good", "wide.json", "{\"x\":[" + string.Concat(Enumerable.Repeat("[],{},", 1000)) + "[]],\"text\":\"end\"}");
        string[] bad = { "{" + deep + "}", "{\"a\":\"\\\"\"," + deep + "}", "{\"a\":\"]]]]\\\\\"," + deep + "}", "{\"]\":\"}\"," + deep + "}" };
        for (int i = 0; i < bad.Length; i++) Write("good", $"bad{i}.json", bad[i]);
        // JsonUtility must refuse what the check does not know, or quotation marks in there could hide brackets.
        string[] noJson = { "{/*\"*/\"text\":\"a\"}", "{//\"\n\"text\":\"a\"}", "{'text':'\"'}", "{\"text\":\"a\"}}" };
        for (int i = 0; i < noJson.Length; i++) Write("good", $"nojson{i}.json", noJson[i]);
        Mod mod = Open().InOrder[0];
        Assert.AreEqual(many + "\" " + many, mod.ReadJson<Sign>("text.json", 1000).text);
        Assert.AreEqual("end", mod.ReadJson<Sign>("wide.json", 10_000).text);
        for (int i = 0; i < bad.Length; i++) Assert.Throws<InvalidDataException>(() => mod.ReadJson<Sign>($"bad{i}.json", 1000));
        for (int i = 0; i < noJson.Length; i++) Assert.Throws<ArgumentException>(() => mod.ReadJson<Sign>($"nojson{i}.json", 1000));
    }

    /// <summary>Names that lead out of the folder are never found, however they are written.</summary>
    [Test]
    public void PathsStayInside()
    {
        Add("good");
        Write("good", "a.txt", "inside");
        Write("other", "secret.txt", "outside");
        Mod mod = Open().InOrder[0];
        string outside = Path.Combine(_root, "mods", "other", "secret.txt");
        foreach (string name in new[] { "../other/secret.txt", "..\\other\\secret.txt", "a/../../other/secret.txt", outside, "//" + outside, "./a.txt", "a.txt/", "a.txt.", "a.txt ", "a.txt::$DATA", "con", "nul", "", null })
            Assert.IsNull(mod.PathOf(name), name);
        Assert.IsNotNull(mod.PathOf("A.TXT"));
        Assert.Throws<InvalidDataException>(() => mod.ReadBytes("../other/secret.txt", 100));
        Assert.Throws<InvalidDataException>(() => mod.ReadBytes("a.txt", 5));
        Assert.AreEqual(6, mod.ReadBytes("a.txt", 6).Length);
    }

    /// <summary>Requirements first, otherwise by id, independent of the order of the folders.</summary>
    [Test]
    public void OrderByRequirements()
    {
        Add("aaa", "zzz 1.2.0", "mmm 1.0");
        Add("bbb");
        Add("mmm", "zzz 1.1");
        Add("zzz");
        Assert.AreEqual("bbb zzz mmm aaa", Order(Open()));
        Assert.AreEqual("bbb zzz mmm aaa", Order(new ModLoader(Directory.GetDirectories(Path.Combine(_root, "mods")).OrderByDescending(d => d), 3, 2, Array.Empty<string>(), Marker)));
    }

    /// <summary>Missing, too old, switched off, in a circle: the rest still loads.</summary>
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
        ModLoader mods = Open("isoff");
        Assert.AreEqual("good", Order(mods));
        Assert.IsTrue(Problem(mods, "missing").Contains("not installed"));
        Assert.IsTrue(Problem(mods, "after-missing").Contains("missing, which is off"));
        Assert.IsTrue(Problem(mods, "tooold").Contains("installed is 1.2.0"));
        Assert.IsTrue(Problem(mods, "needs-off").Contains("isoff, which is off"));
        Assert.AreEqual("switched off", Problem(mods, "isoff"));
        foreach (string id in new[] { "circle1", "circle2", "self" }) Assert.IsTrue(Problem(mods, id).Contains("itself"), id);
    }

    /// <summary>Two folders with one id: the first counts.</summary>
    [Test]
    public void SameIdTwice()
    {
        Add("good");
        Write("second", Mod.ManifestName, "{\"id\":\"good\",\"version\":\"9.0\",\"api\":3}");
        ModLoader mods = Open();
        Assert.AreEqual("1.2.0", mods.InOrder.Single().Version.ToString());
        Assert.IsTrue(Problem(mods, "second").Contains("same id"));
    }

    /// <summary>A mod that fails while it is loaded takes only those with it that require it.</summary>
    [Test]
    public void FaultStaysWithTheMod()
    {
        Add("aaa");
        Add("bad");
        Add("ccc", "bad 1.0");
        Add("ddd", "ccc 1.0");
        Add("eee");
        ModLoader mods = Open();
        string loaded = "";
        foreach (Mod mod in mods.InOrder) mods.TryLoad(mod, m => loaded += m.Id == "bad" ? throw new FormatException("line 7") : m.Id + " ");
        Assert.AreEqual("aaa eee ", loaded);
        Assert.AreEqual("line 7", Problem(mods, "bad"));
        Assert.IsTrue(Problem(mods, "ddd").Contains("ccc, which is off"));
    }

    /// <summary>After a crash no mod is loaded, until the game has started once.</summary>
    [Test]
    public void SafeStartAfterCrash()
    {
        Add("aaa");
        Add("bbb");
        ModLoader mods = Open();
        Assert.IsFalse(mods.IsSafeStart);
        foreach (Mod mod in mods.InOrder) mods.TryLoad(mod, _ => { }); // and here the game ends
        for (int i = 0; i < 2; i++) // also when the safe start does not get through
        {
            mods = Open();
            Assert.IsTrue(mods.IsSafeStart);
            Assert.AreEqual("bbb", mods.Suspect);
            Assert.AreEqual(0, mods.InOrder.Count);
        }
        mods.StartedWell();
        mods = Open("bbb");
        Assert.IsFalse(mods.IsSafeStart);
        Assert.AreEqual("aaa", Order(mods));
        mods.StartedWell(); // without a marker it does nothing
        File.WriteAllText(Marker, "<b>\n");
        Assert.IsNull(Open().Suspect);
    }

    /// <summary>The hash depends on names and bytes, not on the folder or on capital letters.</summary>
    [Test]
    public void HashOfContent()
    {
        string Hash(string folder, params string[] files)
        {
            Write(folder, Mod.ManifestName, "{\"id\":\"good\",\"version\":\"1.0\",\"api\":3}");
            for (int i = 0; i < files.Length; i += 2) Write(folder, files[i], files[i + 1]);
            string hash = Open().All.First(m => Path.GetFileName(m.Folder) == folder).ComputeHash();
            return hash;
        }

        string first = Hash("one", "a.txt", "12", "b.txt", "3");
        Assert.AreEqual("94980d9e", first.Substring(0, 8), "the same on every backend and system");
        Assert.AreEqual(first, Hash("two", "B.txt", "3", "A.txt", "12"));
        Assert.IsTrue(first != Hash("three", "a.txt", "1", "b.txt", "23"), "a byte moved to the next file");
        Assert.IsTrue(first != Hash("four", "a.txt", "12", "c.txt", "3"), "another name");
    }
}
