using System;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="Camera"/>.
    /// </summary>
    public static class CameraExtensions
    {
        #region Methods
        /// <summary>
        /// Converts a local position in a canvas <see cref="RectTransform"/> to the world position at <c>_Distance</c> in front of <c>_Camera</c>. <br/>
        /// <b>Assumes the canvas rect fills the viewport of <c>_Camera</c>, e.g. a root Screen Space canvas.</b>
        /// </summary>
        /// <param name="_Camera">The <see cref="Camera"/> to project from.</param>
        /// <param name="_Canvas">The <see cref="RectTransform"/> of the canvas.</param>
        /// <param name="_CanvasLocalPosition">The local position in <c>_Canvas</c>, relative to its <see cref="RectTransform.pivot"/>.</param>
        /// <param name="_Distance">The distance in front of <c>_Camera</c>, along its forward axis, in world units.</param>
        /// <returns>The world position.</returns>
        public static Vector3 CanvasToWorldPosition(this Camera _Camera, RectTransform _Canvas, Vector2 _CanvasLocalPosition, float _Distance)
        {
            var _rect = _Canvas.rect;
            var _viewportPoint = (_CanvasLocalPosition - _rect.min) / _rect.size;
            return _Camera.ViewportToWorldPoint(new Vector3(_viewportPoint.x, _viewportPoint.y, _Distance));
        }

        /// <summary>
        /// Returns the world position of an anchor point of the frustum rectangle at <c>_Distance</c> in front of <c>_Camera</c>. <br/>
        /// <i>Use the corners for the frustum corners, the edge centers for the midpoints of its edges.</i>
        /// </summary>
        /// <param name="_Camera">The <see cref="Camera"/> whose frustum to use.</param>
        /// <param name="_Anchor">The corner, edge center or center of the frustum rectangle.</param>
        /// <param name="_Distance">The distance in front of <c>_Camera</c>, along its forward axis, in world units.</param>
        /// <returns>The world position of <c>_Anchor</c>.</returns>
        public static Vector3 GetFrustumPoint(this Camera _Camera, TextAnchor _Anchor, float _Distance)
        {
            var _viewportPoint = _Anchor.GetPivot();
            return _Camera.ViewportToWorldPoint(new Vector3(_viewportPoint.x, _viewportPoint.y, _Distance));
        }

        /// <summary>
        /// Fills <c>_Points</c> with the 4 corners, or the 4 edge centers, of the frustum rectangle at <c>_Distance</c> in front of <c>_Camera</c>. <br/>
        /// <i>Corners in the order of <see cref="Camera.CalculateFrustumCorners"/>: lower left, upper left, upper right, lower right.</i> <br/>
        /// <i>Edge centers in the order: left, upper, right, lower.</i>
        /// </summary>
        /// <param name="_Camera">The <see cref="Camera"/> whose frustum to use.</param>
        /// <param name="_Distance">The distance in front of <c>_Camera</c>, along its forward axis, in world units.</param>
        /// <param name="_Points">Receives the 4 world positions; must have a length of at least 4.</param>
        /// <param name="_EdgeCenters">True to return the centers of the edges, false to return the corners.</param>
        /// <exception cref="ArgumentException">When <c>_Points</c> is shorter than 4.</exception>
        public static void GetFrustumPoints(this Camera _Camera, float _Distance, Span<Vector3> _Points, bool _EdgeCenters = false)
        {
            if (_Points.Length < 4) throw new ArgumentException("Needs a length of at least 4.", nameof(_Points));

            for (var i = 0; i < 4; i++)
            {
                _Points[i] = _Camera.GetFrustumPoint(GetFrustumAnchor(i, _EdgeCenters), _Distance);
            }
        }

        /// <summary>
        /// Fills <c>_Points</c> with the points where the rays through the 4 corners, or the 4 edge centers, of the view of <c>_Camera</c> hit the horizontal plane at <c>_Height</c>. <br/>
        /// <i>Same order as <see cref="GetFrustumPoints"/>. Works for perspective and orthographic cameras.</i>
        /// </summary>
        /// <param name="_Camera">The <see cref="Camera"/> whose view to use.</param>
        /// <param name="_Height">The world y-position of the plane.</param>
        /// <param name="_Points">Receives the 4 world positions; must have a length of at least 4. Left incomplete on failure.</param>
        /// <param name="_EdgeCenters">True to use the centers of the edges, false to use the corners.</param>
        /// <returns>True if all 4 rays hit the plane, false if one is parallel to it or points away from it, e.g. a corner above the horizon.</returns>
        /// <exception cref="ArgumentException">When <c>_Points</c> is shorter than 4.</exception>
        public static bool TryGetFrustumPointsAtHeight(this Camera _Camera, float _Height, Span<Vector3> _Points, bool _EdgeCenters = false)
        {
            if (_Points.Length < 4) throw new ArgumentException("Needs a length of at least 4.", nameof(_Points));

            var _plane = new Plane(Vector3.up, new Vector3(0f, _Height, 0f));

            for (var i = 0; i < 4; i++)
            {
                var _viewportPoint = GetFrustumAnchor(i, _EdgeCenters).GetPivot();
                var _ray = _Camera.ViewportPointToRay(_viewportPoint);

                if (!_plane.Raycast(_ray, out var _enter))
                {
                    return false;
                }

                _Points[i] = _ray.GetPoint(_enter);
            }

            return true;
        }

        /// <summary>
        /// Returns the screen-space angle of the line from where <c>_WorldPosition</c> appears on screen to <c>_ScreenPoint</c>, e.g. to aim at the cursor. <br/>
        /// <i>Pass the cursor position of the input system you use, e.g. <c>Mouse.current.position.ReadValue()</c>.</i> <br/>
        /// <b>A <c>_WorldPosition</c> behind <c>_Camera</c> appears mirrored, so the angle is mirrored too.</b>
        /// </summary>
        /// <param name="_Camera">The <see cref="Camera"/> that sees <c>_WorldPosition</c>.</param>
        /// <param name="_WorldPosition">The world position the line starts at.</param>
        /// <param name="_ScreenPoint">The screen point the line ends at, in pixels.</param>
        /// <returns>The angle in degrees, counter-clockwise from the screen's right, in <c>[-180, 180]</c>.</returns>
        public static float ScreenAngleTo(this Camera _Camera, Vector3 _WorldPosition, Vector2 _ScreenPoint)
        {
            var _direction = _ScreenPoint - (Vector2)_Camera.WorldToScreenPoint(_WorldPosition);
            return Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
        }

        /// <summary>
        /// Returns the world-space width and height of the frustum rectangle at <c>_Distance</c> in front of <c>_Camera</c>. <br/>
        /// <i>Correct for physical cameras too, whatever their gate fit and lens shift.</i>
        /// </summary>
        /// <param name="_Camera">The <see cref="Camera"/> whose frustum to use.</param>
        /// <param name="_Distance">The distance in front of <c>_Camera</c>, along its forward axis, in world units; ignored by orthographic cameras.</param>
        /// <returns>The width in <see cref="Vector2.x"/> and the height in <see cref="Vector2.y"/>, in world units.</returns>
        public static Vector2 GetFrustumSize(this Camera _Camera, float _Distance)
        {
            // From the projection matrix, not fieldOfView and aspect: those don't describe the frustum of a physical camera with gate fit None, Horizontal or Fill.
            var _projection = _Camera.projectionMatrix;
            var _scale = _Camera.orthographic ? 2f : 2f * _Distance;

            return new Vector2(_scale / _projection.m00, _scale / _projection.m11);
        }

        /// <summary>
        /// Returns the <see cref="TextAnchor"/> of a frustum point by its index in <see cref="GetFrustumPoints"/>.
        /// </summary>
        /// <param name="_Index">The index, <c>0</c> to <c>3</c>.</param>
        /// <param name="_EdgeCenters">True for the edge centers, false for the corners.</param>
        /// <returns>The <see cref="TextAnchor"/> at <c>_Index</c>.</returns>
        private static TextAnchor GetFrustumAnchor(int _Index, bool _EdgeCenters) => _Index switch
        {
            0 => _EdgeCenters ? TextAnchor.MiddleLeft : TextAnchor.LowerLeft,
            1 => _EdgeCenters ? TextAnchor.UpperCenter : TextAnchor.UpperLeft,
            2 => _EdgeCenters ? TextAnchor.MiddleRight : TextAnchor.UpperRight,
            _ => _EdgeCenters ? TextAnchor.LowerCenter : TextAnchor.LowerRight
        };
        #endregion
    }
}
