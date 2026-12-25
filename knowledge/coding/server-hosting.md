# Running game servers: ports, secrets, containers, deployment, logs, builds

Read this only when the task is about operating a dedicated server or backend: server build, Docker, Kubernetes, Agones, firewall, secrets, deployment, monitoring, build pipeline, backups. Game code does not need it.

**Kind of project.** Only with servers of your own. Hosted services take over parts; the points about secrets, versions and trust between services stay yours.

## A game server is the least trusted of your servers

It reads packets from strangers. Plan as if one could be taken over:

- It holds no database password and no store key. It talks to the backend with a short-lived identity of its own that is valid for its match, and the backend accepts only results for that match, once.
- One match per process, or at least no secrets shared between matches. Restart after a match or after some hours.
- Own network: reachable are the game port and, from inside only, status and metrics. Database, admin tools and metadata service of the cloud are not reachable from it.
- No root, read-only file system, limits for memory, CPU and processes.
- Kubernetes: network policies that deny by default, `restricted` pod security, `automountServiceAccountToken: false` for pods of your own. Agones takes the token away from the container with the game, but only with its default service account; with your own, switch the mount off for that container.

## Server build

- **Dedicated Server build target**; what it leaves out and what not: [build profiles](../authoring/build-profiles.md). Server-only code with `#if UNITY_SERVER` or an own assembly that no client build contains: loot tables, spawn rules, admin commands, addresses. What is in the client build can be read.
- The same release settings as the client ([debug and test access](accounts-api.md#admin-debug-and-moderation)).
- Protocol and content version are checked on joining; too old clients get a clear message.
- Limits everywhere: players, objects, message size, messages per second and connection, time per tick. When overloaded it refuses new matches instead of slowing running ones.
- `Application.targetFrameRate` at the tick rate, or the loop runs as fast as it can. Not with Netcode for Entities, which sets it itself.

## Traffic

- Encryption: DTLS or TLS in the transport for logins, chat and private data. In Netcode for GameObjects `UnityTransport.UseEncryption` with `SetServerSecrets` and `SetClientSecrets`. It protects against others in the network, not against the player.
- UDP without a handshake can be used to send answers to a victim: small answers until the connection is confirmed, and only a transport with a confirmed handshake.
- Attacks with traffic are handled before your server: relay or proxy of the provider, server addresses given only to admitted players. Player as host: use a relay, so players do not see each other's address.
- Limits per address must allow for many players behind one address.

## Secrets, builds, updates

- Secrets in the secret store of the platform, different ones per environment, exchangeable without a new build. Not in the repository, the image, `ProjectSettings`, ScriptableObjects or logs. A secret that was published is replaced, not deleted from the history.
- Build pipeline: least rights for the job token, third-party actions pinned to a commit, signing keys only for the release job, no secrets for builds of foreign pull requests.
- Packages with fixed versions and the lock file in the repository. A new package needs a look at its origin and maintenance.
- Test data and test accounts never in the live environment; live data not on developers' machines.
- Deployment step by step, with a way back that has been tried. Database changes in two steps: first a form both versions understand.

## Seeing and recovering

- Log: who, what, result, match id, request id. Not: tokens, passwords, addresses longer than needed, whole packets. Line breaks from player text removed.
- Alarms on what shows errors and misuse: refused requests per kind, sum of created currency per hour, credits without a source, failed logins, tick time.
- Backups that have been restored once. For an economy also a restore to a moment, and a plan for items traded since.
- A switch per feature that can be used without a build: trade, shop, uploads, ranking. For an exploit in the economy this is the first step; then find the affected entries in the ledger, correct with new entries, and only then switch it on again.
