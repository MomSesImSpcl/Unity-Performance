#if MOMSESIMSPCL_ANIMATION
using System;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="Animator"/>.
    /// </summary>
    public static class AnimatorExtensions
    {
        #region Methods
        /// <summary>
        /// Converts a parameter name to its hash, checking in the editor that <c>_Animator</c> has the parameter. <br/>
        /// <i>Call it once and keep the result in a <c>static readonly int</c> or a field; the check is skipped in builds.</i>
        /// </summary>
        /// <param name="_Animator">The <see cref="Animator"/> that has the parameter.</param>
        /// <param name="_ParameterName">The name of the parameter.</param>
        /// <returns>The hash, as <see cref="Animator.StringToHash"/> returns it.</returns>
        /// <exception cref="ArgumentException">In the editor, when <c>_Animator</c> has no parameter named <c>_ParameterName</c>.</exception>
        public static int ParameterNameToHash(this Animator _Animator, string _ParameterName)
        {
#if UNITY_EDITOR
            ValidateParameter(_Animator, _ParameterName);
#endif
            return Animator.StringToHash(_ParameterName);
        }

        /// <summary>
        /// Converts a state name to its hash and finds its layer, checking in the editor that the layer and state exist. <br/>
        /// <i>Call it once and keep the results in fields; the check is skipped in builds.</i> <br/>
        /// <b><c>_Animator</c> must be initialized (<see cref="Animator.isInitialized"/>, i.e. active): until then it reports no layers.</b>
        /// </summary>
        /// <param name="_Animator">The <see cref="Animator"/> that has the state.</param>
        /// <param name="_LayerName">The name of the layer that has the state.</param>
        /// <param name="_StateName">The name of the state.</param>
        /// <param name="_LayerIndex">The index of the layer; <c>-1</c> in a build when the layer doesn't exist.</param>
        /// <returns>The hash, as <see cref="Animator.StringToHash"/> returns it.</returns>
        /// <exception cref="ArgumentException">In the editor, when the layer or the state doesn't exist.</exception>
        /// <exception cref="InvalidOperationException">In the editor, when <c>_Animator</c> isn't initialized.</exception>
        public static int StateNameToHash(this Animator _Animator, string _LayerName, string _StateName, out int _LayerIndex)
        {
            var _stateHash = Animator.StringToHash(_StateName);
            _LayerIndex = _Animator.GetLayerIndex(_LayerName);
#if UNITY_EDITOR
            ValidateState(_Animator, _LayerName, _LayerIndex, _StateName, _stateHash);
#endif
            return _stateHash;
        }

#if UNITY_EDITOR
        /// <summary>
        /// Throws if <c>_Animator</c> has no parameter named <c>_ParameterName</c>.
        /// </summary>
        /// <param name="_Animator">The <see cref="Animator"/> to check.</param>
        /// <param name="_ParameterName">The name of the parameter.</param>
        /// <exception cref="ArgumentException">When the parameter doesn't exist.</exception>
        private static void ValidateParameter(Animator _Animator, string _ParameterName)
        {
            foreach (var _parameter in _Animator.parameters)
            {
                if (_parameter.name == _ParameterName)
                {
                    return;
                }
            }

            throw new ArgumentException($"The Animator [{_Animator.name}] has no parameter named [{_ParameterName}].", nameof(_ParameterName));
        }

        /// <summary>
        /// Throws if the layer or the state doesn't exist, or if <c>_Animator</c> can't tell yet.
        /// </summary>
        /// <param name="_Animator">The <see cref="Animator"/> to check.</param>
        /// <param name="_LayerName">The name of the layer, for the message.</param>
        /// <param name="_LayerIndex">The index of the layer, <c>-1</c> if it doesn't exist.</param>
        /// <param name="_StateName">The name of the state, for the message.</param>
        /// <param name="_StateHash">The hash of the state.</param>
        /// <exception cref="ArgumentException">When the layer or the state doesn't exist.</exception>
        /// <exception cref="InvalidOperationException">When <c>_Animator</c> isn't initialized.</exception>
        private static void ValidateState(Animator _Animator, string _LayerName, int _LayerIndex, string _StateName, int _StateHash)
        {
            if (!_Animator.isInitialized)
            {
                throw new InvalidOperationException($"The Animator [{_Animator.name}] isn't initialized, so it reports no layers. Call this once it is active.");
            }

            if (_LayerIndex == -1)
            {
                throw new ArgumentException($"The Animator [{_Animator.name}] has no layer named [{_LayerName}].", nameof(_LayerName));
            }

            if (!_Animator.HasState(_LayerIndex, _StateHash))
            {
                throw new ArgumentException($"The Animator [{_Animator.name}] has no state named [{_StateName}] in layer [{_LayerName}].", nameof(_StateName));
            }
        }
#endif
        #endregion
    }
}
#endif
