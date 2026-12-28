using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

/// <summary>Edit Mode tests for <see cref="EncryptedBundleStream"/>.</summary>
public sealed class EncryptedBundleStreamTests
{
    private static readonly byte[] Key = Enumerable.Range(0, 32).Select(i => (byte)i).ToArray();
    private readonly string _plain = Path.GetTempFileName(), _encrypted = Path.GetTempFileName();

    /// <summary>Removes the two files of the test.</summary>
    [OneTimeTearDown]
    public void DeleteFiles()
    {
        File.Delete(_plain);
        File.Delete(_encrypted);
    }

    /// <summary>OpenSSL wrote this file, so the test finds a mistake that writing and reading share.</summary>
    [Test]
    public void ReadsFileOfAnotherImplementation()
    {
        File.WriteAllBytes(_encrypted, Convert.FromBase64String(
            "bm9uY2UtMDgsAQAAAAAAAObF2lAHId5pXEUqrPT7nTwdO+M4jb8HVOY/vuG/kbUpb3t6WIiG+Rr9b9ZA57TSQnHZrT2B1YK2MK4LmFaHcoWwXGosJUNadX7Rvh9dhKxS4R9GVa+nlDsU6ZgNlh0taY" +
            "1ulAhXeViXNg+1wLiwLdRvsmDwU+WIHasW8tdwKDvyT1Pu8gVug9yYtDiN4o6KqOplGPg0oQMuvDYbb36c8JC8/AHAa85brPEP/IH4mwEGOFXNIgFmVrxSEKt0N9iLk7yvtrrpYe40PC9RSB2yruN2" +
            "q65M3R2kXY38RqWQEDWiv4M4Jk9orAq9X42BMverQMJF1ehmfx22FCax7MrDm47K7sdAB2RK0D9mTtz1UriXIp3xs9/ExgXibEGPBKOQL9QL0N1hjA+vt0jMj2gW34vfvSeG1SUq6a7HxHg="));
        Assert.AreEqual(Enumerable.Range(0, 300).Select(i => (byte)(i * 7)).ToArray(), Read(0, 300));
    }

    /// <summary>Whole files and parts across the border between two blocks.</summary>
    [Test]
    public void ReadsWhatWasEncrypted([Values(0, 1, 255, 65535, 65536, 65537, 200000)] int size)
    {
        byte[] plain = Write(size);
        Assert.AreEqual(plain, Read(0, size + 10));
        int start = Math.Min(size, 65500);
        Assert.AreEqual(plain.Skip(start).Take(100).ToArray(), Read(start, 100));
    }

    /// <summary>One changed bit in the header, the data or the last tag.</summary>
    [Test]
    public void RefusesChangedFile([Values(3, 100, 100000, 200079)] int at)
    {
        Write(200000);
        byte[] file = File.ReadAllBytes(_encrypted);
        file[at] ^= 1;
        File.WriteAllBytes(_encrypted, file);
        using var stream = new EncryptedBundleStream(_encrypted, Key);
        Assert.Throws<InvalidDataException>(() => stream.CopyTo(Stream.Null));
        Assert.IsTrue(stream.IsDamaged);
    }

    /// <summary>A file that ends too early is refused before anything is read.</summary>
    [Test]
    public void RefusesShortFile()
    {
        Write(200000);
        File.WriteAllBytes(_encrypted, File.ReadAllBytes(_encrypted).Take(16 + 65552).ToArray());
        Assert.Throws<InvalidDataException>(() => new EncryptedBundleStream(_encrypted, Key));
    }

    /// <summary>A closed stream hands its buffer to the next one: it must not read from it any more, and two open streams must not share it.</summary>
    [Test]
    public void ClosedStreamLeavesItsBuffer()
    {
        byte[] plain = Write(200000), first = new byte[100], second = new byte[100];
        var closed = new EncryptedBundleStream(_encrypted, Key);
        closed.Read(first, 0, 100);
        closed.Dispose();
        closed.Dispose();
        using EncryptedBundleStream one = new(_encrypted, Key), two = new(_encrypted, Key) { Position = 70000 };
        one.Read(first, 0, 100);
        two.Read(second, 0, 100);
        closed.Position = 0;
        Assert.Throws<ObjectDisposedException>(() => closed.Read(new byte[100], 0, 100));
        one.Position = 100;
        one.Read(first, 0, 100);
        Assert.AreEqual(plain.Skip(100).Take(100).ToArray(), first);
        Assert.AreEqual(plain.Skip(70000).Take(100).ToArray(), second);
    }

    private byte[] Write(int size)
    {
        byte[] plain = new byte[size];
        new Random(size).NextBytes(plain);
        File.WriteAllBytes(_plain, plain);
        EncryptedBundleStream.Encrypt(_plain, _encrypted, Key);
        return plain;
    }

    private byte[] Read(int start, int count)
    {
        using var stream = new EncryptedBundleStream(_encrypted, Key) { Position = start };
        byte[] buffer = new byte[count];
        return buffer.AsSpan(0, stream.Read(buffer, 0, count)).ToArray();
    }
}
