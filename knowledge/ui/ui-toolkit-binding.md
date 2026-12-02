# UI Toolkit: presenters and data binding

## MVP: a presenter updates the UI on change

A presenter MonoBehaviour references the `UIDocument` and the model (a ScriptableObject) through serialized fields, queries elements once, and redraws only when the model raises its event:

```csharp
public sealed class HealthPresenter : MonoBehaviour
{
    [SerializeField] private UIDocument _document;
    [SerializeField] private HealthModel _model;
    private ProgressBar _bar;

    private void OnEnable()
    {
        _bar = _document.rootVisualElement.Q<ProgressBar>("health-bar"); // Query once, never per frame.
        _model.HealthChanged += UpdateUI;
        UpdateUI();
    }

    private void OnDisable() => _model.HealthChanged -= UpdateUI;

    private void UpdateUI() => _bar.value = _model.CurrentHealth;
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

## Binding cost

- Mark bound properties `[CreateProperty]` and the source type `[GeneratePropertyBag]`: generated property bags avoid reflection.
- Bindings update every frame by default. Implement `INotifyBindablePropertyChanged` (raise `propertyChanged` from the setter) and `IDataSourceViewHashProvider` (`GetViewHashCode` returns a value that changes only when the data does) so `BindingUpdateTrigger.OnSourceChanged` can skip unchanged frames; `EveryUpdate` ignores them. Check each binding's `updateTrigger`.
- Bindable members: `[SerializeField, DontCreateProperty]` backing field plus a `[CreateProperty]` property. Otherwise reflection builds the property bag on first access.
- `dataSource` is an `object`: a struct source boxes on each conversion. Measure before choosing structs.
- Converters: no allocations in the delegate; precompute plain conversions (a formatted percentage) as source properties; converters only for UI-only transforms.
- `BindingMode.ToTargetOnce` for values that never change. `updateTrigger = BindingUpdateTrigger.WhenDirty` plus `MarkDirty()` for rare changes.
- Don't bind static or event-driven elements: assign the value directly. Define a binding in UXML or C#, never both.

## Setup

- UXML (UI Builder): set `data-source-type` and paths, leave the source empty, assign `element.dataSource` at runtime. A fixed `data-source` asset cannot change at runtime.
- Children inherit their parent's `dataSource` unless they set their own.
- Lists: `ListView` with an item template (UXML with `data-source-type` bindings), `listView.dataSource = model`, and `SetBinding("itemsSource", new DataBinding { dataSourcePath = new PropertyPath("Items") })`.
