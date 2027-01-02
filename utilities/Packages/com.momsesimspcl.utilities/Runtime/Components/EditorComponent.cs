using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Base class for components that exist only in the editor, e.g. <see cref="InspectorComment"/>. <br/>
    /// <i>Removed from scenes when a player is built. A component instantiated at runtime, e.g. on a prefab, removes itself in <see cref="Awake"/> instead.</i> <br/>
    /// <i>To strip a whole <see cref="GameObject"/>, use Unity's built-in <c>EditorOnly</c> tag.</i>
    /// </summary>
    public class EditorComponent : MonoBehaviour
    {
        #region Methods
        /// <summary>
        /// Destroys this component outside the editor. <br/>
        /// <i>Call <c>base.Awake()</c> when overriding.</i>
        /// </summary>
        protected virtual void Awake()
        {
            if (!Application.isEditor)
            {
                base.enabled = false; // Destroy acts at the end of the frame: until then the component would run.
                Destroy(this);
            }
        }
        #endregion
    }
}
