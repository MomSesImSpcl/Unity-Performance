using System;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// One or more of the axes X, Y and Z, for vector and quaternion operations. <br/>
    /// <i>Combinations are bit flags: <c>Axis.XY == (Axis.X | Axis.Y)</c>, so <c>(_Axis &amp; Axis.Y) != 0</c> tests for one axis.</i>
    /// </summary>
    [Flags]
    public enum Axis
    {
        /// <summary>
        /// The X axis.
        /// </summary>
        X = 1,
        /// <summary>
        /// The Y axis.
        /// </summary>
        Y = 2,
        /// <summary>
        /// The X and Y axes.
        /// </summary>
        XY = X | Y,
        /// <summary>
        /// The Z axis.
        /// </summary>
        Z = 4,
        /// <summary>
        /// The X and Z axes.
        /// </summary>
        XZ = X | Z,
        /// <summary>
        /// The Y and Z axes.
        /// </summary>
        YZ = Y | Z,
        /// <summary>
        /// All three axes.
        /// </summary>
        XYZ = X | Y | Z
    }
}
