# GF-A13: Sound against picture: ITU-R BT.1359-1 1998; van Eijk et al. 2007; Halbhuber et al. 2022; Adelstein et al. 2003

- Source: S1 ITU-R Recommendation BT.1359-1, relative timing of sound and vision for broadcasting, 1998, https://www.itu.int/dms_pubrec/itu-r/rec/bt/R-REC-BT.1359-1-199811-I!!PDF-E.pdf ; S2 van Eijk et al., conference abstract on synchrony of a Newton's cradle, 2007, https://imrf.info/2007/viewpaper.php%3fid=13&print=1.html ; S3 Halbhuber et al., sound delay in a first-person shooter, 2022, https://doi.org/10.1145/3543758.3543760 ; S4 Adelstein et al., tap and sound, 2003, https://doi.org/10.1145/958432.958448
- Read: S1 whole; S2, S3, S4 abstract only
- Kind: S1 guideline built on tests, the others peer-reviewed studies
- Checked against the original: S1 yes, the others the abstracts

## Findings

### GF-A13-F01: Sound that comes early is noticed much sooner than sound that comes late
- Evidence: study (viewer tests behind a broadcast guideline; people speaking on television)
- Says: Average detection limits: sound about 45 ms early or about 125 ms late. Average limits of what viewers accept: about 90 ms early or 185 ms late.
- When: When the two cannot match exactly, let the sound come slightly late, never early. For impacts, which have a sharper onset than speech, aim tighter than these values.
- Where: S1, opening considerations and appendix 1
- For: audio, animation, orchestration

### GF-A13-F02: For a visible collision, people are stricter about early sound; without visible approach this changes
- Evidence: study (n not in the abstract)
- Says: With a swinging ball that is seen to hit another one, sound before contact was noticed more easily. When only the movement after the hit was visible, the pattern reversed.
- When: Weapon hits, landings, doors: place the sound on the frame of contact, not on the start of the animation. The sound file must have no silence before its onset (inference by the reader).
- Where: S2, abstract
- For: audio, combat, animation

### GF-A13-F03: Half a second of sound delay spoils a shooter, small delays are not clearly shown to matter
- Evidence: study, n = 24, first-person shooter, sound delayed by 0, 40, 270 and 500 ms
- Says: Delay raised tension and lowered positive feelings; at 500 ms negative feelings rose. Skilled players were more affected.
- When: The abstract does not claim harm at 40 ms. Wireless headphones can add delays the game cannot control, so sound must not be the only cue for a timed reaction (inference by the reader).
- Where: S3, abstract
- For: audio, accessibility, combat

### GF-A13-F04: Touch and sound of a tap: differences of about 24 ms are noticeable
- Evidence: study (n not in the abstract), tap with a hammer
- Says: The smallest noticeable change of the offset was 24 ms and did not depend on how long the sound was. The onset counts, not the length.
- When: Controller vibration with hit sound: start both in the same frame (at 60 frames per second one frame is 16.7 ms).
- Where: S4, abstract
- For: haptics, audio

## Conflicts
- A study of a virtual button reported far wider limits, 179 ms when sound came first and 451 ms when touch came first (Brahimaj et al. 2023, https://doi.org/10.1109/toh.2023.3268842, abstract). Method and stimulus differ. Use the stricter values for impacts.
- "Sound must be exact to the frame" is stricter than the evidence for late sound and right for early sound.

## Follow up
- van Eijk et al. 2008, https://doi.org/10.3758/PP.70.6.955 , for measured windows (could not be loaded)
