# UI Toolkit custom controls and input

## Defining a control

- Unity 6: `[UxmlElement]` on a `public partial class` deriving from `VisualElement` (or `Button`, `BaseField<T>`), `[UxmlAttribute]` on properties to expose them in UXML and UI Builder. `UxmlFactory`/`UxmlTraits` are the pre-Unity 6 pattern; don't write new ones.
- Elements have no `Awake`/`OnEnable`/`OnDestroy`: build children and call `AddToClassList` in the constructor. Setup that needs the panel goes in an `AttachToPanelEvent` callback, teardown (unsubscribe, release) in `DetachFromPanelEvent`.

```csharp
[UxmlElement]
public partial class SlideToggle : BaseField<bool>
{
    public static readonly string ussClassName = "slide-toggle";

    public SlideToggle() : this(null) { }

    public SlideToggle(string label) : base(label, new VisualElement())
    {
        AddToClassList(ussClassName);
        RegisterCallback<ClickEvent>(OnClick);
    }

    // Static handler: no captured state, so no closure per instance.
    private static void OnClick(ClickEvent evt)
    {
        var toggle = (SlideToggle)evt.currentTarget;
        toggle.value = !toggle.value;
        evt.StopPropagation();
    }

    public override void SetValueWithoutNotify(bool newValue)
    {
        base.SetValueWithoutNotify(newValue);
        EnableInClassList(ussClassName + "--checked", newValue);
    }
}
```

## Value fields

- Refresh visuals in an override of `SetValueWithoutNotify` (call base first): the field calls it on every value change, and it sends no `ChangeEvent`.
- Set values from code (model to UI, locale rebuilds) with `SetValueWithoutNotify` to avoid a change, write-back, change loop.
- Toggle visual states with `EnableInClassList(className, condition)`, not inline styles (see [styling](ui-toolkit-styling.md)).

## Events

- Callbacks run in the bubble-up phase by default. Register with `TrickleDown.TrickleDown` when a parent must react before its child.
- Call `evt.StopPropagation()` once the event is consumed, so parents don't handle it again.
- Prefer static handlers that read `evt.currentTarget` (the element the callback is registered on) or `RegisterCallback<TEvent, TUserArgs>(handler, data)` over lambdas that capture locals ([closures](../gc-allocation/closures-delegates.md)).
- Reusable input behavior (drag, resize, long press): a `Manipulator` (e.g. derive from `PointerManipulator`) registering in `RegisterCallbacksOnTarget` and unregistering in `UnregisterCallbacksFromTarget`, attached with `element.AddManipulator(m)`, removed with `RemoveManipulator`.
