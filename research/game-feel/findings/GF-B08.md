# GF-B08: Jesse Schell, public material on interest curves, indirect control and feedback, 2001 to 2009

- Source: (1) "GDC 2001: Interactive Theme Park Rides", https://gamedeveloper.com/design/gdc-2001-interactive-theme-park-rides ; (2) GDC 2009 slides "The Art of Game Design: A Book of Lenses", https://web.cs.wpi.edu/~rich/courses/imgd4000-d09/lectures/schell-GDC09.pdf ; (3) interview, https://killscreen.com/conversation-jesse-schell-author-art-game-design
- Read: (1) whole, (2) text layer whole, (3) whole. The book "The Art of Game Design" itself was NOT read. Nothing by Schell on "juiciness" was read first-hand.
- Kind: first-party developer (1); talk (2, 3)
- Checked against the original: the pages themselves. (1) The page's author field differs from the biography at the end, which names Schell; authorship of the text is `unsure`.

## Findings
### GF-B08-F01: Steer a free player with landmarks, moving guides and events, not commands
- Evidence: practice
- Says: In Disney's Pirates of the Caribbean ride game a tall landmark was in view from every heading, ships to shoot sailed toward the interesting places, and an invisible barrier turned the boat back. Many guests believed they had found the sea serpent themselves, as intended.
- When: Open space with a time limit. Landmarks alone are not enough: ignored ones were backed by ambush ships that appeared when nothing was in range.
- Where: source 1, "Architectural Weenies" to "The Waterspout"; source 3
- For: camera, environment, orchestration

### GF-B08-F02: Pace as hook, alternating action and calm, then a climax that comes to the player
- Evidence: practice
- Says: A short non-interactive opening, then free play where fights alternate with short calm, then a final battle forced at about 4.5 of 5 minutes because reaching it could not be guaranteed.
- When: Short sessions with player-chosen routes.
- Where: source 1, pacing section
- For: orchestration, genre

### GF-B08-F03: The losing ending is as spectacular as the winning one
- Evidence: practice
- Says: Defeat shows the own ship exploding and sinking, made at least as exciting as victory so that players still leave satisfied.
- When: One-shot attractions. Where players must learn why they lost, clarity has to come first (my inference).
- Where: source 1
- For: rewards, orchestration

### GF-B08-F04: Never ignore fire input to limit fire rate; limit it where the player can feel it
- Evidence: practice
- Says: Software timers on the physical cannons frustrated guests because the cannon did not answer. A heavy pull string held the rate to about one or two shots a second, and very rapid shots lost power after the first few.
- When: Rate-limited actions. Without special hardware the takeaway is visible or audible wind-up and cooldown (my inference).
- Where: source 1, last part of the social section
- For: input, combat, haptics

### GF-B08-F05: Bend realism for readability
- Evidence: practice
- Says: Cannonballs were colored light blue to stand out, tied to the ship's motion in the rough final battle so they could be followed, and screens away from the speaking villain were darkened to draw the eyes to him.
- When: Fast or moving scenes where projectiles or speakers get lost.
- Where: source 1, "communication between the guest and the game"
- For: combat, particles, camera

### GF-B08-F06: A second information view can pull the player out of the game
- Evidence: practice
- Says: A captain-only map was ignored or stared at, so players shouted about targets nobody else saw. It was removed. No numbers are given.
- When: Shared-screen co-op; a warning for minimaps in general.
- Where: source 1
- For: ui, multiplayer

### GF-B08-F07: Interest over time is planned as a curve
- Evidence: taste
- Says: The slides present the interest curve and indirect control as book chapters, with one line each and a drawn curve. The article abstract, seen only through a search summary (`unsure`), names three parts of interest: inherent interest, presentation and psychological closeness.
- When: Reviewing pacing of a level or session. No values.
- Where: source 2, chapters 14 and 16
- For: orchestration, evaluation

## Conflicts
- F03 rewards failure with spectacle; advice to keep death feedback short for instant retry pulls the other way.

## Follow up
- Schell, J. and Shochet, J., "Designing Interactive Theme Park Rides", IEEE Computer Graphics and Applications 21(4), 2001.
- Schell, J., "Understanding entertainment: story and gameplay are one", Computers in Entertainment 3(1), 2005.
- The book's chapters on interface, interest curves and indirect control.
