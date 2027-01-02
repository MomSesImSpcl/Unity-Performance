#nullable enable
using System;
using System.Collections.Generic;
using UnityEngine;
using Random = Unity.Mathematics.Random;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Draws outcomes at random, each exactly as often as its relative weight per cycle: a bag holds every outcome <c>weight / gcd</c> times, shuffled, and is refilled when empty. <br/>
    /// <i>Weights are reduced by their greatest common divisor, so 50/50 is a bag of 2 and 30/70 a bag of 10; the bag holds <c>sum(weight) / gcd</c> items.</i> <br/>
    /// <i>Only the outcomes are serialized. The bag is rebuilt on the next <see cref="Draw()"/> after Unity loads the outcomes, e.g. on domain reload or after an Inspector edit, so a cycle in progress starts over then.</i> <br/>
    /// <i>Outcomes with a weight of 0 or less are kept but never drawn, with a warning when Unity loads them.</i> <br/>
    /// <b>Not thread-safe.</b>
    /// </summary>
    /// <typeparam name="T">The type of the outcomes.</typeparam>
    [Serializable]
    public sealed class WeightedShuffleBag<T> : ISerializationCallbackReceiver
    {
        #region Inspector Fields
        [EditorTooltip("The possible outcomes and their relative weights; a weight of 0 or less is ignored.")]
        [SerializeField] private List<SerializedKeyValuePair<T, int>> outcomes = new();
        #endregion

        #region Fields
        /// <summary>
        /// The outcomes left to draw in this cycle; drawn from the end.
        /// </summary>
        [NonSerialized] private List<T>? bag;
        /// <summary>
        /// True once <see cref="bag"/> is shuffled. The first draw of a cycle shuffles, with the random numbers of that draw.
        /// </summary>
        [NonSerialized] private bool isShuffled;
        #endregion

        #region Properties
        /// <summary>
        /// The number of configured outcomes.
        /// </summary>
        public int Outcomes => this.outcomes.Count;
        /// <summary>
        /// The number of outcomes left to draw in this cycle; 0 before the first <see cref="Draw()"/> after Unity loaded the outcomes.
        /// </summary>
        public int Remaining => this.bag?.Count ?? 0;
        /// <summary>
        /// True if the next <see cref="Draw()"/> refills the bag, false otherwise.
        /// </summary>
        public bool IsEmpty => this.Remaining == 0;
        #endregion

        #region Constructors
        /// <summary>
        /// Creates a <see cref="WeightedShuffleBag{T}"/> with the given outcomes, and fills the bag. <br/>
        /// <i>The first draw shuffles it.</i>
        /// </summary>
        /// <param name="_Outcomes">The outcomes and their relative weights.</param>
        /// <exception cref="ArgumentNullException">When <c>_Outcomes</c> is <c>null</c>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">When a weight is 0 or less.</exception>
        /// <exception cref="ArgumentException">When <c>_Outcomes</c> is empty.</exception>
        public WeightedShuffleBag(IEnumerable<(T outcome, int weight)> _Outcomes)
        {
            if (_Outcomes == null)
            {
                throw new ArgumentNullException(nameof(_Outcomes));
            }

            foreach (var (_outcome, _weight) in _Outcomes)
            {
                this.Add(_outcome, _weight);
            }

            if (this.outcomes.Count == 0)
            {
                throw new ArgumentException("At least one outcome must be provided.", nameof(_Outcomes));
            }

            this.Refill();
        }
        #endregion

        #region Methods
        /// <summary>
        /// Adds an outcome. <br/>
        /// <i>It goes into the bag at the next refill, or now with <c>_Refill</c>.</i>
        /// </summary>
        /// <param name="_Outcome">The outcome.</param>
        /// <param name="_Weight">The relative weight of the outcome.</param>
        /// <param name="_Refill">True to start a new cycle now.</param>
        /// <exception cref="ArgumentOutOfRangeException">When <c>_Weight</c> is 0 or less.</exception>
        public void Add(T _Outcome, int _Weight, bool _Refill = false)
        {
            if (_Weight <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(_Weight), _Weight, "Weight must be greater than zero.");
            }

            this.outcomes.Add(new SerializedKeyValuePair<T, int>(_Outcome, _Weight));

            if (_Refill)
            {
                this.Refill();
            }
        }

        /// <summary>
        /// Removes the first outcome equal to <c>_Outcome</c>. <br/>
        /// <i>It leaves the bag at the next refill, or now with <c>_Refill</c>.</i>
        /// </summary>
        /// <param name="_Outcome">The outcome to remove.</param>
        /// <param name="_Refill">True to start a new cycle now.</param>
        /// <returns>True if the outcome was removed, false if it wasn't found.</returns>
        public bool Remove(T _Outcome, bool _Refill = false)
        {
            for (var i = 0; i < this.outcomes.Count; i++)
            {
                if (!EqualityComparer<T>.Default.Equals(this.outcomes[i].Key, _Outcome))
                {
                    continue;
                }

                this.outcomes.RemoveAt(i);

                if (_Refill)
                {
                    this.Refill();
                }

                return true;
            }

            return false;
        }

        /// <summary>
        /// Removes every outcome and empties the bag.
        /// </summary>
        public void Clear()
        {
            this.outcomes.Clear();
            this.bag?.Clear();
        }

        /// <summary>
        /// Draws an outcome, refilling the bag first if it is empty, using <see cref="SharedRandom"/>.
        /// </summary>
        /// <returns>The outcome.</returns>
        /// <exception cref="InvalidOperationException">When no outcome has a weight above 0.</exception>
        public T Draw()
        {
            return this.Draw(ref SharedRandom.Instance);
        }

        /// <summary>
        /// Draws an outcome, refilling the bag first if it is empty. <br/>
        /// <i><c>_Random</c> shuffles each cycle at its first draw; pass the same seeded <see cref="Random"/> to every draw for a reproducible sequence.</i>
        /// </summary>
        /// <param name="_Random">Shuffles the bag at the first draw of a cycle.</param>
        /// <returns>The outcome.</returns>
        /// <exception cref="InvalidOperationException">When no outcome has a weight above 0.</exception>
        public T Draw(ref Random _Random)
        {
            if (this.IsEmpty)
            {
                this.Refill();
            }

            if (this.IsEmpty)
            {
                throw new InvalidOperationException("Cannot draw from a WeightedShuffleBag without an outcome of weight above 0.");
            }

            if (!this.isShuffled)
            {
                this.bag!.Shuffle(ref _Random);
                this.isShuffled = true;
            }

            return this.bag!.Pop();
        }

        /// <summary>
        /// Discards the rest of this cycle and starts a new one. <br/>
        /// <i>The next draw shuffles it.</i>
        /// </summary>
        public void Reset()
        {
            this.Refill();
        }

        /// <summary>
        /// Fills the bag with every outcome <c>weight / gcd</c> times, not shuffled yet; skips weights of 0 or less.
        /// </summary>
        private void Refill()
        {
            this.isShuffled = false;
            this.bag ??= new List<T>();
            this.bag.Clear();
            var _gcd = 0;

            foreach (var _outcome in this.outcomes)
            {
                if (_outcome.Value > 0)
                {
                    _gcd = MathUtility.GreatestCommonDivisor(_gcd, _outcome.Value);
                }
            }

            if (_gcd == 0)
            {
                return;
            }

            foreach (var _outcome in this.outcomes)
            {
                for (var i = _outcome.Value / _gcd; i > 0; i--)
                {
                    this.bag.Add(_outcome.Key);
                }
            }
        }

        /// <inheritdoc/>
        void ISerializationCallbackReceiver.OnBeforeSerialize() { }

        /// <summary>
        /// Empties the bag, so the next <see cref="Draw()"/> refills it from the loaded outcomes, and warns once per outcome that is never drawn.
        /// </summary>
        void ISerializationCallbackReceiver.OnAfterDeserialize()
        {
            this.outcomes ??= new List<SerializedKeyValuePair<T, int>>();
            this.bag?.Clear();

            for (var i = 0; i < this.outcomes.Count; i++)
            {
                if (this.outcomes[i].Value <= 0)
                {
                    // The row instead of the outcome: the name of a UnityEngine.Object can't be read while Unity loads.
                    Debug.LogWarning($"WeightedShuffleBag: the outcome in row {i} has weight {this.outcomes[i].Value} and is never drawn.");
                }
            }
        }
        #endregion
    }
}
