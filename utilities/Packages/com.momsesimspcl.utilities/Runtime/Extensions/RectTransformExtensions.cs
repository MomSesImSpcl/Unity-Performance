#nullable enable
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="RectTransform"/>.
    /// </summary>
    public static class RectTransformExtensions
    {
        #region Methods
        /// <summary>
        /// Returns the world position of an anchor point of the <see cref="RectTransform.rect"/>. <br/>
        /// <i>Matches <see cref="RectTransform.GetWorldCorners"/> for the corners, without an array.</i>
        /// </summary>
        /// <param name="_RectTransform">The <see cref="RectTransform"/> whose <see cref="RectTransform.rect"/> to use.</param>
        /// <param name="_Anchor">The corner, edge center or center to get the position of.</param>
        /// <returns>The world position of <c>_Anchor</c>.</returns>
        public static Vector3 WorldCorner(this RectTransform _RectTransform, TextAnchor _Anchor)
        {
            var _rect = _RectTransform.rect;
            return _RectTransform.TransformPoint(_rect.min + Vector2.Scale(_rect.size, _Anchor.GetPivot()));
        }

        /// <summary>
        /// Returns the world position at <c>_T</c> of the way from one anchor point of the <see cref="RectTransform.rect"/> to another.
        /// </summary>
        /// <param name="_RectTransform">The <see cref="RectTransform"/> whose <see cref="RectTransform.rect"/> to use.</param>
        /// <param name="_From">The anchor point at <c>_T = 0</c>.</param>
        /// <param name="_To">The anchor point at <c>_T = 1</c>.</param>
        /// <param name="_T">The fraction of the way from <c>_From</c> to <c>_To</c>, clamped to <c>[0, 1]</c>; <c>0.5</c> is halfway.</param>
        /// <returns>The world position between <c>_From</c> and <c>_To</c>.</returns>
        public static Vector3 LerpWorldCorners(this RectTransform _RectTransform, TextAnchor _From, TextAnchor _To, float _T)
        {
            var _rect = _RectTransform.rect;
            var _normalized = Vector2.Lerp(_From.GetPivot(), _To.GetPivot(), _T);
            return _RectTransform.TransformPoint(_rect.min + Vector2.Scale(_rect.size, _normalized));
        }

        /// <summary>
        /// Converts a viewport point to a local position in <c>_RectTransform</c>: <c>(0, 0)</c> maps to the lower left of its <see cref="RectTransform.rect"/>, <c>(1, 1)</c> to the upper right. <br/>
        /// <i>Points outside <c>[0, 1]</c> map outside the rect; <see cref="Vector3.z"/> is kept.</i> <br/>
        /// <b>Gives the matching screen position only when the rect fills the viewport, e.g. a root Screen Space canvas.</b>
        /// </summary>
        /// <param name="_RectTransform">The <see cref="RectTransform"/> that fills the viewport.</param>
        /// <param name="_ViewportPoint">The viewport point, e.g. from <see cref="Camera.WorldToViewportPoint(Vector3)"/>.</param>
        /// <returns>The local position in <c>_RectTransform</c>, relative to its <see cref="RectTransform.pivot"/>.</returns>
        public static Vector3 ViewportToCanvasPosition(this RectTransform _RectTransform, Vector3 _ViewportPoint)
        {
            var _rect = _RectTransform.rect;
            return new Vector3(_rect.xMin + _rect.width * _ViewportPoint.x, _rect.yMin + _rect.height * _ViewportPoint.y, _ViewportPoint.z);
        }

        /// <summary>
        /// Converts a world position, seen by <c>_WorldCamera</c>, to a local position in <c>_RectTransform</c>. <br/>
        /// <i>Works for any canvas render mode and scale, through <see cref="RectTransformUtility.ScreenPointToLocalPointInRectangle"/>.</i>
        /// </summary>
        /// <param name="_RectTransform">The <see cref="RectTransform"/> to get the local position in.</param>
        /// <param name="_WorldCamera">The <see cref="Camera"/> that sees <c>_WorldPosition</c>.</param>
        /// <param name="_WorldPosition">The world position to convert.</param>
        /// <param name="_CanvasCamera">The <see cref="Canvas.worldCamera"/> of the canvas; <c>null</c> for a Screen Space Overlay canvas.</param>
        /// <param name="_LocalPoint">The local position in <c>_RectTransform</c>, relative to its <see cref="RectTransform.pivot"/>; <see cref="Vector2.zero"/> on failure.</param>
        /// <returns>True if the point was converted, false if <c>_WorldPosition</c> is behind <c>_WorldCamera</c> or the screen point doesn't hit the plane of <c>_RectTransform</c>.</returns>
        public static bool TryWorldToLocalPoint(this RectTransform _RectTransform, Camera _WorldCamera, Vector3 _WorldPosition, Camera? _CanvasCamera, out Vector2 _LocalPoint)
        {
            var _screenPoint = _WorldCamera.WorldToScreenPoint(_WorldPosition);

            if (_screenPoint.z < 0f)
            {
                _LocalPoint = Vector2.zero;
                return false;
            }

            return RectTransformUtility.ScreenPointToLocalPointInRectangle(_RectTransform, _screenPoint, _CanvasCamera, out _LocalPoint);
        }
        #endregion
    }
}
