using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Shows a note about its <see cref="GameObject"/> in the Inspector. <br/>
    /// <i>Editor-only: removed from scenes when a player is built, see <see cref="EditorComponent"/>.</i>
    /// </summary>
    public sealed class InspectorComment : EditorComponent
    {
#if UNITY_EDITOR
        #region Inspector Fields
        [EditorTooltip("A note about this GameObject.")]
        [SerializeField, TextArea] private string comment;
        #endregion

        #region Properties
        /// <summary>
        /// The note. <br/>
        /// <b>Exists only in the editor: wrap code that uses it in <c>#if UNITY_EDITOR</c>.</b>
        /// </summary>
        public string Comment { get => this.comment; set => this.comment = value; }
        #endregion
#endif
    }
}
