# Confidential playtests: choose who gets what

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

First question: **may the testers have the files?** If not, only streaming or testing on your own machines is left. All other ways hand over a build that can be copied, also after access was ended.

| Way | Files leave you | Footage can leak | Trace a leak | End access | Good for |
| :--- | :--- | :--- | :--- | :--- | :--- |
| Public demo | Yes, to all | Yes, wanted | No | No | Marketing |
| Open or closed beta in a store | Yes | Yes | By account, if builds or marks differ | Stops new downloads and updates; installed files stay | Load tests, balance |
| Invite-only playtest in a store (Steam Playtest, TestFlight, Play testing) | Yes, to the invited | Yes | By account | As above. TestFlight builds end after 90 days at the latest | Most private tests |
| Test that needs your server | Yes | Yes | By account and session | **Yes**: the server refuses the build | Online games; content sent late |
| Own build per tester | Yes | Yes | Best among downloads ([leak tracing](leak-tracing.md)) | No | Press, partners, few people |
| Cloud stream | No | Yes | By session mark | **Yes** | High secrecy, testers far away |
| Supervised remote session | No, with a stream | Harder | By session | **Yes** | Interviews, early versions |
| On site | No | Hardest | You are there | **Yes** | Highest secrecy, small groups |

Streaming costs servers per hour of play, adds delay that changes how action games feel, and shuts out testers with poor connections. Do not judge controls or performance from a streamed test.

## Facts for planning

| Service | What is documented |
| :--- | :--- |
| Steam Playtest | Own app ID, linked to the game. You set how many get in and can switch it off. It shows on the game's store page and its build is reviewed, so it is not secret |
| Steam keys | Single keys or batches can be banned. Early access for press and small tests needs *release state override* keys, which Valve reviews |
| Steam branches | The branch name is shown in the beta menu. Use neutral names |
| Steam packages | A package decides which depots an account may download. Check all beta, press and developer packages before an upload |
| TestFlight | Up to 100 internal and 10,000 external testers, 90 days per build, review of the first external build. A build that has not expired stays usable after release: end it yourself |
| Google Play internal testing | Up to 100 testers |
| Google Play internal app sharing | Up to 100 people per link, link ends after 60 days |
| Hosted playtest services | One says that the game runs on its servers and shows the player's ID on the picture, another that data is encrypted and its devices are managed (vendors). Whether testers get a file was not always stated; ask |
| Azure Virtual Desktop | Can block screen capture and show a QR code that names the session. A camera still works, and on macOS some programs ignore the block |
| Remote desktop services for teams | One advertises single sign-on, session time limits and marked streams; which plan includes them was not clear |
| Unity Render Streaming | Sends a Unity app to a browser over WebRTC from your own server. You build access control yourself; check its support status first |

Not found in public documentation: Epic's test features, Amazon GameLift Streams details, console programs. Ask there directly.

## For every private test

1. Build it like a demo: only what this test needs ([demo builds](demo-builds.md)). Never a development build ([code in a build](code-exposure.md)).
2. Own backend environment, own keys, data deleted after the test.
3. Small groups first. Each group gets its own key batch and, if you want to trace leaks, its own build or mark.
4. Tell testers in the invitation what is confidential, whether builds or streams are marked, what you record and for how long. In the EU, telling people which personal data you collect, why and for how long is generally required (GDPR Art. 13; not checked in detail here, ask a lawyer). It also deters more than a hidden mark ([leak tracing](leak-tracing.md)).
5. A confidentiality agreement helps with adults you can name. For large tests it is mainly a clear statement. Agreements with minors and across countries need a lawyer.
6. Set the end before the start: date, who switches off the app, keys, builds, accounts and servers.
7. Plan the leak: who decides, what you say, which builds you replace. A calm official picture often does more than a chase for copies.

## Press and partners

Give one build per outlet with a visible name or number, a fixed end, and only the approved part. For a publisher meeting prefer your own device or a stream; send a build only when they need to test it, under an agreement that names deletion.

**Check:** an account that is not invited cannot download; a removed tester cannot start or update; after the end date nothing works that needs the server.
**Undo:** switch the test app off, ban its keys, delete the environment.

*Evidence: [findings](../../research/game-protection/findings/prerelease.md) P-F01 to P-F16. The first table and the order of steps are reasoning; no source confirmed that removing a tester removes installed files, so assume it does not.*
