#nullable enable
using System.Collections.Generic;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="GameObject"/>.
    /// </summary>
    public static class GameObjectExtensions
    {
        #region Methods
        /// <inheritdoc cref="ComponentExtensions.GetComponentInChildren{T}(Component, bool, bool, bool)"/>
        /// <param name="_GameObject">The <see cref="GameObject"/> to search from.</param>
        public static T? GetComponentInChildren<T>(this GameObject _GameObject, bool _IncludeInactive, bool _ExcludeSelf, bool _OnlyDirectChildren)
        {
            return _GameObject.transform.GetComponentInChildren<T>(_IncludeInactive, _ExcludeSelf, _OnlyDirectChildren);
        }

        /// <inheritdoc cref="ComponentExtensions.GetComponentsInChildren{T}(Component, bool, bool, bool, List{T})"/>
        /// <param name="_GameObject">The <see cref="GameObject"/> to search from.</param>
        public static void GetComponentsInChildren<T>(this GameObject _GameObject, bool _IncludeInactive, bool _ExcludeSelf, bool _OnlyDirectChildren, List<T> _Results)
        {
            _GameObject.transform.GetComponentsInChildren(_IncludeInactive, _ExcludeSelf, _OnlyDirectChildren, _Results);
        }
        #endregion
    }
}
