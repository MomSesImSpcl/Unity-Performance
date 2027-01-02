using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>Play Mode tests of SaveFile, AutoSave, SaveParts, SavedWorld, SlotInfo and SlotPicture: crashes, damaged files, loads into a running scene.</summary>
public sealed class SaveTests
{
    /// <summary>A system with one number.</summary>
    private sealed class Counter : ISavePart
    {
        /// <summary>The state.</summary>
        public int Value;

        /// <summary>The version that the last read saw.</summary>
        public int ReadVersion;

        /// <inheritdoc/>
        public int Number { get; }

        /// <inheritdoc/>
        public int Version { get; }

        /// <summary>Creates a system.</summary>
        /// <param name="number">Its number.</param>
        /// <param name="value">Its state.</param>
        /// <param name="version">Its version.</param>
        public Counter(int number, int value = 0, int version = 1)
        {
            Number = number;
            Value = value;
            Version = version;
        }

        /// <inheritdoc/>
        public void Write(SaveWriter writer) => writer.Int(Value);

        /// <inheritdoc/>
        public void Read(ref SaveReader reader)
        {
            ReadVersion = reader.Version;
            Value = reader.Int();
        }
    }

    /// <summary>A component with a number, a list and a reference.</summary>
    private sealed class Chest : MonoBehaviour, ISavePart
    {
        /// <summary>A number.</summary>
        public int Gold;

        /// <summary>A list whose length changes.</summary>
        public readonly List<int> Items = new List<int>();

        /// <summary>Another object.</summary>
        public SavedObject Key;

        /// <inheritdoc/>
        public int Number => 10;

        /// <inheritdoc/>
        public int Version => 1;

        /// <inheritdoc/>
        public void Write(SaveWriter writer)
        {
            writer.Int(Gold);
            writer.Reference(Key);
            writer.Int(Items.Count);
            foreach (int item in Items) writer.Int(item);
        }

        /// <inheritdoc/>
        public void Read(ref SaveReader reader)
        {
            Gold = reader.Int();
            Key = reader.Reference();
            Items.Clear();
            for (int left = reader.Int(0, 1000); left > 0 && !reader.Failed; left--) Items.Add(reader.Int());
        }
    }

    /// <summary>An autosave of one number.</summary>
    private sealed class NumberSave : AutoSave
    {
        /// <summary>The state.</summary>
        public int Value;

        /// <summary>How often the state was taken.</summary>
        public int Captures;

        /// <inheritdoc/>
        protected override int Version => 7;

        /// <inheritdoc/>
        protected override int Capture(ref byte[] buffer)
        {
            Captures++;
            var writer = new SaveWriter(buffer, SaveFile.HeaderSize);
            writer.Int(Value);
            writer.Bytes(new byte[200_000]); // longer than the first buffer
            buffer = writer.Buffer;
            return writer.Position - SaveFile.HeaderSize;
        }
    }

    /// <summary>A new folder per test.</summary>
    private string _folder;

    /// <summary>The save.</summary>
    private string _path;

    /// <summary>Everything that a test creates.</summary>
    private readonly List<UnityEngine.Object> _created = new List<UnityEngine.Object>();

    /// <summary>Creates the folder.</summary>
    [SetUp]
    public void Create()
    {
        _folder = Path.Combine(Path.GetTempPath(), "SaveTests" + Guid.NewGuid().ToString("N"));
        _path = Path.Combine(_folder, "1.sav");
        Directory.CreateDirectory(_folder);
    }

    /// <summary>Removes the folder and all objects.</summary>
    [TearDown]
    public void Remove()
    {
        foreach (UnityEngine.Object o in _created)
        {
            if (o) UnityEngine.Object.DestroyImmediate(o);
        }
        _created.Clear();
        foreach (SavedObject o in UnityEngine.Object.FindObjectsByType<SavedObject>(FindObjectsInactive.Include)) UnityEngine.Object.DestroyImmediate(o.gameObject);
        Directory.Delete(_folder, true);
    }

    // ---- SaveFile ----

    /// <summary>Writes a save whose payload is one number.</summary>
    /// <param name="value">The number.</param>
    /// <param name="counter">Number of the save.</param>
    /// <param name="path">The file, <see cref="_path"/> if left out.</param>
    private void WriteNumber(int value, uint counter, string path = null)
    {
        var buffer = new byte[SaveFile.HeaderSize + 4];
        BitConverter.GetBytes(value).CopyTo(buffer, SaveFile.HeaderSize);
        SaveFile.Write(path ?? _path, buffer, 4, 3, counter);
    }

    /// <summary>The number in a file.</summary>
    /// <param name="file">The file.</param>
    /// <returns>The number, or <see langword="null"/> without a file.</returns>
    private static int? Number(byte[] file) => file == null ? (int?)null : BitConverter.ToInt32(file, SaveFile.HeaderSize);

    /// <summary>A save comes back with version and counter, and the one before is the backup.</summary>
    [Test]
    public void File_RoundTrip()
    {
        Assert.IsNull(SaveFile.Read(_path));
        WriteNumber(11, 1);
        WriteNumber(22, 2);
        byte[] file = SaveFile.Read(_path);
        Assert.AreEqual(22, Number(file));
        Assert.AreEqual(3, SaveFile.Version(file));
        Assert.AreEqual(2u, SaveFile.Counter(file));
        Assert.AreEqual(11, Number(SaveFile.Load(_path + ".bak")));
        Assert.IsFalse(File.Exists(_path + ".tmp"));
    }

    /// <summary>Any changed byte and any missing end is noticed, and the backup is used. The damaged file is kept aside.</summary>
    [Test]
    public void File_EveryDamageIsFound()
    {
        WriteNumber(11, 1);
        WriteNumber(22, 2);
        byte[] good = File.ReadAllBytes(_path);
        for (int i = 0; i < good.Length; i++)
        {
            var bad = (byte[])good.Clone();
            bad[i] ^= 1;
            File.WriteAllBytes(_path, bad);
            Assert.IsNull(SaveFile.Load(_path), $"byte {i}");
            File.WriteAllBytes(_path, good.AsSpan(0, i).ToArray());
            Assert.IsNull(SaveFile.Load(_path), $"cut at {i}");
        }
        Assert.AreEqual(11, Number(SaveFile.Read(_path)));
        Assert.IsTrue(File.Exists(_path + ".broken"));
        Assert.IsFalse(File.Exists(_path));
        WriteNumber(33, 3);
        Assert.AreEqual(11, Number(SaveFile.Load(_path + ".bak")), "the good backup stays");
        Assert.AreEqual(33, Number(SaveFile.Read(_path)));
    }

    /// <summary>A crash at each step of a save leaves the old or the new state.</summary>
    [Test]
    public void File_CrashAtEachStep()
    {
        WriteNumber(11, 1);
        WriteNumber(22, 2);
        WriteNumber(33, 3, _path + ".new");
        byte[] next = File.ReadAllBytes(_path + ".new");

        File.WriteAllBytes(_path + ".tmp", next.AsSpan(0, 10).ToArray()); // while the temp file is written
        Assert.AreEqual(22, Number(SaveFile.Read(_path)));

        File.WriteAllBytes(_path + ".tmp", next); // before the swap
        Assert.AreEqual(33, Number(SaveFile.Read(_path)));
        Assert.IsFalse(File.Exists(_path + ".tmp"), "the swap is finished");
        Assert.AreEqual(33, Number(SaveFile.Load(_path)));
        Assert.AreEqual(22, Number(SaveFile.Load(_path + ".bak")));

        File.Delete(_path); // in the middle of a swap
        WriteNumber(44, 4, _path + ".new");
        File.Copy(_path + ".new", _path + ".tmp");
        Assert.AreEqual(44, Number(SaveFile.Read(_path)));

        File.Copy(_path + ".bak", _path + ".tmp"); // an old temp file never wins
        Assert.AreEqual(44, Number(SaveFile.Read(_path)));
    }

    /// <summary>A program that has the file open for a moment does not cost the save, one that keeps it open does not cost the old one.</summary>
    [Test]
    [Platform("Win")]
    public void File_Locked()
    {
        WriteNumber(11, 1);
        var open = new FileStream(_path, FileMode.Open, FileAccess.Read, FileShare.None);
        Assert.Throws<IOException>(() => SaveFile.Read(_path), "not the same as no save");
        Task release = Task.Run(() =>
        {
            Thread.Sleep(30);
            open.Dispose();
        });
        WriteNumber(22, 2);
        release.Wait();
        Assert.AreEqual(22, Number(SaveFile.Read(_path)));

        using (new FileStream(_path, FileMode.Open, FileAccess.Read, FileShare.None)) Assert.Catch<Exception>(() => WriteNumber(33, 3));
        Assert.AreEqual(22, Number(SaveFile.Load(_path)));
    }

    // ---- AutoSave ----

    /// <summary>Creates the autosave.</summary>
    /// <param name="value">Its state.</param>
    /// <returns>The component, on hold.</returns>
    private NumberSave NewSave(int value)
    {
        var save = new GameObject("save").AddComponent<NumberSave>();
        _created.Add(save.gameObject);
        save.Value = value;
        return save;
    }

    /// <summary>Waits until nothing is left to save.</summary>
    /// <param name="save">The autosave.</param>
    /// <returns>For the test.</returns>
    private static IEnumerator Settle(AutoSave save)
    {
        for (float end = Time.realtimeSinceStartup + 10f; save.Saving && Time.realtimeSinceStartup < end;) yield return null;
        Assert.IsFalse(save.Saving, "still saving after 10 s");
    }

    /// <summary>Nothing is written before Init, requests wait, and many requests become one or two saves.</summary>
    /// <returns>For the test.</returns>
    [UnityTest]
    public IEnumerator Auto_HoldAndRequests()
    {
        NumberSave save = NewSave(5);
        save.Request();
        yield return null;
        yield return null;
        save.SendMessage("OnApplicationQuit");
        Assert.AreEqual(0, save.Captures, "saved before the load");
        Assert.IsFalse(File.Exists(_path));

        save.Init(_path, 41);
        yield return Settle(save);
        Assert.AreEqual(1, save.Captures);
        Assert.IsNull(save.Error);
        byte[] file = SaveFile.Read(_path);
        Assert.AreEqual(5, Number(file));
        Assert.AreEqual(7, SaveFile.Version(file));
        Assert.AreEqual(42u, SaveFile.Counter(file));

        save.Request();
        yield return null; // runs now
        save.Value = 6;
        for (int i = 0; i < 10; i++) save.Request();
        yield return Settle(save);
        Assert.LessOrEqual(save.Captures, 3);
        Assert.AreEqual(6, Number(SaveFile.Read(_path)), "the last state is on the disk");
    }

    /// <summary>Quitting saves at once, also right after a request.</summary>
    /// <returns>For the test.</returns>
    [UnityTest]
    public IEnumerator Auto_Quit()
    {
        NumberSave save = NewSave(1);
        save.Init(_path, 0);
        save.Request();
        yield return null;
        save.Value = 2;
        save.SendMessage("OnApplicationQuit");
        Assert.AreEqual(2, Number(SaveFile.Load(_path)));
        Assert.IsFalse(save.Saving);
    }

    /// <summary>A failed save is reported, and the next one can work.</summary>
    /// <returns>For the test.</returns>
    [UnityTest]
    public IEnumerator Auto_Error()
    {
        NumberSave save = NewSave(1);
        save.Init(Path.Combine(_folder, "missing", "1.sav"), 0);
        LogAssert.Expect(LogType.Exception, new Regex("DirectoryNotFoundException"));
        save.Request();
        yield return Settle(save);
        Assert.IsInstanceOf<DirectoryNotFoundException>(save.Error);
        Directory.CreateDirectory(Path.Combine(_folder, "missing"));
        save.Request();
        yield return Settle(save);
        Assert.IsNull(save.Error);
    }

    // ---- SaveParts ----

    /// <summary>The bytes of a save.</summary>
    /// <param name="parts">The systems.</param>
    /// <returns>The payload.</returns>
    private static byte[] Bytes(SaveParts parts)
    {
        var writer = new SaveWriter(new byte[1], 0);
        parts.Write(writer);
        return writer.Buffer.AsSpan(0, writer.Position).ToArray();
    }

    /// <summary>Creates a registry.</summary>
    /// <param name="prefabs">Its prefabs, numbered from 1.</param>
    /// <returns>The registry.</returns>
    private SaveRegistry Registry(params SavedObject[] prefabs)
    {
        var registry = ScriptableObject.CreateInstance<SaveRegistry>();
        _created.Add(registry);
        for (int i = 0; i < prefabs.Length; i++) prefabs[i].Prefab = i + 1;
        typeof(SaveRegistry).GetField("_prefabs", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(registry, new List<SavedObject>(prefabs));
        return registry;
    }

    /// <summary>Values come back, and wrong ones are refused instead of thrown.</summary>
    [Test]
    public void Parts_Values()
    {
        var writer = new SaveWriter(new byte[1], 0);
        writer.Int(-5);
        writer.Vector(new Vector3(1.5f, -2f, 1e30f));
        LogAssert.Expect(LogType.Error, new Regex("NaN"));
        writer.Float(float.NaN);
        writer.Int(9);
        writer.Int(BitConverter.SingleToInt32Bits(float.PositiveInfinity));
        var reader = new SaveReader(writer.Buffer.AsSpan(0, writer.Position));
        Assert.AreEqual(-5, reader.Int());
        Assert.AreEqual(new Vector3(1.5f, -2f, 1e30f), reader.Vector());
        Assert.AreEqual(0f, reader.Float());
        Assert.IsFalse(reader.Failed);
        Assert.AreEqual(1, reader.Int(1, 8));
        Assert.IsTrue(reader.Failed, "outside the limits");
        reader.Failed = false;
        Assert.AreEqual(0f, reader.Float());
        Assert.IsTrue(reader.Failed, "infinity");
        reader.Failed = false;
        Assert.AreEqual(0, reader.Int());
        Assert.IsTrue(reader.Failed, "past the end");
    }

    /// <summary>A system that is not there keeps its block, over more than one save, and gets it with its version when it comes.</summary>
    [Test]
    public void Parts_BlocksWait()
    {
        SaveRegistry registry = Registry();
        var full = new SaveParts(new SavedWorld(registry));
        full.Add(new Counter(20, 7));
        full.Add(new Counter(21, 8, version: 4));
        byte[] first = Bytes(full);

        var partly = new SaveParts(new SavedWorld(registry));
        var known = new Counter(20);
        partly.Add(known);
        Assert.IsTrue(partly.Read(first));
        Assert.AreEqual(7, known.Value);
        known.Value = 70;

        var later = new SaveParts(new SavedWorld(registry));
        Assert.IsTrue(later.Read(Bytes(partly)));
        var lateOne = new Counter(20);
        var lateTwo = new Counter(21, version: 5);
        Assert.IsTrue(later.Add(lateOne));
        Assert.IsTrue(later.Add(lateTwo));
        Assert.AreEqual(70, lateOne.Value);
        Assert.AreEqual(8, lateTwo.Value);
        Assert.AreEqual(4, lateTwo.ReadVersion);
        Assert.Throws<ArgumentException>(() => later.Add(new Counter(20)));

        lateOne.Value = 71; // its scene ends and comes back
        later.Remove(lateOne);
        later.Remove(lateOne);
        var back = new Counter(20);
        later.Add(back);
        Assert.AreEqual(71, back.Value);
        int size = Bytes(later).Length;
        Assert.AreEqual(first.Length, size, "a block is in the save twice");
    }

    // ---- SavedWorld ----

    /// <summary>Creates an object with a chest.</summary>
    /// <param name="name">Its name.</param>
    /// <param name="id">Its id, 0 for a prefab.</param>
    /// <returns>The object.</returns>
    private SavedObject NewObject(string name, int id)
    {
        var o = new GameObject(name).AddComponent<SavedObject>();
        o.gameObject.AddComponent<Chest>();
        o.Id = id;
        _created.Add(o.gameObject);
        return o;
    }

    /// <summary>The chest of an object.</summary>
    /// <param name="o">The object.</param>
    /// <returns>Its chest.</returns>
    private static Chest ChestOf(SavedObject o) => o.GetComponent<Chest>();

    /// <summary>A load into the running scene: state, references in both directions, removed and spawned objects.</summary>
    /// <returns>For the test.</returns>
    [UnityTest]
    public IEnumerator World_LoadIntoRunningScene()
    {
        SavedObject prefab = NewObject("prefab", 0);
        var world = new SavedWorld(Registry(prefab));
        var parts = new SaveParts(world);
        SavedObject one = NewObject("one", 1), two = NewObject("two", 2), three = NewObject("three", 3);
        three.gameObject.SetActive(false);
        foreach (SavedObject o in new[] { one, two, three }) world.AddPlaced(o);
        SavedObject spawned = world.Spawn(prefab, new Vector3(1f, 2f, 3f), Quaternion.Euler(0f, 90f, 0f));
        int id = spawned.Id;
        ChestOf(one).Key = spawned; // stands behind it in the file
        ChestOf(one).Items.AddRange(new[] { 4, 5, 6 });
        ChestOf(spawned).Key = one;
        ChestOf(spawned).Gold = 99;
        world.Remove(two);
        byte[] save = Bytes(parts);

        world.Remove(spawned);
        SavedObject newer = world.Spawn(prefab, Vector3.zero, Quaternion.identity);
        ChestOf(one).Items.Clear();
        ChestOf(one).Key = null;
        one.transform.position = Vector3.one * 50f;
        world.Remove(one);
        world.Remove(three);
        yield return null;

        Assert.IsTrue(parts.Read(save));
        yield return null;
        Assert.IsTrue(one.gameObject.activeSelf, "removed after the save");
        Assert.IsFalse(two.gameObject.activeSelf, "removed before the save");
        Assert.AreEqual(Vector3.zero, one.transform.position);
        CollectionAssert.AreEqual(new[] { 4, 5, 6 }, ChestOf(one).Items);
        SavedObject again = world.Find(id);
        Assert.IsTrue(again);
        Assert.AreSame(again, ChestOf(one).Key);
        Assert.AreSame(one, ChestOf(again).Key);
        Assert.AreEqual(99, ChestOf(again).Gold);
        Assert.AreEqual(new Vector3(1f, 2f, 3f), again.transform.position);
        Assert.Less(Quaternion.Angle(Quaternion.Euler(0f, 90f, 0f), again.transform.rotation), 0.01f);
        Assert.IsFalse(newer, "spawned after the save");
        Assert.AreEqual(save, Bytes(parts), "the same save again");
        Assert.AreEqual(id - 1, world.Spawn(prefab, Vector3.zero, Quaternion.identity).Id, "ids go on from the save");
    }

    /// <summary>An object whose prefab is missing goes through a load and a save without a change.</summary>
    [Test]
    public void World_UnknownPrefabIsKept()
    {
        SavedObject apple = NewObject("apple", 0), pear = NewObject("pear", 0);
        SaveRegistry both = Registry(apple, pear);
        var world = new SavedWorld(both);
        var parts = new SaveParts(world);
        int id = world.Spawn(pear, Vector3.up, Quaternion.identity).Id;
        ChestOf(world.Find(id)).Gold = 12;
        byte[] save = Bytes(parts);

        var without = new SaveParts(new SavedWorld(Registry(apple)));
        Assert.IsTrue(without.Read(save));
        var with = new SavedWorld(both);
        Assert.IsTrue(new SaveParts(with).Read(Bytes(without)));
        Assert.AreEqual(12, ChestOf(with.Find(id)).Gold);
    }

    /// <summary>The id of an object in the save belongs to another prefab in the running game.</summary>
    /// <returns>For the test.</returns>
    [UnityTest]
    public IEnumerator World_IdGivenOutAgain()
    {
        SavedObject apple = NewObject("apple", 0), pear = NewObject("pear", 0);
        SaveRegistry registry = Registry(apple, pear);
        var world = new SavedWorld(registry);
        int id = world.Spawn(pear, Vector3.up, Quaternion.identity).Id;
        byte[] save = Bytes(new SaveParts(world));

        var other = new SavedWorld(registry);
        SavedObject wrong = other.Spawn(apple, Vector3.zero, Quaternion.identity);
        Assert.AreEqual(id, wrong.Id);
        Assert.IsTrue(new SaveParts(other).Read(save));
        yield return null;
        Assert.IsFalse(wrong);
        Assert.AreEqual(2, other.Find(id).Prefab);
    }

    /// <summary>An object destroyed without Remove is reported and does not stop the save.</summary>
    [Test]
    public void World_DestroyedWithoutRemove()
    {
        SavedObject prefab = NewObject("prefab", 0);
        var world = new SavedWorld(Registry(prefab));
        SavedObject lost = world.Spawn(prefab, Vector3.zero, Quaternion.identity);
        int kept = world.Spawn(prefab, Vector3.zero, Quaternion.identity).Id;
        UnityEngine.Object.DestroyImmediate(lost.gameObject);
        LogAssert.Expect(LogType.Error, new Regex("without SavedWorld.Remove"));
        byte[] save = Bytes(new SaveParts(world));
        var other = new SavedWorld(Registry(prefab));
        Assert.IsTrue(new SaveParts(other).Read(save));
        Assert.IsTrue(other.Find(kept));
    }

    /// <summary>A prefab that was deleted since the last Fill leaves an empty entry, and the others still load.</summary>
    [Test]
    public void World_EmptyEntryInRegistry()
    {
        SavedObject apple = NewObject("apple", 0), pear = NewObject("pear", 0);
        SaveRegistry registry = Registry(apple, pear);
        UnityEngine.Object.DestroyImmediate(apple.gameObject);
        Assert.AreSame(pear, registry.Find(2));
        Assert.IsNull(registry.Find(1));
    }

    /// <summary>A cut payload is always refused, and random changes never throw. SaveFile's checksum normally stops both before.</summary>
    [Test]
    public void World_DamagedPayload()
    {
        SavedObject prefab = NewObject("prefab", 0);
        SaveRegistry registry = Registry(prefab);
        var world = new SavedWorld(registry);
        for (int i = 0; i < 3; i++) ChestOf(world.Spawn(prefab, Vector3.one * i, Quaternion.identity)).Items.Add(i);
        byte[] save = Bytes(new SaveParts(world));
        for (int length = 1; length < save.Length; length++) Assert.IsFalse(new SaveParts(new SavedWorld(registry)).Read(save.AsSpan(0, length)), $"cut at {length}");
        var random = new System.Random(1);
        for (int i = 0; i < 2000; i++)
        {
            var bad = (byte[])save.Clone();
            bad[random.Next(bad.Length)] = (byte)random.Next(256);
            Assert.DoesNotThrow(() => new SaveParts(new SavedWorld(registry)).Read(bad), $"change {i}");
        }
    }

    // ---- SlotInfo, SlotPicture ----

    /// <summary>Writes a slot.</summary>
    /// <param name="name">Its file.</param>
    /// <param name="info">What the menu shows.</param>
    /// <param name="damage">Changes the payload before the file is written, with a right checksum of the file.</param>
    private void WriteSlot(string name, SlotInfo info, Action<byte[]> damage = null)
    {
        var writer = new SaveWriter(new byte[64], SaveFile.HeaderSize);
        info.Write(writer);
        writer.Bytes(new byte[300_000]); // the world
        damage?.Invoke(writer.Buffer);
        SaveFile.Write(Path.Combine(_folder, name), writer.Buffer, writer.Position - SaveFile.HeaderSize, 1, 1);
    }

    /// <summary>The list is sorted, shows damaged slots and lone backups, and survives every wrong byte in a block.</summary>
    [Test]
    public void Slots_List()
    {
        var day = new DateTime(2030, 1, 1, 12, 0, 0, DateTimeKind.Utc);
        WriteSlot("old.sav", new SlotInfo { Title = "Ä 城", SavedAt = day, PlayTime = 61.5f, Picture = new byte[] { 1, 2, 3 } });
        WriteSlot("new.sav", new SlotInfo { Title = new string('x', 200_000), SavedAt = day.AddDays(1), Picture = new byte[100_000] });
        WriteSlot("bad.sav", new SlotInfo { Title = "bad" }, bytes => bytes[SaveFile.HeaderSize + 12] ^= 1);
        WriteSlot("lost.sav", new SlotInfo { Title = "lost", SavedAt = day.AddDays(-1) });
        File.Move(Path.Combine(_folder, "lost.sav"), Path.Combine(_folder, "lost.sav.bak"));
        File.WriteAllBytes(Path.Combine(_folder, "empty.sav"), Array.Empty<byte>());

        List<SlotInfo> slots = SlotInfo.List(_folder);
        Assert.AreEqual(5, slots.Count);
        Assert.AreEqual("new.sav", Path.GetFileName(slots[0].Path));
        Assert.IsFalse(slots[0].Damaged, "a long title or a large picture must not cost the slot");
        Assert.AreEqual(0, slots[0].Picture.Length);
        Assert.AreEqual("Ä 城", slots[1].Title);
        Assert.AreEqual(day, slots[1].SavedAt);
        Assert.AreEqual(61.5f, slots[1].PlayTime);
        CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, slots[1].Picture);
        Assert.IsTrue(slots.Find(s => s.Path.EndsWith("bad.sav")).Damaged);
        Assert.IsTrue(slots.Find(s => s.Path.EndsWith("empty.sav")).Damaged);
        Assert.IsTrue(slots.Find(s => s.Path.EndsWith("lost.sav")).Damaged, "its backup can be offered");
    }

    /// <summary>A block with a right checksum and impossible content costs its own slot only.</summary>
    [Test]
    public void Slots_ImpossibleDate()
    {
        WriteSlot("good.sav", new SlotInfo { Title = "good" });
        WriteSlot("bad.sav", new SlotInfo { Title = "" }, bytes =>
        {
            const int Block = SaveFile.HeaderSize + 8;
            for (int i = 0; i < 8; i++) bytes[Block + 4 + i] = 0x7F;
            int size = BitConverter.ToInt32(bytes, SaveFile.HeaderSize);
            object checksum = typeof(SlotInfo).GetMethod("Checksum", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, new object[] { bytes, Block, size });
            BitConverter.GetBytes((int)checksum).CopyTo(bytes, SaveFile.HeaderSize + 4);
        });
        List<SlotInfo> slots = SlotInfo.List(_folder);
        Assert.AreEqual(2, slots.Count);
        Assert.IsTrue(slots.Find(s => s.Path.EndsWith("bad.sav")).Damaged);
        Assert.IsFalse(slots.Find(s => s.Path.EndsWith("good.sav")).Damaged);
    }

    /// <summary>The picture is a JPG of the right size, the right way up. Needs a graphics device.</summary>
    /// <returns>For the test.</returns>
    [UnityTest]
    public IEnumerator Slots_Picture()
    {
        if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) Assert.Ignore("no graphics device");
        if (Application.isBatchMode) Assert.Ignore("batch mode has no end of frame"); // run it from the Test Runner window
        var camera = new GameObject("camera").AddComponent<Camera>();
        _created.Add(camera.gameObject);
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.blue;
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        _created.Add(quad);
        quad.transform.position = new Vector3(0f, 50f, 10f); // the upper half
        quad.transform.localScale = new Vector3(300f, 100f, 1f);
        yield return new WaitForSecondsRealtime(2f); // the Editor draws nothing for a shader that it still compiles
        yield return new WaitForEndOfFrame();
        byte[] jpg = null;
        bool isDone = false;
        SlotPicture.Take(bytes =>
        {
            jpg = bytes;
            isDone = true;
        });
        for (float end = Time.realtimeSinceStartup + 10f; !isDone && Time.realtimeSinceStartup < end;) yield return null;
        Assert.IsNotNull(jpg);
        var picture = new Texture2D(2, 2);
        _created.Add(picture);
        Assert.IsTrue(picture.LoadImage(jpg));
        Assert.AreEqual(320, picture.width);
        Assert.AreEqual(180, picture.height);
        Color low = picture.GetPixel(160, 20), high = picture.GetPixel(160, 160);
        Assert.Greater(low.b, 0.9f, "the sky is below");
        Assert.Less(low.r, 0.1f);
        Assert.Less(Mathf.Abs(high.b - high.r), 0.5f, "the quad is above");
    }
}
