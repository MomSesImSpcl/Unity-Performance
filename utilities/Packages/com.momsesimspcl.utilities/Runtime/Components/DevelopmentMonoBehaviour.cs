using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Base class for components whose <see cref="GameObject"/> exists only in the editor and in development builds, e.g. debug overlays. <br/>
    /// <i>Switches its <see cref="GameObject"/> off and destroys it in <see cref="Awake"/> in non-development builds, before <c>OnEnable</c>, <c>Start</c> and <c>Update</c>; the object still ships. Not stripped at build time: Unity reuses an unchanged scene from its build cache across Development and non-Development builds.</i>
    /// </summary>
    public class DevelopmentMonoBehaviour : MonoBehaviour
    {
        #region Methods
        /// <summary>
        /// Destroys the <see cref="GameObject"/> in a non-development build. <br/>
        /// <i>Call <c>base.Awake()</c> when overriding.</i>
        /// </summary>
        protected virtual void Awake()
        {
            // Debug.isDebugBuild is also true in the editor.
            if (!Debug.isDebugBuild)
            {
                base.gameObject.SetActive(false); // Destroy acts at the end of the frame: until then the object would run and show.
                Destroy(base.gameObject);
            }
        }
        #endregion
    }
}
