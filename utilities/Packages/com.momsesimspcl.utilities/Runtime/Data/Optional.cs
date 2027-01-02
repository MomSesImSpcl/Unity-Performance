using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// A value that may be unset, which Unity can serialize, unlike <see cref="Nullable{T}"/>. <br/>
    /// <i>The Inspector shows a toggle for <see cref="HasValue"/> next to the value; editing the value sets the toggle.</i> <br/>
    /// <i><c>default</c> is unset. Converts from <typeparamref name="T"/> implicitly.</i>
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    [Serializable]
    public struct Optional<T> : IEquatable<Optional<T>>
    {
        #region Constants
        /// <summary>
        /// The serialized name of <see cref="Value"/>, for <c>SerializedProperty.FindPropertyRelative</c>.
        /// </summary>
        public const string VALUE = nameof(value);
        /// <summary>
        /// The serialized name of <see cref="HasValue"/>, for <c>SerializedProperty.FindPropertyRelative</c>.
        /// </summary>
        public const string HAS_VALUE = nameof(hasValue);
        #endregion

        #region Inspector Fields
        [EditorTooltip("The value, used only when it is set.")]
        [SerializeField, FormerlySerializedAs("vector4")] private T value; // "vector4": loads v4's Float4Parameter data into Optional<Vector4>.
        [EditorTooltip("Whether the value is set.")]
        [SerializeField] private bool hasValue;
        #endregion

        #region Properties
        /// <summary>
        /// True if the value is set, false otherwise.
        /// </summary>
        public bool HasValue => this.hasValue;
        /// <summary>
        /// The value.
        /// </summary>
        /// <exception cref="InvalidOperationException">When the value isn't set.</exception>
        public T Value => this.hasValue ? this.value : throw new InvalidOperationException("The Optional has no value.");
        #endregion

        #region Constructors
        /// <summary>
        /// Creates an <see cref="Optional{T}"/> set to <c>_Value</c>.
        /// </summary>
        /// <param name="_Value">The value.</param>
        public Optional(T _Value)
        {
            this.value = _Value;
            this.hasValue = true;
        }
        #endregion

        #region Operators
        /// <summary>
        /// Creates an <see cref="Optional{T}"/> set to <c>_Value</c>.
        /// </summary>
        /// <param name="_Value">The value.</param>
        /// <returns>The <see cref="Optional{T}"/>.</returns>
        public static implicit operator Optional<T>(T _Value) => new(_Value);

        /// <summary>
        /// Compares two optionals; two unset ones are equal.
        /// </summary>
        /// <param name="_Left">The first optional.</param>
        /// <param name="_Right">The second optional.</param>
        /// <returns>True if both are unset, or both are set to equal values, false otherwise.</returns>
        public static bool operator ==(Optional<T> _Left, Optional<T> _Right) => _Left.Equals(_Right);

        /// <summary>
        /// Compares two optionals; two unset ones are equal.
        /// </summary>
        /// <param name="_Left">The first optional.</param>
        /// <param name="_Right">The second optional.</param>
        /// <returns>True if only one is set, or both are set to different values, false otherwise.</returns>
        public static bool operator !=(Optional<T> _Left, Optional<T> _Right) => !_Left.Equals(_Right);
        #endregion

        #region Methods
        /// <summary>
        /// Gets the value if it is set.
        /// </summary>
        /// <param name="_Value">The value; <c>default</c> when the method returns false.</param>
        /// <returns>True if the value is set, false otherwise.</returns>
        public bool TryGetValue(out T _Value)
        {
            _Value = this.hasValue ? this.value : default!;
            return this.hasValue;
        }

        /// <summary>
        /// Gets the value, or <c>_Fallback</c> when it isn't set.
        /// </summary>
        /// <param name="_Fallback">Returned when the value isn't set.</param>
        /// <returns>The value, or <c>_Fallback</c>.</returns>
        public T GetValueOrDefault(T _Fallback = default!)
        {
            return this.hasValue ? this.value : _Fallback;
        }

        /// <summary>
        /// Compares this optional with <c>_Other</c>; two unset ones are equal, whatever value they hold.
        /// </summary>
        /// <param name="_Other">The optional to compare with.</param>
        /// <returns>True if both are unset, or both are set to equal values, false otherwise.</returns>
        public bool Equals(Optional<T> _Other)
        {
            return this.hasValue == _Other.hasValue && (!this.hasValue || EqualityComparer<T>.Default.Equals(this.value, _Other.value));
        }

        /// <inheritdoc/>
        public override bool Equals(object _Object)
        {
            return _Object is Optional<T> _other && this.Equals(_other);
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return this.hasValue ? HashCode.Combine(true, this.value) : 0;
        }

        /// <summary>
        /// Formats the value.
        /// </summary>
        /// <returns>The value, or <c>None</c> when it isn't set.</returns>
        public override string ToString()
        {
            return this.hasValue ? $"{this.value}" : "None";
        }
        #endregion
    }
}
