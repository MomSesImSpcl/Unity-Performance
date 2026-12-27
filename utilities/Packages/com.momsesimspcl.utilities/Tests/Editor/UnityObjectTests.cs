using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for the extensions of Unity objects (group C).
    /// </summary>
    internal sealed class UnityObjectTests
    {
        #region Fields
        /// <summary>
        /// Objects created by a test, destroyed in <see cref="TearDown"/>.
        /// </summary>
        private readonly List<Object> created = new();
        #endregion

        #region Methods
        /// <summary>
        /// Destroys the objects created by the test.
        /// </summary>
        [TearDown]
        public void TearDown()
        {
            foreach (var _object in this.created)
            {
                if (_object != null)
                {
                    Object.DestroyImmediate(_object);
                }
            }

            this.created.Clear();
        }

        /// <summary>
        /// Creates a <see cref="GameObject"/> that <see cref="TearDown"/> destroys.
        /// </summary>
        /// <param name="_Components">The components to add.</param>
        /// <returns>The new <see cref="GameObject"/>.</returns>
        private GameObject Create(params Type[] _Components)
        {
            var _gameObject = new GameObject("Test", _Components);
            this.created.Add(_gameObject);
            return _gameObject;
        }

        /// <summary>
        /// Creates a perspective <see cref="Camera"/> at a fixed pose.
        /// </summary>
        /// <returns>The <see cref="Camera"/>.</returns>
        private Camera CreateCamera()
        {
            var _camera = this.Create(typeof(Camera)).GetComponent<Camera>();
            _camera.transform.SetPositionAndRotation(new Vector3(1f, 5f, -3f), Quaternion.Euler(30f, 20f, 0f));
            _camera.fieldOfView = 50f;
            _camera.aspect = 16f / 9f;
            return _camera;
        }

        /// <summary>
        /// <see cref="RectTransformExtensions.WorldCorner"/> matches <see cref="RectTransform.GetWorldCorners"/> under a rotated, scaled parent.
        /// </summary>
        [Test]
        public void WorldCorner_MatchesGetWorldCorners()
        {
            var _parent = this.Create().transform;
            _parent.SetPositionAndRotation(new Vector3(3f, -2f, 7f), Quaternion.Euler(10f, 40f, 25f));
            _parent.localScale = new Vector3(2f, .5f, 1.5f);

            var _rectTransform = this.Create(typeof(RectTransform)).GetComponent<RectTransform>();
            _rectTransform.SetParent(_parent, false);
            _rectTransform.sizeDelta = new Vector2(120f, 60f);
            _rectTransform.pivot = new Vector2(.3f, .8f);

            var _corners = new Vector3[4];
            _rectTransform.GetWorldCorners(_corners);

            AssertClose(_corners[0], _rectTransform.WorldCorner(TextAnchor.LowerLeft));
            AssertClose(_corners[1], _rectTransform.WorldCorner(TextAnchor.UpperLeft));
            AssertClose(_corners[2], _rectTransform.WorldCorner(TextAnchor.UpperRight));
            AssertClose(_corners[3], _rectTransform.WorldCorner(TextAnchor.LowerRight));
            AssertClose((_corners[0] + _corners[2]) * .5f, _rectTransform.WorldCorner(TextAnchor.MiddleCenter));
            AssertClose((_corners[1] + _corners[2]) * .5f, _rectTransform.WorldCorner(TextAnchor.UpperCenter));
            AssertClose((_corners[0] + _corners[2]) * .5f, _rectTransform.LerpWorldCorners(TextAnchor.LowerLeft, TextAnchor.UpperRight, .5f));
            AssertClose(_corners[2], _rectTransform.LerpWorldCorners(TextAnchor.LowerLeft, TextAnchor.UpperRight, 50f));
        }

        /// <summary>
        /// <see cref="RectTransformExtensions.ViewportToCanvasPosition"/> maps the viewport onto the rect and keeps z.
        /// </summary>
        [Test]
        public void ViewportToCanvasPosition_MapsRect()
        {
            var _rectTransform = this.Create(typeof(RectTransform)).GetComponent<RectTransform>();
            _rectTransform.sizeDelta = new Vector2(200f, 100f);
            _rectTransform.pivot = new Vector2(.25f, .5f);

            AssertClose(new Vector3(-50f, -50f, 3f), _rectTransform.ViewportToCanvasPosition(new Vector3(0f, 0f, 3f)));
            AssertClose(new Vector3(150f, 50f, 0f), _rectTransform.ViewportToCanvasPosition(new Vector3(1f, 1f, 0f)));
        }

        /// <summary>
        /// <see cref="RectTransformExtensions.TryWorldToLocalPoint"/> fails behind the camera and maps the view center to the screen center on an overlay rect at the origin.
        /// </summary>
        [Test]
        public void TryWorldToLocalPoint_BehindFails()
        {
            var _camera = this.CreateCamera();
            var _rectTransform = this.Create(typeof(RectTransform)).GetComponent<RectTransform>();
            var _cameraTransform = _camera.transform;

            Assert.IsFalse(_rectTransform.TryWorldToLocalPoint(_camera, _cameraTransform.position - _cameraTransform.forward * 5f, null, out _));
            Assert.IsTrue(_rectTransform.TryWorldToLocalPoint(_camera, _cameraTransform.position + _cameraTransform.forward * 5f, null, out var _localPoint));
            Assert.AreEqual(_camera.pixelWidth * .5f, _localPoint.x, .01f);
            Assert.AreEqual(_camera.pixelHeight * .5f, _localPoint.y, .01f);
        }

        /// <summary>
        /// <see cref="CameraExtensions.GetFrustumPoints"/> matches <see cref="Camera.CalculateFrustumCorners"/> (perspective) or the v4 orthographic corners, and the edge centers are the midpoints of the corners; v4 used an overwritten corner for the last midpoint.
        /// </summary>
        /// <param name="_Orthographic">Whether the camera is orthographic.</param>
        [Test]
        public void GetFrustumPoints_MatchCalculateFrustumCorners([Values(false, true)] bool _Orthographic)
        {
            var _camera = this.CreateCamera();
            _camera.orthographic = _Orthographic;
            _camera.orthographicSize = 4f;

            const float DISTANCE = 12f;
            var _expected = new Vector3[4];

            if (_Orthographic)
            {
                // CalculateFrustumCorners is for perspective cameras only.
                var _halfHeight = _camera.orthographicSize;
                var _halfWidth = _halfHeight * _camera.aspect;
                _expected[0] = new Vector3(-_halfWidth, -_halfHeight, DISTANCE);
                _expected[1] = new Vector3(-_halfWidth, _halfHeight, DISTANCE);
                _expected[2] = new Vector3(_halfWidth, _halfHeight, DISTANCE);
                _expected[3] = new Vector3(_halfWidth, -_halfHeight, DISTANCE);
            }
            else
            {
                _camera.CalculateFrustumCorners(new Rect(0f, 0f, 1f, 1f), DISTANCE, Camera.MonoOrStereoscopicEye.Mono, _expected);
            }

            Span<Vector3> _corners = stackalloc Vector3[4];
            Span<Vector3> _edges = stackalloc Vector3[4];
            _camera.GetFrustumPoints(DISTANCE, _corners);
            _camera.GetFrustumPoints(DISTANCE, _edges, true);

            for (var i = 0; i < 4; i++)
            {
                AssertClose(_camera.transform.TransformPoint(_expected[i]), _corners[i]);
                AssertClose((_corners[i] + _corners[(i + 1) % 4]) * .5f, _edges[i]);
            }

            var _size = _camera.GetFrustumSize(DISTANCE);
            Assert.AreEqual(Vector3.Distance(_corners[1], _corners[2]), _size.x, 1e-3f);
            Assert.AreEqual(Vector3.Distance(_corners[0], _corners[1]), _size.y, 1e-3f);
        }

        /// <summary>
        /// <see cref="CameraExtensions.GetFrustumSize"/> for a physical camera with lens shift and every gate fit, compared with the frustum corners.
        /// </summary>
        /// <param name="_GateFit">The <see cref="Camera.GateFitMode"/>.</param>
        [Test]
        public void GetFrustumSize_PhysicalCamera([Values] Camera.GateFitMode _GateFit)
        {
            var _camera = this.CreateCamera();
            _camera.usePhysicalProperties = true;
            _camera.sensorSize = new Vector2(36f, 24f);
            _camera.focalLength = 35f;
            _camera.lensShift = new Vector2(.1f, -.2f);
            _camera.gateFit = _GateFit;
            _camera.aspect = 16f / 9f;

            Span<Vector3> _corners = stackalloc Vector3[4];
            _camera.GetFrustumPoints(10f, _corners);
            var _size = _camera.GetFrustumSize(10f);

            Assert.AreEqual(Vector3.Distance(_corners[1], _corners[2]), _size.x, 1e-3f, "width");
            Assert.AreEqual(Vector3.Distance(_corners[0], _corners[1]), _size.y, 1e-3f, "height");
        }

        /// <summary>
        /// <see cref="CameraExtensions.TryGetFrustumPointsAtHeight"/> lands on the plane when looking down, and fails when a corner is above the horizon.
        /// </summary>
        /// <param name="_Orthographic">Whether the camera is orthographic.</param>
        [Test]
        public void TryGetFrustumPointsAtHeight_HitsPlane([Values(false, true)] bool _Orthographic)
        {
            var _camera = this.CreateCamera();
            _camera.orthographic = _Orthographic;
            _camera.transform.rotation = Quaternion.Euler(60f, 0f, 0f);

            Span<Vector3> _points = stackalloc Vector3[4];
            Assert.IsTrue(_camera.TryGetFrustumPointsAtHeight(1f, _points));

            foreach (var _point in _points)
            {
                Assert.AreEqual(1f, _point.y, 1e-3f);
            }

            _camera.transform.rotation = Quaternion.Euler(5f, 0f, 0f);
            Assert.IsFalse(_camera.TryGetFrustumPointsAtHeight(1f, _points));
        }

        /// <summary>
        /// <see cref="CameraExtensions.CanvasToWorldPosition"/> uses the given distance; v4 always returned the camera position for perspective cameras.
        /// </summary>
        [Test]
        public void CanvasToWorldPosition_UsesDistance()
        {
            var _camera = this.CreateCamera();
            var _canvas = this.Create(typeof(RectTransform)).GetComponent<RectTransform>();
            _canvas.sizeDelta = new Vector2(1920f, 1080f);

            var _cameraTransform = _camera.transform;
            AssertClose(_cameraTransform.position + _cameraTransform.forward * 8f, _camera.CanvasToWorldPosition(_canvas, Vector2.zero, 8f));
            AssertClose(_camera.GetFrustumPoint(TextAnchor.UpperRight, 8f), _camera.CanvasToWorldPosition(_canvas, new Vector2(960f, 540f), 8f));
        }

        /// <summary>
        /// <see cref="CameraExtensions.ScreenAngleTo"/> measures counter-clockwise from the screen's right.
        /// </summary>
        [Test]
        public void ScreenAngleTo_CounterClockwise()
        {
            var _camera = this.CreateCamera();
            var _target = _camera.transform.position + _camera.transform.forward * 5f;
            var _center = (Vector2)_camera.WorldToScreenPoint(_target);

            Assert.AreEqual(0f, _camera.ScreenAngleTo(_target, _center + Vector2.right * 10f), 1e-3f);
            Assert.AreEqual(90f, _camera.ScreenAngleTo(_target, _center + Vector2.up * 10f), 1e-3f);
            Assert.AreEqual(-90f, _camera.ScreenAngleTo(_target, _center + Vector2.down * 10f), 1e-3f);
        }

        /// <summary>
        /// <see cref="TextAnchorExtensions"/> covers the 9 anchors.
        /// </summary>
        [Test]
        public void TextAnchor_Helpers()
        {
            Assert.AreEqual(new Vector2(1f, 0f), TextAnchor.LowerRight.GetPivot());
            Assert.AreEqual(new Vector2(-1f, 1f), TextAnchor.UpperLeft.GetDirection());
            Assert.AreEqual(new Vector3(0f, 0f, -135f), TextAnchor.LowerRight.GetRotation());
            Assert.AreEqual(Vector3.zero, ((TextAnchor)99).GetRotation());
            Assert.IsTrue(TextAnchor.LowerLeft.IsDiagonal());
            Assert.IsFalse(TextAnchor.MiddleCenter.IsDiagonal());
        }

        /// <summary>
        /// Builds <c>root(BoxCollider) → a(BoxCollider) → grandchild(BoxCollider)</c> and <c>root → b(BoxCollider, inactive)</c>.
        /// </summary>
        /// <returns>The root and the two children.</returns>
        private (GameObject Root, GameObject A, GameObject B) CreateHierarchy()
        {
            var _root = this.Create(typeof(BoxCollider));
            var _a = this.Create(typeof(BoxCollider));
            var _grandchild = this.Create(typeof(BoxCollider));
            var _b = this.Create(typeof(BoxCollider));
            _a.transform.SetParent(_root.transform);
            _grandchild.transform.SetParent(_a.transform);
            _b.transform.SetParent(_root.transform);
            _b.SetActive(false);
            return (_root, _a, _b);
        }

        /// <summary>
        /// <see cref="ComponentExtensions.GetComponentInChildren{T}(Component, bool, bool, bool)"/> honours every flag; v4 skipped the object itself with <c>_OnlyDirectChildren</c>.
        /// </summary>
        [Test]
        public void GetComponentInChildren_Flags()
        {
            var (_root, _a, _b) = this.CreateHierarchy();
            var _grandchild = _a.transform.GetChild(0).gameObject;

            Assert.AreSame(_root.GetComponent<BoxCollider>(), _root.GetComponentInChildren<BoxCollider>(false, false, true));
            Assert.AreSame(_a.GetComponent<BoxCollider>(), _root.GetComponentInChildren<BoxCollider>(false, true, false));
            Assert.AreSame(_a.GetComponent<BoxCollider>(), _root.transform.GetComponentInChildren<BoxCollider>(false, true, true));

            Object.DestroyImmediate(_a.GetComponent<BoxCollider>());

            Assert.IsNull(_root.GetComponentInChildren<BoxCollider>(false, true, true));
            Assert.AreSame(_b.GetComponent<BoxCollider>(), _root.GetComponentInChildren<BoxCollider>(true, true, true));
            Assert.AreSame(_grandchild.GetComponent<BoxCollider>(), _root.GetComponentInChildren<BoxCollider>(false, true, false));
        }

        /// <summary>
        /// <see cref="ComponentExtensions.GetComponentsInChildren{T}(Component, bool, bool, bool, List{T})"/> honours every flag; v4 returned only the object's own components with both flags off.
        /// </summary>
        [Test]
        public void GetComponentsInChildren_Flags()
        {
            var (_root, _, _) = this.CreateHierarchy();
            var _results = new List<BoxCollider> { null };

            _root.GetComponentsInChildren(false, false, false, _results);
            Assert.AreEqual(3, _results.Count);
            _root.GetComponentsInChildren(true, false, false, _results);
            Assert.AreEqual(4, _results.Count);
            _root.GetComponentsInChildren(false, true, false, _results);
            Assert.AreEqual(2, _results.Count);
            _root.GetComponentsInChildren(false, false, true, _results);
            Assert.AreEqual(2, _results.Count);
            _root.transform.GetComponentsInChildren(true, true, true, _results);
            Assert.AreEqual(2, _results.Count);
        }

        /// <summary>
        /// <see cref="UnityEngineObjectExtensions.TryGet{T}"/> handles destroyed objects and non-component types; v4 returned the destroyed object or threw.
        /// </summary>
        [Test]
        public void TryGet_HandlesDestroyedAndAssets()
        {
            var _gameObject = this.Create(typeof(BoxCollider));
            var _collider = _gameObject.GetComponent<BoxCollider>();
            var _material = new Material(Shader.Find("Hidden/Internal-Colored"));
            this.created.Add(_material);

            Assert.IsTrue(_gameObject.TryGet<BoxCollider>(out var _found));
            Assert.AreSame(_collider, _found);
            Assert.IsTrue(_collider.TryGet<Transform>(out _));
            Assert.IsTrue(_material.TryGet<Material>(out _));
            Assert.IsFalse(_gameObject.TryGet<Material>(out _));
            Assert.IsFalse(_gameObject.TryGet<Rigidbody>(out _));

            Object.DestroyImmediate(_collider);
            Assert.IsFalse(((Object)_collider).TryGet<BoxCollider>(out _));
        }

        /// <summary>
        /// <see cref="TransformExtensions.OffsetPosition"/> rotates by the given angles only; v4 rotated by the difference to the transform's angles.
        /// </summary>
        [Test]
        public void OffsetPosition_IgnoresOwnRotation()
        {
            var _transform = this.Create().transform;
            _transform.SetPositionAndRotation(new Vector3(1f, 2f, 3f), Quaternion.Euler(0f, 90f, 0f));
            _transform.localScale = new Vector3(2f, 2f, 2f);

            AssertClose(new Vector3(1f, 2f, 5f), _transform.OffsetPosition(Vector3.forward, Vector3.zero));
            AssertClose(new Vector3(3f, 2f, 3f), _transform.OffsetPosition(Vector3.forward, new Vector3(0f, 90f, 0f)));
        }

        /// <summary>
        /// <see cref="TransformExtensions.TryGetForwardDistanceToHeight"/> fails when level or looking away.
        /// </summary>
        [Test]
        public void TryGetForwardDistanceToHeight_Cases()
        {
            var _transform = this.Create().transform;
            _transform.SetPositionAndRotation(new Vector3(0f, 10f, 0f), Quaternion.Euler(30f, 0f, 0f));

            Assert.IsTrue(_transform.TryGetForwardDistanceToHeight(0f, out var _distance));
            Assert.AreEqual(20f, _distance, 1e-3f);
            Assert.IsFalse(_transform.TryGetForwardDistanceToHeight(20f, out _));

            _transform.rotation = Quaternion.identity;
            Assert.IsFalse(_transform.TryGetForwardDistanceToHeight(0f, out _));
        }

        /// <summary>
        /// Asserts that two positions are within <c>1e-3</c> of each other.
        /// </summary>
        /// <param name="_Expected">The expected position.</param>
        /// <param name="_Actual">The actual position.</param>
        private static void AssertClose(Vector3 _Expected, Vector3 _Actual)
        {
            Assert.Less(Vector3.Distance(_Expected, _Actual), 1e-3f, $"Expected {_Expected}, got {_Actual}");
        }
        #endregion
    }
}
