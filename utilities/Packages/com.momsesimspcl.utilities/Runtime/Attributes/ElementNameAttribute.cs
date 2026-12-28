using System.Diagnostics;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Labels every element of an array or <see cref="System.Collections.Generic.List{T}"/> field with the same name in the Inspector, e.g. "Wave 0", "Wave 1". <br/>
    /// <i>For a different name per element use <see cref="ElementNamesAttribute"/>.</i>
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    public sealed class ElementNameAttribute : PropertyAttribute
    {
        #region Properties
        /// <summary>
        /// The name of each element.
        /// </summary>
        internal string ElementName { get; }
        /// <summary>
        /// Whether the index follows the name.
        /// </summary>
        internal bool DisplayIndex { get; }
        #endregion

        #region Constructors
        /// <summary>
        /// Labels every element with <c>_ElementName</c>.
        /// </summary>
        /// <param name="_ElementName">The name of each element.</param>
        /// <param name="_DisplayIndex">True to show the index after the name, false otherwise.</param>
        public ElementNameAttribute(string _ElementName, bool _DisplayIndex = true)
        {
            this.ElementName = _ElementName;
            this.DisplayIndex = _DisplayIndex;
        }
        #endregion
    }
}
