using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = Unity.Mathematics.Random;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// A <see cref="WeightedShuffleBag{T}"/> built from a success chance, or from outcomes of equal weight. <br/>
    /// <i>A success chance of 0.25 draws exactly 1 success in every 4 draws, in random order; see <see cref="WeightedShuffleBag{T}"/> for the cycle length.</i>
    /// </summary>
    /// <typeparam name="T">The type of the outcomes.</typeparam>
    [Serializable]
    public sealed class ShuffleBag<T>
    {
        #region Inspector Fields
        [EditorTooltip("The bag the outcomes are drawn from.")]
        [SerializeField] private WeightedShuffleBag<T> bag;
        #endregion

        #region Properties
        /// <summary>
        /// The bag the outcomes are drawn from.
        /// </summary>
        public WeightedShuffleBag<T> Bag => this.bag;
        #endregion

        #region Constructors
        /// <summary>
        /// Creates a bag that draws <c>_Success</c> with the chance <c>_SuccessChance</c> and <c>_Failure</c> otherwise. <br/>
        /// <i>The chance is rounded to the nearest <c>1 / _Resolution</c>, but a chance above 0 keeps at least one success and a chance below 1 at least one failure.</i>
        /// </summary>
        /// <param name="_Success">The outcome on a success.</param>
        /// <param name="_Failure">The outcome on a failure.</param>
        /// <param name="_SuccessChance">The chance of a success, 0 to 1.</param>
        /// <param name="_Resolution">The number of steps the chance is rounded to; e.g. 1000 keeps 0.125 exact.</param>
        /// <exception cref="ArgumentOutOfRangeException">When <c>_SuccessChance</c> isn't between 0 and 1 (or is <see cref="float.NaN"/>), or <c>_Resolution</c> is below 2.</exception>
        public ShuffleBag(T _Success, T _Failure, float _SuccessChance, int _Resolution = 1000)
        {
            if (!(_SuccessChance is >= 0f and <= 1f))
            {
                throw new ArgumentOutOfRangeException(nameof(_SuccessChance), _SuccessChance, "Success chance must be between 0 and 1.");
            }

            if (_Resolution < 2)
            {
                throw new ArgumentOutOfRangeException(nameof(_Resolution), _Resolution, "Resolution must be at least 2.");
            }

            var _successCount = GetSuccessCount(_SuccessChance, _Resolution);
            var _outcomes = new List<(T, int)>(2);

            if (_successCount > 0)
            {
                _outcomes.Add((_Success, _successCount));
            }

            if (_successCount < _Resolution)
            {
                _outcomes.Add((_Failure, _Resolution - _successCount));
            }

            this.bag = new WeightedShuffleBag<T>(_outcomes);
        }

        /// <summary>
        /// Creates a bag that draws each outcome equally often.
        /// </summary>
        /// <param name="_Outcomes">The possible outcomes.</param>
        /// <exception cref="ArgumentNullException">When <c>_Outcomes</c> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">When <c>_Outcomes</c> is empty.</exception>
        public ShuffleBag(IEnumerable<T> _Outcomes)
        {
            if (_Outcomes == null)
            {
                throw new ArgumentNullException(nameof(_Outcomes));
            }

            this.bag = new WeightedShuffleBag<T>(_Outcomes.Select(_Outcome => (_Outcome, 1)));
        }

        /// <inheritdoc cref="ShuffleBag{T}(IEnumerable{T})"/>
        public ShuffleBag(params T[] _Outcomes) : this((IEnumerable<T>)_Outcomes) { }
        #endregion

        #region Methods
        /// <summary>
        /// The number of successes in a bag of <c>_Resolution</c> items.
        /// </summary>
        /// <param name="_SuccessChance">The chance of a success, 0 to 1.</param>
        /// <param name="_Resolution">The size of the bag before the weights are reduced.</param>
        /// <returns><c>_SuccessChance * _Resolution</c> rounded half away from zero, at least 1 for a chance above 0 and at most <c>_Resolution - 1</c> for a chance below 1.</returns>
        internal static int GetSuccessCount(float _SuccessChance, int _Resolution)
        {
            var _count = (int)Math.Round((double)_SuccessChance * _Resolution, MidpointRounding.AwayFromZero);

            if (_SuccessChance > 0f && _count == 0)
            {
                return 1;
            }

            if (_SuccessChance < 1f && _count == _Resolution)
            {
                return _Resolution - 1;
            }

            return _count;
        }

        /// <inheritdoc cref="WeightedShuffleBag{T}.Draw()"/>
        public T Draw() => this.bag.Draw();

        /// <inheritdoc cref="WeightedShuffleBag{T}.Draw(ref Random)"/>
        public T Draw(ref Random _Random) => this.bag.Draw(ref _Random);
        #endregion
    }

    /// <summary>
    /// Factories for <see cref="ShuffleBag{T}"/>.
    /// </summary>
    public static class ShuffleBag
    {
        #region Methods
        /// <summary>
        /// Creates a bag that draws <c>true</c> with the chance <c>_SuccessChance</c> and <c>false</c> otherwise.
        /// </summary>
        /// <param name="_SuccessChance">The chance of <c>true</c>, 0 to 1.</param>
        /// <param name="_Resolution">See <see cref="ShuffleBag{T}(T, T, float, int)"/>.</param>
        /// <returns>The <see cref="ShuffleBag{T}"/>.</returns>
        public static ShuffleBag<bool> BinaryDraw(float _SuccessChance, int _Resolution = 1000) => new(true, false, _SuccessChance, _Resolution);
        #endregion
    }
}
