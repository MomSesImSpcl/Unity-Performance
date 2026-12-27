# Checklists

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

Use the list that fits the build. Skip a line only with a reason. An open line in *stop* means: do not hand the build out.

## Exposure audit (any build, read only)

Look at the files you hand out, not at the project.

- [ ] Which files are handed out, how, to whom? Take exactly those.
- [ ] Backend per platform. Mono or CoreCLR: which assemblies are in the folder?
- [ ] Debug files, `DoNotShip` folders, symbol files, source maps?
- [ ] Development build, script debugging, profiler?
- [ ] Assets that are not on the list for this release? `Resources`, `StreamingAssets`, preloaded assets, catalogs, texts, audio banks?
- [ ] Search for code names, unreleased names, internal hosts, user names, test keys.
- [ ] Which data does the backend send that the player does not see?
- [ ] Who can read repository, build machine, symbol store and test tracks today? Who left?
- [ ] Which coding agents and services see the source, under which contract?

Report per finding: file, what it shows, who could use it, how bad, the smallest fix, what stays open. Say what you did not look at. Do not quote found secrets; name the place, and advise replacing them.

## Before a demo, playtest or press build

**Stop**

- [ ] Built from its own profile, no development build
- [ ] Asset list compared, search for unreleased names empty
- [ ] No debug files, no symbols
- [ ] Own backend, own keys; no production rights
- [ ] Recipients, end date and the person who ends it are named

**Also**

- [ ] Neutral names for branch, depot, version, file
- [ ] Testers informed about secrecy, marks, recording, deletion
- [ ] Number per tester or outlet works in a filmed, compressed clip
- [ ] Copy of the build, its list and its symbols archived
- [ ] Plan for a leak: who decides, what is said

## Before a release

**Stop**

- [ ] The uploaded files are the checked ones (compare hashes)
- [ ] Asset list compared; no debug files; no development settings
- [ ] Signed, time-stamped, notarized where the platform wants it
- [ ] No secret in the client; server refuses invented requests
- [ ] A test crash is readable with the private symbols
- [ ] Game starts offline as promised, and when your service is down
- [ ] Old saves load; mods load, if supported

**With a hardening or DRM product**

- [ ] The [test list](obfuscation.md) passed on the shipped build
- [ ] Speed, start time and size compared with the plain build of the same commit
- [ ] Proton, overlay, screen reader, capture program, two virus scanners tested
- [ ] A plain build without the product is ready
- [ ] License valid beyond the support time of the game

**Also**

- [ ] Test builds, TestFlight versions, keys and test backends ended
- [ ] Archive: source revision, art sources, build, symbols, store page, hashes, date
- [ ] Rights of all contractors and licenses of all assets on file
- [ ] Rollback tried: last version, last catalog

## After an incident

- [ ] Block access first: accounts, keys, tokens, tracks. Replace keys that were in reach
- [ ] Save evidence with date and person before contacting anyone
- [ ] What left: files, footage, secrets, personal data? In the EU a breach with personal data can require a report within 72 hours (GDPR Art. 33): ask a lawyer at once
- [ ] Which other builds and accounts share the cause?
- [ ] One person speaks for the studio
- [ ] Store reports and legal steps: [clones and law](clones-and-law.md)

*Evidence: the linked pages. The lists are reasoning from them; the 72 hours are in Regulation (EU) 2016/679, Art. 33(1).*
