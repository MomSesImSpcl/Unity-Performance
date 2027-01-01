# Game protection (opt-in)

Pages about protecting the code, assets and unreleased content of a Unity game. **Off by default**: open them only for a [switch](switches.md) that is on in the project, or through the [skill](../../skills/game-protection/SKILL.md) for a task whose subject is protection. No review applies them.

Open only the pages the question needs.

- [Switches](switches.md): the methods a project can switch on, with the rule an agent then applies by itself

## threats: what is at risk, and the plan

- [Threats](threats.md): what a copy can be made from, who does it, what AI changes, order of work. **Start here for a strategy**
- [All measures](options.md): table with threat, class, evidence, cost
- [Starting points](profiles.md): fourteen kinds of game and build, minimal and advanced
- [Checklists](checklists.md): exposure audit, demo or test build, release, incident

## development: people, repositories, machines

- [Studio access](studio-access.md): repositories, contractors, secrets, signing keys, build machines
- [Coding agents](coding-agents.md): accounts, reach, steering by foreign text, traces

## code: what compiled code shows

- [Code in a build](code-exposure.md): Mono, IL2CPP, CoreCLR, symbols, logs, crash reports
- [Obfuscation](obfuscation.md): when it pays, what breaks in Unity, test list
- [Protection tools](protection-products.md): free tools, kinds of paid products, questions before you choose

## assets: content in the build and on the way

- [Build contents](build-contents.md): how content gets in, comparing a build with a list
- [Asset classes](asset-classes.md): per kind of asset what must ship and what can stay
- [Content delivery](content-delivery.md): entitlement, signatures, encryption, preload

## prerelease: demos and tests

- [Demo builds](demo-builds.md): builds that contain only the demo
- [Playtests](playtests.md): ways to test in private, store facts, press and partners

## server: logic that does not ship

- [Server side](server-side.md): what belongs there, servers that players host, costs, end of service

## integrity: signing, ownership, DRM

- [Integrity](integrity.md): which measure answers which problem, effects on players

## watermarking: tracing leaks

- [Leak tracing](leak-tracing.md): visible and invisible marks, data protection, fingerprints

## detection: clones and law

- [Clones and law](clones-and-law.md): what is protected where, archive, search, steps

## modding: mods next to protection

- [Modding](modding.md): kinds of mods, public API, foreign data

Sources, findings, benchmarks: [research](../../research/game-protection/README.md).
