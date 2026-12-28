using System;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="DateTime"/>.
    /// </summary>
    public static class DateTimeExtensions
    {
        #region Methods
        /// <summary>
        /// Estimates the time a process needs to finish, from the average time of the steps it has completed since <paramref name="_StartTime"/>. <br/>
        /// <i>Measured in UTC, so clock changes such as daylight saving time don't skew it; a local <paramref name="_StartTime"/> is converted.</i>
        /// </summary>
        /// <param name="_StartTime">When the process started, ideally <see cref="DateTime.UtcNow"/>.</param>
        /// <param name="_CompletedSteps">The number of completed steps.</param>
        /// <param name="_TotalSteps">The number of steps the process has.</param>
        /// <returns><see cref="TimeSpan.Zero"/> once every step is completed, <c>null</c> before the first step is completed, otherwise the estimated remaining time.</returns>
        public static TimeSpan? EstimateRemaining(this DateTime _StartTime, ulong _CompletedSteps, ulong _TotalSteps)
        {
            if (_CompletedSteps >= _TotalSteps)
            {
                return TimeSpan.Zero;
            }

            if (_CompletedSteps == 0)
            {
                return null;
            }

            var _elapsedSeconds = System.Math.Max((DateTime.UtcNow - _StartTime.ToUniversalTime()).TotalSeconds, 0);
            var _remainingSeconds = _elapsedSeconds / _CompletedSteps * (_TotalSteps - _CompletedSteps);

            return _remainingSeconds >= TimeSpan.MaxValue.TotalSeconds ? TimeSpan.MaxValue : TimeSpan.FromSeconds(_remainingSeconds);
        }
        #endregion
    }
}
