using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

/// <summary>Editor tool: creates the keys and signs the files that <see cref="SignedContent"/> loads. Put it into an <c>Editor</c> folder.</summary>
/// <remarks>
/// Once: <see cref="CreateKey"/>. Keep two copies of the private key at safe places; without it no update is possible any more, and with it anybody can sign. <br/>
/// For each release: <see cref="Sign"/> from the build script, then upload the files named by their hash first and <c>manifest.txt</c> last, and leave the
/// files of the last version on the server. Let the server send <c>Cache-Control: no-cache</c> for <c>manifest.txt</c>.
/// </remarks>
public static class SignContent
{
    /// <summary>Creates a pair of keys.</summary>
    /// <param name="privateKeyPath">New file for the private key, outside the project.</param>
    /// <returns>The public key for the constructor of <see cref="SignedContent"/>.</returns>
    public static string CreateKey(string privateKeyPath)
    {
        RequireOutside(privateKeyPath);
        using RSA rsa = RSA.Create();
        rsa.KeySize = 3072;
        using (var writer = new StreamWriter(new FileStream(privateKeyPath, FileMode.CreateNew))) writer.Write(rsa.ToXmlString(true)); // never over an old key
        return Convert.ToBase64String(rsa.ExportParameters(false).Modulus);
    }

    /// <summary>Writes the files for the server.</summary>
    /// <param name="source">Folder with the content. The path below it, with <c>/</c>, is the name in the game.</param>
    /// <param name="target">Folder to upload.</param>
    /// <param name="contentId">Game, platform and channel, such as <c>my-game/windows</c>.</param>
    /// <param name="version">Higher than every version before, also when the content is an older one again.</param>
    /// <param name="privateKeyPath">The file from <see cref="CreateKey"/>.</param>
    /// <exception cref="ArgumentException">A name or the id cannot be written, or the list gets longer than a game accepts. <c>manifest.txt</c> is not written then.</exception>
    public static void Sign(string source, string target, string contentId, long version, string privateKeyPath)
    {
        RequireOutside(privateKeyPath);
        if (version < 0 || contentId.Contains('\n')) throw new ArgumentException("The version must not be negative, and the content id is one line.");
        Directory.CreateDirectory(target);
        string root = Path.GetFullPath(source).TrimEnd('/', '\\') + Path.DirectorySeparatorChar;
        var list = new StringBuilder($"{SignedContent.Format}\ncontent {contentId}\nversion {version}\n");
        foreach (string file in Directory.GetFiles(root, "*", SearchOption.AllDirectories).OrderBy(f => f, StringComparer.Ordinal))
        {
            string name = file.Substring(root.Length).Replace('\\', '/');
            if (name.Contains('\n')) throw new ArgumentException($"{name} has a line break in its name.");
            using FileStream stream = File.OpenRead(file);
            string hash = SignedContent.HashOf(stream);
            list.Append(hash).Append(' ').Append(stream.Length).Append(' ').Append(name).Append('\n');
            File.Copy(file, Path.Combine(target, hash), true);
        }
        byte[] signed = Encoding.UTF8.GetBytes(list.ToString());
        using RSA rsa = RSA.Create();
        rsa.FromXmlString(File.ReadAllText(privateKeyPath));
        byte[] signature = Encoding.ASCII.GetBytes(Convert.ToBase64String(rsa.SignData(signed, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1)) + "\n");
        long size = (long)signature.Length + signed.Length;
        if (size > SignedContent.MaxManifestBytes) throw new ArgumentException($"The list has {size} bytes, and every game would refuse more than {SignedContent.MaxManifestBytes}. Put small files together into bundles.");
        File.WriteAllBytes(Path.Combine(target, SignedContent.ManifestName), signature.Concat(signed).ToArray());
    }

    /// <summary>Refuses a private key inside the project, where it would end up in the repository.</summary>
    /// <param name="privateKeyPath">The path of the key.</param>
    /// <exception cref="ArgumentException">The path lies inside the project.</exception>
    private static void RequireOutside(string privateKeyPath)
    {
        string project = Directory.GetCurrentDirectory().TrimEnd('/', '\\') + Path.DirectorySeparatorChar; // the Editor runs in the project folder
        if (Path.GetFullPath(privateKeyPath).StartsWith(project, StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Keep the private key outside the project.");
    }
}
