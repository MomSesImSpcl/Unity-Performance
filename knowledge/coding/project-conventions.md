# Project conventions: which rule wins, security or performance, formatter, `.editorconfig`, Unity's style guide

For writing an `.editorconfig`, setting standards for a project, when the project's style, Unity's C# style guide and these rules differ, or when a security rule and a performance rule clash.

## Which rule wins

1. **The project's own conventions.** A project's existing conventions take precedence over this skill's defaults. When you pick up a repository, first look for `.editorconfig` and analyzer configuration, `gofmt` and lint configuration, `.clang-format`, checkstyle, and the project's own documentation (`CLAUDE.md`, README, `.cursor/rules/`, and so on). Standards are often written in non-`.md` extensions like `.mdc`, so read the repository index before asserting "there is no standard." Once found, it governs, and citing its clauses requires the verbatim line number.
2. **These rules**: Rules come in two tiers: violating one marked [HARD RULE] fails the review; ones marked [DEFAULT] apply when the project has no convention of its own.
3. **Unity's C# style guide e-book** (Unity 6), where neither says anything: it is a team starting point; the project's own convention and the plugin's rules win.

## Security before speed

When a security rule and a performance rule cannot both be kept, the security rule wins. Decide this yourself, without asking. It covers checks on [data from outside](outside-data.md), on [requests from players](player-requests.md) and on [items and currency](items-currency.md), permissions, and what a client may know.

1. **Look for the form that keeps both first**; there nearly always is one. Check once where the data enters, copy it into your own typed array, and let the hot loop run on that copy with all performance rules. Cheap checks come first, and many independent ones run in one pass over arrays.
2. **Not allowed for speed**: leaving a check out or only on the client, keeping an old permission, sending every client everything to save the filter, and `Il2CppSetOption`, `unsafe`, `[NativeDisableContainerSafetyRestriction]` or `FloatMode.Fast` on values that are not checked yet.
3. **If the frame budget is still missed**, keep the check and say in one line what it costs. Ask only when the way out changes the game: who owns a state, how many players, how often it updates.

It does not apply to offline games against their own player, to data inside the build, or to values already checked: there the performance rules count alone. Protecting a game against copying is not meant here either.

## Hot and cold paths

Hot paths (frame loop, combat, network send/receive, high QPS) enforce all performance clauses, and any path that every user interaction must traverse falls under the same clauses. The cold-path exemption covers only editor tooling, one-off scripts, and initialization code. As a recommended default, initialization counts as cold only outside play: during play, spawn peaks are hot, and loading work such as pool warm-up can cause load hitches, which this exemption does not address. What counts as hot: [before you write](new-class.md#before-you-write).

## Formatter and layout

**[HARD RULE] A formatter is mandatory repo-wide**: `dotnet format` (or IDE + .editorconfig), `gofmt` / `goimports`, `clang-format`, `spotless` / `google-java-format`. Formatting arguments end at the tool's configuration; reviews don't discuss whitespace.

The layout itself [DEFAULT]:

- Choose one indentation (two or four spaces) and one brace style (Allman or K&R); share it in an `.editorconfig`, which beats personal IDE settings and works across IDEs and version control.
- Spacing: one space after commas and around comparison operators; one before flow-control parentheses (`while (x == y)`); none between a method name and `(`, inside `( )` or inside `[ ]`.
- Pick a line width (80-120 characters) and break long lines into smaller statements.
- No column alignment of types and names, unless it helps (bit flags, data-heavy structs); it costs upkeep and auto-formatters may move it.
- Vertical spacing: keep related methods together; two blank lines may separate fields from methods, or types; keep such spacing to a minimum.

Braces, `var`, member order, access modifiers: [formatting and declarations](new-class.md#formatting-declarations-and-properties-default).

## Unity's style guide and these rules

Plugin rules win; plugin naming: [casing](new-class.md#names), [semantic naming](new-class.md#what-names-say).

| Topic | E-book | Plugin |
|---|---|---|
| Namespace vs folder | may mirror the folders | mirrors the folders; a package may opt out to one namespace per assembly ([casing](new-class.md#names)) |
| Private field | `m_` prefix (`m_isDead`); `_camel` or `this.` also accepted | `_camelCase`, project may use `m_` |
| Constant | `k_PascalCase` | PascalCase or UPPER_SNAKE |
| Static field | `s_` prefix | no static prefix in the [casing](new-class.md#names) table |
| Public field | PascalCase public fields | a public mutable field is a violation |
| Raising method | `On` + event (`OnDoorOpened()` calls `DoorOpened?.Invoke()`) | `On` + event is the handler; the raiser is an imperative action |
| Handler | `Subject_Event`, e.g. `GameEvents_DoorOpened` | `On` + event |
| Delegate | `Action` or `EventHandler<T>`; EventArgs may derive from `System.EventArgs`; team picks | `event Action` / `Action<T>` ([event patterns](timers-events.md#which-mechanism)) |

- Event names are verb phrases: present participle for before (`OpeningDoor`), past for after (`DoorOpened`). The plugin puts the subject first in both (`DoorOpening`, `DoorOpened`): [semantic naming](new-class.md#what-names-say) rule 10.
- `var`: the e-book allows it when the type is clear from context, and notes that in `foreach` it always matches the enumerator's type, while an explicit mismatched type may compile and fail at runtime. Plugin rule: `var` only when the right-hand side names the type ([style clauses](new-class.md#formatting-declarations-and-properties-default)).

Source: Unity's C# style guide e-book (Unity 6), https://unity.com/resources/c-sharp-style-guide-unity-6
