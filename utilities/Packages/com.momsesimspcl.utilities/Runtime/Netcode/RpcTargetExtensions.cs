using Unity.Collections;
using Unity.Netcode;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="RpcTarget"/>. <br/>
    /// <i>Compiles only when <c>com.unity.netcode.gameobjects</c> 2.11.0 or newer is installed (older versions don't compile on Unity 6000.6).</i>
    /// </summary>
    public static class RpcTargetExtensions
    {
        #region Methods
        /// <summary>
        /// Targets every client except the server and the sender of <paramref name="_RpcParams"/>. <br/>
        /// <i>Use it inside an RPC to forward a message to the other clients.</i> <br/>
        /// <b>The target is a <see cref="RpcTargetUse.Temp"/> target: pass it to an RPC right away, never store or dispose it.</b>
        /// </summary>
        /// <param name="_RpcTarget">The <see cref="NetworkBehaviour.RpcTarget"/> of the sending <see cref="NetworkBehaviour"/>.</param>
        /// <param name="_RpcParams">The <see cref="RpcParams"/> of the received RPC, whose <see cref="RpcReceiveParams.SenderClientId"/> is excluded.</param>
        /// <returns>A <see cref="BaseRpcTarget"/> that excludes <see cref="NetworkManager.ServerClientId"/> and the sender.</returns>
        /// <remarks>Client-server topologies only: a distributed-authority session has no server.</remarks>
        public static BaseRpcTarget NotServerAndSender(this RpcTarget _RpcTarget, in RpcParams _RpcParams)
        {
            var _excludedIds = new NativeArray<ulong>(2, Allocator.Temp);

            _excludedIds[0] = NetworkManager.ServerClientId;
            _excludedIds[1] = _RpcParams.Receive.SenderClientId;

            // RpcTarget.Not copies the ids, so the array can be disposed right away.
            var _target = _RpcTarget.Not(_excludedIds, RpcTargetUse.Temp);
            _excludedIds.Dispose();

            return _target;
        }
        #endregion
    }
}
