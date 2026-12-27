# UI Toolkit custom controls (`[UxmlElement]`, `BaseField<T>`), manipulators (drag, resize, long press) and screen readers

For your own elements. Events and picking in general: [UI Toolkit](ui-toolkit.md#events-and-picking).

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
- Set values from code with `SetValueWithoutNotify` too ([why](ui-toolkit.md#set-text-and-values)).
- Toggle visual states with `EnableInClassList(className, condition)`, not inline styles (see [styling](ui-toolkit-styling.md)).

## Drag, resize, long press: manipulators

- Reusable input behavior (drag, resize, long press): a `Manipulator` (e.g. derive from `PointerManipulator`) registering in `RegisterCallbacksOnTarget` and unregistering in `UnregisterCallbacksFromTarget`, attached with `element.AddManipulator(m)`, removed with `RemoveManipulator`.

## Screen readers

- **Accessibility**: no platform work unless a screen reader is active. Create nodes only for key on-screen elements; never update the hierarchy or send notifications every frame. The 6.7 automatic hierarchy for runtime panels (`PanelRenderer.generateAccessibilityHierarchy`) is experimental; its cost is undocumented.
