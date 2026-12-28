#nullable enable
using System;
using UnityEngine;
#if !UNITY_EDITOR
using UnityEngine.PlayerLoop;
#endif

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Raises <see cref="ScreenSizeChanged"/> when <see cref="Screen.width"/> or <see cref="Screen.height"/> changes, e.g. for <see cref="Letterbox"/>. <br/>
    /// <i>Starts checking once per frame, one comparison, when the first handler subscribes. In the editor it checks on <see cref="UnityEditor.EditorApplication.update"/>, also in Edit Mode; in players before <see cref="PreLateUpdate"/>'s systems end.</i> <br/>
    /// <b>Subscribers are cleared when Play Mode starts, also without a domain reload: subscribe in <c>OnEnable</c>, unsubscribe in <c>OnDisable</c>.</b>
    /// </summary>
    public static class CameraHelper
    {
        #region Fields
        /// <summary>
        /// The handlers of <see cref="ScreenSizeChanged"/>.
        /// </summary>
        private static Action? screenSizeChanged;
        /// <summary>
        /// The screen size at the last check.
        /// </summary>
        private static Vector2Int screenSize;
        /// <summary>
        /// Whether the per-frame check runs.
        /// </summary>
        private static bool installed;
        #endregion

        #region Events
        /// <summary>
        /// Raised once per change of the screen size, after the change.
        /// </summary>
        public static event Action ScreenSizeChanged
        {
            add
            {
                Install();
                screenSizeChanged += value;
            }
            remove => screenSizeChanged -= value;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Starts the per-frame check.
        /// </summary>
        private static void Install()
        {
            if (installed)
            {
                return;
            }

            installed = true;
            screenSize = new Vector2Int(Screen.width, Screen.height);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.update += Check;
#else
            PlayerLoopHelper.TryAdd(typeof(PreLateUpdate), typeof(CameraHelper), Check);
#endif
        }

        /// <summary>
        /// Raises <see cref="ScreenSizeChanged"/> if the screen size changed since the last check.
        /// </summary>
        private static void Check()
        {
            Check(new Vector2Int(Screen.width, Screen.height));
        }

        /// <summary>
        /// Raises <see cref="ScreenSizeChanged"/> if <c>_ScreenSize</c> differs from the last checked size.
        /// </summary>
        /// <param name="_ScreenSize">The current screen size in pixels.</param>
        internal static void Check(Vector2Int _ScreenSize)
        {
            if (_ScreenSize == screenSize)
            {
                return;
            }

            screenSize = _ScreenSize;
            screenSizeChanged?.Invoke();
        }

        /// <summary>
        /// Clears the subscribers when Play Mode starts, so a handler that never unsubscribed doesn't survive into the next session.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSubscribers()
        {
            screenSizeChanged = null;
        }
        #endregion
    }
}
