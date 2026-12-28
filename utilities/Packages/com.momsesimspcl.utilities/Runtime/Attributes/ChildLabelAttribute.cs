using System.Diagnostics;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Renames one child of a struct or class field in the Inspector, e.g. <c>[ChildLabel("item1", "Width")]</c>. <br/>
    /// <i>On a collection field it renames that child in every element.</i>
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    public sealed class ChildLabelAttribute : PropertyAttribute
    {
        #region Properties
        /// <summary>
        /// The serialized name of the child to rename.
        /// </summary>
        internal string MemberName { get; }
        /// <summary>
        /// The label to show instead.
        /// </summary>
        internal string NewLabel { get; }
        #endregion

        #region Constructors
        /// <summary>
        /// Shows the child <c>_MemberName</c> with the label <c>_NewLabel</c>.
        /// </summary>
        /// <param name="_MemberName">The serialized name of the child, e.g. its field name.</param>
        /// <param name="_NewLabel">The label to show instead.</param>
        public ChildLabelAttribute(string _MemberName, string _NewLabel)
        {
            this.MemberName = _MemberName;
            this.NewLabel = _NewLabel;
        }
        #endregion
    }
}
