# Movement, shooting, hits and abilities over the network: prediction, lag compensation, speed, cooldowns, line of sight

Read this when a networked character, vehicle or projectile moves, when a client reports a shot, hit, dash or ability, or when you decide which enemies a client gets. The order of the general checks: [requests from players](player-requests.md). How prediction works: [latency and prediction](../networking/latency-prediction.md).

**Kind of project.** Trusted co-op: the owner moves its own character and reports hits; keep the range limits, they also catch bugs. Competitive play: everything below. Offline: nothing of it.

## Movement

**The client sends what the player pressed, not where the character is**: tick, direction, look angles, buttons, and with each packet the last few inputs again, so that a lost packet does no harm. The server moves the character with its own time step, the client predicts and corrects itself.

- **Direction**: finite, then shortened to length 1. Otherwise (1,1) runs 1.41 times as fast and (50,0) fifty times.
- **One input per tick.** The server runs each tick number once and never more ticks than time has passed: a small buffer (a few ticks) for jitter, the rest is dropped. Without this limit twice as many inputs mean twice the speed.
- **The step length is the server's.** No `deltaTime` in the message.
- Look angles belong to the client; clamp pitch, and turn speed only where the game itself limits it (vehicle, turret).
- Teleport, dash, knockback, mount: the server starts them, so its simulation already contains them.

**If the client has to send positions** (owner authority, physics vehicle, a finished controller): the server compares with the last accepted position. In Netcode for GameObjects that needs an RPC of your own with the position, since the server cannot refuse the updates of an owner-authoritative `NetworkTransform`.

```csharp
// Way that may still be covered. Fills with time, so jitter and lost packets do no harm.
public struct MoveBudget
{
    float metres;
    public bool Accept(Vector3 from, Vector3 to, float maxSpeed, float dt, float maxSaved)
    {
        metres = Mathf.Min(metres + maxSpeed * dt, maxSaved);
        float d = (to - from).magnitude;
        if (!(d <= metres)) return false;      // also refuses NaN
        metres -= d;
        return true;
    }
}
```

`maxSpeed` is the fastest the character can move now, falling, lifts, knockback and vehicles included, plus a few percent for clocks that differ; with a fast fall better one budget each for horizontal and vertical. `dt` is the server's time since the last message, `maxSaved` about half a second of running. Keep the struct in a plain field, as with [`RateLimit`](player-requests.md#limits-per-player). In addition a capsule cast from the old to the new position against the level, or small steps lead through walls. Refused: keep the old position and send it to the owner. This bounds speed, it does not prove that the player moved honestly.

## Hits

The client says "fired at tick T in direction D with weapon W". The server decides who was hit and how much damage it does. There is no RPC with a damage amount or a "I hit player 7" that is believed.

1. Alive, may shoot, owns W and holds it, magazine not empty, W ready by the server's tick.
2. Direction finite and normalised by the server. The start point is the server's own muzzle or eye position. If you take the client's, it must be close to that position and **the line from the server's eye position to it must be free of walls**: otherwise a player behind a corner names a point beyond it and shoots from cover.
3. Take the targets' positions at the moment the shooter saw them, at most the game's own limit back in time. The limit is a design choice: longer favours the shooter, shorter the target. For Netcode for Entities Unity advises a history of 250 to 500 ms; it holds at most 32 ticks, which is 530 ms at 60 Hz and 250 ms at 128 Hz.
4. Ray or shape against those positions, and against walls, in the data that the game itself uses for them. Walls that exist only in a map grid have no collider that a raycast could hit.
5. Take ammunition, set the next shot time, apply damage from the server's weapon table, tell the clients.

- **The delay is a claim of the client** in Netcode for Entities (`CommandDataInterpolationDelay`) and in most own protocols. Without the limit somebody shoots at positions from the distant past.
- **Rewinding needs a history of positions on the server**, not a deterministic simulation.
- **Fire rate**: `if (tick < nextShot) return; nextShot = Math.Max(nextShot, tick - tolerance) + interval;`. `tick` is the server's tick when the request arrives, not the one the client names. Counting from the planned time keeps the rate exact, the tolerance of a few ticks allows for jitter. Keep it below one interval, or several shots pass in one tick after a pause.
- Shotgun, explosion, melee, area effects: the server finds the targets. If the client sends a list, it is at most a hint: limit its length, each target once, check each.
- Projectiles: the server spawns and moves the real one, the client shows its own until then.
- Spread and critical hits: rolled by the server, or from a seed per shot that the server gives only for that shot.

**Fast**: store positions of the last ticks in one flat array (`tick % length * players + player`), test rays against capsules by arithmetic, and only then the walls with a real raycast. Moving all colliders back and forth costs more than 100 times as much for a single shot at 64 players ([numbers](../../numbers/security.md#testing-a-shot-against-earlier-positions)). If the hit needs real colliders (hitboxes per limb), collect the shots of a tick and rewind once per tick value: the moving is expensive, not the ray.

## Abilities, interaction, vehicles

- Cooldown, mana, charges and cast time run on the server; the client shows its copy. An ability sends its id and target, the server looks up everything else.
- Charge time ("held for 2 s"): the server measures between press and release.
- Pick up, open, use: distance to the server's position of both, plus line of sight where walls matter.
- Vehicles: only the driver's inputs count, and the server knows who sits where.

## What the client gets to see

Which enemies a client is sent, and when.

- Send enemies when they can be seen soon: visible now, or from a slightly enlarged position and with some look-ahead for latency and speed. Exactly at the edge they would pop in.
- Sounds, effects and markers give a position away as well: [send only what a client may know](player-requests.md#send-each-client-only-what-it-may-know).
- After losing sight: send "gone" and no more updates; the last position may stay as a memory. On coming back send the whole state (pose, equipment, running action and its remaining time): events in between never arrived.
- Cost: grid by distance first, then rays only for the remaining pairs, spread over several ticks with a cached result, or a visibility table between level cells computed in advance.
- How to switch it on: [visibility](netcode-permissions.md).
- Lockstep and peer-to-peer rollback cannot hide anything, see [who decides](who-decides.md).

Aim assistance and bots work with permitted inputs. The server cannot refuse them, only notice them: [detection](cheat-detection.md).

## Tests

- Direction (50,0), NaN, zero; twice as many inputs per second; the same tick twice; ticks from the future and from long ago.
- Sent positions: jump of 100 m; 1,000 steps of 1 cm through a wall; a long fall; 300 ms without packets and then the whole way at once must be accepted.
- Shot at 10 times the fire rate, with an empty magazine, with a weapon not held, while dead, start point behind a wall, delay of 10 s.
- With 200 ms and 5 % loss an honest player is never corrected while walking straight and never loses a valid shot.
- An enemy behind a wall is not in the data the client received.
