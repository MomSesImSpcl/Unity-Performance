# Integrity, signing and DRM
Read 2026-12-25. Source IDs: see ../sources.md.
"Covers" says which threat a measure addresses: redistribution, modification, repackaging. None of the measures here protects against source reconstruction, asset copying or imitation (E0, from the scope of the findings below).

## Findings
### I-F01: Play Integrity returns verdicts a server evaluates
- Claim: Verdicts cover account licensing (LICENSED, UNLICENSED, UNEVALUATED), app recognition (PLAY_RECOGNIZED, UNRECOGNIZED_VERSION, UNEVALUATED) and device integrity. Covers: modification, repackaging, unlicensed installs, at the server.
- Conditions: Android with Google Play. UNEVALUATED values must be handled.
- Source: I01, I07
- Evidence: E1
- Use: Decide on your server; refuse online services, not by client code alone.

### I-F02: Google says not to rely on Play Integrity alone
- Claim: It works best with other signals and not as the sole anti-abuse mechanism. Enforcement can be tiered.
- Source: I01
- Evidence: E1
- Use: Degrade in steps; do not hard-block on one verdict.

### I-F03: Play Integrity has a daily quota
- Claim: Default limit is 10,000 requests per day across all installs; an increase can be requested. Standard requests have replay protection.
- Conditions: Linking a Cloud project is needed for extra features and increases.
- Source: I01, I17, I08
- Evidence: E1
- Use: Request integrity at valuable moments, not every launch. Plan offline and quota-exceeded behaviour; offline limits were not found stated.

### I-F04: Play automatic protection checks installer and modification
- Claim: It can add an installer check that asks users to get the app from Play, and runtime modification checks with obfuscation; the app then prompts or will not run. Google says the two together stop bypass of distribution through modification and repackaging.
- Conditions: Android, Play-distributed. A note says a feature on the page is only for select Play partners; the anti-tamper part may be that feature.
- Source: I09
- Evidence: V (vendor's own effectiveness claim)
- Use: Turn on what your account offers; test with an IL2CPP build before release. Covers redistribution and repackaging on Android only.

### I-F05: Play App Signing keeps the app signing key at Google
- Claim: Google manages the key that signs delivered APKs; you sign uploads with an upload key, which Google can reset if lost or compromised. A self-managed app signing key cannot be reset.
- Source: I14, I03
- Evidence: E1
- Use: Use Play App Signing. It limits damage from a stolen upload key; it does not stop someone re-signing your APK with their own key for other stores (E0).

### I-F06: App Attest proves app instance to your server, with limits
- Claim: Apple says a compromised app can falsify local checks, so the server evaluates attestations; not every device supports App Attest, and a compromised device can serve remote users of a modified app. Covers: modification of the client talking to your server.
- Conditions: Apple platforms with support; use one-time challenges against replay.
- Source: I02
- Evidence: E1
- Use: Treat attestation as a risk signal for online services, with a fallback for unsupported devices.

### I-F07: Notarization is a malware and signing check, not review
- Claim: Apple's notary service automatically scans Developer ID signed software for malicious content and signing problems. It is not App Review. It keeps an audit trail of software signed with your key, and Apple can act on unauthorized versions.
- Conditions: macOS outside the App Store.
- Source: I05
- Evidence: E1
- Use: Required for a smooth install; it does not protect your game from copying.

### I-F08: SmartScreen rates the publisher certificate and the file
- Claim: Reputation uses the signing publisher and the file hash. A new signed binary can still warn. Microsoft Store apps are signed by Microsoft and get no download warning.
- Conditions: Windows, files downloaded outside the Store.
- Source: I51
- Evidence: E1
- Use: Sign every release with the same identity. Signing shows who published; it does not stop modification by someone who re-signs or ships unsigned (E0).

### I-F09: EV certificates no longer skip SmartScreen warnings
- Claim: Microsoft Learn pages say immediate reputation for EV certificates ended in 2024.
- Source: I59 (search summary of Microsoft Learn pages, not read in full)
- Evidence: E1 secondhand
- Use: Do not pay for EV only to avoid warnings.

### I-F10: Valve says the Steam DRM wrapper is easy to remove
- Claim: The wrapper stops extremely casual copying and has some obfuscation, but a motivated attacker removes it easily; alone it is not an anti-piracy solution. It verifies ownership and starts Steam first. Covers: casual redistribution.
- Source: P07
- Evidence: E1
- Use: Apply it if cheap; expect nothing against a determined copy.

### I-F11: SteamAPI_RestartAppIfNecessary relaunches through Steam
- Claim: The Steamworks API offers this call to restart the game through the client when it was started otherwise.
- Source: I12
- Evidence: E1
- Use: A convenience check in client code, so removable like any client check (E0, from V-F01). Server-side ownership checks are in server-authority.md (V-F13, V-F14).

### I-F12: VAC is opt-in per server and relies on your game's own practice
- Claim: Instances choose whether they are secure (no convicted cheaters). Games can report cheats and query bans, and should protect their assets and state themselves.
- Conditions: Multiplayer on Steam. Covers cheating, not redistribution.
- Source: I13
- Evidence: E1
- Use: Not a protection of code or content.

### I-F13: Steam Deck and Steam Machine run Windows builds through Proton
- Claim: Proton is a compatibility layer for Windows games on Linux. It supports some anti-cheat middleware, including Easy Anti-Cheat.
- Source: I11
- Evidence: E1
- Use: Any protection added to a Windows build must be tested under Proton. Check the middleware's Linux setting before shipping.

### I-F14: Commercial tamper protection covers PC, console and mobile
- Claim: One vendor offers protection against pre-release leaks, piracy and cheating, and says performance is preserved.
- Conditions: Price, licensing and activation rules are not on the page read.
- Source: C05
- Evidence: V
- Use: A commercial licence decision; ask the vendor for platforms and offline behaviour.

### I-F15: One clean test found about 3 to 4 % CPU-side cost for commercial tamper protection
- Claim: TechPowerUp compared a Devil May Cry 5 executable without the protection (from a test branch later removed) with the protected release, at several resolutions, clock speeds and core counts. Loss stayed about 3 to 4 % across CPU configurations; no big losses where the GPU limits.
- Conditions: One game, one integration (2019). A user-reported larger gap was traced on the conclusion page to another cause.
- Source: I52, I57
- Evidence: E2
- Use: Do not quote this as a general figure; measure your own build.

### I-F16: A second test found small differences in both directions
- Claim: PC Gamer compared Final Fantasy XV demo and release builds with low GPU load. One scene was 3.5 % slower and another 5.6 % faster in the release build; load times differed slightly and repeatably.
- Conditions: Demo and release may differ in more than the protection.
- Source: I56
- Evidence: E2
- Use: The cost depends on how functions are chosen for protection.

### I-F17: TUF protects update delivery, including after key compromise
- Claim: The Update Framework adds signed metadata to an updater, guards against common repository attacks and aims to limit the effect of stolen keys. Covers: modification of updates.
- Source: I10
- Evidence: E1
- Use: For a self-hosted launcher or patcher use TUF or a TUF-based library instead of an own signature scheme. It does not stop redistribution.

### I-F18: Authenticode signing uses SignTool with timestamps
- Claim: SignTool signs, timestamps and verifies Windows files.
- Source: I04
- Evidence: E1
- Use: Timestamp signatures; hardware key rules are in development-security.md (D-F37).

## Open
- Epic ownership verification: the Epic docs page returned no text.
- GOG DRM-free policy: the page address returned 404.
- A Valve statement about the limits of VAC: not found in the integration page.
- Activation and offline rules of commercial tamper protection, and licensing reported in press: not read.
- Offline behaviour of Play Integrity and of Steam ownership checks: not found.
- What notarization does not check, beyond "not App Review": not stated.
- Console integrity rules: not public in what was read.
