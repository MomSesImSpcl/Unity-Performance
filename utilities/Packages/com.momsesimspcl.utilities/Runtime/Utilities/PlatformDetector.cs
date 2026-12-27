using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Tells the platform and device family the game runs on, from <see cref="Application.platform"/> at runtime. <br/>
    /// <i>In the editor the result is always <see cref="Platform.Editor"/>, whatever the active build target.</i>
    /// </summary>
    public static class PlatformDetector
    {
        #region Enums
        /// <summary>
        /// The platforms <see cref="GetCurrentPlatform"/> can tell apart.
        /// </summary>
        public enum Platform
        {
            /// <summary>
            /// A platform not listed here, e.g. visionOS or embedded Linux.
            /// </summary>
            Unknown,
            /// <summary>
            /// The Unity Editor, on any operating system.
            /// </summary>
            Editor,
            /// <summary>
            /// A Windows player, including Universal Windows Platform.
            /// </summary>
            Windows,
            /// <summary>
            /// A macOS player.
            /// </summary>
            MacOS,
            /// <summary>
            /// A Linux player.
            /// </summary>
            Linux,
            /// <summary>
            /// A Dedicated Server build on Windows, macOS or Linux.
            /// </summary>
            Server,
            /// <summary>
            /// An Android player.
            /// </summary>
            Android,
            /// <summary>
            /// An iOS player.
            /// </summary>
            IOS,
            /// <summary>
            /// A Web (WebGL) player, in any browser.
            /// </summary>
            Browser,
            /// <summary>
            /// A tvOS player.
            /// </summary>
            TVOS,
            /// <summary>
            /// PlayStation 4 or 5.
            /// </summary>
            PlayStation,
            /// <summary>
            /// Xbox One or Xbox Series through the GDK.
            /// </summary>
            Xbox,
            /// <summary>
            /// Nintendo Switch or Switch 2.
            /// </summary>
            Switch
        }

        /// <summary>
        /// Groups the <see cref="Platform"/>s by the kind of device.
        /// </summary>
        public enum DeviceFamily
        {
            /// <summary>
            /// <see cref="Platform.Unknown"/> and <see cref="Platform.Server"/>.
            /// </summary>
            Unknown,
            /// <summary>
            /// <see cref="Platform.Editor"/>, <see cref="Platform.Windows"/>, <see cref="Platform.MacOS"/>, <see cref="Platform.Linux"/>, and <see cref="Platform.Browser"/> on a desktop browser.
            /// </summary>
            Desktop,
            /// <summary>
            /// <see cref="Platform.Android"/>, <see cref="Platform.IOS"/>, and <see cref="Platform.Browser"/> on a mobile browser.
            /// </summary>
            Mobile,
            /// <summary>
            /// <see cref="Platform.TVOS"/>, <see cref="Platform.PlayStation"/> and <see cref="Platform.Xbox"/>.
            /// </summary>
            Console,
            /// <summary>
            /// <see cref="Platform.Switch"/>.
            /// </summary>
            Handheld
        }
        #endregion

        #region Methods
        /// <summary>
        /// Returns the <see cref="Platform"/> the game runs on.
        /// </summary>
        /// <returns>The current <see cref="Platform"/>; <see cref="Platform.Editor"/> in the editor.</returns>
        public static Platform GetCurrentPlatform()
        {
            if (Application.isEditor)
            {
                return Platform.Editor;
            }

            return Application.platform switch
            {
                RuntimePlatform.WindowsPlayer or RuntimePlatform.WSAPlayerX86 or RuntimePlatform.WSAPlayerX64 or RuntimePlatform.WSAPlayerARM => Platform.Windows,
                RuntimePlatform.OSXPlayer => Platform.MacOS,
                RuntimePlatform.LinuxPlayer => Platform.Linux,
                RuntimePlatform.WindowsServer or RuntimePlatform.OSXServer or RuntimePlatform.LinuxServer => Platform.Server,
                RuntimePlatform.Android => Platform.Android,
                RuntimePlatform.IPhonePlayer => Platform.IOS,
                RuntimePlatform.WebGLPlayer => Platform.Browser,
                RuntimePlatform.tvOS => Platform.TVOS,
                RuntimePlatform.PS4 or RuntimePlatform.PS5 => Platform.PlayStation,
                RuntimePlatform.GameCoreXboxOne or RuntimePlatform.GameCoreXboxSeries => Platform.Xbox,
                RuntimePlatform.Switch or RuntimePlatform.Switch2 => Platform.Switch,
                _ => Platform.Unknown
            };
        }

        /// <summary>
        /// Returns the <see cref="DeviceFamily"/> of the current <see cref="Platform"/>. <br/>
        /// <i>For <see cref="Platform.Browser"/> it uses <see cref="Application.isMobilePlatform"/>, which tells mobile from desktop browsers.</i>
        /// </summary>
        /// <returns>The current <see cref="DeviceFamily"/>.</returns>
        public static DeviceFamily GetCurrentDeviceFamily()
        {
            return GetCurrentPlatform() switch
            {
                Platform.Editor or Platform.Windows or Platform.MacOS or Platform.Linux => DeviceFamily.Desktop,
                Platform.Browser => Application.isMobilePlatform ? DeviceFamily.Mobile : DeviceFamily.Desktop,
                Platform.Android or Platform.IOS => DeviceFamily.Mobile,
                Platform.TVOS or Platform.PlayStation or Platform.Xbox => DeviceFamily.Console,
                Platform.Switch => DeviceFamily.Handheld,
                _ => DeviceFamily.Unknown
            };
        }
        #endregion
    }
}
