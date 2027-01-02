using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// One data mod: what it says about itself, its files, and whether it is in use. <see cref="ModLoader"/> creates it. <br/>
    /// A mod is a folder with a file <see cref="MANIFEST_NAME"/>: <br/>
    /// <c>{ "id": "ann.castles", "name": "Castles", "version": "1.2.0", "api": 3, "requires": [ { "id": "bob.stones", "version": "1.0.0" } ] }</c> <br/>
    /// <i>It makes no difference where the folder comes from, so folders of a store or a mod site work in the same way.</i>
    /// </summary>
    /// <remarks>
    /// Performance: allocates and reads the disk; for the start of the game and loading screens, not for hot paths. <see cref="PathOf"/> allocates too. What decides is the number and the size of the files.
    /// </remarks>
    public sealed class Mod
    {
        #region Constants
        /// <summary>
        /// Name of the file that describes a mod.
        /// </summary>
        public const string MANIFEST_NAME = "mod.json";
        /// <summary>
        /// A longer description is refused before it is read.
        /// </summary>
        private const int MAX_MANIFEST_BYTES = 64 << 10;
        /// <summary>
        /// A mod with more files is refused. It also ends the search in a folder that links to itself.
        /// </summary>
        private const int MAX_FILES = 20_000;
        /// <summary>
        /// Brackets inside brackets that a JSON file may have. <br/>
        /// <i><see cref="JsonUtility"/> has no limit of its own: a file of 12 KB with nothing but brackets ends the whole game, and no <c>catch</c> helps.</i>
        /// </summary>
        private const int MAX_NESTING = 32;
        #endregion

        #region Fields
        /// <summary>
        /// Files that systems put into folders. They would make the same mod look different on two computers.
        /// </summary>
        private static readonly string[] ignored = { "thumbs.db", "desktop.ini" };
        /// <summary>
        /// The path on the disk by the name in <see cref="Files"/>.
        /// </summary>
        private readonly SortedDictionary<string, string> paths = new(StringComparer.Ordinal);
        #endregion

        #region Properties
        /// <summary>
        /// The folder of the mod.
        /// </summary>
        public string Folder { get; }
        /// <summary>
        /// Lowercase letters, digits, <c>.</c>, <c>_</c> and <c>-</c>; the name of the folder if the description cannot be read. <br/>
        /// <i>Name the sections in a save after it.</i>
        /// </summary>
        public string Id { get; private set; }
        /// <summary>
        /// The name for players. <br/>
        /// <i>Foreign text: show it with rich text off.</i>
        /// </summary>
        public string Name { get; private set; }
        /// <summary>
        /// The version, always with three numbers; <c>null</c> if the description cannot be read.
        /// </summary>
        public Version Version { get; private set; }
        /// <summary>
        /// Mods that must be loaded before this one, with their lowest version.
        /// </summary>
        public IReadOnlyDictionary<string, Version> Requires { get; private set; } = new Dictionary<string, Version>();
        /// <summary>
        /// Why the mod is off, or <c>null</c> while it is in use.
        /// </summary>
        public string Problem { get; internal set; }
        /// <summary>
        /// All files as lowercase names with <c>/</c>, sorted. Names that begin with a dot are left out.
        /// </summary>
        public IReadOnlyCollection<string> Files => this.paths.Keys;
        #endregion

        #region Constructors
        /// <summary>
        /// Reads the description and the list of files. Faults end up in <see cref="Problem"/>.
        /// </summary>
        /// <param name="_Folder">The folder of the mod.</param>
        /// <param name="_ApiVersion">See <see cref="ModLoader(IEnumerable{string}, int, int, ICollection{string}, string)"/>.</param>
        /// <param name="_OldestApi">See <see cref="ModLoader(IEnumerable{string}, int, int, ICollection{string}, string)"/>.</param>
        internal Mod(string _Folder, int _ApiVersion, int _OldestApi)
        {
            this.Folder = Path.GetFullPath(_Folder).TrimEnd(Path.DirectorySeparatorChar);
            this.Id = this.Name = Path.GetFileName(this.Folder);

            try
            {
                this.FindFiles();
                this.Describe(this.ReadJson<Manifest>(MANIFEST_NAME, MAX_MANIFEST_BYTES), _ApiVersion, _OldestApi);
            }
            catch (Exception _exception) when (_exception is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException) // The last one: no JSON.
            {
                this.Problem = _exception.Message;
            }
        }
        #endregion

        #region Methods
        /// <summary>
        /// Where a file lies, for functions that want a path, such as <c>AssetBundle.LoadFromFileAsync</c>.
        /// </summary>
        /// <param name="_Name">The name as in <see cref="Files"/>; capital letters and <c>\</c> are accepted. It may come from a file of the mod: only files of this mod are ever found.</param>
        /// <returns>The path, or <c>null</c> if the mod has no such file.</returns>
        public string PathOf(string _Name)
        {
            return _Name != null && this.paths.TryGetValue(KeyOf(_Name), out var _path) ? _path : null;
        }

        /// <summary>
        /// Reads a file.
        /// </summary>
        /// <param name="_Name">See <see cref="PathOf"/>.</param>
        /// <param name="_MaxBytes">A larger file is refused before it is read.</param>
        /// <returns>Its bytes.</returns>
        /// <exception cref="InvalidDataException">The file is missing or too large.</exception>
        public byte[] ReadBytes(string _Name, int _MaxBytes)
        {
            var _path = this.PathOf(_Name) ?? throw new InvalidDataException($"{_Name} is missing");
            using var _stream = new FileStream(_path, FileMode.Open, FileAccess.Read, FileShare.Read);

            if (_stream.Length > _MaxBytes)
            {
                throw new InvalidDataException($"{_Name} is larger than {_MaxBytes} bytes");
            }

            var _bytes = new byte[_stream.Length];

            for (int _at = 0, _count; _at < _bytes.Length; _at += _count)
            {
                if ((_count = _stream.Read(_bytes, _at, _bytes.Length - _at)) == 0)
                {
                    throw new InvalidDataException($"{_Name} became shorter while it was read");
                }
            }

            return _bytes;
        }

        /// <summary>
        /// Reads a text file in UTF-8, with or without a byte order mark.
        /// </summary>
        /// <param name="_Name">See <see cref="PathOf"/>.</param>
        /// <param name="_MaxBytes">A larger file is refused before it is read.</param>
        /// <returns>The text.</returns>
        /// <exception cref="InvalidDataException">The file is missing or too large.</exception>
        public string ReadText(string _Name, int _MaxBytes)
        {
            using var _reader = new StreamReader(new MemoryStream(this.ReadBytes(_Name, _MaxBytes)), Encoding.UTF8);
            return _reader.ReadToEnd();
        }

        /// <summary>
        /// Reads a JSON file with <see cref="JsonUtility"/>, which fills only the fields of your type and creates no other types. <br/>
        /// <b>The values are unchecked.</b>
        /// </summary>
        /// <param name="_Name">See <see cref="PathOf"/>.</param>
        /// <param name="_MaxBytes">A larger file is refused before it is read.</param>
        /// <typeparam name="T">The type to fill.</typeparam>
        /// <returns>The object, or <c>null</c> for an empty file.</returns>
        /// <exception cref="InvalidDataException">The file is missing, too large or nested too deeply.</exception>
        /// <exception cref="ArgumentException">The file is not JSON.</exception>
        public T ReadJson<T>(string _Name, int _MaxBytes)
        {
            var _json = this.ReadText(_Name, _MaxBytes);
            var _inText = false;
            var _depth = 0;

            for (var _i = 0; _i < _json.Length; _i++)
            {
                var _char = _json[_i];

                if (_char == '"')
                {
                    _inText = !_inText;
                }
                else if (_inText)
                {
                    if (_char == '\\')
                    {
                        _i++; // Skips the character behind it, which may be a quotation mark.
                    }
                }
                else if (_char is '{' or '[')
                {
                    if (++_depth > MAX_NESTING)
                    {
                        throw new InvalidDataException($"{_Name} is nested more than {MAX_NESTING} levels deep");
                    }
                }
                else if (_char is '}' or ']')
                {
                    _depth--;
                }
            }

            return JsonUtility.FromJson<T>(_json);
        }

        /// <summary>
        /// A number for everything in the mod, equal on two computers if all names and bytes are equal. Compare it when players join each other. <br/>
        /// <i>It finds different versions between honest players; a changed game can send any text.</i>
        /// </summary>
        /// <remarks>
        /// Performance: reads every file of the mod, so call it on a worker thread and keep the result.
        /// </remarks>
        /// <returns>SHA-256 as 64 lowercase hexadecimal digits.</returns>
        public string ComputeHash()
        {
            using var _sha = SHA256.Create();
            var _buffer = new byte[1 << 16];

            foreach (var (_name, _path) in this.paths)
            {
                using var _stream = new FileStream(_path, FileMode.Open, FileAccess.Read, FileShare.Read);
                var _head = Encoding.UTF8.GetBytes($"{_name}\n{_stream.Length}\n"); // So that no byte can move from one file to the next unnoticed.
                _sha.TransformBlock(_head, 0, _head.Length, null, 0);

                for (int _count; (_count = _stream.Read(_buffer, 0, _buffer.Length)) > 0;)
                {
                    _sha.TransformBlock(_buffer, 0, _count, null, 0);
                }
            }

            _sha.TransformFinalBlock(_buffer, 0, 0);
            return BitConverter.ToString(_sha.Hash).Replace("-", "").ToLowerInvariant();
        }

        /// <summary>
        /// Tells whether a text may be an id.
        /// </summary>
        /// <param name="_Id">The text.</param>
        /// <returns>True for 3 to 64 of the allowed characters, false otherwise.</returns>
        internal static bool IsId(string _Id)
        {
            return _Id is { Length: >= 3 and <= 64 } && _Id.All(static _Char => _Char is >= 'a' and <= 'z' or >= '0' and <= '9' or '.' or '_' or '-');
        }

        /// <summary>
        /// Lists the files once. Later only names from this list are opened, so no path in a mod can lead out of its folder. <br/>
        /// <i>Links in the folder are followed. An archive can contain some: refuse them when you unpack it.</i>
        /// </summary>
        /// <exception cref="InvalidDataException">There are too many files, or two with the same name.</exception>
        private void FindFiles()
        {
            foreach (var _path in Directory.EnumerateFiles(this.Folder, "*", SearchOption.AllDirectories))
            {
                var _key = KeyOf(_path.Substring(this.Folder.Length + 1));

                if (_key[0] == '.' || _key.Contains("/.") || ignored.Contains(Path.GetFileName(_key)))
                {
                    continue;
                }

                if (!this.paths.TryAdd(_key, _path))
                {
                    throw new InvalidDataException($"two files are called {_key}"); // Possible on Linux.
                }

                if (this.paths.Count > MAX_FILES)
                {
                    throw new InvalidDataException($"more than {MAX_FILES} files");
                }
            }
        }

        /// <summary>
        /// Takes over the description after checking it.
        /// </summary>
        /// <param name="_Manifest">What the mod says, or <c>null</c> for an empty file.</param>
        /// <param name="_ApiVersion">The version that the game has.</param>
        /// <param name="_OldestApi">The oldest version that still works.</param>
        /// <exception cref="InvalidDataException">Something in the description is not allowed, or the mod does not fit the game.</exception>
        private void Describe(Manifest _Manifest, int _ApiVersion, int _OldestApi)
        {
            if (_Manifest == null || !IsId(_Manifest.id))
            {
                throw new InvalidDataException("the id needs 3 to 64 characters: a-z, 0-9, dot, _ and -");
            }

            this.Id = _Manifest.id;
            var _name = new string((_Manifest.name ?? "").Where(static _Char => !char.IsControl(_Char)).Take(60).ToArray()).Trim();
            this.Name = _name.Length > 0 ? _name : this.Id;
            this.Version = ParseVersion(_Manifest.version);
            var _requires = new Dictionary<string, Version>(StringComparer.Ordinal);

            foreach (var _other in _Manifest.requires ?? Array.Empty<Requirement>())
            {
                if (!IsId(_other.id) || !_requires.TryAdd(_other.id, ParseVersion(_other.version)))
                {
                    throw new InvalidDataException("\"requires\" has an entry without a valid id, or one twice");
                }
            }

            this.Requires = _requires;

            if (_Manifest.api > _ApiVersion)
            {
                throw new InvalidDataException($"made for a newer version of the game (mod API {_Manifest.api}, this game has {_ApiVersion})");
            }

            if (_Manifest.api < _OldestApi)
            {
                throw new InvalidDataException($"made for an older version of the game (mod API {_Manifest.api}, this game needs {_OldestApi} or newer)");
            }
        }

        /// <summary>
        /// Reads a version of two or three numbers. <see cref="System.Version"/> alone takes 1.2 for older than 1.2.0.
        /// </summary>
        /// <param name="_Text">The text.</param>
        /// <returns>The version with three numbers.</returns>
        /// <exception cref="InvalidDataException">The text has another form.</exception>
        private static Version ParseVersion(string _Text)
        {
            if (!Version.TryParse(_Text, out var _version) || _version.Revision >= 0)
            {
                throw new InvalidDataException("a version needs the form 1.2.0");
            }

            return new Version(_version.Major, _version.Minor, Math.Max(_version.Build, 0));
        }

        /// <summary>
        /// The form in which names are compared, the same on every system.
        /// </summary>
        /// <param name="_Name">A name relative to the folder.</param>
        /// <returns>Lowercase, with <c>/</c>.</returns>
        private static string KeyOf(string _Name)
        {
            return _Name.Replace('\\', '/').ToLowerInvariant();
        }
        #endregion

        #region Types
        /// <summary>
        /// The content of <see cref="MANIFEST_NAME"/>.
        /// </summary>
        [Serializable]
        private sealed class Manifest
        {
            /// <summary>
            /// See <see cref="Mod.Id"/>.
            /// </summary>
            public string id;
            /// <summary>
            /// See <see cref="Mod.Name"/>.
            /// </summary>
            public string name;
            /// <summary>
            /// See <see cref="Mod.Version"/>.
            /// </summary>
            public string version;
            /// <summary>
            /// The version of the game's mod format that the mod was made for.
            /// </summary>
            public int api;
            /// <summary>
            /// See <see cref="Mod.Requires"/>.
            /// </summary>
            public Requirement[] requires;
        }

        /// <summary>
        /// A mod that another one needs.
        /// </summary>
        [Serializable]
        private struct Requirement
        {
            /// <summary>
            /// Its id.
            /// </summary>
            public string id;
            /// <summary>
            /// Its lowest version.
            /// </summary>
            public string version;
        }
        #endregion
    }

    /// <summary>
    /// Finds data mods, checks them, puts them into an order, and keeps the game running when one is broken. <br/>
    /// <i>Only data: nothing in here runs code of a mod. What a file means, and whether its values are allowed, is checked by your own reader.</i>
    /// </summary>
    /// <remarks>
    /// Performance: allocates and reads the disk; once at the start of the game, not for hot paths. What decides is the number of mods and files.
    /// </remarks>
    /// <example>
    /// <code>
    /// string root = Path.Combine(Application.persistentDataPath, "mods");
    /// string marker = Path.Combine(Application.persistentDataPath, "mods-loading.txt");
    /// Directory.CreateDirectory(root);
    /// var mods = new ModLoader(Directory.GetDirectories(root), 3, 2, settings.ModsOff, marker);   // mod API 3, mods for 2 still work
    /// foreach (Mod mod in mods.InOrder) mods.TryLoad(mod, LoadContent);                           // may wait a frame between two mods
    /// // ... the main menu is on the screen:
    /// mods.StartedWell();
    /// foreach (Mod mod in mods.All) if (mod.Problem != null) ...                                  // show it in the list of mods
    ///
    /// void LoadContent(Mod mod)                                                                   // may throw: then this mod is off
    /// {
    ///     var read = new List&lt;Level&gt;();
    ///     foreach (string file in mod.Files)
    ///         if (file.StartsWith("levels/", StringComparison.Ordinal)) read.Add(mod.ReadJson&lt;Level&gt;(file, 1 &lt;&lt; 20));
    ///     foreach (Level level in read) level.Check();                                            // your limits: sizes, counts, ids, no NaN
    ///     levels.AddRange(read);                                                                  // first read everything, then change the game
    /// }
    /// </code>
    /// </example>
    public sealed class ModLoader
    {
        #region Fields
        /// <summary>
        /// Exists while mods are being loaded. Found at the start, it means that the game did not get through last time.
        /// </summary>
        private readonly string marker;
        #endregion

        #region Properties
        /// <summary>
        /// Every folder that was given, also broken mods and those that are off.
        /// </summary>
        public IReadOnlyList<Mod> All { get; }
        /// <summary>
        /// The mods to load: after the mods they require, otherwise by id, so that the order is the same on every computer. <br/>
        /// <i>When two change the same thing, let the later one win.</i>
        /// </summary>
        public IReadOnlyList<Mod> InOrder { get; }
        /// <summary>
        /// True if the last start ended while mods were loaded, false otherwise. Then no mod is loaded. <br/>
        /// <i>Tell the player, and ask before a save with mods is opened without them.</i>
        /// </summary>
        public bool IsSafeStart { get; }
        /// <summary>
        /// The id of the mod that was being loaded when the last start ended, or <c>null</c>. Offer to switch it off.
        /// </summary>
        public string Suspect { get; }
        #endregion

        #region Constructors
        /// <summary>
        /// Finds and checks the mods. Nothing of their content is read yet.
        /// </summary>
        /// <param name="_Folders">One folder per mod. If two have the same id, the first one counts.</param>
        /// <param name="_ApiVersion">The version of your mod format. Raise it with every change that modders must know about.</param>
        /// <param name="_OldestApi">The oldest version whose mods still work.</param>
        /// <param name="_Off">The ids that the player has switched off.</param>
        /// <param name="_Marker">Path of a small file that the loader creates and deletes, outside the folders of the mods.</param>
        public ModLoader(IEnumerable<string> _Folders, int _ApiVersion, int _OldestApi, ICollection<string> _Off, string _Marker)
        {
            this.marker = _Marker;
            this.IsSafeStart = File.Exists(_Marker);

            if (this.IsSafeStart)
            {
                var _id = File.ReadAllText(_Marker);
                this.Suspect = Mod.IsId(_id) ? _id : null;
            }

            this.All = _Folders.Select(_Folder => new Mod(_Folder, _ApiVersion, _OldestApi)).ToList();
            var _byId = new SortedDictionary<string, Mod>(StringComparer.Ordinal);

            foreach (var _mod in this.All)
            {
                if (_mod.Problem != null)
                {
                    continue;
                }

                if (!_byId.TryAdd(_mod.Id, _mod))
                {
                    _mod.Problem = $"another mod has the same id: {_byId[_mod.Id].Folder}";
                }
                else if (_Off.Contains(_mod.Id))
                {
                    _mod.Problem = "switched off";
                }
                else if (this.IsSafeStart)
                {
                    _mod.Problem = "not loaded, because the game did not start properly last time";
                }
            }

            this.InOrder = Sort(_byId);
        }
        #endregion

        #region Methods
        /// <summary>
        /// Loads one mod. If that fails, the mod and all that require it are off, and the game goes on.
        /// </summary>
        /// <param name="_Mod">The next one of <see cref="InOrder"/>.</param>
        /// <param name="_Load">Reads the files of the mod and then hands the result to the game. <b>What it changed before an exception stays changed.</b></param>
        /// <returns>True if the mod is in use, false otherwise.</returns>
        public bool TryLoad(Mod _Mod, Action<Mod> _Load)
        {
            if (_Mod.Problem != null)
            {
                return false;
            }

            try
            {
                File.WriteAllText(this.marker, _Mod.Id);
                _Load(_Mod);
                return true;
            }
            catch (Exception _exception) // Whatever a foreign file can cause in a reader.
            {
                Debug.LogWarning($"Mod {_Mod.Id} is off: {_exception}");
                this.SwitchOff(_Mod, _exception.Message);
                return false;
            }
        }

        /// <summary>
        /// Marks a mod and all that require it as off, also for a fault that shows later. <br/>
        /// <i>Taking its content out of the running game is up to you.</i>
        /// </summary>
        /// <param name="_Mod">The mod.</param>
        /// <param name="_Problem">The reason, for the player.</param>
        public void SwitchOff(Mod _Mod, string _Problem)
        {
            if (_Mod.Problem != null)
            {
                return;
            }

            _Mod.Problem = _Problem;

            foreach (var _other in this.InOrder)
            {
                if (_other.Requires.ContainsKey(_Mod.Id))
                {
                    this.SwitchOff(_other, $"requires {_Mod.Id}, which is off");
                }
            }
        }

        /// <summary>
        /// Tells that the game has started. Call it when the main menu is on the screen, also without mods.
        /// </summary>
        public void StartedWell()
        {
            File.Delete(this.marker);
        }

        /// <summary>
        /// Puts mods behind those that they require and takes out those whose requirements are not met.
        /// </summary>
        /// <param name="_ById">All mods with a valid description, also those that are off.</param>
        /// <returns>The mods to load.</returns>
        private static List<Mod> Sort(SortedDictionary<string, Mod> _ById)
        {
            var _order = new List<Mod>();
            var _waiting = _ById.Values.Where(static _Mod => _Mod.Problem == null).ToList();
            var _placed = new HashSet<string>(StringComparer.Ordinal);

            for (var _i = 0; _i < _waiting.Count;)
            {
                var _mod = _waiting[_i];
                _mod.Problem = Unmet(_mod, _ById);

                if (_mod.Problem == null && !_mod.Requires.Keys.All(_placed.Contains))
                {
                    _i++;
                    continue;
                }

                _waiting.RemoveAt(_i);
                _i = 0; // Others may be waiting for this one.

                if (_mod.Problem != null)
                {
                    continue;
                }

                _placed.Add(_mod.Id);
                _order.Add(_mod);
            }

            foreach (var _mod in _waiting)
            {
                _mod.Problem = "requires itself through other mods, or a mod that does: " + string.Join(", ", _waiting.Select(static _Other => _Other.Id));
            }

            return _order;
        }

        /// <summary>
        /// Looks for a requirement that is not met.
        /// </summary>
        /// <param name="_Mod">The mod.</param>
        /// <param name="_ById">See <see cref="Sort"/>.</param>
        /// <returns>The first one in words, or <c>null</c>.</returns>
        private static string Unmet(Mod _Mod, SortedDictionary<string, Mod> _ById)
        {
            foreach (var (_id, _version) in _Mod.Requires)
            {
                if (!_ById.TryGetValue(_id, out var _other))
                {
                    return $"requires {_id}, which is not installed or broken";
                }

                if (_other.Version < _version)
                {
                    return $"requires {_id} {_version}, installed is {_other.Version}";
                }

                if (_other.Problem != null)
                {
                    return $"requires {_id}, which is off";
                }
            }

            return null;
        }
        #endregion
    }
}
