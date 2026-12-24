# UI Toolkit: presenters and data binding

## MVP: a presenter updates the UI on change

A presenter MonoBehaviour references the `PanelRenderer` (the runtime UI component; UI Document still works but sits under Component > UI Toolkit > Legacy) and the model (a ScriptableObject) through serialized fields, queries elements once, and redraws only when the model raises its event. The root is not ready in `Awake` or `OnEnable`: register the versioned reload callback in `Awake`. Disabling the Panel Renderer keeps its elements (not rendered, no input or events) and re-enabling reuses them without a new version, so set up once per version:

```csharp
public sealed class HealthPresenter : MonoBehaviour
{
    [SerializeField] private PanelRenderer _panel;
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

    private void OnEnable() => _model.HealthChanged += UpdateUI;

    private void OnDisable() => _model.HealthChanged -= UpdateUI;

    private void UpdateUI()
    {
        if (_bar != null) _bar.value = _model.CurrentHealth;
    }
}
```

## MVVM: runtime data binding

Bind element properties to the model instead of writing them by hand. Set `dataSource`, describe the path with `nameof` and pick one-way `ToTarget` when the UI only displays:

```csharp
fill.dataSource = _model;
var binding = new DataBinding
{
    dataSourcePath = new PropertyPath(nameof(HealthModel.CurrentHealth)),
    bindingMode = BindingMode.ToTarget,
};
binding.sourceToUiConverters.AddConverter((ref int hp) =>
    new StyleColor(Color.Lerp(Color.red, Color.green, hp / (float)_model.MaxHealth)));
fill.SetBinding("style.backgroundColor", binding);
```

Bind in code when the target is an inner part UI Builder cannot select (a ProgressBar's fill) or the model is created at runtime.

- Shared converters: build a `ConverterGroup`, `AddConverter` per output type, and `ConverterGroups.RegisterConverterGroup` it from a static method marked `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` for players, plus `[UnityEditor.InitializeOnLoadMethod]` behind `#if UNITY_EDITOR` so UI Builder sees it.

Binding cost (property bags, paths, update triggers, converters): [binding cost](ui-toolkit-binding-cost.md).

## Setup

- UXML (UI Builder): set `data-source-type` and paths, leave the source empty, assign `element.dataSource` at runtime. A fixed `data-source` asset cannot change at runtime.
- Children inherit their parent's `dataSource` unless they set their own.
- Lists: `ListView` with an item template (UXML with `data-source-type` bindings), `listView.dataSource = model`, and `SetBinding("itemsSource", new DataBinding { dataSourcePath = new PropertyPath("Items") })`.
