using System.Diagnostics;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Unity's <see cref="HeaderAttribute"/>, but its text never gets into a build: the compiler leaves it out when it compiles for a player. <br/>
    /// <i>The Inspector shows it like Unity's own. The field and its saved value stay the same.</i>
    /// </summary>
    /// <remarks>
    /// Performance: none in a player, the attribute is not there. <br/>
    /// <b>An assembly that was compiled in the Editor and is added to the project as a DLL keeps its texts.</b>
    /// </remarks>
    [Conditional("UNITY_EDITOR")]
    public sealed class EditorHeaderAttribute : HeaderAttribute
    {
        #region Constructors
        /// <summary>
        /// Shows <c>_Header</c> above the field in the Inspector.
        /// </summary>
        /// <param name="_Header">The text.</param>
        public EditorHeaderAttribute(string _Header) : base(_Header) { }
        #endregion
    }
}
