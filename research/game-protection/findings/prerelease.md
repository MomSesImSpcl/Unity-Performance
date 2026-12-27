# Pre-release distribution
Read 2026-12-25. Source IDs: see ../sources.md.

## Findings
### P-F01: Steam Playtest is a separate child app that can be switched off
- Claim: Playtest uses its own app ID linked to the main game, lets you admit as many players as you choose, and can be deactivated.
- Conditions: Testers download the build through Steam. It shows as a section on the base game store page and needs a build review.
- Source: P01
- Evidence: E1
- Use: Put only the content under test into the Playtest app.

### P-F02: A Steam demo has its own app ID, and can share depots with the full game
- Claim: A demo is a separate app ID with its own depots and builds; shared content can live in a depot mounted from the base app.
- Conditions: The demo is downloaded by anyone who installs it.
- Source: P02 (creating a demo app ID, sharing depots)
- Evidence: E1
- Use: Build the demo from a content set; check that shared depots contain nothing unreleased.

### P-F03: A package decides what a user may download
- Claim: A package is a set of apps and depots granted by purchase or key; its contents set which depots a user can download and launch.
- Conditions: Steam partner setting.
- Source: P27 (packages)
- Evidence: E1
- Use: Audit which packages (beta, press, developer) include each depot before upload.

### P-F04: Branch names are visible to testers in the beta menu
- Claim: A branch needs a name, and that is the name users see when selecting from the beta menu.
- Conditions: The page was not read for who can see password-protected branch names or build descriptions.
- Source: P03 (creating a branch)
- Evidence: E1
- Use: Do not use code names, feature names or partner names in branch names.

### P-F05: Steam keys can be banned
- Claim: Keys or batches can be banned, for example to disable unused keys or revoke access of closed beta users.
- Conditions: Banning removes the licence; the sources do not say installed files are removed.
- Source: P05 (ban keys)
- Evidence: E1
- Use: Issue keys in traceable batches per group.

### P-F06: Release State Override keys give access before release, on request
- Claim: These keys grant pre-release access for small beta tests and press or influencer use; Valve reviews each request.
- Conditions: Recipients get the files.
- Source: P05
- Evidence: E1
- Use: Treat every press build as a build that can leak.

### P-F07: TestFlight limits: 100 internal, 10,000 external, 90 days
- Claim: Up to 100 members with App Store Connect roles can be internal testers and up to 10,000 external testers; up to 100 builds can be shared; a build can be tested for up to 90 days.
- Conditions: Apple developer membership needed. External testing needs an approved first build.
- Source: P13, P14
- Evidence: E1
- Use: Testers install the app on their device. Expire builds when the test ends.

### P-F08: An unexpired TestFlight build stays testable after release
- Claim: You can expire a build to stop testing; if you submit to the App Store without expiring it, invited testers can still test it.
- Conditions: As stated on the test-a-beta page.
- Source: P14
- Evidence: E1
- Use: Add build expiry to the release checklist.

### P-F09: Play internal testing allows up to 100 testers
- Claim: Internal test releases go to up to 100 testers; testers can install paid apps free on internal tracks and must buy them on open or closed tests.
- Conditions: Play Console account.
- Source: P15
- Evidence: E1
- Use: Use internal testing for the smallest trusted group.

### P-F10: Play internal app sharing: 100 downloaders per link, 60-day expiry
- Claim: Each link allows at most 100 users to download; links expire 60 days after upload; uploads are re-signed with an internal sharing key.
- Conditions: Anyone with the link among the allowed users gets the APK or bundle.
- Source: P16
- Evidence: E1
- Use: Treat the link as sensitive; upload a new build rather than reusing links.

### P-F11: PlaytestCloud states encryption and hardened operations
- Claim: The vendor says platform data is encrypted at rest and in transit and its hardware is managed and encrypted.
- Conditions: Vendor statement; the page read did not answer whether testers receive the build.
- Source: P19
- Evidence: V
- Use: Ask for NDA, access removal and footage handling in writing.

### P-F12: Antidote says it watermarks footage with the player ID on its streaming servers
- Claim: The build runs on Antidote's streaming servers, where its SDK adds a watermark with the player ID to link footage to a session.
- Conditions: Vendor statement. A watermark traces; it does not stop recording.
- Source: P20
- Evidence: V
- Use: Streaming plus per-tester watermark keeps files off tester machines and makes leaks attributable.

### P-F13: Azure Virtual Desktop can watermark sessions with a QR code
- Claim: Watermarking puts QR codes into the remote desktop to trace the session, and works alongside screen capture protection.
- Conditions: Azure Virtual Desktop; price not read.
- Source: P25, P26
- Evidence: E1
- Use: An option for testers who need a remote machine with no local files.

### P-F14: Screen capture protection has limits
- Claim: It does not stop photos taken with a camera, for which Microsoft points to watermarking; on macOS some applications may not fully respect it.
- Conditions: Platform-dependent.
- Source: P26
- Evidence: E1
- Use: Assume footage can be captured; make it traceable.

### P-F15: Parsec advertises SSO, session durations and watermarked streams
- Claim: Parsec for teams says admins can enforce SSO, set session durations and watermark streams. Listed prices: USD 8.33 and USD 30 per user per month, paid annually.
- Conditions: Which plan includes watermarking was not determined.
- Source: P22
- Evidence: V
- Use: Check the plan before relying on watermarking.

### P-F16: Unity Render Streaming sends a Unity app to browsers over WebRTC
- Claim: The package streams to browsers that support WebRTC.
- Conditions: Depends on the WebRTC package. You host it; access control is yours. Current support status not read.
- Source: P24 (package manual 3.1)
- Evidence: E1
- Use: A self-hosted way to let someone play without giving them the build.

## Open
- Epic Games Store sandboxes and playtests: official pages were not retrieved (not in the downloaded text; one URL 404). Search results showed only forum posts, not used.
- Amazon GameLift Streams: overview page gave no text, so no claim about files, limits or cost.
- Steam: who sees password-protected branch names and build descriptions, beta key behaviour, confidentiality statements, what is publicly visible before release: not found in the pages extracted.
- Whether revoking a key or tester removes already downloaded files: no page read says so.
- Google Play closed and open test limits, tester removal: not extracted.
- NDA practice and console programs: nothing public read.
- PlaytestCloud: build handling and footage watermarking not answered by the page read.
