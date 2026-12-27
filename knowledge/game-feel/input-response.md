# Input response: delay, input buffer, coyote time, hold and tap, cancel, refused input, touch

Open when code reads a button, key, stick or finger and starts an action from it. Setting up actions: [Input System](../authoring/input-system.md). Which loop reads a press, Update Mode: [input timing](../authoring/input-timing.md).

## How fast is fast enough

- **What counts is the first visible change, not the end of the response.** A slow ramp feels responsive if its first frames show a clear step (speed, lean, pose, sound). A ramp whose start is too small to see feels late, although the value already changes. Put slowness behind the first step.
- "Below 100 ms nobody notices" is wrong. In a shooter with a mouse, score and rated experience fell in a straight line from 25 to 125 ms of local delay (43 experienced players) [study]. The delay between a button and a picture was noticed from about 51 to 90 ms, by some people below 40 ms [study]. Set the budget by the fastest precise action in the game. Below about 20 ms only a few players still gained (3 of 8) [study].
- When response and natural animation conflict, response wins, and a video does not show the delay: [animation](animation-motion.md).
- **Swallowed presses feel like delay** (small laboratory study) [study]. When players report lag, first look for lost input: a press read in the wrong loop, a press during a lock that nobody stores, a flag that another script clears.

## Where delay comes from in Unity

| Place | What to do |
| --- | --- |
| `Input.GetAxis` with keys | it ramps up: at sensitivity 3 a key needs 0.33 s to full value [engine]. `GetAxisRaw`, or the Input System |
| Tap, Hold, Multi Tap on the action | see the next section |
| physics | a press read in `Update` reaches `FixedUpdate` in the next frame at the earliest, and `Interpolate` draws one step late [engine]. Start pose, sound and dust in `Update` |
| Animator | no exit time and no long blend in front of the pose that answers: [animation](animation-motion.md) |
| smoothing of stick, mouse or camera | smooth the picture, not the input |
| queued frames | `QualitySettings.maxQueuedFrames`: 2 by default on PC, used by D3D11, D3D12 and Vulkan; 1 lowers delay and can lower the frame rate [engine] |
| sound | Project Settings > Audio > DSP Buffer Size: Best Latency for hits and rhythm [engine] |
| display | cannot be fixed in code. Measure the whole way on the target device: [check](check-feel.md) |

## Press, release, tap, hold, double tap

- **Gameplay acts on the press.** Buttons in menus and on touch screens act on the release, so that sliding off cancels.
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
- Holding and mashing need an alternative in the settings (toggle, or hold instead of mashing).
- **Two buttons "together" never arrive together.** Give presses within about 0.05 s [start] one defined result. To add no delay, start the first action at once and let the second press turn it into the other one, with its cost paid back. Left and right held at once: the last press wins, or zero; decide it.
- Shift+B must not also fire B: Improved Shortcut Support > Priority Consumption [engine].
- One button with several meanings only if pose or display shows the current state. Practiced hands slip into the habitual button, so rare and dangerous actions start differently.

## Input buffer and coyote time (jump buffer, grace time)

A press just before the action is possible waits for it; a press just after it stopped being possible still counts.

```csharp
[Serializable]
public sealed class ActionWindow
{
    [Tooltip("Seconds a press waits for its moment. Never below one fixed step, or presses get lost.")]
    [SerializeField, Range(0.02f, 0.3f)] private float _buffer = 0.1f;
    [Tooltip("Seconds the action stays allowed after its condition ended (coyote time).")]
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
    if (_jumpAction.action.WasPressedThisFrame()) _jump.Press(Time.timeAsDouble);
}
private void FixedUpdate()
{
    double now = Time.fixedTimeAsDouble;
    if (IsGrounded() && VerticalSpeed <= 0.01f) _jump.Allow(now);   // not in the first steps of a jump
    if (_jump.TryUse(now)) Jump();
}
private void OnDisable() => _jump.Clear();
```

- **Values**: 0.1 s for both [start]. No study was found; cited buffers reach from 1 to 2 frames (an old Mario game) to 0.23 s (Braid), Celeste uses 0.1 s of coyote time. Up to 0.2 s for moves that ask for several things at once, such as a wall jump.
- **Times, not counters.** A counter that falls in `Update` stands still while the component is disabled and fires after a cutscene.
- **Scaled time.** It stands still while `Time.timeScale` is 0, so a press during a hit stop counts afterwards. For the same reason call `Clear()` when the pause ends.
- Presses during a stun should count: keep the reading component enabled and let only the mover ask later.
- Keep the last press only, no queue. Buffer jump, dodge, attack. Do not buffer what spends items, buys or confirms.
- The button is already released when the buffered jump starts: short hop. Poll `IsPressed()`, do not wait for a release event.
- Windows repair small errors of a player who meant the right thing. Where the timing is the game (parry, rhythm), do not widen them unasked.

## Commitment, cancel windows, refused input

- **Lock-outs** are accepted when the player chose the move, sees its weight and gets something for it. Heavy punches of about 0.75 s passed; a block of that length before running starts did not. No lock on walking, turning and routine landings.
- Fault or intended? If pose, cost and gain explain why nothing happens, it is commitment. If the player presses again, it is a fault.
- During a lock store the press and fire it at the first frame that allows it. Which moves cut which: [combat](combat.md), [animation](animation-motion.md). There is no study on the right cancel window.
- **A refused press gets an answer too**: short, different from success, naming the reason (empty bar shakes, dry click). Quieter than success; ten presses do not stack: [failed interaction](../game-feel-recipes/doors-breaking-use.md).
- Online melee with reaction defense: a small fixed delay on attacks (33 ms in For Honor) returns time to the defender; never a random one: [multiplayer](multiplayer.md).

## Pause, focus, map change

- A Button action that is enabled while its button is down does not fire until the next press; a Value action (stick) reacts at once [engine]. So switch the action map in pause instead of testing a flag in each script.
- Focus lost with Run In Background on: held actions get `canceled`, and actions that fire on release do not fire [engine]. Charge shots, drags and aim modes need a `canceled` path that puts everything back.

## Touch

- Targets of 15 mm on phones and 24 mm on tablets, movable and scalable by the player.
- An object under a dragging finger shows delays that no button shows [study]. Do not try to glue it to the finger: offset it, or let it follow with a clear spring.
- `EnhancedTouch` tracks each finger; treat `Canceled` as release without the action [engine].
- `EventSystem.pixelDragThreshold` is 10 pixels by default [engine], about 0.6 mm at 450 dpi (calculated): taps turn into drags. Set it from `Screen.dpi`, about 2.5 mm [start].

Open only if: the action aims or picks a target: [aim and selection](aim-selection.md); it moves the character: [movement](movement.md), [jump](jump.md); it is a menu control: [interface](interface.md).

Sources: Input System 6.7 manual (timing, built-in interactions, initial state checks, background behavior, shortcut support), https://docs.unity3d.com/Packages/com.unity.inputsystem@6.7/manual/index.html; QualitySettings.maxQueuedFrames, https://docs.unity3d.com/6000.7/Documentation/ScriptReference/QualitySettings-maxQueuedFrames.html; Liu, Claypool et al., Lower is Better?, 2021, https://web.cs.wpi.edu/~claypool/papers/csgo-lag-21/paper.pdf; Spjut et al., 2021, https://arxiv.org/abs/2105.10498; Raaen et al., 2014, https://doi.org/10.1109/netgames.2014.7008962 (abstract); Ng et al., 2012, https://doi.org/10.1145/2380116.2380174 (abstract); Wen et al., 2017, https://discovery.ucl.ac.uk/1567818/; Pichlmair, Johansen, Designing Game Feel: A Survey, 2020, https://arxiv.org/abs/2011.09201; Thorson, Celeste and Forgiveness, https://www.maddymakesgames.com/articles/celeste_and_forgiveness/; Ubisoft, Input delay in For Honor, 2018; Xbox Accessibility Guideline 107, https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/107; Swink, Game Feel, chapters 2, 4, 5, 7 and 15 to 17; Norman, The Design of Everyday Things, chapters 1, 2 and 5.
