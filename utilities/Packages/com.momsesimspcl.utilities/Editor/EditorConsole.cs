#nullable enable
using System;
using System.Reflection;

namespace MomSesImSpcl.Utilities.Editor
{
    /// <summary>
    /// Helpers for the Unity Console window.
    /// </summary>
    public static class EditorConsole
    {
        #region Fields
        /// <summary>
        /// <c>UnityEditor.LogEntries.Clear</c>, internal to Unity; <c>null</c> if a Unity version no longer has it.
        /// </summary>
        private static readonly MethodInfo? clear = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.LogEntries")?.GetMethod("Clear", BindingFlags.Static | BindingFlags.Public);
        #endregion

        #region Methods
        /// <summary>
        /// Clears the Console window, like its Clear button. <br/>
        /// <i>Uses Unity's internal <c>UnityEditor.LogEntries.Clear</c>, as there is no public API.</i>
        /// </summary>
        /// <exception cref="InvalidOperationException">When this Unity version has no <c>UnityEditor.LogEntries.Clear</c>.</exception>
        public static void Clear()
        {
            if (clear is null)
            {
                throw new InvalidOperationException("UnityEditor.LogEntries.Clear wasn't found in this Unity version.");
            }

            clear.Invoke(null, null);
        }
        #endregion
    }
}
