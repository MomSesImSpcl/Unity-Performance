#nullable enable
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="Object"/>.
    /// </summary>
    public static class UnityEngineObjectExtensions
    {
        #region Methods
        /// <summary>
        /// Gets <c>_Object</c> as a <c>T</c>, or, for a <see cref="Component"/> or <see cref="GameObject"/>, the <c>T</c> component on its <see cref="GameObject"/>. <br/>
        /// <i>Useful for a field that accepts either an asset or a scene object, e.g. <c>Object</c> fields that should yield an interface.</i>
        /// </summary>
        /// <param name="_Object">The <see cref="Object"/> to get <c>T</c> from; may be <c>null</c> or destroyed.</param>
        /// <param name="_Result">The found <c>T</c>; <c>null</c> when the method returns false.</param>
        /// <typeparam name="T">Any class or interface; only a <see cref="Component"/> type or an interface is looked up on a <see cref="GameObject"/>.</typeparam>
        /// <returns>True if <c>_Object</c> is a <c>T</c> or carries one, false if it is <c>null</c>, destroyed or neither.</returns>
        public static bool TryGet<T>(this Object? _Object, out T? _Result) where T : class
        {
            _Result = null;

            if (_Object == null)
            {
                return false;
            }

            if (_Object is T _object)
            {
                _Result = _object;
                return true;
            }

            if (!ComponentType<T>.CanGet)
            {
                return false;
            }

            return _Object switch
            {
                Component _component => _component.TryGetComponent(out _Result),
                GameObject _gameObject => _gameObject.TryGetComponent(out _Result),
                _ => false
            };
        }
        #endregion

        #region Types
        /// <summary>
        /// Caches whether <c>T</c> can be passed to <see cref="GameObject.TryGetComponent{T}(out T)"/>, which throws for other types.
        /// </summary>
        /// <typeparam name="T">The type to check.</typeparam>
        private static class ComponentType<T>
        {
            /// <summary>
            /// True if <c>T</c> is an interface or derives from <see cref="Component"/>, false otherwise.
            /// </summary>
            public static readonly bool CanGet = typeof(T).IsInterface || typeof(Component).IsAssignableFrom(typeof(T));
        }
        #endregion
    }
}
