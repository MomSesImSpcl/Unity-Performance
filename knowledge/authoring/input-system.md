# Input System: actions, maps, PlayerInput, rebinding

Open when: adding input actions or controls, switching action maps, upgrading from the old Input Manager, or building a rebinding screen. Feel and feedback: [game feel](game-feel.md). Update Mode, event merging, read cost: [input timing](input-timing.md). Rumble: [haptics](../coding/haptics.md).

## Set up

- In 6.7 the Input System is a core package versioned with the Editor (6.7.0, not 1.x). Set Player Settings > Active Input Handling to Input System Package (or Both while migrating; the Editor restarts). Choosing only the new system disables the `Input` class.
- Actions asset: Assets > Create > Input Actions (Unity 6 also has project-wide actions in Project Settings > Input System Package, read via `InputSystem.actions`).
- **Action maps** group actions by context (Player, Vehicle, UI, Menu); enabling a map enables all its actions. **Actions** are logical operations (Move, Jump, Fire) with an action type: Button, Value (sticks, triggers) or Pass Through. **Bindings** link controls to an action; a 2D Vector composite turns WASD into one Move value. Group bindings into **control schemes** (Keyboard&Mouse, Gamepad, Touch).
- Interactions (Hold, Tap, Multi Tap) and processors (Dead Zone, Normalize, Invert, Scale) live on the binding or action, not in gameplay code.
- New devices = new bindings, not new code.

## Reading input

- **PlayerInput** component: one per player; Create Actions makes a default asset. Behavior: Invoke Unity Events (wire in the Inspector), Invoke C# Events or Send Messages (`OnJump(InputValue v)`). `PlayerInputManager` handles local multiplayer joining.
- **From a script**: `[SerializeField] private InputActionReference _move;` then `_move.action.Enable()` in `OnEnable`, `Disable()` in `OnDisable`; read `_move.action.ReadValue<Vector2>()` in `Update`, or `WasPressedThisFrame()` for buttons.
- **Generated class**: tick Generate C# Class on the asset for typed access (`_controls.Player.Jump`); create once, `Enable()`/`Disable()` with the owner, `Dispose()` on destroy.
- Every `performed +=` needs a matching `-=` in `OnDisable`; subscribe a method, not a fresh lambda ([closures](../coding/delegates.md)).
- Context switch: `playerInput.SwitchCurrentActionMap("UI")`, or disable one map and enable another.
- An input reader asset that wraps actions behind C# events: [ScriptableObject patterns](../coding/scriptableobjects.md#input-reader).
- UI: the EventSystem needs `InputSystemUIInputModule` (the Inspector offers to replace `StandaloneInputModule`).

## Upgrading from the Input Manager

| Old | New |
| --- | --- |
| `Input.GetAxis("Horizontal"/"Vertical")` | Move action, 2D Vector composite, `ReadValue<Vector2>()` |
| `Input.GetButtonDown("Jump")` | Button action, `WasPressedThisFrame()` or `performed` |
| `Input.GetKey(KeyCode.Space)` | `Keyboard.current.spaceKey.isPressed` (prototype only) |
| `Input.mousePosition` | `Pointer.current.position.ReadValue()` |

Migrate one system at a time with Active Input Handling = Both, then switch to the new system only.

## Rebinding: key conflicts, composite parts, cancel

The controls menu of a game. The Rebinding UI sample (Package Manager > Input System > Samples) has a finished menu; in own code these are the points that go wrong:

```csharp
using System;
using UnityEngine.InputSystem;
using RebindingOperation = UnityEngine.InputSystem.InputActionRebindingExtensions.RebindingOperation;

/// <summary>Waits for a key or button and binds it. A composite such as WASD asks for its parts one after the other.</summary>
public static class KeyRebinding
{
    private const float PatienceSeconds = 6;                       // a gamepad has no key left to cancel with

    /// <param name="ask">Called for every key that is asked for; the name of the binding is the part, for example "up".</param>
    /// <param name="done">Called at the end, also after a cancel: save and refresh the menu here.</param>
    /// <returns>Cancels it: call this when the menu closes and before another row starts. Does nothing once it has ended.</returns>
    public static Action Start(InputAction action, int binding, Action<InputBinding> ask, Action done)
    {
        bool whole = action.bindings[binding].isComposite;
        bool wasEnabled = action.enabled;
        RebindingOperation running = null;
        action.Disable();                                          // an enabled action cannot be rebound
        Listen(whole ? binding + 1 : binding);
        return () => running?.Cancel();

        void Listen(int index)
        {
            ask(action.bindings[index]);
            running = action.PerformInteractiveRebinding(index)
                .WithCancelingThrough("<Keyboard>/escape")         // only one path: a second call replaces the first
                .WithTimeout(PatienceSeconds)
                .OnApplyBinding((operation, path) => Bind(action, index, path, operation.selectedControl))
                .OnCancel(operation => End(operation))
                .OnComplete(operation =>
                {
                    int next = index + 1;
                    if (whole && next < action.bindings.Count && action.bindings[next].isPartOfComposite)
                    {
                        operation.Dispose();
                        Listen(next);
                    }
                    else End(operation);
                })
                .Start();
        }

        void End(RebindingOperation operation)
        {
            operation.Dispose();
            if (wasEnabled) action.Enable();
            done();
        }
    }

    // Whoever had this key gets the old one of this action, so that nothing ends up without a key.
    private static void Bind(InputAction action, int index, string path, InputControl pressed)
    {
        string old = action.bindings[index].effectivePath;
        foreach (InputAction other in action.actionMap)
        {
            for (int i = 0; i < other.bindings.Count; i++)
            {
                InputBinding binding = other.bindings[i];
                if (binding.isComposite || string.IsNullOrEmpty(binding.effectivePath) || (other == action && i == index)) continue;
                if (!InputControlPath.Matches(binding.effectivePath, pressed)) continue;
                if (string.IsNullOrEmpty(old)) return;             // an empty row has no key to give in return: the taken key is refused
                other.ApplyBindingOverride(i, old);
            }
        }
        action.ApplyBindingOverride(index, path);
    }
}
```

- **A key that is already taken**: the package does not check. Then one key does two things. The code gives the old key to the other action, so nothing ends up without one; a row that was empty (a second key) has none to give, and the taken key is refused. Compare with `InputControlPath.Matches(path, control)`, not the path texts: `<Gamepad>/buttonSouth` and a path of a certain gamepad can mean the same button. Only actions of the same map are compared; add maps that are active at the same time.
- **WASD and other composites**: the composite itself has no key. Bind its parts one after the other and show which one is asked for (`binding.name` is "up", "down").
- **The menu can close while a rebind waits** (B on the gamepad, a click on another row). Then the next key would still be taken. Keep what `Start` returns, and call it in `OnDisable` of the menu and before the next `Start`.
- **`OnCancel` as well as `OnComplete`**: both have to call `Dispose()` and enable the action again. Otherwise the action is dead after Escape, and the operation leaks.
- **Escape cancels only if you say so**: for buttons the package does not set it. There is one cancel path; a second `WithCancelingThrough` replaces the first. A gamepad needs `WithTimeout`.
- **Bind on the actions that the player uses**: `playerInput.actions`. From the second PlayerInput on this is a copy, and a rebind of the asset does nothing for it.
- **One row per device**: `action.GetBindingIndex(InputBinding.MaskByGroup("Gamepad"))`. The operation then only accepts devices of that control scheme. For WASD this is the first part ("up"), because the composite itself has no group: go back with `if (action.bindings[i].isPartOfComposite) while (!action.bindings[i].isComposite) i--;`, and `Start` asks for all parts.
- Save with `actions.SaveBindingOverridesAsJson()`, load at startup with `LoadBindingOverridesFromJson(json)` before the menu is drawn; `RemoveAllBindingOverrides()` resets.

## Button pictures for the device in use: "Press A", "Press E"

A table of pictures per device, and a hint that changes when the player picks up another device or rebinds:

```csharp
using System;
using MomSesImSpcl.Utilities;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>The picture of every key and button, per device.</summary>
[CreateAssetMenu(menuName = "Input/Button Pictures")]
public sealed class ButtonPictures : ScriptableObject
{
    [Serializable]
    private struct Picture
    {
        [EditorTooltip("Path on the device: buttonSouth, dpad/up, leftStick, space")] public string Control;
        public Sprite Sprite;
    }

    [Serializable]
    private struct Device
    {
        [EditorTooltip("Layout name: DualShockGamepad, Gamepad, Keyboard, Mouse")] public string Layout;
        public Picture[] Pictures;
    }

    [SerializeField, EditorTooltip("Special devices before general ones: a DualShockGamepad is also a Gamepad.")] private Device[] _devices;

    /// <summary>False: there is no picture for it, show the text instead.</summary>
    public bool TryGet(InputAction action, int binding, out Sprite sprite, out string text)
    {
        text = action.GetBindingDisplayString(binding, out string layout, out string control, InputBinding.DisplayStringOptions.DontIncludeInteractions);
        sprite = null;
        if (string.IsNullOrEmpty(layout) || string.IsNullOrEmpty(control)) return false;   // a composite: ask for each of its parts
        foreach (Device device in _devices)
        {
            if (!InputSystem.IsFirstLayoutBasedOnSecond(layout, device.Layout)) continue;
            foreach (Picture picture in device.Pictures)
            {
                if (picture.Control != control) continue;
                sprite = picture.Sprite;
                return sprite != null;
            }
        }
        return false;
    }
}
```

```csharp
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;
using UnityEngine.UI;

/// <summary>"Press [picture]" for the device in use, for an action with one control. Changes when the player picks up another device or rebinds.</summary>
public sealed class ButtonHint : MonoBehaviour
{
    [SerializeField] private PlayerInput _player;
    [SerializeField] private InputActionReference _action;
    [SerializeField] private ButtonPictures _pictures;
    [SerializeField] private Image _image;
    [SerializeField] private TMP_Text _text;

    private void OnEnable()
    {
        InputUser.onChange += OnUserChange;                        // the events of PlayerInput depend on its Behavior setting, this one does not
        Refresh();
    }

    private void OnDisable() => InputUser.onChange -= OnUserChange;

    private void OnUserChange(InputUser user, InputUserChange change, InputDevice device)
    {
        if (change == InputUserChange.ControlsChanged && user == _player.user) Refresh();
    }

    private void Refresh()
    {
        InputAction action = _player.actions.FindAction(_action.action.id);   // the second player has a copy of the asset
        int binding = action.GetBindingIndex(InputBinding.MaskByGroup(_player.currentControlScheme));
        Sprite sprite = null;
        string text = "";
        bool found = binding >= 0 && _pictures.TryGet(action, binding, out sprite, out text);
        _image.sprite = sprite;
        _image.enabled = found;
        _text.text = found ? "" : text;
    }
}
```

- **Special devices before general ones.** For a connected PlayStation gamepad the layout is a class of its own that is based on `DualShockGamepad`, and that is based on `Gamepad`. Ask with `InputSystem.IsFirstLayoutBasedOnSecond`, never `==`.
- **The path comes from the device, not from the binding**: `buttonSouth`, `dpad/up`, `leftStick`. Name the pictures after it.
- **WASD needs a picture per part**: call `TryGet` for each binding with `isPartOfComposite`.
- **`DontIncludeInteractions`**, or the text of a hold action begins with an English "Hold".
- Keyboards: the text follows the layout of the user (Z and Y on a German keyboard), so letters need no picture, only an empty key as background.
- In running text: the same table as a TextMesh Pro sprite asset, `<sprite name="buttonSouth">`.
- The switch between devices only works by itself with **one** PlayerInput, control schemes, and Auto-Switch on.

## Gamepad disconnected: pause and ask

Consoles require it, and on PC it is an empty battery in a boss fight.

```csharp
using MomSesImSpcl.Utilities;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;

/// <summary>Tells the game when the gamepad of a player is gone: battery empty, cable pulled.</summary>
public sealed class DeviceLostNotice : MonoBehaviour
{
    [SerializeField] private PlayerInput _player;
    [SerializeField, EditorTooltip("Pause and ask to connect the gamepad again.")] private UnityEvent _lost;
    [SerializeField, EditorTooltip("Take the text away. The player ends the pause.")] private UnityEvent _back;

    private bool _isLost;

    private void OnEnable() => InputUser.onChange += OnUserChange;

    private void OnDisable() => InputUser.onChange -= OnUserChange;

    private void OnUserChange(InputUser user, InputUserChange change, InputDevice device)
    {
        if (user != _player.user) return;
        if (change == InputUserChange.DeviceLost && !_isLost)
        {
            _isLost = true;
            _lost.Invoke();
        }
        else if (_isLost && change is InputUserChange.DeviceRegained or InputUserChange.DevicePaired or InputUserChange.ControlSchemeChanged)   // the same one, another one, or the keyboard
        {
            _isLost = false;
            _back.Invoke();
        }
    }
}
```

- `InputUser.onChange` always comes. The events of PlayerInput (`onDeviceLost`, `deviceLostEvent`, `OnDeviceLost`) depend on its Behavior: the C# events only with Invoke C# Events, the UnityEvents only with Invoke Unity Events.
- Pause when it is lost, but do not go on by itself when it is back: the player has to find his seat first.
- With one player and several schemes, the first key on the keyboard switches the scheme; take the message away then, too.
- Stop the rumble in the same place.

Sources: Input System 6.7.0 `InputActionRebindingExtensions.cs`, `PlayerInput.cs`, `InputUser.cs`
