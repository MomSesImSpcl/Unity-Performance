using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MomSesImSpcl.Utilities.Editor
{
    /// <summary>
    /// Removes every <see cref="EditorComponent"/> from each scene of a player build. <br/>
    /// <i>Does nothing when a scene loads in Play Mode. Unity skips this callback for a scene unchanged since the last build and reuses the stripped scene, which is why only build-independent stripping happens here.</i>
    /// </summary>
    internal sealed class EditorOnlyStripper : IProcessSceneWithReport
    {
        #region Properties
        /// <inheritdoc/>
        public int callbackOrder => 0;
        #endregion

        #region Methods
        /// <summary>
        /// Strips <c>_Scene</c> during a player build.
        /// </summary>
        /// <param name="_Scene">The scene being built.</param>
        /// <param name="_Report">The build report; <c>null</c> in Play Mode and in Addressables builds.</param>
        public void OnProcessScene(Scene _Scene, BuildReport _Report)
        {
            if (!Application.isPlaying)
            {
                Strip(_Scene);
            }
        }

        /// <summary>
        /// Removes the <see cref="EditorComponent"/>s of <c>_Scene</c>, on inactive objects too.
        /// </summary>
        /// <param name="_Scene">The scene to strip.</param>
        internal static void Strip(Scene _Scene)
        {
            foreach (var _root in _Scene.GetRootGameObjects())
            {
                foreach (var _component in _root.GetComponentsInChildren<EditorComponent>(true))
                {
                    Object.DestroyImmediate(_component);
                }
            }
        }
        #endregion
    }
}
