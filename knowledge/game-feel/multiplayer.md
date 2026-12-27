# Multiplayer feedback: what may start before the server answers, corrections, duplicates, rollback

Open when an action of a player is confirmed, corrected or refused by a server or host, or when several players see the same effect. Who decides what: [movement and hits](../coding/movement-hits.md); how prediction works: [latency and prediction](../networking/latency-prediction.md); API of Netcode for GameObjects: [NGO](../networking/ngo.md).

## Split every action: answer now, result later

**At once** goes everything that stays true if the server refuses: "I pressed, my character does it". **After confirmation** goes everything that would be a lie: "it hit, it is mine, he is dead".

| Action | At once, on the own screen | Only when the server says so |
| --- | --- | --- |
| shoot, swing, throw | pose, sound, muzzle flash, recoil, tracer; own projectile only if the client predicts it, else the pose covers the wait | hit marker, damage number, health bar, kill, score |
| the shot or blow meets a target | small spark at the contact | the large form: stagger, blood, kill sound, vibration |
| block, parry, dodge | the pose and its sound | "parried", stagger of the attacker, invulnerable look |
| ability | cast pose, sound, button pressed | effect on others, final cooldown |
| pick up, open, use | item or door reacts a little | item in the bag, counter, reward sound |
| buy, sell, craft | button answers, then a waiting state | new balance, item, celebration |
| being hit, own death | nothing | all of it |

- **Small now, large later.** Never take back a big effect that has already played. A spark that turns out to be wrong is forgotten; a kill sound for a living enemy is not.
- An invulnerable look before confirmation is a trap: the shot of another player can still kill.
- Waiting for an answer needs no spinner if the action has a wind-up: throw, cast and open cover the round trip with their own animation.
- **A confirmed hit gets its own signal** (short tone, marker). It is the only honest one.
- Trusted co-op in which the owner decides its own hits needs no split: what the owner sees is true, so play the full form at once.
- Reports of lag: look at the player's own machine first. In a shooter that compensates the network, local delay cost about twice as much as the same network delay (68 players) [study]: [check](check-feel.md).

## The server refuses

End what has started, quickly and without drama: fade the projectile, let the pose run out or blend to idle in about 0.1 s [start], give ammunition and cooldown back. A short dry sound and the reason only if the player can do something about it (out of range, not enough mana). No red screen for a lost packet.

## Corrections without jumps

- **Two transforms**: the simulated body takes the true position at once; the visible child keeps its place and closes the gap in 0.1 to 0.2 s [start]. Camera, weapon and effects hang on the visible one. The collider never follows the smoothing. Smooth correction halved the annoyance of jumps in one arcade-style game [study, reported in a survey].
- **Large errors snap** (respawn, more than about 2 m [start]), better behind a fade. Clear trails first.
- Death, a lost round and a refused purchase are never smoothed: say them clearly.
- A correction makes no feedback of its own: no landing dust, footstep or camera shake because the position was moved. Start those from the predicted state change, not from the distance moved.
- **Netcode for GameObjects 3.2**: `AnticipatedNetworkVariable` and `AnticipatedNetworkTransform` snap to the server value by default; `Smooth` blends, and on a client it moves the real transform with its collider. For a planned jump the authority calls `NetworkTransform.Teleport`, so that interpolation draws no glide [engine].

## Other players are shown in the past

Remote objects are interpolated and therefore late [engine]; an RPC runs in the frame in which it arrives [engine, NGO 3.2.1 source]. A shot sent as RPC flashes before the visible figure has raised the weapon.

- Start effects of others from their interpolated state (shot counter, action id and its tick), or delay the message to the same render time.
- For others the calm form: no camera shake, no vibration, no stop, except for what hits the player or explodes near them.
- Late joiners and players who come back into view get the state (door open, shield up, burning) without the effect of its beginning.

## Nothing plays twice

- **One id per event**: player, tick, action. Whoever predicted it notes the id; the confirmation with the same id adds only what was missing (marker, number), and one with an unknown id plays the whole effect.
- The server does not send an effect back to the client that already played it, or that client drops it by id.
- **Ticks run again after a correction are silent.** Emit sound, particles, vibration and shake only the first time a tick is simulated. Netcode for Entities: `NetworkTime.IsFirstTimeFullyPredictingTick` in the prediction loop; not for interpolated ghosts, which run outside it, where the flag is always false [engine].
- Host and client on one machine: the host is both, so the same code path must not play the predicted and the received effect.

## Rollback (fighting games, lockstep with prediction)

- Collect effects during resimulation and start them after it, from the final state.
- An effect shorter than the rollback may never be seen: important signs last longer than the usual depth, or the game adds a frame or more of input delay.
- **Sounds are state**: which sound since which frame. After a rollback stop the ones that never happened and start missed ones part way in. It matters most where a wrong sound misleads (knockout, block).
- An effect that changes the result (a cloud that hides, debris that blocks) belongs to the simulation.

## Hit stop, slow motion, pause

- **`Time.timeScale` stays at 1.** The network does not slow down with it: NGO advances its time by `Time.unscaledDeltaTime`, while `FixedUpdate`, animation, the interpolation of `NetworkTransform` and `Smooth` follow the scale [engine, NGO 3.2.1 source]. The client falls out of step with the match.
- Hit stop: picture of the two figures, only for the player who hit: [hit stop](hit-stop-time.md#hit-stop-without-timetimescale-only-the-two-figures-multiplayer). Start it with the predicted contact or leave it out: one that waits for the server freezes a later pose. So no second stop when the kill is confirmed.
- Slow motion or pause for everybody is a rule: the server slows its own simulation. Everything else fakes it with picture and sound.
- The menu does not pause the match; say so in the menu.

## What a cue tells the opponent

Ask for each cue: who sees or hears it, and what do they learn? In one shooter a shield recharge sound gave away hiding players.

- Hit markers and damage numbers for targets the player cannot see are information. Decide on purpose whether to show them.
- The server leaves such events out for clients that must not know; muting them on the client hides nothing: [what a client may know](../coding/player-requests.md#send-each-client-only-what-it-may-know).
- Cosmetics keep silhouette and hit volume: [variants](visual-feedback.md).

## Fair for the one who defends

- Latency eats the reaction time of the defender. Longer signs, or a small fixed delay on attacks: one melee game took 33 ms, which cut the lost time at 100 ms latency to 66 ms. Cost: every attack answers later, so only where defense is a matter of reaction.
- **Rewinding helps the shooter and costs the target**: at 250 ms about 8 % of the hits struck players already behind cover [study, reported in a survey]. Cap it, and show the target where the shot came from: direction, attacker, kill view.

## What goes over the network

- The event, not the effect: "hit, target 7, strong, at this point". Each client picks particles and sound from it, by its quality settings and options. Effects that follow from replicated state need no message.
- Decoration may get lost: unreliable, no queue, dropped when late.
- **Two random sources**: looks never draw from the generator of the rules, or client and server drift apart.
- A dedicated server creates no particles, sounds, cameras or feedback components.

**Check** with 150 ms, 50 ms jitter and 5 % loss ([how](../networking/testing-debugging.md)): does every press answer in its frame? Does any hit, sound or number come twice? Refuse one action in ten on purpose: does anything stay behind? Watch a second player: do sound and pose fit?

Sources: Unity [Dealing with latency](https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@3.2/manual/learn/dealing-with-latency.html), [Client anticipation](https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@3.2/manual/advanced-topics/client-anticipation.html), [Netcode for Entities](https://docs.unity3d.com/Packages/com.unity.netcode@7.2/manual/index.html); Bernier, Latency Compensating Methods, 2001, https://www.gamedevs.org/uploads/latency-compensation-in-client-server-protocols.pdf; Liu, Xu, Claypool, survey of latency compensation, 2022, https://doi.org/10.1145/3519023; Liu, Claypool et al., network against local latency, 2021, https://web.cs.wpi.edu/~claypool/papers/csgo-net-local-21/paper.pdf; GGPO developer guide, https://github.com/pond3r/ggpo/blob/master/doc/DeveloperGuide.md; Ubisoft, Input delay in For Honor, https://www.ubisoft.com/en-ca/game/for-honor/news-updates/4qgcoZf3m61lpWD8GlN4JO/input-delay-in-for-honor.
