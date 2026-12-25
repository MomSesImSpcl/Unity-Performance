# SEC6: Login, permissions, web API, hosting

- URL: per finding
- Retrieved: 2026-12-25
- License: documentation, described in own words
- Status: done; EOS login not read (page needs JavaScript)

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

### SEC6-F04: Kubernetes: default-deny network policy, limits for CPU and memory, restricted pods
- Claim: network policies for all pods with a default that denies; `restricted` pod security standard; resource limits against one pod taking the node; whoever may create pods can reach the secrets of the namespace.
- Source: https://kubernetes.io/docs/concepts/security/security-checklist/. Evidence: E1

### SEC6-F05: Agones removes the cluster's service account token from the game server container
- Claim: the pod's service account has rights for the sidecar; Agones overwrites the mounted key in the container that runs the game, so that a taken-over game server does not get them. A hand-made pod has to switch the mount off itself.
- Source: https://agones.dev/site/docs/advanced/service-accounts/. Evidence: E1

- Condition: only with the default service account of Agones. With an own `serviceAccountName` the mounted key is not overwritten.

### SEC6-F06: GitHub Actions: least rights for `GITHUB_TOKEN`, secrets one by one, third-party actions pinned to a commit
- Claim: everybody with write access to the repository can read its secrets through a workflow; masking in logs is not guaranteed for changed or structured values.
- Source: https://docs.github.com/en/actions/reference/security/secure-use. Evidence: E1

### SEC6-F07: `PlayerPrefs` is stored without encryption; Unity says not to keep sensitive data there
- Source: https://docs.unity3d.com/6000.7/Documentation/ScriptReference/PlayerPrefs.html. Evidence: E1

### SEC6-F08: Unity Transport encrypts with a server certificate the client checks; off by default in NGO
- Claim: the server holds certificate and private key, the client the root certificate; the documentation says to keep the server's part out of client builds. `UnityTransport.UseEncryption` is false by default and needs `SetServerSecrets` and `SetClientSecrets`, else starting throws. The largest message is 6 KB by default (`InitialMaxPayloadSize`).
- Evidence: source and package documentation, Unity Transport 2.7.5 (`client-server-secure.md`), NGO 3.3.1 (`UnityTransport.cs:60, 108, 589-606`)

### SEC6-F09: Without vSync and with `Application.targetFrameRate` at -1 the player loop runs as fast as possible on desktop platforms
- Conditions: the page describes desktop players and does not name the server build; the load of an idle server was not measured. Netcode for Entities sets the value itself in server builds (SEC2-F14).
- Source: https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Application-targetFrameRate.html. Evidence: E1
