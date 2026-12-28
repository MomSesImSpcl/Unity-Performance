# GF-A09: When a delay is noticed: buttons, touch dragging, pen: Kaaresoja et al. 2014; Raaen et al. 2014; Ng et al. 2012; Jota et al. 2013; Annett et al. 2014

- Source: S1 Topi Kaaresoja, Stephen Brewster, Vuokko Lantz, virtual touch button and feedback latency, 2014, https://doi.org/10.1145/2611387 ; S2 Raaen, Eg, Griwodz, visual delay after a button press, 2014, https://doi.org/10.1109/netgames.2014.7008962 ; S3 Ng et al., direct touch with low latency, 2012, https://doi.org/10.1145/2380116.2380174 ; S4 Jota et al., latency and direct touch pointing, 2013, https://doi.org/10.1145/2470654.2481317 ; S5 Annett, Ng, Dietz, Bischof, Gupta, How Low Should We Go? Understanding the Perception of Latency While Inking, 2014, https://sites.ualberta.ca/~wfb/publications/C-2014-GI-Latency.pdf
- Read: S5 most of the text; S1 to S4 abstract only
- Kind: peer-reviewed studies
- Checked against the original: as read above

## Findings

### GF-A09-F01: Target ranges for the answer to a touch button: touch 5 to 50 ms, sound 20 to 70 ms, picture 30 to 85 ms
- Evidence: study (n not in the abstract), virtual button on a touch screen, delays 0 to 300 ms, one feedback channel at a time
- Says: Feedback seemed simultaneous with the press at 5 ms for vibration, 19 ms for sound and 32 ms for the picture on average. Judged button quality dropped between 70 and 100 ms for vibration and sound, and between 100 and 150 ms for the picture.
- When: Menus and on-screen buttons. These are delays after the press, not offsets between channels. Continuous aiming needs less (GF-A08).
- Where: S1, abstract
- For: ui, input, haptics, audio

### GF-A09-F02: The delay between a button and a picture is noticed from about 51 to 90 ms, by some people below 40 ms
- Evidence: study (n not in the abstract)
- Says: Median detection limits lay between 51 and 90 ms depending on the method; the most sensitive people noticed less than 40 ms.
- When: Single button actions such as jump, attack, menu press.
- Where: S2, abstract
- For: input, ui

### GF-A09-F03: Dragging under a finger shows delays far smaller than pressing a button does
- Evidence: study (n not in the abstracts)
- Says: People preferred lower latency well below 10 ms when dragging, while touch systems of that time had 50 to 200 ms. Performance fell with latency, more for small and far targets.
- When: Touch games where an object sticks to the finger. Since such values cannot be reached by a game, hide the gap: do not draw the object exactly at the finger, or let it follow with an obvious spring (inference by the reader).
- Where: S3, S4, abstracts
- For: input, ui

### GF-A09-F04: Show something cheap at once and let the full answer follow
- Evidence: practice (design proposal of S3)
- Says: The authors propose an immediate, simple visual answer that is followed by the full rendering when it is ready.
- When: Any action whose real result needs time (network, loading, wind-up animation).
- Where: S3, abstract
- For: input, ui, multiplayer, orchestration

### GF-A09-F05: Lag becomes visible through a reference next to the lagging object
- Evidence: study, pen on a screen, n = 12 per experiment
- Says: In inking, delay was noticed only from about 50 ms, against 2 to 7 ms for simple dragging in other work. When hand and pen were hidden, delays below 97 ms could not be told apart.
- When: Custom cursors next to a system cursor, held objects in VR, dragged cards. Hiding the hardware cursor removes the reference (inference by the reader).
- Where: S5, results
- For: input, ui

## Conflicts
- Limits differ by a factor of ten because the tasks differ (press, drag, draw). A single "human latency limit" does not exist.

## Follow up
- Full texts of S1 and S2 for sample sizes
- Deber et al. 2015, https://doi.org/10.1145/2702123.2702300 , on small improvements for direct and indirect touch
