using UnityEngine;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// Holds an <see cref="InterfaceReference{T}"/> in an asset, for <see cref="DataTests.InterfaceReference_LoadsV4FieldName"/>. <br/>
    /// <i>In its own file, so Unity can find its script when it loads the asset.</i>
    /// </summary>
    internal sealed class InterfaceReferenceHolder : ScriptableObject
    {
        /// <summary>
        /// The reference to serialize.
        /// </summary>
        public InterfaceReference<ScriptableObject> reference;
    }
}
