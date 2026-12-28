using System;
using FMODUnity;
using NUnit.Framework;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Tests
{
    internal sealed class FMODTests
    {
        [Test]
        public void PlayOneShot_RejectsMismatchedParameters()
        {
            // Checked before FMOD is touched, so no Studio system is needed.
            Assert.Throws<ArgumentException>(() => default(EventReference).PlayOneShot(new[] { "a", "b" }, new[] { 1f }));
        }

        [Test]
        public void BankReference_Serializes()
        {
            var _bankReference = new BankReference("Music", true);
            var _copy = JsonUtility.FromJson<BankReference>(JsonUtility.ToJson(_bankReference));

            Assert.AreEqual("Music", _copy.Bank);
            Assert.IsTrue(_copy.PreloadSamples);
            Assert.AreEqual("Music", (string)_copy);
        }
    }
}
