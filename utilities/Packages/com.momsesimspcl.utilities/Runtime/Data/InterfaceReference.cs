#nullable enable
using System;
using UnityEngine;
using UnityEngine.Serialization;
using Object = UnityEngine.Object;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// A serializable reference to a <see cref="Object"/> that implements <c>T</c>, e.g. a component or asset behind an interface. <br/>
    /// <i><c>[SerializeReference]</c> can't hold a <see cref="Object"/>, so this stores the <see cref="Object"/> and casts it.</i> <br/>
    /// <i>The Inspector accepts only <see cref="Object"/>s that implement <c>T</c>; for a <see cref="GameObject"/> it takes its first component that does.</i>
    /// </summary>
    /// <typeparam name="T">The interface (or class) the <see cref="Object"/> must implement.</typeparam>
    [Serializable]
    public sealed class InterfaceReference<T> where T : class
    {
        #region Inspector Fields
        [EditorTooltip("The Object that implements the interface.")]
        [SerializeField, FormerlySerializedAs("interfaceReference")] private Object? target;
        #endregion

        #region Properties
        /// <summary>
        /// The referenced <see cref="Object"/> as <c>T</c>; <c>null</c> if none is set, it was destroyed, or it doesn't implement <c>T</c>.
        /// </summary>
        public T? Interface => this.target != null ? this.target as T : null;
        #endregion

        #region Constructors
        /// <summary>
        /// Creates an empty reference.
        /// </summary>
        public InterfaceReference() { }

        /// <summary>
        /// Creates a reference to <c>_Target</c>.
        /// </summary>
        /// <param name="_Target">A <see cref="Object"/> that implements <c>T</c>.</param>
        /// <exception cref="ArgumentException">When <c>_Target</c> doesn't implement <c>T</c>.</exception>
        public InterfaceReference(T _Target)
        {
            this.target = _Target as Object ?? throw new ArgumentException($"Must be a {nameof(Object)}.", nameof(_Target));
        }
        #endregion

        #region Operators
        /// <summary>
        /// Checks if the reference points to a live <see cref="Object"/> that implements <c>T</c>.
        /// </summary>
        /// <param name="_Reference">The <see cref="InterfaceReference{T}"/> to check.</param>
        /// <returns>True if <see cref="Interface"/> isn't <c>null</c>, false otherwise, also for a destroyed <see cref="Object"/>.</returns>
        public static implicit operator bool(InterfaceReference<T>? _Reference) => _Reference?.Interface is not null;
        #endregion
    }
}
