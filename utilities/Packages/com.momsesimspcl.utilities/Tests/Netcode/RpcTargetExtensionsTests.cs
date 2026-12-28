using System.Collections;
using System.Reflection;
using NUnit.Framework;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Tests
{
    internal sealed class RpcTargetExtensionsTests
    {
        private GameObject gameObject;
        private NetworkManager networkManager;

        [SetUp]
        public void SetUp()
        {
            this.gameObject = new GameObject(nameof(RpcTargetExtensionsTests));
            this.networkManager = this.gameObject.AddComponent<NetworkManager>();
            this.networkManager.NetworkConfig = new NetworkConfig { NetworkTransport = this.gameObject.AddComponent<UnityTransport>() };
            Assert.IsTrue(this.networkManager.StartHost());
        }

        [TearDown]
        public void TearDown()
        {
            this.networkManager.Shutdown();
            Object.DestroyImmediate(this.gameObject);
        }

        [Test]
        public void NotServerAndSender_ExcludesServerAndSender()
        {
            var _rpcParams = new RpcParams { Receive = new RpcReceiveParams { SenderClientId = 5 } };

            // The host is the only connected client: excluding only the sender still targets it, excluding the server too targets no one.
            Assert.AreEqual(1, CountTargets(this.networkManager.RpcTarget.Not(5, RpcTargetUse.Persistent)));
            Assert.AreEqual(0, CountTargets(this.networkManager.RpcTarget.NotServerAndSender(_rpcParams)));
        }

        /// <summary>
        /// Counts the clients of a group target through its internal <c>Targets</c> list.
        /// </summary>
        private static int CountTargets(BaseRpcTarget _Target)
        {
            var _field = _Target.GetType().GetField("Targets", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

            if (_field == null)
            {
                // Not(ulong) returns a single-client target, not a group.
                return _Target is null ? 0 : 1;
            }

            return ((ICollection)_field.GetValue(_Target)).Count;
        }
    }
}
