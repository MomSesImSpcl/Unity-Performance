#nullable enable
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="Component"/>.
    /// </summary>
    public static class ComponentExtensions
    {
        #region Methods
        /// <summary>
        /// Finds a <c>T</c> on this <see cref="GameObject"/> or its children, depth first, optionally skipping this <see cref="GameObject"/> or the grandchildren. <br/>
        /// <i>Like <see cref="Component.GetComponentInChildren{T}(bool)"/>, a <see cref="GameObject"/> counts as inactive by <see cref="GameObject.activeInHierarchy"/>.</i>
        /// </summary>
        /// <param name="_Component">Any <see cref="Component"/> on the <see cref="GameObject"/> to search from.</param>
        /// <param name="_IncludeInactive">True to also search inactive <see cref="GameObject"/>s, false otherwise.</param>
        /// <param name="_ExcludeSelf">True to skip the components on this <see cref="GameObject"/>, false otherwise.</param>
        /// <param name="_OnlyDirectChildren">True to search only the direct children, not their children, false otherwise.</param>
        /// <typeparam name="T">A <see cref="Component"/> type or an interface.</typeparam>
        /// <returns>The first <c>T</c> found, or <c>null</c>.</returns>
        public static T? GetComponentInChildren<T>(this Component _Component, bool _IncludeInactive, bool _ExcludeSelf, bool _OnlyDirectChildren)
        {
            if (!_ExcludeSelf && !_OnlyDirectChildren)
            {
                return _Component.GetComponentInChildren<T>(_IncludeInactive);
            }

            if (!_ExcludeSelf && IsSearched(_Component.gameObject, _IncludeInactive) && _Component.TryGetComponent<T>(out var _self))
            {
                return _self;
            }

            var _transform = _Component.transform;

            for (var i = 0; i < _transform.childCount; i++)
            {
                var _child = _transform.GetChild(i);

                if (!IsSearched(_child.gameObject, _IncludeInactive))
                {
                    continue;
                }

                if (_OnlyDirectChildren)
                {
                    if (_child.TryGetComponent<T>(out var _component))
                    {
                        return _component;
                    }
                }
                else if (_child.GetComponentInChildren<T>(_IncludeInactive) is { } _component)
                {
                    return _component;
                }
            }

            return default;
        }

        /// <summary>
        /// Fills <c>_Results</c> with every <c>T</c> on this <see cref="GameObject"/> and its children, depth first, optionally skipping this <see cref="GameObject"/> or the grandchildren. <br/>
        /// <i>Like <see cref="Component.GetComponentsInChildren{T}(bool, List{T})"/>, <c>_Results</c> is cleared first and a <see cref="GameObject"/> counts as inactive by <see cref="GameObject.activeInHierarchy"/>.</i>
        /// </summary>
        /// <param name="_Component">Any <see cref="Component"/> on the <see cref="GameObject"/> to search from.</param>
        /// <param name="_IncludeInactive">True to also search inactive <see cref="GameObject"/>s, false otherwise.</param>
        /// <param name="_ExcludeSelf">True to skip the components on this <see cref="GameObject"/>, false otherwise.</param>
        /// <param name="_OnlyDirectChildren">True to search only the direct children, not their children, false otherwise.</param>
        /// <param name="_Results">Receives the found components.</param>
        /// <typeparam name="T">A <see cref="Component"/> type or an interface.</typeparam>
        public static void GetComponentsInChildren<T>(this Component _Component, bool _IncludeInactive, bool _ExcludeSelf, bool _OnlyDirectChildren, List<T> _Results)
        {
            if (!_ExcludeSelf && !_OnlyDirectChildren)
            {
                _Component.GetComponentsInChildren(_IncludeInactive, _Results);
                return;
            }

            _Results.Clear();

            using var _ = ListPool<T>.Get(out var _found);

            if (!_ExcludeSelf && IsSearched(_Component.gameObject, _IncludeInactive))
            {
                _Component.GetComponents(_found);
                _Results.AddRange(_found);
            }

            var _transform = _Component.transform;

            for (var i = 0; i < _transform.childCount; i++)
            {
                var _child = _transform.GetChild(i);

                if (!IsSearched(_child.gameObject, _IncludeInactive))
                {
                    continue;
                }

                if (_OnlyDirectChildren)
                {
                    _child.GetComponents(_found);
                }
                else
                {
                    _child.GetComponentsInChildren(_IncludeInactive, _found);
                }

                _Results.AddRange(_found);
            }
        }

        /// <summary>
        /// Checks if a <see cref="GameObject"/> is searched.
        /// </summary>
        /// <param name="_GameObject">The <see cref="GameObject"/> to check.</param>
        /// <param name="_IncludeInactive">True if inactive <see cref="GameObject"/>s are searched too, false otherwise.</param>
        /// <returns>True if <c>_GameObject</c> is searched, false otherwise.</returns>
        private static bool IsSearched(GameObject _GameObject, bool _IncludeInactive)
        {
            return _IncludeInactive || _GameObject.activeInHierarchy;
        }
        #endregion
    }
}
