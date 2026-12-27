# GF-B05: The Design of Everyday Things, Don Norman, 2013

- Source: Book: Basic Books, revised and expanded edition, 2013
- Read: chapters 1 and 2; chapter 3 from natural mapping onward; chapter 4; chapter 5; one section of chapter 6 (deliberately difficult design). Rest not read.
- Kind: book
- Checked against the original: page numbers taken from the printed running heads in the text; figures not seen

## Findings
### GF-B05-F01: Every action needs feedback that arrives at once; about 0.1 s is already noticeable
- Evidence: practice
- Says: Even a 0.1 s delay can unsettle, and modern systems aim to acknowledge any operation within 0.1 s. With late feedback people conclude the input was lost and repeat it, which can stack the effect or toggle it back off.
- When: Any input. For long work, acknowledge the input at once and report progress separately. No study is cited for the 0.1 s figure.
- Where: ch. 1 "Feedback", p. 23; ch. 2, pp. 59-60
- For: input, ui, audio, multiplayer

### GF-B05-F02: Feedback must say what happened, not only that something happened
- Evidence: taste
- Says: A bare beep or flash reports an event without saying what or what to do next, and can be worse than silence because it distracts and worries. Reusing one light or tone with different blink or beep patterns for several states is unreadable.
- When: Choosing sounds, flashes, vibration: distinct outcomes need distinguishable signals.
- Where: ch. 1, pp. 23-25
- For: audio, ui, haptics, combat

### GF-B05-F03: Too much feedback is worse than too little; users tune it out or switch it off
- Evidence: practice
- Says: Constant announcements, flashes and beeps make people ignore or disable all of them, so the critical ones are lost. All actions should be confirmed, but unobtrusively by default.
- When: Every feedback budget, above all for frequent events and ambient situations.
- Where: ch. 1, pp. 24-25; ch. 5, pp. 200-201
- For: orchestration, audio, ui, accessibility

### GF-B05-F04: Rank signals by priority, including among the important ones
- Evidence: practice
- Says: Unimportant information is shown quietly, important signals are made to capture attention, and in an emergency even the important ones need an order. Uncoordinated sources that all signal "urgent" together produce noise that hampers solving the problem. A warning must both attract attention and say what the event is, loud enough to be noticed and not so loud that it distracts.
- When: Several systems can signal at once (damage, low health, low ammo, objectives, chat): coordinate them in one place rather than per system.
- Where: ch. 1, p. 25; ch. 5, pp. 200-202
- For: orchestration, audio, ui, combat, haptics

### GF-B05-F05: Speech warnings carry precise information while eyes are busy, but fail when they overlap
- Evidence: practice
- Says: Spoken messages reach a player looking elsewhere, but several at once, a noisy scene or ongoing conversation makes them unintelligible or disruptive.
- When: Voice barks and announcer lines: one at a time, with priority; care when players talk to each other.
- Where: ch. 5, pp. 201-202
- For: audio, multiplayer, orchestration

### GF-B05-F06: Sound informs about what the eyes cannot see; make it carry the nature of the event
- Evidence: practice
- Says: Natural sounds tell material and kind of contact (hit, slide, break, bounce) and state changes, also off screen. Synthetic sound should be built to give that kind of information. Sounds that please at first easily become annoying with repetition, and where players expect sound, silence reads as failure.
- When: Impact, footstep, interaction and machine audio. Repetition is the main risk.
- Where: ch. 4 "Using Sound as Signifiers", pp. 155-157
- For: audio, environment

### GF-B05-F07: Frequent continuous sounds should locate and inform without alarming; aggressive sounds only for rare events
- Evidence: practice
- Says: For electric-vehicle warning sounds the criteria were: announce presence, convey place, speed and direction, and not annoy; harsh sirens are tolerable only because they are rare and short. Standard sounds are learnable, too much individual variation confuses.
- When: Designing loops and warnings (enemy presence, engines, hazards).
- Where: ch. 4, pp. 158-161
- For: audio, environment, accessibility

### GF-B05-F08: Signifiers must show where and how to act; affordance alone is invisible
- Evidence: practice
- Says: A possible action that cannot be perceived needs a perceivable signal (shape, outline, highlight, sound). A signifier that suggests the wrong action misleads; games may do so on purpose where finding out is the challenge.
- When: Interactables in the world and in UI, especially on touch where the whole screen affords touching.
- Where: ch. 1, pp. 10-20
- For: ui, environment, input, genre

### GF-B05-F09: Natural mapping: control, effect and feedback share position and direction
- Evidence: practice
- Says: Best is a control on the object itself, next best close to it, then the same spatial layout. Up reads as more. Feedback belongs close to what it describes.
- When: HUD ability slots versus buttons, radial menus, prompts, meters.
- Where: ch. 1, pp. 20-22; ch. 3, pp. 113-117; ch. 2, p. 72
- For: input, ui

### GF-B05-F10: Up/down and camera-like directions are not universally "natural"; follow one metaphor and offer the other
- Evidence: practice
- Says: Whether a control moves the view or the content depends on the user's metaphor; the author found his audiences split on which of two buttons means "next". Trouble comes when a product switches metaphor; conventions are worth keeping unless the new way is far better.
- When: Scroll direction, look inversion, list and page navigation: be consistent, make inversion a setting (the setting is an inference from the split, not stated).
- Where: ch. 3, pp. 118-122; ch. 4, pp. 145-150
- For: input, camera, accessibility

### GF-B05-F11: Two gulfs: the player must see what can be done (feedforward) and what happened (feedback)
- Evidence: practice
- Says: Execution is bridged by signifiers, constraints, mapping and a conceptual model; evaluation by feedback and the same model. Feedback has to be in terms of the player's goal and expectation, not internal state.
- When: Checklist per action: can the player tell what is possible, what happened, and whether that was what was wanted.
- Where: ch. 2, pp. 38-43 and 71-73
- For: ui, input, evaluation

### GF-B05-F12: A wrong conceptual model makes controls unusable; feedback should teach the real one
- Evidence: practice
- Says: Controls that suggest independent effects when they interact, or effects that show hours later, cannot be learned. People build a causal story from whatever appears next to their action, and a useful model need only predict, not be exact.
- When: Charge, cooldown, combo, stamina, aim assist and other hidden rules: show the variable that drives them. Do not fire unrelated effects right after an input, players will read them as caused by it.
- Where: ch. 1, pp. 25-31; ch. 2, pp. 56-61
- For: ui, combat, input, orchestration

### GF-B05-F13: Three levels need different feedback: visceral look and sound, behavioral expectation and result, reflective memory
- Evidence: practice
- Says: The visceral level reacts instantly to sensory quality regardless of usability. The behavioral level holds learned skill, where each action carries an expectation that feedback confirms or denies; feedback reassures even when the result is bad, and its absence removes the sense of control. The reflective level is slow and judges afterwards, and a bad ending or strong frustration can color the whole memory. Three-level split is a stated oversimplification.
- When: Decide which level an effect serves: instant juice (visceral), readable outcome (behavioral), summary and reward screens (reflective).
- Where: ch. 2, pp. 49-56
- For: orchestration, rewards, evaluation

### GF-B05-F14: Separate slips from mistakes; skilled players slip more
- Evidence: practice
- Says: A slip is the right intention executed wrong, a mistake is a wrong goal or plan. Automatic behavior makes experts prone to slips: a common action captures a rarer one with the same start, similar-looking targets get confused, one control with several modes does the wrong thing.
- When: Input and HUD design: make different actions look, sound and sit differently from the first step.
- Where: ch. 5, pp. 170-179
- For: input, ui, combat

### GF-B05-F15: Avoid modes; where one is needed, make it impossible to miss
- Evidence: practice
- Says: Mode errors are most likely when the active mode is not visible and has to be remembered across interruptions.
- When: Aim or build mode, weapon or ammo type, vehicle or on-foot controls, toggle crouch: show the state persistently on the avatar, reticle or HUD.
- Where: ch. 5, pp. 177-179 and 206-208
- For: input, ui, animation, camera

### GF-B05-F16: Prefer undo to confirmation; reserve friction for what cannot be reversed
- Evidence: practice
- Says: Confirmations arrive when the user is already sure and are clicked through, especially when expected; they catch some slips but rarely mistakes. Better: make the action reversible (several undo levels, delayed destruction), or highlight the object about to be affected and name action and object in the prompt, and check implausible amounts.
- When: Selling, dismantling, overwriting saves, spending premium currency.
- Where: ch. 5, pp. 202-206
- For: ui, rewards, input

### GF-B05-F17: Guide after an error instead of only signalling it
- Evidence: taste
- Says: Show what was wrong and let the player fix it from that message; accept approximate input where intent is clear; keep what was already done and never force a restart.
- When: Failed placement, insufficient resources, invalid target, forms.
- Where: ch. 2, pp. 64-67; ch. 5, pp. 198-199
- For: ui, input, accessibility

### GF-B05-F18: Assume interruption: keep goal and current state visible
- Evidence: practice
- Says: Interrupted people forget what they decided and where they were; systems should keep the goal, plan and state available so work can resume. Multitasking degrades performance.
- When: Pause and resume, mobile play, multi-step crafting or quests.
- Where: ch. 5, pp. 185 and 199-201
- For: ui, accessibility

### GF-B05-F19: Constraints prevent errors better than warnings, but a nuisance constraint gets disabled
- Evidence: practice
- Says: Physical, logical, semantic and cultural constraints limit the possible actions, ideally visibly before the attempt rather than by failing afterwards. Safety gates that hinder normal use are defeated by users, so keep the friction minimal.
- When: Gating actions in UI and controls (greyed buttons, snapping, valid-placement preview).
- Where: ch. 4, pp. 125-131 and 141-145
- For: ui, input

### GF-B05-F20: Games may withhold clarity on purpose, but only on the challenge itself
- Evidence: taste
- Says: Games are an accepted case of deliberately breaking usability; even then only the intended hard part should be hard and the rest should follow normal principles.
- When: Deciding whether an unclear signal is intended difficulty or a defect.
- Where: ch. 6, pp. 255-257
- For: genre, evaluation

## Conflicts
- Against "add more juice": too much feedback is called worse than too little (F03).
- "Immediate" feedback versus deliberate impact delays (hit stop, wind-up): the book addresses acknowledgment of input, not authored timing; the two need to be kept apart.
- Against confirmation dialogs as the standard protection (F16).

## Follow up
- Emotional Design, Don Norman (2004): the three levels in detail
- The Design of Future Things, Don Norman (2007): automation and feedback
