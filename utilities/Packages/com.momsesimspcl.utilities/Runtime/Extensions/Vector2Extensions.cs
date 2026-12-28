using System;
using System.Collections.Generic;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="Vector2"/>.
    /// </summary>
    public static class Vector2Extensions
    {
        #region Methods
        /// <summary>
        /// Returns the average of <see cref="Vector2.x"/> and <see cref="Vector2.y"/>.
        /// </summary>
        /// <param name="_Vector2">The <see cref="Vector2"/> to average.</param>
        /// <returns>The average of both components of <paramref name="_Vector2"/>.</returns>
        public static float Average(this Vector2 _Vector2)
        {
            return (_Vector2.x + _Vector2.y) * .5f;
        }

        /// <summary>
        /// Clamps both components of this <see cref="Vector2"/> between the same bounds.
        /// </summary>
        /// <param name="_Vector2">The <see cref="Vector2"/> to clamp.</param>
        /// <param name="_Min">The lower bound for both components.</param>
        /// <param name="_Max">The upper bound for both components.</param>
        /// <returns><paramref name="_Vector2"/> with each component clamped between <paramref name="_Min"/> and <paramref name="_Max"/>.</returns>
        public static Vector2 Clamp(this Vector2 _Vector2, float _Min, float _Max)
        {
            return new Vector2(Mathf.Clamp(_Vector2.x, _Min, _Max), Mathf.Clamp(_Vector2.y, _Min, _Max));
        }

        /// <summary>
        /// Clamps each component of this <see cref="Vector2"/> between the matching components of <paramref name="_Min"/> and <paramref name="_Max"/>.
        /// </summary>
        /// <param name="_Vector2">The <see cref="Vector2"/> to clamp.</param>
        /// <param name="_Min">The lower bound per component.</param>
        /// <param name="_Max">The upper bound per component.</param>
        /// <returns><paramref name="_Vector2"/> with each component clamped.</returns>
        public static Vector2 Clamp(this Vector2 _Vector2, Vector2 _Min, Vector2 _Max)
        {
            return Vector2.Max(_Min, Vector2.Min(_Vector2, _Max));
        }

        /// <summary>
        /// Returns the largest <see cref="Vector2.x"/> and the largest <see cref="Vector2.y"/> of all elements. <br/>
        /// <i>The components can come from different elements.</i> <br/>
        /// <b>Boxes the enumerator of struct collections such as <see cref="List{T}"/>; use the <see cref="ReadOnlySpan{T}"/> overload on hot paths.</b>
        /// </summary>
        /// <param name="_Vectors">The <see cref="Vector2"/>s to compare.</param>
        /// <returns>A <see cref="Vector2"/> made of the largest component on each axis.</returns>
        /// <exception cref="InvalidOperationException">When <paramref name="_Vectors"/> is empty.</exception>
        public static Vector2 ComponentMax(this IEnumerable<Vector2> _Vectors)
        {
            using var _enumerator = _Vectors.GetEnumerator();
            var _max = FirstOrThrow(_enumerator);

            while (_enumerator.MoveNext())
            {
                _max = Vector2.Max(_max, _enumerator.Current);
            }

            return _max;
        }

        /// <summary>
        /// Returns the largest <see cref="Vector2.x"/> and the largest <see cref="Vector2.y"/> of all elements, without allocating. <br/>
        /// <i>The components can come from different elements.</i>
        /// </summary>
        /// <param name="_Vectors">The <see cref="Vector2"/>s to compare.</param>
        /// <returns>A <see cref="Vector2"/> made of the largest component on each axis.</returns>
        /// <exception cref="InvalidOperationException">When <paramref name="_Vectors"/> is empty.</exception>
        public static Vector2 ComponentMax(this ReadOnlySpan<Vector2> _Vectors)
        {
            var _max = FirstOrThrow(_Vectors);

            for (var i = 1; i < _Vectors.Length; i++)
            {
                _max = Vector2.Max(_max, _Vectors[i]);
            }

            return _max;
        }

        /// <summary>
        /// Returns the smallest <see cref="Vector2.x"/> and the smallest <see cref="Vector2.y"/> of all elements. <br/>
        /// <i>The components can come from different elements.</i> <br/>
        /// <b>Boxes the enumerator of struct collections such as <see cref="List{T}"/>; use the <see cref="ReadOnlySpan{T}"/> overload on hot paths.</b>
        /// </summary>
        /// <param name="_Vectors">The <see cref="Vector2"/>s to compare.</param>
        /// <returns>A <see cref="Vector2"/> made of the smallest component on each axis.</returns>
        /// <exception cref="InvalidOperationException">When <paramref name="_Vectors"/> is empty.</exception>
        public static Vector2 ComponentMin(this IEnumerable<Vector2> _Vectors)
        {
            using var _enumerator = _Vectors.GetEnumerator();
            var _min = FirstOrThrow(_enumerator);

            while (_enumerator.MoveNext())
            {
                _min = Vector2.Min(_min, _enumerator.Current);
            }

            return _min;
        }

        /// <summary>
        /// Returns the smallest <see cref="Vector2.x"/> and the smallest <see cref="Vector2.y"/> of all elements, without allocating. <br/>
        /// <i>The components can come from different elements.</i>
        /// </summary>
        /// <param name="_Vectors">The <see cref="Vector2"/>s to compare.</param>
        /// <returns>A <see cref="Vector2"/> made of the smallest component on each axis.</returns>
        /// <exception cref="InvalidOperationException">When <paramref name="_Vectors"/> is empty.</exception>
        public static Vector2 ComponentMin(this ReadOnlySpan<Vector2> _Vectors)
        {
            var _min = FirstOrThrow(_Vectors);

            for (var i = 1; i < _Vectors.Length; i++)
            {
                _min = Vector2.Min(_min, _Vectors[i]);
            }

            return _min;
        }

        /// <summary>
        /// Moves <paramref name="_Enumerator"/> to its first element and returns it.
        /// </summary>
        /// <param name="_Enumerator">The enumerator to read from.</param>
        /// <returns>The first element of <paramref name="_Enumerator"/>.</returns>
        /// <exception cref="InvalidOperationException">When <paramref name="_Enumerator"/> has no elements.</exception>
        private static Vector2 FirstOrThrow(IEnumerator<Vector2> _Enumerator)
        {
            return _Enumerator.MoveNext() ? _Enumerator.Current : throw new InvalidOperationException("The sequence contains no elements.");
        }

        /// <summary>
        /// Returns the first element of <paramref name="_Vectors"/>.
        /// </summary>
        /// <param name="_Vectors">The span to read from.</param>
        /// <returns>The first element of <paramref name="_Vectors"/>.</returns>
        /// <exception cref="InvalidOperationException">When <paramref name="_Vectors"/> is empty.</exception>
        private static Vector2 FirstOrThrow(ReadOnlySpan<Vector2> _Vectors)
        {
            return _Vectors.Length > 0 ? _Vectors[0] : throw new InvalidOperationException("The span contains no elements.");
        }

        /// <summary>
        /// Divides this <see cref="Vector2"/> component-wise by <paramref name="_Divisor"/>.
        /// </summary>
        /// <param name="_Vector2">The dividend.</param>
        /// <param name="_Divisor">The divisor per component.</param>
        /// <returns>(<paramref name="_Vector2"/>.x / <paramref name="_Divisor"/>.x, <paramref name="_Vector2"/>.y / <paramref name="_Divisor"/>.y).</returns>
        public static Vector2 Divide(this Vector2 _Vector2, Vector2 _Divisor)
        {
            return new Vector2(_Vector2.x / _Divisor.x, _Vector2.y / _Divisor.y);
        }

        /// <summary>
        /// Divides the components on <paramref name="_Axis"/> by <paramref name="_Value"/>.
        /// </summary>
        /// <param name="_Vector2">The <see cref="Vector2"/> to change.</param>
        /// <param name="_Axis"><see cref="Axis.X"/>, <see cref="Axis.Y"/> or <see cref="Axis.XY"/>.</param>
        /// <param name="_Value">The divisor.</param>
        /// <returns><paramref name="_Vector2"/> with the components on <paramref name="_Axis"/> divided.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Axis"/> contains <see cref="Axis.Z"/>.</exception>
        public static Vector2 Divide(this Vector2 _Vector2, Axis _Axis, float _Value) => _Axis switch
        {
            Axis.X => new Vector2(_Vector2.x / _Value, _Vector2.y),
            Axis.Y => new Vector2(_Vector2.x, _Vector2.y / _Value),
            Axis.XY => new Vector2(_Vector2.x / _Value, _Vector2.y / _Value),
            _ => throw new ArgumentOutOfRangeException(nameof(_Axis), _Axis, null)
        };

        /// <summary>
        /// Returns only the components on <paramref name="_Axis"/>; the others are <c>0</c>.
        /// </summary>
        /// <param name="_Vector2">The <see cref="Vector2"/> to read.</param>
        /// <param name="_Axis"><see cref="Axis.X"/>, <see cref="Axis.Y"/> or <see cref="Axis.XY"/>.</param>
        /// <returns>A <see cref="Vector2"/> with the components on <paramref name="_Axis"/> and <c>0</c> elsewhere.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Axis"/> contains <see cref="Axis.Z"/>.</exception>
        public static Vector2 Get(this Vector2 _Vector2, Axis _Axis) => _Axis switch
        {
            Axis.X => new Vector2(_Vector2.x, 0),
            Axis.Y => new Vector2(0, _Vector2.y),
            Axis.XY => _Vector2,
            _ => throw new ArgumentOutOfRangeException(nameof(_Axis), _Axis, null)
        };

        /// <summary>
        /// Returns a Z rotation that turns a sprite at <paramref name="_Source"/> to face <paramref name="_Target"/>.
        /// </summary>
        /// <param name="_Source">The position of the object to rotate.</param>
        /// <param name="_Target">The position to face.</param>
        /// <param name="_OffsetDegrees">
        /// Added to the angle. <br/>
        /// <i>The default <c>-90</c> is for a sprite that faces +Y; use <c>0</c> for one that faces +X.</i>
        /// </param>
        /// <param name="_DefaultRotation">Returned when both positions are the same. <c>null</c> returns <see cref="Quaternion.identity"/>.</param>
        /// <returns>A rotation around Z that faces <paramref name="_Target"/>.</returns>
        public static Quaternion Get2DLookAtRotation(this Vector2 _Source, Vector2 _Target, float _OffsetDegrees = -90f, Quaternion? _DefaultRotation = null)
        {
            var _direction = _Target - _Source;

            if (_direction.sqrMagnitude < Vector3.kEpsilon * Vector3.kEpsilon)
            {
                return _DefaultRotation ?? Quaternion.identity;
            }

            var _angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;

            return Quaternion.Euler(0f, 0f, _angle + _OffsetDegrees);
        }

        /// <summary>
        /// Returns the point on a circle around this <see cref="Vector2"/>.
        /// </summary>
        /// <param name="_Center">The center of the circle.</param>
        /// <param name="_Radius">The radius of the circle.</param>
        /// <param name="_AngleDegrees">The angle in degrees, counter-clockwise from +X.</param>
        /// <returns>The point at <paramref name="_AngleDegrees"/> on the circle.</returns>
        public static Vector2 GetPointAround(this Vector2 _Center, float _Radius, float _AngleDegrees)
        {
            var _radians = _AngleDegrees * Mathf.Deg2Rad;
            return _Center + _Radius * new Vector2(Mathf.Cos(_radians), Mathf.Sin(_radians));
        }

        /// <summary>
        /// Checks whether at least one component of this <see cref="Vector2"/> is greater than the same component of <paramref name="_Other"/>.
        /// </summary>
        /// <param name="_Vector2">The <see cref="Vector2"/> to compare.</param>
        /// <param name="_Other">The <see cref="Vector2"/> to compare against.</param>
        /// <returns>True if <c>x</c> or <c>y</c> is greater, false otherwise.</returns>
        public static bool AnyGreaterThan(this Vector2 _Vector2, Vector2 _Other)
        {
            return _Vector2.x > _Other.x || _Vector2.y > _Other.y;
        }

        /// <summary>
        /// Checks whether at least one component of this <see cref="Vector2"/> is less than the same component of <paramref name="_Other"/>.
        /// </summary>
        /// <param name="_Vector2">The <see cref="Vector2"/> to compare.</param>
        /// <param name="_Other">The <see cref="Vector2"/> to compare against.</param>
        /// <returns>True if <c>x</c> or <c>y</c> is less, false otherwise.</returns>
        public static bool AnyLessThan(this Vector2 _Vector2, Vector2 _Other)
        {
            return _Vector2.x < _Other.x || _Vector2.y < _Other.y;
        }

        /// <summary>
        /// Returns the point halfway between this <see cref="Vector2"/> and <paramref name="_Other"/>.
        /// </summary>
        /// <param name="_Vector2">The first point.</param>
        /// <param name="_Other">The second point.</param>
        /// <returns>The midpoint of both points.</returns>
        public static Vector2 MidPoint(this Vector2 _Vector2, Vector2 _Other)
        {
            return (_Vector2 + _Other) * .5f;
        }

        /// <summary>
        /// Subtracts <paramref name="_Value"/> from both components.
        /// </summary>
        /// <param name="_Vector2">The <see cref="Vector2"/> to change.</param>
        /// <param name="_Value">The value to subtract.</param>
        /// <returns><paramref name="_Vector2"/> with <paramref name="_Value"/> subtracted from <c>x</c> and <c>y</c>.</returns>
        public static Vector2 Minus(this Vector2 _Vector2, float _Value)
        {
            return new Vector2(_Vector2.x - _Value, _Vector2.y - _Value);
        }

        /// <summary>
        /// Subtracts <paramref name="_Value"/> from the components on <paramref name="_Axis"/>.
        /// </summary>
        /// <param name="_Vector2">The <see cref="Vector2"/> to change.</param>
        /// <param name="_Axis"><see cref="Axis.X"/>, <see cref="Axis.Y"/> or <see cref="Axis.XY"/>.</param>
        /// <param name="_Value">The value to subtract.</param>
        /// <returns><paramref name="_Vector2"/> with <paramref name="_Value"/> subtracted on <paramref name="_Axis"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Axis"/> contains <see cref="Axis.Z"/>.</exception>
        public static Vector2 Minus(this Vector2 _Vector2, Axis _Axis, float _Value) => _Axis switch
        {
            Axis.X => new Vector2(_Vector2.x - _Value, _Vector2.y),
            Axis.Y => new Vector2(_Vector2.x, _Vector2.y - _Value),
            Axis.XY => new Vector2(_Vector2.x - _Value, _Vector2.y - _Value),
            _ => throw new ArgumentOutOfRangeException(nameof(_Axis), _Axis, null)
        };

        /// <summary>
        /// Multiplies the components on <paramref name="_Axis"/> by <paramref name="_Value"/>.
        /// </summary>
        /// <param name="_Vector2">The <see cref="Vector2"/> to change.</param>
        /// <param name="_Axis"><see cref="Axis.X"/>, <see cref="Axis.Y"/> or <see cref="Axis.XY"/>.</param>
        /// <param name="_Value">The factor.</param>
        /// <returns><paramref name="_Vector2"/> with the components on <paramref name="_Axis"/> multiplied.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Axis"/> contains <see cref="Axis.Z"/>.</exception>
        public static Vector2 Multiply(this Vector2 _Vector2, Axis _Axis, float _Value) => _Axis switch
        {
            Axis.X => new Vector2(_Vector2.x * _Value, _Vector2.y),
            Axis.Y => new Vector2(_Vector2.x, _Vector2.y * _Value),
            Axis.XY => new Vector2(_Vector2.x * _Value, _Vector2.y * _Value),
            _ => throw new ArgumentOutOfRangeException(nameof(_Axis), _Axis, null)
        };

        /// <summary>
        /// Returns the vector from this point to <paramref name="_Target"/>. <br/>
        /// <i>Not normalized: its length is the distance between both points.</i>
        /// </summary>
        /// <param name="_Origin">The start point.</param>
        /// <param name="_Target">The end point.</param>
        /// <returns><paramref name="_Target"/> - <paramref name="_Origin"/>.</returns>
        public static Vector2 OffsetTo(this Vector2 _Origin, Vector2 _Target)
        {
            return _Target - _Origin;
        }

        /// <summary>
        /// Applies <paramref name="_Operation"/> with <paramref name="_Value"/> to the components on <paramref name="_Axis"/>. <br/>
        /// <i>For operations chosen in the inspector.</i>
        /// </summary>
        /// <param name="_Vector2">The <see cref="Vector2"/> to change.</param>
        /// <param name="_Operation">The <see cref="Utilities.Operation"/> to apply.</param>
        /// <param name="_Axis"><see cref="Axis.X"/>, <see cref="Axis.Y"/> or <see cref="Axis.XY"/>.</param>
        /// <param name="_Value">The operand.</param>
        /// <returns><paramref name="_Vector2"/> with the operation applied on <paramref name="_Axis"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Operation"/> is not defined, or <paramref name="_Axis"/> contains <see cref="Axis.Z"/>.</exception>
        public static Vector2 Operation(this Vector2 _Vector2, Operation _Operation, Axis _Axis, float _Value) => _Operation switch
        {
            Utilities.Operation.Add => _Vector2.Plus(_Axis, _Value),
            Utilities.Operation.Subtract => _Vector2.Minus(_Axis, _Value),
            Utilities.Operation.Multiply => _Vector2.Multiply(_Axis, _Value),
            Utilities.Operation.Divide => _Vector2.Divide(_Axis, _Value),
            _ => throw new ArgumentOutOfRangeException(nameof(_Operation), _Operation, null)
        };

        /// <summary>
        /// Applies <paramref name="_Operation"/> component-wise with <paramref name="_Values"/>. <br/>
        /// <i>For operations chosen in the inspector.</i>
        /// </summary>
        /// <param name="_Vector2">The left operand.</param>
        /// <param name="_Operation">The <see cref="Utilities.Operation"/> to apply.</param>
        /// <param name="_Values">The right operand per component.</param>
        /// <returns>The component-wise result.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Operation"/> is not defined.</exception>
        public static Vector2 Operation(this Vector2 _Vector2, Operation _Operation, Vector2 _Values) => _Operation switch
        {
            Utilities.Operation.Add => _Vector2 + _Values,
            Utilities.Operation.Subtract => _Vector2 - _Values,
            Utilities.Operation.Multiply => Vector2.Scale(_Vector2, _Values),
            Utilities.Operation.Divide => _Vector2.Divide(_Values),
            _ => throw new ArgumentOutOfRangeException(nameof(_Operation), _Operation, null)
        };

        /// <summary>
        /// Oscillates around this <see cref="Vector2"/>: adds <see cref="OscillationSettings.Evaluate"/> at <paramref name="_Time"/>, using its X and Y axes. <br/>
        /// <i>Pass the time in; nothing is read from <see cref="Time"/>. Call it every frame on the original value, not on the previous result.</i>
        /// </summary>
        /// <param name="_Vector2">The original value to oscillate around.</param>
        /// <param name="_Time">Seconds since the oscillation started.</param>
        /// <param name="_Settings">Speed, amplitude, frequency, noise, fade-in and direction.</param>
        /// <returns><paramref name="_Vector2"/> plus the oscillation offset.</returns>
        public static Vector2 Oscillate(this Vector2 _Vector2, float _Time, in OscillationSettings _Settings)
        {
            return _Vector2 + (Vector2)_Settings.Evaluate(_Time);
        }

        /// <summary>
        /// Adds <paramref name="_Value"/> to both components.
        /// </summary>
        /// <param name="_Vector2">The <see cref="Vector2"/> to change.</param>
        /// <param name="_Value">The value to add.</param>
        /// <returns><paramref name="_Vector2"/> with <paramref name="_Value"/> added to <c>x</c> and <c>y</c>.</returns>
        public static Vector2 Plus(this Vector2 _Vector2, float _Value)
        {
            return new Vector2(_Vector2.x + _Value, _Vector2.y + _Value);
        }

        /// <summary>
        /// Adds <paramref name="_Value"/> to the components on <paramref name="_Axis"/>.
        /// </summary>
        /// <param name="_Vector2">The <see cref="Vector2"/> to change.</param>
        /// <param name="_Axis"><see cref="Axis.X"/>, <see cref="Axis.Y"/> or <see cref="Axis.XY"/>.</param>
        /// <param name="_Value">The value to add.</param>
        /// <returns><paramref name="_Vector2"/> with <paramref name="_Value"/> added on <paramref name="_Axis"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Axis"/> contains <see cref="Axis.Z"/>.</exception>
        public static Vector2 Plus(this Vector2 _Vector2, Axis _Axis, float _Value) => _Axis switch
        {
            Axis.X => new Vector2(_Vector2.x + _Value, _Vector2.y),
            Axis.Y => new Vector2(_Vector2.x, _Vector2.y + _Value),
            Axis.XY => new Vector2(_Vector2.x + _Value, _Vector2.y + _Value),
            _ => throw new ArgumentOutOfRangeException(nameof(_Axis), _Axis, null)
        };

        /// <summary>
        /// Returns the heading in degrees from this point to <paramref name="_Target"/>, with Y pointing down as in screen and GUI space. <br/>
        /// <i>Unlike <see cref="Vector2.Angle"/>, this is not the angle between two directions: <c>0</c> points to +X, positive angles turn towards -Y.</i>
        /// </summary>
        /// <param name="_Origin">The start point.</param>
        /// <param name="_Target">The point to head towards.</param>
        /// <returns>The heading in degrees, from <c>-180</c> to <c>180</c>.</returns>
        public static float ScreenHeadingTo(this Vector2 _Origin, Vector2 _Target)
        {
            var _offset = _Target - _Origin;
            return Mathf.Atan2(-_offset.y, _offset.x) * Mathf.Rad2Deg;
        }

        /// <summary>
        /// Sets the components on <paramref name="_Axis"/> to <paramref name="_Value"/>.
        /// </summary>
        /// <param name="_Vector2">The <see cref="Vector2"/> to change.</param>
        /// <param name="_Axis"><see cref="Axis.X"/>, <see cref="Axis.Y"/> or <see cref="Axis.XY"/>.</param>
        /// <param name="_Value">The value to set.</param>
        /// <returns><paramref name="_Vector2"/> with <paramref name="_Value"/> on <paramref name="_Axis"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Axis"/> contains <see cref="Axis.Z"/>.</exception>
        public static Vector2 Set(this Vector2 _Vector2, Axis _Axis, float _Value) => _Axis switch
        {
            Axis.X => new Vector2(_Value, _Vector2.y),
            Axis.Y => new Vector2(_Vector2.x, _Value),
            Axis.XY => new Vector2(_Value, _Value),
            _ => throw new ArgumentOutOfRangeException(nameof(_Axis), _Axis, null)
        };

        /// <summary>
        /// Copies the components on <paramref name="_Axis"/> from <paramref name="_Source"/>.
        /// </summary>
        /// <param name="_Vector2">The <see cref="Vector2"/> to change.</param>
        /// <param name="_Axis"><see cref="Axis.X"/>, <see cref="Axis.Y"/> or <see cref="Axis.XY"/>.</param>
        /// <param name="_Source">The <see cref="Vector2"/> to copy the components from.</param>
        /// <returns><paramref name="_Vector2"/> with the components of <paramref name="_Source"/> on <paramref name="_Axis"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="_Axis"/> contains <see cref="Axis.Z"/>.</exception>
        public static Vector2 Set(this Vector2 _Vector2, Axis _Axis, Vector2 _Source) => _Axis switch
        {
            Axis.X => new Vector2(_Source.x, _Vector2.y),
            Axis.Y => new Vector2(_Vector2.x, _Source.y),
            Axis.XY => _Source,
            _ => throw new ArgumentOutOfRangeException(nameof(_Axis), _Axis, null)
        };

        /// <summary>
        /// Returns this <see cref="Vector2"/> with a different <see cref="Vector2.x"/>.
        /// </summary>
        /// <param name="_Vector2">The <see cref="Vector2"/> to copy.</param>
        /// <param name="_X">The new <see cref="Vector2.x"/>.</param>
        /// <returns>A copy of <paramref name="_Vector2"/> with <see cref="Vector2.x"/> set to <paramref name="_X"/>.</returns>
        public static Vector2 WithX(this Vector2 _Vector2, float _X)
        {
            _Vector2.x = _X;
            return _Vector2;
        }

        /// <summary>
        /// Returns this <see cref="Vector2"/> with a different <see cref="Vector2.y"/>.
        /// </summary>
        /// <param name="_Vector2">The <see cref="Vector2"/> to copy.</param>
        /// <param name="_Y">The new <see cref="Vector2.y"/>.</param>
        /// <returns>A copy of <paramref name="_Vector2"/> with <see cref="Vector2.y"/> set to <paramref name="_Y"/>.</returns>
        public static Vector2 WithY(this Vector2 _Vector2, float _Y)
        {
            _Vector2.y = _Y;
            return _Vector2;
        }
        #endregion
    }
}
