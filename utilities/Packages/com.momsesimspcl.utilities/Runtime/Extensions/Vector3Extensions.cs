using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="Vector3"/>.
    /// </summary>
    public static class Vector3Extensions
    {
        #region Methods
        /// <summary>
        /// Checks whether at least one component of this <see cref="Vector3"/> is greater than the same component of <paramref name="_Other"/>.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to compare.</param>
        /// <param name="_Other">The <see cref="Vector3"/> to compare against.</param>
        /// <returns>True if <c>x</c>, <c>y</c> or <c>z</c> is greater, false otherwise.</returns>
        public static bool AnyGreaterThan(this Vector3 _Vector3, Vector3 _Other)
        {
            return _Vector3.x > _Other.x || _Vector3.y > _Other.y || _Vector3.z > _Other.z;
        }

        /// <summary>
        /// Checks whether at least one component of this <see cref="Vector3"/> is less than the same component of <paramref name="_Other"/>.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to compare.</param>
        /// <param name="_Other">The <see cref="Vector3"/> to compare against.</param>
        /// <returns>True if <c>x</c>, <c>y</c> or <c>z</c> is less, false otherwise.</returns>
        public static bool AnyLessThan(this Vector3 _Vector3, Vector3 _Other)
        {
            return _Vector3.x < _Other.x || _Vector3.y < _Other.y || _Vector3.z < _Other.z;
        }

        /// <summary>
        /// Returns the average of the three components.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to average.</param>
        /// <returns>The average of <c>x</c>, <c>y</c> and <c>z</c>.</returns>
        public static float Average(this Vector3 _Vector3)
        {
            return (_Vector3.x + _Vector3.y + _Vector3.z) / 3f;
        }

        /// <summary>
        /// Clamps each component of this <see cref="Vector3"/> between the matching components of <paramref name="_Min"/> and <paramref name="_Max"/>.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to clamp.</param>
        /// <param name="_Min">The lower bound per component.</param>
        /// <param name="_Max">The upper bound per component.</param>
        /// <returns><paramref name="_Vector3"/> with each component clamped.</returns>
        public static Vector3 Clamp(this Vector3 _Vector3, Vector3 _Min, Vector3 _Max)
        {
            return Vector3.Max(_Min, Vector3.Min(_Vector3, _Max));
        }

        /// <summary>
        /// Returns the largest <c>x</c>, <c>y</c> and <c>z</c> of all elements. <br/>
        /// <i>The components can come from different elements.</i> <br/>
        /// <b>Boxes the enumerator of struct collections such as <see cref="List{T}"/>; use the <see cref="ReadOnlySpan{T}"/> overload on hot paths.</b>
        /// </summary>
        /// <param name="_Vectors">The <see cref="Vector3"/>s to compare.</param>
        /// <returns>A <see cref="Vector3"/> made of the largest component on each axis.</returns>
        /// <exception cref="InvalidOperationException">When <paramref name="_Vectors"/> is empty.</exception>
        public static Vector3 ComponentMax(this IEnumerable<Vector3> _Vectors)
        {
            using var _enumerator = _Vectors.GetEnumerator();
            var _max = FirstOrThrow(_enumerator);

            while (_enumerator.MoveNext())
            {
                _max = Vector3.Max(_max, _enumerator.Current);
            }

            return _max;
        }

        /// <summary>
        /// Returns the largest <c>x</c>, <c>y</c> and <c>z</c> of all elements, without allocating. <br/>
        /// <i>The components can come from different elements.</i>
        /// </summary>
        /// <param name="_Vectors">The <see cref="Vector3"/>s to compare.</param>
        /// <returns>A <see cref="Vector3"/> made of the largest component on each axis.</returns>
        /// <exception cref="InvalidOperationException">When <paramref name="_Vectors"/> is empty.</exception>
        public static Vector3 ComponentMax(this ReadOnlySpan<Vector3> _Vectors)
        {
            var _max = FirstOrThrow(_Vectors);

            for (var i = 1; i < _Vectors.Length; i++)
            {
                _max = Vector3.Max(_max, _Vectors[i]);
            }

            return _max;
        }

        /// <summary>
        /// Returns the smallest <c>x</c>, <c>y</c> and <c>z</c> of all elements. <br/>
        /// <i>The components can come from different elements.</i> <br/>
        /// <b>Boxes the enumerator of struct collections such as <see cref="List{T}"/>; use the <see cref="ReadOnlySpan{T}"/> overload on hot paths.</b>
        /// </summary>
        /// <param name="_Vectors">The <see cref="Vector3"/>s to compare.</param>
        /// <returns>A <see cref="Vector3"/> made of the smallest component on each axis.</returns>
        /// <exception cref="InvalidOperationException">When <paramref name="_Vectors"/> is empty.</exception>
        public static Vector3 ComponentMin(this IEnumerable<Vector3> _Vectors)
        {
            using var _enumerator = _Vectors.GetEnumerator();
            var _min = FirstOrThrow(_enumerator);

            while (_enumerator.MoveNext())
            {
                _min = Vector3.Min(_min, _enumerator.Current);
            }

            return _min;
        }

        /// <summary>
        /// Returns the smallest <c>x</c>, <c>y</c> and <c>z</c> of all elements, without allocating. <br/>
        /// <i>The components can come from different elements.</i>
        /// </summary>
        /// <param name="_Vectors">The <see cref="Vector3"/>s to compare.</param>
        /// <returns>A <see cref="Vector3"/> made of the smallest component on each axis.</returns>
        /// <exception cref="InvalidOperationException">When <paramref name="_Vectors"/> is empty.</exception>
        public static Vector3 ComponentMin(this ReadOnlySpan<Vector3> _Vectors)
        {
            var _min = FirstOrThrow(_Vectors);

            for (var i = 1; i < _Vectors.Length; i++)
            {
                _min = Vector3.Min(_min, _Vectors[i]);
            }

            return _min;
        }

        /// <summary>
        /// Moves <paramref name="_Enumerator"/> to its first element and returns it.
        /// </summary>
        /// <param name="_Enumerator">The enumerator to read from.</param>
        /// <returns>The first element of <paramref name="_Enumerator"/>.</returns>
        /// <exception cref="InvalidOperationException">When <paramref name="_Enumerator"/> has no elements.</exception>
        private static Vector3 FirstOrThrow(IEnumerator<Vector3> _Enumerator)
        {
            return _Enumerator.MoveNext() ? _Enumerator.Current : throw new InvalidOperationException("The sequence contains no elements.");
        }

        /// <summary>
        /// Returns the first element of <paramref name="_Vectors"/>.
        /// </summary>
        /// <param name="_Vectors">The span to read from.</param>
        /// <returns>The first element of <paramref name="_Vectors"/>.</returns>
        /// <exception cref="InvalidOperationException">When <paramref name="_Vectors"/> is empty.</exception>
        private static Vector3 FirstOrThrow(ReadOnlySpan<Vector3> _Vectors)
        {
            return _Vectors.Length > 0 ? _Vectors[0] : throw new InvalidOperationException("The span contains no elements.");
        }

        /// <summary>
        /// Divides this <see cref="Vector3"/> component-wise by <paramref name="_Divisor"/>.
        /// </summary>
        /// <param name="_Vector3">The dividend.</param>
        /// <param name="_Divisor">The divisor per component.</param>
        /// <returns>Each component of <paramref name="_Vector3"/> divided by the same component of <paramref name="_Divisor"/>.</returns>
        public static Vector3 Divide(this Vector3 _Vector3, Vector3 _Divisor)
        {
            return new Vector3(_Vector3.x / _Divisor.x, _Vector3.y / _Divisor.y, _Vector3.z / _Divisor.z);
        }

        /// <summary>
        /// Divides the components on <paramref name="_Axis"/> by <paramref name="_Value"/>.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to change.</param>
        /// <param name="_Axis">The components to divide.</param>
        /// <param name="_Value">The divisor.</param>
        /// <returns><paramref name="_Vector3"/> with the components on <paramref name="_Axis"/> divided.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Axis"/> is not a defined <see cref="Axis"/> value.</exception>
        public static Vector3 Divide(this Vector3 _Vector3, Axis _Axis, float _Value) => _Axis switch
        {
            Axis.X => new Vector3(_Vector3.x / _Value, _Vector3.y, _Vector3.z),
            Axis.Y => new Vector3(_Vector3.x, _Vector3.y / _Value, _Vector3.z),
            Axis.Z => new Vector3(_Vector3.x, _Vector3.y, _Vector3.z / _Value),
            Axis.XY => new Vector3(_Vector3.x / _Value, _Vector3.y / _Value, _Vector3.z),
            Axis.XZ => new Vector3(_Vector3.x / _Value, _Vector3.y, _Vector3.z / _Value),
            Axis.YZ => new Vector3(_Vector3.x, _Vector3.y / _Value, _Vector3.z / _Value),
            Axis.XYZ => _Vector3 / _Value,
            _ => throw new ArgumentOutOfRangeException(nameof(_Axis), _Axis, null)
        };

        /// <summary>
        /// Returns only the components on <paramref name="_Axis"/>; the others are <c>0</c>.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to read.</param>
        /// <param name="_Axis">The components to keep.</param>
        /// <returns>A <see cref="Vector3"/> with the components on <paramref name="_Axis"/> and <c>0</c> elsewhere.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Axis"/> is not a defined <see cref="Axis"/> value.</exception>
        public static Vector3 Get(this Vector3 _Vector3, Axis _Axis) => _Axis switch
        {
            Axis.X => new Vector3(_Vector3.x, 0, 0),
            Axis.Y => new Vector3(0, _Vector3.y, 0),
            Axis.Z => new Vector3(0, 0, _Vector3.z),
            Axis.XY => new Vector3(_Vector3.x, _Vector3.y, 0),
            Axis.XZ => new Vector3(_Vector3.x, 0, _Vector3.z),
            Axis.YZ => new Vector3(0, _Vector3.y, _Vector3.z),
            Axis.XYZ => _Vector3,
            _ => throw new ArgumentOutOfRangeException(nameof(_Axis), _Axis, null)
        };

        /// <summary>
        /// Returns a Z rotation that turns a sprite at <paramref name="_Source"/> to face <paramref name="_Target"/>, ignoring Z. <br/>
        /// <i>Same as <see cref="Vector2Extensions.Get2DLookAtRotation"/>.</i>
        /// </summary>
        /// <param name="_Source">The position of the object to rotate.</param>
        /// <param name="_Target">The position to face.</param>
        /// <param name="_OffsetDegrees">
        /// Added to the angle. <br/>
        /// <i>The default <c>-90</c> is for a sprite that faces +Y; use <c>0</c> for one that faces +X.</i>
        /// </param>
        /// <param name="_DefaultRotation">Returned when both positions are the same on X and Y. <c>null</c> returns <see cref="Quaternion.identity"/>.</param>
        /// <returns>A rotation around Z that faces <paramref name="_Target"/>.</returns>
        public static Quaternion Get2DLookAtRotation(this Vector3 _Source, Vector3 _Target, float _OffsetDegrees = -90f, Quaternion? _DefaultRotation = null)
        {
            return ((Vector2)_Source).Get2DLookAtRotation(_Target, _OffsetDegrees, _DefaultRotation);
        }

        /// <summary>
        /// Returns a rotation that points <paramref name="_LocalAxis"/> of an object at <paramref name="_Source"/> towards <paramref name="_Target"/>. <br/>
        /// <i>When the direction is parallel to <paramref name="_Up"/>, a perpendicular up vector is chosen instead.</i>
        /// </summary>
        /// <param name="_Source">The position of the object to rotate.</param>
        /// <param name="_Target">The position to face.</param>
        /// <param name="_LocalAxis">The local axis that should face <paramref name="_Target"/>. <c>default</c> uses <see cref="Vector3.forward"/>.</param>
        /// <param name="_Up">The world up direction. <c>default</c> uses <see cref="Vector3.up"/>.</param>
        /// <param name="_DefaultRotation">Returned when both positions are the same. <c>null</c> returns <see cref="Quaternion.identity"/>.</param>
        /// <returns>A rotation that points <paramref name="_LocalAxis"/> at <paramref name="_Target"/>.</returns>
        public static Quaternion Get3DLookAtRotation(this Vector3 _Source, Vector3 _Target, Vector3 _LocalAxis = default, Vector3 _Up = default, Quaternion? _DefaultRotation = null)
        {
            var _direction = _Target - _Source;

            if (_direction.sqrMagnitude < Vector3.kEpsilon * Vector3.kEpsilon)
            {
                return _DefaultRotation ?? Quaternion.identity;
            }

            _direction.Normalize();
            _LocalAxis = _LocalAxis == default ? Vector3.forward : _LocalAxis.normalized;
            _Up = _Up == default ? Vector3.up : _Up.normalized;

            if (Mathf.Abs(Vector3.Dot(_direction, _Up)) > .9999f)
            {
                // Check the length before normalizing: the cross product of parallel vectors is zero and would normalize to NaN.
                var _perpendicular = Vector3.Cross(_direction, Vector3.right);

                if (_perpendicular.sqrMagnitude < .01f)
                {
                    _perpendicular = Vector3.Cross(_direction, Vector3.forward);
                }

                _Up = _perpendicular.normalized;
            }

            var _lookRotation = Quaternion.LookRotation(_direction, _Up);
            var _axisAlignment = Quaternion.Inverse(Quaternion.LookRotation(_LocalAxis, _Up));

            return _lookRotation * _axisAlignment;
        }

        /// <summary>
        /// Returns the point on a circle around this <see cref="Vector3"/>, in the plane perpendicular to <paramref name="_Normal"/>. <br/>
        /// <i>Angle <c>0</c> points along the first basis vector of <see cref="math.orthonormal_basis(float3, out float3, out float3)"/> for the normalized <paramref name="_Normal"/>.</i>
        /// </summary>
        /// <param name="_Center">The center of the circle.</param>
        /// <param name="_Normal">The normal of the circle's plane. Must not be zero.</param>
        /// <param name="_Radius">The radius of the circle.</param>
        /// <param name="_AngleDegrees">The angle in degrees around <paramref name="_Normal"/>.</param>
        /// <returns>The point at <paramref name="_AngleDegrees"/> on the circle.</returns>
        /// <exception cref="ArgumentException">When <paramref name="_Normal"/> is zero.</exception>
        public static Vector3 GetPointAround(this Vector3 _Center, Vector3 _Normal, float _Radius, float _AngleDegrees)
        {
            if (_Normal == Vector3.zero)
            {
                throw new ArgumentException("The normal can't be zero.", nameof(_Normal));
            }

            math.orthonormal_basis(math.normalize(_Normal), out var _tangent, out var _bitangent);
            var _radians = _AngleDegrees * Mathf.Deg2Rad;
            Vector3 _offset = _Radius * (Mathf.Cos(_radians) * _tangent + Mathf.Sin(_radians) * _bitangent);

            return _Center + _offset;
        }

        /// <summary>
        /// Checks whether this position has moved from <paramref name="_Origin"/> past a fraction of the way to <paramref name="_Target"/>, measured along the line between them. <br/>
        /// <i>Sideways movement doesn't count. When <paramref name="_Origin"/> equals <paramref name="_Target"/>, the result is always <c>true</c>.</i>
        /// </summary>
        /// <param name="_Position">The current position.</param>
        /// <param name="_Origin">The start of the movement.</param>
        /// <param name="_Target">The end of the movement.</param>
        /// <param name="_Fraction">The fraction of the way that counts as reached: <c>1</c> is the target, <c>.5f</c> halfway.</param>
        /// <returns>True if the projected progress is at least <paramref name="_Fraction"/>, false otherwise.</returns>
        public static bool HasReachedTarget(this Vector3 _Position, Vector3 _Origin, Vector3 _Target, float _Fraction = 1f)
        {
            var _direction = _Target - _Origin;
            return Vector3.Dot(_Position - _Origin, _direction) >= _Fraction * _direction.sqrMagnitude;
        }

        /// <summary>
        /// Returns the largest of the three components.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to read.</param>
        /// <returns>The largest of <c>x</c>, <c>y</c> and <c>z</c>.</returns>
        public static float Max(this Vector3 _Vector3)
        {
            return Mathf.Max(_Vector3.x, Mathf.Max(_Vector3.y, _Vector3.z));
        }

        /// <summary>
        /// Returns the point halfway between this <see cref="Vector3"/> and <paramref name="_Other"/>.
        /// </summary>
        /// <param name="_Vector3">The first point.</param>
        /// <param name="_Other">The second point.</param>
        /// <returns>The midpoint of both points.</returns>
        public static Vector3 MidPoint(this Vector3 _Vector3, Vector3 _Other)
        {
            return (_Vector3 + _Other) * .5f;
        }

        /// <summary>
        /// Subtracts <paramref name="_Value"/> from all three components.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to change.</param>
        /// <param name="_Value">The value to subtract.</param>
        /// <returns><paramref name="_Vector3"/> with <paramref name="_Value"/> subtracted from <c>x</c>, <c>y</c> and <c>z</c>.</returns>
        public static Vector3 Minus(this Vector3 _Vector3, float _Value)
        {
            return new Vector3(_Vector3.x - _Value, _Vector3.y - _Value, _Vector3.z - _Value);
        }

        /// <summary>
        /// Subtracts <paramref name="_Value"/> from the components on <paramref name="_Axis"/>.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to change.</param>
        /// <param name="_Axis">The components to change.</param>
        /// <param name="_Value">The value to subtract.</param>
        /// <returns><paramref name="_Vector3"/> with <paramref name="_Value"/> subtracted on <paramref name="_Axis"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Axis"/> is not a defined <see cref="Axis"/> value.</exception>
        public static Vector3 Minus(this Vector3 _Vector3, Axis _Axis, float _Value)
        {
            return _Vector3.Plus(_Axis, -_Value);
        }

        /// <summary>
        /// Multiplies the components on <paramref name="_Axis"/> by <paramref name="_Value"/>.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to change.</param>
        /// <param name="_Axis">The components to multiply.</param>
        /// <param name="_Value">The factor.</param>
        /// <returns><paramref name="_Vector3"/> with the components on <paramref name="_Axis"/> multiplied.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Axis"/> is not a defined <see cref="Axis"/> value.</exception>
        public static Vector3 Multiply(this Vector3 _Vector3, Axis _Axis, float _Value) => _Axis switch
        {
            Axis.X => new Vector3(_Vector3.x * _Value, _Vector3.y, _Vector3.z),
            Axis.Y => new Vector3(_Vector3.x, _Vector3.y * _Value, _Vector3.z),
            Axis.Z => new Vector3(_Vector3.x, _Vector3.y, _Vector3.z * _Value),
            Axis.XY => new Vector3(_Vector3.x * _Value, _Vector3.y * _Value, _Vector3.z),
            Axis.XZ => new Vector3(_Vector3.x * _Value, _Vector3.y, _Vector3.z * _Value),
            Axis.YZ => new Vector3(_Vector3.x, _Vector3.y * _Value, _Vector3.z * _Value),
            Axis.XYZ => _Vector3 * _Value,
            _ => throw new ArgumentOutOfRangeException(nameof(_Axis), _Axis, null)
        };

        /// <summary>
        /// Returns the vector from this point to <paramref name="_Target"/>. <br/>
        /// <i>Not normalized: its length is the distance between both points.</i>
        /// </summary>
        /// <param name="_Origin">The start point.</param>
        /// <param name="_Target">The end point.</param>
        /// <returns><paramref name="_Target"/> - <paramref name="_Origin"/>.</returns>
        public static Vector3 OffsetTo(this Vector3 _Origin, Vector3 _Target)
        {
            return _Target - _Origin;
        }

        /// <summary>
        /// Applies <paramref name="_Operation"/> with <paramref name="_Value"/> to the components on <paramref name="_Axis"/>. <br/>
        /// <i>For operations chosen in the inspector.</i>
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to change.</param>
        /// <param name="_Operation">The <see cref="Utilities.Operation"/> to apply.</param>
        /// <param name="_Axis">The components to change.</param>
        /// <param name="_Value">The operand.</param>
        /// <returns><paramref name="_Vector3"/> with the operation applied on <paramref name="_Axis"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Operation"/> or <paramref name="_Axis"/> is not defined.</exception>
        public static Vector3 Operation(this Vector3 _Vector3, Operation _Operation, Axis _Axis, float _Value) => _Operation switch
        {
            Utilities.Operation.Add => _Vector3.Plus(_Axis, _Value),
            Utilities.Operation.Subtract => _Vector3.Minus(_Axis, _Value),
            Utilities.Operation.Multiply => _Vector3.Multiply(_Axis, _Value),
            Utilities.Operation.Divide => _Vector3.Divide(_Axis, _Value),
            _ => throw new ArgumentOutOfRangeException(nameof(_Operation), _Operation, null)
        };

        /// <summary>
        /// Applies <paramref name="_Operation"/> component-wise with <paramref name="_Values"/>. <br/>
        /// <i>For operations chosen in the inspector.</i>
        /// </summary>
        /// <param name="_Vector3">The left operand.</param>
        /// <param name="_Operation">The <see cref="Utilities.Operation"/> to apply.</param>
        /// <param name="_Values">The right operand per component.</param>
        /// <returns>The component-wise result.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Operation"/> is not defined.</exception>
        public static Vector3 Operation(this Vector3 _Vector3, Operation _Operation, Vector3 _Values) => _Operation switch
        {
            Utilities.Operation.Add => _Vector3 + _Values,
            Utilities.Operation.Subtract => _Vector3 - _Values,
            Utilities.Operation.Multiply => Vector3.Scale(_Vector3, _Values),
            Utilities.Operation.Divide => _Vector3.Divide(_Values),
            _ => throw new ArgumentOutOfRangeException(nameof(_Operation), _Operation, null)
        };

        /// <summary>
        /// Oscillates around this <see cref="Vector3"/>: adds <see cref="OscillationSettings.Evaluate"/> at <paramref name="_Time"/> on all three axes. <br/>
        /// <i>Pass the time in; nothing is read from <see cref="Time"/>. Call it every frame on the original value, not on the previous result.</i>
        /// </summary>
        /// <param name="_Vector3">The original value to oscillate around.</param>
        /// <param name="_Time">Seconds since the oscillation started.</param>
        /// <param name="_Settings">Speed, amplitude, frequency, noise, fade-in and direction.</param>
        /// <returns><paramref name="_Vector3"/> plus the oscillation offset.</returns>
        public static Vector3 Oscillate(this Vector3 _Vector3, float _Time, in OscillationSettings _Settings)
        {
            return _Vector3 + _Settings.Evaluate(_Time);
        }

        /// <summary>
        /// Adds <paramref name="_Value"/> to all three components.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to change.</param>
        /// <param name="_Value">The value to add.</param>
        /// <returns><paramref name="_Vector3"/> with <paramref name="_Value"/> added to <c>x</c>, <c>y</c> and <c>z</c>.</returns>
        public static Vector3 Plus(this Vector3 _Vector3, float _Value)
        {
            return new Vector3(_Vector3.x + _Value, _Vector3.y + _Value, _Vector3.z + _Value);
        }

        /// <summary>
        /// Adds <paramref name="_Value"/> to the components on <paramref name="_Axis"/>.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to change.</param>
        /// <param name="_Axis">The components to change.</param>
        /// <param name="_Value">The value to add.</param>
        /// <returns><paramref name="_Vector3"/> with <paramref name="_Value"/> added on <paramref name="_Axis"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Axis"/> is not a defined <see cref="Axis"/> value.</exception>
        public static Vector3 Plus(this Vector3 _Vector3, Axis _Axis, float _Value) => _Axis switch
        {
            Axis.X => new Vector3(_Vector3.x + _Value, _Vector3.y, _Vector3.z),
            Axis.Y => new Vector3(_Vector3.x, _Vector3.y + _Value, _Vector3.z),
            Axis.Z => new Vector3(_Vector3.x, _Vector3.y, _Vector3.z + _Value),
            Axis.XY => new Vector3(_Vector3.x + _Value, _Vector3.y + _Value, _Vector3.z),
            Axis.XZ => new Vector3(_Vector3.x + _Value, _Vector3.y, _Vector3.z + _Value),
            Axis.YZ => new Vector3(_Vector3.x, _Vector3.y + _Value, _Vector3.z + _Value),
            Axis.XYZ => _Vector3.Plus(_Value),
            _ => throw new ArgumentOutOfRangeException(nameof(_Axis), _Axis, null)
        };

        /// <summary>
        /// Returns the heading in degrees from this point to <paramref name="_Target"/> on the XY plane, with Y pointing down as in screen and GUI space. Z is ignored. <br/>
        /// <i>Unlike <see cref="Vector3.Angle"/>, this is not the angle between two directions: <c>0</c> points to +X, positive angles turn towards -Y.</i>
        /// </summary>
        /// <param name="_Origin">The start point.</param>
        /// <param name="_Target">The point to head towards.</param>
        /// <returns>The heading in degrees, from <c>-180</c> to <c>180</c>.</returns>
        public static float ScreenHeadingTo(this Vector3 _Origin, Vector3 _Target)
        {
            return ((Vector2)_Origin).ScreenHeadingTo(_Target);
        }

        /// <summary>
        /// Sets the components on <paramref name="_Axis"/> to <paramref name="_Value"/>.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to change.</param>
        /// <param name="_Axis">The components to set.</param>
        /// <param name="_Value">The value to set.</param>
        /// <returns><paramref name="_Vector3"/> with <paramref name="_Value"/> on <paramref name="_Axis"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Axis"/> is not a defined <see cref="Axis"/> value.</exception>
        public static Vector3 Set(this Vector3 _Vector3, Axis _Axis, float _Value) => _Axis switch
        {
            Axis.X => new Vector3(_Value, _Vector3.y, _Vector3.z),
            Axis.Y => new Vector3(_Vector3.x, _Value, _Vector3.z),
            Axis.Z => new Vector3(_Vector3.x, _Vector3.y, _Value),
            Axis.XY => new Vector3(_Value, _Value, _Vector3.z),
            Axis.XZ => new Vector3(_Value, _Vector3.y, _Value),
            Axis.YZ => new Vector3(_Vector3.x, _Value, _Value),
            Axis.XYZ => new Vector3(_Value, _Value, _Value),
            _ => throw new ArgumentOutOfRangeException(nameof(_Axis), _Axis, null)
        };

        /// <summary>
        /// Copies the components on <paramref name="_Axis"/> from <paramref name="_Source"/>.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to change.</param>
        /// <param name="_Axis">The components to copy.</param>
        /// <param name="_Source">The <see cref="Vector3"/> to copy the components from.</param>
        /// <returns><paramref name="_Vector3"/> with the components of <paramref name="_Source"/> on <paramref name="_Axis"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Axis"/> is not a defined <see cref="Axis"/> value.</exception>
        public static Vector3 Set(this Vector3 _Vector3, Axis _Axis, Vector3 _Source) => _Axis switch
        {
            Axis.X => new Vector3(_Source.x, _Vector3.y, _Vector3.z),
            Axis.Y => new Vector3(_Vector3.x, _Source.y, _Vector3.z),
            Axis.Z => new Vector3(_Vector3.x, _Vector3.y, _Source.z),
            Axis.XY => new Vector3(_Source.x, _Source.y, _Vector3.z),
            Axis.XZ => new Vector3(_Source.x, _Vector3.y, _Source.z),
            Axis.YZ => new Vector3(_Vector3.x, _Source.y, _Source.z),
            Axis.XYZ => _Source,
            _ => throw new ArgumentOutOfRangeException(nameof(_Axis), _Axis, null)
        };

        /// <summary>
        /// Returns this <see cref="Vector3"/> with a different <see cref="Vector3.x"/>.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to copy.</param>
        /// <param name="_X">The new <see cref="Vector3.x"/>.</param>
        /// <returns>A copy of <paramref name="_Vector3"/> with <see cref="Vector3.x"/> set to <paramref name="_X"/>.</returns>
        public static Vector3 WithX(this Vector3 _Vector3, float _X)
        {
            _Vector3.x = _X;
            return _Vector3;
        }

        /// <summary>
        /// Returns this <see cref="Vector3"/> with a different <see cref="Vector3.y"/>.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to copy.</param>
        /// <param name="_Y">The new <see cref="Vector3.y"/>.</param>
        /// <returns>A copy of <paramref name="_Vector3"/> with <see cref="Vector3.y"/> set to <paramref name="_Y"/>.</returns>
        public static Vector3 WithY(this Vector3 _Vector3, float _Y)
        {
            _Vector3.y = _Y;
            return _Vector3;
        }

        /// <summary>
        /// Returns this <see cref="Vector3"/> with a different <see cref="Vector3.z"/>.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to copy.</param>
        /// <param name="_Z">The new <see cref="Vector3.z"/>.</param>
        /// <returns>A copy of <paramref name="_Vector3"/> with <see cref="Vector3.z"/> set to <paramref name="_Z"/>.</returns>
        public static Vector3 WithZ(this Vector3 _Vector3, float _Z)
        {
            _Vector3.z = _Z;
            return _Vector3;
        }

        /// <summary>
        /// Returns this <see cref="Vector3"/> with a different <see cref="Vector3.x"/> and <see cref="Vector3.y"/>.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to copy.</param>
        /// <param name="_X">The new <see cref="Vector3.x"/>.</param>
        /// <param name="_Y">The new <see cref="Vector3.y"/>.</param>
        /// <returns>A copy of <paramref name="_Vector3"/> with the new <c>x</c> and <c>y</c>.</returns>
        public static Vector3 WithXY(this Vector3 _Vector3, float _X, float _Y)
        {
            _Vector3.x = _X;
            _Vector3.y = _Y;
            return _Vector3;
        }

        /// <summary>
        /// Returns this <see cref="Vector3"/> with <see cref="Vector3.x"/> and <see cref="Vector3.y"/> set to the same value.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to copy.</param>
        /// <param name="_Value">The new <c>x</c> and <c>y</c>.</param>
        /// <returns>A copy of <paramref name="_Vector3"/> with <c>x</c> and <c>y</c> set to <paramref name="_Value"/>.</returns>
        public static Vector3 WithXY(this Vector3 _Vector3, float _Value)
        {
            return _Vector3.WithXY(_Value, _Value);
        }

        /// <summary>
        /// Returns this <see cref="Vector3"/> with a different <see cref="Vector3.x"/> and <see cref="Vector3.z"/>.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to copy.</param>
        /// <param name="_X">The new <see cref="Vector3.x"/>.</param>
        /// <param name="_Z">The new <see cref="Vector3.z"/>.</param>
        /// <returns>A copy of <paramref name="_Vector3"/> with the new <c>x</c> and <c>z</c>.</returns>
        public static Vector3 WithXZ(this Vector3 _Vector3, float _X, float _Z)
        {
            _Vector3.x = _X;
            _Vector3.z = _Z;
            return _Vector3;
        }

        /// <summary>
        /// Returns this <see cref="Vector3"/> with <see cref="Vector3.x"/> and <see cref="Vector3.z"/> set to the same value.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to copy.</param>
        /// <param name="_Value">The new <c>x</c> and <c>z</c>.</param>
        /// <returns>A copy of <paramref name="_Vector3"/> with <c>x</c> and <c>z</c> set to <paramref name="_Value"/>.</returns>
        public static Vector3 WithXZ(this Vector3 _Vector3, float _Value)
        {
            return _Vector3.WithXZ(_Value, _Value);
        }

        /// <summary>
        /// Returns this <see cref="Vector3"/> with a different <see cref="Vector3.y"/> and <see cref="Vector3.z"/>.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to copy.</param>
        /// <param name="_Y">The new <see cref="Vector3.y"/>.</param>
        /// <param name="_Z">The new <see cref="Vector3.z"/>.</param>
        /// <returns>A copy of <paramref name="_Vector3"/> with the new <c>y</c> and <c>z</c>.</returns>
        public static Vector3 WithYZ(this Vector3 _Vector3, float _Y, float _Z)
        {
            _Vector3.y = _Y;
            _Vector3.z = _Z;
            return _Vector3;
        }

        /// <summary>
        /// Returns this <see cref="Vector3"/> with <see cref="Vector3.y"/> and <see cref="Vector3.z"/> set to the same value.
        /// </summary>
        /// <param name="_Vector3">The <see cref="Vector3"/> to copy.</param>
        /// <param name="_Value">The new <c>y</c> and <c>z</c>.</param>
        /// <returns>A copy of <paramref name="_Vector3"/> with <c>y</c> and <c>z</c> set to <paramref name="_Value"/>.</returns>
        public static Vector3 WithYZ(this Vector3 _Vector3, float _Value)
        {
            return _Vector3.WithYZ(_Value, _Value);
        }
        #endregion
    }
}
