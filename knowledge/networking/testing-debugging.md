## Testing and debugging networked games

Library-agnostic. Local instances share one network interface and show almost no latency, so a game that feels fine locally proves nothing.

### Bad-network testing

- **[HARD RULE] Test under simulated bad networks from the first networked feature on**, not before release. Starting values: **100–150 ms** latency on desktop, **200–300 ms** on mobile, **5–10%** packet loss, about **50 ms** jitter. Adjust for target platform, region and design.
- Tools by build type: Editor, the transport's debug simulator or Unity's Network Simulator (Multiplayer Tools package; Editor only); development builds, custom code that injects the same conditions; release builds, clumsy (Windows), Network Link Conditioner (macOS/iOS), dummynet (scriptable, macOS).

### Connection test matrix

Cover every case before calling a networked feature done:

- **Join**: new session, rejoin after leaving or after hosting, late join into a running game, denied connection. Late joiners must receive the full current state from the server.
- **Leave**: graceful disconnect, timeout, loss of the host/server. Session objects reset if not destroyed; the client can join a new game afterwards.
- **Session restart**: start a new session after shutting down the previous one without state leaking from it (especially client-hosted games).
- **Host/server shutdown**: graceful, clients are notified, external services (lobby, relay) are informed.

### Debugging

- **[DEFAULT] Every netcode log line carries the network tick and the client ID**, so logs from several instances merge into one timeline. Keep these logs allocation-free on hot paths ([string system](../zero-gc/string-system.md)).
- In debug builds, stamp each rendered frame with client ID and frame number; record client and server side by side.
- Draw network positions and intentions with `Debug.DrawRay`/`Debug.DrawLine`.
- Raise the transport's disconnect timeout while debugging with breakpoints, or the paused instance drops out.
- A large `Time.fixedDeltaTime` (e.g. 0.2) slows the simulation down to follow it step by step; debugging only, never shipped.

### Automation

- **[DEFAULT] Choose the network role by command-line argument** (e.g. `-mode server|host|client`, checked only outside the Editor) so scripts launch server and client builds for automated tests; write one `-logfile` per instance. Windowed resolution helps side-by-side runs.
