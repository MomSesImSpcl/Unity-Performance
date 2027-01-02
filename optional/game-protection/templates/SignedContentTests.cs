using System;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>Edit Mode tests of <see cref="SignedContent"/> and <see cref="SignContent"/>, without a server. The keys are created for each run and thrown away.</summary>
public sealed class SignedContentTests
{
    /// <summary>The content id of the tests.</summary>
    private const string Id = "test/windows";

    /// <summary>Everything that the tests write.</summary>
    private static readonly string Root = Path.Combine(Path.GetTempPath(), "SignedContentTests" + Guid.NewGuid().ToString("N"));

    /// <summary>The right private key and a foreign one.</summary>
    private static readonly string Key = Path.Combine(Root, "key.xml"), OtherKey = Path.Combine(Root, "other.xml");

    /// <summary>The public key that belongs to <see cref="Key"/>.</summary>
    private static string _public;

    /// <summary>The folder on the device, new for each test.</summary>
    private string _device;

    /// <summary>Creates the keys.</summary>
    [OneTimeSetUp]
    public void CreateKeys()
    {
        Directory.CreateDirectory(Root);
        _public = SignContent.CreateKey(Key);
        SignContent.CreateKey(OtherKey);
    }

    /// <summary>Removes everything.</summary>
    [OneTimeTearDown]
    public void RemoveAll() => Directory.Delete(Root, true);

    /// <summary>Takes a new device.</summary>
    [SetUp]
    public void NewDevice() => _device = Path.Combine(Root, "device" + Guid.NewGuid().ToString("N"));

    /// <summary>Opens the content of the device, as the game does at its start.</summary>
    /// <param name="shipped">The version that the game shipped with.</param>
    /// <returns>The content.</returns>
    private SignedContent Open(long shipped = 0) => new SignedContent(_device, Id, _public, shipped);

    /// <summary>Signs a release.</summary>
    /// <param name="version">Its version.</param>
    /// <param name="files">Names and texts.</param>
    /// <returns>The folder for the server.</returns>
    private static string Release(long version, params (string name, string text)[] files) => Release(version, Id, Key, files);

    /// <summary>Signs a release with another id or key.</summary>
    /// <param name="version">Its version.</param>
    /// <param name="id">Its content id.</param>
    /// <param name="key">The private key.</param>
    /// <param name="files">Names and texts.</param>
    /// <returns>The folder for the server.</returns>
    private static string Release(long version, string id, string key, params (string name, string text)[] files)
    {
        string folder = Path.Combine(Root, Guid.NewGuid().ToString("N")), source = Path.Combine(folder, "source"), server = Path.Combine(folder, "server");
        Directory.CreateDirectory(source);
        foreach ((string name, string text) in files)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(source, name)));
            File.WriteAllText(Path.Combine(source, name), text);
        }
        SignContent.Sign(source, server, id, version, key);
        return server;
    }

    /// <summary>The list of a release.</summary>
    /// <param name="server">The folder for the server.</param>
    /// <returns>Its bytes.</returns>
    private static byte[] List(string server) => File.ReadAllBytes(Path.Combine(server, SignedContent.ManifestName));

    /// <summary>"Downloads" one file.</summary>
    /// <param name="content">The content of the device.</param>
    /// <param name="server">The folder of the server.</param>
    /// <param name="entry">The file.</param>
    /// <param name="change">Changes the bytes on the way.</param>
    /// <returns>Whether it was taken over.</returns>
    private bool Fetch(SignedContent content, string server, SignedContent.Entry entry, Func<byte[], byte[]> change = null)
    {
        byte[] bytes = File.ReadAllBytes(Path.Combine(server, entry.Hash));
        string download = Path.Combine(_device, "download");
        File.WriteAllBytes(download, change == null ? bytes : change(bytes));
        bool good = content.TryAdd(entry, download);
        Assert.IsFalse(File.Exists(download), "the download is gone in any case");
        return good;
    }

    /// <summary>Does what <see cref="SignedContent.UpdateAsync"/> does, without a network.</summary>
    /// <param name="content">The content of the device.</param>
    /// <param name="server">The folder of the server.</param>
    private void Update(SignedContent content, string server)
    {
        Assert.IsTrue(content.TryOpen(List(server), out SignedContent.Manifest manifest, out string problem), problem);
        foreach (string name in content.Missing(manifest)) Assert.IsTrue(Fetch(content, server, manifest.Files[name]));
        Assert.IsTrue(content.TryAccept(manifest));
    }

    /// <summary>An update works, survives a restart, and fetches only what changed.</summary>
    [Test]
    public void UpdateAndRestart()
    {
        SignedContent content = Open();
        Assert.IsNull(content.PathOf("a.txt"));
        Update(content, Release(1, ("a.txt", "one"), ("deep folder/b ä.txt", "same"), ("copy.txt", "same")));
        string second = Release(2, ("a.txt", "two"), ("deep folder/b ä.txt", "same"));
        content = Open();
        Assert.AreEqual("same", File.ReadAllText(content.PathOf("deep folder/b ä.txt")));
        Assert.IsTrue(content.TryOpen(List(second), out SignedContent.Manifest manifest, out _));
        CollectionAssert.AreEqual(new[] { "a.txt" }, content.Missing(manifest));
        Update(content, second);
        Assert.AreEqual("two", File.ReadAllText(Open().PathOf("a.txt")));
        Assert.IsNull(content.PathOf("copy.txt"), "not part of version 2");
        content.RemoveUnused();
        Assert.AreEqual(3, Directory.GetFiles(_device).Length, "two files and the list");
    }

    /// <summary>An update that breaks off leaves the old version as it was.</summary>
    [Test]
    public void BrokenOffUpdate()
    {
        SignedContent content = Open();
        Update(content, Release(1, ("a.txt", "one"), ("b.txt", "one b")));
        string second = Release(2, ("a.txt", "two"), ("b.txt", "two b"));
        Assert.IsTrue(content.TryOpen(List(second), out SignedContent.Manifest manifest, out _));
        Assert.IsTrue(Fetch(content, second, manifest.Files["a.txt"]));
        Assert.IsFalse(content.TryAccept(manifest), "b.txt is missing");
        content = Open();
        Assert.AreEqual(1, content.Current.Version);
        Assert.AreEqual("one", File.ReadAllText(content.PathOf("a.txt")));
        CollectionAssert.AreEqual(new[] { "b.txt" }, content.Missing(manifest));
    }

    /// <summary>No byte of the list can change, and nothing can be cut off or added.</summary>
    [Test]
    public void ChangedList()
    {
        byte[] list = List(Release(1, ("a.txt", "one")));
        SignedContent content = Open();
        for (int i = 0; i < list.Length; i++)
        {
            byte[] changed = (byte[])list.Clone();
            changed[i] ^= 1;
            Assert.IsFalse(content.TryOpen(changed, out _, out _), $"byte {i}");
            Assert.IsFalse(content.TryOpen(list.Take(i).ToArray(), out _, out _), $"cut to {i} bytes");
        }
        Assert.IsFalse(content.TryOpen(list.Append((byte)'\n').ToArray(), out _, out _));
        Assert.IsFalse(content.TryOpen(null, out _, out _));
        Assert.IsFalse(content.TryOpen(new byte[5 << 20], out _, out _));
        Assert.IsTrue(content.TryOpen(list, out _, out _));
    }

    /// <summary>A list that is signed, but not for this game or not by us.</summary>
    [Test]
    public void ForeignList()
    {
        Assert.IsFalse(Open().TryOpen(List(Release(1, Id, OtherKey, ("a.txt", "one"))), out _, out _), "foreign key");
        Assert.IsFalse(Open().TryOpen(List(Release(1, "test/testers", Key, ("a.txt", "one"))), out _, out string problem), "other channel");
        StringAssert.Contains("test/testers", problem);
    }

    /// <summary>Old content that somebody offers again is refused, going back on purpose works.</summary>
    [Test]
    public void OldList()
    {
        string first = Release(1, ("a.txt", "one")), second = Release(2, ("a.txt", "two"));
        SignedContent content = Open();
        Assert.IsTrue(content.TryOpen(List(first), out SignedContent.Manifest old, out _));
        Update(content, second);
        Assert.IsFalse(content.TryOpen(List(first), out _, out _));
        Assert.IsFalse(content.TryAccept(old), "opened before the update");
        Assert.IsFalse(Open().TryOpen(List(first), out _, out _), "after a restart");
        Update(content, second);
        Update(content, Release(3, ("a.txt", "one")));
        Assert.AreEqual("one", File.ReadAllText(content.PathOf("a.txt")));
        NewDevice();
        Assert.IsFalse(Open(shipped: 2).TryOpen(List(first), out _, out _), "new installation of a newer game");
    }

    /// <summary>A file that is not the signed one is refused and does not stay.</summary>
    [Test]
    public void ChangedFile()
    {
        string server = Release(1, ("a.txt", "some text"));
        SignedContent content = Open();
        Assert.IsTrue(content.TryOpen(List(server), out SignedContent.Manifest manifest, out _));
        SignedContent.Entry entry = manifest.Files["a.txt"];
        Assert.IsFalse(Fetch(content, server, entry, b => { b[3] ^= 1; return b; }));
        Assert.IsFalse(Fetch(content, server, entry, b => b.Take(5).ToArray()));
        Assert.IsFalse(Fetch(content, server, entry, b => b.Append((byte)0).ToArray()));
        Assert.IsFalse(Fetch(content, server, entry, b => Array.Empty<byte>()));
        Assert.IsFalse(content.TryAccept(manifest));
        Assert.IsTrue(Fetch(content, server, entry));
        Assert.IsTrue(content.TryAccept(manifest));
    }

    /// <summary>A damaged list on the device means no downloaded content, not a crash. The next update repairs it without a download.</summary>
    [Test]
    public void DamagedDevice()
    {
        string server = Release(1, ("a.txt", "one"));
        Update(Open(), server);
        File.WriteAllText(Path.Combine(_device, SignedContent.ManifestName), "damaged");
        LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("not used"));
        SignedContent content = Open();
        Assert.IsNull(content.Current);
        Assert.IsTrue(content.TryOpen(List(server), out SignedContent.Manifest manifest, out _));
        Assert.IsEmpty(content.Missing(manifest));
        Update(content, server);
        File.WriteAllText(content.PathOf("a.txt"), "cut off by a full disk");
        Assert.IsNull(content.PathOf("a.txt"), "wrong length");
        Update(content, server);
        Assert.AreEqual("one", File.ReadAllText(content.PathOf("a.txt")));
    }

    /// <summary>A list that is too long for the game is refused before it reaches a server. The id makes it long here, instead of 30,000 files.</summary>
    [Test]
    public void TooLongList()
    {
        string source = Path.Combine(Root, "long"), server = Path.Combine(Root, "long server");
        Directory.CreateDirectory(source);
        Assert.Throws<ArgumentException>(() => SignContent.Sign(source, server, new string('x', SignedContent.MaxManifestBytes), 1, Key));
        Assert.IsFalse(File.Exists(Path.Combine(server, SignedContent.ManifestName)));
        string id = new string('x', SignedContent.MaxManifestBytes - 1000);
        SignContent.Sign(source, server, id, 1, Key);
        Assert.IsTrue(new SignedContent(_device, id, _public, 0).TryOpen(List(server), out _, out string problem), problem);
    }

    /// <summary>The private key must not lie in the project, and an old key is never overwritten.</summary>
    [Test]
    public void KeyPlace()
    {
        Assert.Throws<ArgumentException>(() => SignContent.CreateKey("Assets/key.xml"));
        Assert.Throws<ArgumentException>(() => SignContent.Sign(Root, Root, Id, 1, "key.xml"));
        Assert.Throws<IOException>(() => SignContent.CreateKey(Key));
    }
}
