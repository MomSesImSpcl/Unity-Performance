using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Narrows the viewport (<see cref="Camera.rect"/>) of its <see cref="Camera"/> so the picture never gets wider than a maximum aspect ratio, with bars on the left and right. <br/>
    /// <i>Screens with a smaller aspect ratio get the full viewport. Updates when the screen size changes, see <see cref="CameraHelper.ScreenSizeChanged"/>.</i> <br/>
    /// <b>Overwrites <see cref="Camera.rect"/> and resets it to the full screen when disabled. The bars show whatever is drawn outside the viewport: a camera that renders first and clears to a solid color, if the render pipeline doesn't clear it.</b>
    /// </summary>
    [ExecuteAlways, RequireComponent(typeof(Camera))]
    public sealed class Letterbox : MonoBehaviour
    {
        #region Inspector Fields
        [EditorTooltip("The width part of the maximum aspect ratio, e.g. 21 for 21:9.")]
        [SerializeField, Min(1)] private int maxAspectWidth = 21;
        [EditorTooltip("The height part of the maximum aspect ratio, e.g. 9 for 21:9.")]
        [SerializeField, Min(1)] private int maxAspectHeight = 9;
        #endregion

        #region Fields
        /// <summary>
        /// The <see cref="Camera"/> on this <see cref="GameObject"/>.
        /// </summary>
        private new Camera camera;
        #endregion

        #region Properties
        /// <summary>
        /// The maximum aspect ratio, width divided by height.
        /// </summary>
        public float MaxAspect => (float)this.maxAspectWidth / this.maxAspectHeight;
        #endregion

        #region Methods
        /// <summary>
        /// Subscribes to screen size changes and applies the viewport.
        /// </summary>
        private void OnEnable()
        {
            this.camera = base.GetComponent<Camera>();
            CameraHelper.ScreenSizeChanged += this.Apply;
            this.Apply();
        }

        /// <summary>
        /// Unsubscribes and gives the camera the full screen back.
        /// </summary>
        private void OnDisable()
        {
            CameraHelper.ScreenSizeChanged -= this.Apply;

            if (this.camera)
            {
                this.camera.rect = new Rect(0f, 0f, 1f, 1f);
            }
        }

        /// <summary>
        /// Applies a changed aspect ratio from the Inspector.
        /// </summary>
        private void OnValidate()
        {
            if (base.isActiveAndEnabled && this.camera)
            {
                this.Apply();
            }
        }

        /// <summary>
        /// Sets the viewport for the current screen size.
        /// </summary>
        private void Apply()
        {
            this.camera.rect = GetViewport((float)Screen.width / Mathf.Max(Screen.height, 1), this.MaxAspect);
        }

        /// <summary>
        /// Returns the viewport that keeps the picture at most <c>_MaxAspect</c> wide, centered horizontally.
        /// </summary>
        /// <param name="_ScreenAspect">The aspect ratio of the screen, width divided by height.</param>
        /// <param name="_MaxAspect">The maximum aspect ratio of the picture.</param>
        /// <returns>The viewport in normalized screen coordinates.</returns>
        internal static Rect GetViewport(float _ScreenAspect, float _MaxAspect)
        {
            if (_ScreenAspect <= _MaxAspect)
            {
                return new Rect(0f, 0f, 1f, 1f);
            }

            var _width = _MaxAspect / _ScreenAspect;
            return new Rect((1f - _width) / 2f, 0f, _width, 1f);
        }
        #endregion
    }
}
