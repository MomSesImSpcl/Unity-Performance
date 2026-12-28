# GF-A10: Frame rate, frame time spikes and changing latency: Tokey et al. 2025, 2026; Schmid et al. 2023, 2026; Klein et al. 2024; Janzen and Teather 2014

- Source: S1 Tokey, Spjut et al., Impact of Frametime Spikes on Performance and Quality of Experience in Platformer Games, 2026, https://web.cs.wpi.edu/~claypool/papers/spikes-fdg-26/paper.pdf ; S2 Tokey, Boudaoud, Kim, Spjut, Claypool, Timing Matters: The Impact of Event-Specific Frametime Spikes in First-Person Shooter Games, 2025, https://web.cs.wpi.edu/~claypool/papers/frame-stutter-qomex-25/paper.pdf ; S3 Tokey et al., frame rates from 7 to 500, 2026, https://doi.org/10.1145/3837059 ; S4 Janzen, Teather, frame rate and target selection, 2014, https://doi.org/10.1145/2559206.2581214 ; S5 Klein et al., frame time variation, 2024, https://doi.org/10.1109/cog60054.2024.10645568 ; S6 Schmid, Halbhuber, Fischer, Wimmer, Henze, Small Latency Variations Do Not Affect Player Performance in First-Person Shooters, 2023, https://doi.org/10.1145/3611027 ; S7 Schmid et al., Effects of Small Latency Variations in 2D Target Selection Tasks, 2026, https://epub.uni-regensburg.de/78952/1/varying-latency-chi26.pdf
- Read: S1, S2, S6, S7 most of the text; S3, S4, S5 abstract only
- Kind: peer-reviewed studies (S4 is a pilot)
- Checked against the original: as read above

## Findings

### GF-A10-F01: One long frame of 150 ms or more costs jumps in a platformer, 75 ms does not
- Evidence: study, n = 31, SuperTux at 60 frames per second, spikes of 0, 75, 150 and 225 ms
- Says: Success dropped significantly from 150 ms on (F(3, 976) = 6.73, p < .001), mostly in hard jumps. Rated smoothness fell with spike size in every task, also at 75 ms.
- When: Keep loading, pooling growth and garbage collection away from jumps and other precise moments. The authors give the same advice.
- Where: S1, results and discussion
- For: movement, input, evaluation

### GF-A10-F02: The moment of a stutter decides how bad it is
- Evidence: study, n = 38, custom shooter at 500 frames per second, spikes of 75, 225 and 675 ms during reload, fast mouse movement or targeting
- Says: Only spikes while targeting lowered accuracy and score. All spikes lowered rated experience. 75 ms was nearly always acceptable, except while targeting (about 10 % unacceptable). 675 ms while targeting was almost never acceptable.
- When: If work cannot be avoided, place it in reload, menu or transition moments. This lowers the damage, it does not remove it.
- Where: S2, results
- For: combat, input, orchestration

### GF-A10-F03: Performance gains end around 90 frames per second, visible smoothness goes on
- Evidence: study, n = 44, first-person shooter, 7 to 500 frames per second
- Says: Player performance levels out after about 90 frames per second. Perceived smoothness still rises up to 500.
- When: Shooter with mouse on a PC. An older pilot (S4) found 14 % better target selection at 60 against 30 frames per second and no clear difference between 45 and 60.
- Where: S3, S4, abstracts
- For: input, evaluation, genre

### GF-A10-F04: Even frame times matter: 12 ms of variation is seen, 4 ms hardly
- Evidence: study (n not in the abstract), 30 to 240 Hz
- Says: A frame time variation of 12 ms lowered perceived smoothness, 4 ms hardly did.
- When: Prefer a steady lower rate to a changing higher one when the variation is above this size (the preference is the reader's inference).
- Where: S5, abstract
- For: camera, evaluation

### GF-A10-F05: Small swings in input latency do not hurt on top of the base latency
- Evidence: study, n = 28, shooter, 50 or 150 ms base latency with 0 or ±50 ms variation; moderate evidence for no effect (Bayes factors about 5 to 7)
- Says: Base latency clearly hurt performance and experience, variation did not. In 2D pointing, static targets showed a small negative effect of variation and moving targets none.
- When: Lower the mean input latency first. This concerns latency variation only, not visible stutter (F01 to F04).
- Where: S6, S7, results
- For: input

## Conflicts
- "60 frames per second are enough" holds roughly for performance in some studies, not for perceived smoothness.
- "Stutter outside of fights is harmless" is wrong for rated experience (F02).

## Follow up
- A newer paper of the same group on stutter and graphics (2026) was too large to load
