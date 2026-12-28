using System;
using Random = Unity.Mathematics.Random;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// A shared <see cref="Random"/> for the random helpers that take no <see cref="Random"/> of their own. <br/>
    /// <b>Not thread-safe: use it from the main thread only.</b> For jobs, worker threads or reproducible results, pass your own <see cref="Random"/> to the <c>ref Random</c> overloads.
    /// </summary>
    public static class SharedRandom
    {
        #region Fields
        /// <summary>
        /// The shared state, seeded from <see cref="Environment.TickCount"/> on first use.
        /// </summary>
        private static Random instance = Random.CreateFromIndex((uint)Environment.TickCount);
        #endregion

        #region Properties
        /// <summary>
        /// The shared <see cref="Random"/>; returned by reference, so its state advances with every call.
        /// </summary>
        public static ref Random Instance => ref instance;
        #endregion

        #region Methods
        /// <summary>
        /// Reseeds <see cref="Instance"/>, e.g. to repeat a sequence.
        /// </summary>
        /// <param name="_Seed">Any value; the same seed gives the same sequence.</param>
        public static void Reseed(uint _Seed)
        {
            instance = Random.CreateFromIndex(_Seed);
        }
        #endregion
    }
}
