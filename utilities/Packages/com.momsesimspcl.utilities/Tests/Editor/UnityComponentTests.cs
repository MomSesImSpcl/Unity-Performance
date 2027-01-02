using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.TestTools;
#if MOMSESIMSPCL_UGUI
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#endif
using Object = UnityEngine.Object;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for the extensions of Unity components and assets (group C): <see cref="Animator"/>, <see cref="Material"/>, <see cref="ParticleSystem"/> and UI.
    /// </summary>
    internal sealed class UnityComponentTests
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
        /// Remembers <c>_Object</c> for <see cref="TearDown"/>.
        /// </summary>
        /// <param name="_Object">The object to destroy after the test.</param>
        /// <typeparam name="T">The type of <c>_Object</c>.</typeparam>
        /// <returns><c>_Object</c>.</returns>
        private T Track<T>(T _Object) where T : Object
        {
            this.created.Add(_Object);
            return _Object;
        }

        /// <summary>
        /// Creates an <see cref="Animator"/> with a <c>Speed</c> parameter and an <c>Idle</c> state in layer <c>Base</c>.
        /// </summary>
        /// <param name="_Active">Whether the <see cref="GameObject"/> is active.</param>
        /// <returns>The <see cref="Animator"/>.</returns>
        private Animator CreateAnimator(bool _Active)
        {
            var _controller = this.Track(new AnimatorController());
            _controller.AddLayer("Base");
            _controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            _controller.layers[0].stateMachine.AddState("Idle");

            var _gameObject = this.Track(new GameObject("Animator"));
            _gameObject.SetActive(_Active);
            var _animator = _gameObject.AddComponent<Animator>();
            _animator.runtimeAnimatorController = _controller;
            return _animator;
        }

        /// <summary>
        /// <see cref="AnimatorExtensions.ParameterNameToHash"/> validates in the editor, also while the <see cref="Animator"/> is inactive.
        /// </summary>
        /// <param name="_Active">Whether the <see cref="GameObject"/> is active.</param>
        [Test]
        public void ParameterNameToHash_Validates([Values(false, true)] bool _Active)
        {
            var _animator = this.CreateAnimator(_Active);

            Assert.AreEqual(Animator.StringToHash("Speed"), _animator.ParameterNameToHash("Speed"));
            Assert.Throws<ArgumentException>(() => _animator.ParameterNameToHash("Missing"));
        }

        /// <summary>
        /// <see cref="AnimatorExtensions.StateNameToHash"/> checks the layer before the state, and refuses an uninitialized <see cref="Animator"/>, which reports no layers.
        /// </summary>
        [Test]
        public void StateNameToHash_Validates()
        {
            Assert.Throws<InvalidOperationException>(() => this.CreateAnimator(false).StateNameToHash("Base", "Idle", out _));

            var _animator = this.CreateAnimator(true);
            Assert.AreEqual(Animator.StringToHash("Idle"), _animator.StateNameToHash("Base", "Idle", out var _layerIndex));
            Assert.AreEqual(0, _layerIndex);

            var _layerError = Assert.Throws<ArgumentException>(() => _animator.StateNameToHash("Missing", "Idle", out _));
            StringAssert.Contains("layer", _layerError.Message);
            var _stateError = Assert.Throws<ArgumentException>(() => _animator.StateNameToHash("Base", "Missing", out _));
            StringAssert.Contains("state", _stateError.Message);
        }

        /// <summary>
        /// <see cref="MaterialExtensions"/> reads only properties of the asked type; v4 reported success with a wrong value for any property. Legacy <c>Int</c> properties are floats.
        /// </summary>
        [Test]
        public void Material_TypedGetters()
        {
            var _shader = this.Track(ShaderUtil.CreateShaderAsset("Shader \"Hidden/MaterialExtensionsTest\" { Properties { _LegacyInt (\"i\", Int) = 3 _Integer (\"r\", Integer) = 4 _Float (\"f\", Float) = 1.5 _Color (\"c\", Color) = (1,0,0,1) } SubShader { Pass { } } }"));
            var _material = this.Track(new Material(_shader));

            Assert.IsTrue(_material.TryGetInt("_Integer", out var _int));
            Assert.AreEqual(4, _int);
            Assert.IsFalse(_material.TryGetInt("_Float", out _));
            Assert.IsFalse(_material.TryGetInt("_LegacyInt", out _));
            Assert.IsTrue(_material.TryGetFloat("_LegacyInt", out var _legacy));
            Assert.AreEqual(3f, _legacy);
            Assert.IsTrue(_material.TryGetFloat(Shader.PropertyToID("_Float"), out var _float));
            Assert.AreEqual(1.5f, _float);
            Assert.IsFalse(_material.TryGetFloat("_Color", out _));
            Assert.IsTrue(_material.TryGetColor("_Color", out var _color));
            Assert.AreEqual(Color.red, _color);
            Assert.IsFalse(_material.TryGetColor("_Missing", out _));
        }

        /// <summary>
        /// <see cref="ColorOverLifetimeExtensions"/> works in every mode and keeps it; v4 threw for <see cref="ParticleSystemGradientMode.Color"/> and turned two gradients into one.
        /// </summary>
        [Test]
        public void ColorOverLifetime_KeepsMode()
        {
            var _module = this.Track(new GameObject("Particles", typeof(ParticleSystem))).GetComponent<ParticleSystem>().colorOverLifetime;

            _module.color = new ParticleSystem.MinMaxGradient(Color.white);
            _module.SetColors(Color.green);
            Assert.AreEqual(ParticleSystemGradientMode.Color, _module.color.mode);
            Assert.AreEqual(Color.green, _module.color.color);
            Assert.Throws<InvalidOperationException>(() => _module.SetColor(0, Color.red));

            _module.color = new ParticleSystem.MinMaxGradient(CreateGradient(), CreateGradient());
            _module.SetColors(Color.green);
            _module.SetColor(1, Color.red);
            Assert.AreEqual(ParticleSystemGradientMode.TwoGradients, _module.color.mode);
            Assert.AreEqual(Color.green, _module.color.gradientMin.colorKeys[0].color);
            Assert.AreEqual(Color.red, _module.color.gradientMax.colorKeys[1].color);
            Assert.AreEqual(.5f, _module.color.gradientMax.alphaKeys[1].alpha);
            Assert.Throws<ArgumentOutOfRangeException>(() => _module.SetColor(2, Color.red));
        }

        /// <summary>
        /// Creates a <see cref="Gradient"/> with 2 color keys and 2 alpha keys.
        /// </summary>
        /// <returns>The <see cref="Gradient"/>.</returns>
        private static Gradient CreateGradient()
        {
            var _gradient = new Gradient();
            _gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.black, 1f) }, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(.5f, 1f) });
            return _gradient;
        }
#if MOMSESIMSPCL_UGUI

        /// <summary>
        /// Creates a <see cref="Button"/> with explicit navigation.
        /// </summary>
        /// <param name="_Interactable">Whether the button is interactable.</param>
        /// <returns>The <see cref="Button"/>.</returns>
        private Button CreateButton(bool _Interactable)
        {
            var _button = this.Track(new GameObject("Button", typeof(RectTransform), typeof(Button))).GetComponent<Button>();
            _button.interactable = _Interactable;
            _button.navigation = new Navigation { mode = Navigation.Mode.Explicit };
            return _button;
        }

        /// <summary>
        /// Links <c>_From</c> to <c>_To</c> when moving right.
        /// </summary>
        /// <param name="_From">The <see cref="Selectable"/> to move from.</param>
        /// <param name="_To">The <see cref="Selectable"/> to move to.</param>
        private static void LinkRight(Selectable _From, Selectable _To)
        {
            var _navigation = _From.navigation;
            _navigation.selectOnRight = _To;
            _From.navigation = _navigation;
        }

        /// <summary>
        /// <see cref="SelectableExtensions.FindNextInteractable(Selectable, MoveDirection)"/> ends on a loop that doesn't return to the start; v4 never returned.
        /// </summary>
        [Test, Timeout(5000)]
        public void FindNextInteractable_EndsOnLoop()
        {
            var _a = this.CreateButton(true);
            var _b = this.CreateButton(false);
            var _c = this.CreateButton(false);
            var _d = this.CreateButton(true);
            LinkRight(_a, _b);
            LinkRight(_b, _c);
            LinkRight(_c, _b);

            Assert.IsNull(_a.FindNextInteractable(MoveDirection.Right, out var _previous));
            Assert.IsTrue(_previous == _b || _previous == _c);

            LinkRight(_c, _d);
            Assert.AreSame(_d, _a.FindNextInteractable(MoveDirection.Right, out _previous));
            Assert.AreSame(_c, _previous);

            LinkRight(_c, _a);
            Assert.AreSame(_a, _a.FindNextInteractable(MoveDirection.Right));
        }

        /// <summary>
        /// <see cref="SelectableExtensions.FindNextInteractable(Selectable, MoveDirection)"/> passes any number of disabled objects; up to 5.1.1 it gave up, because <see cref="Selectable.allSelectableCount"/> leaves them out.
        /// </summary>
        [Test, Timeout(5000)]
        public void FindNextInteractable_PassesDisabledObjects()
        {
            var _start = this.CreateButton(true);
            var _end = this.CreateButton(true);
            var _last = _start;

            for (var i = 0; i < 20; i++)
            {
                var _disabled = this.CreateButton(true);
                _disabled.enabled = false;
                _disabled.interactable = false;
                LinkRight(_last, _disabled);
                _last = _disabled;
            }

            LinkRight(_last, _end);
            Assert.AreSame(_end, _start.FindNextInteractable(MoveDirection.Right, out var _previous));
            Assert.AreSame(_last, _previous);

            LinkRight(_last, _last);
            Assert.IsNull(_start.FindNextInteractable(MoveDirection.Right), "A loop at the end still ends the walk.");
        }

        /// <summary>
        /// <see cref="SelectableExtensions.FindNextInteractable(Selectable, MoveDirection)"/> skips a <see cref="Selectable"/> in a non-interactable <see cref="CanvasGroup"/>.
        /// </summary>
        [Test]
        public void FindNextInteractable_RespectsCanvasGroup()
        {
            var _a = this.CreateButton(true);
            var _b = this.CreateButton(true);
            var _c = this.CreateButton(true);
            LinkRight(_a, _b);
            LinkRight(_b, _c);

            var _group = this.Track(new GameObject("Group", typeof(RectTransform), typeof(CanvasGroup)));
            _group.GetComponent<CanvasGroup>().interactable = false;
            _b.transform.SetParent(_group.transform);

            Assert.AreSame(_c, _a.FindNextInteractable(MoveDirection.Right));
        }

        /// <summary>
        /// <see cref="TMPInputFieldExtensions.Deselect"/> clears the <see cref="EventSystem"/>'s selection, so Submit can't activate the field again. <br/>
        /// <i>In Play Mode: an <see cref="EventSystem"/> registers itself as <see cref="EventSystem.current"/> only there.</i>
        /// </summary>
        /// <returns>The test steps.</returns>
        [UnityTest]
        public IEnumerator Deselect_ClearsEventSystemSelection()
        {
            yield return new EnterPlayMode();

            var _eventSystem = new GameObject("EventSystem", typeof(EventSystem)).GetComponent<EventSystem>();
            var _inputField = new GameObject("Input", typeof(RectTransform), typeof(TMP_InputField)).GetComponent<TMP_InputField>();
            _eventSystem.SetSelectedGameObject(_inputField.gameObject);
            var _selectedBefore = EventSystem.current.currentSelectedGameObject == _inputField.gameObject;

            _inputField.Deselect();
            var _clearedAfter = _eventSystem.currentSelectedGameObject == null;

            yield return new ExitPlayMode();

            // Objects are destroyed when Play Mode exits, so only their checked state is kept.
            Assert.IsTrue(_selectedBefore);
            Assert.IsTrue(_clearedAfter);
        }
#endif
        #endregion
    }
}
