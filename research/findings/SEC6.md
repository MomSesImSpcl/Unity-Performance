# SEC6: Login, permissions, web API, hosting

- URL: per finding
- Retrieved: 2026-12-25
- License: documentation, described in own words
- Status: partial (EOS, tokens in the player, Kubernetes, GitHub Actions, TLS in Unity Transport still to read)

## Findings

### SEC6-F01: Steam: the ticket proves the account, not the SteamID in the message
- Claim: the client gets a ticket (`GetAuthSessionTicket` for game servers and peers, `GetAuthTicketForWebApi` for a backend); the game server passes it to `BeginAuthSession`, a backend to the Web API `AuthenticateUserTicket`. The first answer of `BeginAuthSession` is only a format check: identity counts after `ValidateAuthTicketResponse_t`, which may take long and also reports a later cancel. `EndAuthSession` and `CancelAuthTicket` end it.
- Source: https://partner.steamgames.com/doc/features/auth. Evidence: E1

### SEC6-F02: Steam leaderboards accept scores from any client unless "Writes" is set to Trusted
- Claim: with Trusted, only the Web API `SetLeaderboardScore` (publisher key, server) can write; the default is off.
- Source: https://partner.steamgames.com/doc/features/leaderboards. Evidence: E1

### SEC6-F03: Unity Authentication: access token one hour, session token long-lived
- Claim: the SDK refreshes the access token by itself, not on Xbox, PlayStation and Switch; `SignOut` keeps the session token unless told otherwise; an anonymous account is lost with its session token.
- Source: https://docs.unity.com/en-us/authentication/session-management. Evidence: E1
