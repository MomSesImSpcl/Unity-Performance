# Input System: actions, maps, PlayerInput, rebinding

Open when: adding input actions or controls, switching action maps, upgrading from the old Input Manager, or building a rebinding screen. Feel and feedback: [game feel](game-feel.md). Update Mode, event merging, read cost: [input timing](input-timing.md).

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
- Every `performed +=` needs a matching `-=` in `OnDisable`; subscribe a method, not a fresh lambda ([closures](../gc-allocation/closures-delegates.md)).
- Context switch: `playerInput.SwitchCurrentActionMap("UI")`, or disable one map and enable another.
- An input reader asset that wraps actions behind C# events: [ScriptableObject patterns](../design/scriptableobjects-patterns.md).
- UI: the EventSystem needs `InputSystemUIInputModule` (the Inspector offers to replace `StandaloneInputModule`).

## Upgrading from the Input Manager

| Old | New |
| --- | --- |
| `Input.GetAxis("Horizontal"/"Vertical")` | Move action, 2D Vector composite, `ReadValue<Vector2>()` |
| `Input.GetButtonDown("Jump")` | Button action, `WasPressedThisFrame()` or `performed` |
| `Input.GetKey(KeyCode.Space)` | `Keyboard.current.spaceKey.isPressed` (prototype only) |
| `Input.mousePosition` | `Pointer.current.position.ReadValue()` |

Migrate one system at a time with Active Input Handling = Both, then switch to the new system only.

## Rebinding

- Disable the action, then `_rebind = action.PerformInteractiveRebinding().WithControlsExcluding("Mouse").WithCancelingThrough("<Keyboard>/escape").OnComplete(op => Finish()).Start();` In `Finish`, `Dispose()` the operation and re-enable the action.
- Save with `asset.SaveBindingOverridesAsJson()` and restore at startup with `LoadBindingOverridesFromJson(json)`; `RemoveAllBindingOverrides()` resets.
- Start from the Rebinding UI sample in Package Manager > Input System > Samples.
