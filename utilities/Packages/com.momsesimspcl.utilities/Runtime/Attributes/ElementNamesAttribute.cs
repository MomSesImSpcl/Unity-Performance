using System.Diagnostics;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Labels each element of an array or <see cref="System.Collections.Generic.List{T}"/> field with its own name in the Inspector, e.g. "Head", "Body", "Legs". <br/>
    /// <i>Elements past the last name keep the default label.</i>
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    public sealed class ElementNamesAttribute : PropertyAttribute
    {
        #region Properties
        /// <summary>
        /// The name of each element, by index.
        /// </summary>
        internal string[] ElementNames { get; }
        /// <summary>
        /// Whether the index follows the name.
        /// </summary>
        internal bool DisplayIndex { get; }
        #endregion

        #region Constructors
        /// <summary>
        /// Labels each element with the name at its index in <c>_ElementNames</c>, without the index.
        /// </summary>
        /// <param name="_ElementNames">The name of each element, by index.</param>
        public ElementNamesAttribute(params string[] _ElementNames) : this(false, _ElementNames) { }

        /// <summary>
        /// Labels each element with the name at its index in <c>_ElementNames</c>.
        /// </summary>
        /// <param name="_DisplayIndex">True to show the index after the name, false otherwise.</param>
        /// <param name="_ElementNames">The name of each element, by index.</param>
        public ElementNamesAttribute(bool _DisplayIndex, params string[] _ElementNames)
        {
            this.ElementNames = _ElementNames ?? System.Array.Empty<string>();
            this.DisplayIndex = _DisplayIndex;
        }
        #endregion
    }
}
