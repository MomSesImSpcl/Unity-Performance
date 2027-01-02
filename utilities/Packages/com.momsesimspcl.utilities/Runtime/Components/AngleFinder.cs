using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Editor debug helper: while a mouse button is held in the Game view, shows the screen-space angle from this <see cref="GameObject"/> to the cursor and draws it in the Scene and Game view. <br/>
    /// <i>Works in Edit Mode and Play Mode. Uses <see cref="Camera.main"/>. Editor-only, see <see cref="EditorComponent"/>.</i>
    /// </summary>
    [ExecuteAlways]
    public sealed class AngleFinder : EditorComponent
    {
#if UNITY_EDITOR
        #region Inspector Fields
        [EditorTooltip("Hold a mouse button in the Game view: the angle from this GameObject to the cursor, counter-clockwise from the screen's right, in [-180, 180].")]
        [SerializeField] private float signedAngle;
        [EditorTooltip("Hold a mouse button in the Game view: the angle from this GameObject to the cursor, counter-clockwise from the screen's right, in [0, 360).")]
        [SerializeField] private float unsignedAngle;
        #endregion

        #region Fields
        /// <summary>
        /// True while a mouse button is held in the Game view.
        /// </summary>
        private bool mouseDown;
        #endregion

        #region Methods
        /// <summary>
        /// Tracks the mouse button and, while it is held, measures and draws the angle.
        /// </summary>
        private void OnGUI()
        {
            var _event = Event.current;
            this.mouseDown = _event.type switch
            {
                EventType.MouseDown => true,
                EventType.MouseUp => false,
                _ => this.mouseDown
            };

            var _camera = Camera.main;

            if (!this.mouseDown || !_camera)
            {
                return;
            }

            // GUI space has y down from the top, screen space y up from the bottom.
            var _screenPoint = new Vector2(_event.mousePosition.x, Screen.height - _event.mousePosition.y);
            var _origin = base.transform.position;
            var _depth = _camera.WorldToScreenPoint(_origin).z;
            var _target = _camera.ScreenToWorldPoint(new Vector3(_screenPoint.x, _screenPoint.y, _depth));

            this.signedAngle = _camera.ScreenAngleTo(_origin, _screenPoint);
            this.unsignedAngle = Mathf.Repeat(this.signedAngle, 360f);

            DebugDraw.Circle(_origin, _camera.transform.forward, Vector3.Distance(_origin, _target), Color.red, 0f);
            DebugDraw.Sphere(_target, _camera.GetFrustumSize(_depth).y * .01f, Color.green, 0f);
            Debug.DrawLine(_origin, _target, Color.blue);
        }
        #endregion
#endif
    }
}
