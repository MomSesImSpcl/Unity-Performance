using UnityEngine;

namespace Game.Utilities
{
    /// <summary>Extension methods for <see cref="Vector3"/>.<br/></summary>
    public static class VectorExtensions
    {
        /// <summary>Squared distance between two points; cheaper than <see cref="Vector3.Distance"/>.<br/></summary>
        /// <param name="a">First point.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public static float SqrDistanceTo(this Vector3 a, in Vector3 b) => (a - b).sqrMagnitude;

        /// <summary>Returns the vector with its y component set to zero.<br/></summary>
        /// <remarks>Use it to project a direction onto the ground plane.</remarks>
        /// <param name="v">The vector to flatten.</param>
        /// <returns>The vector with <c>y</c> = 0.</returns>
        public static Vector3 Flatten(this Vector3 v)
        {
            v.y = 0f;
            return v;
        }

        private static float Hidden(float x) => x;

        static float AlsoHidden(float x) => x;

        internal const float Epsilon = 1e-5f, Tolerance = 1e-3f;

        private sealed class Cache
        {
            public static int NotVisible;
        }
    }
}
