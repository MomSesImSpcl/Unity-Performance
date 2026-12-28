using MomSesImSpcl.Utilities.Editor;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// Tests for the components and their editor support.
    /// </summary>
    internal sealed class ComponentTests
    {
        #region Methods
        /// <summary>
        /// <see cref="EditorOnlyStripper"/> removes editor-only components, inactive ones included, and keeps their objects.
        /// </summary>
        [Test]
        public void EditorOnlyStripper_Strips()
        {
            var _commented = new GameObject("Commented", typeof(InspectorComment));
            _commented.SetActive(false);

            try
            {
                EditorOnlyStripper.Strip(SceneManager.GetActiveScene());
                Assert.IsTrue(_commented);
                Assert.IsFalse(_commented.GetComponent<InspectorComment>());
            }
            finally
            {
                Object.DestroyImmediate(_commented);
            }
        }

        /// <summary>
        /// <see cref="CameraHelper.ScreenSizeChanged"/> is raised once per change of the screen size.
        /// </summary>
        [Test]
        public void CameraHelper_RaisesOncePerChange()
        {
            var _raised = 0;
            void OnChanged() => _raised++;

            CameraHelper.ScreenSizeChanged += OnChanged;

            try
            {
                CameraHelper.Check(new Vector2Int(100, 50));
                CameraHelper.Check(new Vector2Int(100, 50));
                CameraHelper.Check(new Vector2Int(100, 60));
                Assert.AreEqual(2, _raised);
            }
            finally
            {
                CameraHelper.ScreenSizeChanged -= OnChanged;
                CameraHelper.Check(new Vector2Int(Screen.width, Screen.height));
            }
        }

        /// <summary>
        /// <see cref="Letterbox"/> narrows only screens wider than the maximum aspect ratio, centered.
        /// </summary>
        [Test]
        public void Letterbox_Viewport()
        {
            Assert.AreEqual(new Rect(0f, 0f, 1f, 1f), Letterbox.GetViewport(16f / 9f, 21f / 9f));

            var _viewport = Letterbox.GetViewport(32f / 9f, 16f / 9f);
            Assert.AreEqual(.25f, _viewport.x, 1e-6f);
            Assert.AreEqual(.5f, _viewport.width, 1e-6f);
            Assert.AreEqual(1f, _viewport.height);
        }
        #endregion
    }
}
