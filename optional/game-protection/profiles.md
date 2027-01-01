# Starting points by kind of game

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

A profile is a proposal to discuss, never something to switch on. Take the row that fits best, strike what does not match the real threats, and let the user approve the rest. *Minimal* covers the main threats. *Advanced* adds what pays when the value or the risk is higher.

**Base for all rows:** release without symbols, debug folders and development settings ([code](code-exposure.md)); nothing unreleased in the build ([build contents](build-contents.md)); two-factor sign-in and few people with access ([studio access](studio-access.md)); an archive per release ([clones and law](clones-and-law.md)).

| Game or build | Main threat | Minimal | Advanced | Leave out |
| :--- | :--- | :--- | :--- | :--- |
| Small offline indie game | Repacked copies, look-alikes | Base | IL2CPP on desktop if no C# mods; name as a trademark; store search each month | DRM contracts, servers, encryption |
| Mobile game | Repacked app, fake purchases | Base; purchases checked on a server; Play App Signing | Play Integrity and App Attest at purchases; Play's automatic protection; hardening product for large sales | Lockout on a single verdict |
| Competitive multiplayer | Cheating, changed clients | Base; authoritative server; send only visible state | Platform integrity at ranked play; tested anti-cheat including Proton; obfuscation of small, rarely run parts | Secrets in the client; rank by client values |
| Persistent online world | Server logic, economy, accounts | Base; economy, loot and quests on the server; access control for each service; no admin function in the client | Remote content with one catalog per release; economy alarms; server code in its own repository | Internal tools in the player build |
| Game with servers that players host | Server program shows rules, keys and plans; hosts collect logins | Base for client and server program; no studio code in it; ticket for one server | Obfuscated core in both; accounts and rankings only in your backend | Trust in results of hosted servers |
| Premium Steam game | Copies in the first weeks, leaks before release | Base; neutral branch and depot names; own press builds | Steam wrapper; encrypted preload; for large releases DRM with a removal date | DRM without an exit; online duty for solo play |
| Moddable PC game | Internal code and bought assets in mod kits | Base; data mods; API in its own assembly | Scripts in an embedded language; Workshop with rules | Obfuscating the API; checks that hit mods |
| Confidential prototype | Leak by people and accounts | Base; own repository; show it on your own device | Streamed demonstration; agent limits; contracts before access | Obfuscation: nobody has a build |
| Public demo | Copy of the distinctive idea; future content in the files | Base; own profile, list compare, own backend | Own content set; time-limited demo; fixed order of announcements | Streaming for everybody; encryption instead of leaving out |
| Closed alpha | Leak of files and footage | Base; own build, small groups, end date, notice | Visible number per tester; stream for the most secret part | Development builds for outsiders |
| Closed beta | Footage, access by strangers | Base; store test track; keys in batches; server refuses old builds | Number per account; early content sent by the server | One build per person at large numbers |
| Press build | Passing on before the date | Base; one build per outlet, visible number, end date | Encrypted preload; stream for the first look | Hidden marks without notice |
| Publisher demonstration | Idea and files leave with the meeting | Base; own device or stream; contract first | Marked build with only the agreed part | Repository access before a contract |
| High-value commercial release | All of the above | Base; all minimal points of the matching rows | Full audit of the shipped files; hardening for few classes; DRM contract; trademark and registrations; named person for incidents | Everything without an owner and a budget line |

## Put a profile to work

1. Name the three things whose loss would hurt most.
2. Strike each measure that answers none of them.
3. Add cost per year, burden for players, effect on mods and offline use.
4. Show both sets with what remains open. The user chooses.
5. Put in one measure at a time, with its check.
6. Look again before each release and when the kind of build changes (prototype, test, demo, release).

*Evidence: reasoning from the linked pages. No profile was tested as a set.*
