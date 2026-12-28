using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Adds custom systems to and removes them from the <see cref="PlayerLoop"/>. <br/>
    /// <i>Every system is identified by its <see cref="PlayerLoopSystem.type"/>, which must be unique in the whole loop.</i> <br/>
    /// <b>In the editor, systems added while in Play Mode are removed when Play Mode exits; systems added in Edit Mode stay until you remove them.</b>
    /// </summary>
    public static class PlayerLoopHelper
    {
        #region Fields
        /// <summary>
        /// The <see cref="PlayerLoopSystem.type"/>s added while in Play Mode, removed when it exits.
        /// </summary>
        private static readonly List<Type> addedInPlayMode = new();
#if UNITY_EDITOR
        /// <summary>
        /// Whether <see cref="RemoveAddedInPlayMode"/> is subscribed to <see cref="UnityEditor.EditorApplication.playModeStateChanged"/>.
        /// </summary>
        private static bool subscribed;
#endif
        #endregion

        #region Methods
        /// <summary>
        /// Adds a system at the end of the subsystems of the system of type <c>_ParentType</c>, searched at any depth.
        /// </summary>
        /// <param name="_ParentType">The <see cref="PlayerLoopSystem.type"/> to add the system under, e.g. <c>typeof(<see cref="Update"/>)</c> or <c>typeof(<see cref="Update.ScriptRunBehaviourUpdate"/>)</c>.</param>
        /// <param name="_SystemType">The <see cref="PlayerLoopSystem.type"/> of the new system; usually the type that declares <c>_Update</c>.</param>
        /// <param name="_Update">The method to call each time the system runs.</param>
        /// <returns>True if the system was added, false if no system of type <c>_ParentType</c> exists or a system of type <c>_SystemType</c> is already in the loop.</returns>
        /// <exception cref="ArgumentNullException">When an argument is <c>null</c>.</exception>
        public static bool TryAdd(Type _ParentType, Type _SystemType, PlayerLoopSystem.UpdateFunction _Update)
        {
            if (_ParentType is null) throw new ArgumentNullException(nameof(_ParentType));
            if (_SystemType is null) throw new ArgumentNullException(nameof(_SystemType));
            if (_Update is null) throw new ArgumentNullException(nameof(_Update));

            var _root = PlayerLoop.GetCurrentPlayerLoop();
            var _system = new PlayerLoopSystem { type = _SystemType, updateDelegate = _Update };

            if (Contains(_root, _SystemType) || !TryAddTo(ref _root, _ParentType, _system))
            {
                return false;
            }

            PlayerLoop.SetPlayerLoop(_root);
            TrackPlayModeSystem(_SystemType);

            return true;
        }

        /// <summary>
        /// Removes the system of type <c>_SystemType</c> from the <see cref="PlayerLoop"/>, at any depth.
        /// </summary>
        /// <param name="_SystemType">The <see cref="PlayerLoopSystem.type"/> of the system to remove.</param>
        /// <returns>True if the system was removed, false if it isn't in the loop.</returns>
        /// <exception cref="ArgumentNullException">When <c>_SystemType</c> is <c>null</c>.</exception>
        public static bool TryRemove(Type _SystemType)
        {
            if (_SystemType is null) throw new ArgumentNullException(nameof(_SystemType));

            var _root = PlayerLoop.GetCurrentPlayerLoop();

            if (!TryRemoveFrom(ref _root, _SystemType))
            {
                return false;
            }

            PlayerLoop.SetPlayerLoop(_root);
            addedInPlayMode.Remove(_SystemType);

            return true;
        }

        /// <summary>
        /// Checks if a system of type <c>_SystemType</c> is in the current <see cref="PlayerLoop"/>, at any depth.
        /// </summary>
        /// <param name="_SystemType">The <see cref="PlayerLoopSystem.type"/> to look for.</param>
        /// <returns>True if the system is in the loop, false otherwise.</returns>
        public static bool Contains(Type _SystemType)
        {
            return Contains(PlayerLoop.GetCurrentPlayerLoop(), _SystemType);
        }

        /// <summary>
        /// Lists the systems of the current <see cref="PlayerLoop"/>, one per line, indented by depth.
        /// </summary>
        /// <param name="_TopLevelOnly">True to list only the top-level phases (<see cref="Initialization"/>, <see cref="Update"/>, ...), false to list every system.</param>
        /// <returns>The list of systems.</returns>
        public static string Describe(bool _TopLevelOnly = false)
        {
            var _builder = new StringBuilder();
            Describe(PlayerLoop.GetCurrentPlayerLoop(), _builder, 0, _TopLevelOnly ? 1 : int.MaxValue);
            return _builder.ToString();
        }

        /// <summary>
        /// Adds <c>_System</c> under the first system of type <c>_ParentType</c> in <c>_Current</c> or its subsystems.
        /// </summary>
        /// <param name="_Current">The system to search; changed in place.</param>
        /// <param name="_ParentType">The <see cref="PlayerLoopSystem.type"/> to add the system under.</param>
        /// <param name="_System">The system to add.</param>
        /// <returns>True if the parent was found, false otherwise.</returns>
        private static bool TryAddTo(ref PlayerLoopSystem _Current, Type _ParentType, PlayerLoopSystem _System)
        {
            var _subSystems = _Current.subSystemList;

            if (_Current.type == _ParentType)
            {
                _subSystems ??= Array.Empty<PlayerLoopSystem>();
                Array.Resize(ref _subSystems, _subSystems.Length + 1);
                _subSystems[^1] = _System;
                _Current.subSystemList = _subSystems;
                return true;
            }

            if (_subSystems is null)
            {
                return false;
            }

            for (var i = 0; i < _subSystems.Length; i++)
            {
                if (TryAddTo(ref _subSystems[i], _ParentType, _System))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Removes the first system of type <c>_SystemType</c> from the subsystems of <c>_Current</c>, at any depth.
        /// </summary>
        /// <param name="_Current">The system to search; changed in place.</param>
        /// <param name="_SystemType">The <see cref="PlayerLoopSystem.type"/> to remove.</param>
        /// <returns>True if the system was found, false otherwise.</returns>
        private static bool TryRemoveFrom(ref PlayerLoopSystem _Current, Type _SystemType)
        {
            var _subSystems = _Current.subSystemList;

            if (_subSystems is null)
            {
                return false;
            }

            for (var i = 0; i < _subSystems.Length; i++)
            {
                if (_subSystems[i].type == _SystemType)
                {
                    var _remaining = new PlayerLoopSystem[_subSystems.Length - 1];
                    Array.Copy(_subSystems, 0, _remaining, 0, i);
                    Array.Copy(_subSystems, i + 1, _remaining, i, _remaining.Length - i);
                    _Current.subSystemList = _remaining;
                    return true;
                }

                if (TryRemoveFrom(ref _subSystems[i], _SystemType))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Checks if <c>_Current</c> or one of its subsystems, at any depth, has the type <c>_SystemType</c>.
        /// </summary>
        /// <param name="_Current">The system to search.</param>
        /// <param name="_SystemType">The <see cref="PlayerLoopSystem.type"/> to look for.</param>
        /// <returns>True if a system of that type was found, false otherwise.</returns>
        private static bool Contains(in PlayerLoopSystem _Current, Type _SystemType)
        {
            if (_Current.type == _SystemType)
            {
                return true;
            }

            if (_Current.subSystemList is null)
            {
                return false;
            }

            foreach (var _subSystem in _Current.subSystemList)
            {
                if (Contains(_subSystem, _SystemType))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Appends the subsystems of <c>_Current</c> to <c>_Builder</c>, two spaces of indentation per level.
        /// </summary>
        /// <param name="_Current">The system whose subsystems to list.</param>
        /// <param name="_Builder">The <see cref="StringBuilder"/> to append to.</param>
        /// <param name="_Depth">The depth of the subsystems of <c>_Current</c>.</param>
        /// <param name="_MaxDepth">The number of levels to list.</param>
        private static void Describe(in PlayerLoopSystem _Current, StringBuilder _Builder, int _Depth, int _MaxDepth)
        {
            if (_Current.subSystemList is null || _Depth >= _MaxDepth)
            {
                return;
            }

            foreach (var _subSystem in _Current.subSystemList)
            {
                _Builder.Append(' ', _Depth * 2).Append(_subSystem.type?.FullName ?? "null").Append('\n');
                Describe(_subSystem, _Builder, _Depth + 1, _MaxDepth);
            }
        }

        /// <summary>
        /// Remembers a system added in Play Mode, to remove it when Play Mode exits. <br/>
        /// <i>Does nothing outside the editor or in Edit Mode.</i>
        /// </summary>
        /// <param name="_SystemType">The <see cref="PlayerLoopSystem.type"/> of the added system.</param>
        private static void TrackPlayModeSystem(Type _SystemType)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                return;
            }

            addedInPlayMode.Add(_SystemType);

            if (!subscribed)
            {
                subscribed = true;
                UnityEditor.EditorApplication.playModeStateChanged += RemoveAddedInPlayMode;
            }
#endif
        }

#if UNITY_EDITOR
        /// <summary>
        /// Removes the systems added in Play Mode when it exits, before a possible domain reload. <br/>
        /// <i>Otherwise they keep running in Edit Mode, and with domain reload off every Play adds another copy.</i>
        /// </summary>
        /// <param name="_State">The new <see cref="UnityEditor.PlayModeStateChange"/>.</param>
        private static void RemoveAddedInPlayMode(UnityEditor.PlayModeStateChange _State)
        {
            if (_State != UnityEditor.PlayModeStateChange.ExitingPlayMode)
            {
                return;
            }

            var _root = PlayerLoop.GetCurrentPlayerLoop();

            foreach (var _systemType in addedInPlayMode)
            {
                TryRemoveFrom(ref _root, _systemType);
            }

            addedInPlayMode.Clear();
            PlayerLoop.SetPlayerLoop(_root);
        }
#endif
        #endregion
    }
}
