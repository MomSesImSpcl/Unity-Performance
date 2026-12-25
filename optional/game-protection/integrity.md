# Signing, integrity checks, ownership, DRM

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

First decide which of these you need. Each measure below answers only some of them.

| Problem | Answered by | Not answered by |
| :--- | :--- | :--- |
| Unpaid copies are passed on | Ownership checks, store DRM, commercial DRM (delay) | Signing |
| A changed game talks to your server | Platform integrity services, server rules | A check inside the game alone |
| Your game is repacked and sold | Platform integrity on Android, store reports | Your signature: a copier signs with their own |
| Players receive a tampered download | Signing, notarization, signed updates | DRM |
| Somebody reads your code, copies art, imitates the game | **None of the measures on this page** | – |

## Do this in any case

Signing is about trust, not about copying. It costs little and has no effect on play.

- **Windows:** sign each release with SignTool, with a time stamp and always the same identity. SmartScreen judges certificate and file; a new file can still get a warning. According to Microsoft's pages, expensive EV certificates no longer skip the warning since 2024. Games from the Microsoft Store are signed by Microsoft.
- **macOS outside the App Store:** Developer ID signature and notarization. Notarization is an automatic check for malware and signing errors, no review and no copy protection.
- **Android:** Play App Signing. Google keeps the app signing key, you sign uploads with a key that can be replaced. A self-managed key cannot be replaced after a loss.
- **Own launcher or patcher:** an implementation of The Update Framework, not a scheme of your own ([content delivery](content-delivery.md)).
- Keys and build machines: [studio access](studio-access.md).

## Ownership and store DRM

| Measure | What it does | Limits |
| :--- | :--- | :--- |
| Steam DRM wrapper | Checks ownership and starts Steam | Valve itself says that a motivated person removes it easily, and that alone it is no solution against piracy |
| `SteamAPI_RestartAppIfNecessary` | Restarts the game through Steam | Convenience, runs in the client. Only in Steam release builds; a `steam_appid.txt` next to the program switches it off, so keep that file out of the upload |
| Steam ticket (`GetAuthTicketForWebApi`) plus ownership check on your server | Your services refuse accounts that do not own the game | Needs a backend. Offline content is not covered |
| Google Play automatic protection | Asks players to install from Play; checks for changes at run time | Android from Play only. Parts may be limited to selected partners. Test with IL2CPP |
| Play Integrity API | Your server receives a verdict about account, app and device | 10,000 requests per day by default; more on request. Google says not to use it as the only signal. *Unevaluated* is a normal answer |
| App Attest | Your server recognizes a genuine instance of your app | Not on every device; a compromised device can serve others. Treat it as a hint |
| Commercial DRM such as Denuvo | Contract product for the first sales phase | Price and activation rules are not public. One test of a single game from 2019 found about 3 to 4 % less speed where the processor limits; another found small differences in both directions. That is no general figure |

**Choose:** an offline game on Steam needs at most the wrapper. A game with a backend checks ownership there, at sign-in. A mobile game with purchases adds Play Integrity and App Attest at purchases and valuable rewards, not at each start. Commercial DRM is a business decision for large releases; agree on its removal date in the contract.

## Never make players pay for it

- A check that fails must not destroy anything: no deleted saves, no silent sabotage, no changes to other programs, security software or the system. Say what is wrong and how to fix it.
- **React in steps**: allow, limit online features, ask to reinstall. Never a ban from one signal.
- **Outage:** when your service or the platform's does not answer, let owners play. Fix a grace period for offline use before release.
- Collect only what the decision needs. Device data is personal data in the EU.
- Write and test the version without the check before the first release. You need it for the end of service, for a broken provider and for archives.

## Compatibility

Basis: D documented, R reasoning; test on real devices.

| Environment | Risk | Basis |
| :--- | :--- | :--- |
| Steam Deck, Proton, Wine | They run the Windows build. Drivers and unusual system calls can fail. Some anti-cheat products (Easy Anti-Cheat, BattlEye) work under Proton when set up for it | D |
| Virtual machines, cloud gaming | Hardware-bound activation sees a new machine each time | R |
| Screen readers, input tools, overlays, capture software | They read or attach to the game, as attackers do. A check that blocks them shuts out players with disabilities, streamers and FPS counters | R |
| Mods | File checks refuse changed files. Exempt the mod folder, separate modded from ranked play | R |
| Antivirus | Packed or encrypted programs trigger false alarms. Scan each release before the upload | R |
| System updates | Checks that rely on undocumented behavior break. Use platform services only | R |
| Offline players | Every online check is a lockout. Decide how long a proof stays valid | R |
| Preservation | A server that is switched off locks the game for buyers | R |

**Check:** clean install on a machine that never had the game; start offline; start with the service blocked; start under Proton; start with a screen reader and an overlay; account without the game is refused by the server.
**Undo:** each measure is a switch in the store or one component in the game. Keep the build without it ready.

*Evidence: [findings](../../research/game-protection/findings/integrity.md) I-F01 to I-F18, [server authority](../../research/game-protection/findings/server-authority.md) V-F13, V-F14. The EV statement (I-F09) was read in a search summary only.*
