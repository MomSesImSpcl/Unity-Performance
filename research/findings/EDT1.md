# EDT1: ShowIf, type picker, required fields, rebinding, button pictures, lost devices

- URL: own measurements and tests; public pages per finding
- Retrieved: 2026-12-27; Unity 6000.7.1f1
- License: own code
- Status: done

Setup: Unity 6000.7.1f1 Editor on Windows 10; Input System 6.7.0 (source as installed). "Editor test": the printed classes in an Inspector that a script opens, changes and reads.

## Findings

### EDT1-F01: Editor attributes: `applyToCollection` puts an attribute on the list instead of its elements; a drawer for an attribute may return `new PropertyField(property)`
- Evidence: [PropertyAttribute-applyToCollection](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/PropertyAttribute-applyToCollection.html), whose example does exactly that; editor tests `next_drawer_still_draws` and, with `[Range]` written before the own attribute, `range_before_show_if_hides_nothing`.

### EDT1-F02: Editor attributes: `BuildFailedException` in `OnProcessScene` stops every build, a logged error only strict ones; the callback also runs in Play mode with a null report; results are cached by `BuildCallbackVersion`
- Evidence: [Build.IProcessSceneWithReport.OnProcessScene](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Build.IProcessSceneWithReport.OnProcessScene.html).

### EDT1-F03: Editor attributes: `OnPreprocessBuild` runs for player builds only
- Evidence: [Build.IPreprocessBuildWithReport.OnPreprocessBuild](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Build.IPreprocessBuildWithReport.OnPreprocessBuild.html).

### EDT1-F04: Editor attributes: a new element in a list of managed references is null
- Evidence: editor test rows `list_grown_by_one` (`arraySize`), `list_inserted` (`InsertArrayElementAtIndex`), `list_plus` (`AddItems(1)` of the Inspector list).

### EDT1-F05: Rebinding and devices (source of the package, file `InputActionRebindingExtensions.cs` unless named): Escape is set as cancel only if the action does not expect a button; there is one cancel path
- Evidence: `PerformInteractiveRebinding`, `WithCancelingThrough`; player probe `input`, row `rebind_escape`.

### EDT1-F06: Rebinding and devices (source of the package, file `InputActionRebindingExtensions.cs` unless named): a binding of a control scheme accepts only its devices
- Evidence: `WithTargetBinding`; row `rebind_gamepad_row_ignores_keyboard_and_gives_up`.

### EDT1-F07: Rebinding and devices (source of the package, file `InputActionRebindingExtensions.cs` unless named): a key that is held when the rebind starts does not count
- Evidence: `OnEvent`, starting actuations; row `rebind_ignores_the_key_that_opened_it`.

### EDT1-F08: Rebinding and devices (source of the package, file `InputActionRebindingExtensions.cs` unless named): with a connected device, layout and path come from the device
- Evidence: `InputControlPath.ToHumanReadableString`; row `input display`.

### EDT1-F09: Rebinding and devices (source of the package, file `InputActionRebindingExtensions.cs` unless named): a rebind that the menu cancels does not take the next key; a row without a key refuses a key that is taken; another gamepad ends the notice of the lost one
- Evidence: rows `rebind_cancelled_by_the_menu`, `rebind_empty_row`, `another_gamepad_takes_over`.

### EDT1-F10: Rebinding and devices (source of the package, file `InputActionRebindingExtensions.cs` unless named): a second PlayerInput with the same asset works on a copy
- Evidence: `PlayerInput.InitializeActions`.

### EDT1-F11: Rebinding and devices (source of the package, file `InputActionRebindingExtensions.cs` unless named): C# events and UnityEvents of PlayerInput depend on its Behavior; `InputUser.onChange` does not
- Evidence: `PlayerInput.HandleDeviceLost`, `HandleControlsChanged`; `InputUser.onChange`.

### EDT1-F12: Rebinding and devices (source of the package, file `InputActionRebindingExtensions.cs` unless named): `ControlsChanged` also comes after a rebind
- Evidence: `InputUser.OnActionChange`; row `hint_after_rebind`.

### EDT1-F13: Rebinding and devices (source of the package, file `InputActionRebindingExtensions.cs` unless named): schemes switch by themselves with one player only
- Evidence: `PlayerInput.OnUnpairedDeviceUsed`.
