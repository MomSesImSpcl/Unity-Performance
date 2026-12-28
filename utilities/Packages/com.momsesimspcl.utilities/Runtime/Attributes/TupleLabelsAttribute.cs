using System;
using System.Diagnostics;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Draws a <see cref="SerializedTuple{T1,T2}"/> on one line, with a label for each item, e.g. <c>[TupleLabels("Width", "Height")]</c>. <br/>
    /// <i>The items should fit on one line each; other fields are drawn as usual.</i>
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class TupleLabelsAttribute : PropertyAttribute
    {
        #region Properties
        /// <summary>
        /// The label of <see cref="SerializedTuple{T1,T2}.Item1"/>.
        /// </summary>
        public string Item1Label { get; }
        /// <summary>
        /// The label of <see cref="SerializedTuple{T1,T2}.Item2"/>.
        /// </summary>
        public string Item2Label { get; }
        #endregion

        #region Constructors
        /// <summary>
        /// Names the two items of a <see cref="SerializedTuple{T1,T2}"/> in the Inspector.
        /// </summary>
        /// <param name="_Item1Label">The label of <see cref="SerializedTuple{T1,T2}.Item1"/>.</param>
        /// <param name="_Item2Label">The label of <see cref="SerializedTuple{T1,T2}.Item2"/>.</param>
        public TupleLabelsAttribute(string _Item1Label, string _Item2Label)
        {
            this.Item1Label = _Item1Label;
            this.Item2Label = _Item2Label;
        }
        #endregion
    }
}
