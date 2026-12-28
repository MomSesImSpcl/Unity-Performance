using System;
using System.Diagnostics;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Shows an integer field in the Inspector as a value of an enum, e.g. to store an enum from another assembly as an <see cref="int"/>. <br/>
    /// <i>A <see cref="FlagsAttribute"/> enum is shown as a flags field. The field can be any integer type from <see cref="byte"/> to <see cref="ulong"/>.</i> <br/>
    /// <b>A <see cref="FlagsAttribute"/> enum backed by <see cref="long"/> or <see cref="ulong"/> shows a warning and the plain field: Unity's flags field supports enums up to 32 bits.</b>
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    public sealed class AsEnumAttribute : PropertyAttribute
    {
        #region Properties
        /// <summary>
        /// The enum to show the value as.
        /// </summary>
        internal Type EnumType { get; }
        #endregion

        #region Constructors
        /// <summary>
        /// Shows the field as a value of <c>_EnumType</c>.
        /// </summary>
        /// <param name="_EnumType">The enum to show the value as. Anything else shows a warning in the Inspector.</param>
        public AsEnumAttribute(Type _EnumType)
        {
            this.EnumType = _EnumType;
        }
        #endregion
    }
}
