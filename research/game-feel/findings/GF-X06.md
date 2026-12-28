# GF-X06: Web Content Accessibility Guidelines 2.2, criteria 2.2.2 and 2.3.1 to 2.3.3, W3C, 2023

- Source: https://www.w3.org/TR/WCAG22/ and https://www.w3.org/WAI/WCAG22/Understanding/three-flashes-or-below-threshold.html , .../animation-from-interactions.html
- Read: the criteria and the two Understanding pages
- Kind: guideline
- Checked against the original: no
- Scope: written for web content; applying it to games is borrowing its thresholds, not a game requirement, and never a medical guarantee.

## Findings
### GF-X06-F01: Nothing flashes more than 3 times per second unless below the flash thresholds (2.3.1, level A)
- Evidence: practice
- Says: Passes with at most three general or red flashes in any one second, or with a combined concurrent flashing area of at most 0.006 steradians within any 10 degree field (25 % of it). At the reference 1024x768 viewing the 10 degree field is about a 341x256 px block; a quarter of it is 21,824 px, about 3 % of that screen. 2.3.2 (AAA) drops the area and threshold exceptions.
- When: everything on a page, tested at the largest viewing scale; closer viewing or zoom makes "passing" areas riskier; VR is not addressed
- Where: Understanding 2.3.1
- For: accessibility, ui, particles

### GF-X06-F02: Flash thresholds in relative luminance
- Evidence: practice
- Says: General flash: opposing changes of 10 % or more of relative luminance with the darker state below 0.80. Red flash: opposing transitions where one state has R/(R+G+B) of 0.8 or more and the CIE u'v' chromaticity difference exceeds 0.2. Fine balanced patterns with elements under 0.1 degree are exempt. HDR with a dark state of 160 cd/m2 or more uses Michelson contrast of 1/17 or more.
- When: automated checks of captured frames
- Where: Understanding 2.3.1
- For: accessibility, evaluation

### GF-X06-F03: Motion triggered by interaction can be disabled unless essential (2.3.3, level AAA)
- Evidence: practice
- Says: Covers added movement or resizing such as slides, zooms and parallax. Instant appearance and changes of color or opacity that keep size, shape and position do not count; blur may count after an errata. Movement needed to scroll content is essential.
- When: UI transitions and effects started by the user; respect the system reduced-motion preference
- Where: Understanding 2.3.3
- For: ui, camera, accessibility

### GF-X06-F04: Auto-started motion beside other content lasting over 5 s needs pause, stop or hide (2.2.2, level A)
- Evidence: practice
- Says: Applies to moving, blinking or scrolling content; auto-updating content needs the control regardless of the 5 s. Essential motion is exempt.
- When: idle UI loops, tickers, animated backgrounds
- Where: criterion 2.2.2
- For: ui, accessibility

## Conflicts
- Area: WCAG 25 % of a 10 degree field, XAG 118 about 20 % of the screen. They are different measures: at the reference viewing WCAG allows about 3 % of the screen, so it is the stricter one there; a television far away fills a smaller field of view.

## Follow up
- ITU-R BT.1702 (flashing in television).
