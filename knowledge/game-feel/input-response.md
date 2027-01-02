# Input response: delay, input buffer, coyote time, hold and tap, cancel, refused input, touch

Open when code reads a button, key, stick or finger and starts an action from it. Setting up actions: [Input System](../authoring/input-system.md). Which loop reads a press, Update Mode: [input timing](../authoring/input-timing.md).

## How fast is fast enough

- **What counts is the first visible change, not the end of the response.** A slow ramp feels responsive if its first frames show a clear step (speed, lean, pose, sound). A ramp whose start is too small to see feels late. Put slowness behind the first step.
- "Below 100 ms nobody notices" is wrong. In a shooter with a mouse, score and rated experience fell in a straight line from 25 to 125 ms of local delay (43 experienced players) [study]. The delay between a button and a picture was noticed from about 51 to 90 ms, by some people below 40 ms [study, abstract]. Set the budget by the fastest precise action in the game; slower games and other devices suffer less.
- **When players report lag, first look for lost input**: a press read in the wrong loop, a press during a lock that nobody stores, a flag that another script clears.

## Where delay comes from in Unity

| Place | What to do |
| --- | --- |
| `Input.GetAxis` with keys | it ramps up: at sensitivity 3 a key needs 0.33 s to full value [engine]. `GetAxisRaw`, or the Input System |
| physics | a press read in `Update` reaches `FixedUpdate` in the next frame at the earliest, and `Interpolate` draws one step late [engine]. Start pose, sound and dust in `Update` ([code](#input-buffer-and-coyote-time-jump-buffer-grace-time)) |
| Animator | no exit time and no long blend in front of the pose that answers: [animation](animation-motion.md) |
| smoothing of stick, mouse or camera | smooth the picture, not the input |
| queued frames | `QualitySettings.maxQueuedFrames`: 2 by default on PC, used by D3D11, D3D12 and Vulkan; 1 lowers delay and can lower the frame rate [engine] |
| sound | Project Settings > Audio > DSP Buffer Size: Best Latency for hits and rhythm, at the cost of performance [engine] |
| display | cannot be fixed in code. Measure the whole way on the target device: [check](check-feel.md) |

## Press, release, tap, hold, double tap

- **Gameplay acts on the press**, also with buttons drawn on a touch screen. Buttons in menus act on the release, so that sliding off cancels.
- **An interaction decides how late `performed` comes** [engine, defaults of Input System 6.7]:

| Interaction | `performed` | Default |
| --- | --- | --- |
| none, Press | at the press point | half way (0.5) |
| Tap | on release | up to 0.2 s |
| Hold | while held | after 0.4 s |
| Slow Tap | on release | after 0.5 s |
| Multi Tap | on the last release | up to 0.75 s between taps |

- Never put an urgent action on Tap, Slow Tap or Multi Tap. Tap and hold on one button: start the tap action on the press and let the hold grow out of it; if they exclude each other, the less urgent one waits.
- `WasPressedThisFrame()` is true at the press even if the interaction has not performed [engine]. Start charge pose, sound and progress ring from it.
- Holds, mashing and two buttons at once need an alternative in the [settings](comfort-options.md).
- **Two buttons "together" never arrive together.** Give presses within about 0.05 s [start] one defined result. Start the first action at once and let the second press turn it into the other one, with its cost paid back. Left and right held at once: the last press wins, or zero; decide it.
- Shift+B must not also fire B: Improved Shortcut Support > Priority Consumption, and a Priority above 0 on the Shift+B action [engine].
- One button with several meanings only if pose or display shows the current state. Practiced hands slip into the habitual button, so rare and dangerous actions start differently.

## Input buffer and coyote time (jump buffer, grace time)

A press just before the action is possible waits for it; a press just after it stopped being possible still counts.

```csharp
[Serializable]
public sealed class ActionWindow
{
    [EditorTooltip("Seconds a press waits for its moment. Always longer than one fixed step, or presses get lost.")]
    [SerializeField, Range(0.03f, 0.3f)] private float _buffer = 0.1f;
    [EditorTooltip("Seconds the action stays allowed after its condition ended (coyote time).")]
    [SerializeField, Range(0f, 0.3f)] private float _grace = 0.1f;

    private double _pressUntil = -1d;
    private double _allowUntil = -1d;

    public void Press(double now) => _pressUntil = now + _buffer;
    public void Allow(double now) => _allowUntil = now + _grace;
    public void Clear() => _pressUntil = _allowUntil = -1d;

    public bool TryUse(double now)      // true once: one press, one jump
    {
        if (now > _pressUntil || now > _allowUntil) return false;
        Clear();
        return true;
    }
}
```
```csharp
private void Update()                   // Update Mode "Dynamic Update", the default
{
    if (!_jumpAction.action.WasPressedThisFrame()) return;
    _window.Press(Time.timeAsDouble);
    TryJump(Time.timeAsDouble);         // the answer shows in the frame of the press
}
private void FixedUpdate()
{
    double now = Time.fixedTimeAsDouble;
    // Speed: the jump's own speed (jump page). The speed of the body is also upward on a lift and uphill
    if (IsGrounded() && _motion.Speed <= 0f) _window.Allow(now);
    TryJump(now);                       // a press that had to wait
}
private void TryJump(double now)
{
    if (_window.TryUse(now)) Jump();    // sets the speed, starts pose, sound and dust
}
private void OnDisable() => _window.Clear();
```

- A `CharacterController` does all of it in `Update` with `Time.timeAsDouble`: allow, press, `TryJump`, then move. A dynamic body has no `_motion.Speed`: use a flag that `Jump()` sets and the first step without rising clears.
- **Values**: 0.1 s for both [start]. No study was found, and single games differ widely: buffers from 1 to 2 frames (an old Mario game) to 0.23 s (Braid), 0.1 s of coyote time in Celeste. Up to 0.2 s [start] for moves that ask for several things at once, such as a wall jump.
- **Times, not counters**: a counter that falls in `Update` stands still while the component is disabled and fires after a cutscene.
- **Scaled time** stands still while `Time.timeScale` is 0. So a press during a hit stop still moves the character afterwards, and one from before the pause menu too: call `Clear()` when the menu opens.
- Presses during a stun should count: keep the reading component enabled and let only the mover ask later.
- Keep the last press only, no queue. Buffer jump, dodge, attack. Do not buffer what spends items, buys or confirms.
- The button may be released before the buffered jump starts: short hop. Poll `IsPressed()`, do not wait for a release event.
- Where the timing is the game (parry, rhythm), do not add or widen windows unasked.

## Commitment, cancel windows, refused input

- **Lock-outs** are accepted when the player chose the move, sees its weight and gets something for it, such as a heavy punch of about 0.75 s in a fighting game. No lock on starting to run, turning and routine landings.
- If players press again during a lock, they take it for a fault: show pose, cost and gain. Store the press and fire it at the first frame that allows it. Which moves cut which: [combat](combat.md), [animation](animation-motion.md).
- **A refused press gets an answer too**: short, different from success, naming the reason (empty bar shakes, dry click). Quieter than success; ten presses do not stack: [failed interaction](../game-feel-recipes/doors-breaking-use.md).

## Pause, focus, map change

- A Button action that is enabled while its button is down does not fire until the next press; a Value action (stick) reacts at once [engine, default of Initial State Check]. So switch the action map in pause instead of testing a flag in each script.
- Focus lost with Run In Background on: held actions get `canceled`, and actions that fire on release do not fire [engine]. Charge shots, drags and aim modes need a `canceled` path that puts everything back.

## Touch

- Targets of 15 mm on phones and 24 mm on tablets, movable and scalable by the player.
- An object under a dragging finger shows delays that no button shows. Set its position directly, without smoothing, and draw it beside or above the finger, where the gap is not seen.
- `EnhancedTouch` tracks each finger; treat `Canceled` as release without the action [engine].
- `EventSystem.pixelDragThreshold` is 10 pixels by default [engine], about 0.6 mm at 450 dpi (calculated): taps turn into drags. Set it from `Screen.dpi` (0 if unknown [engine]), about 2.5 mm [start].

Open only if: the action aims or picks a target: [aim and selection](aim-selection.md); it moves the character: [movement](movement.md), [jump](jump.md); it is a menu control: [interface](interface.md).

Sources: Input System 6.7 manual, https://docs.unity3d.com/Packages/com.unity.inputsystem@6.7/manual/index.html; Liu, Claypool et al., Lower is Better?, 2021, https://web.cs.wpi.edu/~claypool/papers/csgo-lag-21/paper.pdf; Raaen, Eg, Griwodz, 2014, https://doi.org/10.1109/netgames.2014.7008962 (abstract); Pichlmair, Johansen, Designing Game Feel: A Survey, 2020, https://arxiv.org/abs/2011.09201; Thorson, Celeste and Forgiveness, https://www.maddymakesgames.com/articles/celeste_and_forgiveness/; Xbox Accessibility Guideline 107, https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/107; Swink, Game Feel, chapters 2, 5, 7 and 15 to 17.
