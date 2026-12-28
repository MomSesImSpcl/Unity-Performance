using System;
using System.Diagnostics;
using Unity.Mathematics;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Draws wireframe shapes with <see cref="Debug.DrawLine(Vector3, Vector3, Color, float, bool)"/>. <br/>
    /// <i>The lines show in the Scene view, and in the Game view with Gizmos on.</i> <br/>
    /// <b>Every method is <see cref="ConditionalAttribute"/> on <c>UNITY_EDITOR</c>: calls, including their arguments, are compiled out of player builds.</b>
    /// </summary>
    public static class DebugDraw
    {
        #region Methods
        /// <summary>
        /// Draws an angle around <c>_Normal</c>: a red circle, a blue line from the center to the point at <c>_AngleDegrees</c>, and a green sphere at that point.
        /// </summary>
        /// <param name="_Center">The center of the circle.</param>
        /// <param name="_Normal">The normal of the circle's plane. Must not be zero.</param>
        /// <param name="_Radius">The radius of the circle.</param>
        /// <param name="_AngleDegrees">The angle in degrees, measured as in <see cref="Vector3Extensions.GetPointAround"/>.</param>
        /// <param name="_Duration">How long the lines stay visible, in seconds; <c>0</c> draws them for one frame.</param>
        [Conditional("UNITY_EDITOR")]
        public static void Angle(Vector3 _Center, Vector3 _Normal, float _Radius, float _AngleDegrees, float _Duration = 1f)
        {
            var _point = _Center.GetPointAround(_Normal, _Radius, _AngleDegrees);

            Circle(_Center, _Normal, _Radius, Color.red, _Duration);
            Sphere(_point, .5f, Color.green, _Duration);
            Debug.DrawLine(_Center, _point, Color.blue, _Duration);
        }

        /// <summary>
        /// Draws a closed circle around <c>_Normal</c> from <c>_Segments</c> lines.
        /// </summary>
        /// <param name="_Center">The center of the circle.</param>
        /// <param name="_Normal">The normal of the circle's plane. Must not be zero.</param>
        /// <param name="_Radius">The radius of the circle.</param>
        /// <param name="_Color">The color of the lines.</param>
        /// <param name="_Duration">How long the lines stay visible, in seconds; <c>0</c> draws them for one frame.</param>
        /// <param name="_Segments">The number of lines; at least <c>3</c>.</param>
        /// <exception cref="ArgumentException">When <c>_Normal</c> is zero.</exception>
        /// <exception cref="ArgumentOutOfRangeException">When <c>_Segments</c> is less than <c>3</c>.</exception>
        [Conditional("UNITY_EDITOR")]
        public static void Circle(Vector3 _Center, Vector3 _Normal, float _Radius, Color _Color, float _Duration = 1f, int _Segments = 64)
        {
            if (_Normal == Vector3.zero)
            {
                throw new ArgumentException("The normal can't be zero.", nameof(_Normal));
            }

            if (_Segments < 3)
            {
                throw new ArgumentOutOfRangeException(nameof(_Segments), _Segments, "A circle needs at least 3 segments.");
            }

            math.orthonormal_basis(math.normalize(_Normal), out var _tangent, out var _bitangent);
            Vector3 _u = _tangent * _Radius;
            Vector3 _v = _bitangent * _Radius;
            var _step = 2f * Mathf.PI / _Segments;
            var _previous = _Center + _u;

            for (var i = 1; i <= _Segments; i++)
            {
                var _next = _Center + Mathf.Cos(i * _step) * _u + Mathf.Sin(i * _step) * _v;
                Debug.DrawLine(_previous, _next, _Color, _Duration);
                _previous = _next;
            }
        }

        /// <summary>
        /// Draws a red wireframe sphere with a radius of <c>1</c> for one second.
        /// </summary>
        /// <param name="_Center">The center of the sphere.</param>
        [Conditional("UNITY_EDITOR")]
        public static void Sphere(Vector3 _Center)
        {
            Sphere(_Center, 1f, Color.red);
        }

        /// <summary>
        /// Draws a wireframe sphere as three circles around the world X, Y and Z axes, like <see cref="Gizmos.DrawWireSphere"/>.
        /// </summary>
        /// <param name="_Center">The center of the sphere.</param>
        /// <param name="_Radius">The radius of the sphere.</param>
        /// <param name="_Color">The color of the lines.</param>
        /// <param name="_Duration">How long the lines stay visible, in seconds; <c>0</c> draws them for one frame.</param>
        /// <param name="_Segments">The number of lines per circle; at least <c>3</c>.</param>
        [Conditional("UNITY_EDITOR")]
        public static void Sphere(Vector3 _Center, float _Radius, Color _Color, float _Duration = 1f, int _Segments = 32)
        {
            Circle(_Center, Vector3.right, _Radius, _Color, _Duration, _Segments);
            Circle(_Center, Vector3.up, _Radius, _Color, _Duration, _Segments);
            Circle(_Center, Vector3.forward, _Radius, _Color, _Duration, _Segments);
        }

        /// <summary>
        /// Draws a wireframe sphere at each position.
        /// </summary>
        /// <param name="_Centers">The centers of the spheres.</param>
        /// <param name="_Radius">The radius of the spheres.</param>
        /// <param name="_Color">The color of the lines.</param>
        /// <param name="_Duration">How long the lines stay visible, in seconds; <c>0</c> draws them for one frame.</param>
        /// <param name="_Segments">The number of lines per circle; at least <c>3</c>.</param>
        [Conditional("UNITY_EDITOR")]
        public static void Spheres(ReadOnlySpan<Vector3> _Centers, float _Radius, Color _Color, float _Duration = 1f, int _Segments = 32)
        {
            foreach (var _center in _Centers)
            {
                Sphere(_center, _Radius, _Color, _Duration, _Segments);
            }
        }

        /// <summary>
        /// Draws a closed quadrilateral through four corners, in the order given.
        /// </summary>
        /// <param name="_A">The first corner.</param>
        /// <param name="_B">The second corner.</param>
        /// <param name="_C">The third corner.</param>
        /// <param name="_D">The fourth corner.</param>
        /// <param name="_Color">The color of the lines.</param>
        /// <param name="_Duration">How long the lines stay visible, in seconds; <c>0</c> draws them for one frame.</param>
        [Conditional("UNITY_EDITOR")]
        public static void Quad(Vector3 _A, Vector3 _B, Vector3 _C, Vector3 _D, Color _Color, float _Duration = 1f)
        {
            Debug.DrawLine(_A, _B, _Color, _Duration);
            Debug.DrawLine(_B, _C, _Color, _Duration);
            Debug.DrawLine(_C, _D, _Color, _Duration);
            Debug.DrawLine(_D, _A, _Color, _Duration);
        }

        /// <summary>
        /// Draws the outline of a <see cref="Rect"/> in the XY plane at depth <c>_Z</c>.
        /// </summary>
        /// <param name="_Rect">The <see cref="Rect"/> to draw.</param>
        /// <param name="_Color">The color of the lines.</param>
        /// <param name="_Duration">How long the lines stay visible, in seconds; <c>0</c> draws them for one frame.</param>
        /// <param name="_Z">The Z coordinate of the outline.</param>
        [Conditional("UNITY_EDITOR")]
        public static void Rect(Rect _Rect, Color _Color, float _Duration = 1f, float _Z = 0f)
        {
            Quad(new Vector3(_Rect.xMin, _Rect.yMin, _Z), new Vector3(_Rect.xMax, _Rect.yMin, _Z), new Vector3(_Rect.xMax, _Rect.yMax, _Z), new Vector3(_Rect.xMin, _Rect.yMax, _Z), _Color, _Duration);
        }
        #endregion
    }
}
