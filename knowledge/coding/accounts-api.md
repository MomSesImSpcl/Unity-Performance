# Accounts, login and web API: tokens, permissions, admin commands, calls from the game to a backend

Read this whole page before you write the code. It applies when the game knows players by account or talks to a web service: login, session, access and refresh tokens, guest account, Steam or platform login, friends and guilds, chat, cloud function, REST endpoint, `UnityWebRequest` to your own server, API keys, admin and moderator commands, developer console, debug menu.

**Kind of project.** An offline game needs no account and gets none. Co-op by invitation needs the platform's identity at most. With a public backend everything below applies, because every endpoint can be called without the game.

## Who is calling

- **Use a finished login** (Steam, platform, Epic, Unity Authentication, an OpenID provider) instead of passwords of your own.
- **The id from the message is not the identity.** The client gets a ticket or token from the provider, the server has the provider check it (or checks the signature, issuer, audience and end date), and uses the id from the answer.
  - Steam: `GetAuthTicketForWebApi` and the Web API `AuthenticateUserTicket` for a backend; `GetAuthSessionTicket` and `BeginAuthSession` for a game server. The first result of `BeginAuthSession` is only a format check, the player counts as known only after a `ValidateAuthTicketResponse_t` with `k_EAuthSessionResponseOK`. The same callback reports an invalid or cancelled ticket and a missing licence, also later: then the player leaves the match.
  - A ticket for one service is refused by another: check the audience.
- **Joining a game server**: the backend issues a short-lived ticket for this player, this match, this server, usable once. The game server checks it on joining and binds the account to the connection. From then on the connection is the identity.
- **Joining a server that a player hosts**: the host can read everything that arrives there. Never send a password, an access token or a ticket that is valid elsewhere.
  - The backend signs the ticket with a private key, the hosted server checks it with the public key. A shared secret (HMAC) would let every host write tickets for anybody.
  - The ticket names the address to which the client really connects, not a name that the server states. Otherwise a host passes it on and enters another server as this player.
  - Valid for about a minute, usable once. The server takes the time from the backend: the clock of the host's PC may be wrong.
  - The id in it is valid for this server only, so that hosts cannot put their lists of players together.
  - With Steam no ticket of your own is needed: give `GetAuthSessionTicket` the identity of this server as `pIdentityRemote`. That is the address to which the client connects; the server's Steam ID only if it comes from somebody other than the server. `BeginAuthSession` refuses a ticket that was used before.
- **Guest accounts**: lost with the token on the device. Offer linking before something of value exists.

## Tokens in the player

- Short-lived access token in memory; long-lived refresh token in the system's store (Keychain, Android Keystore, Windows Credential Locker or DPAPI), otherwise a file in `persistentDataPath`. `PlayerPrefs` is plain text in the registry or a file.
- Never in logs, crash reports, screenshots, URLs, command lines or the save file that players send to support.
- Refresh once for all waiting calls, not once per call. After "invalid" log in again instead of repeating without end.
- **No secret in the build**: publisher key, database password, service account, private key, signing key for saves. IL2CPP, encryption and splitting strings only delay reading it. Whatever needs a secret runs on the server. Public ids (project id, client id) may be in the build.

## Endpoints

Every endpoint, in this order: size limit, who (token), **may this account do this with this object**, values in range, rule, transaction. Right and change belong together: a method such as `Kick` checks the right and the target's rank again inside its transaction. The third step is the one that is forgotten: `GET /inventory/{playerId}` with somebody else's id must be refused, so take the id from the token.

```csharp
app.MapPost("/guilds/{guildId:long}/kick", async (long guildId, KickRequest body, ClaimsPrincipal user, Guilds guilds) =>
{
    long caller = user.AccountId();                       // from the verified token (own extension method)
    if (!await guilds.HasRight(guildId, caller, GuildRight.Kick)) return Results.NotFound();
    return await guilds.Kick(guildId, body.MemberId, caller) ? Results.Ok() : Results.Conflict();
}).RequireAuthorization().RequireRateLimiting("write");
```

- Accept only the fields of a type made for the request, never the database object: otherwise `role` or `gold` can be sent along.
- Database values as parameters, never put together as text. The same for commands and file names.
- Limits per account, and wider ones per address (a household shares one), stricter for login, codes, purchases and chat. Answer 429 with `Retry-After`.
- Same answer for "does not exist" and "not yours". No exception text or stack trace to the client.
- Requests that change something carry a request id, see [transactions](transactions.md#the-same-request-again).
- Webhooks (payments, platform): check the signature over the raw bytes, the age and the id, answer quickly, process afterwards.
- Services with rules of their own (Unity Gaming Services, Firebase, PlayFab): clients may often write directly until a rule forbids it. Close writing for everything the server is supposed to decide ([Unity's services](transactions.md#cloud-services-instead-of-an-own-database)).

## Calls from the game

- Only `https://` and `wss://`. Never a `CertificateHandler` that accepts everything, also not "for testing": use a real test certificate.
- Pinning a certificate prevents some reading along and breaks the game when the certificate changes. Only with a plan for the change, and not as protection against the player.
- `timeout` on every request, a maximum size for the answer, a few repeats with growing and random pauses and only for errors that pass; writes only with the same request id.
- Answers are [data from outside](outside-data.md) as well: ranges, unknown values, missing fields.
- The game stays playable without the service as far as its kind allows.

## Admin, debug and moderation

- **An admin command is a request like any other, with a right that the server looks up.** Not a password in the game, not a hidden button, not `if (isAdmin)` on the client, not a list of names in the build.
- Rights by role, as few as needed; "give item" and "read chat" are different rights. Unknown command: refused.
- Each use writes who, what, whom, when and why into a log that admins cannot change. Values have limits here too.
- Admin tools outside the game: separate address, login with a second factor.
- Developer commands and cheats: `#if UNITY_EDITOR || DEVELOPMENT_BUILD` around the code itself, on the server as well, and a build check that the release does not contain them. A define that only hides the menu leaves the command working.
- Release: `Development Build`, script debugging and profiler connection off, test endpoints and test accounts gone.

## Player data

Collect only what a feature needs, with an end date. No passwords, tokens, chat texts or exact positions in telemetry and logs. Requests to delete and to export have to be possible. Which laws apply is a question for the owner of the project.

## Tests

For each endpoint: no token, expired token, token of another service, id of another player, field that should not be settable, body of 100 MB, 1,000 calls per second, same request id twice. For each admin command: normal player, and in the release build.

## Open only if

- you set up or change the machines, containers or the build pipeline: [running servers](server-hosting.md)
- it is about paying: [purchases](purchases.md)
