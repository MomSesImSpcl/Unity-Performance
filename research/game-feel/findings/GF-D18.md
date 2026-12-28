# GF-D18: High dynamic range audio in Frostbite, Moellerstedt and colleagues (DICE), with an account from the maker of an audio middleware, n.d. / 2013

- Source: https://www.slideshare.net/slideshow/adaptive-mixing-in-frostbite/3128152 ; https://designingsound.org/2013/06/21/finding-your-way-with-high-dynamic-range-audio-in-wwise/
- Read: slide text only (no notes); article whole, through a summarizing fetch
- Kind: first-party developer (slides); guideline (article)
- Checked against the original: no

## Findings
### GF-D18-F01: Tag sounds with world loudness and let a moving window decide what is audible
- Evidence: practice
- Says: Loudness at the listener sets a window that ducks or culls quieter sounds; levels span hearing threshold to about 130 dB. It works on logical values, not waveform compression.
- When: Many sources with very different loudness (battlefield shooter).
- Where: slides
- For: audio

### GF-D18-F02: Loudness is only a proxy for importance
- Evidence: practice
- Says: It serves as priority in an FPS, but special cases such as first-person focus need their own handling.
- When: Add explicit priority where quiet sounds matter.
- Where: slides
- For: audio, orchestration

### GF-D18-F03: Window that ignores the sound's envelope leaves a hole after a loud hit
- Evidence: practice
- Says: Without envelope tracking a long loud asset holds the window up; window movement too fast colors the sound, badly set attack or release pumps. A gentler use: ordinary mix, only a few sounds above the threshold.
- When: Using HDR in middleware.
- Where: article
- For: audio

## Conflicts
- Against GF-D17: loudness-based HDR found insufficient for threat mixing.

## Follow up
- Anders Clerwall, GDC 2009, How HDR Audio Makes Battlefield: Bad Company Go BOOM
