#if !UNITY_WEBGL
#nullable enable
using System;
using System.IO;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Writes Unity's log messages to a file of your own, optionally without some <see cref="LogType"/>s. <br/>
    /// <i>Unity already writes every message to <see cref="Application.consoleLogPath"/>; use this for a separate, filtered file.</i> <br/>
    /// <b>Each message is written and flushed synchronously on the thread that logged it, so keep it off for heavy logging.</b>
    /// </summary>
    public static class UnityLogger
    {
        #region Constants
        /// <summary>
        /// The line after each entry.
        /// </summary>
        private const string SEPARATOR = "----------------------------------------------------------------------------";
        #endregion

        #region Fields
        /// <summary>
        /// Guards <see cref="writer"/>; messages can arrive on any thread.
        /// </summary>
        private static readonly object gate = new();
        /// <summary>
        /// The open log file; <c>null</c> while stopped.
        /// </summary>
        private static StreamWriter? writer;
        /// <summary>
        /// Bit <c>1 &lt;&lt; (int)LogType</c> is set for each excluded <see cref="LogType"/>.
        /// </summary>
        private static int excludedMask;
        #endregion

        #region Properties
        /// <summary>
        /// The path of the file being written; <c>null</c> while stopped.
        /// </summary>
        public static string? FilePath { get; private set; }

        /// <summary>
        /// True while messages are written to <see cref="FilePath"/>, false otherwise.
        /// </summary>
        public static bool IsRunning => FilePath is not null;
        #endregion

        #region Methods
        /// <summary>
        /// Starts writing to <c>Log.txt</c> in <see cref="Application.persistentDataPath"/>, the folder every platform can write to. <br/>
        /// <i>Call it from a <c>[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]</c> method to catch the earliest messages.</i>
        /// </summary>
        /// <param name="_Excluded">The <see cref="LogType"/>s not to write.</param>
        public static void Start(params LogType[] _Excluded)
        {
            Start(Path.Combine(Application.persistentDataPath, "Log.txt"), _Excluded);
        }

        /// <summary>
        /// Starts writing to <c>_FilePath</c>, replacing its content. Stops a previous run first.
        /// </summary>
        /// <param name="_FilePath">The file to write; its folder must exist.</param>
        /// <param name="_Excluded">The <see cref="LogType"/>s not to write.</param>
        /// <exception cref="IOException">When the file can't be opened; nothing is subscribed then.</exception>
        public static void Start(string _FilePath, params LogType[] _Excluded)
        {
            Stop();

            var _mask = 0;

            foreach (var _logType in _Excluded)
            {
                _mask |= 1 << (int)_logType;
            }

            var _stream = new FileStream(_FilePath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);

            lock (gate)
            {
                writer = new StreamWriter(_stream);
                excludedMask = _mask;
                FilePath = _FilePath;
            }

            Application.logMessageReceivedThreaded += OnLogMessageReceived;
            Application.quitting += Stop;
        }

        /// <summary>
        /// Stops writing and closes the file. Does nothing while stopped. <br/>
        /// <i>Called on <see cref="Application.quitting"/>, which in the editor is also raised when Play Mode exits, so a run never carries over into the next Play.</i>
        /// </summary>
        public static void Stop()
        {
            Application.logMessageReceivedThreaded -= OnLogMessageReceived;
            Application.quitting -= Stop;

            lock (gate)
            {
                writer?.Dispose();
                writer = null;
                FilePath = null;
            }
        }

        /// <summary>
        /// Writes one message, unless its <see cref="LogType"/> is excluded. <br/>
        /// <i>If writing fails, the logger stops before reporting the error, so the report can't fail again and again.</i>
        /// </summary>
        /// <param name="_Condition">The message.</param>
        /// <param name="_StackTrace">The stack trace.</param>
        /// <param name="_LogType">The <see cref="LogType"/>.</param>
        private static void OnLogMessageReceived(string _Condition, string _StackTrace, LogType _LogType)
        {
            if ((excludedMask & 1 << (int)_LogType) != 0)
            {
                return;
            }

            Exception? _failure = null;

            lock (gate)
            {
                if (writer is null)
                {
                    return;
                }

                try
                {
                    writer.Write(_LogType.GetName());
                    writer.Write(Environment.NewLine);
                    writer.Write(_Condition);
                    writer.Write(Environment.NewLine);
                    writer.Write(_StackTrace);
                    writer.Write(SEPARATOR);
                    writer.Write(Environment.NewLine);
                    writer.Flush();
                }
                catch (Exception _exception)
                {
                    _failure = _exception;
                }
            }

            if (_failure is not null)
            {
                Stop();
                Debug.LogException(_failure);
            }
        }
        #endregion
    }
}
#endif
