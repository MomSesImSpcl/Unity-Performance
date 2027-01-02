using System;
using System.Collections.Generic;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Two values that Unity can serialize, unlike <see cref="ValueTuple{T1,T2}"/>. <br/>
    /// <i>Converts to and from <c>(T1, T2)</c> implicitly. <see cref="TupleLabelsAttribute"/> names the two items in the Inspector.</i>
    /// </summary>
    /// <typeparam name="T1">The type of the first item.</typeparam>
    /// <typeparam name="T2">The type of the second item.</typeparam>
    [Serializable]
    public struct SerializedTuple<T1, T2> : IEquatable<SerializedTuple<T1, T2>>
    {
        #region Constants
        /// <summary>
        /// The serialized name of <see cref="Item1"/>, for <c>SerializedProperty.FindPropertyRelative</c>.
        /// </summary>
        public const string ITEM1 = nameof(item1);
        /// <summary>
        /// The serialized name of <see cref="Item2"/>, for <c>SerializedProperty.FindPropertyRelative</c>.
        /// </summary>
        public const string ITEM2 = nameof(item2);
        #endregion

        #region Inspector Fields
        [EditorTooltip("The first item.")]
        [SerializeField] private T1 item1;
        [EditorTooltip("The second item.")]
        [SerializeField] private T2 item2;
        #endregion

        #region Properties
        /// <summary>
        /// The first item.
        /// </summary>
        public T1 Item1 { get => this.item1; set => this.item1 = value; }
        /// <summary>
        /// The second item.
        /// </summary>
        public T2 Item2 { get => this.item2; set => this.item2 = value; }
        #endregion

        #region Constructors
        /// <summary>
        /// Creates a tuple of <c>_Item1</c> and <c>_Item2</c>.
        /// </summary>
        /// <param name="_Item1">The first item.</param>
        /// <param name="_Item2">The second item.</param>
        public SerializedTuple(T1 _Item1, T2 _Item2)
        {
            this.item1 = _Item1;
            this.item2 = _Item2;
        }
        #endregion

        #region Operators
        /// <summary>
        /// Converts a <see cref="ValueTuple{T1,T2}"/>.
        /// </summary>
        /// <param name="_Tuple">The tuple to convert.</param>
        /// <returns>The <see cref="SerializedTuple{T1,T2}"/>.</returns>
        public static implicit operator SerializedTuple<T1, T2>((T1, T2) _Tuple) => new(_Tuple.Item1, _Tuple.Item2);

        /// <summary>
        /// Converts to a <see cref="ValueTuple{T1,T2}"/>.
        /// </summary>
        /// <param name="_Tuple">The tuple to convert.</param>
        /// <returns>The <see cref="ValueTuple{T1,T2}"/>.</returns>
        public static implicit operator (T1, T2)(SerializedTuple<T1, T2> _Tuple) => (_Tuple.item1, _Tuple.item2);

        /// <summary>
        /// Compares two tuples item by item.
        /// </summary>
        /// <param name="_Left">The first tuple.</param>
        /// <param name="_Right">The second tuple.</param>
        /// <returns>True if both items are equal, false otherwise.</returns>
        public static bool operator ==(SerializedTuple<T1, T2> _Left, SerializedTuple<T1, T2> _Right) => _Left.Equals(_Right);

        /// <summary>
        /// Compares two tuples item by item.
        /// </summary>
        /// <param name="_Left">The first tuple.</param>
        /// <param name="_Right">The second tuple.</param>
        /// <returns>True if any item differs, false otherwise.</returns>
        public static bool operator !=(SerializedTuple<T1, T2> _Left, SerializedTuple<T1, T2> _Right) => !_Left.Equals(_Right);
        #endregion

        #region Methods
        /// <summary>
        /// Compares this tuple with <c>_Other</c> item by item.
        /// </summary>
        /// <param name="_Other">The tuple to compare with.</param>
        /// <returns>True if both items are equal, false otherwise.</returns>
        public bool Equals(SerializedTuple<T1, T2> _Other)
        {
            return EqualityComparer<T1>.Default.Equals(this.item1, _Other.item1) && EqualityComparer<T2>.Default.Equals(this.item2, _Other.item2);
        }

        /// <inheritdoc/>
        public override bool Equals(object _Object)
        {
            return _Object is SerializedTuple<T1, T2> _other && this.Equals(_other);
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return HashCode.Combine(this.item1, this.item2);
        }

        /// <summary>
        /// Deconstructs the tuple, e.g. <c>var (_width, _height) = tuple;</c>.
        /// </summary>
        /// <param name="_Item1">The first item.</param>
        /// <param name="_Item2">The second item.</param>
        public void Deconstruct(out T1 _Item1, out T2 _Item2)
        {
            _Item1 = this.item1;
            _Item2 = this.item2;
        }

        /// <summary>
        /// Formats the tuple like <see cref="ValueTuple{T1,T2}"/>.
        /// </summary>
        /// <returns>E.g. <c>(21, 9)</c>; a <c>null</c> item is empty.</returns>
        public override string ToString()
        {
            return $"({this.item1}, {this.item2})";
        }
        #endregion
    }
}
