# GF-U10: UI feedback: UI Toolkit transitions and states, uGUI Selectable, 2026

- Source: https://docs.unity3d.com/6000.7/Documentation/Manual/UIE-Transitions.html and linked pages; com.unity.ugui 2.7.0 source
- Read: transition, transition events, pseudo-class, pointer capture pages; Selectable, EventSystem source
- Kind: official docs
- Checked against the original: yes

## Findings
### GF-U10-F01: A transition needs a previous state: it cannot start on the first frame
- Evidence: engine
- Says: It triggers when a style value changes. Add the class in a later frame (e.g. schedule) for appear animations.
- When: intro animations
- Where: UIE-Transitions
- For: ui

### GF-U10-F02: Transition transform, color and opacity; layout properties cost each frame
- Evidence: engine
- Says: translate, scale, rotate avoid layout; color and opacity avoid geometry regeneration. width or margin recompute layout every frame. Set usage hints before adding to the panel, else a one-frame cost.
- When: hover, press, popups
- Where: UIE-Transitions
- For: ui

### GF-U10-F03: Put transition-duration on the base style, not on :hover
- Evidence: engine
- Says: Otherwise the way back has no transition. Start and end values need matching units (0px, not auto).
- When: USS states
- Where: UIE-Transitions
- For: ui

### GF-U10-F04: A changed value mid-transition cancels and restarts from there
- Evidence: engine
- Says: TransitionCancelEvent fires, then a new run; reversing may be faster than the full duration, as in CSS. Do not chain logic on TransitionEndEvent alone: handle cancel. Events fire per property, shorthands per component.
- When: spam-clicked buttons
- Where: UIE-Transition-Events
- For: ui

### GF-U10-F05: Time scale behavior of UI Toolkit transitions: docs do not say
- Evidence: engine
- Says: Verify in play mode before relying on transitions in a paused menu.
- When: pause menus
- Where: UIE-Transitions
- For: ui, orchestration

### GF-U10-F06: Pseudo-states: :hover, :active, :focus, :disabled, :checked
- Evidence: engine
- Says: Touch has no hover; gamepad and keyboard need a visible :focus style equal to hover. No custom pseudo-classes: toggle USS classes.
- When: all interactive elements
- Where: UIE-USS-Selectors-Pseudo-Classes
- For: ui, accessibility, input

### GF-U10-F07: Capture the pointer for drags
- Evidence: engine
- Says: CapturePointer routes later pointer events to the element even outside it; release it and handle PointerCaptureOutEvent, which fires when another element takes capture.
- When: sliders, drag and drop, hold buttons
- Where: UIE-capture-the-pointer
- For: ui, input

### GF-U10-F08: uGUI Selectable color tint fades 0.1 s and ignores time scale
- Evidence: engine
- Says: ColorBlock fadeDuration default 0.1; CrossFadeColor is called with ignoreTimeScale true. An Animation transition uses an Animator, which needs Unscaled Time for pause menus. EventSystem pixel drag threshold defaults to 10 px; on dense screens scale it by DPI.
- When: uGUI menus
- Where: Selectable.cs, ColorBlock.cs, EventSystem.cs
- For: ui

## Conflicts
- None found.

## Follow up
- UIE-create-drag-and-drop-ui.
