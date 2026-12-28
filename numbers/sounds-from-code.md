# Numbers: sounds from code

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. 6000.7.1f1, Windows x64 release players (IL2CPP Master / CoreCLR), i7-5930K, 48 kHz, DSP buffer 1,024, 32 real voices. Clips made by code (0.3 s, mono, PCM in memory).

## 200 sounds per second: pool with rules, PlayClipAtPoint, one source per object

Rule: [a sound cue asset and a player](../knowledge/audio/sounds-from-code.md#a-sound-cue-asset-and-a-player-with-a-voice-pool). 8 cues in turn at 200 places, 3 to 32 m away, median of 5 runs of 1.2 s in changing order. "Per frame" is the whole frame minus the frame of an empty run.

| Way | Per request | Per frame | Sounding | Garbage per request (CoreCLR) |
| --- | --- | --- | --- | --- |
| player with cooldown 0.05 s and 4 voices per cue | 3 / 2.8 µs | 25 / 21 µs | 24 / 23 | 0 B |
| the same player, 16 voices, no cooldown | 18 µs | 26 / 31 µs | 24 | 0 B |
| `PlayClipAtPoint` | 30 / 34 µs | 72 / 47 µs | 57 / 58 | 76 B |
| an AudioSource on each of 200 objects | 9.8 / 10 µs | 66 / 53 µs | 63 | 0 B |

## Clicks: Stop, volume 0, fade

Rule: [stop without a click](../knowledge/audio/sounds-from-code.md#stop-steal-and-fade-a-sound-without-a-click). A sine of 440 Hz, cut at a random moment, recorded from the finished mix. Bend: the largest second difference of the wave against that of the sine itself, 1 is clean. Median of 10 (largest).

| Way | Bend | Samples until silence |
| --- | --- | --- |
| runs on | 1.0 | |
| `Stop()` | 167 (167 / 235) | 20 / 33 |
| `volume = 0`, `Stop()` later | 4.1 (5.6 / 4.1) | 97 |
| `volume` over 20 ms in `Update` | 2.0 / 2.3 (3.1 / 3.4) | 1,121 |

## Music: change on the bar, layers

Rule: [change the music on the next bar](../knowledge/audio/music-occlusion.md#change-the-music-on-the-next-bar).

- 8 changes at random moments, 240 beats per minute, bars of 2: the new part began at most 0 samples from the bar.
- Two layers with one `PlayScheduled` time: 240 samples apart, as made. The second started with `Play()` a moment later: 1,264 to 2,288 samples instead of 240.
