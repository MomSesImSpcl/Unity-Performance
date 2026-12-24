# UI Toolkit binding cost

Presenters, binding setup and lists: [presenters and binding](ui-toolkit-binding.md).

- Mark bound properties `[CreateProperty]`, the source type `[GeneratePropertyBag]` (and `partial` to reach private members), and the assembly `[assembly: GeneratePropertyBagsForAssembly]`: without the assembly attribute the bag is still built by reflection on first use, and on IL2CPP that bag boxes every bound value on every update (20 B per binding per frame). Generation lengthens compiles.
- Bindings update every frame by default. Implement `INotifyBindablePropertyChanged` (raise `propertyChanged` from the setter) and `IDataSourceViewHashProvider` (`GetViewHashCode` returns a value that changes only when the data does) so `BindingUpdateTrigger.OnSourceChanged` can skip unchanged frames; `EveryUpdate` ignores them. Check each binding's `updateTrigger`. An `EveryUpdate` binding that converts to `string` allocates every frame even when the value is unchanged (an `int` bound to `Label.text`: one 24-28 B string per binding per frame on Mono and IL2CPP; a `float` bound to `Slider.value` allocates nothing): bind a cached `string` property or use `OnSourceChanged`. Measured in 6000.7.1f1 Windows x64 Development players, i7-5930K.
- Bindable members: `[SerializeField, DontCreateProperty]` backing field plus a `[CreateProperty]` property. Otherwise reflection builds the property bag on first access.
- With `INotifyBindablePropertyChanged`, a change on a path updates only bindings whose path starts with it; a change never reported is never picked up.
- A `PropertyPath` parsed from a dotted string (`"Stats.Health"`) allocates per segment; a single name (`nameof(X)`) is free. Create paths once at initialization, or build them with `PropertyPath.FromName`, `AppendName` and `AppendIndex` (no allocation up to four parts).
- A `CustomBinding` updates every frame unless its `updateTrigger` says otherwise: keep per-element state out of it and prefer `OnActivated`, `OnDeactivated` and `OnDataSourceChanged` over `Update`. Bind a control's `value` (a `Vector3Field` to a `Vector3`), never its inner sub-elements; bindings cannot track `style` or `resolvedStyle`.
- `dataSource` is an `object`: a struct source boxes on each conversion. Measure before choosing structs.
- Converters: no allocations in the delegate; precompute plain conversions (a formatted percentage) as source properties; converters only for UI-only transforms.
- `BindingMode.ToTargetOnce` for values that never change. `updateTrigger = BindingUpdateTrigger.WhenDirty` plus `MarkDirty()` for rare changes.
- Don't bind static or event-driven elements: assign the value directly. Define a binding in UXML or C#, never both.


Sources: https://docs.unity.com/en-us/engine/6000.7/manual/scripting/properties/property-bags, https://docs.unity.com/en-us/engine/6000.7/manual/scripting/properties/property-paths
