# GF-B06: Designing Interfaces (3rd edition), Jenifer Tidwell, Charles Brewer, Aynne Valencia, 2020

- Source: Book: O'Reilly Media, third edition, 2020 (ISBN 978-1-492-05196-1)
- Read: parts of chapters 1, 3, 4, 7, 8, 9 and 10; pages of chapters 2, 5 and 6 found by search only. Chapter 11 not read.
- Kind: book (UI pattern catalog for desktop, web and mobile applications, not for games)
- Checked against the original: printed page numbers where given; figures not seen.

## Findings
### GF-B06-F01: An animated transition starts at once, is short and moves only the affected part
- Evidence: practice
- Says: It should keep the user oriented (where a thing went or came from) and confirm the input. No lag after the input, no whole-screen motion where a part is enough. Large motion can cause motion sickness, so test it.
- When: Changing views, opening and closing panels.
- Where: ch.3, "Animated Transition", pp.202-205
- For: ui, accessibility

### GF-B06-F02: About 300 ms is named for smooth scrolling
- Evidence: start value
- Says: The book cites unnamed research that about 300 ms may be ideal. `unsure`: no source is given, and the figure is about scrolling, not every transition.
- When: First value for a scroll animation only.
- Where: ch.3, pp.202-205
- For: ui

### GF-B06-F03: Repeated inputs are merged into one animation, not queued
- Evidence: practice
- Says: If the user triggers the same move several times quickly, run one combined animation so that nobody waits for a queue to finish.
- When: Scrolling, paging, tab or item cycling.
- Where: ch.3, p.205
- For: ui, input

### GF-B06-F04: Hover tools appear and vanish instantly and move nothing
- Evidence: practice
- Says: No animation, and neither the hover area grows nor the layout shifts. The hovered item is highlighted. Touch has no hover, so the same actions need a tap path.
- When: Tools shown on pointer rollover.
- Where: ch.8, "Hover Tools", pp.378, 387-388
- For: ui, input

### GF-B06-F05: Delays differ: immediate highlight for data rollover, delayed pop-up text
- Evidence: start value
- Says: Data highlighting should react very fast. A highlight mode that dims the rest may wait longer before it turns on and then switch immediately between items. For tooltips the book suggests a hover delay of about one to two seconds.
- When: Pointer input. The tooltip figure is an application default, not tested for games.
- Where: ch.2, p.112; ch.9, "Data Spotlight", p.453
- For: ui

### GF-B06-F06: Under 0.1 s feels immediate, over 1 s needs an indicator
- Evidence: study
- Says: The book repeats Nielsen's limits: below 0.1 s instantaneous, 0.1 to 1 s noticed but the user stays on task, above 1 s a loading indicator is needed. No sample or setup is given here.
- When: Response of the interface to an action. See Conflicts for the 2 s figure.
- Where: ch.8, pp.409-410
- For: ui, input

### GF-B06-F07: A wait shows progress, keeps the rest usable and sits where the action was
- Evidence: practice
- Says: Show what happens, how much is done or how long it takes, and how to stop it; use a spinner only when the amount is unknown. Show the loaded part of a screen at once and put the indicator where the content will appear or on the pressed button.
- When: Loading and long operations.
- Where: ch.6, "Loading or Progress Indicators", pp.328-331; ch.8, pp.408-412
- For: ui

### GF-B06-F08: Long operations offer a cancel that takes effect at once
- Evidence: practice
- Says: Offer cancel above about 2 s. Stop immediately and show that it stopped (after 1 to 2 s users doubt that it worked). Parallel operations get a cancel each. First try to make the wait unnecessary by preloading or showing partial data.
- When: Downloads, matchmaking, long crafting or loading.
- Where: ch.8, "Cancelability", pp.415-417
- For: ui, multiplayer

### GF-B06-F09: Show the result before a costly or hard-to-predict action
- Evidence: practice
- Says: Preview only what matters for the decision, allow committing from the preview and backing out. Game cases are stat comparison, placement ghost and upgrade preview (my mapping, not the book's).
- When: Irreversible, expensive or unclear outcomes.
- Where: ch.8, "Preview", pp.404-408
- For: ui

### GF-B06-F10: Undo keeps a history of at least 10 to 12 named steps
- Evidence: start value
- Says: Steps are named in the user's words, selection and navigation are not recorded, and actions that cannot be undone (purchase, sent message) are treated apart.
- When: Editors, builders, inventory sorting.
- Where: ch.8, "Multilevel Undo", pp.418-421
- For: ui

### GF-B06-F11: Frequent confirmation dialogs stop protecting
- Evidence: practice
- Says: Users learn to press OK by reflex. The book advises against confirmation in most cases and prefers safe, reversible exploration.
- When: Routine actions. Rare irreversible actions are the exception to weigh.
- Where: ch.1, pp.18-19
- For: ui

### GF-B06-F12: One main action stands out, and labels say what will happen
- Evidence: practice
- Says: Mark it by size, contrasting saturated color, button shape, free space and a place at the end of the reading path; a verb label beats an icon alone. Two equal buttons split attention. Labels name the object ("Delete X"), and an action without a target is disabled.
- When: Dialogs, menus, shop and upgrade screens.
- Where: ch.8, pp.384-386, 396-403
- For: ui

### GF-B06-F13: Existing controls stay where they are
- Evidence: practice
- Says: Users remember positions. Adding into empty space is fine, rearranging or compacting breaks memory. Locked steps are shown disabled and enabled when the prerequisite is met.
- When: Menus, HUD, inventories that change with progress.
- Where: ch.1, pp.20-21; ch.4, "Responsive Enabling", pp.220-224
- For: ui

### GF-B06-F14: The same input never does something else in a special mode
- Evidence: practice
- Says: A gesture or button that changes meaning in one mode causes errors, most of all for experienced users who act from habit.
- When: Input mapping across screens and modes.
- Where: ch.1, p.18
- For: input, ui

### GF-B06-F15: Error messages sit next to the field, stay visible and do not rely on color
- Evidence: practice
- Says: Validate when the field loses focus, not on the first keystroke. Use text, weight or icon beside red. Prevent errors first with limited choices and defaults. A disabled submit button and an always active one with a message are both possible, with a trade-off.
- When: Name entry, settings, account forms.
- Where: ch.10, "Error Messages", pp.524-531
- For: ui, accessibility

### GF-B06-F16: A color that carries meaning gets a second cue
- Evidence: practice
- Says: Add shape or text to red and green distinctions; the book states about 10% of men and 1% of women have some color blindness. Check the design in grayscale.
- When: Status, rarity, team and damage colors.
- Where: ch.5, p.258
- For: accessibility, ui

### GF-B06-F17: Touch targets have a minimum size and space around them
- Evidence: start value
- Says: At least 48 x 48 dp (about 9 mm) on Android and 44 x 44 pt on iOS, with gaps; the hit area may extend into empty space around the icon.
- When: Touch screens.
- Where: ch.6, "Touch Targets" (near p.298) and "Generous Borders" (near p.325)
- For: ui, input, accessibility

## Conflicts
- Instant, motionless hover tools (F04) against the common game habit of scaling and bouncing buttons on hover.
- The book gives 1 s as the limit for showing an indicator (pp.409-410) and about 2 s in the pattern's use condition.
- The advice comes from application UI; games may use transitions for mood, where F01 is still the safer default for frequent actions.

## Follow up
- Response Times: The 3 Important Limits, Jakob Nielsen, https://oreil.ly/6IunB (not opened)
- 10 Usability Heuristics for User Interface Design, Jakob Nielsen, https://www.nngroup.com/articles/ten-usability-heuristics/ (not opened)
