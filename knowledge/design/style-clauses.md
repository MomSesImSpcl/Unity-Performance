## §4 Style clauses (the part outside the formatter)

- **[HARD RULE] A formatter is mandatory repo-wide**: `dotnet format` (or IDE + .editorconfig), `gofmt` / `goimports`, `clang-format`, `spotless` / `google-java-format`. Formatting arguments end at the tool's configuration; reviews don't discuss whitespace.
- **[DEFAULT] Initialize at the point of declaration**, and declare variables near their first use. C++ always initializes directly — no bare "declare now, assign later" variables.
- **[DEFAULT] Early return first**: guard clauses return illegal and boundary cases at the top of the function so the main logic never grows an indentation level; delete the `else` that follows a `return`.
- **[DEFAULT] One thing per line**: no comma expressions chaining multiple side effects, no nested ternaries; every step of a fluent chain should be readable and nameable (LINQ / Stream are themselves restricted on hot paths — see [C#/Unity language hard rules](../csharp-rules/csharp-language-rules.md)).
- **[DEFAULT] No hidden side effects**: a method named like a pure query (`Get`, `Find`, `Is`, `Has`, `Count`) doesn't change state. A method that changes state may return what it produced or found (`GetOrCreatePlayer()`, `Pop()`, `HashSet.Add` returning `bool`), as long as its name states every effect. `out`/`ref` only when that output is the method's single purpose (`TryGetItem(id, out item)`), never as a side channel of a method that does something else. The clause is about outputs: `in`, or `ref` used only to avoid copying a large struct, is not an output, so it does not limit them ([struct passing](../csharp-rules/csharp-language-rules.md)); a `TryFormat(Span<char> destination, out int written)` shape counts as one purpose.
- **[DEFAULT] No flag parameters that switch behaviour**: `GetAngle(bool inDegrees)` becomes `GetAngleInDegrees()` and `GetAngleInRadians()`. A bool that selects a mode hides two methods in one.
- **[DEFAULT] Few overloads**: only the signatures callers actually use, and each overload takes a different number of parameters, so a call site never depends on subtle type matching.

Style candidates [DEFAULT], which a project convention overrides:

- Class member order: fields, properties, events, Unity messages (`Awake`, `OnEnable`, `Update`, …), public methods, private methods. Within methods, a high-level method comes before the helpers it calls.
- No `#region`: a class long enough to need folding is split into smaller classes ([cohesion](cohesion.md)).
- `var` only when the right-hand side names the type (`var enemies = new List<Enemy>();`); a method call result gets its explicit type.
- EditMode and PlayMode tests live in separate test assemblies.
