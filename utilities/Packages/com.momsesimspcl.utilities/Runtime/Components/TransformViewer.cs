using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Shows every position and rotation value of its <see cref="Transform"/> in the Inspector, read-only and live: world and local position, rotation as quaternion and as signed and unsigned Euler angles, and the corners of a <see cref="RectTransform"/>. <br/>
    /// <i>Stores nothing; the values are computed by its editor. Editor-only, see <see cref="EditorComponent"/>.</i>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TransformViewer : EditorComponent { }
}
