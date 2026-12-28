#if MOMSESIMSPCL_UGUI
using TMPro;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Shows the frames per second, smoothed by <see cref="FPSCounter"/>, in the <see cref="TextMeshProUGUI"/> on its <see cref="GameObject"/>. <br/>
    /// <i>Updates the text only when the rounded value changes, without allocating. Needs <c>com.unity.ugui</c>.</i>
    /// </summary>
    [RequireComponent(typeof(TextMeshProUGUI))]
    public sealed class FPS : MonoBehaviour
    {
        #region Fields
        /// <summary>
        /// The text that shows the value.
        /// </summary>
        private TextMeshProUGUI fpsText;
        /// <summary>
        /// Measures the smoothed frame rate.
        /// </summary>
        private FPSCounter fpsCounter;
        /// <summary>
        /// The value <see cref="fpsText"/> shows; <c>-1</c> until the first update.
        /// </summary>
        private int shownFps = -1;
        #endregion
        
        #region Methods
        /// <summary>
        /// Gets the text component.
        /// </summary>
        private void Awake()
        {
            this.fpsText = base.GetComponent<TextMeshProUGUI>();
        }

        /// <summary>
        /// Measures the frame and updates the text when the rounded value changed.
        /// </summary>
        private void Update()
        {
            this.fpsCounter.Update(Time.unscaledDeltaTime);
            var _fps = this.fpsCounter.RoundedFps;

            if (_fps != this.shownFps)
            {
                this.shownFps = _fps;
                this.fpsText.SetText("{0}", _fps);
            }
        }
        #endregion
    }
}
#endif