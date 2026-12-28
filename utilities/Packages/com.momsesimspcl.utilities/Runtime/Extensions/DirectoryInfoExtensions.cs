using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="DirectoryInfo"/>.
    /// </summary>
    public static class DirectoryInfoExtensions
    {
        #region Fields
        /// <summary>
        /// Compares paths the way the file system does: case-sensitive on Linux, case-insensitive on Windows and macOS.
        /// </summary>
        private static readonly StringComparer pathComparer = RuntimeInformation.IsOSPlatform(OSPlatform.Linux) ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase;
        #endregion

        #region Methods
        /// <summary>
        /// Copies every file and folder in this directory into <paramref name="_TargetDirectory"/>, overwriting existing files. <br/>
        /// <i>A target inside the source is skipped, so <c>A</c> can be copied to <c>A/Backup</c>.</i> <br/>
        /// <i>Symbolic links and junctions to folders are not followed.</i>
        /// </summary>
        /// <param name="_SourceDirectory">The directory to copy from.</param>
        /// <param name="_TargetDirectory">The directory to copy to; created if missing.</param>
        /// <param name="_ExcludePaths">Files and folders to leave out, absolute or relative to <paramref name="_SourceDirectory"/>, with either separator.</param>
        /// <exception cref="ArgumentException">When source and target are the same directory.</exception>
        public static void DeepCopy(this DirectoryInfo _SourceDirectory, DirectoryInfo _TargetDirectory, params string[] _ExcludePaths)
        {
            var _source = Normalize(_SourceDirectory.FullName);
            var _target = Normalize(_TargetDirectory.FullName);

            if (pathComparer.Equals(_source, _target))
            {
                throw new ArgumentException($"Can't copy [{_source.Bold()}] onto itself.", nameof(_TargetDirectory));
            }

            var _excluded = new HashSet<string>(pathComparer) { _target };

            foreach (var _path in _ExcludePaths)
            {
                _excluded.Add(Normalize(Path.GetFullPath(Path.Combine(_source, _path))));
            }

            Copy(_SourceDirectory, _target, _excluded);
        }

        /// <summary>
        /// Copies <paramref name="_Source"/> into <paramref name="_Target"/>, recursively.
        /// </summary>
        /// <param name="_Source">The directory to copy from.</param>
        /// <param name="_Target">The full path to copy to.</param>
        /// <param name="_Excluded">The normalized full paths to leave out.</param>
        private static void Copy(DirectoryInfo _Source, string _Target, HashSet<string> _Excluded)
        {
            Directory.CreateDirectory(_Target);

            foreach (var _file in _Source.GetFiles())
            {
                if (!_Excluded.Contains(_file.FullName))
                {
                    _file.CopyTo(Path.Combine(_Target, _file.Name), true);
                }
            }

            foreach (var _directory in _Source.GetDirectories())
            {
                if ((_directory.Attributes & FileAttributes.ReparsePoint) == 0 && !_Excluded.Contains(Normalize(_directory.FullName)))
                {
                    Copy(_directory, Path.Combine(_Target, _directory.Name), _Excluded);
                }
            }
        }

        /// <summary>
        /// Removes trailing separators, so <c>A/</c> and <c>A</c> compare equal.
        /// </summary>
        /// <param name="_Path">A full path.</param>
        /// <returns>The path without trailing separators.</returns>
        private static string Normalize(string _Path)
        {
            return _Path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }
        #endregion
    }
}
