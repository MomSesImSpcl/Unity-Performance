using UnityEngine;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// Holds an <see cref="Optional{T}"/> in an asset, for <see cref="DataTests"/>. <br/>
    /// <i>In its own file, so Unity can find its script when it loads the asset.</i>
    /// </summary>
    internal sealed class OptionalHolder : ScriptableObject
    {
        /// <summary>
        /// The optional to serialize; v4 had a <c>Float4Parameter</c> here.
        /// </summary>
        [SerializeField] internal Optional<Vector4> offset;
    }
}
