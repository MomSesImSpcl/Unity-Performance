using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="IObjectPool{T}"/>.
    /// </summary>
    public static class ObjectPoolExtensions
    {
        #region Methods
        /// <summary>
        /// Instantiates <paramref name="_Count"/> copies of <paramref name="_Prefab"/> with <see cref="Object.InstantiateAsync{T}(T, int, Transform, Vector3, Quaternion, CancellationToken)"/> and releases them into the pool. <br/>
        /// <i>The copies run <c>Awake</c> and <c>OnEnable</c> before they are released, so the pool's release callback should deactivate them.</i> <br/>
        /// <b>The pool only counts objects it created in <see cref="IObjectPool{T}.Get()"/>: on <see cref="ObjectPool{T}"/> the copies don't raise <see cref="ObjectPool{T}.CountAll"/>, so <see cref="ObjectPool{T}.CountActive"/> goes negative, and copies beyond <c>maxSize</c> are destroyed and lower <see cref="ObjectPool{T}.CountAll"/>.</b>
        /// </summary>
        /// <param name="_Pool">The pool to fill.</param>
        /// <param name="_Prefab">The object to copy.</param>
        /// <param name="_Count">How many copies to make.</param>
        /// <param name="_Parent">The parent of the copies.</param>
        /// <param name="_Position">The position of the copies.</param>
        /// <param name="_Rotation">The rotation of the copies.</param>
        /// <param name="_CancellationToken">Cancels the instantiation.</param>
        /// <typeparam name="T">The pooled <see cref="Component"/> type.</typeparam>
        /// <returns>Completes once every copy is in the pool.</returns>
        [Obsolete("Fills the pool with objects it did not create, so its counts are wrong afterwards. Create the objects with Object.InstantiateAsync, let the pool's createFunc hand them out first, then call Get and Release once per object.")]
        public static async Awaitable PreloadAsync<T>(this IObjectPool<T> _Pool, T _Prefab, int _Count, Transform _Parent, Vector3 _Position, Quaternion _Rotation, CancellationToken _CancellationToken = default) where T : Component
        {
            foreach (var _instance in await Object.InstantiateAsync(_Prefab, _Count, _Parent, _Position, _Rotation, _CancellationToken))
            {
                if (_instance != null)
                {
                    _Pool.Release(_instance);
                }
            }
        }
        #endregion
    }
}
