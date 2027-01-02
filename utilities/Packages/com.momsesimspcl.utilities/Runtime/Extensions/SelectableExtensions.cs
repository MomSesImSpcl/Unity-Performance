#if MOMSESIMSPCL_UGUI
#nullable enable
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="Selectable"/>.
    /// </summary>
    public static class SelectableExtensions
    {
        #region Methods
        /// <summary>
        /// Follows the navigation of <c>_Selectable</c> in <c>_Direction</c> until it reaches an interactable, active <see cref="Selectable"/>. <br/>
        /// <i>Interactable by <see cref="Selectable.IsInteractable"/>, which also respects <see cref="UnityEngine.CanvasGroup.interactable"/>.</i>
        /// </summary>
        /// <param name="_Selectable">The <see cref="Selectable"/> to start from.</param>
        /// <param name="_Direction">The direction to follow.</param>
        /// <returns>The found <see cref="Selectable"/>; <c>_Selectable</c> itself if the navigation leads back to it; <c>null</c> if the navigation ends or loops without a match.</returns>
        public static Selectable? FindNextInteractable(this Selectable _Selectable, MoveDirection _Direction)
        {
            return _Selectable.FindNextInteractable(_Direction, out _);
        }

        /// <inheritdoc cref="FindNextInteractable(Selectable, MoveDirection)"/>
        /// <param name="_Selectable">The <see cref="Selectable"/> to start from.</param>
        /// <param name="_Direction">The direction to follow.</param>
        /// <param name="_Previous">The <see cref="Selectable"/> visited just before the returned one, or the last one visited when none is found.</param>
        public static Selectable? FindNextInteractable(this Selectable _Selectable, MoveDirection _Direction, out Selectable _Previous)
        {
            _Previous = _Selectable;

            // Finds a loop without a list of visited objects: compares with an object passed earlier, and moves that mark on after 1, 2, 4, 8... steps.
            // Selectable.allSelectableCount is no limit, it leaves out disabled objects.
            var _mark = _Selectable;
            var _stepsToNextMark = 1;
            var _steps = 0;

            while (true)
            {
                var _next = _Direction switch
                {
                    MoveDirection.Left => _Previous.FindSelectableOnLeft(),
                    MoveDirection.Up => _Previous.FindSelectableOnUp(),
                    MoveDirection.Right => _Previous.FindSelectableOnRight(),
                    MoveDirection.Down => _Previous.FindSelectableOnDown(),
                    _ => null
                };

                if (_next == null)
                {
                    return null;
                }

                if (_next == _Selectable)
                {
                    return IsUsable(_Selectable) ? _Selectable : null;
                }

                if (IsUsable(_next))
                {
                    return _next;
                }

                _Previous = _next;

                if (_next == _mark)
                {
                    return null;
                }

                if (++_steps == _stepsToNextMark)
                {
                    _mark = _next;
                    _stepsToNextMark *= 2;
                    _steps = 0;
                }
            }
        }

        /// <summary>
        /// Checks if a <see cref="Selectable"/> can be selected.
        /// </summary>
        /// <param name="_Selectable">The <see cref="Selectable"/> to check.</param>
        /// <returns>True if <c>_Selectable</c> is interactable and active in the hierarchy, false otherwise.</returns>
        private static bool IsUsable(Selectable _Selectable)
        {
            return _Selectable.IsInteractable() && _Selectable.gameObject.activeInHierarchy;
        }
        #endregion
    }
}
#endif
