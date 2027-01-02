using System;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Editor
{
    /// <summary>
    /// A field that shows the progress of a process in the Inspector, with an estimate of the remaining time, e.g. in an <see cref="UnityEditor.EditorWindow"/> or editor <see cref="ScriptableObject"/>. <br/>
    /// <i>Call <see cref="Start"/>, then <see cref="Add"/> or <see cref="Set"/> per step; the Inspector shows it on its next repaint.</i>
    /// </summary>
    [Serializable]
    public sealed class ProgressBar
    {
        #region Constants
        /// <summary>
        /// The serialized name of <see cref="value"/>, for <see cref="ProgressBarDrawer"/>.
        /// </summary>
        internal const string VALUE = nameof(value);
        /// <summary>
        /// The serialized name of <see cref="max"/>, for <see cref="ProgressBarDrawer"/>.
        /// </summary>
        internal const string MAX = nameof(max);
        /// <summary>
        /// The serialized name of <see cref="remainingTime"/>, for <see cref="ProgressBarDrawer"/>.
        /// </summary>
        internal const string REMAINING_TIME = nameof(remainingTime);
        #endregion

        #region Inspector Fields
        [EditorTooltip("The number of completed steps.")]
        [SerializeField] private ulong value;
        [EditorTooltip("The number of steps the process has.")]
        [SerializeField] private ulong max;
        [EditorTooltip("The estimated remaining time, as text.")]
        [SerializeField] private string remainingTime = string.Empty;
        [EditorTooltip("When the process started, in UTC ticks.")]
        [SerializeField] private long startTicks;
        #endregion

        #region Properties
        /// <summary>
        /// The number of completed steps.
        /// </summary>
        public ulong Value => this.value;
        /// <summary>
        /// The number of steps the process has.
        /// </summary>
        public ulong Max => this.max;
        /// <summary>
        /// True between <see cref="Start"/> and the last step, false otherwise.
        /// </summary>
        public bool InProgress => this.value < this.max;
        #endregion

        #region Methods
        /// <summary>
        /// Starts a process with <c>_Max</c> steps.
        /// </summary>
        /// <param name="_Max">The number of steps the process has.</param>
        public void Start(ulong _Max)
        {
            this.startTicks = DateTime.UtcNow.Ticks;
            this.max = _Max;
            this.Set(0);
        }

        /// <summary>
        /// Completes <c>_Amount</c> more steps.
        /// </summary>
        /// <param name="_Amount">The number of steps completed since the last call.</param>
        public void Add(ulong _Amount = 1)
        {
            this.Set(this.value + _Amount);
        }

        /// <summary>
        /// Sets the number of completed steps and updates the remaining time.
        /// </summary>
        /// <param name="_Value">The number of completed steps; clamped to <see cref="Max"/>.</param>
        public void Set(ulong _Value)
        {
            this.value = Math.Min(_Value, this.max);
            this.remainingTime = FormatRemaining(new DateTime(this.startTicks, DateTimeKind.Utc).EstimateRemaining(this.value, this.max));
        }

        /// <summary>
        /// Clears the progress.
        /// </summary>
        public void Reset()
        {
            this.value = 0;
            this.max = 0;
            this.remainingTime = string.Empty;
        }

        /// <summary>
        /// Formats a remaining time for the Inspector.
        /// </summary>
        /// <param name="_Remaining">The result of <see cref="DateTimeExtensions.EstimateRemaining"/>.</param>
        /// <returns><c>--:--</c> before the first step, otherwise <c>mm:ss</c>, or <c>h:mm:ss</c> from one hour.</returns>
        internal static string FormatRemaining(TimeSpan? _Remaining)
        {
            return _Remaining is not { } _remaining ? "--:--" : _remaining.ToString(_remaining.TotalHours >= 1d ? @"h\:mm\:ss" : @"mm\:ss");
        }
        #endregion
    }
}
