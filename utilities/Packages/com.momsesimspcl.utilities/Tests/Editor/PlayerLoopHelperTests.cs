using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;
using UnityEngine.TestTools;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for <see cref="PlayerLoopHelper"/>.
    /// </summary>
    internal sealed class PlayerLoopHelperTests
    {
        #region Types
        /// <summary>
        /// Marker type of the system added in Edit Mode.
        /// </summary>
        private sealed class EditModeSystem { }

        /// <summary>
        /// Marker type of the system added through <see cref="PlayerLoopHelper"/> in Play Mode.
        /// </summary>
        private sealed class PlayModeSystem { }

        /// <summary>
        /// Marker type of the system added directly with <see cref="PlayerLoop.SetPlayerLoop"/> in Play Mode.
        /// </summary>
        private sealed class RawSystem { }
        #endregion

        #region Methods
        /// <summary>
        /// <see cref="PlayerLoopHelper.TryAdd"/> finds nested parents and rejects duplicates and unknown parents; <see cref="PlayerLoopHelper.TryRemove"/> removes the system.
        /// </summary>
        [Test]
        public void TryAddAndRemove_NestedParentAndDuplicates()
        {
            try
            {
                Assert.IsTrue(PlayerLoopHelper.TryAdd(typeof(Update.ScriptRunBehaviourUpdate), typeof(EditModeSystem), () => { }));
                Assert.IsTrue(PlayerLoopHelper.Contains(typeof(EditModeSystem)));
                Assert.IsFalse(PlayerLoopHelper.TryAdd(typeof(Update), typeof(EditModeSystem), () => { }));
                Assert.IsFalse(PlayerLoopHelper.TryAdd(typeof(PlayModeSystem), typeof(RawSystem), () => { }));
                StringAssert.Contains("\n    " + typeof(EditModeSystem).FullName + "\n", PlayerLoopHelper.Describe());
                StringAssert.DoesNotContain(typeof(Update.ScriptRunBehaviourUpdate).FullName, PlayerLoopHelper.Describe(true));

                Assert.IsTrue(PlayerLoopHelper.TryRemove(typeof(EditModeSystem)));
                Assert.IsFalse(PlayerLoopHelper.Contains(typeof(EditModeSystem)));
                Assert.IsFalse(PlayerLoopHelper.TryRemove(typeof(EditModeSystem)));
            }
            finally
            {
                PlayerLoopHelper.TryRemove(typeof(EditModeSystem));
            }
        }

        /// <summary>
        /// A system added with <see cref="PlayerLoopHelper"/> in Play Mode is gone after Play Mode exits; one added directly with <see cref="PlayerLoop.SetPlayerLoop"/> stays.
        /// </summary>
        [UnityTest]
        public IEnumerator PlayModeSystems_RemovedOnExit()
        {
            yield return new EnterPlayMode();

            Assert.IsTrue(PlayerLoopHelper.TryAdd(typeof(Update), typeof(PlayModeSystem), () => { }));

            var _root = PlayerLoop.GetCurrentPlayerLoop();
            var _subSystems = _root.subSystemList;
            var _list = _subSystems[0].subSystemList;
            System.Array.Resize(ref _list, _list.Length + 1);
            _list[^1] = new PlayerLoopSystem { type = typeof(RawSystem), updateDelegate = () => { } };
            _subSystems[0].subSystemList = _list;
            PlayerLoop.SetPlayerLoop(_root);

            yield return new ExitPlayMode();

            var _playModeSystemStayed = PlayerLoopHelper.Contains(typeof(PlayModeSystem));
            var _rawSystemStayed = PlayerLoopHelper.Contains(typeof(RawSystem));
            PlayerLoopHelper.TryRemove(typeof(RawSystem));
            PlayerLoopHelper.TryRemove(typeof(PlayModeSystem));
            Debug.Log($"Raw PlayerLoop system stayed after exiting Play Mode: {_rawSystemStayed}");

            Assert.IsFalse(_playModeSystemStayed);
            Assert.IsTrue(_rawSystemStayed);
        }
        #endregion
    }
}
