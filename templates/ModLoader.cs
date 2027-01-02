// Finds data mods, checks them, puts them into an order, and keeps the game running when one is broken.
//
//   string root = Path.Combine(Application.persistentDataPath, "mods");
//   Directory.CreateDirectory(root);
//   var mods = new ModLoader(Directory.GetDirectories(root), apiVersion: 3, oldestApi: 2, settings.ModsOff, Path.Combine(Application.persistentDataPath, "mods-loading.txt"));
//   foreach (Mod mod in mods.InOrder) mods.TryLoad(mod, LoadContent);             // may wait a frame between two mods
//   ... the main menu is on the screen:
//   mods.StartedWell();
//   foreach (Mod mod in mods.All) if (mod.Problem != null) ...                    // show it in the list of mods
//
//   void LoadContent(Mod mod)                                                     // may throw: then this mod is off
//   {
//       var read = new List<Level>();
//       foreach (string file in mod.Files)
//           if (file.StartsWith("levels/", StringComparison.Ordinal)) read.Add(mod.ReadJson<Level>(file, 1 << 20));
//       foreach (Level level in read) level.Check();                              // your limits: sizes, counts, ids, no NaN
//       _levels.AddRange(read);                                                   // first read everything, then change the game
//   }
//
// A mod is a folder with a file mod.json:
//   { "id": "ann.castles", "name": "Castles", "version": "1.2.0", "api": 3, "requires": [ { "id": "bob.stones", "version": "1.0.0" } ] }
// It makes no difference where the folder comes from, so folders of a store or a mod site can be passed in the same way.
// Only data: nothing in here runs code of a mod. What a file means, and whether its values are allowed, is checked by your own reader.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

/// <summary>One mod: what it says about itself, its files, and whether it is in use.</summary>
public sealed class Mod
{
    /// <summary>Name of the file that describes a mod.</summary>
    public const string ManifestName = "mod.json";

    /// <summary>A longer description is refused before it is read.</summary>
    private const int MaxManifestBytes = 64 << 10;

    /// <summary>A mod with more files is refused. It also ends the search in a folder that links to itself.</summary>
    private const int MaxFiles = 20_000;

    /// <summary>Brackets inside brackets that a JSON file may have. <see cref="JsonUtility"/> has no limit of its own: a file of 12 KB with nothing but brackets ends the whole game, and no <c>catch</c> helps.</summary>
    private const int MaxNesting = 32;

    /// <summary>Files that systems put into folders. They would make the same mod look different on two computers.</summary>
    private static readonly string[] Ignored = { "thumbs.db", "desktop.ini" };

    /// <summary>The path on the disk by the name in <see cref="Files"/>.</summary>
    private readonly SortedDictionary<string, string> _paths = new(StringComparer.Ordinal);

    /// <summary>The folder of the mod.</summary>
    public string Folder { get; }

    /// <summary>Lowercase letters, digits, <c>.</c>, <c>_</c> and <c>-</c>. Name the sections in a save after it. The name of the folder if the description cannot be read.</summary>
    public string Id { get; private set; }

    /// <summary>The name for players. <i>Foreign text: show it with rich text off.</i></summary>
    public string Name { get; private set; }

    /// <summary>The version, always with three numbers.</summary>
    public Version Version { get; private set; }

    /// <summary>Mods that must be loaded before this one, with their lowest version.</summary>
    public IReadOnlyDictionary<string, Version> Requires { get; private set; } = new Dictionary<string, Version>();

    /// <summary>Why the mod is off, or <see langword="null"/> while it is in use.</summary>
    public string Problem { get; internal set; }

    /// <summary>All files as lowercase names with <c>/</c>, sorted. Names that begin with a dot are left out.</summary>
    public IReadOnlyCollection<string> Files => _paths.Keys;

    /// <summary>Reads the description and the list of files. Faults end up in <see cref="Problem"/>.</summary>
    /// <param name="folder">The folder of the mod.</param>
    /// <param name="apiVersion">See <see cref="ModLoader(IEnumerable{string}, int, int, ICollection{string}, string)"/>.</param>
    /// <param name="oldestApi">See <see cref="ModLoader(IEnumerable{string}, int, int, ICollection{string}, string)"/>.</param>
    internal Mod(string folder, int apiVersion, int oldestApi)
    {
        Folder = Path.GetFullPath(folder).TrimEnd(Path.DirectorySeparatorChar);
        Id = Name = Path.GetFileName(Folder);
        try
        {
            FindFiles();
            Describe(ReadJson<Manifest>(ManifestName, MaxManifestBytes), apiVersion, oldestApi);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException) // the last one: no JSON
        {
            Problem = e.Message;
        }
    }

    /// <summary>Where a file lies, for functions that want a path, such as <c>AssetBundle.LoadFromFileAsync</c>.</summary>
    /// <param name="name">The name as in <see cref="Files"/>; capital letters and <c>\</c> are accepted. It may come from a file of the mod: only files of this mod are ever found.</param>
    /// <returns>The path, or <see langword="null"/> if the mod has no such file.</returns>
    public string PathOf(string name) => name != null && _paths.TryGetValue(KeyOf(name), out string path) ? path : null;

    /// <summary>Reads a file.</summary>
    /// <param name="name">See <see cref="PathOf"/>.</param>
    /// <param name="maxBytes">A larger file is refused before it is read.</param>
    /// <returns>Its bytes.</returns>
    /// <exception cref="InvalidDataException">The file is missing or too large.</exception>
    public byte[] ReadBytes(string name, int maxBytes)
    {
        string path = PathOf(name) ?? throw new InvalidDataException($"{name} is missing");
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (stream.Length > maxBytes) throw new InvalidDataException($"{name} is larger than {maxBytes} bytes");
        byte[] bytes = new byte[stream.Length];
        for (int at = 0, n; at < bytes.Length; at += n)
            if ((n = stream.Read(bytes, at, bytes.Length - at)) == 0) throw new InvalidDataException($"{name} became shorter while it was read");
        return bytes;
    }

    /// <summary>Reads a text file in UTF-8, with or without a byte order mark.</summary>
    /// <param name="name">See <see cref="PathOf"/>.</param>
    /// <param name="maxBytes">A larger file is refused before it is read.</param>
    /// <returns>The text.</returns>
    /// <exception cref="InvalidDataException">The file is missing or too large.</exception>
    public string ReadText(string name, int maxBytes)
    {
        using var reader = new StreamReader(new MemoryStream(ReadBytes(name, maxBytes)), Encoding.UTF8);
        return reader.ReadToEnd();
    }

    /// <summary>Reads a JSON file with <see cref="JsonUtility"/>, which fills only the fields of your type and creates no other types. <b>The values are unchecked.</b></summary>
    /// <param name="name">See <see cref="PathOf"/>.</param>
    /// <param name="maxBytes">A larger file is refused before it is read.</param>
    /// <returns>The object, or <see langword="null"/> for an empty file.</returns>
    /// <exception cref="InvalidDataException">The file is missing, too large or nested too deeply.</exception>
    /// <exception cref="ArgumentException">The file is not JSON.</exception>
    public T ReadJson<T>(string name, int maxBytes)
    {
        string json = ReadText(name, maxBytes);
        bool inText = false;
        for (int i = 0, depth = 0; i < json.Length; i++)
        {
            char c = json[i];
            if (c == '"') inText = !inText;
            else if (inText && c == '\\') i++; // skips the character behind it, which may be a quotation mark
            else if (!inText && (c is '{' or '[') && ++depth > MaxNesting) throw new InvalidDataException($"{name} is nested more than {MaxNesting} levels deep");
            else if (!inText && (c is '}' or ']')) depth--;
        }
        return JsonUtility.FromJson<T>(json);
    }

    /// <summary>A number for everything in the mod, equal on two computers if all names and bytes are equal. Compare it when players join each other. <br/>
    /// It reads all files, so call it on a worker and keep the result. <i>It finds different versions between honest players; a changed game can send any text.</i></summary>
    /// <returns>SHA-256 as 64 lowercase hexadecimal digits.</returns>
    public string ComputeHash()
    {
        using SHA256 sha = SHA256.Create();
        byte[] buffer = new byte[1 << 16];
        foreach ((string name, string path) in _paths)
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            byte[] head = Encoding.UTF8.GetBytes($"{name}\n{stream.Length}\n"); // so that no byte can move from one file to the next unnoticed
            sha.TransformBlock(head, 0, head.Length, null, 0);
            for (int n; (n = stream.Read(buffer, 0, buffer.Length)) > 0;) sha.TransformBlock(buffer, 0, n, null, 0);
        }
        sha.TransformFinalBlock(buffer, 0, 0);
        return BitConverter.ToString(sha.Hash).Replace("-", "").ToLowerInvariant();
    }

    /// <summary>Tells whether a text may be an id.</summary>
    /// <param name="id">The text.</param>
    /// <returns><see langword="true"/> for 3 to 64 of the allowed characters.</returns>
    internal static bool IsId(string id) => id is { Length: >= 3 and <= 64 } && id.All(c => c is >= 'a' and <= 'z' or >= '0' and <= '9' or '.' or '_' or '-');

    /// <summary>Lists the files once. Later only names from this list are opened, so no path in a mod can lead out of its folder. <br/>
    /// <i>Links in the folder are followed. An archive can contain some: refuse them when you unpack it.</i></summary>
    private void FindFiles()
    {
        foreach (string path in Directory.EnumerateFiles(Folder, "*", SearchOption.AllDirectories))
        {
            string key = KeyOf(path.Substring(Folder.Length + 1));
            if (key[0] == '.' || key.Contains("/.") || Ignored.Contains(Path.GetFileName(key))) continue;
            if (!_paths.TryAdd(key, path)) throw new InvalidDataException($"two files are called {key}"); // possible on Linux
            if (_paths.Count > MaxFiles) throw new InvalidDataException($"more than {MaxFiles} files");
        }
    }

    /// <summary>Takes over the description after checking it.</summary>
    /// <param name="manifest">What the mod says, or <see langword="null"/> for an empty file.</param>
    /// <param name="apiVersion">The version that the game has.</param>
    /// <param name="oldestApi">The oldest version that still works.</param>
    private void Describe(Manifest manifest, int apiVersion, int oldestApi)
    {
        if (manifest == null || !IsId(manifest.id)) throw new InvalidDataException("the id needs 3 to 64 characters: a-z, 0-9, dot, _ and -");
        Id = manifest.id;
        string name = new string((manifest.name ?? "").Where(c => !char.IsControl(c)).Take(60).ToArray()).Trim();
        Name = name.Length > 0 ? name : Id;
        Version = ParseVersion(manifest.version);
        var requires = new Dictionary<string, Version>(StringComparer.Ordinal);
        foreach (Requirement other in manifest.requires ?? Array.Empty<Requirement>())
            if (!IsId(other.id) || !requires.TryAdd(other.id, ParseVersion(other.version))) throw new InvalidDataException("\"requires\" has an entry without a valid id, or one twice");
        Requires = requires;
        if (manifest.api > apiVersion) throw new InvalidDataException($"made for a newer version of the game (mod API {manifest.api}, this game has {apiVersion})");
        if (manifest.api < oldestApi) throw new InvalidDataException($"made for an older version of the game (mod API {manifest.api}, this game needs {oldestApi} or newer)");
    }

    /// <summary>Reads a version of two or three numbers. <see cref="System.Version"/> alone takes 1.2 for older than 1.2.0.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The version with three numbers.</returns>
    private static Version ParseVersion(string text)
    {
        if (!Version.TryParse(text, out Version v) || v.Revision >= 0) throw new InvalidDataException("a version needs the form 1.2.0");
        return new Version(v.Major, v.Minor, Math.Max(v.Build, 0));
    }

    /// <summary>The form in which names are compared, the same on every system.</summary>
    /// <param name="name">A name relative to the folder.</param>
    /// <returns>Lowercase, with <c>/</c>.</returns>
    private static string KeyOf(string name) => name.Replace('\\', '/').ToLowerInvariant();

    /// <summary>The content of <see cref="ManifestName"/>.</summary>
    [Serializable]
    private sealed class Manifest
    {
        /// <summary>See <see cref="Mod.Id"/>.</summary>
        public string id;

        /// <summary>See <see cref="Mod.Name"/>.</summary>
        public string name;

        /// <summary>See <see cref="Mod.Version"/>.</summary>
        public string version;

        /// <summary>The version of the game's mod format that the mod was made for.</summary>
        public int api;

        /// <summary>See <see cref="Mod.Requires"/>.</summary>
        public Requirement[] requires;
    }

    /// <summary>A mod that another one needs.</summary>
    [Serializable]
    private struct Requirement
    {
        /// <summary>Its id.</summary>
        public string id;

        /// <summary>Its lowest version.</summary>
        public string version;
    }
}

/// <summary>The mods of one start of the game.</summary>
public sealed class ModLoader
{
    /// <summary>Exists while mods are being loaded. Found at the start, it means that the game did not get through last time.</summary>
    private readonly string _marker;

    /// <summary>Every folder that was given, also broken mods and those that are off.</summary>
    public IReadOnlyList<Mod> All { get; }

    /// <summary>The mods to load: after the mods they require, otherwise by id, so that the order is the same on every computer. When two change the same thing, let the later one win.</summary>
    public IReadOnlyList<Mod> InOrder { get; }

    /// <summary>True if the last start ended while mods were loaded, false otherwise. Then no mod is loaded. Tell the player, and ask before a save with mods is opened without them.</summary>
    public bool IsSafeStart { get; }

    /// <summary>The id of the mod that was being loaded when the last start ended, or <see langword="null"/>. Offer to switch it off.</summary>
    public string Suspect { get; }

    /// <summary>Finds and checks the mods. Nothing of their content is read yet.</summary>
    /// <param name="folders">One folder per mod. If two have the same id, the first one counts.</param>
    /// <param name="apiVersion">The version of your mod format. Raise it with every change that modders must know about.</param>
    /// <param name="oldestApi">The oldest version whose mods still work.</param>
    /// <param name="off">The ids that the player has switched off.</param>
    /// <param name="marker">Path of a small file that the loader creates and deletes, outside the folders of the mods.</param>
    public ModLoader(IEnumerable<string> folders, int apiVersion, int oldestApi, ICollection<string> off, string marker)
    {
        _marker = marker;
        IsSafeStart = File.Exists(marker);
        if (IsSafeStart)
        {
            string id = File.ReadAllText(marker);
            Suspect = Mod.IsId(id) ? id : null;
        }
        All = folders.Select(f => new Mod(f, apiVersion, oldestApi)).ToList();
        var byId = new SortedDictionary<string, Mod>(StringComparer.Ordinal);
        foreach (Mod mod in All)
        {
            if (mod.Problem != null) continue;
            if (!byId.TryAdd(mod.Id, mod)) mod.Problem = $"another mod has the same id: {byId[mod.Id].Folder}";
            else if (off.Contains(mod.Id)) mod.Problem = "switched off";
            else if (IsSafeStart) mod.Problem = "not loaded, because the game did not start properly last time";
        }
        InOrder = Sort(byId);
    }

    /// <summary>Loads one mod. If that fails, the mod and all that require it are off, and the game goes on.</summary>
    /// <param name="mod">The next one of <see cref="InOrder"/>.</param>
    /// <param name="load">Reads the files of the mod and then hands the result to the game. <b>What it changed before an exception stays changed.</b></param>
    /// <returns><see langword="true"/> if the mod is in use.</returns>
    public bool TryLoad(Mod mod, Action<Mod> load)
    {
        if (mod.Problem != null) return false;
        try
        {
            File.WriteAllText(_marker, mod.Id);
            load(mod);
            return true;
        }
        catch (Exception e) // whatever a foreign file can cause in a reader
        {
            Debug.LogWarning($"Mod {mod.Id} is off: {e}");
            SwitchOff(mod, e.Message);
            return false;
        }
    }

    /// <summary>Marks a mod and all that require it as off, also for a fault that shows later. Taking its content out of the running game is up to you.</summary>
    /// <param name="mod">The mod.</param>
    /// <param name="problem">The reason, for the player.</param>
    public void SwitchOff(Mod mod, string problem)
    {
        if (mod.Problem != null) return;
        mod.Problem = problem;
        foreach (Mod other in InOrder)
            if (other.Requires.ContainsKey(mod.Id)) SwitchOff(other, $"requires {mod.Id}, which is off");
    }

    /// <summary>Tells that the game has started. Call it when the main menu is on the screen, also without mods.</summary>
    public void StartedWell() => File.Delete(_marker);

    /// <summary>Puts mods behind those that they require and takes out those whose requirements are not met.</summary>
    /// <param name="byId">All mods with a valid description, also those that are off.</param>
    /// <returns>The mods to load.</returns>
    private static List<Mod> Sort(SortedDictionary<string, Mod> byId)
    {
        var order = new List<Mod>();
        var waiting = byId.Values.Where(m => m.Problem == null).ToList();
        var placed = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < waiting.Count;)
        {
            Mod mod = waiting[i];
            mod.Problem = Unmet(mod, byId);
            if (mod.Problem == null && !mod.Requires.Keys.All(placed.Contains))
            {
                i++;
                continue;
            }
            waiting.RemoveAt(i);
            i = 0; // others may be waiting for this one
            if (mod.Problem != null) continue;
            placed.Add(mod.Id);
            order.Add(mod);
        }
        foreach (Mod mod in waiting) mod.Problem = "requires itself through other mods, or a mod that does: " + string.Join(", ", waiting.Select(m => m.Id));
        return order;
    }

    /// <summary>Looks for a requirement that is not met.</summary>
    /// <param name="mod">The mod.</param>
    /// <param name="byId">See <see cref="Sort"/>.</param>
    /// <returns>The first one in words, or <see langword="null"/>.</returns>
    private static string Unmet(Mod mod, SortedDictionary<string, Mod> byId)
    {
        foreach ((string id, Version version) in mod.Requires)
        {
            if (!byId.TryGetValue(id, out Mod other)) return $"requires {id}, which is not installed or broken";
            if (other.Version < version) return $"requires {id} {version}, installed is {other.Version}";
            if (other.Problem != null) return $"requires {id}, which is off";
        }
        return null;
    }
}
