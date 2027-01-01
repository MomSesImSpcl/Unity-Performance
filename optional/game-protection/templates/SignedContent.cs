// Loads content from your own server only if it is signed by you, not older than what the player has, and complete.
//
//   var content = new SignedContent(Path.Combine(Application.persistentDataPath, "content"), "my-game/windows", PublicKey, shippedVersion: 12);
//   string problem = await content.UpdateAsync("https://content.example.com/windows/", destroyCancellationToken);
//   if (problem != null) Debug.LogWarning(problem);                            // the game goes on with what it has
//   string file = content.PathOf("levels/castle.bundle");                      // null: not there, use what the game shipped with
//   if (file != null) AssetBundle.LoadFromFileAsync(file);
//
// SignContent.cs creates the keys and the files for the server. The private key never enters the project, the repository or the game.
// On the device each file is named by its hash. Files of two versions lie side by side, and one small file decides which version counts,
// so an update that breaks off leaves the old version complete.
// It stops damage, a foreign or taken over server, and old content that somebody offers again. It does not stop players who change their own game,
// and a server that hides an update is not noticed. Not for files that a store delivers, and not for mods.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>The content of one game and platform that comes from your own server.</summary>
public sealed class SignedContent
{
    /// <summary>Name of the signed list, on the server and on the device.</summary>
    public const string ManifestName = "manifest.txt";

    /// <summary>First line of the signed part. Change it together with the format.</summary>
    public const string Format = "signed-content 1";

    /// <summary>A longer list is refused before anything is read from it. Enough for about 30,000 files.</summary>
    private const int MaxManifestBytes = 4 << 20;

    /// <summary>A base64 signature of up to 4096 bits is shorter than this.</summary>
    private const int MaxSignatureChars = 700;

    /// <summary>Where the files lie.</summary>
    private readonly string _folder;

    /// <summary>Game, platform and channel that the list must be made for.</summary>
    private readonly string _contentId;

    /// <summary>The public key.</summary>
    private readonly RSAParameters _key;

    /// <summary>The lowest version that this build of the game accepts.</summary>
    private readonly long _shippedVersion;

    /// <summary>The version in use, or <c>null</c> if there is none yet.</summary>
    public Manifest Current { get; private set; }

    /// <summary>One file of a version.</summary>
    public readonly struct Entry
    {
        /// <summary>SHA-256 as 64 lowercase hexadecimal digits, also the name of the file on the server and on the device.</summary>
        public readonly string Hash;

        /// <summary>Length in bytes.</summary>
        public readonly long Length;

        /// <summary>Creates an entry.</summary>
        /// <param name="hash">See <see cref="Hash"/>.</param>
        /// <param name="length">See <see cref="Length"/>.</param>
        public Entry(string hash, long length)
        {
            Hash = hash;
            Length = length;
        }
    }

    /// <summary>A list of files whose signature was right.</summary>
    public sealed class Manifest
    {
        /// <summary>Rises with every release, also when you go back to older content.</summary>
        public long Version { get; }

        /// <summary>The files by the name that the game uses.</summary>
        public IReadOnlyDictionary<string, Entry> Files { get; }

        /// <summary>The bytes as they came, with the signature.</summary>
        internal readonly byte[] Bytes;

        /// <summary>Creates a list. Only <see cref="TryOpen"/> does, after the check.</summary>
        /// <param name="version">See <see cref="Version"/>.</param>
        /// <param name="files">See <see cref="Files"/>.</param>
        /// <param name="bytes">See <see cref="Bytes"/>.</param>
        internal Manifest(long version, Dictionary<string, Entry> files, byte[] bytes)
        {
            Version = version;
            Files = files;
            Bytes = bytes;
        }
    }

    /// <summary>Opens the content folder and the version that was accepted last.</summary>
    /// <param name="folder">A folder that nothing else uses.</param>
    /// <param name="contentId">Game, platform and channel, as given to the signing tool. So a list for testers does not pass in the public game.</param>
    /// <param name="publicKey">The public key from the signing tool.</param>
    /// <param name="shippedVersion">Version of the content when the game was built: a new installation accepts nothing older.</param>
    public SignedContent(string folder, string contentId, string publicKey, long shippedVersion)
    {
        _folder = folder;
        _contentId = contentId;
        _key = new RSAParameters { Modulus = Convert.FromBase64String(publicKey), Exponent = new byte[] { 1, 0, 1 } };
        _shippedVersion = shippedVersion;
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, ManifestName);
        if (!File.Exists(path)) return;
        if (TryOpen(File.ReadAllBytes(path), out Manifest manifest, out string problem)) Current = manifest;
        else Debug.LogWarning($"Downloaded content is not used: {problem}");
    }

    /// <summary>Fetches the newest version. Call it on the main thread, one at a time; checks and disk work run on a worker.</summary>
    /// <param name="address">Folder on the server, with a slash at the end.</param>
    /// <param name="cancel">Stops the download. Files that are complete stay and are not fetched again.</param>
    /// <returns><c>null</c> if the newest version is in use, otherwise the reason why the game stays with what it has.</returns>
    public async Awaitable<string> UpdateAsync(string address, CancellationToken cancel)
    {
        using UnityWebRequest list = UnityWebRequest.Get(address + ManifestName);
        string problem = await SendAsync(list, MaxManifestBytes, cancel);
        if (problem != null) return problem;
        byte[] bytes = list.downloadHandler.data;
        try
        {
            Manifest manifest = null;
            List<string> missing = await OnWorkerAsync(() => TryOpen(bytes, out manifest, out problem) ? Missing(manifest) : null);
            if (missing == null) return problem;
            foreach (string name in missing)
            {
                Entry entry = manifest.Files[name];
                string download = Path.Combine(_folder, entry.Hash + ".download");
                using (UnityWebRequest file = new UnityWebRequest(address + entry.Hash, UnityWebRequest.kHttpVerbGET, new DownloadHandlerFile(download) { removeFileOnAbort = true }, null))
                    problem = await SendAsync(file, entry.Length, cancel);
                if (problem != null) return problem;
                if (!await OnWorkerAsync(() => TryAdd(entry, download))) return $"{name} is not the file that was signed";
                cancel.ThrowIfCancellationRequested();
            }
            return await OnWorkerAsync(() => TryAccept(manifest)) ? null : "files are missing";
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return e.Message; // disk full, or another program holds a file
        }
    }

    /// <summary>Checks a list: signature, game and platform, version.</summary>
    /// <param name="bytes">The list as it came from the server.</param>
    /// <param name="manifest">The checked list, or <c>null</c>.</param>
    /// <param name="problem">What is wrong, or <c>null</c>.</param>
    /// <returns><c>true</c> if the list may be used.</returns>
    public bool TryOpen(byte[] bytes, out Manifest manifest, out string problem)
    {
        manifest = null;
        problem = "the content list is damaged or not signed with the right key";
        if (bytes == null || bytes.Length > MaxManifestBytes) return false;
        int end = Array.IndexOf(bytes, (byte)'\n', 0, Math.Min(bytes.Length, MaxSignatureChars));
        if (end < 0) return false;
        byte[] signature = new byte[MaxSignatureChars];
        if (!Convert.TryFromBase64String(Encoding.ASCII.GetString(bytes, 0, end), signature, out int signatureBytes) || signatureBytes != _key.Modulus.Length) return false;
        Array.Resize(ref signature, signatureBytes);
        int start = end + 1;
        using (RSA rsa = RSA.Create())
        {
            rsa.ImportParameters(_key);
            if (!rsa.VerifyData(bytes, start, bytes.Length - start, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1)) return false;
        }
        // From here on the bytes are yours. What is wrong now is a mistake of the signing tool or a newer format.
        string[] lines = Encoding.UTF8.GetString(bytes, start, bytes.Length - start).Split('\n');
        problem = "the content list has an unknown format";
        if (lines.Length < 4 || lines[0] != Format || lines[^1].Length > 0) return false;
        if (lines[1] != "content " + _contentId)
        {
            problem = $"the content list says \"{lines[1]}\", this game needs \"content {_contentId}\"";
            return false;
        }
        if (!lines[2].StartsWith("version ", StringComparison.Ordinal) || !long.TryParse(lines[2].Substring(8), NumberStyles.None, CultureInfo.InvariantCulture, out long version)) return false;
        long lowest = Math.Max(_shippedVersion, Current?.Version ?? 0);
        if (version < lowest)
        {
            problem = $"the content list has version {version}, older than {lowest}";
            return false;
        }
        var files = new Dictionary<string, Entry>(lines.Length, StringComparer.Ordinal);
        for (int i = 3; i < lines.Length - 1; i++)
        {
            string[] parts = lines[i].Split(new[] { ' ' }, 3); // hash, length, name; a name may contain spaces
            if (parts.Length != 3 || !IsHash(parts[0]) || !long.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out long length) || !files.TryAdd(parts[2], new Entry(parts[0], length))) return false;
        }
        problem = null;
        manifest = new Manifest(version, files, bytes);
        return true;
    }

    /// <summary>The files of a version that still have to be downloaded, each content once.</summary>
    /// <param name="manifest">A checked list.</param>
    /// <returns>Their names.</returns>
    public List<string> Missing(Manifest manifest) => manifest.Files.Where(f => !IsHere(f.Value)).GroupBy(f => f.Value.Hash).Select(g => g.First().Key).ToList();

    /// <summary>Checks a downloaded file and takes it over. May run on a worker; under IL2CPP it takes about half a second for 40 MB.</summary>
    /// <param name="entry">What the file must be.</param>
    /// <param name="download">The downloaded file, on the same drive. It is gone afterwards, also if it is wrong.</param>
    /// <returns><c>true</c> if the file is the one that was signed.</returns>
    public bool TryAdd(Entry entry, string download)
    {
        bool good;
        using (var stream = new FileStream(download, FileMode.Open, FileAccess.ReadWrite, FileShare.None, 1 << 16))
        {
            good = stream.Length == entry.Length && HashOf(stream) == entry.Hash;
            if (good) stream.Flush(true); // the name says "checked" from now on, so the bytes must be on the disk before it
        }
        string path = Path.Combine(_folder, entry.Hash);
        if (!good || IsHere(entry))
        {
            File.Delete(download);
            return good;
        }
        File.Delete(path); // one with a wrong length
        File.Move(download, path);
        return true;
    }

    /// <summary>Puts a version into use, if all its files are here.</summary>
    /// <param name="manifest">A checked list.</param>
    /// <returns><c>false</c> if files are missing or a newer version is in use already.</returns>
    public bool TryAccept(Manifest manifest)
    {
        if (manifest.Version < (Current?.Version ?? 0) || manifest.Files.Values.Any(e => !IsHere(e))) return false;
        string path = Path.Combine(_folder, ManifestName);
        using (var stream = new FileStream(path + ".tmp", FileMode.Create, FileAccess.Write, FileShare.None))
        {
            stream.Write(manifest.Bytes, 0, manifest.Bytes.Length);
            stream.Flush(true);
        }
        if (File.Exists(path)) File.Replace(path + ".tmp", path, null);
        else File.Move(path + ".tmp", path);
        Current = manifest;
        return true;
    }

    /// <summary>Where a file of the current version lies.</summary>
    /// <param name="name">The name that the game uses.</param>
    /// <returns>The path, or <c>null</c> if the version does not have the file or it is gone.</returns>
    public string PathOf(string name) => Current != null && Current.Files.TryGetValue(name, out Entry entry) && IsHere(entry) ? Path.Combine(_folder, entry.Hash) : null;

    /// <summary>Deletes downloaded files that the current version does not use. Call it at the start of the game, before a bundle is open and while no update runs.</summary>
    public void RemoveUnused()
    {
        if (Current == null) return; // a damaged list: the next update can still use the files
        var used = new HashSet<string>(Current.Files.Values.Select(e => e.Hash));
        foreach (string file in Directory.GetFiles(_folder))
            if (IsHash(Path.GetFileNameWithoutExtension(file)) && !used.Contains(Path.GetFileName(file))) File.Delete(file);
    }

    /// <summary>SHA-256 in the form that the list uses.</summary>
    /// <param name="stream">Read from its position to the end.</param>
    /// <returns>64 lowercase hexadecimal digits.</returns>
    public static string HashOf(Stream stream)
    {
        using SHA256 sha = SHA256.Create();
        return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
    }

    /// <summary>Tells whether a file was checked and taken over before. The hash is not computed again.</summary>
    /// <param name="entry">The file.</param>
    /// <returns><c>true</c> if it is here.</returns>
    private bool IsHere(Entry entry)
    {
        var file = new FileInfo(Path.Combine(_folder, entry.Hash));
        return file.Exists && file.Length == entry.Length;
    }

    /// <summary>Tells whether a text is a hash, so that it is safe as a file name.</summary>
    /// <param name="text">The text.</param>
    /// <returns><c>true</c> for 64 lowercase hexadecimal digits.</returns>
    private static bool IsHash(string text) => text.Length == 64 && text.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');

    /// <summary>Runs work on a worker and comes back to the main thread, also after an exception.</summary>
    /// <param name="work">The work.</param>
    /// <returns>Its result.</returns>
    private static async Awaitable<T> OnWorkerAsync<T>(Func<T> work)
    {
        await Awaitable.BackgroundThreadAsync();
        try { return work(); }
        finally { await Awaitable.MainThreadAsync(); }
    }

    /// <summary>Sends a request and stops it when more arrives than expected, or a server could fill the disk.</summary>
    /// <param name="request">The request.</param>
    /// <param name="maxBytes">Bytes that may arrive.</param>
    /// <param name="cancel">Stops the request.</param>
    /// <returns><c>null</c>, or what went wrong.</returns>
    private static async Awaitable<string> SendAsync(UnityWebRequest request, long maxBytes, CancellationToken cancel)
    {
        request.SendWebRequest();
        while (!request.isDone)
        {
            if (request.downloadedBytes > (ulong)maxBytes || cancel.IsCancellationRequested) request.Abort();
            await Awaitable.NextFrameAsync();
        }
        cancel.ThrowIfCancellationRequested();
        if (request.responseCode >= 400) return $"{request.url}: HTTP {request.responseCode}"; // the error page may be larger than the file
        if (request.downloadedBytes > (ulong)maxBytes) return $"{request.url} is larger than expected";
        return request.result == UnityWebRequest.Result.Success ? null : $"{request.url}: {request.error}";
    }
}
