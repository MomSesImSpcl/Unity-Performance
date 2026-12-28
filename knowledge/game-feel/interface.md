# Interface feedback: buttons, focus, menus, drag and drop, bars, counters, tooltips, notifications, errors

Open when you build or change something a player clicks, selects, drags or reads on the screen, in uGUI or UI Toolkit. How to build it: [UI code](../coding/ui.md), [tweens](../coding/tweens.md). Interactions with values: [buttons, bars, dragging](../game-feel-recipes/buttons-drag.md).

## States of a button or control: hover, focus, press, disabled

| State | What the player sees | How fast |
| --- | --- | --- |
| hover, focus | the same highlight for both; nothing moves its place, its hit area does not grow | first change in the same frame, done within 0.1 s |
| pressed | darker, smaller or lower, on the press | same frame |
| selected | a steady mark, different from hover | 0.1 s |
| disabled | gray **and** a second sign (lock, text), with the reason on hover or focus | no motion |
| waiting (server, loading) | stays visible, takes no second press; a sign that it works: [waiting](#tooltips-waiting-notifications) | same frame |

- **Answer on the press, act on the release**; sliding off cancels. uGUI `Button.onClick` and the `ClickEvent` of UI Toolkit already do this for pointers; `OnSubmit` of gamepad and keyboard runs the action at once [engine]. Only what loses its use with the delay (shooting, an instrument) acts on the press.
- A touch button was judged worse once its picture came 100 to 150 ms late or its sound 70 to 100 ms [study]: never load the clip or the panel before you show the press.
- uGUI fades its colors over 0.1 s, also in pause [engine]. For a crisp press lower Fade Duration, or use Sprite Swap. In UI Toolkit `transition-duration` stands on the base style, not on `:hover`, or the way back has none [engine].
- One sound per use: the press is silent or a tick, the accepted action sounds.

## Gamepad and keyboard focus

- Every screen sets a focus when it opens and gives it back to the control that opened it when it closes. A mouse player does not see it until a direction key is pressed.
- **uGUI: with nothing selected a direction key does nothing**, and a click beside the controls clears the selection (Deselect On Background Click, on by default) [engine]. At the next direction key select the last control again.
- **uGUI: `interactable = false` on the selected button clears the selection** [engine], with the same result. While a purchase waits, keep the button interactable and ignore the press in code, or select a neighbour first.
- An item that leaves a list (sold, used) hands the focus to its neighbour, not to the start of the list.

## Motion: short, interruptible, never a lock

- Durations and curves: [easing](easing.md#how-long-size-distance-frequency). A screen opened a hundred times has no animation, asks nothing twice and keeps its last position and filter; "sell all" and "craft 10" replace ten rounds.
- **A transition never blocks input.** The new screen takes input in the frame in which it is asked for. A press during the opening completes it and counts.
- Reversed halfway: turn round from the current value. Several presses quickly (tabs, pages): one move to the last target, no queue.
- **Move only the part that changes**, from where the player acted: a panel grows out of its button. Reduced motion: a cross-fade or an instant change: [options](comfort-options.md).
- **Exception**: a window that opens by itself in play ignores confirm for 0.3 to 0.5 s [start], since the player was pressing for something else.
- Existing controls keep their place. A new button goes into free space, a locked one is shown locked.
- Do not wait for `TransitionEndEvent` alone: a cancelled transition sends `TransitionCancelEvent` instead [engine]. USS transitions run on real time, also at `Time.timeScale` 0 (not documented, tried in 6000.7.1): menus move while the game is paused, but an in-game display does not slow down with slow motion [engine].

## What stands out

- One main action per screen: larger, stronger color, at the end of the reading path. Its label says what will happen: "Sell 3 for 60", not "OK".
- Spend the effort on what decides play: health, ammunition, target, price. In shooters only changes to display content that mattered for the task changed performance and experience [study].

## Bars: health, experience, progress

- **The number is always the truth, and the front of the bar never shows more than there is.** A loss moves the front in the frame of the change; what animates is the lost part behind it, which waits and then shrinks ([shader and values](../shader-recipes/ui-meters.md)). A gain (healing, experience) may fill up to its new end, which is marked at once. No overshoot.
- Low health is a state with its own look, not a series of flashes: [limits and parts](../game-feel-recipes/defend-damage.md#low-health-critical-state-heartbeat-red-edge).
- Loading of unknown length: a sign of activity, no invented progress.

## Counters: money, score, experience

- The model holds the real number at once, and every decision (can I pay?) uses it. The label runs after it in 0.3 to 0.8 s [start] and ends on it exactly.
- The change itself stands beside it for a moment: "+250".
- The label does not run where the player acts by it: timer, ammunition, health. In a shop it takes at most 0.5 s, and what can be paid is marked by the real number at once.

```csharp
public struct CountUp
{
    private long _from, _target;
    private float _age, _seconds;

    public long Shown { get; private set; }

    public void Snap(long value) => Shown = _from = _target = value;

    public void RunTo(long value, float seconds)
    {
        if (value == _target) return; // already there or on the way
        _from = Shown; // from what is on the screen, also in the middle of a run
        _target = value;
        _age = 0f;
        _seconds = seconds;
    }

    // True when the text has to be written again.
    public bool Tick(float deltaTime)
    {
        if (Shown == _target) return false;
        _age += deltaTime;
        long next = _target; // the end is the real number, never a rounded one
        if (_age < _seconds)
        {
            double left = 1.0 - _age / _seconds;
            next = _target - (long)((_target - _from) * left * left);
        }
        if (next == Shown) return false;
        Shown = next;
        return true;
    }
}
```

Keep it in a normal field: in a `readonly` one `Tick` changes a copy. `OnEnable` calls `Snap` with the real number and writes the text, or a counter that was hidden during a run goes on from an old value. Menus pass `Time.unscaledDeltaTime`, displays of the running game `Time.deltaTime`. Digits without garbage: [text](../coding/text.md#show-numbers-and-composed-text).

## Drag and drop, sliders, scrolling

- Taking hold is answered at once (lift, shadow); valid targets light up **while** dragging, and the target under the pointer shows what will happen: swap, merge, refuse.
- The item belongs to its old place until the drop is accepted. Escape, right click, lost focus, a closed window or lost pointer capture all put it back.
- Snapping: a small pull near the target, final snap in about 0.1 s [start]; it can be pulled off again.
- The finger covers what it drags: draw the item above it. Lag and drag threshold: [touch](input-response.md#touch).
- Offer the same with click and click, and with a gamepad: take, move, place.
- UI Toolkit: `CapturePointer`, and an answer to `PointerCaptureOutEvent` [engine].
- Slider: the effect (volume, brightness) follows while dragging.

## Tooltips, waiting, notifications

- **Tooltip**: appears after about 0.4 s [start] without motion, at once when the pointer goes on to the next item. Gamepad: on focus. Touch: a tap or hold, since it has no hover. It never covers its item.
- **Waiting**: up to 1 s the pressed state is enough; longer needs a sign at the place where the result will appear, from about 2 s with a way to cancel that acts at once. What the server may already have booked (purchase, trade) cannot be cancelled: closing the window only stops the watching. The rest stays usable.
- **Notifications**: at most 3 at once [start], equal ones merge ("Wood x12"), the rest waits. In a fight only what concerns the fight appears; rewards come after it. A warning of danger is never in this queue.
- What must be read stays until the player closes it, or its time can be set in the options.

## Errors and undo

- **The message stands next to the cause and says what is missing**: "40 gold short" at the price, not a window with "Error". Text or icon besides red. The mark at the price stays until something changes; the text may leave after about 2 s [start] and comes back with the next press.
- **Better, prevent it before the attempt**: price marked, invalid slot marked while dragging. A disabled button without a reason is worse than one that explains itself when pressed.
- **Undo instead of a question**: buy back, put back, restore. Players press through frequent confirmations by reflex. Ask only when it is rare and cannot be undone (real or premium money, a unique item, a save file), and name action and object: "Dismantle Sword of Dawn". Hold to confirm needs another way beside it.

## Touch targets

At least 48 dp on Android (about 9 mm) and 44 pt on iOS, with space around them; controls used in play are larger: [touch](input-response.md#touch). The hit area may be larger than the picture (uGUI Raycast Padding).

Sources: Kaaresoja, Brewster, Lantz, on delay of touch buttons, 2014, https://doi.org/10.1145/2611387 (abstract); Caroux et al., on head-up displays in shooters, 2022, https://doi.org/10.1080/0144929x.2022.2081609 (abstract); Unity 6.7 documentation (UI Toolkit transitions and events), source of uGUI 2.7.0 and Input System 6.7.0; Xbox Accessibility Guidelines 107 and 116, https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/107; Tidwell, Brewer, Valencia, Designing Interfaces, chapters 1, 3, 4, 6, 8 and 10; Norman, The Design of Everyday Things, chapters 2, 4 and 5.
