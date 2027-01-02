# All measures at a glance

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

Pick by threat, not by row order. "Strong" and similar words describe how the measure works; they are judgments, not measurements. What each measure needs in detail, its check and its undo are on the linked page.

**Classes:** **A** strongly recommended when the threat applies · **B** useful in some situations · **C** specialized commercial product · **D** experimental · **E** too little evidence · **F** usually without effect against this threat · **G** cost or burden for players out of proportion.

**Evidence:** *doc* documented by platform or standard · *test* tested by others, conditions on the page · *vendor* vendor's statement · *logic* follows from how it works · *own test* measured for this module.

**Lasts** (judgment): **stays** what it covers is not in the player's files, so nobody gets it out later either · **once** it holds until one person is through, then it is open for everybody, until the next version at best · **date** it holds until the release day or the first download · **–** it delays nobody, it has another purpose.

## Without effect on players

| Measure | Threat | Leaves open | Class | Evidence | Effort | Lasts | Gain without a copier | Page |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| Leave content and code out of the build | Leak of unreleased things, copy from a demo | What the build shows | A | doc | Low to medium; early structure helps | stays | Smaller build | [build contents](build-contents.md), [demo](demo-builds.md) |
| Compare the build with an approved list | The same, by accident | Files outside the check | A | doc | Low | stays | Nothing ships by accident | [build contents](build-contents.md) |
| Generators, balancing tools and source tables only in the Editor | A copy that can grow: more content of the same kind | The finished values | A | logic | Low | stays | Smaller build | [build contents](build-contents.md#tools-stay-in-the-editor-and-know-what-is-already-public) |
| Values calculated in advance instead of the formula | Reading how values were made | The values; a simple formula can be worked out from them | B | own test | Low | stays, if nobody can guess the formula | Often faster | [delivery](content-delivery.md#values-calculated-in-advance) |
| List of what public versions already showed | Work on things that are long known | – | A | logic | Low | – | Overview of old versions | [build contents](build-contents.md#tools-stay-in-the-editor-and-know-what-is-already-public) |
| Tooltips and headers that stay in the Editor | Texts that explain the code | Names of fields and script files | A | own test | Low | stays | – | [Inspector data](../../knowledge/coding/serialized-fields.md#tooltips-and-headers) |
| Remove symbols, debug folders, logs, development settings | Easy reading | The code itself | A | doc | Low | stays | Smaller build | [code](code-exposure.md) |
| Private symbols per version | The same, with readable crash reports | – | A | doc | Low | stays | Crash reports you can read | [code](code-exposure.md) |
| Narrow, expiring access to repository and builds | Insiders, stolen accounts | What a person needs for the job | A | doc | Medium | stays | Less damage from a stolen account | [studio access](studio-access.md) |
| Keys only in protected build jobs | Stolen signing key, supply chain | The platform itself | A | doc | Medium | stays | Updates stay yours | [studio access](studio-access.md) |
| Limits for coding agents | Source and secrets leave through tools | Source you give them on purpose | A, if agents are used | doc | Low to medium | stays | Fewer accidents | [coding agents](coding-agents.md) |
| Signing, notarization, Play App Signing | Tampered downloads, lost keys | Copying | A for trust, F against copying | doc | Low; certificate fee | – | Fewer warnings at the first start | [integrity](integrity.md) |
| IL2CPP instead of Mono on desktop | Reading IL | Names, texts, assets; native code can be read | A for valuable code without C# mods, else B | doc, test | Longer builds, full test | once | Consoles and iOS need it anyway | [code](code-exposure.md) |
| Dated archive, transfer of rights, registration | Disputes over ownership | Legal imitation | A for commercial games | doc | Low to medium; fees | – | Proof in any dispute | [clones and law](clones-and-law.md) |
| Search for clones by hand on fixed days | Copies noticed late | Private copies | B | logic | Low | – | – | [clones and law](clones-and-law.md) |
| Managed stripping at a higher level | Unused code ships | Used code, all names | B | doc | Test reflection | stays | Smaller build | [code](code-exposure.md) |

## With effect on players, operation or modders

| Measure | Threat | Leaves open | Class | Evidence | Cost and burden | Lasts | Gain without a copier | Page |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| Logic and data on a server, online game | Reading rules, cheating | What can be observed | A | doc | Delay, running costs, end of service | stays | Rules change without an update | [server](server-side.md) |
| Server program for players protected like the client, studio code left out | Reading rules, keys and plans in the server | What the program must contain to run | A if players host | logic, own test | A second build to check | stays for what is left out, else once | Smaller server program | [server](server-side.md#when-players-host-the-server) |
| The same for a solo game, only as protection | The same | The same | G | logic | Connection duty for buyers | stays | – | [server](server-side.md) |
| Answers with little in them, limits on questions | A rule rebuilt from many answers | Patient players, many accounts | B for valuable rules | own test | Limits that honest players never reach | stays, as far as nobody can work it out | Less traffic | [server](server-side.md#what-players-learn-by-asking) |
| Events, prices and content keys from the server on the day | Plans read before their date | Everything after the day | B in games that are online anyway | logic | A service that answers on the day | date | Changes without an update | [server](server-side.md#values-and-keys-from-your-server) |
| Signed, short-lived download addresses | Early or unpaid access to content | Files after the download | A for remote content with a date or price, else B | doc | Backend, traffic | date | Less unpaid traffic | [delivery](content-delivery.md) |
| Encrypted preload, key at release | Leak before the date | Everything after the date | B | logic | Key service on release day | date | Downloads spread over days | [delivery](content-delivery.md) |
| Signature on your own downloads | Content exchanged on the way | A person who changes the game | A for content you deliver yourself | own test | A private key to keep | – | A broken update never starts | [delivery](content-delivery.md#detect-changed-content) |
| Encrypted bundles with the key in the game | Common asset viewers | Anyone who looks for the key | B against casual copying, F against persons with time | test | Loading time, patches, mods | once | – | [delivery](content-delivery.md) |
| CRC as protection | Intentional changes | All of them | F | doc | – | – | Finds damaged downloads | [delivery](content-delivery.md) |
| Compression or hashed names as protection | Reading files | All of it | F | doc | – | – | Smaller download | [delivery](content-delivery.md) |
| Renaming by an obfuscator | Quick understanding of code | Behavior, assets | B | own test, small game | Names in data and reflection; full test per release | once | – | [obfuscation](obfuscation.md) |
| Control flow changes, text encryption | The same | The same | B for single classes, G for the whole game | own test, small game | Speed, size | once | – | [obfuscation](obfuscation.md) |
| Private virtual machine for methods | Reading a short, valuable method | The method's effect | C | test, not on Unity | Much slower code | once | – | [obfuscation](obfuscation.md) |
| Commercial hardening for mobile | Repackaging, changes, reading | Persons with time | C | vendor | License; crash reports | once | – | [products](protection-products.md) |
| Commercial DRM | Copies in the first sales phase | Code reading, art, imitation | C; G for small games | vendor, test of single games | Contract, offline limits, preservation | once | – | [integrity](integrity.md) |
| Steam DRM wrapper | Casual passing on | Anyone who searches for a tool | B | doc | Small | once | – | [integrity](integrity.md) |
| Ownership check on your server | Unpaid use of online services | Offline content | A with a backend | doc | Outage and grace period | stays | – | [integrity](integrity.md) |
| Play Integrity, App Attest | Changed clients, repacked apps | Compromised devices | A for mobile games with purchases, else B | doc | Quota, fallback for honest players | as long as the platform keeps up | – | [integrity](integrity.md) |
| Checks in the client that end the game | Changes | A person removes the check | F alone, G when they hit honest players | doc, logic | False alarms | once | – | [integrity](integrity.md) |
| Streamed playtest | Files leave the studio | Footage | B; A for the most secret tests | doc, vendor | Cost per hour, delay | stays | Testers need no strong device | [playtests](playtests.md) |
| Visible number per tester | Leak without a source | Leak itself | B; A for private tests with secrets | vendor, logic | Notice and data protection | – | – | [leak tracing](leak-tracing.md) |
| Invisible picture marks | The same | Regeneration, targeted edits | E for game footage | test on still images | Library, false hits | – | – | [leak tracing](leak-tracing.md) |
| Marks in meshes and textures | Reuse of art | Most conversions | D | test, research stage | Work, little result | – | – | [leak tracing](leak-tracing.md) |
| C2PA statement | Forged official material | Can be removed | B for press material, F against copying | doc | Certificate, workflow | – | – | [leak tracing](leak-tracing.md) |
| Data mods with a public API | Conflict between mods and protection | – | A for moddable games | logic | API care | – | Mods survive updates | [modding](modding.md) |
| Self-made cryptography, hidden drivers, damage to the player's data or system | – | – | Never | – | Harm and liability | – | – | [skill limits](../../skills/game-protection/SKILL.md) |

## Which ones together

- **Start with the rows that say "stays" and have a gain of their own.** They cost least, and nobody can undo them.
- **Measures that take something out of the build end the matter. Measures that hide what is still in it only delay, also together.** In an [own test](obfuscation.md#what-it-costs-an-attacker-measured) two obfuscators and a hidden key together cost an AI agent two to three times the effort of the bare build, and it still was a matter of minutes.
- **One hiding measure per thing.** Values in an encrypted file need no second encryption in the code that reads it; better spend the time on the next thing that could leave the build.
- **Count what comes back.** A measure with "once" has to be tested and often renewed with every release. If that takes days, and it delays somebody by minutes, leave it out.
- **Not for a copier's sake alone:** if a measure costs honest players something, it needs a threat that you have really seen or that would end the game.

## Fields to add for your project

For each measure you consider, write one line each: threat it answers here · platforms · Unity version and backend it was checked with · build time · work per release · money per year · who maintains it · effect offline, on mods, on personal data · check · undo · date to decide again. Leave a field open rather than guess it.

*Evidence: the findings named on each linked page. The classes are judgments made from them.*
