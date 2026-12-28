#if MOMSESIMSPCL_PARTICLESYSTEM
using System;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="ParticleSystem.ColorOverLifetimeModule"/>. <br/>
    /// <i>Both keep the <see cref="ParticleSystem.MinMaxGradient.mode"/>. <see cref="Gradient.colorKeys"/> allocates a new array per read, so keep them off per-frame paths.</i>
    /// </summary>
    public static class ColorOverLifetimeExtensions
    {
        #region Methods
        /// <summary>
        /// Sets every color of the module to <c>_Color</c>, keeping the alpha keys: the color(s) in <see cref="ParticleSystemGradientMode.Color"/> and <see cref="ParticleSystemGradientMode.TwoColors"/>, every color key in the gradient modes.
        /// </summary>
        /// <param name="_Module">The <see cref="ParticleSystem.ColorOverLifetimeModule"/> to change.</param>
        /// <param name="_Color">The new color.</param>
        public static void SetColors(this ParticleSystem.ColorOverLifetimeModule _Module, Color _Color)
        {
            var _minMaxGradient = _Module.color;

            switch (_minMaxGradient.mode)
            {
                case ParticleSystemGradientMode.Color:
                    _minMaxGradient.color = _Color;
                    break;
                case ParticleSystemGradientMode.TwoColors:
                    _minMaxGradient.colorMin = _Color;
                    _minMaxGradient.colorMax = _Color;
                    break;
                case ParticleSystemGradientMode.TwoGradients:
                    SetColorKeys(_minMaxGradient.gradientMin, -1, _Color);
                    SetColorKeys(_minMaxGradient.gradientMax, -1, _Color);
                    break;
                default:
                    SetColorKeys(_minMaxGradient.gradient, -1, _Color);
                    break;
            }

            _Module.color = _minMaxGradient;
        }

        /// <summary>
        /// Sets the color key at <c>_Index</c> to <c>_Color</c>, in both gradients for <see cref="ParticleSystemGradientMode.TwoGradients"/>.
        /// </summary>
        /// <param name="_Module">The <see cref="ParticleSystem.ColorOverLifetimeModule"/> to change.</param>
        /// <param name="_Index">The index in <see cref="Gradient.colorKeys"/>.</param>
        /// <param name="_Color">The new color.</param>
        /// <exception cref="InvalidOperationException">When the mode is <see cref="ParticleSystemGradientMode.Color"/> or <see cref="ParticleSystemGradientMode.TwoColors"/>, which have no keys.</exception>
        /// <exception cref="ArgumentOutOfRangeException">When a gradient has no key at <c>_Index</c>.</exception>
        public static void SetColor(this ParticleSystem.ColorOverLifetimeModule _Module, int _Index, Color _Color)
        {
            var _minMaxGradient = _Module.color;

            switch (_minMaxGradient.mode)
            {
                case ParticleSystemGradientMode.Color:
                case ParticleSystemGradientMode.TwoColors:
                    throw new InvalidOperationException($"Mode {_minMaxGradient.mode} has no color keys.");
                case ParticleSystemGradientMode.TwoGradients:
                    SetColorKeys(_minMaxGradient.gradientMin, _Index, _Color);
                    SetColorKeys(_minMaxGradient.gradientMax, _Index, _Color);
                    break;
                default:
                    SetColorKeys(_minMaxGradient.gradient, _Index, _Color);
                    break;
            }

            _Module.color = _minMaxGradient;
        }

        /// <summary>
        /// Sets one or every color key of a <see cref="Gradient"/>.
        /// </summary>
        /// <param name="_Gradient">The <see cref="Gradient"/> to change.</param>
        /// <param name="_Index">The index of the key to set; <c>-1</c> for every key.</param>
        /// <param name="_Color">The new color.</param>
        /// <exception cref="ArgumentOutOfRangeException">When <c>_Gradient</c> has no key at <c>_Index</c>.</exception>
        private static void SetColorKeys(Gradient _Gradient, int _Index, Color _Color)
        {
            var _colorKeys = _Gradient.colorKeys;

            if (_Index == -1)
            {
                for (var i = 0; i < _colorKeys.Length; i++)
                {
                    _colorKeys[i].color = _Color;
                }
            }
            else if ((uint)_Index < (uint)_colorKeys.Length)
            {
                _colorKeys[_Index].color = _Color;
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(_Index), _Index, $"The gradient has {_colorKeys.Length} color keys.");
            }

            _Gradient.colorKeys = _colorKeys;
        }
        #endregion
    }
}
#endif
