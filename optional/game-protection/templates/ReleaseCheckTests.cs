using System;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEditor.Build;

/// <summary>Edit Mode tests of <see cref="ReleaseCheck"/>. The checks of a real build need a build.</summary>
public sealed class ReleaseCheckTests
{
    /// <summary>An empty folder for each test.</summary>
    private string _folder;

    /// <summary>Creates the folder.</summary>
    [SetUp]
    public void SetUp() => _folder = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "ReleaseCheck" + Guid.NewGuid().ToString("N"))).FullName;

    /// <summary>Removes the folder.</summary>
    [TearDown]
    public void TearDown() => Directory.Delete(_folder, true);

    /// <summary>Writes a file into the folder.</summary>
    /// <param name="name">Its path below the folder.</param>
    /// <param name="bytes">Its content.</param>
    /// <returns>The full path.</returns>
    private string Write(string name, byte[] bytes)
    {
        string path = Path.Combine(_folder, name);
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path, bytes);
        return path;
    }

    /// <summary>Debug files and folders for the archive stop the upload, other files do not.</summary>
    [TestCase("Game.exe", false)]
    [TestCase("Game_Data/il2cpp_data/Metadata/global-metadata.dat", false)]
    [TestCase("GameAssembly.pdb", true)]
    [TestCase("Game_Data/il2cpp_data/il2cpp.usym", true)]
    [TestCase("Build/Game.js.map", true)]
    [TestCase("Game_Data/StreamingAssets/Loot.cs", true)]
    [TestCase("Game_Data/StreamingAssets/Loot.docs", false)]
    [TestCase("Game_BackUpThisFolder_ButDontShipItWithYourGame/il2cppOutput/Code.cpp", true)]
    [TestCase("Game_BurstDebugInformation_DoNotShip/info.txt", true)]
    public void Upload(string name, bool stops)
    {
        Write(name, new byte[10]);
        if (stops) Assert.Throws<BuildFailedException>(() => ReleaseCheck.CheckUpload(_folder));
        else Assert.DoesNotThrow(() => ReleaseCheck.CheckUpload(_folder));
    }

    /// <summary>A missing folder is not a clean folder.</summary>
    [Test]
    public void MissingUpload() => Assert.Throws<BuildFailedException>(() => ReleaseCheck.CheckUpload(_folder + "x"));

    /// <summary>A text is found in both encodings at every place, also across the border of two chunks.</summary>
    [Test]
    public void FindsWordsEverywhere([Values(0, (1 << 20) - 3, 1 << 20, (2 << 20) - 1, (3 << 20) - 14)] int offset, [Values] bool utf16)
    {
        byte[] bytes = new byte[3 << 20];
        (utf16 ? Encoding.Unicode : Encoding.UTF8).GetBytes("Falcon7").CopyTo(bytes, offset);
        string file = Write("data.bin", bytes);
        Assert.AreEqual(1, ReleaseCheck.FindWords(new[] { file }, new[] { "Falcon7", "Falcon8" }).Count);
    }

    /// <summary>A file name counts too, and an empty file is no error.</summary>
    [Test]
    public void FindsFileNames() => StringAssert.Contains("Falcon", ReleaseCheck.FindWords(new[] { Write("FalconMap.bundle", Array.Empty<byte>()) }, new[] { "Falcon" }).Single());

    /// <summary>Rules are read by kind, and a typing error is not ignored.</summary>
    [Test]
    public void ReadsRules()
    {
        string[] lines = { "# comment", "", "word Project Falcon", "editor-only Assets/Balancing/*", "allow managed" };
        CollectionAssert.AreEqual(new[] { "Project Falcon" }, ReleaseCheck.Rules("word", lines));
        CollectionAssert.AreEqual(new[] { "managed" }, ReleaseCheck.Rules("allow", lines));
        Assert.Throws<BuildFailedException>(() => ReleaseCheck.Rules("word", new[] { "editoronly Assets/Balancing/*" }));
        Assert.Throws<BuildFailedException>(() => ReleaseCheck.Rules("word", new[] { "allow mono" }));
    }

    /// <summary>One key that Obfuz ships with is enough to stop, if Obfuz is on.</summary>
    [TestCase(1, "Code Philosophy-Static", "mine", "mine", true)]
    [TestCase(1, "mine", "Code Philosophy-Dynamic", "mine", true)]
    [TestCase(1, "mine", "mine", "Obfuz", true)]
    [TestCase(1, "mine", "mine", "mine", false)]
    [TestCase(0, "Code Philosophy-Static", "Code Philosophy-Dynamic", "Obfuz", false)]
    public void ObfuzKey(int enabled, string fixedKey, string dynamicKey, string generatorKey, bool stops) => Assert.AreEqual(stops, ReleaseCheck.UsesObfuzDefaultKey(
        $"  buildPipelineSettings:\n    enable: {enabled}\n  secretSettings:\n    defaultStaticSecretKey: {fixedKey}\n    defaultDynamicSecretKey: {dynamicKey}\n  encryptionVMSettings:\n    codeGenerationSecretKey: {generatorKey}\n"));
}
