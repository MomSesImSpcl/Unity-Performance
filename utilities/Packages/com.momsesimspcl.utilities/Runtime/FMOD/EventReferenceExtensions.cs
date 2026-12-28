using System;
using FMOD;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="EventReference"/>. <br/>
    /// <i>Compiles only when FMOD for Unity is installed, see <c>MomSesImSpcl.Utilities.FMOD</c>.</i>
    /// </summary>
    public static class EventReferenceExtensions
    {
        #region Methods
        /// <summary>
        /// Plays the event once at <paramref name="_Position"/> with one parameter set, like <see cref="RuntimeManager.PlayOneShot(EventReference, Vector3)"/>. <br/>
        /// <i>A missing event logs a warning, a parameter the event doesn't have logs a warning and the event still plays.</i>
        /// </summary>
        /// <param name="_EventReference">The event to play.</param>
        /// <param name="_ParameterName">The name of the parameter to set.</param>
        /// <param name="_ParameterValue">The value of the parameter.</param>
        /// <param name="_Position">The world position of the event, used by 3D events.</param>
        public static void PlayOneShot(this EventReference _EventReference, string _ParameterName, float _ParameterValue, Vector3 _Position = default)
        {
            if (!TryCreateInstance(_EventReference, _Position, out var _eventInstance))
            {
                return;
            }

            SetParameter(_eventInstance, _EventReference, _ParameterName, _ParameterValue);
            StartAndRelease(_eventInstance);
        }

        /// <summary>
        /// Plays the event once at <paramref name="_Position"/> with several parameters set, like <see cref="RuntimeManager.PlayOneShot(EventReference, Vector3)"/>. <br/>
        /// <i>A missing event logs a warning, a parameter the event doesn't have logs a warning and the event still plays.</i>
        /// </summary>
        /// <param name="_EventReference">The event to play.</param>
        /// <param name="_ParameterNames">The names of the parameters to set.</param>
        /// <param name="_ParameterValues">The value of each parameter, at the same index as its name.</param>
        /// <param name="_Position">The world position of the event, used by 3D events.</param>
        /// <exception cref="ArgumentException">When <paramref name="_ParameterNames"/> and <paramref name="_ParameterValues"/> differ in length.</exception>
        public static void PlayOneShot(this EventReference _EventReference, ReadOnlySpan<string> _ParameterNames, ReadOnlySpan<float> _ParameterValues, Vector3 _Position = default)
        {
            if (_ParameterNames.Length != _ParameterValues.Length)
            {
                throw new ArgumentException($"Got {_ParameterNames.Length} parameter names but {_ParameterValues.Length} values.", nameof(_ParameterValues));
            }

            if (!TryCreateInstance(_EventReference, _Position, out var _eventInstance))
            {
                return;
            }

            // ReSharper disable once InconsistentNaming
            for (var i = 0; i < _ParameterNames.Length; i++)
            {
                SetParameter(_eventInstance, _EventReference, _ParameterNames[i], _ParameterValues[i]);
            }

            StartAndRelease(_eventInstance);
        }

        /// <summary>
        /// Creates an <see cref="EventInstance"/> of the event and places it at <paramref name="_Position"/>.
        /// </summary>
        /// <param name="_EventReference">The event to create an instance of.</param>
        /// <param name="_Position">The world position of the instance.</param>
        /// <param name="_EventInstance">The created instance, invalid when this returns <c>false</c>.</param>
        /// <returns><c>false</c> and a warning when the event doesn't exist.</returns>
        private static bool TryCreateInstance(EventReference _EventReference, Vector3 _Position, out EventInstance _EventInstance)
        {
            try
            {
                _EventInstance = RuntimeManager.CreateInstance(_EventReference);
            }
            catch (EventNotFoundException)
            {
                RuntimeUtils.DebugLogWarning($"[FMOD] Event not found: {_EventReference}");
                _EventInstance = default;
                return false;
            }

            _EventInstance.set3DAttributes(_Position.To3DAttributes());
            return true;
        }

        /// <summary>
        /// Sets a parameter on <paramref name="_EventInstance"/> by its name and logs a warning when that fails.
        /// </summary>
        /// <param name="_EventInstance">The instance to set the parameter on.</param>
        /// <param name="_EventReference">The event of the instance, for the warning.</param>
        /// <param name="_ParameterName">The name of the parameter.</param>
        /// <param name="_ParameterValue">The value of the parameter.</param>
        private static void SetParameter(EventInstance _EventInstance, EventReference _EventReference, string _ParameterName, float _ParameterValue)
        {
            var _result = _EventInstance.setParameterByName(_ParameterName, _ParameterValue);

            if (_result != RESULT.OK)
            {
                Debug.LogWarning($"[FMOD] Could not set the parameter \"{_ParameterName}\" on {_EventReference}: {_result}");
            }
        }

        /// <summary>
        /// Starts <paramref name="_EventInstance"/> and releases it, so FMOD destroys it once it stops.
        /// </summary>
        /// <param name="_EventInstance">The instance to start.</param>
        private static void StartAndRelease(EventInstance _EventInstance)
        {
            _EventInstance.start();
            _EventInstance.release();
        }
        #endregion
    }
}
