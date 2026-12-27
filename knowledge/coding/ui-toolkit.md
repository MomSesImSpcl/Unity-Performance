# UI Toolkit code: VisualElement, UXML, USS, PanelRenderer, UIDocument, ListView

Read this whole page before you write the code, and the short [rules for every UI](ui.md) if you have not yet. It applies to runtime UI built from `VisualElement`s: HUD, menus, settings screens, health bars, inventory, cards, popups, damage numbers; `PanelRenderer`, `UIDocument`, `Label`, `Button`, `ListView`, `Q<T>()`, `RegisterCallback`, USS classes. Code with `Canvas`, `Image` or `TextMeshProUGUI` follows other rules: [uGUI](ugui.md).

## Connect a screen to the game: presenter

A presenter MonoBehaviour references the `PanelRenderer` (the runtime UI component from Unity 6.5 on; UI Document still works but sits under Component > UI Toolkit > Legacy) and the model (a ScriptableObject) through serialized fields, queries elements once, and redraws only when the model raises its event. The root is not ready in `Awake` or `OnEnable`: register the versioned reload callback in `Awake`. Disabling the Panel Renderer keeps its elements (not rendered, no input or events) and re-enabling reuses them without a new version, so set up once per version:

```csharp
public sealed class HealthPresenter : MonoBehaviour
{
    [SerializeField] private PanelRenderer _panel; // Unity 6.5 and newer; older: see below.
    [SerializeField] private HealthModel _model;
    private ProgressBar _bar;
    private int _version = -1;

    // The root is not ready in Awake or OnEnable: set up in the reload callback.
    private void Awake() => _panel.RegisterUIReloadCallback(OnUIReload);

    private void OnDestroy() => _panel.UnregisterUIReloadCallback(OnUIReload);

    private void OnUIReload(PanelRenderer panel, VisualElement root, int version)
    {
        if (version == _version) return; // Same tree as before: already set up.
        _version = version;
        _bar = root.Q<ProgressBar>("health-bar"); // Query once, never per frame.
        UpdateUI();
    }

    private void OnEnable()
    {
        _model.HealthChanged += UpdateUI;
        UpdateUI(); // The model may have changed while this was disabled.
    }

    private void OnDisable() => _model.HealthChanged -= UpdateUI;

    private void UpdateUI()
    {
        if (_bar != null) _bar.SetValueWithoutNotify(_model.CurrentHealth);
    }
}
```

**Before Unity 6.5** there is no `PanelRenderer`: use `UIDocument`. It loads its elements in `OnEnable` and destroys them when it is disabled, so the presenter sits on the same GameObject and queries `rootVisualElement` in every `OnEnable`, not once. Instead of the reload callback:

```csharp
    [SerializeField] private UIDocument _document;

    private void OnEnable()
    {
        _bar = _document.rootVisualElement.Q<ProgressBar>("health-bar"); // New elements after every enable.
        _model.HealthChanged += UpdateUI;
        UpdateUI();
    }
```

- **Nothing per frame**: don't create, restyle or query elements in `Update`; create them once at initialization and keep references.
- **UQuery** walks the tree on each call: cache results at initialization, enumerate the `QueryState` struct from `element.Query()` instead of building lists, and build a query once to run on several roots.
- `resolvedStyle` can be NaN until layout runs: read it in a `GeometryChangedEvent` callback instead of polling.
- **Clean up**: unregister event callbacks you no longer need. Elements are garbage-collected, not destroyed: a reference from a longer-lived object keeps the whole subtree alive.
- **Data binding instead of a presenter**: don't bind static or event-driven elements, assign their value directly. A binding updates every frame by default, and one that converts a number to text can allocate a string every frame; read [data binding](ui-toolkit-binding.md) before you write one.

## Set text and values

- **Labels**: `label.text` takes a `string`, so build it only when the shown value changes; small integers can come from a cached table ([text](text.md#show-numbers-and-composed-text)).
- Set values from code (model to UI, locale rebuilds) with `SetValueWithoutNotify` to avoid a change, write-back, change loop. This holds for every field with a value: `Slider`, `Toggle`, `DropdownField`.

## Events and picking

- Callbacks run in the bubble-up phase by default. Register with `TrickleDown.TrickleDown` when a parent must react before its child.
- Call `evt.StopPropagation()` once the event is consumed, so parents don't handle it again.
- Prefer static handlers that read `evt.currentTarget` (the element the callback is registered on) or `RegisterCallback<TEvent, TUserArgs>(handler, data)` over lambdas that capture locals ([closures](delegates.md)).
- **Picking**: `PickingMode.Ignore` on elements that never need pointer events (decorations, labels on moving name tags); picking runs as `UIElements.PickAll` when the pointer moves. World Space panels: limit **Interaction Layers** and **Max Interaction Distance** (default infinite). An active uGUI `EventSystem` changes who handles input: [both systems](ui.md#both-systems-in-one-project).

## Look: classes, not inline styles

- State changes: swap classes (`AddToClassList`/`RemoveFromClassList`/`EnableInClassList`), no authored inline styles: inline beats every selector, so class changes stop working. [Selectors, themes, naming](ui-toolkit-styling.md).
- Keep USS lean (fewer classes and selectors per element).

## Move, fade and animate

- Animate `translate`, `scale` and `rotate` (also `color`, `background-color` and `opacity`: no geometry regeneration), never `width`, `height`, `top` or `left`: transform changes skip layout, size and position changes trigger it.
- Set `usageHints = UsageHints.DynamicTransform` on elements you animate, and `UsageHints.GroupTransform` on the parent of many moving children. Set the hints at edit time (UXML: `usage-hints="DynamicTransform"`) or before the element joins a panel ([why, and the other hints](ui-toolkit-rendering.md#usage-hints)).
- **State changes** (hover, open, selected): USS transitions triggered by a class or pseudo-class change, not coroutines writing styles ([transitions](ui-toolkit-styling.md#transitions-instead-of-coroutines)).
- Inline style values only for per-frame animation on large hierarchies (a class switch re-resolves styles for the whole subtree).
- **[mobile] [web]** Some Android devices and the Web platform cannot partially patch index buffers: UI Toolkit still works but may slow down. Limit simultaneously animated elements there.

## Show and hide

Hiding: `visibility: hidden` frees render commands and meshes but keeps layout; `display: none` skips the commands and removes the element from layout (can relayout others); `opacity = 0` and moving off-screen still pay for layout, draw calls and vertices; `RemoveFromHierarchy()` detaches the element. Which one fits, and what showing costs: [hiding compared](ui-toolkit-lists.md#hiding-what-each-approach-keeps).

## Long lists

- Long lists: `ListView` (virtualized: it recycles the visible rows) inside an `Overflow.Hidden` container, never hundreds of hand-made elements. Set `fixedItemHeight` where all rows have one height, and refresh with `RefreshItems`/`RefreshItem`, not `Rebuild` ([lists](ui-toolkit-lists.md)).

## Layout and panels

- `position: absolute` for pop-ups, decorations and elements that follow game objects (health bars): they overlay the parent, ignore grow, shrink and margins, and are anchored with left/top/right/bottom. Everything else stays relative (flexbox). Set the anchor once; to move such an element every frame change `translate` ([animate](#move-fade-and-animate)), not `left` or `top`.
- **Track Screen Space Position** (6.7, Screen Space Overlay Panel Renderer) moves the root to a GameObject's screen position each frame through the MainCamera-tagged camera and hides it off screen; its cost per tracked object is undocumented.
- Decide the Scale Mode (**Scale With Screen Size** with a Reference Resolution for resolution-independent UI) and the highest target resolution before authoring art and layouts.
- Give special UIs (HUD, minimap) their own Panel Settings asset when they need different settings or styles. A Panel Renderer's **Sort Order** orders siblings that share one Panel Settings; a child Panel Renderer draws on top of its parent.
- **World Space**: each root Panel Renderer starts a new batch, like a uGUI Canvas: nest Panel Renderers under a shared root. Overlay panels draw all their elements in one pass.

## Batches: images and masks

- Batches break when consecutive elements need different shader, texture or GPU state. The uber shader batches up to 8 textures at once; beyond that, a new batch starts.
- Static images: pack them into a 2D Sprite Atlas. Textures created or loaded at runtime: let the Panel Settings **dynamic atlas** take them; when it fragments, call `RuntimePanelUtils.ResetDynamicAtlas`.
- Prefer rectangular masks (`Overflow.Hidden` on an axis-aligned rectangle): they clip without the stencil buffer.
- Stencil masks (rounded corners, rotated or non-rectangular): at most 7 nested levels, and only one parent mask. Put the **Mask Container** usage hint on the common ancestor of nested masks (fewer batches), otherwise use it sparingly.
- **Rounded corners and borders on animated elements**: textures or 2D sprites perform better, at the cost of flexibility and reuse ([why](ui-toolkit-rendering.md#platform-and-mesh-limits)).

## Load and release screens

UXML and USS load every font and texture they reference immediately. Load only the documents the current screen needs. When a screen is done: `RemoveFromHierarchy()` first, then release its assets (`Addressables.Release`, or `AssetBundle.Unload(true)`).

## Open only if

- you use `SetBinding`, `DataBinding`, `dataSource` or `CustomBinding`: [data binding](ui-toolkit-binding.md)
- you write a list, hide or pool many elements: [lists, hiding, pooling](ui-toolkit-lists.md)
- you write your own control (`[UxmlElement]`), drag, long press or resize, or support screen readers: [custom controls](ui-toolkit-controls.md)
- you write USS, themes, transitions, keyframes, or name classes: [styling](ui-toolkit-styling.md)
- you look for broken batches, set up the dynamic atlas or usage hints, or import sprites and SVG: [rendering](ui-toolkit-rendering.md)
- you use filters, blur, shadows, gradients, custom materials or `generateVisualContent`: [effects and custom drawing](ui-toolkit-effects.md)
- you create font assets, use emoji or inline icons: [fonts](ui-toolkit-text.md)
- you write a shader for UI Toolkit elements: [UI Toolkit shaders](../shader-authoring/ui-toolkit.md)
