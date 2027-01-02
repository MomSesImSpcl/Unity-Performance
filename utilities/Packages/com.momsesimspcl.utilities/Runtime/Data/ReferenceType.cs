using System;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// A serializable class that holds one value, so a struct can be shared by reference, e.g. between components or in a <c>[SerializeReference]</c> field. <br/>
    /// <i>For a value that doesn't need to be serialized use <see cref="System.Runtime.CompilerServices.StrongBox{T}"/>.</i>
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    [Serializable]
    public sealed class ReferenceType<T> where T : struct
    {
        #region Inspector Fields
        [EditorTooltip("The value.")]
        [SerializeField] private T value;
        #endregion

        #region Properties
        /// <summary>
        /// The value.
        /// </summary>
        public T Value { get => this.value; set => this.value = value; }
        #endregion

        #region Operators
        /// <summary>
        /// Gets the <see cref="Value"/> of <c>_ReferenceType</c>.
        /// </summary>
        /// <param name="_ReferenceType">The <see cref="ReferenceType{T}"/> to read.</param>
        /// <returns>The <see cref="Value"/>.</returns>
        /// <exception cref="NullReferenceException">When <c>_ReferenceType</c> is <c>null</c>.</exception>
        public static explicit operator T(ReferenceType<T> _ReferenceType) => _ReferenceType.value;
        #endregion

        #region Constructors
        /// <summary>
        /// Creates a <see cref="ReferenceType{T}"/> holding <c>default</c>.
        /// </summary>
        public ReferenceType() { }

        /// <summary>
        /// Creates a <see cref="ReferenceType{T}"/> holding <c>_Value</c>.
        /// </summary>
        /// <param name="_Value">The value.</param>
        public ReferenceType(T _Value)
        {
            this.value = _Value;
        }
        #endregion
    }
}
