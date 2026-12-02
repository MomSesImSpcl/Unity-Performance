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

- Shared converters: build a `ConverterGroup`, `AddConverter` per output type, and `ConverterGroups.RegisterConverterGroup` it from a static method. The SOLID e-book uses `[InitializeOnLoadMethod]`, which runs in the Editor only; players need registration at runtime too, e.g. `[RuntimeInitializeOnLoadMethod]` (unverified: test in a build).

## Binding cost

- Mark bound properties `[CreateProperty]` and the source type `[GeneratePropertyBag]`: generated property bags avoid reflection.
- Implement `INotifyBindablePropertyChanged` (raise `propertyChanged` from the setter) and `IDataSourceViewHashProvider` (`GetViewHashCode` returns a value that changes only when the data does), so bindings update only on change instead of polling every frame.
