# Threats: what can be copied, by whom, and what helps

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

Start here for a strategy. Name what is valuable first; a measure without a threat behind it only costs.

## What a copy can be made from

| What the other side has | What can be recovered from it | What cannot |
| :--- | :--- | :--- |
| Video, streams, screenshots, the store page | Rules, look, level layout, interface, pacing: enough to imitate the game | Files, code, exact numbers, anything never shown |
| A build, also a demo or playtest | Everything the device must show or run: textures, models, audio, text, level data, compiled logic, and names that the build still carries | Original source files with comments and history, layered art files, server logic, content that is not in the build |
| Access to the repository or a build machine | Everything in it, with history and secrets | What lies in a repository that account cannot read |
| A backend account | What the API answers | How the server computes it |

Four different results are often mixed up. Keep them apart when you judge a risk:

- **Readable code**: a decompiler or a language model turns compiled code into something a person understands. Expect this for any code you ship.
- **A working copy of one feature**: someone rebuilds the behavior, with or without your code. Watching the game is often enough.
- **A look-alike**: new art and code that resemble yours. No protection of files stops it; design, speed, brand and law are what is left.
- **Your original files**: leak from accounts, partners and machines, not from the build.

## What AI changes

- Tools that let coding agents inspect a build and explain or rebuild its features are public. They name native programs, .NET assemblies, Android apps and web code as targets. No independent test of them on a Unity build was found.
- Explaining works better than exact copying. On 23,400 C functions from open source, decompilers based on language models gave more understandable results than classic ones (scored by a language model, not by people), but were 52.2 % less often functionally correct. In another test, automatic repair of decompiled programs reached the exact output in 1.2 % of the cases. Both tests are about small native programs without a person helping.
- Copying the idea of an algorithm needs only the explanation. So plan as if shipped logic can be read, and do not treat "the output is often wrong" as protection.
- Agents that build whole games still produce recognizable mechanics without finished content (best score 41 % in a 2026 benchmark with Godot). Models change fast; check such figures again before you rely on them.
- Models that generate game video imitate footage. They return no code, assets or project.
- A confident reconstruction can be wrong. That holds for your own audits too: check a claim about your build in the build.

## Who, and what stops them

| Who | Typical way | What helps most | What stays open |
| :--- | :--- | :--- | :--- |
| Curious players, modders | Asset viewers, public tools | Leave unreleased content out of the build. Accept or support modding ([modding](modding.md)) | Shipped assets |
| Automated copiers | Repack the build, copy the store page | Ownership checks and platform integrity ([integrity](integrity.md)), store reports ([clones and law](clones-and-law.md)) | Copies outside official stores |
| One person with AI tools | Public demo, footage, build | Small demos ([demo builds](demo-builds.md)), late reveals, logic on a server ([server](server-side.md)) | Imitation of anything visible |
| Experienced developers | Read the compiled code | Server-side logic; for shipped algorithms, protection of the few classes that matter ([obfuscation](obfuscation.md)) | Behavior they can observe |
| Commercial cloners | Buy or watch the game, rebuild it, publish first or elsewhere | Release timing, brand, registered rights, dated records ([clones and law](clones-and-law.md)) | Legal gameplay imitation |
| Insiders, contractors, stolen accounts | Copy the repository, forward a build | Narrow, expiring access ([studio access](studio-access.md)), named builds ([watermarks](leak-tracing.md)) | What the person needed to see for the job |
| Well-funded groups | All of the above | Cost and delay only | Assume success for everything they can reach |

## How things got out in public cases

- A streamer let AI copy a public demo live (press, December 2026). The way in was the demo itself.
- A game sold on Steam was repackaged and sold on consoles under another name (developer's account in the press, 2025). It was removed through DMCA notices, not everywhere at once.
- Complete builds of two large games circulated before release (2024 and 2026, confirmed by the studios). One is reported to have come through a reviewer.
- A publisher accused a contractor of reusing its code for another client (lawsuit filed 2018; an allegation).
- Two publishers sued over mobile games that resemble theirs (2020 and 2022; allegations). No stolen files were claimed.

In several of these cases a demo, a sold game or a partner's access was the way in or is reported as such. The cases are picked by hand and prove no frequency. The order below is reasoning: what was never handed out cannot be copied.

## Order of work

1. **Do not ship it.** Content, features and data the player does not need now stay out of the build ([demo builds](demo-builds.md), [what is in a build](build-contents.md)).
2. **Do not send it.** Logic and data that can work as an answer from a server stay there, where the game is online anyway ([server](server-side.md)).
3. **Limit who has the originals**: repository, build machines, partners, coding agents ([studio access](studio-access.md), [coding agents](coding-agents.md)).
4. **Remove what helps a reader for free**: symbols, debug files, names, logs, development settings ([code in a build](code-exposure.md)).
5. **Be able to prove and act**: dated records, registrations, named test builds, a contact path to the stores.
6. **Then consider products** that harden the rest, for the few parts that are worth it ([protection products](protection-products.md)).

Steps 1, 3, 4 and 5 cost players nothing. Step 6 delays; it does not prevent. OWASP says the same for mobile apps: hardening comes on top of a sound design and never replaces it.

## For each threat, note

What the other side needs, what is at risk, what it would cost you, which measure answers it, what stays exposed, how you would notice, and what you do then. One line each is enough. A threat without a cost for you needs no measure.

*Evidence: [findings](../../research/game-protection/findings/threat-model.md) T-F01 to T-F21. The table of who does what is reasoning from them, not a measurement.*
