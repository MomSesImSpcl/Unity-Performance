# UI Toolkit runtime data binding (MVVM): `DataBinding`, `dataSource`, converters, update triggers

For code that binds element properties to a model. Updating the UI by hand: [presenter](ui-toolkit.md#connect-a-screen-to-the-game-presenter).

## When to bind

- Don't bind static or event-driven elements: assign the value directly. Define a binding in UXML or C#, never both.
- Use data binding only for large UIs: each binding needs its own set-up (source, path, mode, converters). [MVC, MVP or MVVM](design-patterns.md#plain-component-or-mvc-mvp-mvvm-for-ui).

## Example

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

The source needs the attributes and interfaces of the next two sections; without them the binding uses reflection and updates every frame. Bind in code when the target is an inner part UI Builder cannot select (a ProgressBar's fill) or the model is created at runtime.

## Data source: property bags without reflection

- Mark bound properties `[CreateProperty]`, the source type `[GeneratePropertyBag]` (and `partial` to reach private members), and the assembly `[assembly: GeneratePropertyBagsForAssembly]`: without the assembly attribute the bag is still built by reflection on first use, and on IL2CPP that bag boxes every bound value on every update (20 B per binding per frame). Generation lengthens compiles.
- Bindable members: `[SerializeField, DontCreateProperty]` backing field plus a `[CreateProperty]` property. Otherwise reflection builds the property bag on first access.
- `dataSource` is an `object`: a struct source boxes on each conversion, so use a class. The bound values of a class source are still boxed on IL2CPP if the bag is built by reflection (first bullet).

## Update only on change

- Bindings update every frame by default. The default trigger, `OnSourceChanged`, can skip frames only if the source reports its changes. Implement `INotifyBindablePropertyChanged` (raise `propertyChanged` from the setter) and `IDataSourceViewHashProvider` (`GetViewHashCode` returns a value that changes every time the data does, and only then; if it stays the same, the UI is not updated) so `BindingUpdateTrigger.OnSourceChanged` can skip unchanged frames; `EveryUpdate` ignores them. Check each binding's `updateTrigger`. An `EveryUpdate` binding that converts to `string` allocates every frame even when the value is unchanged (an `int` bound to `Label.text`: one 24-28 B string per binding per frame on Mono and IL2CPP; a `float` bound to `Slider.value` allocates nothing): bind a cached `string` property or use `OnSourceChanged`. [Numbers](../../numbers/ui.md#ui-toolkit-bindings).
- With `INotifyBindablePropertyChanged`, a change on a path updates only bindings whose path starts with it; a change never reported is never picked up.
- `BindingMode.ToTargetOnce` for values that never change. `updateTrigger = BindingUpdateTrigger.WhenDirty` plus `MarkDirty()` for rare changes.

## Converters

- Converters: no allocations in the delegate; precompute plain conversions (a formatted percentage) as source properties; converters only for UI-only transforms.
- Shared converters: build a `ConverterGroup`, `AddConverter` per output type, and `ConverterGroups.RegisterConverterGroup` it from a static method marked `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` for players, plus `[UnityEditor.InitializeOnLoadMethod]` behind `#if UNITY_EDITOR` so UI Builder sees it.

## Property paths

- A `PropertyPath` parsed from a dotted string (`"Stats.Health"`) allocates per segment; a single name (`nameof(X)`) is free. Create paths once at initialization, or build them with `PropertyPath.FromName`, `AppendName` and `AppendIndex` (no allocation up to four parts).

## `CustomBinding`

- A `CustomBinding` updates every frame unless its `updateTrigger` says otherwise: keep per-element state out of it and prefer `OnActivated`, `OnDeactivated` and `OnDataSourceChanged` over `Update`. Bind a control's `value` (a `Vector3Field` to a `Vector3`), never its inner sub-elements; bindings cannot track `style` or `resolvedStyle`.

## Sources in UXML and lists

- UXML (UI Builder): set `data-source-type` and paths, leave the source empty, assign `element.dataSource` at runtime. A fixed `data-source` asset cannot change at runtime.
- Children inherit their parent's `dataSource` unless they set their own.
- Lists: `ListView` with an item template (UXML with `data-source-type` bindings), `listView.dataSource = model`, and `SetBinding("itemsSource", new DataBinding { dataSourcePath = new PropertyPath("Items") })`.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/scripting/properties/property-bags, https://docs.unity.com/en-us/engine/6000.7/manual/scripting/properties/property-paths
