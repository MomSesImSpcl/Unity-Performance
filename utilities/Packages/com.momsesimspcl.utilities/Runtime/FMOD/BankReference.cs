using System;
using FMODUnity;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// A bank picked in the Inspector, with its own choice whether to preload its sample data. <br/>
    /// <i>Load it with <c>RuntimeManager.LoadBank(bankReference.Bank, bankReference.PreloadSamples)</c>; FMOD's <see cref="StudioBankLoader"/> has one preload setting for all of its banks.</i>
    /// </summary>
    [Serializable]
    public struct BankReference
    {
        #region Inspector Fields
        [EditorTooltip("The FMOD bank.")]
        [SerializeField, BankRef] private string bank;
        [EditorTooltip("Loads the sample data together with the bank.")]
        [SerializeField] private bool preloadSamples;
        #endregion

        #region Properties
        /// <summary>
        /// The name of the bank, as <see cref="RuntimeManager.LoadBank(string, bool)"/> takes it.
        /// </summary>
        public string Bank => this.bank;
        /// <summary>
        /// Whether to load the sample data together with the bank.
        /// </summary>
        public bool PreloadSamples => this.preloadSamples;
        #endregion

        #region Operators
        /// <summary>
        /// Returns <see cref="Bank"/>.
        /// </summary>
        /// <param name="_BankReference">The <see cref="BankReference"/> to get the name of.</param>
        /// <returns><see cref="Bank"/>.</returns>
        public static implicit operator string(BankReference _BankReference) => _BankReference.bank;
        #endregion

        #region Constructors
        /// <summary>
        /// Creates a <see cref="BankReference"/> from code.
        /// </summary>
        /// <param name="_Bank"><see cref="Bank"/>.</param>
        /// <param name="_PreloadSamples"><see cref="PreloadSamples"/>.</param>
        public BankReference(string _Bank, bool _PreloadSamples)
        {
            this.bank = _Bank;
            this.preloadSamples = _PreloadSamples;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Returns <see cref="Bank"/>.
        /// </summary>
        /// <returns><see cref="Bank"/>.</returns>
        public override string ToString() => this.bank;
        #endregion
    }
}
