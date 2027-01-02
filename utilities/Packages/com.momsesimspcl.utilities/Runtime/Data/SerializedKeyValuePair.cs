using System;
using System.Collections.Generic;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// A key and a value that Unity can serialize, unlike <see cref="KeyValuePair{TKey,TValue}"/>. <br/>
    /// <i>Converts to and from <see cref="KeyValuePair{TKey,TValue}"/> implicitly.</i>
    /// </summary>
    /// <typeparam name="TKey">The type of the key.</typeparam>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    [Serializable]
    public struct SerializedKeyValuePair<TKey, TValue> : IEquatable<SerializedKeyValuePair<TKey, TValue>>
    {
        #region Constants
        /// <summary>
        /// The serialized name of <see cref="Key"/>, for <c>SerializedProperty.FindPropertyRelative</c>.
        /// </summary>
        public const string KEY = nameof(key);
        /// <summary>
        /// The serialized name of <see cref="Value"/>, for <c>SerializedProperty.FindPropertyRelative</c>.
        /// </summary>
        public const string VALUE = nameof(value);
        #endregion

        #region Inspector Fields
        [EditorTooltip("The key.")]
        [SerializeField] private TKey key;
        [EditorTooltip("The value.")]
        [SerializeField] private TValue value;
        #endregion

        #region Properties
        /// <summary>
        /// The key.
        /// </summary>
        public TKey Key { get => this.key; set => this.key = value; }
        /// <summary>
        /// The value.
        /// </summary>
        public TValue Value { get => this.value; set => this.value = value; }
        #endregion

        #region Constructors
        /// <summary>
        /// Creates a pair of <c>_Key</c> and <c>_Value</c>.
        /// </summary>
        /// <param name="_Key">The key.</param>
        /// <param name="_Value">The value.</param>
        public SerializedKeyValuePair(TKey _Key, TValue _Value)
        {
            this.key = _Key;
            this.value = _Value;
        }
        #endregion

        #region Operators
        /// <summary>
        /// Converts a <see cref="KeyValuePair{TKey,TValue}"/>.
        /// </summary>
        /// <param name="_Pair">The pair to convert.</param>
        /// <returns>The <see cref="SerializedKeyValuePair{TKey,TValue}"/>.</returns>
        public static implicit operator SerializedKeyValuePair<TKey, TValue>(KeyValuePair<TKey, TValue> _Pair) => new(_Pair.Key, _Pair.Value);

        /// <summary>
        /// Converts to a <see cref="KeyValuePair{TKey,TValue}"/>.
        /// </summary>
        /// <param name="_Pair">The pair to convert.</param>
        /// <returns>The <see cref="KeyValuePair{TKey,TValue}"/>.</returns>
        public static implicit operator KeyValuePair<TKey, TValue>(SerializedKeyValuePair<TKey, TValue> _Pair) => new(_Pair.key, _Pair.value);

        /// <summary>
        /// Checks if two pairs have equal keys and values, by <see cref="EqualityComparer{T}.Default"/>.
        /// </summary>
        /// <param name="_Left">The first pair.</param>
        /// <param name="_Right">The second pair.</param>
        /// <returns>True if both keys and both values are equal, false otherwise.</returns>
        public static bool operator ==(SerializedKeyValuePair<TKey, TValue> _Left, SerializedKeyValuePair<TKey, TValue> _Right) => _Left.Equals(_Right);

        /// <summary>
        /// Checks if two pairs differ in key or value.
        /// </summary>
        /// <param name="_Left">The first pair.</param>
        /// <param name="_Right">The second pair.</param>
        /// <returns>True if the keys or the values differ, false otherwise.</returns>
        public static bool operator !=(SerializedKeyValuePair<TKey, TValue> _Left, SerializedKeyValuePair<TKey, TValue> _Right) => !_Left.Equals(_Right);
        #endregion

        #region Methods
        /// <summary>
        /// Checks if <c>_Other</c> has an equal key and value, by <see cref="EqualityComparer{T}.Default"/>.
        /// </summary>
        /// <param name="_Other">The pair to compare with.</param>
        /// <returns>True if both keys and both values are equal, false otherwise.</returns>
        public bool Equals(SerializedKeyValuePair<TKey, TValue> _Other)
        {
            return EqualityComparer<TKey>.Default.Equals(this.key, _Other.key) && EqualityComparer<TValue>.Default.Equals(this.value, _Other.value);
        }

        /// <inheritdoc/>
        public override bool Equals(object _Object)
        {
            return _Object is SerializedKeyValuePair<TKey, TValue> _other && this.Equals(_other);
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return HashCode.Combine(this.key, this.value);
        }

        /// <summary>
        /// Deconstructs the pair, e.g. <c>var (_key, _value) = pair;</c>.
        /// </summary>
        /// <param name="_Key">The key.</param>
        /// <param name="_Value">The value.</param>
        public void Deconstruct(out TKey _Key, out TValue _Value)
        {
            _Key = this.key;
            _Value = this.value;
        }

        /// <summary>
        /// Formats the pair like <see cref="KeyValuePair{TKey,TValue}"/>.
        /// </summary>
        /// <returns>E.g. <c>[key, value]</c>.</returns>
        public override string ToString()
        {
            return $"[{this.key}, {this.value}]";
        }
        #endregion
    }
}
