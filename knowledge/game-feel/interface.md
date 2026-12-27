# Interface feedback: buttons, focus, menus, drag and drop, bars, counters, tooltips, notifications, errors

Open when you build or change something a player clicks, selects, drags or reads on the screen. It holds for uGUI and UI Toolkit alike; how to build it in the project's system: [UI code](../coding/ui.md), [uGUI](../coding/ugui.md), [UI Toolkit](../coding/ui-toolkit.md), [tweens](../coding/tweens.md). Interactions with values: [buttons, bars, dragging](../game-feel-recipes/buttons-drag.md).

## States of a button or control: hover, focus, press, disabled

| State | What the player sees | How fast |
| --- | --- | --- |
| hover, focus | the same highlight for both; nothing moves its place, its hit area does not grow | first change in the same frame, done within 0.1 s |
| pressed | darker, smaller or lower, on the press | same frame |
| released on it | the action runs; the result is the main feedback | |
| slid off, then released | back to rest, nothing happens | 0.1 s |
| selected | a steady mark, different from hover | 0.1 s |
| disabled | gray **and** a second sign (lock, text), with the reason on hover or focus | no motion |
| waiting (server, loading) | stays visible, shows that it works, takes no second press | same frame |

- **Answer on the press, act on the release**, so that a wrong press can be cancelled by sliding off. uGUI `Button.onClick` and the `ClickEvent` of UI Toolkit already do this for pointers; `OnSubmit` of gamepad and keyboard runs the action at once [engine]. Only what loses its use with the delay (shooting, an instrument) acts on the press.
- On a touch button the answer felt simultaneous with the press up to about 30 ms for the picture and 20 ms for the sound; the button was judged worse from 100 to 150 ms and from 70 to 100 ms [study].
- uGUI fades its colors over 0.1 s, also in pause [engine]. For a crisp press lower Fade Duration, or use Sprite Swap. In UI Toolkit `transition-duration` stands on the base style, not on `:hover`, or the way back has none [engine].
- One sound per use: the press is silent or a tick, the accepted action sounds. Confirm, cancel and refuse differ: [sound](sound.md).

## Gamepad and keyboard focus

- Every screen sets a focus when it opens and gives it back to the control that opened it when it closes. A mouse player does not see it until a direction key is pressed.
- **uGUI: `interactable = false` on the selected button clears the selection** [engine], and a gamepad player is stuck. While a purchase waits, keep the button interactable and ignore the press in code, or select a neighbour first.
- An item that leaves a list (sold, used) hands the focus to its neighbour, not to the start of the list.

## Motion: short, interruptible, never a lock

- Durations and curves: [easing](easing.md#how-long-size-distance-frequency). Leaving is shorter than entering, often used means shorter, a screen opened a hundred times has none.
- **A transition never blocks input.** The new screen takes input in the frame in which it is asked for; the motion only follows. A press during the opening completes it and counts.
- Reversed halfway: turn round from the current value. Several presses quickly (tabs, pages): one move to the last target, no queue.
- **Move only the part that changes**, from where the player acted: a panel grows out of its button. Whole-screen slides and zooms cost comfort; the reduced version is a cross-fade or an instant change: [options](comfort-options.md).
- **Exception**: a window that opens by itself in play ignores confirm for 0.3 to 0.5 s [start], since the player was pressing for something else.
- Existing controls keep their place. A new button goes into free space, a locked one is shown locked.
- Do not wait for `TransitionEndEvent` alone: a cancelled transition sends `TransitionCancelEvent` instead [engine]. Whether USS transitions follow `Time.timeScale` is not documented: test the pause menu.

## What stands out

- One main action per screen: larger, stronger color, at the end of the reading path. Its label says what will happen: "Sell 3 for 60", not "OK".
- Spend the effort on what decides play: health, ammunition, target, price. In shooters only changes to relevant display content changed performance and experience [study].
- Moving menu backgrounds next to text can be stopped by the player.

## Bars: health, experience, progress

- **The front of the bar and the number are always the truth**, in the frame of the change. What animates is the lost part behind it: it waits, then shrinks ([shader and values](../shader-recipes/ui-meters.md)). No overshoot.
- Low health is a state with its own look, not a series of flashes.
- Loading of unknown length: an activity sign without percent, no invented progress.

## Counters: money, score, experience

- The model holds the real number at once, and every decision (can I pay?) uses it. The label runs after it in 0.3 to 0.8 s [start] and ends on it exactly.
- A new amount during the run starts from the number on the screen. The change itself stands beside it for a moment: "+250".
- The label does not run where the number is a decision in progress: a price that depends on it, a timer, ammunition.

```csharp
public struct CountUp
{
    private long _from, _target;
    private float _age, _seconds;

    public long Shown { get; private set; }

    public void Snap(long value) => Shown = _from = _target = value;

    public void RunTo(long value, float seconds)
    {
        _from = Shown; // from what is on the screen, also in the middle of a run
        _target = value;
        _age = 0f;
        _seconds = seconds;
    }

    // True when the text has to be written again.
    public bool Tick(float unscaledDeltaTime)
    {
        if (Shown == _target) return false;
        _age += unscaledDeltaTime;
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

Opening or hiding the screen calls `Snap`. Digits without garbage: [text](../coding/text.md#show-numbers-and-composed-text).

## Drag and drop, sliders, scrolling

- Taking hold is answered at once (lift, shadow); valid targets light up **while** dragging, and the target under the pointer shows what will happen: swap, merge, refuse.
- The item belongs to its old place until the drop is accepted. Escape, right click, lost focus, a closed window or lost pointer capture all put it back.
- Snapping: a small pull near the target, final snap in about 0.1 s [start]. It must be possible to pull it off again.
- The finger covers what it drags: draw the item above it. Lag under a finger and the drag threshold: [touch](input-response.md#touch).
- Offer the same with click and click, and with a gamepad: take, move, place.
- UI Toolkit: `CapturePointer`, and an answer to `PointerCaptureOutEvent` [engine].
- Slider: the effect (volume, brightness) follows while dragging.

## Tooltips, waiting, notifications

- **Tooltip**: appears after about 0.4 s [start] without motion, at once when the pointer goes on to the next item. Gamepad: on focus. Touch: a tap or hold, since it has no hover. It never covers the item it explains.
- **Waiting**: up to 1 s the pressed state is enough; longer needs a sign at the place where the result will appear, from about 2 s with a way to cancel that acts at once. The rest stays usable.
- **Notifications**: at most 3 at once [start], equal ones merge ("Wood x12"), the rest waits. In a fight only what concerns the fight appears; rewards come after it. A warning of danger is never in this queue.
- What must be read stays until the player closes it, or its time can be set in the options.

## Errors and undo

- **The message stands next to the cause and says what is missing**: "40 gold short" at the price, not a window with "Error". Text or icon besides red. It stays until something changes.
- **Better, prevent it before the attempt**: price in another color, invalid slot marked while dragging. A disabled button without a reason is worse than one that explains itself when pressed.
- **Undo instead of a question**: buy back, put back, restore. Players press through frequent confirmations by reflex.
- Ask only when it is rare and cannot be undone (real or premium money, a unique item, a save file). Then name action and object: "Dismantle Sword of Dawn". If you use hold to confirm, offer another way: long holds shut some players out.

## Touch targets

At least 9 mm (48 dp on Android, 44 pt on iOS) with space around them; for controls used in play 15 mm on phones and 24 mm on tablets as the first layout [start]. The hit area may be larger than the picture (uGUI Raycast Padding).

## Used for the hundredth time

No opening animation, no repeated question, last position and filter kept, one key for the frequent path, "sell all" and "craft 10" instead of ten rounds.

Sources: Kaaresoja, Brewster, Lantz, 2014, https://doi.org/10.1145/2611387 (abstract); Caroux et al., 2022, https://doi.org/10.1080/0144929x.2022.2081609 (abstract); Unity 6.7 documentation: UI Toolkit transitions, transition events, click events, pointer capture; uGUI 2.7.0 source (Button, Selectable, ColorBlock); Google, Material motion, https://m1.material.io/motion/duration-easing.html; Xbox Accessibility Guidelines 103, 107, 116 and 117; https://gameaccessibilityguidelines.com/full-list/; WCAG 2.2, 2.3.3; Tidwell, Brewer, Valencia, Designing Interfaces, chapters 1, 3, 4, 6, 8 and 10; Norman, The Design of Everyday Things, chapters 1, 2, 4 and 5.
