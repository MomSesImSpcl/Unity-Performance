using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="Material"/>. <br/>
    /// <i>Prefer the <see cref="int"/> id overloads with a <c>static readonly int</c> from <see cref="Shader.PropertyToID"/>; the <see cref="string"/> overloads hash the name on every call.</i>
    /// </summary>
    public static class MaterialExtensions
    {
        #region Methods
        /// <summary>
        /// Gets the value of an <c>Integer</c> property. <br/>
        /// <b>Legacy ShaderLab <c>Int</c> properties are floats: read them with <see cref="TryGetFloat(Material, int, out float)"/>.</b>
        /// </summary>
        /// <param name="_Material">The <see cref="Material"/> to read.</param>
        /// <param name="_PropertyId">The id of the property.</param>
        /// <param name="_Value">The value; <c>0</c> when the method returns false.</param>
        /// <returns>True if the <see cref="Material"/> has an <c>Integer</c> property with this id, false otherwise.</returns>
        public static bool TryGetInt(this Material _Material, int _PropertyId, out int _Value)
        {
            var _found = _Material.HasInteger(_PropertyId);
            _Value = _found ? _Material.GetInteger(_PropertyId) : 0;
            return _found;
        }

        /// <inheritdoc cref="TryGetInt(Material, int, out int)"/>
        /// <param name="_Material">The <see cref="Material"/> to read.</param>
        /// <param name="_PropertyName">The name of the property.</param>
        /// <param name="_Value">The value; <c>0</c> when the method returns false.</param>
        public static bool TryGetInt(this Material _Material, string _PropertyName, out int _Value)
        {
            return _Material.TryGetInt(Shader.PropertyToID(_PropertyName), out _Value);
        }

        /// <summary>
        /// Gets the value of a <c>Float</c>, <c>Range</c> or legacy <c>Int</c> property.
        /// </summary>
        /// <param name="_Material">The <see cref="Material"/> to read.</param>
        /// <param name="_PropertyId">The id of the property.</param>
        /// <param name="_Value">The value; <c>0</c> when the method returns false.</param>
        /// <returns>True if the <see cref="Material"/> has a float property with this id, false otherwise.</returns>
        public static bool TryGetFloat(this Material _Material, int _PropertyId, out float _Value)
        {
            var _found = _Material.HasFloat(_PropertyId);
            _Value = _found ? _Material.GetFloat(_PropertyId) : 0f;
            return _found;
        }

        /// <inheritdoc cref="TryGetFloat(Material, int, out float)"/>
        /// <param name="_Material">The <see cref="Material"/> to read.</param>
        /// <param name="_PropertyName">The name of the property.</param>
        /// <param name="_Value">The value; <c>0</c> when the method returns false.</param>
        public static bool TryGetFloat(this Material _Material, string _PropertyName, out float _Value)
        {
            return _Material.TryGetFloat(Shader.PropertyToID(_PropertyName), out _Value);
        }

        /// <summary>
        /// Gets the value of a <c>Color</c> property.
        /// </summary>
        /// <param name="_Material">The <see cref="Material"/> to read.</param>
        /// <param name="_PropertyId">The id of the property.</param>
        /// <param name="_Value">The value; <c>default</c> when the method returns false.</param>
        /// <returns>True if the <see cref="Material"/> has a color property with this id, false otherwise.</returns>
        public static bool TryGetColor(this Material _Material, int _PropertyId, out Color _Value)
        {
            var _found = _Material.HasColor(_PropertyId);
            _Value = _found ? _Material.GetColor(_PropertyId) : default;
            return _found;
        }

        /// <inheritdoc cref="TryGetColor(Material, int, out Color)"/>
        /// <param name="_Material">The <see cref="Material"/> to read.</param>
        /// <param name="_PropertyName">The name of the property.</param>
        /// <param name="_Value">The value; <c>default</c> when the method returns false.</param>
        public static bool TryGetColor(this Material _Material, string _PropertyName, out Color _Value)
        {
            return _Material.TryGetColor(Shader.PropertyToID(_PropertyName), out _Value);
        }
        #endregion
    }
}
