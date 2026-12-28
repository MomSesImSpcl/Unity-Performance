using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// Holds a native serialized <see cref="Dictionary{TKey,TValue}"/> in an asset, for <see cref="DataTests"/>. <br/>
    /// <i>In its own file, so Unity can find its script when it loads the asset.</i>
    /// </summary>
    internal sealed class NativeDictionaryHolder : ScriptableObject
    {
        /// <summary>
        /// The dictionary to serialize.
        /// </summary>
        [SerializeField] internal Dictionary<string, int> prices = new();
        /// <summary>
        /// Reads v4's <c>SerializedDictionary</c> data of <see cref="prices"/>, as in the <c>MIGRATION.md</c> steps.
        /// </summary>
        [SerializeField, FormerlySerializedAs("prices")] internal LegacyDictionary<string, int> oldPrices = new();
    }

    /// <summary>
    /// The layout of v4's <c>SerializedDictionary</c>, as <c>MIGRATION.md</c> tells users to declare it.
    /// </summary>
    [Serializable]
    internal sealed class LegacyDictionary<TKey, TValue>
    {
        /// <summary>
        /// The rows.
        /// </summary>
        public List<LegacyPair<TKey, TValue>> list = new();
    }

    /// <summary>
    /// A row of <see cref="LegacyDictionary{TKey,TValue}"/>.
    /// </summary>
    [Serializable]
    internal struct LegacyPair<TKey, TValue>
    {
        /// <summary>
        /// The key.
        /// </summary>
        public TKey key;
        /// <summary>
        /// The value.
        /// </summary>
        public TValue value;
    }
}
