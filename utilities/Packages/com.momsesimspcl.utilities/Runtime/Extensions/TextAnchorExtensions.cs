using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="TextAnchor"/>, used as the 9 anchor points of any rectangle (corners, edge centers and the center).
    /// </summary>
    public static class TextAnchorExtensions
    {
        #region Methods
        /// <summary>
        /// Returns the direction from the center of a rectangle towards <c>_Anchor</c>. <br/>
        /// <i>Diagonal directions are not normalized; their length is √2.</i>
        /// </summary>
        /// <param name="_Anchor">The <see cref="TextAnchor"/> to get the direction to.</param>
        /// <returns>The direction with components in <c>{-1, 0, 1}</c>; <see cref="Vector2.zero"/> for <see cref="TextAnchor.MiddleCenter"/>.</returns>
        public static Vector2 GetDirection(this TextAnchor _Anchor) => _Anchor switch
        {
            TextAnchor.UpperLeft    => new Vector2(-1,  1),
            TextAnchor.UpperCenter  => new Vector2( 0,  1),
            TextAnchor.UpperRight   => new Vector2( 1,  1),
            TextAnchor.MiddleLeft   => new Vector2(-1,  0),
            TextAnchor.MiddleRight  => new Vector2( 1,  0),
            TextAnchor.LowerLeft    => new Vector2(-1, -1),
            TextAnchor.LowerCenter  => new Vector2( 0, -1),
            TextAnchor.LowerRight   => new Vector2( 1, -1),
            _                       => Vector2.zero
        };

        /// <summary>
        /// Returns the normalized position of <c>_Anchor</c> inside a rectangle, <c>(0, 0)</c> at the lower left and <c>(1, 1)</c> at the upper right. <br/>
        /// <i>Usable as a <see cref="RectTransform.pivot"/>, an anchor or a viewport point.</i>
        /// </summary>
        /// <param name="_Anchor">The <see cref="TextAnchor"/> to get the position of.</param>
        /// <returns>The normalized position; <see cref="Vector2.zero"/> for a value outside the enum.</returns>
        public static Vector2 GetPivot(this TextAnchor _Anchor) => _Anchor switch
        {
            TextAnchor.UpperLeft    => new Vector2(0,   1),
            TextAnchor.UpperCenter  => new Vector2(.5f, 1),
            TextAnchor.UpperRight   => new Vector2(1,   1),
            TextAnchor.MiddleLeft   => new Vector2(0,   .5f),
            TextAnchor.MiddleCenter => new Vector2(.5f, .5f),
            TextAnchor.MiddleRight  => new Vector2(1,   .5f),
            TextAnchor.LowerLeft    => new Vector2(0,   0),
            TextAnchor.LowerCenter  => new Vector2(.5f, 0),
            TextAnchor.LowerRight   => new Vector2(1,   0),
            _                       => Vector2.zero
        };

        /// <summary>
        /// Returns the euler angles, around the z-axis, that turn something pointing up so it points towards <c>_Anchor</c>. <br/>
        /// <i><see cref="TextAnchor.UpperCenter"/> and <see cref="TextAnchor.MiddleCenter"/> give <see cref="Vector3.zero"/>.</i>
        /// </summary>
        /// <param name="_Anchor">The <see cref="TextAnchor"/> to point towards.</param>
        /// <returns>The euler angles in degrees, only <see cref="Vector3.z"/> set.</returns>
        public static Vector3 GetRotation(this TextAnchor _Anchor) => _Anchor switch
        {
            TextAnchor.UpperLeft    => new Vector3(0, 0, 45),
            TextAnchor.UpperRight   => new Vector3(0, 0, -45),
            TextAnchor.MiddleLeft   => new Vector3(0, 0, 90),
            TextAnchor.MiddleRight  => new Vector3(0, 0, -90),
            TextAnchor.LowerLeft    => new Vector3(0, 0, 135),
            TextAnchor.LowerCenter  => new Vector3(0, 0, 180),
            TextAnchor.LowerRight   => new Vector3(0, 0, -135),
            _                       => Vector3.zero
        };

        /// <summary>
        /// Checks if <c>_Anchor</c> is one of the 4 corners.
        /// </summary>
        /// <param name="_Anchor">The <see cref="TextAnchor"/> to check.</param>
        /// <returns>True if <c>_Anchor</c> is <see cref="TextAnchor.UpperLeft"/>, <see cref="TextAnchor.UpperRight"/>, <see cref="TextAnchor.LowerLeft"/> or <see cref="TextAnchor.LowerRight"/>, false otherwise.</returns>
        public static bool IsDiagonal(this TextAnchor _Anchor) => _Anchor
            is TextAnchor.UpperLeft or TextAnchor.UpperRight or TextAnchor.LowerLeft or TextAnchor.LowerRight;
        #endregion
    }
}
