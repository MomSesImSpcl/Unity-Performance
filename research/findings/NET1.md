# NET1: Prediction clock, changes over a lossy channel, rounded state, visibility border

- URL: own simulation; public pages per finding
- Retrieved: 2026-12-26; Netcode for Entities 6.6.0 (documentation and source as installed with Unity 6000.6.11f1), Netcode for GameObjects 2.4.4 API page
- Setup: one Node.js script, no engine, no network, fixed random seeds; the tables are in `numbers/networking.md`. The results are counts and errors, not times.
- Status: done

## Findings

### NET1-F01: a queue of inputs on the server never gets shorter by itself, so the client must change its speed
- Claim: a client that stalls for 0.5 s at 30 ticks per second and then sends the missed inputs leaves 15 inputs waiting for good, because the server takes one per tick. With a client that runs at 0.9 to 1.1 times its speed by the length of the queue, 2 wait again 6.5 s later.
- Conditions: server takes exactly one input per tick; steering factor 0.05 per input over the target of 2.
- Evidence: own simulation; Netcode for Entities steers the same way (`ClientServerTickRate.cs`, prediction time scale 0.9 to 1.1, interpolation 0.85 to 1.1, `CommandSlack` 2 plus additional commands 2; `command-stream.md`).

### NET1-F02: changes against the last sent state stay wrong after a lost packet, changes against the last acknowledged state repair themselves
- Claim: at 5 % loss, 4.3 % of the values were still wrong 10 s after the last change when compared with the last sent state, 0 % with the acknowledged state, 0 % when each value is also sent once per second in full. Values sent per tick: 5.0, 26.9, 11.5.
- Conditions: 200 values, 5 % change per tick, round trip 6 ticks. The price of the acknowledged form grows with the round trip and the rate of change.
- Evidence: own simulation; Gaffer On Games, Snapshot Compression (baseline is the newest acknowledged snapshot); Netcode for GameObjects 2.4.4 `NetworkTransform.UseUnreliableDeltas` (one reliable full frame per axis and second).

### NET1-F03: rounding halves the error of cut-off values, and a received rotation needs a check under the root
- Claim: smallest three with 9, 10, 11 and 15 bits per part: largest error 0.45, 0.23, 0.12 and 0.007 degrees rounded, twice that when cut off. With random bits 3.5 % of the messages give a negative value under the root.
- Evidence: own calculation over 200,000 random rotations.

### NET1-F04: a margin between showing and hiding cuts the events at the border
- Claim: 139, 114, 100 and 81 events per minute with a margin of 0, 5, 10 and 20 m on a 100 m radius.
- Conditions: 200 units, random walk with 4 m/s.
- Evidence: own simulation.

### NET1-F05: prediction against a server does not need deterministic physics
- Claim: Netcode for Entities predicts and replays with Unity Physics and states that this is no strict determinism; the server's state corrects the client. Determinism decides only where no state is sent: lockstep and rollback between equals.
- Evidence: `client-server-worlds.md` line 141 and `prediction-n4e.md` line 27 of the installed documentation.
- The same holds for PhysX with `Rigidbody`: own test, 60 s of running, jumping and pushes that the client did not know of, prediction in a physics scene of its own: with corrections above 5 cm the body was 0.8 cm off in the median, without any it ended kilometres away.
