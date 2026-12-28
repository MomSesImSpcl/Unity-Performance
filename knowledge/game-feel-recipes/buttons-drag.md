# Recipes: button, health bar, inventory drag and drop

Three things a player uses all the time, so the calm column is the usual choice. Words, columns and marks: [reading recipes](reading-recipes.md). Why: [interface](../game-feel/interface.md).

## Button interaction (hover, focus, press, click, confirm)

**Perception**: "The button took my press, and it did what it says." **Fits / not**: every menu and HUD button; keys of a keyboard or an instrument act on the press instead of the release.
**Trigger**: pointer enters or focus arrives; pointer goes down; release on the button or Submit. `0` = that moment, per row.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **highlight**, equal for hover and focus | enter | color, 0.05 s | color and scale 1.03, 0.1 s | glow and scale 1.06, 0.1 s |
| **pressed look** | press, same frame | darker | darker, scale 0.96 | darker, scale 0.92, 2 units lower |
| **back to rest** | release | 0.08 s | 0.1 s | 0.15 s with 5 % overshoot |
| **sound of the accepted action** | release or Submit | quiet click | click | click with a tone per kind of action |
| hover sound | enter | none | none | tick, at most every 0.08 s |
| vibration (gamepad): [tick](../game-feel/haptics.md#start-values-for-a-gamepad-and-what-the-recipes-mean) | Submit | none | none | tick, not for moving the focus |

**Build**: colors and states of the look: [buttons in shaders](../shader-recipes/ui-controls.md), else the transition of the UI system. Scale a child, not the button: a hit area that shrinks under the pointer flickers at the edge. The result of the action (panel opens, item bought) is the main feedback; the panel starts in the same frame, a purchase when it is booked.
**Repeat, cancel**: slid off and released: back to rest, no sound. Quick clicks each count and each restart the scale from the current value. A button that waits for a server ignores further presses and shows it; do not clear the gamepad focus while it waits ([focus](../game-feel/interface.md#gamepad-and-keyboard-focus)).
**Mistakes**: the action waits for the end of the animation; press and release both click; disabled looks like pressed; animation on scaled time stands still in the pause menu.
**Check**: press, slide off, release: nothing may happen. Go through the whole menu with the gamepad only. Click ten times quickly: ten actions, one size.

## Health bar (damage, healing, enemy bar)

**Perception**: "I lost that much, and I have this much left." **Fits / not**: health, shield, stamina of player and enemies; not for values that change every frame, which only follow.
**Trigger**: the health value changed. `0` = that frame.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **number**, and at damage the **front of the bar**, jump to the true value | 0 | at once | at once | at once |
| **lost part** stays pale, then shrinks | 0.4 s after the last hit | 0.3 s | 60 % of the bar per second | 60 % of the bar per second |
| flash of the frame or bar | 0 | none | 0.1 s | 0.1 s, brighter with the damage |
| own bar shakes sideways, damage only | 0 | none | 4 units, 0.15 s | 8 units, 0.15 s |
| healing: light part marks the new value at once, front fills up to it | 0 | 0.3 s | 0.4 s | 0.4 s with a sweep |

**Build**: [bar with a delayed part](../shader-recipes/ui-meters.md) holds shader and code. The front never shows more than there is: a player who dies at "20 %" was lied to. Enemies: bar appears with the first damage and fades 3 s after the last. Low health is a state of its own: [low health](defend-damage.md#low-health-critical-state-heartbeat-red-edge); the rest of the hit: [taking damage](defend-damage.md).
**Repeat, cancel**: each hit restarts the 0.4 s, so a series shows its whole sum; after 1.5 s under fire the pale part shrinks anyway. A hit while healing fills: the front takes the true value at once. New target, respawn or reuse from the pool: both parts jump without animation. Largest value changed: keep the true number, no damage effect.
**Mistakes**: smoothing the front with `Lerp`; overshoot; a bar over every unhurt enemy; damage and healing that differ by color only.
**Check**: three hits in 0.5 s, then a heal during the shrink. Is the number right in every frame, and the front never above it? In gray, can you tell damage from healing?

## Inventory drag and drop (move, swap, stack, equip)

**Perception**: "I hold the item, I see where it fits, and now it lies there." **Fits / not**: slots, equipment, crafting grids; never the only way, since gamepads, switches and many hands cannot drag.
**Trigger**: pointer moved beyond the drag threshold (or "take" by button); drop. `0` = take, then `0` = drop.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **item lifts**, old slot keeps a faint copy (40 %) | take, 0 | shadow | scale 1.08, shadow, 0.08 s | scale 1.15, shadow, 0.1 s |
| **valid slots light up**, invalid ones darken | take, 0 | border | border and fill | border, fill, slow pulse |
| **slot under the pointer shows the result**: swap, "12 + 5", refuse sign | entering a slot | at once | at once | at once |
| **drop accepted**: item snaps to the slot | drop, 0 | 0.06 s | 0.1 s | 0.12 s, slot bounces 5 % |
| **sound of the material**: take, put down | 0 of each | put down only | both | both, by weight |
| **drop refused**: back to the old slot, reason at the item | drop, 0 | 0.12 s | 0.18 s | 0.2 s and dull sound |

**Build**: the item stays in its slot in the model until the drop; the drop is one move that checks and changes both sides: [items](../coding/items-currency.md#change-everything-in-one-step). Drag a separate picture on the top layer that ignores the pointer, or it covers the slot below. Draw it above the finger on touch. Online the item lies in the new slot in a waiting look until the server agrees.
**Repeat, cancel**: Escape, right click, closed window, lost focus, lost pointer capture and an item removed by the game all end the drag and hide the picture. A new take during the snap starts at once.
**Mistakes**: item vanishes from the model while it hangs on the pointer; tiny threshold turns taps into drags ([touch](../game-feel/input-response.md#touch)); slots that pulse without a drag; no way to do it with click and click.
**Check**: drop outside, on the same slot, on a full stack, and close the window while dragging: the number of items is the same each time. Then the same moves with the gamepad.
